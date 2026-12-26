using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using NScript.CLR;
using NScript.Converter.TypeSystemConverter;
using NScript.JST;
using NScript.RazorSkin.TemplateIR;
using NScript.Utils;
using Serilog;

namespace NScript.RazorSkin.CodeGen
{
    internal sealed class RazorSubControlDiagnosticException : InvalidOperationException
    {
        internal RazorSubControlDiagnosticException(Location location, string message)
            : base(message)
        {
            Location = location;
        }

        internal Location Location { get; }
    }

    /// <summary>
    /// Generates proper JST (JavaScript Syntax Tree) nodes for Razor skin templates,
    /// mirroring the pattern used by XwmlParser's SkinCodeGenerator. This ensures that
    /// all identifier references participate in NScript's scope-based minification system,
    /// preventing "function not defined" errors at runtime.
    /// </summary>
    public class RazorSkinJSTGenerator
    {
        private static ILogger Log => RazorSkinCompiler.Logger;

        private readonly SkinTemplateNode _ir;
        private readonly RuntimeScopeManager _scopeManager;
        private readonly ClrContext _clrContext;
        private readonly Dictionary<string, IIdentifier> _resolvedIdentifiers;
        private readonly Dictionary<string, IList<IIdentifier>> _resolvedTypeIdentifiers;
        private readonly RazorKnownTypes _knownTypes;
        private readonly CecilTypeHelper _typeHelper;

        // Topology reference for marker path computation
        private GraphTopology _topology;

        // Scope for the factory function body (has "skinFactory" and "doc" parameters)
        private IdentifierScope _factoryScope;

        // Scope identifiers created during generation
        private SimpleIdentifier _factoryMethodIdentifier;
        private SimpleIdentifier _skinStorageVariable;
        private SimpleIdentifier _getterMethodIdentifier;
        private IIdentifier _tmplStoreIdentifier;
        private IIdentifier _domStoreIdentifier;
        private IIdentifier _htmlRootIdentifier;
        private IIdentifier _objStorageIdentifier;

        // Data index into Razor's per-document store (doc.razorStore): unique across Razor's
        // templates. XWML keeps its own store, so its indices never collide with these.
        private readonly int _dataIndex;

        /// <summary>
        /// Optional CSS manager for templates with @styles directives.
        /// When set, class names in HTML output are replaced with minified versions.
        /// </summary>
        private readonly RazorCssManager _cssManager;

        /// <summary>Where the graph emitter records each accessor it inlined as the field. May be null.</summary>
        private readonly List<(TypeDefinition Type, PropertyDefinition Property, FieldDefinition Field, bool Setter)> _inlinedGetters;

        /// <summary>
        /// Pre-created getter identifier from Initialize(), so GetOverwrite can reference
        /// the same identifier that the getter function is registered under.
        /// </summary>
        private readonly IIdentifier _preCreatedGetterIdentifier;

        /// <summary>
        /// Live patch emit (<see cref="NScript.Converter.LiveSkinHook"/>): the factory keeps what
        /// it made, and the storage variable's line re-skins the open controls when a patch runs it.
        /// </summary>
        private readonly bool _liveHook;

        /// <summary>A patch's names: the factory, storage variable and tmplStore the bundle has. Null: new names.</summary>
        private readonly TemplateNames _keptNames;

        /// <summary>True when a control's [Skin] getter names a Razor .skin.cshtml template.</summary>
        private readonly Func<PropertyDefinition, bool> _isRazorSkinGetter;

        /// <summary>A template's names in the bundle, kept so a patch writes the same ones.</summary>
        public sealed class TemplateNames
        {
            public SimpleIdentifier Factory { get; set; }

            public SimpleIdentifier Storage { get; set; }

            public IIdentifier TmplStore { get; set; }
        }

        /// <summary>The names <see cref="Generate"/> wrote.</summary>
        public TemplateNames Names => new TemplateNames
        {
            Factory = _factoryMethodIdentifier,
            Storage = _skinStorageVariable,
            TmplStore = _tmplStoreIdentifier,
        };

        public RazorSkinJSTGenerator(
            SkinTemplateNode ir,
            RuntimeScopeManager scopeManager,
            ClrContext clrContext,
            Dictionary<string, IIdentifier> resolvedIdentifiers,
            Dictionary<string, IList<IIdentifier>> resolvedTypeIdentifiers,
            RazorKnownTypes knownTypes,
            int dataIndex,
            IIdentifier preCreatedGetterIdentifier = null,
            RazorCssManager cssManager = null,
            List<(TypeDefinition Type, PropertyDefinition Property, FieldDefinition Field, bool Setter)> inlinedGetters = null,
            bool liveHook = false,
            TemplateNames keptNames = null,
            Func<PropertyDefinition, bool> isRazorSkinGetter = null)
        {
            _isRazorSkinGetter = isRazorSkinGetter;
            _liveHook = liveHook;
            _keptNames = keptNames;
            _inlinedGetters = inlinedGetters;
            _ir = ir;
            _scopeManager = scopeManager;
            _clrContext = clrContext;
            _resolvedIdentifiers = resolvedIdentifiers;
            _resolvedTypeIdentifiers = resolvedTypeIdentifiers;
            _knownTypes = knownTypes;
            _typeHelper = new CecilTypeHelper(clrContext);
            _preCreatedGetterIdentifier = preCreatedGetterIdentifier;
            _dataIndex = dataIndex;
            _cssManager = cssManager;
        }

        /// <summary>
        /// Returns a non-null <see cref="Location"/> anchored at the originating
        /// <c>.skin.cshtml</c> template. Uses the root <see cref="SkinTemplateNode.Location"/>
        /// wired by <c>TemplateIRBuilder</c>; falls back to a line 1 anchor on
        /// <c>TemplateName</c> so the source map always traces generated JST back
        /// to the template file rather than reporting null positions (which would
        /// drop the mapping entry entirely per V3 source-map semantics).
        /// The <c>_ir</c> field is populated by the ctor and <c>_ir.TemplateName</c>
        /// is always set by <c>TemplateIRBuilder</c>, so no null-defensive branches
        /// are needed — callers always hit this after <see cref="Generate"/> starts.
        /// </summary>
        private Location GetTemplateLocation()
        {
            return _ir.Location ?? new Location(_ir.TemplateName, 1, 0);
        }

