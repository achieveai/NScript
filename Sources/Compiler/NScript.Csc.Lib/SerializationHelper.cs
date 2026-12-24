namespace NScript.Csc.Lib
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using JsCsc.Lib.Serialization;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Symbols;
    using Microsoft.CodeAnalysis.CSharp.Syntax;
    using Microsoft.CodeAnalysis.Symbols;
    using Microsoft.CodeAnalysis.Emit;
    using Microsoft.CodeAnalysis.Operations;
    using NScript.Utils;

    public static class SerializationHelper
    {
        internal const string UnsupportedInterpolationMessage =
            "Alignment and format in an interpolated string hole are not supported. Format the value yourself, for example with ToString.";

        private static readonly DiagnosticDescriptor unsupportedInterpolation = new DiagnosticDescriptor(
            "NSC0169",
            "Unsupported interpolated string hole",
            UnsupportedInterpolationMessage,
            "NScript",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        private static readonly DiagnosticDescriptor unsupportedPattern = new DiagnosticDescriptor(
            "NSC0170",
            "Unsupported pattern",
            "Positional patterns are not supported. Test the members yourself, for example with a property pattern or in a 'when' clause.",
            "NScript",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        private static readonly DiagnosticDescriptor unsupportedListPattern = new DiagnosticDescriptor(
            "NSC0170",
            "Unsupported pattern",
            "This list pattern is not supported. A list pattern reads an array, a string or a type with an int indexer, and a slice such as '.. var rest' can only capture part of an array or a string.",
            "NScript",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        // Walking a tree costs a good part of parsing it; most files have no interpolated string or pattern.
        private static readonly Regex mayBeUnsupported = new Regex(@"\$|(?<![\p{L}_])(is|switch)\b", RegexOptions.CultureInvariant);

        /// <summary>
        /// Errors for holes such as {n:X2} and {n,5}, for positional patterns such as (1, 2) and for
        /// list patterns that BoundAstToAstBase cannot read, except in calls that the serializer omits.
        /// Then errors for [JsonType] records that have no JSON form.
        /// </summary>
        public static IEnumerable<Diagnostic> GetUnsupportedSyntax(Compilation compilation)
            => compilation.SyntaxTrees
                .Where(tree => mayBeUnsupported.IsMatch(tree.GetText().ToString()))
                .SelectMany(tree => tree.GetRoot().DescendantNodes(node => GetPatternError(node, compilation) == null))
                .Select(node => (node, descriptor: GetError(node, compilation)))
                .Where(item => item.descriptor != null)
                .Select(item => (item.node, error: Diagnostic.Create(item.descriptor, item.node.GetLocation())))
                .Concat(JsonRecordDiagnostics.Get(compilation))
                .Where(item => !item.node.Ancestors().Any(node => IsOmittedCall(node, compilation)))

                // Error recovery can build a pattern from broken code; the syntax error says more.
                .Where(item => item.node.SyntaxTree.GetDiagnostics().All(diag => diag.Severity != DiagnosticSeverity.Error))
                .Select(item => item.error);

        private static DiagnosticDescriptor GetError(SyntaxNode node, Compilation compilation)
            => node is InterpolationSyntax hole && (hole.AlignmentClause != null || hole.FormatClause != null)
                ? unsupportedInterpolation
                : GetPatternError(node, compilation);

        // A property pattern is supported; a positional one, as in `(1, 2)` or `Point(1, 2)`, is not.
        private static DiagnosticDescriptor GetPatternError(SyntaxNode node, Compilation compilation)
            => node switch
            {
                RecursivePatternSyntax { PositionalPatternClause: not null } => unsupportedPattern,
                VarPatternSyntax { Designation: ParenthesizedVariableDesignationSyntax } => unsupportedPattern,
                ListPatternSyntax list when !CanReadList(list, compilation) => unsupportedListPattern,
                _ => null,
            };

        // The receivers BoundAstToAstBase.VisitListPattern reads. Elements come through an int indexer,
        // not a this[Index] one. A slice with a pattern is GetSubArray or Substring: another type's
        // Slice(int, int) may be NativeArray's JS slice(start, end), which reads a length as an end.
        private static bool CanReadList(ListPatternSyntax list, Compilation compilation)
        {
            if (!(compilation.GetSemanticModel(list.SyntaxTree).GetOperation(list) is IListPatternOperation operation))
            {
                return false;
            }

            var input = operation.NarrowedType;
            var isArray = input is IArrayTypeSymbol { IsSZArray: true };
            var hasIntIndexer = operation.IndexerSymbol is IPropertySymbol { Parameters: { Length: 1 } parameters }
                && parameters[0].Type.SpecialType == SpecialType.System_Int32;

            return (isArray || hasIntIndexer)
                && operation.Patterns
                    .OfType<ISlicePatternOperation>()
                    .All(slice => slice.Pattern is null or IDiscardPatternOperation
                        || isArray
                        || input.SpecialType == SpecialType.System_String);
        }

        // The syntax form of BoundAstToAstBase.IsOmittedCall.
        private static bool IsOmittedCall(SyntaxNode node, Compilation compilation)
            => node switch
            {
                InvocationExpressionSyntax call
                    => compilation.GetSemanticModel(call.SyntaxTree).GetSymbolInfo(call).Symbol is IMethodSymbol method
                        && method.GetSymbol().CallsAreOmitted(call.SyntaxTree),
                ConditionalAccessExpressionSyntax access => IsOmittedCall(access.WhenNotNull, compilation),
                _ => false,
            };

        public static Dictionary<IMethodSymbol, MethodBody> ExpressionVisitMap(
            CSharpCompilation compilation,
            string outputPath,
            string moduleName,
            string runtimeMetadataVersion = null)
        {
            var emitOptions = new EmitOptions(
                debugInformationFormat: DebugInformationFormat.Pdb,
                fileAlignment: 512,
                subsystemVersion: SubsystemVersion.None,
                runtimeMetadataVersion: runtimeMetadataVersion,
                tolerateErrors: false,
                includePrivateMembers: true);

            var outputStream = File.Open(
                Path.Combine(outputPath, moduleName),
                FileMode.OpenOrCreate,
                FileAccess.ReadWrite);

            var outputPdbStream = File.Open(
                Path.Combine(outputPath, Path.GetFileNameWithoutExtension(moduleName) + ".pdb"),
                FileMode.OpenOrCreate,
                FileAccess.ReadWrite);

            try
            {
                var (resources, rv) = InjectIntoCompilation(compilation);
                var result = compilation.Emit(
                    outputStream,
                    pdbStream: outputPdbStream,
                    options: emitOptions,
                    manifestResources: resources);

                var errors = result
                    .Diagnostics
                    .Where(diag => diag.Severity == DiagnosticSeverity.Error)
                    .ToArray();

                if (result.Success)
                { return rv; }
                else
                {
                    return null;
                }
            }
            finally
            {
                outputStream.Close();
                outputPdbStream.Close();
            }
        }

        public static (ResourceDescription[], Dictionary<IMethodSymbol, MethodBody>) InjectIntoCompilation(
            CSharpCompilation compilation)
        {
            var context = new SerializationContext(
                new SymbolSerializer(),
                compilation);

            var rv = new Dictionary<IMethodSymbol, MethodBody>();
            compilation.OnBoundExpressionGenerated = (methodSymbol, boundBody, initializers) =>
            {
                // WI-93: Skip method bodies that already carry binding errors.
                // Roslyn still invokes this callback on error-bearing trees, but
                // walking them surfaces ErrorTypeSymbol / similar shapes that the
                // serializer can't model. Throwing here short-circuits
                // Compilation.Emit before it can return its CS-coded diagnostics
                // — the process crashes instead of producing a clean error.
                // Returning early lets Roslyn's normal diagnostic flow run.
                // HasErrors is set only for error-severity nodes (not warnings),
                // and Emit will still return result.Success == false so the
                // caller sees the failure.
                if ((boundBody != null && boundBody.HasErrors) ||
                    (initializers != null && initializers.HasErrors))
                {
                    if (CompilerLog.IsEnabled)
                    {
                        CompilerLog.ForComponent("Csc.Serialization").Debug(
                            "BoundBodySkippedHasErrors {Method}",
                            methodSymbol?.ToDisplayString());
                    }
                    return;
                }

                // C# 14 extension members arrive as members of the hidden
                // extension grouping type; key them by their implementation.
                methodSymbol = BoundAstToAstBase.ToExtensionImplementation(methodSymbol);

                var serializer = new BoundAstToAstBase();
                var methodBody =
                    serializer.GetMethodBody(
                        methodSymbol,
                        boundBody,
                        initializers,
                        context);
                lock (rv)
                {
                    rv.Add(
                        (IMethodSymbol)((ISymbolInternal)methodSymbol).GetISymbol(),
                        methodBody);
                }

                if (CompilerLog.IsEnabled)
                {
                    CompilerLog.ForComponent("Csc.Serialization").Debug(
                        "BoundBodyCaptured {Method}",
                        methodSymbol?.ToDisplayString());
                }
            };

            var astResource = new ResourceDescription(
                "$$BstInfo$$",
                () =>
                {
                    AddRecordMembers(compilation, context, rv);
                    if (CompilerLog.IsEnabled)
                    {
                        CompilerLog.ForComponent("Csc.Serialization").Information(
                            "BstInfoResourceWritten MethodCount={MethodCount}",
                            rv.Count);
                    }
                    return ToAstStream(context, rv);
                },
                true);

            var srcResource = new ResourceDescription(
                "$$SrcInfo$$",
                () => ToSrcInfoStream(compilation),
                false);

            return (new ResourceDescription[] { astResource, srcResource }, rv);

            /*
            var astJResource = new ResourceDescription(
                "$$JstInfo$$",
                () => ToAstJStream(context, rv),
                true);

            return (new ResourceDescription[] { astJResource, astResource }, rv);
            */
        }

        /// <summary>
        /// Adds the bodies of the members Roslyn writes for a record, such as <c>ToString</c> and
        /// <c>Equals</c>. Roslyn builds these already lowered and never passes them to
        /// OnBoundExpressionGenerated, so they are generated again here. This runs while the
        /// resource is written, after Roslyn has reported any errors in them.
        /// </summary>
        private static void AddRecordMembers(
            CSharpCompilation compilation,
            SerializationContext context,
            Dictionary<IMethodSymbol, MethodBody> methodMaps)
        {
            foreach (var type in GetSourceTypes(compilation.SourceModule.GlobalNamespace))
            {
                // The converter writes a JSON record's members itself (ADR 0027); it never runs these.
                if ((!type.IsRecord && !type.IsRecordStruct)
                    || JsonRecordDiagnostics.IsJsonRecord((ITypeSymbol)((ISymbolInternal)type).GetISymbol()))
                {
                    continue;
                }

                var state = new TypeCompilationState(type, compilation, moduleBuilderOpt: null);
                foreach (var method in type.GetMembers().OfType<MethodSymbol>())
                {
                    // The accessors of an event without a body are lowered too, but the converter
                    // writes those itself, as it does for a class.
                    if (method.SynthesizesLoweredBoundBody
                        && !method.IsAbstract
                        && method.MethodKind is not (MethodKind.EventAdd or MethodKind.EventRemove))
                    {
                        method.GenerateMethodBody(state, Microsoft.CodeAnalysis.CSharp.BindingDiagnosticBag.Discarded);
                    }
                }

                if (state.SynthesizedMethods != null)
                {
                    foreach (var item in state.SynthesizedMethods)
                    {
                        methodMaps[(IMethodSymbol)((ISymbolInternal)item.Method).GetISymbol()] =
                            new BoundAstToAstBase().GetMethodBody(item.Method, item.Body, null, context);
                    }
                }

                state.Free();
            }
        }

        private static IEnumerable<NamedTypeSymbol> GetSourceTypes(NamespaceOrTypeSymbol container)
            => container.GetMembers()
                .OfType<NamespaceOrTypeSymbol>()
                .SelectMany(member => member is NamedTypeSymbol type
                    ? GetSourceTypes(type).Prepend(type)
                    : GetSourceTypes(member));

        private static Stream ToAstJStream(
            SerializationContext context,
            Dictionary<IMethodSymbol, MethodBody> methodMaps)
        {
            var fullAst = new FullAst
            {
                Methods = new List<MethodBody>(methodMaps.Values),
                TypeInfo = context.SymbolSerializer.GetTypesInfo()
            };

            var memStream = new MemoryStream();
            Serializer.Serialize(memStream, fullAst, Serializer.SerializationKind.Json);

            memStream.Position = 0;
            return memStream;
        }

        /// <summary>
        /// Writes which source files the assembly came from and which files declare each type,
        /// so a build session can tell which types a recompile changed. One line per item:
        /// <c>O\t&lt;options&gt;</c> with the options that change code without changing a file
        /// (defines, language version, optimization, overflow checks, unsafe, platform,
        /// nullable), then <c>F\t&lt;path&gt;\t&lt;checksum hex&gt;</c> per syntax tree, in
        /// compilation order, then <c>T\t&lt;Cecil full name&gt;\t&lt;file indexes, comma
        /// separated&gt;</c> per source type.
        /// </summary>
        private static Stream ToSrcInfoStream(CSharpCompilation compilation)
        {
            var text = new System.Text.StringBuilder();
            var parseOptions = compilation.SyntaxTrees.FirstOrDefault()?.Options as CSharpParseOptions;
            var options = compilation.Options;
            text.Append("O\t")
                .Append(string.Join(";", parseOptions?.PreprocessorSymbolNames ?? Enumerable.Empty<string>()))
                .Append('|').Append(parseOptions?.LanguageVersion)
                .Append('|').Append(options.OptimizationLevel)
                .Append('|').Append(options.CheckOverflow)
                .Append('|').Append(options.AllowUnsafe)
                .Append('|').Append(options.Platform)
                .Append('|').Append(options.NullableContextOptions)
                .Append('\n');

            var fileIndex = new Dictionary<SyntaxTree, int>();
            foreach (var tree in compilation.SyntaxTrees)
            {
                fileIndex[tree] = fileIndex.Count;
                text.Append("F\t")
                    .Append(tree.FilePath)
                    .Append('\t')
                    .Append(System.Convert.ToHexString(tree.GetText().GetChecksum().AsSpan()))
                    .Append('\n');
            }

            void AddTypes(IEnumerable<INamedTypeSymbol> types, string prefix)
            {
                foreach (var type in types)
                {
                    var fullName = prefix + type.MetadataName;
                    var files = type.DeclaringSyntaxReferences
                        .Select(reference => fileIndex.TryGetValue(reference.SyntaxTree, out var index) ? index : -1)
                        .Where(index => index >= 0)
                        .Distinct()
                        .OrderBy(index => index);
                    text.Append("T\t")
                        .Append(fullName)
                        .Append('\t')
                        .Append(string.Join(",", files))
                        .Append('\n');
                    AddTypes(type.GetTypeMembers(), fullName + "/");
                }
            }

            void AddNamespace(INamespaceSymbol ns)
            {
                var prefix = ns.IsGlobalNamespace ? string.Empty : ns.ToDisplayString() + ".";
                AddTypes(ns.GetTypeMembers(), prefix);
                foreach (var child in ns.GetNamespaceMembers())
                {
                    AddNamespace(child);
                }
            }

            AddNamespace(((Compilation)compilation).Assembly.GlobalNamespace);
            return new MemoryStream(new System.Text.UTF8Encoding(false).GetBytes(text.ToString()));
        }

        private static Stream ToAstStream(
            SerializationContext context,
            Dictionary<IMethodSymbol, MethodBody> methodMaps)
        {
            var fullAst = new FullAst
            {
                Methods = new List<MethodBody>(methodMaps.Values),
                TypeInfo = context.SymbolSerializer.GetTypesInfo()
            };

            var memStream = new MemoryStream();
            Serializer.Serialize(memStream, fullAst, Serializer.SerializationKind.NetSerializer);
            memStream.Position = 0;
            return memStream;
        }
    }
}
