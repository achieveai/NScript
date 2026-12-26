using System;

namespace NScript.JST
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using NScript.JST.Writer;
    using System.Text;
    using NScript.Utils;

    /// <summary>
    /// JSWriter is used to write javascript file.
    /// </summary>
    public class JSWriter
    {
        /// <summary>
        /// Backing field for tokens.
        /// </summary>
        private readonly LinkedList<TokenBase> tokens = new();

        /// <summary>
        /// Stack for all the locations on the stack.
        /// </summary>
        private readonly Stack<Location> locationStack = new();

        /// <summary>
        /// tracking field for scope depth.
        /// </summary>
        private int scopeDepth = 0;

        /// <summary>
        /// True for the writer that renders one chunk; chunk-flagged functions inside it render in place.
        /// </summary>
        private readonly bool isChunkWriter;

        /// <summary>
        /// Chunks in output order, filled while writing.
        /// </summary>
        private readonly List<ChunkInfo> chunks = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="JSWriter"/> class.
        /// </summary>
        /// <param name="isIndented">if set to <c>true</c> [is indented].</param>
        /// <param name="isOptimized">if set to <c>true</c> [is optimized].</param>
        public JSWriter(
            bool isIndented,
            bool isOptimized)
        {
            IsOptimized = isOptimized;
        }

        private JSWriter(bool isChunkWriter)
        {
            this.isChunkWriter = isChunkWriter;
        }

        /// <summary>
        /// The chunks of the last write, in output order (dev mode). Empty when nothing was chunked.
        /// </summary>
        public IReadOnlyList<ChunkInfo> Chunks => this.chunks;

        /// <summary>
        /// Total time spent rendering chunks, in stopwatch ticks.
        /// </summary>
        public long ChunkRenderTicks { get; private set; }

        /// <summary>
        /// Chunk-flagged functions written in place instead, because a token other than a
        /// writer newline holds a raw newline (re-indenting would change its text).
        /// </summary>
        public int ChunkFallbacks { get; private set; }

        /// <summary>
        /// Gets a value indicating whether this instance is optimized.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is optimized; otherwise, <c>false</c>.
        /// </value>
        public bool IsOptimized { get; }

        /// <summary>
        /// Dev patch emit: the bundle's closure registers <c>window.__nsPatch[file]</c>, which
        /// evals a fragment inside it, so a running page can take patches later.
        /// </summary>
        public bool LivePatchHook { get; set; }

        /// <summary>
        /// Dev patch emit, with <see cref="LivePatchHook"/>: the boot literal of the live patch
        /// client (<see cref="HmrClient"/>), whose lines go after the closure. Null writes none.
        /// </summary>
        public string HmrBoot { get; set; }

        /// <summary>
        /// Writes the new line.
        /// </summary>
        public JSWriter WriteNewLine()
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new NewlineToken(
                        this.GetTopLocation())));

            return this;
        }

        /// <summary>
        /// Enters the location.
        /// </summary>
        /// <param name="location">The location.</param>
        /// <returns>Self</returns>
        public JSWriter EnterLocation(Location location)
        {
            this.locationStack.Push(location);
            return this;
        }

        /// <summary>
        /// Leaves the location.
        /// </summary>
        public JSWriter LeaveLocation()
        {
            this.locationStack.Pop();
            return this;
        }

        /// <summary>
        /// Enters the scope.
        /// </summary>
        /// <returns>Self</returns>
        public JSWriter EnterScope()
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new ScopeToken(++this.scopeDepth, false)));

            return this;
        }

        /// <summary>
        /// Exits the scope.
        /// </summary>
        /// <returns>Self</returns>
        public JSWriter ExitScope()
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new ScopeToken(--this.scopeDepth, true)));

            return this;
        }

        /// <summary>
        /// Writes the arguments.
        /// </summary>
        /// <param name="arguments">The arguments.</param>
        /// <returns>Self</returns>
        public JSWriter WriteArguments(IList<Expression> arguments)
        {
            this.Write(Symbols.BracketOpenRound);
            for (int argumentIndex = 0; argumentIndex < arguments.Count; argumentIndex++)
            {
                if (argumentIndex > 0)
                {
                    this.Write(Symbols.Comma);
                }

                if (arguments[argumentIndex].Precedence <= Precedence.Comma)
                {
                    this.Write(Symbols.BracketOpenRound);
                }

                arguments[argumentIndex].Write(this);
                if (arguments[argumentIndex].Precedence <= Precedence.Comma)
                {
                    this.Write(Symbols.BracketCloseRound);
                }
            }

            this.Write(Symbols.BracketCloseRound);

            return this;
        }

        /// <summary>
        /// Writes the specified symbol.
        /// </summary>
        /// <param name="symbol">The symbol.</param>
        /// <returns>Self</returns>
        public JSWriter Write(Symbols symbol)
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new SymbolToken(
                        this.GetTopLocation(),
                        symbol)));

            return this;
        }

        /// <summary>
        /// Writers the specified keyword.
        /// </summary>
        /// <param name="keyword">The keyword.</param>
        /// <returns>Self</returns>
        public JSWriter Write(Keyword keyword)
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new KeywordToken(
                        this.GetTopLocation(),
                        keyword)));

            return this;
        }

        /// <summary>
        /// Writes the STR.
        /// </summary>
        /// <param name="number">The number.</param>
        /// <returns>Self</returns>
        public JSWriter Write(double number)
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new GenericStrToken(
                        this.GetTopLocation(),
                        number.ToString(CultureInfo.InvariantCulture),
                        TokenType.NumToken)));

            return this;
        }

        /// <summary>
        /// Writes the STR.
        /// </summary>
        /// <param name="number">The number.</param>
        /// <returns>Self</returns>
        public JSWriter Write(long number)
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new GenericStrToken(
                        this.GetTopLocation(),
                        number.ToString(),
                        TokenType.NumToken)));

            return this;
        }

        /// <summary>
        /// Writes the specified identifier.
        /// </summary>
        /// <param name="identifier">The identifier.</param>
        /// <returns>Self</returns>
        public JSWriter Write(IIdentifier identifier)
        {
            if (identifier is SimpleIdentifier)
            {
                string emitted = identifier.GetName();
                this.tokens.AddLast(
                    new LinkedListNode<TokenBase>(
                        new GenericStrToken(
                            this.GetTopLocation(),
                            emitted,
                            TokenType.IdentifierToken,
                            GetOriginalNameForMap(identifier, emitted))));
            }
            else
            {
                CompoundIdentifier compoundIdentifier = (CompoundIdentifier)identifier;
                this.Write(compoundIdentifier.Identifiers[0]);
                for (int iIdentifier = 1; iIdentifier < compoundIdentifier.Identifiers.Count; iIdentifier++)
                {
                    this.tokens.AddLast(
                        new LinkedListNode<TokenBase>(
                            new SymbolToken(this.GetTopLocation(), Symbols.Dot)));

                    this.Write(compoundIdentifier.Identifiers[iIdentifier]);
                }
            }

            return this;
        }

        /// <summary>
        /// Returns the original (pre-minification) name that should be recorded in the
        /// source map's <c>names</c> array for this identifier, or null if no entry is
        /// warranted. Only records a name when the identifier was actually renamed —
        /// when the emitted text already equals the original, DevTools resolves it
        /// directly from the token and a <c>names</c> entry would only bloat the map.
        /// </summary>
        private static string GetOriginalNameForMap(IIdentifier identifier, string emitted)
        {
            string original = identifier.OriginalSuggestedName;
            if (string.IsNullOrWhiteSpace(original) || original == emitted)
            {
                return null;
            }

            return original;
        }

        /// <summary>
        /// Writes the specified identifier.
        /// </summary>
        /// <param name="identifier">The identifier.</param>
        /// <returns>Self</returns>
        public JSWriter WriteIdentifier(string identifier)
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new GenericStrToken(
                        this.GetTopLocation(),
                        identifier,
                        TokenType.IdentifierToken)));

            return this;
        }

        /// <summary>
        /// Writes the STR.
        /// </summary>
        /// <param name="strToken">The STR token.</param>
        /// <returns>Self</returns>
        public JSWriter WriteStr(string strToken)
        {
            return this.WriteStr(strToken, false);
        }

        /// <summary>
        /// Writes the STR.
        /// </summary>
        /// <param name="strToken">The STR token.</param>
        /// <param name="isNonStrictDirective">Whether this is a non-strict prologue string.</param>
        /// <returns>Self</returns>
        public JSWriter WriteStr(string strToken, bool isNonStrictDirective)
        {
            this.tokens.AddLast(
                new LinkedListNode<TokenBase>(
                    new GenericStrToken(
                        this.GetTopLocation(),
                        strToken,
                        TokenType.StrToken,
                        null,
                        isNonStrictDirective)));

            return this;
        }

        /// <summary>
        /// Writes the specified string.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <param name="writeInParentheses">if set to <c>true</c> write in parentheses.</param>
        /// <returns>Self</returns>
        public JSWriter Write(
            JST.Node node,
            bool writeInParentheses)
        {
            if (writeInParentheses)
            {
                this.Write(Symbols.BracketOpenRound)
                    .Write(node)
                    .Write(Symbols.BracketCloseRound);
            }
            else
            {
                node.Write(this);
            }

            return this;
        }

        /// <summary>
        /// Writes the specified node.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>Self</returns>
        public JSWriter Write(JST.Node node)
        {
            if (node != null)
            {
                if ((node is JST.Expression || node is JST.Statement)
                    && node.Location != null)
                {
                    this.EnterLocation(node.Location);
                    node.Write(this);
                    this.LeaveLocation();
                }
                else
                {
                    node.Write(this);
                }
            }

            return this;
        }

        /// <summary>
        /// Renders a chunk-flagged function on its own at depth 0 and adds it as one token.
        /// Returns false when the function must render in place: inside a chunk, or when optimized.
        /// </summary>
        /// <param name="function">The function; its location is already on the location stack.</param>
        internal bool TryWriteChunk(FunctionExpression function, string name)
        {
            if (this.isChunkWriter || this.IsOptimized)
            {
                return false;
            }

            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            var chunkWriter = new JSWriter(isChunkWriter: true);
            chunkWriter.EnterLocation(this.GetTopLocation());
            function.Write(chunkWriter);
            chunkWriter.ArrangeSpaces();

            var chunkTokens = chunkWriter.tokens;
            if (chunkTokens.First?.Value.Type != TokenType.Keyword
                || !(chunkTokens.Last.Value is SymbolToken { Symbol: Symbols.BracketCloseCurly }))
            {
                throw new InvalidOperationException(
                    "Chunk '" + name + "' must start with a keyword and end with '}'.");
            }

            // Render with the first token's location already current: the outer writer
            // emits the mappings for entering the chunk, exactly as in-place rendering would.
            var state = new RenderState { LastLocation = chunkTokens.First.Value.Location };
            var segments = new List<ChunkSegment>();
            var sink = new ChunkSink(segments);
            using var text = new StringWriter();
            foreach (var token in chunkTokens)
            {
                chunkWriter.RenderToken(token, state, text, sink);
            }

            if (state.ScopeDepth != 0)
            {
                throw new InvalidOperationException(
                    "Chunk '" + name + "' ends at scope depth " + state.ScopeDepth + ".");
            }

            this.ChunkRenderTicks += System.Diagnostics.Stopwatch.GetTimestamp() - start;
            if (state.HasRawNewline)
            {
                // The caller writes the function in place, as with chunks off.
                this.ChunkFallbacks++;
                return false;
            }

            var chunk = new RenderedChunk(
                name,
                chunkTokens.First.Value,
                chunkTokens.Last.Value,
                text.ToString(),
                segments,
                state.Line,
                state.Column,
                state.LastLocation);
            function.RenderedChunk = chunk;
            this.tokens.AddLast(new ChunkToken(chunk));
            return true;
        }

        /// <summary>
        /// Adds a chunk rendered by an earlier write, as <see cref="TryWriteChunk"/> adds a new one.
        /// </summary>
        internal void WriteCachedChunk(RenderedChunk chunk)
        {
            if (this.isChunkWriter || this.IsOptimized)
            {
                throw new InvalidOperationException(
                    "Cached chunk '" + chunk.Name + "' can only be written at depth 0 of a dev-mode writer.");
            }

            this.tokens.AddLast(new ChunkToken(chunk));
        }

        /// <summary>
        /// Writes script to jsFileName and map file to jsFileName.map with given sourceRoot.
        /// </summary>
        /// <param name="jsFileName"> Filename of the js file. </param>
        /// <param name="sourceRoot"> Source root. </param>
        /// <param name="emitLegacyAshxHandler"> When true, the emitted <c>.map</c> file also gets
        ///     the legacy <c>SrcMapper.ashx</c> sidecar dropped alongside it. Callers that configure
        ///     a non-legacy source root (ASP.NET Core endpoint, repo URL, etc.) should pass false. </param>
        /// <param name="repoRoot">              Optional absolute path to the primary repo root for
        ///     repo-relative source path emission. </param>
        /// <param name="secondaryRepoRoot">     Optional absolute path to a second repository whose
        ///     sources should resolve from <paramref name="secondarySourceRoot"/> instead of the
        ///     primary <paramref name="sourceRoot"/>. </param>
        /// <param name="secondarySourceRoot">   Optional raw-file base URL paired with
        ///     <paramref name="secondaryRepoRoot"/>. Must be an absolute <c>https://</c> URL. </param>
        public void Write(string jsFileName, string sourceRoot, bool emitLegacyAshxHandler = true, string repoRoot = null, string secondaryRepoRoot = null, string secondarySourceRoot = null)
        {
            // Temp file + rename (the .map too, in SourceMap.Write): a reader never sees a
            // truncated bundle, and a process killed mid-write keeps the old one.
            OwaSourceMapper.AtomicFile.Write(
                jsFileName,
                System.Text.Encoding.UTF8,
                streamWriter => this.Write(
                    streamWriter,
                    Path.GetFileName(jsFileName),
                    Path.GetDirectoryName(jsFileName),
                    true,
                    sourceRoot,
                    emitLegacyAshxHandler,
                    repoRoot,
                    secondaryRepoRoot,
                    secondarySourceRoot));
        }

        /// <summary>
        /// Dev patch emit: writes the script and its map as <see cref="Write(string, string, bool, string, string, string)"/>
        /// does, and returns both so a later patch can splice them.
        /// </summary>
        public (string Text, OwaSourceMapper.SourceMap Map) WriteAndKeep(string jsFileName, string sourceRoot, bool emitLegacyAshxHandler = true, string repoRoot = null, string secondaryRepoRoot = null, string secondarySourceRoot = null)
        {
            using var text = new StringWriter();
            var map = this.Write(
                text,
                Path.GetFileName(jsFileName),
                Path.GetDirectoryName(jsFileName),
                true,
                sourceRoot,
                emitLegacyAshxHandler,
                repoRoot,
                secondaryRepoRoot,
                secondarySourceRoot);
            var script = text.ToString();
            OwaSourceMapper.AtomicFile.Write(jsFileName, System.Text.Encoding.UTF8, writer => writer.Write(script));
            return (script, map);
        }

        /// <summary>
        /// Dev patch emit: renders the statements written so far as a fragment for a written
        /// script, to go in just before the line break that starts line <paramref name="atLine"/>.
        /// Every statement starts with a line break, so the fragment does too, and it takes
        /// lines <paramref name="atLine"/> on. Moves the map's mappings from that line down and
        /// adds the fragment's own.
        /// </summary>
        /// <returns>The fragment text.</returns>
        public string WriteFragment(OwaSourceMapper.SourceMap map, string jsFileName, int atLine)
        {
            this.ArrangeSpaces();
            var state = new RenderState();
            var segments = new List<ChunkSegment>();
            var sink = new ChunkSink(segments);
            using var text = new StringWriter();
            foreach (var token in this.tokens)
            {
                this.RenderToken(token, state, text, sink);
            }

            var fragment = text.ToString();
            if (state.ScopeDepth != 0 || !fragment.StartsWith(Environment.NewLine, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("A fragment must start with a line break and end at depth 0.");
            }

            if (state.HasRawNewline)
            {
                // Its line count would be wrong, and so would the map below it: emit in full.
                throw new InvalidOperationException("A fragment must break lines only where the writer does.");
            }

            // Fragment line k is script line atLine - 1 + k: its line 0 is the empty end of the line before.
            map.InsertLines(atLine, state.Line, jsFileName);
            var mapSink = new SourceMapSink(map, jsFileName);
            foreach (var segment in segments)
            {
                int line = atLine - 1 + segment.Line;
                if (segment.IsSelf)
                {
                    mapSink.AddSelf(line, segment.Column, segment.IsLineStart);
                }
                else
                {
                    mapSink.AddSource(line, segment.Column, segment.SourceLine, segment.SourceColumn, segment.File, segment.Name);
                }
            }

            return fragment;
        }

        /// <summary>
        /// Writes to the given TextWriter.
        /// </summary>
        /// <param name="writer"> The TextWriter to write. </param>
        public void Write(TextWriter writer)
        {
            this.Write(writer, null, null, false, null, emitLegacyAshxHandler: true, repoRoot: null, secondaryRepoRoot: null, secondarySourceRoot: null);
        }

        /// <summary>
        /// Writes javascript to the given writer and returns the generated source map in-memory.
        /// Intended as a test seam so callers can inspect mappings without serializing to disk.
        /// </summary>
        /// <param name="writer">     The writer that receives the generated JavaScript. </param>
        /// <param name="jsFileName"> Filename that will be recorded in the source map's "file"
        ///     field (pass null to disable map generation and get a minimal empty map). </param>
        /// <returns> The populated <see cref="OwaSourceMapper.SourceMap"/>. Never null. </returns>
        public OwaSourceMapper.SourceMap WriteWithMap(TextWriter writer, string jsFileName)
        {
            return this.Write(writer, jsFileName, null, outputMap: false, sourceRoot: null, emitLegacyAshxHandler: true, repoRoot: null, secondaryRepoRoot: null, secondarySourceRoot: null);
        }

        /// <summary>
        /// Test seam overload that exercises the <paramref name="sourceRoot"/> → <see cref="OwaSourceMapper.SourceMap"/>
        /// propagation path so callers can assert both the recorded <c>SourceRoot</c> and the
        /// <see cref="OwaSourceMapper.SourceMap.EmitLegacyAshxHandler"/> flag without writing to disk.
        /// </summary>
        /// <param name="writer">     The writer that receives the generated JavaScript. </param>
        /// <param name="jsFileName"> Filename recorded in the source map's <c>file</c> field. </param>
        /// <param name="sourceRoot"> Source-root override; pass null to use the legacy fallback. </param>
        /// <param name="emitLegacyAshxHandler"> Whether the sidecar <c>.ashx</c> should still drop. </param>
        /// <returns> The populated <see cref="OwaSourceMapper.SourceMap"/>. </returns>
        public OwaSourceMapper.SourceMap WriteWithMap(TextWriter writer, string jsFileName, string sourceRoot, bool emitLegacyAshxHandler = true, string repoRoot = null, string secondaryRepoRoot = null, string secondarySourceRoot = null)
        {
            return this.Write(writer, jsFileName, null, outputMap: false, sourceRoot: sourceRoot, emitLegacyAshxHandler: emitLegacyAshxHandler, repoRoot: repoRoot, secondaryRepoRoot: secondaryRepoRoot, secondarySourceRoot: secondarySourceRoot);
        }

        /// <summary>
        /// Writes javascript to the given writer and optionally emits a source map file
        /// alongside the generated JavaScript.
        /// </summary>
        /// <param name="writer">          The writer that receives the generated JavaScript. </param>
        /// <param name="jsFileName">      Filename recorded in the source map's <c>file</c>
        ///     field (pass null to skip map metadata). </param>
        /// <param name="outputDirectory"> Directory into which the <c>.map</c> file is written
        ///     when <paramref name="outputMap"/> is true. May be null when no file output is
        ///     requested. </param>
        /// <param name="outputMap">       When true, serializes the source map to
        ///     <c>{outputDirectory}/{jsFileName}.map</c>. </param>
        /// <param name="sourceRoot">      When non-null/non-empty, sets the <c>sourceRoot</c>
        ///     field of the emitted map, overriding the legacy <c>{file}.ashx</c> fallback. </param>
        /// <param name="emitLegacyAshxHandler"> Whether to keep the sidecar legacy
        ///     <c>SrcMapper.ashx</c> drop enabled on the emitted <see cref="OwaSourceMapper.SourceMap"/>.
        ///     Callers that know they are using a non-legacy <paramref name="sourceRoot"/> should pass
        ///     false; the default of true preserves the legacy IIS deployment behaviour. </param>
        /// <returns> The populated <see cref="OwaSourceMapper.SourceMap"/>. Never null. </returns>
        private OwaSourceMapper.SourceMap Write(TextWriter writer, string jsFileName, string outputDirectory, bool outputMap, string sourceRoot, bool emitLegacyAshxHandler, string repoRoot, string secondaryRepoRoot, string secondarySourceRoot)
        {
            this.ArrangeSpaces();

            var state = new RenderState();
            this.chunks.Clear();
            var sourceMapping = new OwaSourceMapper.SourceMap();
            if (jsFileName != null)
            {
                sourceMapping.File = jsFileName;
            }

            if (!string.IsNullOrEmpty(sourceRoot))
            {
                sourceMapping.SourceRoot = sourceRoot;
            }

            sourceMapping.EmitLegacyAshxHandler = emitLegacyAshxHandler;
            sourceMapping.RepoRoot = repoRoot;
            sourceMapping.SecondaryRepoRoot = secondaryRepoRoot;
            sourceMapping.SecondarySourceRoot = secondarySourceRoot;

            sourceMapping.AddMapping(
                state.Line,
                0,
                state.Line,
                0,
                jsFileName);

            // A bundle with the live patch client runs it in a finally, so a closure that throws
            // while it loads still gets a client; the catch tells the client, then rethrows.
            bool hmrClient = jsFileName != null && this.LivePatchHook && this.HmrBoot != null;
            var fileLiteral = jsFileName?.Replace("\\", "\\\\").Replace("\"", "\\\"");
            if (jsFileName != null)
            {
                // Columns count from after the wrapper, which shares the first line with
                // the first token when newlines are optimized away.
                var wrapperStart = hmrClient ? "try{(function(){" : "(function(){";
                if (this.LivePatchHook)
                {
                    wrapperStart += "if(typeof window!==\"undefined\")(window.__nsPatch||(window.__nsPatch={}))[\""
                        + fileLiteral
                        + "\"]=function(f){eval(f);};";
                }

                writer.Write(wrapperStart);
                state.Column = wrapperStart.Length;
            }

            var sink = new SourceMapSink(sourceMapping, jsFileName);
            foreach (var token in this.tokens)
            {
                this.RenderToken(token, state, writer, sink);
            }

            int curLine = state.Line;
            if (jsFileName != null)
            {
                writer.Write(hmrClient
                    ? "\r\n})();}catch(e){if(typeof window!==\"undefined\")(window.__nsHmrFailed||(window.__nsHmrFailed={}))[\""
                        + fileLiteral + "\"]=String(e&&e.message||e);throw e;}finally{"
                    : "\r\n})();");
                sourceMapping.AddMapping(
                    ++curLine,
                    0,
                    curLine,
                    0,
                    jsFileName);
                if (hmrClient)
                {
                    // Outside the closure: the client's names cannot meet generated ones.
                    foreach (var line in new[] { HmrClient.Text, HmrClient.Marker, HmrClient.BootLine(this.HmrBoot), "}" })
                    {
                        writer.Write(System.Environment.NewLine + line);
                        sourceMapping.AddMapping(
                            ++curLine,
                            0,
                            curLine,
                            0,
                            jsFileName);
                    }
                }
            }

            if (outputMap)
            {
                writer.WriteLine();
                writer.Write("//# sourceMappingURL={0}", sourceMapping.MapFile);
                sourceMapping.AddMapping(
                    ++curLine,
                    0,
                    curLine,
                    0,
                    jsFileName);
            }

            if (outputMap)
            {
                sourceMapping.Write(outputDirectory);
            }

            return sourceMapping;
        }

        /// <summary>
        /// Writes one token and adds its mappings. The whole file and each chunk render through here.
        /// </summary>
        private void RenderToken(TokenBase token, RenderState state, TextWriter writer, IMappingSink sink)
        {
            if (token.Type == TokenType.Chunk)
            {
                this.RenderChunk((ChunkToken)token, state, writer, sink);
                return;
            }

            string str = string.Empty;

            if (token.Type != TokenType.Space
                && token.Type != TokenType.Newline
                && token.Location != state.LastLocation)
            {
                EnterTokenLocation(token, state, sink);
            }

            switch (token.Type)
            {
                case TokenType.Keyword:
                    str = GetString(((KeywordToken) token).Keyword);
                    break;
                case TokenType.Symbol:
                    str = GetString(((SymbolToken) token).Symbol);
                    break;
                case TokenType.Space:
                    str = " ";
                    break;
                case TokenType.Newline:
                    str = this.GetNewLineString(state.ScopeDepth);
                    break;
                case TokenType.StrToken:
                case TokenType.NumToken:
                case TokenType.IdentifierToken:
                    str = GetString((GenericStrToken) token);
                    break;
                case TokenType.ScopeToken:
                    if (!this.IsOptimized)
                    {
                        ScopeToken scopeToken = (ScopeToken) token;

                        if (scopeToken.IsExit)
                        {
                            state.ScopeDepth--;
                        }
                        else
                        {
                            state.ScopeDepth++;
                        }
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (token.Type == TokenType.Newline)
            {
                // An optimized newline writes nothing, so the position does not move.
                if (str.Length == 0)
                {
                    return;
                }

                state.Line++;
                state.Column = str.Length - 2;
                state.LastLocation = null;
                sink.AddSelf(state.Line, 0, isLineStart: true);
            }
            else if (!string.IsNullOrEmpty(str))
            {
                state.Column += str.Length;
                if (str.IndexOf('\n') >= 0)
                {
                    state.HasRawNewline = true;
                }
            }

            if (!string.IsNullOrEmpty(str))
            {
                writer.Write(str);
            }
        }

        /// <summary>
        /// Adds the mappings for leaving the current location and entering the token's.
        /// </summary>
        private static void EnterTokenLocation(TokenBase token, RenderState state, IMappingSink sink)
        {
            var lastLocation = state.LastLocation;
            if (lastLocation != null
                && lastLocation.EndLine != int.MaxValue)
            {
                sink.AddSource(
                    state.Line,
                    state.Column,
                    lastLocation.EndLine - 1,
                    lastLocation.EndColumn - 1,
                    lastLocation.FileName,
                    null);
            }

            lastLocation = token.Location;
            state.LastLocation = lastLocation;

            if (lastLocation == null
                || lastLocation.StartLine < 0
                || string.IsNullOrWhiteSpace(lastLocation.FileName))
            {
                sink.AddSelf(state.Line, state.Column, isLineStart: false);
            }
            else
            {
                // Forward the pre-minification name for identifier tokens so the
                // V3 "names" array is populated — browser DevTools uses it to show
                // original C# identifiers in place of renamed JS symbols.
                string originalName = token.Type == TokenType.IdentifierToken
                    ? ((GenericStrToken)token).OriginalName
                    : null;

                // Razor template locations use 0-based columns; a node at column 0 would map
                // to column -1, which is not a valid source position.
                sink.AddSource(
                    state.Line,
                    state.Column,
                    lastLocation.StartLine - 1,
                    Math.Max(0, lastLocation.StartColumn - 1),
                    lastLocation.FileName,
                    originalName);
            }
        }

        /// <summary>
        /// Splices a chunk: re-indents its text by the current depth and re-adds its mappings
        /// at the current position.
        /// </summary>
        private void RenderChunk(ChunkToken chunk, RenderState state, TextWriter writer, IMappingSink sink)
        {
            int startLine = state.Line;
            if (chunk.FirstToken.Location != state.LastLocation)
            {
                EnterTokenLocation(chunk.FirstToken, state, sink);
            }

            int indent = 2 * state.ScopeDepth;
            writer.Write(
                indent == 0
                    ? chunk.Text
                    : chunk.Text.Replace(Environment.NewLine, Environment.NewLine + new string(' ', indent)));

            foreach (var segment in chunk.Segments)
            {
                int line = state.Line + segment.Line;
                int column = segment.Line == 0
                    ? state.Column + segment.Column
                    : segment.IsLineStart ? segment.Column : segment.Column + indent;
                if (segment.IsSelf)
                {
                    sink.AddSelf(line, column, segment.IsLineStart);
                }
                else
                {
                    sink.AddSource(line, column, segment.SourceLine, segment.SourceColumn, segment.File, segment.Name);
                }
            }

            state.Column = chunk.EndLine == 0 ? state.Column + chunk.EndColumn : chunk.EndColumn + indent;
            state.Line += chunk.EndLine;
            state.LastLocation = chunk.EndLocation;
            this.chunks.Add(new ChunkInfo(chunk.Name, startLine, chunk.EndLine + 1));
        }

        /// <summary>
        /// Position and location state of one render pass.
        /// </summary>
        private sealed class RenderState
        {
            public int ScopeDepth;
            public Location LastLocation;
            public int Line;
            public int Column;

            /// <summary>A token other than a writer newline wrote a raw newline.</summary>
            public bool HasRawNewline;
        }

        /// <summary>
        /// Receives the mappings of a render pass.
        /// </summary>
        private interface IMappingSink
        {
            void AddSource(int line, int column, int sourceLine, int sourceColumn, string file, string name);

            void AddSelf(int line, int column, bool isLineStart);
        }

        /// <summary>
        /// Adds mappings to the file's source map.
        /// </summary>
        private sealed class SourceMapSink : IMappingSink
        {
            private readonly OwaSourceMapper.SourceMap sourceMap;
            private readonly string jsFileName;

            public SourceMapSink(OwaSourceMapper.SourceMap sourceMap, string jsFileName)
            {
                this.sourceMap = sourceMap;
                this.jsFileName = jsFileName;
            }

            public void AddSource(int line, int column, int sourceLine, int sourceColumn, string file, string name)
                => this.sourceMap.AddMapping(line, column, sourceLine, sourceColumn, file, name);

            public void AddSelf(int line, int column, bool isLineStart)
                => this.sourceMap.AddMapping(line, column, line, column, this.jsFileName);
        }

        /// <summary>
        /// Records a chunk's mappings relative to the chunk start.
        /// </summary>
        private sealed class ChunkSink : IMappingSink
        {
            private readonly List<ChunkSegment> segments;

            public ChunkSink(List<ChunkSegment> segments)
            {
                this.segments = segments;
            }

            public void AddSource(int line, int column, int sourceLine, int sourceColumn, string file, string name)
                => this.segments.Add(new ChunkSegment(line, column, false, false, sourceLine, sourceColumn, file, name));

            public void AddSelf(int line, int column, bool isLineStart)
                => this.segments.Add(new ChunkSegment(line, column, true, isLineStart, 0, 0, null, null));
        }

        /// <summary>
        /// One chunk of the last write: the function name, its 0-based generated start line
        /// and its line count.
        /// </summary>
        public sealed class ChunkInfo
        {
            public ChunkInfo(string name, int startLine, int lineCount)
            {
                this.Name = name;
                this.StartLine = startLine;
                this.LineCount = lineCount;
            }

            public string Name { get; }

            public int StartLine { get; }

            public int LineCount { get; }
        }

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="keyword">The keyword.</param>
        /// <returns>stringified version of keyword</returns>
        private static string GetString(Keyword keyword)
        {
            switch (keyword)
            {
                case Keyword.Async:
                    return "async";
                case Keyword.Await:
                    return "await";
                case Keyword.Break:
                    return "break";
                case Keyword.Case:
                    return "case";
                case Keyword.Catch:
                    return "catch";
                case Keyword.Const:
                    return "const";
                case Keyword.Continue:
                    return "continue";
                case Keyword.Default:
                    return "default";
                case Keyword.Delete:
                    return "delete";
                case Keyword.Do:
                    return "do";
                case Keyword.Else:
                    return "else";
                case Keyword.Export:
                    return "export";
                case Keyword.False:
                    return "false";
                case Keyword.Finally:
                    return "finally";
                case Keyword.For:
                    return "for";
                case Keyword.Function:
                    return "function";
                case Keyword.If:
                    return "if";
                case Keyword.Import:
                    return "import";
                case Keyword.In:
                    return "in";
                case Keyword.InstanceOf:
                    return "instanceof";
                case Keyword.Label:
                    return "label";
                case Keyword.Let:
                    return "let";
                case Keyword.New:
                    return "new";
                case Keyword.Null:
                    return "null";
                case Keyword.Return:
                    return "return";
                case Keyword.Switch:
                    return "switch";
                case Keyword.This:
                    return "this";
                case Keyword.Throw:
                    return "throw";
                case Keyword.True:
                    return "true";
                case Keyword.Try:
                    return "try";
                case Keyword.TypeOf:
                    return "typeof";
                case Keyword.Var:
                    return "var";
                case Keyword.Void:
                    return "void";
                case Keyword.While:
                    return "while";
                case Keyword.With:
                    return "with";
                case Keyword.Yield:
                    return "yield";
                default:
                    throw new ArgumentOutOfRangeException("keyword");
            }
        }

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="symbol">The symbol.</param>
        /// <returns>Strigified version of symbol</returns>
        private static string GetString(Symbols symbol)
        {
            switch (symbol)
            {
                case Symbols.Assign:
                    return "=";
                case Symbols.And:
                    return "&";
                case Symbols.AndEquals:
                    return "&=";
                case Symbols.BracketOpenCurly:
                    return "{";
                case Symbols.BracketCloseCurly:
                    return "}";
                case Symbols.BracketOpenRound:
                    return "(";
                case Symbols.BracketCloseRound:
                    return ")";
                case Symbols.BrackedOpenSquare:
                    return "[";
                case Symbols.BracketCloseSquare:
                    return "]";
                case Symbols.Colon:
                    return ":";
                case Symbols.CommentStart:
                    return "/*";
                case Symbols.CommentEnd:
                    return "*/";
                case Symbols.Comma:
                    return ",";
                case Symbols.Conditional:
                    return "?";
                case Symbols.ConditionalElse:
                    return ":";
                case Symbols.Divide:
                    return "/";
                case Symbols.DivideEquals:
                    return "/=";
                case Symbols.Dot:
                    return ".";
                case Symbols.Equals:
                    return "==";
                case Symbols.EqualsReally:
                    return "===";
                case Symbols.GreaterThan:
                    return ">";
                case Symbols.GreaterThanEquals:
                    return ">=";
                case Symbols.Inverse:
                    return "~";
                case Symbols.LessThan:
                    return "<";
                case Symbols.LessThanEquals:
                    return "<=";
                case Symbols.LogicalAnd:
                    return "&&";
                case Symbols.LogicalOr:
                    return "||";
                case Symbols.Modulus:
                    return "%";
                case Symbols.ModulusEquals:
                    return "%=";
                case Symbols.Minus:
                    return "-";
                case Symbols.MinusEquals:
                    return "-=";
                case Symbols.Multiply:
                    return "*";
                case Symbols.MultiplyEquals:
                    return "*=";
                case Symbols.Not:
                    return "!";
                case Symbols.NotEquals:
                    return "!=";
                case Symbols.NotEqualsReally:
                    return "!==";
                case Symbols.Or:
                    return "|";
                case Symbols.OrEquals:
                    return "|=";
                case Symbols.Plus:
                    return "+";
                case Symbols.PlusEquals:
                    return "+=";
                case Symbols.PostDecrement:
                    return "--";
                case Symbols.PostIncrement:
                    return "++";
                case Symbols.PreDecrement:
                    return "--";
                case Symbols.PreIncrement:
                    return "++";
                case Symbols.SemiColon:
                    return ";";
                case Symbols.ShiftRight:
                    return ">>";
                case Symbols.ShiftRightEquals:
                    return ">>=";
                case Symbols.ShiftLeft:
                    return "<<";
                case Symbols.ShiftLeftEquals:
                    return "<<=";
                case Symbols.SingleLineComment:
                    return "//";
                case Symbols.UnaryMinus:
                    return "-";
                case Symbols.UnsignedShiftRight:
                    return ">>>";
                case Symbols.UnsignedShiftRightEquals:
                    return ">>>=";
                case Symbols.Xor:
                    return "^";
                case Symbols.XorEquals:
                    return "^=";
                default:
                    throw new ArgumentOutOfRangeException("symbol");
            }
        }

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns>string for token</returns>
        private static string GetString(GenericStrToken token)
        {
            switch (token.Type)
            {
                case TokenType.StrToken:
                {
                    string value = Utils.ToJSString(token.String);
                    if (token.IsNonStrictDirective && token.String == "use strict")
                    {
                        // A directive's value is not enough to activate strict mode: its source
                        // must be the exact, unescaped spelling. Keep an escaped lookalike safe
                        // without parentheses, which would end the containing prologue (#262).
                        value = "use\\x20strict";
                    }

                    return string.Format("\"{0}\"", value);
                }
                case TokenType.NumToken:
                case TokenType.IdentifierToken:
                    return token.String;
            }

            return string.Empty;
        }

        /// <summary>
        /// Gets the top location.
        /// </summary>
        /// <returns>Location from top of stack, or null if stack is empty</returns>
        private Location GetTopLocation()
        {
            if (this.locationStack.Count > 0)
            {
                return this.locationStack.Peek();
            }

            return null;
        }

        /// <summary>
        /// Arranges the spaces.
        /// </summary>
        private void ArrangeSpaces()
        {
            LinkedListNode<TokenBase> token = this.tokens.First;

            while (token != null)
            {
                switch (token.Value.Type)
                {
                    case TokenType.Keyword:
                        this.ArrangeKeywordSpaces(token);
                        break;
                    case TokenType.Symbol:
                        this.ArrangeSymbolSpaces(token);
                        break;
                    case TokenType.Space:
                        break;
                    case TokenType.Newline:
                        break;
                    case TokenType.StrToken:
                    case TokenType.NumToken:
                    case TokenType.IdentifierToken:
                        this.ArrangeGenericTokenSpaces(token);
                        break;
                    case TokenType.Chunk:
                        this.ArrangeChunkSpaces(token);
                        break;
                }

                token = token.Next;
            }
        }

        /// <summary>
        /// Spaces a chunk's edges as in-place rendering would: the left edge by its first token
        /// (a keyword), the right edge by its last token ('}'). The inside was arranged when the
        /// chunk was rendered, and inside tokens never look past the chunk's own first and last token.
        /// </summary>
        private void ArrangeChunkSpaces(LinkedListNode<TokenBase> node)
        {
            var chunk = (ChunkToken)node.Value;

            // ArrangeKeywordSpaces (not optimized), the part that looks before the keyword.
            var prevToken = this.GetNonOptimizableTokenBefore(node);
            if (prevToken != null &&
                prevToken.Type != TokenType.Newline &&
                prevToken.Type != TokenType.Space &&
                prevToken.Type != TokenType.Symbol)
            {
                this.InsertSpace(node, true);
            }

            // ArrangeSymbolSpaces for '}', the part that looks after it.
            var nextToken = this.GetNonOptimizableTokenAfter(node);
            if (nextToken != null &&
                nextToken.Type != TokenType.Space &&
                nextToken.Type != TokenType.Newline &&
                nextToken.Type != TokenType.Symbol)
            {
                this.tokens.AddAfter(
                    node,
                    new LinkedListNode<TokenBase>(
                        new SpaceToken(chunk.LastToken.Location)));
            }
        }

        /// <summary>
        /// Arranges the keyword spaces.
        /// </summary>
        /// <param name="node">The node.</param>
        private void ArrangeKeywordSpaces(
            LinkedListNode<TokenBase> node)
        {
            if (this.IsOptimized)
            {
                var prevToken = this.GetNonOptimizableTokenBefore(node);

                if (prevToken != null &&
                    prevToken.Type != TokenType.Symbol &&
                    prevToken.Type != TokenType.Newline &&
                    prevToken.Type != TokenType.Space)
                {
                    this.InsertSpace(node, true);
                }
            }
            else
            {
                var prevToken = this.GetNonOptimizableTokenBefore(node);

                if (prevToken != null &&
                    prevToken.Type != TokenType.Newline &&
                    prevToken.Type != TokenType.Space &&
                    prevToken.Type != TokenType.Symbol)
                {
                    this.InsertSpace(node, true);
                }

                var nextToken = this.GetNonOptimizableTokenAfter(node);
                if (nextToken == null)
                {
                    return;
                }

                KeywordToken keywordToken = (KeywordToken) node.Value;

                switch (keywordToken.Keyword)
                {
                    case Keyword.Break:
                    case Keyword.Continue:
                    case Keyword.False:
                    case Keyword.Null:
                    case Keyword.This:
                    case Keyword.True:
                    case Keyword.Void:
                        return;
                    case Keyword.Return:
                        if (nextToken.Type == TokenType.Symbol &&
                            ((SymbolToken)nextToken).Symbol != Symbols.SemiColon)
                        {
                            this.InsertSpace(node, false);
                        }
                        break;
                    case Keyword.TypeOf:
                        if (nextToken.Type == TokenType.Symbol &&
                            ((SymbolToken)nextToken).Symbol == Symbols.BracketOpenRound)
                        {
                            return;
                        }
                        break;
                    case Keyword.If:
                    case Keyword.While:
                    case Keyword.Do:
                    case Keyword.For:
                    case Keyword.Catch:
                        this.InsertSpace(node, false);
                        break;
                }

                if (nextToken.Type != TokenType.Space &&
                    nextToken.Type != TokenType.Newline &&
                    nextToken.Type != TokenType.Symbol)
                {
                    this.InsertSpace(node, false);
                }
            }
        }

        /// <summary>
        /// Arranges the symbol spaces.
        /// </summary>
        /// <param name="node">The node.</param>
        private void ArrangeSymbolSpaces(
            LinkedListNode<TokenBase> node)
        {
            SymbolToken symbolToken = (SymbolToken)node.Value;

            if (!this.HasSpaceBefore(node))
            {
                if (symbolToken.Symbol == Symbols.PreDecrement ||
                    symbolToken.Symbol == Symbols.UnaryMinus ||
                    symbolToken.Symbol == Symbols.PreIncrement)
                {
                    this.InsertSpace(node, true);
                }
                else if (symbolToken.Symbol == Symbols.Plus
                    && this.GetNonOptimizableTokenBefore(node) is SymbolToken previous
                    && previous.Symbol == Symbols.Plus)
                {
                    // A unary + is written as Plus, so only a binary + comes right before it:
                    // a+ +b, not a++b.
                    this.InsertSpace(node, true);
                }
            }

            if (!this.HasSpaceAfter(node))
            {
                if (symbolToken.Symbol == Symbols.PreDecrement ||
                    symbolToken.Symbol == Symbols.PreIncrement)
                {
                    // this.InsertSpace(node, false);
                }
            }

            if (!this.IsOptimized)
            {
                switch (symbolToken.Symbol)
                {
                    case Symbols.Assign:
                    case Symbols.And:
                    case Symbols.AndEquals:
                    case Symbols.Conditional:
                    case Symbols.ConditionalElse:
                    case Symbols.Divide:
                    case Symbols.DivideEquals:
                    case Symbols.Equals:
                    case Symbols.EqualsReally:
                    case Symbols.GreaterThan:
                    case Symbols.GreaterThanEquals:
                    case Symbols.LessThan:
                    case Symbols.LessThanEquals:
                    case Symbols.LogicalAnd:
                    case Symbols.LogicalOr:
                    case Symbols.Modulus:
                    case Symbols.ModulusEquals:
                    case Symbols.Minus:
                    case Symbols.MinusEquals:
                    case Symbols.Multiply:
                    case Symbols.MultiplyEquals:
                    case Symbols.NotEquals:
                    case Symbols.NotEqualsReally:
                    case Symbols.Or:
                    case Symbols.OrEquals:
                    case Symbols.Plus:
                    case Symbols.PlusEquals:
                    case Symbols.ShiftRight:
                    case Symbols.ShiftRightEquals:
                    case Symbols.ShiftLeft:
                    case Symbols.ShiftLeftEquals:
                    case Symbols.UnsignedShiftRight:
                    case Symbols.UnsignedShiftRightEquals:
                    case Symbols.Xor:
                    case Symbols.XorEquals:
                        if (!this.HasSpaceBefore(node))
                        {
                            this.InsertSpace(node, true);
                        }

                        if (!this.HasSpaceAfter(node))
                        {
                            this.InsertSpace(node, false);
                        }

                        break;
                    case Symbols.SemiColon:
                    case Symbols.Colon:
                        {
                            var token = this.GetNonOptimizableTokenAfter(node);

                            if (token != null &&
                                token.Type != TokenType.Space &&
                                token.Type != TokenType.Newline &&
                                !(token.Type == TokenType.Symbol && ((SymbolToken)token).Symbol == Symbols.BracketCloseCurly))
                            {
                                this.InsertSpace(node, false);
                            }
                        }

                        break;

                    case Symbols.BracketOpenCurly:
                        if (!this.HasSpaceBefore(node))
                        {
                            this.InsertSpace(node, true);
                        }

                        break;
                    case Symbols.BracketCloseCurly:
                        {
                            var token = this.GetNonOptimizableTokenBefore(node);
                            if (token != null
                                && token is SymbolToken symToken
                                && symToken.Symbol == Symbols.BracketOpenCurly)
                            {
                                this.InsertSpace(node, true);
                                break;
                            }
                        }

                        this.tokens.AddBefore(
                            node,
                            new LinkedListNode<TokenBase>(
                                new NewlineToken(null)));

                        {
                            var token = this.GetNonOptimizableTokenAfter(node);

                            if (token != null &&
                                token.Type != TokenType.Space &&
                                token.Type != TokenType.Newline &&
                                token.Type != TokenType.Symbol)
                            {
                                this.InsertSpace(node, false);
                            }
                        }

                        break;
                    case Symbols.BracketOpenRound:
                    case Symbols.BracketCloseRound:
                    case Symbols.BrackedOpenSquare:
                    case Symbols.BracketCloseSquare:
                        break;
                    case Symbols.Comma:
                        if (!this.HasSpaceAfter(node))
                        {
                            this.tokens.AddAfter(
                                node,
                                new LinkedListNode<TokenBase>(
                                    new SpaceToken(null)));
                        }

                        break;
                    case Symbols.Inverse:
                    case Symbols.Not:
                        break;
                }
            }
        }

        /// <summary>
        /// Arranges the generic token spaces.
        /// </summary>
        /// <param name="node">The node.</param>
        private void ArrangeGenericTokenSpaces(
            LinkedListNode<TokenBase> node)
        {
            if (this.IsOptimized)
            {
                var prevToken = this.GetNonOptimizableTokenBefore(node);

                if (prevToken != null &&
                    prevToken.Type != TokenType.Symbol &&
                    prevToken.Type != TokenType.Newline &&
                    prevToken.Type != TokenType.Space)
                {
                    this.InsertSpace(node, true);
                }
            }
            else
            {
                var prevToken = this.GetNonOptimizableTokenBefore(node);

                if (prevToken != null &&
                    prevToken.Type != TokenType.Newline &&
                    prevToken.Type != TokenType.Space &&
                    prevToken.Type != TokenType.Symbol)
                {
                    this.InsertSpace(node, false);
                }

                var nextToken = this.GetNonOptimizableTokenAfter(node);

                if (nextToken != null &&
                    nextToken.Type != TokenType.Space &&
                    nextToken.Type != TokenType.Newline &&
                    nextToken.Type != TokenType.Symbol)
                {
                    this.InsertSpace(node, false);
                }
            }
        }

        /// <summary>
        /// Inserts the space.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <param name="before">if set to <c>true</c> [before].</param>
        /// <param name="spaceCount">The space count.</param>
        private void InsertSpace(LinkedListNode<TokenBase> node, bool before, int spaceCount = 1)
        {
            if (before)
            {
                var newNode =
                    new LinkedListNode<TokenBase>(
                        new SpaceToken(node.Previous != null ? node.Previous.Value.Location : null) {SpaceCount = spaceCount});

                this.tokens.AddBefore(
                    node,
                    newNode);
            }
            else
            {
                var newNode =
                    new LinkedListNode<TokenBase>(
                        new SpaceToken(node.Value.Location) {SpaceCount = spaceCount});

                this.tokens.AddAfter(
                    node,
                    newNode);
            }
        }

        /// <summary>
        /// Determines whether tokesn have space before the specified node].
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// <c>true</c> if tokens list has space before the specified node; otherwise, <c>false</c>.
        /// </returns>
        private bool HasSpaceBefore(LinkedListNode<TokenBase> node)
        {
            TokenBase prevT = this.GetNonOptimizableTokenBefore(node);

            return prevT == null || prevT.Type == TokenType.Space || prevT.Type == TokenType.Newline;
        }

        /// <summary>
        /// Determines whether tokesn have space after the specified node].
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// <c>true</c> if tokens list has space after the specified node; otherwise, <c>false</c>.
        /// </returns>
        private bool HasSpaceAfter(LinkedListNode<TokenBase> node)
        {
            TokenBase nextT = this.GetNonOptimizableTokenAfter(node);

            return nextT == null || nextT.Type == TokenType.Space || nextT.Type == TokenType.Newline;
        }

        /// <summary>
        /// Gets the non optimizable token before.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>Token</returns>
        private TokenBase GetNonOptimizableTokenBefore(LinkedListNode<TokenBase> node)
        {
            while (node.Previous != null)
            {
                node = node.Previous;

                switch (node.Value.Type)
                {
                    case TokenType.Keyword:
                    case TokenType.Symbol:
                    case TokenType.StrToken:
                    case TokenType.NumToken:
                    case TokenType.IdentifierToken:
                    case TokenType.Space:
                        return node.Value;
                    case TokenType.Chunk:
                        return ((ChunkToken)node.Value).LastToken;
                    case TokenType.Newline:
                        if (!this.IsOptimized)
                        {
                            return node.Value;
                        }
                        break;
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the non optimizable token after.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>Token</returns>
        private TokenBase GetNonOptimizableTokenAfter(LinkedListNode<TokenBase> node)
        {
            while (node.Next != null)
            {
                node = node.Next;

                switch (node.Value.Type)
                {
                    case TokenType.Keyword:
                    case TokenType.Symbol:
                    case TokenType.StrToken:
                    case TokenType.NumToken:
                    case TokenType.IdentifierToken:
                    case TokenType.Space:
                        return node.Value;
                    case TokenType.Chunk:
                        return ((ChunkToken)node.Value).FirstToken;
                    case TokenType.Newline:
                        if (!this.IsOptimized)
                        {
                            return node.Value;
                        }
                        break;
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the new line string.
        /// </summary>
        /// <param name="scopeDepth">The scope depth.</param>
        /// <returns>stringified version of the line.</returns>
        private string GetNewLineString(int scopeDepth)
        {
            if (!this.IsOptimized)
            {
                StringBuilder strBuilder = new StringBuilder();

                strBuilder.AppendLine();
                scopeDepth *= 2;

                for (int i = 0; i < scopeDepth; i++)
                {
                    strBuilder.Append(' ');
                }

                return strBuilder.ToString();
            }

            return string.Empty;
        }
    }
}