        /// <summary>
        /// Generates a list of JST statements representing the complete template output:
        /// 1. tmplStore declaration
        /// 2. Factory function
        /// 3. Storage variable (TemplateName_var = null)
        /// 4. Getter function
        /// </summary>
        public List<Statement> Generate()
        {
            var statements = new List<Statement>();

            // Create the factory function scope with parameters "skinFactory" and "doc"
            _factoryScope = new IdentifierScope(
                _scopeManager.Scope,
                new string[] { "skinFactory", "doc" },
                false);

            // Create scope identifiers for template-level names
            _factoryMethodIdentifier = _keptNames?.Factory
                ?? SimpleIdentifier.CreateScopeIdentifier(
                    _scopeManager.Scope,
                    _ir.TemplateName + "_factory",
                    false);

            _skinStorageVariable = _keptNames?.Storage
                ?? SimpleIdentifier.CreateScopeIdentifier(
                    _scopeManager.Scope,
                    _ir.TemplateName + "_var",
                    false);

            // Use pre-created identifier if available (from Initialize), otherwise create new
            _getterMethodIdentifier = (_preCreatedGetterIdentifier as SimpleIdentifier)
                ?? SimpleIdentifier.CreateScopeIdentifier(
                    _scopeManager.Scope,
                    _ir.TemplateName,
                    false);

            // Create the tmplStore variable — use a scope identifier like XWML's GetGlobalStateVariable
            _tmplStoreIdentifier = _keptNames?.TmplStore
                ?? SimpleIdentifier.CreateScopeIdentifier(
                    _scopeManager.Scope,
                    _ir.TemplateName + "_tmplStore",
                    false);

            // Local variables within factory scope
            _domStoreIdentifier = SimpleIdentifier.CreateScopeIdentifier(
                _factoryScope, "domStore", false);
            _htmlRootIdentifier = SimpleIdentifier.CreateScopeIdentifier(
                _factoryScope, "htmlRoot", false);
            _objStorageIdentifier = SimpleIdentifier.CreateScopeIdentifier(
                _factoryScope, "objStorage", false);

            // Resolve sub-control attributes (TagName, DomAttributes) via Cecil
            // Must happen before CollectHtmlWithPathsPublic which reads SubControlNode.TagName
            ResolveSubControlAttributes(_ir.Children, FindTypeDefinition(_ir.ModelTypeName));
            if (_clrContext != null)
                ValidateReservedSlotTag(_ir.Children, _clrContext.GetTypes());

            // Marker indices are assigned by the topology builder and used by the
            // HTML collector for stable sub-control host lookup.
            var topology = GraphTopologyBuilder.Build(_ir);
            _topology = topology;

            // Collect bindings, events, and HTML content
            var bindings = RazorSkinCodeGenerator.CollectBindingsPublic(_ir.Children);
            var events = RazorSkinCodeGenerator.CollectEventsPublic(_ir.Children);
            var elementPaths = new List<List<int>>();
            var eventPaths = new List<List<int>>();
            var htmlContent = RazorSkinCodeGenerator.CollectHtmlWithPathsPublic(
                _ir.Children, events, elementPaths, eventPaths);

            // Replace CSS class names with minified versions when @styles are active
            if (_cssManager != null && _cssManager.HasStylesheets)
            {
                htmlContent = ReplaceCssClassNamesInHtml(htmlContent);
            }

            var templateLocation = GetTemplateLocation();

            // 1. tmplStore = new Array(1)
            statements.Add(
                ExpressionStatement.CreateAssignmentExpression(
                    new IdentifierExpression(_tmplStoreIdentifier, _scopeManager.Scope),
                    new MethodCallExpression(
                        templateLocation,
                        _scopeManager.Scope,
                        new IdentifierExpression(
                            RawNameIdentifier.Create(_scopeManager.Scope, "Array"),
                            _scopeManager.Scope),
                        new NumberLiteralExpression(_scopeManager.Scope, 1))));

            // 2. Factory function
            var factoryStatements = BuildFactoryBody(
                bindings, events, htmlContent, elementPaths, eventPaths, topology);

            var factoryFunction = new FunctionExpression(
                templateLocation,
                _scopeManager.Scope,
                _factoryScope,
                _factoryScope.ParameterIdentifiers,
                _factoryMethodIdentifier);

            factoryFunction.AddStatements(factoryStatements);

            statements.Add(
                new ExpressionStatement(
                    templateLocation,
                    _scopeManager.Scope,
                    factoryFunction));

            // 3. Storage variable: TemplateName_var = null, or with the live hook its re-skin
            statements.Add(
                _liveHook
                    ? NScript.Converter.LiveSkinHook.CreateReskin(
                        _scopeManager.Scope,
                        GetResolvedIdentifier("DocStorageGetter"),
                        _skinStorageVariable,
                        _factoryMethodIdentifier,
                        _dataIndex.ToString(),
                        _ir.TemplateName)
                    : ExpressionStatement.CreateAssignmentExpression(
                        new IdentifierExpression(_skinStorageVariable, _scopeManager.Scope),
                        new NullLiteralExpression(_scopeManager.Scope)));

            // 4. Getter function
            statements.Add(BuildGetterFunction());

            Log.Debug("RazorSkinJSTGenerator produced {StatementCount} JST statements for template {TemplateName}",
                statements.Count, _ir.TemplateName);

            return statements;
        }

        /// <summary>
        /// Builds the factory function body statements.
        /// </summary>
        private List<Statement> BuildFactoryBody(
            List<ExpressionBindingNode> bindings,
            List<EventNode> events,
            string htmlContent,
            List<List<int>> elementPaths,
            List<List<int>> eventPaths,
            GraphTopology topology)
        {
            var stmts = new List<Statement>();
            var templateLocation = GetTemplateLocation();

            // Get the "doc" parameter identifier
            IIdentifier docParam = _factoryScope.ParameterIdentifiers[1];

            // Resolve DocStorageGetter identifier
            IIdentifier docStorageGetterId = GetResolvedIdentifier("DocStorageGetter");

            // Build the if-block: if (!(domStore = DocStorageGetter(doc))[0]) { ... }
            Expression checkStateInitialized =
                new UnaryExpression(
                    templateLocation,
                    _factoryScope,
                    UnaryOperator.LogicalNot,
                    new IndexExpression(
                        null,
                        _factoryScope,
                        new BinaryExpression(
                            null,
                            _factoryScope,
                            BinaryOperator.Assignment,
                            new IdentifierExpression(_domStoreIdentifier, _factoryScope),
                            new MethodCallExpression(
                                null,
                                _factoryScope,
                                new IdentifierExpression(docStorageGetterId, _factoryScope),
                                new IdentifierExpression(docParam, _factoryScope))),
                        new NumberLiteralExpression(_factoryScope, _dataIndex)));

            var initStatements = new List<Statement>();

            // domStore[0] = doc.createElement("div")
            initStatements.Add(
                ExpressionStatement.CreateAssignmentExpression(
                    new IndexExpression(
                        null,
                        _factoryScope,
                        new IdentifierExpression(_domStoreIdentifier, _factoryScope),
                        new NumberLiteralExpression(_factoryScope, _dataIndex)),
                    new MethodCallExpression(
                        null,
                        _factoryScope,
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(docParam, _factoryScope),
                            new StringLiteralExpression(_factoryScope, "createElement")),
                        new StringLiteralExpression(_factoryScope, "div"))));

            // domStore[0].innerHTML = "<html content>"
            initStatements.Add(
                ExpressionStatement.CreateAssignmentExpression(
                    new IndexExpression(
                        null,
                        _factoryScope,
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(_domStoreIdentifier, _factoryScope),
                            new NumberLiteralExpression(_factoryScope, _dataIndex)),
                        new StringLiteralExpression(_factoryScope, "innerHTML")),
                    new StringLiteralExpression(_factoryScope, htmlContent)));

            // tmplStore[dataIndex] = tmplStore[dataIndex] ? tmplStore[dataIndex] : graphDescriptor
            var graphEmitter = new GraphDescriptorJSTEmitter(
                topology, _factoryScope, _scopeManager, _knownTypes,
                _clrContext, _ir.ModelTypeName, _resolvedTypeIdentifiers,
                cssManager: _cssManager,
                usingNamespaces: _ir.UsingNamespaces,
                fallbackLocation: GetTemplateLocation(),
                controlTypeName: _ir.ControlTypeName,
                inlinedGetters: _inlinedGetters);
            var graphDescriptorExpr = graphEmitter.Emit();

            initStatements.Add(
                ExpressionStatement.CreateAssignmentExpression(
                    new IndexExpression(
                        null,
                        _factoryScope,
                        new IdentifierExpression(_tmplStoreIdentifier, _factoryScope),
                        new NumberLiteralExpression(_factoryScope, _dataIndex)),
                    new ConditionalOperatorExpression(
                        null,
                        _factoryScope,
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(_tmplStoreIdentifier, _factoryScope),
                            new NumberLiteralExpression(_factoryScope, _dataIndex)),
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(_tmplStoreIdentifier, _factoryScope),
                            new NumberLiteralExpression(_factoryScope, _dataIndex)),
                        graphDescriptorExpr)));

            // Wrap in if block
            stmts.Add(
                new IfBlockStatement(
                    templateLocation,
                    _factoryScope,
                    checkStateInitialized,
                    new ScopeBlock(templateLocation, _factoryScope, initStatements),
                    null));

            // htmlRoot = domStore[0].cloneNode(true)
            stmts.Add(
                ExpressionStatement.CreateAssignmentExpression(
                    new IdentifierExpression(_htmlRootIdentifier, _factoryScope),
                    new MethodCallExpression(
                        null,
                        _factoryScope,
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IndexExpression(
                                null,
                                _factoryScope,
                                new IdentifierExpression(_domStoreIdentifier, _factoryScope),
                                new NumberLiteralExpression(_factoryScope, _dataIndex)),
                            new StringLiteralExpression(_factoryScope, "cloneNode")),
                        new BooleanLiteralExpression(_factoryScope, true))));

            // objStorage = new Array(totalSlots)
            // The topology assigns element indices for ALL element types:
            // DomTarget (text span markers + attr-bound elements), Events, Gate markers, Collection markers
            int totalSlots = topology.TotalElemSlots;
            if (totalSlots > 0)
            {
                stmts.Add(
                    ExpressionStatement.CreateAssignmentExpression(
                        new IdentifierExpression(_objStorageIdentifier, _factoryScope),
                        new NewArrayExpression(
                            null,
                            _factoryScope,
                            new NumberLiteralExpression(_factoryScope, totalSlots))));
            }
            else
            {
                // Empty array for templates with no bindings
                stmts.Add(
                    ExpressionStatement.CreateAssignmentExpression(
                        new IdentifierExpression(_objStorageIdentifier, _factoryScope),
                        new InlineNewArrayInitialization(null, _factoryScope, new List<Expression>())));
            }

            IIdentifier getElementFromPathId = GetResolvedIdentifier(
                "Sunlight__Framework__UI__Helpers__SkinBinderHelper__GetElementFromPath");

            // Elements inside gate branches don't exist in static HTML — they're resolved
            // at runtime when the gate renders its template. Skip their objStorage entries.
            var gatedElemIndices = topology.GetGatedElemIndices();

            // Assign element references for DomTargets using computed element paths.
            // elementPaths holds one path per static (non-gated) binding, in document order;
            // DomTargets also lists gated targets, so pair the two with separate cursors.
            var staticDomTargets = topology.DomTargets
                .Where(d => !gatedElemIndices.Contains(d.ElemIdx))
                .ToList();
            if (staticDomTargets.Count != elementPaths.Count)
            {
                throw new InvalidOperationException(
                    $"Template {_ir.TemplateName}: {staticDomTargets.Count} static DOM targets but "
                    + $"{elementPaths.Count} element paths; binding placeholders are out of step.");
            }

            for (int i = 0; i < staticDomTargets.Count; i++)
            {
                int elemIdx = staticDomTargets[i].ElemIdx;
                var path = elementPaths[i];
                var pathElements = new List<Expression>();
                foreach (var p in path)
                    pathElements.Add(new NumberLiteralExpression(_factoryScope, p));

                stmts.Add(
                    ExpressionStatement.CreateAssignmentExpression(
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(_objStorageIdentifier, _factoryScope),
                            new NumberLiteralExpression(_factoryScope, elemIdx)),
                        new MethodCallExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(getElementFromPathId, _factoryScope),
                            new IdentifierExpression(_htmlRootIdentifier, _factoryScope),
                            new InlineNewArrayInitialization(
                                null,
                                _factoryScope,
                                pathElements))));
            }

            // Assign element references for gate markers.
            // Skip nested gate markers — they're inside a parent gate's template
            // and will be resolved at runtime when the parent gate renders.
            foreach (var gate in topology.Gates)
            {
                if (gatedElemIndices.Contains(gate.MarkerIdx)) continue;

                stmts.Add(
                    ExpressionStatement.CreateAssignmentExpression(
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(_objStorageIdentifier, _factoryScope),
                            new NumberLiteralExpression(_factoryScope, gate.MarkerIdx)),
                        new MethodCallExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(getElementFromPathId, _factoryScope),
                            new IdentifierExpression(_htmlRootIdentifier, _factoryScope),
                            BuildGateMarkerPath(htmlContent, gate))));
            }

            // Assign element references for collection markers (same pattern as gates)
            foreach (var coll in topology.Collections)
            {
                if (gatedElemIndices.Contains(coll.MarkerIdx)) continue;

                stmts.Add(
                    ExpressionStatement.CreateAssignmentExpression(
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(_objStorageIdentifier, _factoryScope),
                            new NumberLiteralExpression(_factoryScope, coll.MarkerIdx)),
                        new MethodCallExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(getElementFromPathId, _factoryScope),
                            new IdentifierExpression(_htmlRootIdentifier, _factoryScope),
                            BuildCollectionMarkerPath(htmlContent, coll))));
            }

            // Assign element references for events. eventPaths holds one path per static
            // event (not in a gate branch, not on a sub-control host), in document order;
            // topology.Events also lists the others, so pair the static ones by their own cursor.
            var staticEvents = topology.Events
                .Where(e => !gatedElemIndices.Contains(e.ElemIdx)
                    && !topology.SubControls.Any(sc => sc.ElemIdx == e.ElemIdx))
                .ToList();
            int eventPathCount = eventPaths?.Count ?? 0;
            if (staticEvents.Count != eventPathCount)
            {
                throw new InvalidOperationException(
                    $"Template {_ir.TemplateName}: {staticEvents.Count} static events but "
                    + $"{eventPathCount} event element paths; event markers are out of step.");
            }

            for (int i = 0; i < staticEvents.Count; i++)
            {
                stmts.Add(
                    ExpressionStatement.CreateAssignmentExpression(
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(_objStorageIdentifier, _factoryScope),
                            new NumberLiteralExpression(_factoryScope, staticEvents[i].ElemIdx)),
                        BuildElementFromPath(eventPaths[i])));
            }

            var partIds = new InlineObjectInitializer(null, _factoryScope);
            ValidateUniqueSubControlIds(topology.SubControls);
            var seenPartIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var subControl in topology.SubControls)
            {
                if (string.IsNullOrEmpty(subControl.ElementId)) continue;
                seenPartIds.Add(subControl.ElementId);
                partIds.AddInitializer(subControl.ElementId,
                    new NumberLiteralExpression(_factoryScope, subControl.ElemIdx));
            }
            Expression partIdExpr = seenPartIds.Count > 0
                ? (Expression)partIds
                : new NullLiteralExpression(_factoryScope);

            // return SkinInstance_factory(skinFactory, htmlRoot, [], objStorage, tmplStore[0], partMap, liveBinderCount, 0)
            IIdentifier skinInstanceFactoryId = GetResolvedIdentifier(
                "Sunlight__Framework__UI__Helpers__SkinInstance_factory");

            Expression instance =
                    new MethodCallExpression(
                        templateLocation,
                        _factoryScope,
                        new IdentifierExpression(skinInstanceFactoryId, _factoryScope),
                        // skinFactory param
                        new IdentifierExpression(
                            _factoryScope.ParameterIdentifiers[0],
                            _factoryScope),
                        // htmlRoot
                        new IdentifierExpression(_htmlRootIdentifier, _factoryScope),
                        // UIElements (empty array for simple templates)
                        new InlineNewArrayInitialization(
                            null,
                            _factoryScope,
                            new List<Expression>()),
                        // objStorage
                        new IdentifierExpression(_objStorageIdentifier, _factoryScope),
                        // binders from tmplStore
                        new IndexExpression(
                            null,
                            _factoryScope,
                            new IdentifierExpression(_tmplStoreIdentifier, _factoryScope),
                            new NumberLiteralExpression(_factoryScope, _dataIndex)),
                        // partMap
                        partIdExpr,
                        // liveBinderCount (0 — graph engine handles reactivity)
                        new NumberLiteralExpression(_factoryScope, 0),
                        // extraObjectCount
                        new NumberLiteralExpression(_factoryScope, 0));

            // With the live hook: return DocStorageGetter.__nsTrack(instance, skinFactory)
            stmts.Add(
                new ReturnStatement(
                    templateLocation,
                    _factoryScope,
                    _liveHook
                        ? NScript.Converter.LiveSkinHook.CreateTrack(
                            _factoryScope,
                            GetResolvedIdentifier("DocStorageGetter"),
                            instance,
                            new IdentifierExpression(_factoryScope.ParameterIdentifiers[0], _factoryScope))
                        : instance));

            return stmts;
        }

        /// <summary>
        /// Builds the getter function that lazily creates the Skin instance.
        /// </summary>
        private Statement BuildGetterFunction()
        {
            var methodScope = new IdentifierScope(_scopeManager.Scope, 0);
            var templateLocation = GetTemplateLocation();

            var getterFunction = new FunctionExpression(
                templateLocation,
                _scopeManager.Scope,
                methodScope,
                methodScope.ParameterIdentifiers,
                _getterMethodIdentifier);

            // Resolve Skin_factory identifier
            IIdentifier skinFactoryId = GetResolvedIdentifier(
                "Sunlight__Framework__UI__Skin_factory");

            // Resolve control type and model type
            Expression controlTypeExpr = GetResolvedTypeExpression(
                _ir.ControlTypeName, methodScope);
            Expression modelTypeExpr = GetResolvedTypeExpression(
                _ir.ModelTypeName, methodScope);

            // TemplateName_var = Skin_factory(ControlType, ModelType, factory, "0")
            var initialization = ExpressionStatement.CreateAssignmentExpression(
                new IdentifierExpression(_skinStorageVariable, methodScope),
                new MethodCallExpression(
                    templateLocation,
                    methodScope,
                    new IdentifierExpression(skinFactoryId, methodScope),
                    controlTypeExpr,
                    modelTypeExpr,
                    new IdentifierExpression(_factoryMethodIdentifier, methodScope),
                    new StringLiteralExpression(methodScope, _dataIndex.ToString())));

            // if (!TemplateName_var)
            var initIfStatement = new IfBlockStatement(
                templateLocation,
                methodScope,
                new UnaryExpression(
                    templateLocation,
                    methodScope,
                    UnaryOperator.LogicalNot,
                    new IdentifierExpression(_skinStorageVariable, methodScope)),
                new ScopeBlock(
                    templateLocation,
                    methodScope,
                    new List<Statement> { initialization }),
                null);

            getterFunction.AddStatement(initIfStatement);
            getterFunction.AddStatement(
                new ReturnStatement(
                    templateLocation,
                    methodScope,
                    new IdentifierExpression(_skinStorageVariable, methodScope)));

            return new ExpressionStatement(
                templateLocation,
                _scopeManager.Scope,
                getterFunction);
        }

        /// <summary>
        /// Retrieves a resolved identifier by its mangled name, falling back to
        /// a raw name identifier if the identifier was not resolved during initialization.
        /// </summary>
        private IIdentifier GetResolvedIdentifier(string mangledName)
        {
            if (_resolvedIdentifiers.TryGetValue(mangledName, out var id))
                return id;

            Log.Debug("Identifier {MangledName} not resolved, using raw name fallback", mangledName);
            return RawNameIdentifier.Create(_scopeManager.Scope, mangledName);
        }

        /// <summary>
        /// Builds a type reference expression using resolved type identifiers,
        /// falling back to a raw name if not resolved.
        /// </summary>
        private Expression GetResolvedTypeExpression(string csharpTypeName, IdentifierScope scope)
        {
            if (string.IsNullOrEmpty(csharpTypeName))
                return new NullLiteralExpression(scope);

            var mangledName = csharpTypeName.Replace(".", "__");

            if (_resolvedTypeIdentifiers.TryGetValue(mangledName, out var identifiers)
                && identifiers.Count > 0)
            {
                return IdentifierExpression.Create(null, scope, identifiers);
            }

            // Fallback: use the mangled name as-is
            Log.Debug("Type {TypeName} not resolved, using raw name fallback", csharpTypeName);
            return new IdentifierExpression(
                RawNameIdentifier.Create(_scopeManager.Scope, mangledName), scope);
        }

        /// <summary>
        /// Gets the getter method identifier. This is used by the plugin to build
        /// GetOverwrite statements that reference the getter by scope identifier.
        /// </summary>
        public IIdentifier GetGetterIdentifier() => _getterMethodIdentifier;

        /// <summary>
        /// Builds a proper JST expression for the getter function body by resolving
        /// property getter methods through the Cecil type system. This ensures that
        /// the generated JS uses minified method names (e.g., get_propStr1_c) instead
        /// of raw unminified names (e.g., get_propStr1).
        ///
        /// For simple expressions like "Model.PropStr1", builds:
        ///   dc.get_propStr1_c()
        ///
        /// For property chains like "Model.Customer.Name", builds:
        ///   dc.get_customer_x().get_name_y()
        ///
        /// Returns null if the expression cannot be resolved (complex/computed).
        /// </summary>
        private Expression TryBuildResolvedGetterExpression(
            ExpressionBindingNode binding,
            IdentifierScope getterScope,
            IIdentifier paramIdentifier)
        {
            if (_clrContext == null) return null;

            var expr = binding.Classification.CSharpExpression;
            if (string.IsNullOrEmpty(expr)) return null;

            // Determine the source prefix and type name
            string prefix;
            string typeName;
            if (expr.StartsWith("Model."))
            {
                prefix = "Model.";
                typeName = _ir.ModelTypeName;
            }
            else if (expr.StartsWith("Control."))
            {
                prefix = "Control.";
                typeName = _ir.ControlTypeName;
            }
            else
            {
                return null; // Not a simple Model/Control property access
            }

            // Extract the property path after the prefix
            var propertyPath = expr.Substring(prefix.Length);

            // Bail out for operators or complex expressions (computed, ternary, etc.)
            if (propertyPath.IndexOfAny(new[] { ' ', '(', '+', '-', '*', '/', '?', '!' }) >= 0)
                return null;

            // Split property chain (e.g., "Customer.Name" -> ["Customer", "Name"])
            var properties = propertyPath.Split('.');
            if (properties.Length == 0) return null;

            // Resolve the source type
            var typeDefinition = FindTypeDefinition(typeName);
            if (typeDefinition == null)
            {
                Log.Debug("Cannot resolve type {TypeName} for getter expression", typeName);
                return null;
            }

            // Build a chain of method calls: dc.get_prop1().get_prop2()...
            Expression currentExpr = new IdentifierExpression(paramIdentifier, getterScope);
            var currentType = typeDefinition;

            foreach (var propName in properties)
            {
                var property = FindProperty(currentType, propName);
                if (property?.GetMethod == null)
                {
                    Log.Debug("Cannot find property getter {PropName} on type {TypeName}",
                        propName, currentType.FullName);
                    return null;
                }

                // Resolve the getter method to get the minified identifier
                var getterMethodId = _scopeManager.Resolve(property.GetMethod);

                // Build: currentExpr.get_propName()
                currentExpr = new MethodCallExpression(
                    null,
                    getterScope,
                    new IndexExpression(
                        null,
                        getterScope,
                        currentExpr,
                        new IdentifierExpression(getterMethodId, getterScope)),
                    System.Array.Empty<Expression>());

                // Advance to the property's return type for chained access
                currentType = property.PropertyType?.Resolve();
                if (currentType == null && properties.Length > 1)
                {
                    Log.Debug("Cannot resolve return type of {PropName} for chain traversal", propName);
                    return null;
                }
            }

            return currentExpr;
        }

        private TypeDefinition FindTypeDefinition(string fullTypeName)
            => _typeHelper.FindTypeDefinition(fullTypeName);

        private PropertyDefinition FindProperty(TypeDefinition type, string propertyName)
            => _typeHelper.FindProperty(type, propertyName);

        /// <summary>
        /// Computes the DOM path for a gate marker span in the cleaned HTML.
        /// Parses the HTML string to find the N-th empty span (gate marker).
        /// </summary>
        private Expression BuildGateMarkerPath(string htmlContent, GateTopology gate)
        {
            var path = FindEmptySpanPath(htmlContent, gate.MarkerIdx, "gate");
            var pathElements = new List<Expression>();
            foreach (var p in path)
                pathElements.Add(new NumberLiteralExpression(_factoryScope, p));
            return new InlineNewArrayInitialization(null, _factoryScope, pathElements);
        }

        /// <summary>
        /// Computes the DOM path for a collection marker span in the cleaned HTML.
        /// </summary>
        private Expression BuildCollectionMarkerPath(string htmlContent, CollectionTopology coll)
        {
            var path = FindEmptySpanPath(htmlContent, coll.MarkerIdx, "collection");
            var pathElements = new List<Expression>();
            foreach (var p in path)
                pathElements.Add(new NumberLiteralExpression(_factoryScope, p));
            return new InlineNewArrayInitialization(null, _factoryScope, pathElements);
        }

        /// <summary>
        /// Finds the DOM path for the marker with the given elemIdx.
        /// Gate and collection markers are empty <span></span> elements in the static HTML.
        /// Text content binding markers are also empty <span></span> elements.
        /// We count ALL empty spans to determine the ordinal position of the target marker.
        /// Elements inside gate branches are excluded (not in static HTML).
        /// </summary>
        private List<int> FindEmptySpanPath(string html, int targetIdx, string kind)
        {
            // Collect ALL elem indices that produce empty <span></span> in static HTML:
            // text content bindings, gate markers, collection markers.
            // Exclude gated elements (inside gate branches — not in static HTML).
            var gatedIndices = _topology.GetGatedElemIndices();
            var allEmptySpanIndices = new List<int>();

            // Text content bindings produce empty spans
            foreach (var dt in _topology.DomTargets)
            {
                if (dt.Target == TemplateIR.ExpressionTarget.TextContent
                    && !dt.TargetsOwnerElement
                    && !gatedIndices.Contains(dt.ElemIdx))
                {
                    allEmptySpanIndices.Add(dt.ElemIdx);
                }
            }

            // Gate markers produce empty spans
            foreach (var g in _topology.Gates)
            {
                if (!gatedIndices.Contains(g.MarkerIdx))
                    allEmptySpanIndices.Add(g.MarkerIdx);
            }

            // Collection markers produce empty spans
            foreach (var c in _topology.Collections)
            {
                if (!gatedIndices.Contains(c.MarkerIdx))
                    allEmptySpanIndices.Add(c.MarkerIdx);
            }

            allEmptySpanIndices.Sort();

            // Find which ordinal position among all empty spans this target is at
            int ordinal = allEmptySpanIndices.IndexOf(targetIdx);
            if (ordinal < 0)
                throw new InvalidOperationException(
                    $"Template {_ir.TemplateName}: {kind} marker {targetIdx} is not a static placeholder.");

            return FindNthEmptySpanPath(html, ordinal)
                ?? throw new InvalidOperationException(
                    $"Template {_ir.TemplateName}: {kind} marker {targetIdx} (placeholder #{ordinal}) is missing from the static HTML.");
        }

        /// <summary>
        /// Returns the DOM path of the N-th compiler placeholder (a tag carrying data-ns-ph:
        /// a text-binding &lt;span&gt; or a gate/collection &lt;template&gt; anchor), or null
        /// when the HTML has fewer. User-authored empty spans are not placeholders.
        /// </summary>
        internal static List<int> FindNthEmptySpanPath(string html, int n)
        {
            var indexStack = new List<int>();
            var childCountStack = new List<int> { 0 };
            int placeholderCount = 0;
            bool hasText = false;

            int i = 0;
            while (i < html.Length)
            {
                if (html[i] == '<')
                {
                    // Flush text node
                    if (hasText) { childCountStack[childCountStack.Count - 1]++; hasText = false; }

                    if (i + 1 < html.Length && html[i + 1] == '/')
                    {
                        var closeEnd = html.IndexOf('>', i);
                        if (closeEnd < 0) break;
                        if (indexStack.Count > 0)
                        {
                            indexStack.RemoveAt(indexStack.Count - 1);
                            childCountStack.RemoveAt(childCountStack.Count - 1);
                        }
                        i = closeEnd + 1;
                        continue;
                    }

                    var tagEnd = RazorSkinCodeGenerator.IndexOfUnquoted(html, i, '>');
                    if (tagEnd < 0) break;
                    var tagContent = html.Substring(i + 1, tagEnd - i - 1);
                    var tag = RazorSkinCodeGenerator.ScanOpenTag(tagContent);
                    bool selfClosing = tag.SelfClosing || RazorSkinCodeGenerator.IsVoidTag(tagContent);
                    int myIndex = childCountStack[childCountStack.Count - 1];
                    childCountStack[childCountStack.Count - 1]++;

                    // The placeholder marker is written bare; data-ns-ph="" is an authored attribute.
                    if (tag.Attributes.Exists(attribute => attribute.Raw == "data-ns-ph"))
                    {
                        if (placeholderCount == n)
                            return new List<int>(indexStack) { myIndex };
                        placeholderCount++;
                    }

                    if (!selfClosing)
                    {
                        indexStack.Add(myIndex);
                        childCountStack.Add(0);
                    }
                    i = tagEnd + 1;
                }
                else
                {
                    hasText = true;
                    i++;
                }
            }

            return null;
        }

        /// <summary>
        /// <c>GetElementFromPath(htmlRoot, [path])</c> for an element of the static HTML.
        /// </summary>
        private Expression BuildElementFromPath(List<int> path)
        {
            var pathElements = new List<Expression>();
            foreach (var p in path)
                pathElements.Add(new NumberLiteralExpression(_factoryScope, p));

            IIdentifier getElementFromPathId = GetResolvedIdentifier(
                "Sunlight__Framework__UI__Helpers__SkinBinderHelper__GetElementFromPath");

            return new MethodCallExpression(
                null,
                _factoryScope,
                new IdentifierExpression(getElementFromPathId, _factoryScope),
                new IdentifierExpression(_htmlRootIdentifier, _factoryScope),
                new InlineNewArrayInitialization(null, _factoryScope, pathElements));
        }

        /// <summary>
        /// Replaces CSS class names in HTML class="..." attributes with their minified versions.
        /// Uses the same regex pattern as TemplateIRBuilder.ValidateCssClassesInHtml.
        /// </summary>
        private string ReplaceCssClassNamesInHtml(string html)
        {
            return RazorCssManager.ReplaceCssClassNamesInHtml(html, _cssManager);
        }

        /// <summary>
        /// Recursively resolves TagName and DomAttributes on SubControlNode instances
        /// by looking up the control type via Cecil and reading [TagName] and [DomAttribute] attributes.
        /// </summary>
        private void ResolveSubControlAttributes(List<IRNode> nodes,
            TypeDefinition modelType, TypeDefinition itemType = null,
            string itemVariablePrefix = null)
        {
            if (nodes == null) return;

            foreach (var node in nodes)
            {
                if (node is SubControlNode sub)
                {
                    ResolveSubControlTagInfo(sub, modelType, itemType, itemVariablePrefix);
                }

                if (node.Children?.Count > 0)
                    ResolveSubControlAttributes(node.Children, modelType, itemType, itemVariablePrefix);

                if (node is ConditionalNode cond)
                {
                    ResolveSubControlAttributes(cond.TrueBranch, modelType, itemType, itemVariablePrefix);
                    ResolveSubControlAttributes(cond.FalseBranch, modelType, itemType, itemVariablePrefix);
                }

                if (node is LoopNode loop)
                {
                    // Walk the whole collection path (Model.Child.Items, item.Tags) so the loop
                    // variable is typed for sub-control attributes in the item template.
                    var segments = (loop.CollectionExpression ?? string.Empty).Replace("?.", ".").Split('.');
                    bool rootIsModel = segments[0] == "Model";
                    bool rootIsItem = !string.IsNullOrEmpty(itemVariablePrefix)
                        && segments[0] + "." == itemVariablePrefix;
                    var collectionOwner = rootIsModel ? modelType : itemType ?? modelType;
                    var hops = rootIsModel || rootIsItem ? segments.Skip(1) : segments;
                    var loopItemType = FindTypeDefinition(CecilTypeHelper.CollectionItemTypeName(
                        _typeHelper.FindPropertyPath(collectionOwner, hops)));
                    ResolveSubControlAttributes(loop.ItemTemplate, modelType,
                        loopItemType, loop.ItemVariableName + ".");
                }
            }
        }

        /// <summary>
        /// Resolves tag name and DOM attributes for a single SubControlNode by looking up its
        /// CLR type via Cecil and reading [TagName] and [DomAttribute] custom attributes.
        /// </summary>
        private void ResolveSubControlTagInfo(SubControlNode sub,
            TypeDefinition modelType, TypeDefinition itemType,
            string itemVariablePrefix)
        {
            if (_clrContext == null || _knownTypes == null) return;

            TypeDefinition typeDef;
            try { typeDef = FindSubControlType(sub.TypeName); }
            catch (InvalidOperationException ex)
            {
                throw new RazorSubControlDiagnosticException(sub.Location, ex.Message);
            }
            foreach (var binding in sub.PropertyBindings.Where(binding => binding.IsLiteral))
            {
                var property = typeDef != null ? FindProperty(typeDef, binding.PropertyName) : null;
                var targetEnum = property != null
                    ? _clrContext.GetTypes().FirstOrDefault(type =>
                        type.FullName == property.PropertyType.FullName && type.IsEnum)
                    : null;
                if (targetEnum != null)
                    ValidateEnumLiteral(binding.Classification.CSharpExpression,
                        targetEnum, _clrContext.GetTypes(), _ir.UsingNamespaces, sub.Location);
            }
            ValidateSubControlTagInfo(sub, typeDef, FindProperty,
                modelType, itemType, itemVariablePrefix, _isRazorSkinGetter);

            // Read [TagName("xxx")] attribute
            if (_knownTypes.TagNameAttribute != null)
            {
                foreach (var attr in typeDef.CustomAttributes)
                {
                    if (attr.AttributeType.FullName == _knownTypes.TagNameAttribute.FullName
                        && attr.ConstructorArguments.Count > 0)
                    {
                        sub.TagName = attr.ConstructorArguments[0].Value as string ?? "div";
                        break;
                    }
                }
            }

            // Read [DomAttribute("name", "value")] attributes
            if (_knownTypes.DomAttributeAttribute != null)
            {
                foreach (var attr in typeDef.CustomAttributes)
                {
                    if (attr.AttributeType.FullName == _knownTypes.DomAttributeAttribute.FullName
                        && attr.ConstructorArguments.Count >= 2)
                    {
                        var name = attr.ConstructorArguments[0].Value as string;
                        var value = attr.ConstructorArguments[1].Value as string;
                        if (name != null)
                        {
                            if (sub.DomAttributes == null)
                                sub.DomAttributes = new List<KeyValuePair<string, string>>();
                            sub.DomAttributes.Add(new KeyValuePair<string, string>(name, value ?? ""));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// <c>&lt;Slot&gt;</c> always compiles to content-projection markers, so a control class
        /// named Slot can never be used as a tag: fail at the first <c>&lt;Slot&gt;</c> instead of
        /// silently projecting content where the author meant the control.
        /// </summary>
        internal static void ValidateReservedSlotTag(List<IRNode> nodes, IEnumerable<TypeDefinition> types)
        {
            var slotTag = FindSlotContentMarker(nodes);
            if (slotTag == null) return;

            var control = types.FirstOrDefault(type => type.Name == TemplateIRBuilder.SlotTagName
                && InheritsUIElement(type));
            if (control != null)
                throw new RazorSubControlDiagnosticException(slotTag.Location,
                    $"<{TemplateIRBuilder.SlotTagName}> is reserved for content projection (named caller content, "
                    + $"see docs/templates/razor.md \"Content projection (slots)\"), so control {control.FullName} "
                    + "cannot be used as a tag. Rename the control.");
        }

        private static IRNode FindSlotContentMarker(List<IRNode> nodes)
        {
            if (nodes == null) return null;
            foreach (var node in nodes)
            {
                if (TemplateIRBuilder.IsSlotContentMarker(node)) return node;
                var found = FindSlotContentMarker(node.Children);
                if (found == null && node is ConditionalNode cond)
                    found = FindSlotContentMarker(cond.TrueBranch) ?? FindSlotContentMarker(cond.FalseBranch);
                if (found == null && node is LoopNode loop)
                    found = FindSlotContentMarker(loop.ItemTemplate);
                if (found != null) return found;
            }

            return null;
        }

        private static bool InheritsUIElement(TypeDefinition type)
        {
            for (TypeReference current = type; current != null && current.FullName != "System.Object";
                current = current.Resolve()?.BaseType)
                if (current.FullName == "Sunlight.Framework.UI.UIElement") return true;
            return false;
        }

        internal static void ValidateSubControlTagInfo(
            SubControlNode sub, TypeDefinition typeDef,
            Func<TypeDefinition, string, PropertyDefinition> findProperty,
            TypeDefinition modelType = null, TypeDefinition itemType = null,
            string itemVariablePrefix = null, Func<PropertyDefinition, bool> isRazorSkinGetter = null)
        {
            if (typeDef == null)
                throw new RazorSubControlDiagnosticException(
                    sub.Location, $"Unknown sub-control type '{sub.TypeName}'.");

            var baseType = typeDef;
            while (baseType != null && baseType.FullName != "Sunlight.Framework.UI.UIElement")
                baseType = baseType.BaseType?.Resolve();
            if (baseType == null)
                throw new RazorSubControlDiagnosticException(
                    sub.Location, $"Sub-control {typeDef.FullName} must inherit from UIElement.");

            if (sub.HasContent)
                ValidateContentHost(sub, typeDef, isRazorSkinGetter);

            sub.ResolvedTypeName = typeDef.FullName;
            foreach (var binding in sub.PropertyBindings)
            {
                // An attribute of the host element, set like any bound attribute: no C# property.
                if (binding.IsHostAttribute) continue;

                var property = findProperty(typeDef, binding.PropertyName);
                if (property == null || property.SetMethod == null)
                    throw new RazorSubControlDiagnosticException(
                        sub.Location, $"Sub-control {typeDef.FullName} has no writable property '{binding.PropertyName}'.");

                var typeName = property.PropertyType.FullName;
                if (typeName.StartsWith("System.Func"))
                    throw new RazorSubControlDiagnosticException(sub.Location,
                        $"Sub-control {typeDef.FullName}.{binding.PropertyName} uses Func; Razor sub-control bindings cannot return a value from a Func handler.");
                binding.IsDelegate = typeName.StartsWith("System.Action");

                // Razor attributes without @ are text only when the target is a string.
                if (binding.IsLiteral && typeName != "System.String")
                {
                    binding.IsLiteral = false;
                    ValidatePrimitiveLiteral(binding.Classification.CSharpExpression,
                        property.PropertyType, sub.Location);
                }

                if (!binding.IsLiteral && !binding.IsDelegate)
                    ValidateDirectSourceType(binding.Classification.CSharpExpression,
                        property, modelType, itemType, itemVariablePrefix,
                        findProperty, sub.Location);

                if (!binding.IsLiteral && IsTwoWayTargetProperty(property))
                {
                    var source = binding.Classification.CSharpExpression;
                    var prefix = !string.IsNullOrEmpty(itemVariablePrefix)
                        && (source ?? string.Empty).StartsWith(itemVariablePrefix)
                        ? itemVariablePrefix : "Model.";
                    var sourceType = prefix == "Model." ? modelType : itemType;
                    var match = System.Text.RegularExpressions.Regex.Match(source ?? string.Empty,
                        "^" + System.Text.RegularExpressions.Regex.Escape(prefix)
                        + @"([A-Za-z_][A-Za-z0-9_]*)$");
                    if (property.GetMethod != null && match.Success
                        && sourceType != null
                        && findProperty(sourceType, match.Groups[1].Value)?.SetMethod != null)
                        binding.Classification.Mode = BindingMode.TwoWay;
                }
            }

            if (FindElementConstructor(typeDef) == null)
                throw new RazorSubControlDiagnosticException(sub.Location,
                    $"Sub-control {typeDef.FullName} requires a public (System.Web.Html.Element) constructor.");
        }

        /// <summary>
        /// Caller content is projected by the child's skin, so the child must be skinable and
        /// get its skin from a static [Skin] property (the same lookup the descriptor's
        /// SkinFactory uses). Otherwise the content would stay raw in the host, unbound.
        /// </summary>
        private static void ValidateContentHost(SubControlNode sub, TypeDefinition typeDef,
            Func<PropertyDefinition, bool> isRazorSkinGetter)
        {
            var skinable = typeDef;
            while (skinable != null && skinable.FullName != "Sunlight.Framework.UI.UISkinableElement")
                skinable = skinable.BaseType?.Resolve();
            if (skinable == null)
                throw new RazorSubControlDiagnosticException(sub.Location,
                    $"<{sub.TypeName}> has content, but {typeDef.FullName} is not a UISkinableElement; "
                    + "only a skinned control can project content with @RenderBody().");

            // The getter the sub-control's SkinFactory calls (GraphDescriptorJSTEmitter.BuildSubControlSkinFactory).
            var skinGetter = FindSkinGetter(typeDef);
            if (skinGetter == null)
                throw new RazorSubControlDiagnosticException(sub.Location,
                    $"<{sub.TypeName}> has content, but {typeDef.FullName} has no static [Skin] property, "
                    + "so it never gets a skin to project the content.");

            // An XWML skin has no outlet: the content would render raw and unbound. A Skin="..."
            // attribute replaces the default skin, so only SkinInstance.Bind can check that case.
            bool skinOverridden = sub.PropertyBindings.Any(binding => binding.PropertyName == "Skin");
            if (!skinOverridden && isRazorSkinGetter != null && !isRazorSkinGetter(skinGetter))
                throw new RazorSubControlDiagnosticException(sub.Location,
                    $"<{sub.TypeName}> has content, but the skin of {typeDef.FullName} ({skinGetter.Name}) "
                    + "is not a Razor .skin.cshtml template; only a Razor skin can place it with @RenderBody().");
        }

        private const string SkinAttributeFullName = "Sunlight.Framework.UI.Attributes.SkinAttribute";

        /// <summary>
        /// The framework's <c>[Skin("...")]</c> on a getter-only property, or null. One rule for the
        /// plugin (which overwrites the getter), this generator and the emitter (which call it).
        /// A property with a setter is not a skin getter, as in XWML; a foreign attribute that is
        /// only named SkinAttribute is not the framework's.
        /// </summary>
        internal static CustomAttribute SkinAttributeOf(PropertyDefinition property)
        {
            if (property?.GetMethod == null || property.SetMethod != null || !property.HasCustomAttributes)
                return null;
            return property.CustomAttributes.FirstOrDefault(
                attr => attr.AttributeType.FullName == SkinAttributeFullName);
        }

        /// <summary>
        /// A control's static skin getter (<see cref="SkinAttributeOf"/>), which its SkinFactory calls.
        /// </summary>
        internal static PropertyDefinition FindSkinGetter(TypeDefinition type)
        {
            return type.Properties.FirstOrDefault(
                prop => prop.GetMethod?.IsStatic == true && SkinAttributeOf(prop) != null);
        }

        /// <summary>
        /// Whether a sub-control property is declared two-way
        /// (<c>[DefaultDataBinding(Mode = DataBindingMode.TwoWay)]</c>).
        /// </summary>
        internal static bool IsTwoWayTargetProperty(PropertyDefinition property)
        {
            return property.CustomAttributes.Any(attr =>
                attr.AttributeType.Name == "DefaultDataBindingAttribute"
                && attr.Properties.Any(named => named.Name == "Mode"
                    && Convert.ToInt32(named.Argument.Value) == 2));
        }

        internal static MethodDefinition FindElementConstructor(TypeDefinition typeDef)
        {
            return typeDef.Methods.FirstOrDefault(method => method.IsConstructor && !method.IsStatic
                && method.IsPublic && method.Parameters.Count == 1
                && method.Parameters[0].ParameterType.FullName == "System.Web.Html.Element");
        }

        private static void ValidatePrimitiveLiteral(string expression,
            TypeReference targetType, Location location)
        {
            var value = (expression ?? string.Empty).Trim();
            bool? valid = null;
            switch (targetType.FullName)
            {
                case "System.Boolean": valid = value == "true" || value == "false"; break;
                case "System.Byte": valid = byte.TryParse(value, out _); break;
                case "System.SByte": valid = sbyte.TryParse(value, out _); break;
                case "System.Int16": valid = short.TryParse(value, out _); break;
                case "System.UInt16": valid = ushort.TryParse(value, out _); break;
                case "System.Int32": valid = int.TryParse(value, out _); break;
                case "System.UInt32": valid = uint.TryParse(value, out _); break;
                case "System.Int64": valid = long.TryParse(value.TrimEnd('L', 'l'), out _); break;
                case "System.UInt64": valid = ulong.TryParse(value.TrimEnd('U', 'u', 'L', 'l'), out _); break;
                case "System.Single": valid = float.TryParse(value.TrimEnd('F', 'f'),
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out _); break;
                case "System.Double": valid = double.TryParse(value.TrimEnd('D', 'd'),
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out _); break;
                case "System.Decimal": valid = decimal.TryParse(value.TrimEnd('M', 'm'),
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture, out _); break;
                case "System.Char": valid = value.Length == 3 && value[0] == '\''
                    && value[2] == '\''; break;
            }

            // Dotted names may be enum members or static constants. Enum members are
            // validated against their declared type separately.
            if (valid == false && !value.Contains("."))
                throw new RazorSubControlDiagnosticException(location,
                    $"Value '{expression}' is not valid for {targetType.FullName}.");
        }

        private static void ValidateDirectSourceType(string expression,
            PropertyDefinition targetProperty, TypeDefinition modelType,
            TypeDefinition itemType, string itemVariablePrefix,
            Func<TypeDefinition, string, PropertyDefinition> findProperty,
            Location location)
        {
            if (string.IsNullOrEmpty(expression)) return;
            var prefix = expression.StartsWith("Model.") ? "Model."
                : !string.IsNullOrEmpty(itemVariablePrefix)
                    && expression.StartsWith(itemVariablePrefix)
                    ? itemVariablePrefix : null;
            if (prefix == null) return;
            var propertyName = expression.Substring(prefix.Length);
            if (!System.Text.RegularExpressions.Regex.IsMatch(propertyName,
                @"^[A-Za-z_][A-Za-z0-9_]*$")) return;
            var sourceType = prefix == "Model." ? modelType : itemType;
            var sourceProperty = sourceType != null
                ? findProperty(sourceType, propertyName) : null;
            if (sourceProperty == null) return;
            if (CanAssign(sourceProperty.PropertyType, targetProperty.PropertyType)) return;
            throw new RazorSubControlDiagnosticException(location,
                $"Cannot bind {sourceProperty.PropertyType.FullName} to {targetProperty.DeclaringType.FullName}.{targetProperty.Name} ({targetProperty.PropertyType.FullName}).");
        }

        private static bool CanAssign(TypeReference source, TypeReference target)
        {
            if (IsSameType(source, target) || target.FullName == "System.Object")
                return true;
            var widening = new Dictionary<string, string[]>
            {
                ["System.SByte"] = new[] { "System.Int16", "System.Int32", "System.Int64",
                    "System.Single", "System.Double", "System.Decimal" },
                ["System.Byte"] = new[] { "System.Int16", "System.UInt16", "System.Int32",
                    "System.UInt32", "System.Int64", "System.UInt64", "System.Single",
                    "System.Double", "System.Decimal" },
                ["System.Int16"] = new[] { "System.Int32", "System.Int64", "System.Single",
                    "System.Double", "System.Decimal" },
                ["System.UInt16"] = new[] { "System.Int32", "System.UInt32", "System.Int64",
                    "System.UInt64", "System.Single", "System.Double", "System.Decimal" },
                ["System.Int32"] = new[] { "System.Int64", "System.Single", "System.Double",
                    "System.Decimal" },
                ["System.UInt32"] = new[] { "System.Int64", "System.UInt64", "System.Single",
                    "System.Double", "System.Decimal" },
                ["System.Int64"] = new[] { "System.Single", "System.Double", "System.Decimal" },
                ["System.UInt64"] = new[] { "System.Single", "System.Double", "System.Decimal" },
                ["System.Char"] = new[] { "System.UInt16", "System.Int32", "System.UInt32",
                    "System.Int64", "System.UInt64", "System.Single", "System.Double",
                    "System.Decimal" },
                ["System.Single"] = new[] { "System.Double" }
            };
            if (widening.TryGetValue(source.FullName, out var targets)
                && targets.Contains(target.FullName)) return true;
            var primitive = new[] { "System.Boolean", "System.Byte", "System.SByte",
                "System.Int16", "System.UInt16", "System.Int32", "System.UInt32",
                "System.Int64", "System.UInt64", "System.Single", "System.Double",
                "System.Decimal", "System.Char", "System.String" };
            if (primitive.Contains(target.FullName))
                return false;
            try
            {
                return CanAssignReference(source, target, new HashSet<string>());
            }
            catch (AssemblyResolutionException)
            {
                // Let the existing C# compilation diagnose unresolved reference types.
                return true;
            }
        }

        private static bool CanAssignReference(TypeReference source, TypeReference target,
            HashSet<string> visited)
        {
            if (IsSameType(source, target)) return true;
            if (!visited.Add(source.FullName + "|" + AssemblyNameOf(source))) return false;

            if (source is GenericInstanceType sourceGeneric
                && target is GenericInstanceType targetGeneric
                && sourceGeneric.ElementType.FullName == targetGeneric.ElementType.FullName)
            {
                var definition = sourceGeneric.ElementType.Resolve();
                if (definition != null && sourceGeneric.GenericArguments.Count
                    == targetGeneric.GenericArguments.Count)
                {
                    bool compatible = true;
                    for (int i = 0; i < sourceGeneric.GenericArguments.Count; i++)
                    {
                        var sourceArg = sourceGeneric.GenericArguments[i];
                        var targetArg = targetGeneric.GenericArguments[i];
                        var variance = definition.GenericParameters[i].Attributes
                            & GenericParameterAttributes.VarianceMask;
                        compatible &= variance == GenericParameterAttributes.Covariant
                            ? CanAssign(sourceArg, targetArg)
                            : variance == GenericParameterAttributes.Contravariant
                                ? CanAssign(targetArg, sourceArg)
                                : sourceArg.FullName == targetArg.FullName;
                    }
                    if (compatible) return true;
                }
            }

            var sourceDefinition = source.Resolve();
            if (sourceDefinition == null) return false;
            foreach (var implementation in sourceDefinition.Interfaces)
            {
                var inherited = Specialize(implementation.InterfaceType, source);
                if (CanAssignReference(inherited, target, visited)) return true;
            }
            var baseType = sourceDefinition.BaseType;
            return baseType != null && CanAssignReference(
                Specialize(baseType, source), target, visited);
        }

        /// <summary>
        /// Same name in the same assembly. A type seen from its own assembly has the module as
        /// its scope ("X.dll"); seen from another it has an assembly reference ("X").
        /// </summary>
        private static bool IsSameType(TypeReference source, TypeReference target)
            => source.FullName == target.FullName && AssemblyNameOf(source) == AssemblyNameOf(target);

        private static string AssemblyNameOf(TypeReference type)
        {
            switch (type.Scope)
            {
                case ModuleDefinition module:
                    return module.Assembly?.Name.Name ?? module.Name;
                case AssemblyNameReference assembly:
                    return assembly.Name;
                default:
                    return type.Scope?.Name;
            }
        }

        private static TypeReference Specialize(TypeReference inherited, TypeReference source)
        {
            if (!(source is GenericInstanceType sourceGeneric)) return inherited;
            if (inherited is GenericParameter parameter)
                return parameter.Position < sourceGeneric.GenericArguments.Count
                    ? sourceGeneric.GenericArguments[parameter.Position] : inherited;
            if (!(inherited is GenericInstanceType inheritedGeneric)) return inherited;
            var result = new GenericInstanceType(inheritedGeneric.ElementType);
            foreach (var argument in inheritedGeneric.GenericArguments)
                result.GenericArguments.Add(Specialize(argument, source));
            return result;
        }

        internal static void ValidateEnumLiteral(string expression, TypeDefinition targetEnum,
            IEnumerable<TypeDefinition> types, IEnumerable<string> usingNamespaces, Location location)
        {
            var member = System.Text.RegularExpressions.Regex.Match(expression ?? string.Empty,
                @"^(?<type>[A-Za-z_][A-Za-z0-9_.]*)\.(?<member>[A-Za-z_][A-Za-z0-9_]*)$");
            if (!member.Success)
                throw new RazorSubControlDiagnosticException(location,
                    $"Enum value '{expression}' must name a member of {targetEnum.FullName}.");

            TypeDefinition sourceEnum;
            try
            {
                sourceEnum = ResolveSubControlType(types, member.Groups["type"].Value,
                    usingNamespaces);
            }
            catch (InvalidOperationException ex)
            {
                throw new RazorSubControlDiagnosticException(location, ex.Message);
            }
            if (sourceEnum == null || !sourceEnum.IsEnum)
                throw new RazorSubControlDiagnosticException(location,
                    $"Unknown enum type '{member.Groups["type"].Value}' in '{expression}'.");
            if (sourceEnum.FullName != targetEnum.FullName
                || sourceEnum.Module?.Mvid != targetEnum.Module?.Mvid)
                throw new RazorSubControlDiagnosticException(location,
                    $"Enum value '{expression}' is not a member of {targetEnum.FullName}.");
            if (!sourceEnum.Fields.Any(field => field.Name == member.Groups["member"].Value
                && field.IsLiteral && field.HasConstant))
                throw new RazorSubControlDiagnosticException(location,
                    $"Enum {sourceEnum.FullName} has no member '{member.Groups["member"].Value}'.");
        }

        private static void ValidateUniqueSubControlIds(IEnumerable<SubControlTopology> subControls)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var subControl in subControls)
            {
                if (string.IsNullOrEmpty(subControl.ElementId)) continue;
                if (!seen.Add(subControl.ElementId))
                    throw new RazorSubControlDiagnosticException(subControl.Location,
                        "Duplicate Razor sub-control id '" + subControl.ElementId + "'.");
            }
        }

        /// <summary>
        /// Finds a SubControlNode's TypeDefinition by trying the type name directly,
        /// then trying each using namespace as a prefix.
        /// </summary>
        private TypeDefinition FindSubControlType(string typeName)
        {
            return ResolveSubControlType(_clrContext.GetTypes(), typeName, _ir.UsingNamespaces);
        }

        internal static TypeDefinition ResolveSubControlType(
            IEnumerable<TypeDefinition> types, string typeName, IEnumerable<string> usingNamespaces)
        {
            if (string.IsNullOrEmpty(typeName)) return null;
            var allTypes = types.ToList();
            var exactMatches = allTypes.Where(type => type.FullName == typeName)
                .GroupBy(type => type.Module?.Mvid).Select(group => group.First()).ToList();
            if (exactMatches.Count > 1)
                throw new InvalidOperationException("Ambiguous sub-control '" + typeName + "': "
                    + string.Join(", ", exactMatches.Select(type => type.FullName
                        + " (" + type.Module?.Name + ")")));
            if (exactMatches.Count == 1) return exactMatches[0];

            var importedMatches = new List<TypeDefinition>();
            if (usingNamespaces != null)
            {
                foreach (var ns in usingNamespaces)
                {
                    foreach (var imported in allTypes.Where(type => type.FullName == ns + "." + typeName))
                        if (!importedMatches.Any(type => type.FullName == imported.FullName
                            && type.Module?.Mvid == imported.Module?.Mvid))
                            importedMatches.Add(imported);
                }
            }
            if (importedMatches.Count > 1)
                throw new InvalidOperationException("Ambiguous sub-control '" + typeName + "': "
                    + string.Join(", ", importedMatches.Select(type => type.FullName
                        + " (" + type.Module?.Name + ")")));
            if (importedMatches.Count == 1) return importedMatches[0];

            var matches = allTypes.Where(type => type.Name == typeName)
                .GroupBy(type => type.FullName + "|" + type.Module?.Mvid)
                .Select(group => group.First()).ToList();
            if (matches.Count > 1)
                throw new InvalidOperationException("Ambiguous sub-control '" + typeName + "': "
                    + string.Join(", ", matches.Select(type => type.FullName
                        + " (" + type.Module?.Name + ")")));
            if (matches.Count == 1) return matches[0];
            return null;
        }
    }

    /// <summary>
    /// Helper to create fallback identifiers that output a fixed name string.
    /// Uses SimpleIdentifier with enforceSuggestion=true so the JSWriter can handle them.
    /// </summary>
    internal static class RawNameIdentifier
    {
        /// <summary>
        /// Creates a SimpleIdentifier on the given scope with an enforced name.
        /// The name will be output as-is without minification.
        /// </summary>
        public static SimpleIdentifier Create(IdentifierScope scope, string name)
        {
            return SimpleIdentifier.CreateScopeIdentifier(scope, name, true);
        }
    }

}
