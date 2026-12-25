namespace NScript.Csc.Lib
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection.Metadata;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Syntax;
    using Microsoft.CodeAnalysis.Operations;

    /// <summary>
    /// Finds what a record marked [JsonType] cannot do, because it is a plain JS object (ADR 0027).
    /// The converter rejects the same shapes, without a source location, for an assembly built
    /// without this check.
    /// </summary>
    internal static class JsonRecordDiagnostics
    {
        private const string Inheritance = "cannot use inheritance; plain JSON objects have no runtime type. Declare all properties on one record.";

        private static readonly DiagnosticDescriptor unsupported = new DiagnosticDescriptor(
            "NSC0171",
            "Unsupported JSON record",
            "[JsonType] record '{0}' {1}",
            "NScript",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        private static readonly HashSet<string> generatedMembers = new HashSet<string>(StringComparer.Ordinal)
        {
            "Equals", "GetHashCode", "ToString", "PrintMembers", "EqualityContract",
        };


        /// <summary>Whether the type is a record marked [JsonType].</summary>
        internal static bool IsJsonRecord(ITypeSymbol type)
            => type is INamedTypeSymbol { IsRecord: true }
                && type.OriginalDefinition.GetAttributes().Any(attribute => IsNScriptAttribute(attribute, "JsonTypeAttribute"));

        // As in the converter's SelectAttribute, a derived attribute counts, and one of the same name
        // in another assembly than the framework's, which is the one that has System.Object, does not.
        private static bool IsNScriptAttribute(AttributeData attribute, string name)
        {
            var types = new List<INamedTypeSymbol>();
            for (var type = attribute.AttributeClass; type != null; type = type.BaseType)
            {
                types.Add(type);
            }

            return types.Count > 0
                && types[types.Count - 1].SpecialType == SpecialType.System_Object
                && types.Any(type => IsFramework(type, "System.Runtime.CompilerServices", name, types[types.Count - 1]));
        }

        private static bool IsFramework(INamedTypeSymbol type, string containingNamespace, string metadataName, INamedTypeSymbol systemObject)
            => type.MetadataName == metadataName
                && type.ContainingType == null
                && type.ContainingNamespace.ToDisplayString() == containingNamespace
                && SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, systemObject.ContainingAssembly);

        /// <summary>Errors in the declarations, then in the uses, each with the node it is about.</summary>
        internal static IEnumerable<(SyntaxNode node, Diagnostic error)> Get(Compilation compilation)
        {
            // The text test spares most compilations the walk below.
            var records = compilation.SyntaxTrees
                .Where(tree => tree.GetText().ToString().Contains("record", StringComparison.Ordinal))
                .SelectMany(tree => tree.GetRoot().DescendantNodes()
                    .OfType<RecordDeclarationSyntax>()
                    .Select(node => (node, symbol: compilation.GetSemanticModel(tree).GetDeclaredSymbol(node))))
                .Where(item => IsJsonRecord(item.symbol) || IsJsonRecord(item.symbol.BaseType))

                // A partial record is one type.
                .GroupBy(item => item.symbol, SymbolEqualityComparer.Default)
                .Select(group => group.OrderBy(item => item.node.ParameterList == null).First())
                .ToList();

            var declarations = records.SelectMany(item => GetShapeErrors(item.node, item.symbol));

            var uses = records.Any(item => IsJsonRecord(item.symbol)) || compilation.References.Any(reference => DeclaresJsonRecord(reference, compilation))
                ? compilation.SyntaxTrees.SelectMany(tree => GetUseErrors(tree, compilation))
                : Enumerable.Empty<(SyntaxNode, Diagnostic)>();

            return declarations.Concat(uses);
        }

        // Finds the records in the metadata tables, because creating a symbol for each type of each
        // reference is slow.
        private static bool DeclaresJsonRecord(MetadataReference reference, Compilation compilation)
        {
            if (!(reference is PortableExecutableReference file)
                || !(compilation.GetAssemblyOrModuleSymbol(reference) is IAssemblySymbol symbol))
            {
                return true;
            }

            var modules = file.GetMetadata() is AssemblyMetadata assembly
                ? assembly.GetModules().AsEnumerable()
                : Enumerable.Empty<ModuleMetadata>();

            return modules.Any(module =>
            {
                var reader = module.GetMetadataReader();
                return reader.TypeDefinitions
                    .Select(reader.GetTypeDefinition)
                    .Where(type => type.GetCustomAttributes().Count > 0
                        && type.GetMethods().Any(method => reader.StringComparer.Equals(reader.GetMethodDefinition(method).Name, "<Clone>$")))
                    .Any(type => IsJsonRecord(symbol.GetTypeByMetadataName(GetMetadataName(reader, type))));
            });
        }

        private static string GetMetadataName(MetadataReader reader, TypeDefinition type)
        {
            var name = reader.GetString(type.Name);
            var outer = type.GetDeclaringType();
            return !outer.IsNil ? GetMetadataName(reader, reader.GetTypeDefinition(outer)) + "+" + name
                : type.Namespace.IsNil ? name
                : reader.GetString(type.Namespace) + "." + name;
        }

        private static IEnumerable<(SyntaxNode, Diagnostic)> GetShapeErrors(RecordDeclarationSyntax node, INamedTypeSymbol record)
        {
            (SyntaxNode, Diagnostic) At(Location location, string message)
                => (node, Diagnostic.Create(unsupported, location, record.Name, message));

            var name = node.Identifier.GetLocation();
            if (record.IsValueType)
            {
                yield return At(name, "must be a record class; record structs are not supported.");
                yield break;
            }

            // IEquatable<record> is added by the compiler.
            if (record.IsAbstract
                || record.BaseType.SpecialType != SpecialType.System_Object
                || record.Interfaces.Any(type => !IsOwnEquatable(type, record)))
            {
                yield return At(name, Inheritance);
                yield break;
            }

            // An outer type's arguments are as absent as its own.
            if (record.IsGenericType)
            {
                yield return At(name, "cannot be generic; type arguments are not available on plain JSON objects.");
                yield break;
            }

            var keys = new HashSet<string>(StringComparer.Ordinal);
            var hasMembers = false;
            foreach (var member in record.GetMembers())
            {
                var syntax = member.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
                if (member.IsImplicitlyDeclared
                    || syntax is null or RecordDeclarationSyntax
                    || member is INamedTypeSymbol or IMethodSymbol { AssociatedSymbol: not null })
                {
                    continue;
                }

                hasMembers = true;
                var location = member.Locations[0];
                if (member is IPropertySymbol property && syntax is ParameterSyntax)
                {
                    if (!IsSupported(property.Type))
                    {
                        yield return At(
                            location,
                            $"cannot use type '{property.Type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)}' for property '{property.Name}'. Supported types are string, bool, int, double, enums and their nullable forms.");
                    }

                    var key = GetKey(property);
                    if (!NScript.Utils.JsonRecordKey.IsValid(key) || !keys.Add(key))
                    {
                        yield return At(location, $"has invalid or duplicate JSON key '{key}'.");
                    }

                    continue;
                }

                var isCopyConstructor = member is IMethodSymbol { MethodKind: MethodKind.Constructor, Parameters: { Length: 1 } parameters }
                    && SymbolEqualityComparer.Default.Equals(parameters[0].Type, record);
                yield return At(
                    location,
                    generatedMembers.Contains(member.Name) || isCopyConstructor
                        ? $"cannot define '{(isCopyConstructor ? "copy constructor" : member.Name)}'; its record members are generated from its JSON properties."
                        : member.IsVirtual || member.IsAbstract || member.IsOverride
                            ? $"cannot declare virtual or abstract member '{member.Name}'."
                            : $"supports only positional properties in this version; remove '{(member.Name == ".ctor" ? "constructor" : member.Name)}'.");
            }

            if (!hasMembers)
            {
                yield return At(name, "must have at least one positional property.");
            }
        }

        private static IEnumerable<(SyntaxNode, Diagnostic)> GetUseErrors(SyntaxTree tree, Compilation compilation)
        {
            var model = compilation.GetSemanticModel(tree);

            // Nothing inside nameof runs.
            return tree.GetRoot().DescendantNodes(node => !(node is InvocationExpressionSyntax call && model.GetOperation(call) is INameOfOperation))
                .SelectMany(node => new[] { GetUnsupportedUse(node, model), GetInterfaceUse(node, model) }
                    .Select(use => (node, use)))
                .Where(item => item.use.Record != null)
                .Select(item => (
                    item.node,
                    Diagnostic.Create(unsupported, item.node.GetLocation(), item.use.Record.Name, $"does not support '{item.use.Member}' yet.")));
        }

        private static bool IsOwnEquatable(INamedTypeSymbol type, INamedTypeSymbol record)
            => IsFramework(type, "System", "IEquatable`1", record.BaseType)
                && SymbolEqualityComparer.Default.Equals(type.TypeArguments[0], record);

        private static (ITypeSymbol Record, string Member) GetUnsupportedUse(SyntaxNode node, SemanticModel model)
        {
            switch (node)
            {
                case InvocationExpressionSyntax call when GetCalledName(call) is "ToString" or "Deconstruct":
                    return model.GetOperation(call) is IInvocationOperation { Instance: { } instance } invocation
                        ? Json(instance.Type, invocation.TargetMethod.Name)
                        : default;

                // `p.Equals` as a delegate: the object has no such function.
                case MemberAccessExpressionSyntax access when !(access.Parent is InvocationExpressionSyntax call && call.Expression == access):
                    return model.GetSymbolInfo(access).Symbol is IMethodSymbol { IsStatic: false, IsExtensionMethod: false } method
                        ? Json(model.GetTypeInfo(access.Expression).Type, method.Name)
                        : default;

                case InterpolationSyntax hole:
                    return Json(model.GetTypeInfo(hole.Expression).Type, "ToString");

                case BinaryExpressionSyntax add when add.IsKind(SyntaxKind.AddExpression):
                    return JoinsText(add) ? FirstJson(add.Left, add.Right) : default;

                case AssignmentExpressionSyntax append when append.IsKind(SyntaxKind.AddAssignmentExpression):
                    return JoinsText(append) ? FirstJson(append.Left, append.Right) : default;

                case AssignmentExpressionSyntax { Left: TupleExpressionSyntax or DeclarationExpressionSyntax } assignment:
                    return Deconstructed(model.GetDeconstructionInfo(assignment));

                case ForEachVariableStatementSyntax loop:
                    return Deconstructed(model.GetDeconstructionInfo(loop));

                default:
                    return default;
            }

            // A user-defined operator takes the record itself, not its text.
            bool JoinsText(ExpressionSyntax expression)
                => model.GetOperation(expression)
                    is IBinaryOperation { OperatorMethod: null, Type: { SpecialType: SpecialType.System_String } }
                    or ICompoundAssignmentOperation { OperatorMethod: null, Type: { SpecialType: SpecialType.System_String } };

            (ITypeSymbol, string) FirstJson(ExpressionSyntax left, ExpressionSyntax right)
            {
                var first = Json(model.GetTypeInfo(left).Type, "ToString");
                return first.Record != null ? first : Json(model.GetTypeInfo(right).Type, "ToString");
            }
        }

        // The object has none of the interface's methods, so a call through it would fail.
        private static (ITypeSymbol Record, string Member) GetInterfaceUse(SyntaxNode node, SemanticModel model)
            => GetConversions(node, model)
                .Concat(GetConstraints(node, model))
                .Select(conversion => FindInterfaceView(conversion.From, conversion.To, model.Compilation))
                .FirstOrDefault(use => use.Record != null);

        // The value conversions that the node makes, written or implied.
        private static IEnumerable<(ITypeSymbol From, ITypeSymbol To)> GetConversions(SyntaxNode node, SemanticModel model)
        {
            switch (node)
            {
                case CastExpressionSyntax cast:
                    yield return (model.GetTypeInfo(cast.Expression).Type, model.GetTypeInfo(cast).Type);
                    break;

                case BinaryExpressionSyntax test when test.IsKind(SyntaxKind.AsExpression) || test.IsKind(SyntaxKind.IsExpression):
                    yield return (model.GetTypeInfo(test.Left).Type, model.GetTypeInfo(test.Right).Type);
                    break;

                case PatternSyntax pattern:
                    var match = model.GetTypeInfo(pattern);
                    yield return (match.Type, match.ConvertedType);
                    break;

                case AssignmentExpressionSyntax { Left: TupleExpressionSyntax targets } assignment:
                    foreach (var part in GetParts(targets, model.GetTypeInfo(assignment.Right).Type, model.GetDeconstructionInfo(assignment), model))
                    {
                        yield return part;
                    }

                    break;

                case SpreadElementSyntax spread when model.GetOperation(spread) is ISpreadOperation operation:
                    yield return (operation.ElementType, GetElementType(model.GetTypeInfo(spread.Parent).ConvertedType));
                    break;

                case ForEachStatementSyntax loop:
                    yield return (model.GetForEachStatementInfo(loop).ElementType, model.GetDeclaredSymbol(loop)?.Type);
                    break;

                case ForEachVariableStatementSyntax { Variable: TupleExpressionSyntax targets } loop:
                    foreach (var part in GetParts(targets, model.GetForEachStatementInfo(loop).ElementType, model.GetDeconstructionInfo(loop), model))
                    {
                        yield return part;
                    }

                    break;
            }

            if (!(node is ExpressionSyntax expression))
            {
                yield break;
            }

            var info = model.GetTypeInfo(expression);
            yield return (info.Type, info.ConvertedType);

            // A method as a delegate converts each argument on the way in, and the result on the way out.
            if (info.Type == null
                && info.ConvertedType is INamedTypeSymbol { DelegateInvokeMethod: { } target }
                && model.GetSymbolInfo(expression).Symbol is IMethodSymbol source)
            {
                foreach (var (from, to) in target.Parameters.Zip(source.Parameters))
                {
                    yield return (from.Type, to.Type);
                }

                yield return (source.ReturnType, target.ReturnType);
            }
        }

        // What each target of a deconstruction gets: an element of a tuple, or an out argument of Deconstruct.
        private static IEnumerable<(ITypeSymbol From, ITypeSymbol To)> GetParts(
            TupleExpressionSyntax targets,
            ITypeSymbol source,
            DeconstructionInfo info,
            SemanticModel model)
        {
            var count = targets.Arguments.Count;
            var types = info.Method != null
                ? info.Method.Parameters.TakeLast(count).Select(parameter => parameter.Type).ToList()
                : source is INamedTypeSymbol { IsTupleType: true } tuple
                    ? tuple.TupleElements.Select(element => element.Type).ToList()
                    : new List<ITypeSymbol>();

            for (var index = 0; index < Math.Min(count, types.Count); index++)
            {
                var target = targets.Arguments[index].Expression;
                if (!(target is TupleExpressionSyntax inner))
                {
                    yield return (types[index], model.GetTypeInfo(target).Type);
                }
                else if (index < info.Nested.Length)
                {
                    foreach (var part in GetParts(inner, types[index], info.Nested[index], model))
                    {
                        yield return part;
                    }
                }
            }
        }

        private static ITypeSymbol GetElementType(ITypeSymbol collection)
            => collection is IArrayTypeSymbol array
                ? array.ElementType
                : collection?.AllInterfaces.Append(collection as INamedTypeSymbol)
                    .FirstOrDefault(type => type?.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T)
                    ?.TypeArguments[0];

        // Each type argument, written or inferred, with every type that its parameter must convert to.
        private static IEnumerable<(ITypeSymbol From, ITypeSymbol To)> GetConstraints(SyntaxNode node, SemanticModel model)
        {
            var symbol = node switch
            {
                // The Add that an element of a collection initializer calls.
                ExpressionSyntax { Parent: InitializerExpressionSyntax initializer } element
                    when initializer.IsKind(SyntaxKind.CollectionInitializerExpression) => model.GetCollectionInitializerSymbolInfo(element).Symbol,
                SimpleNameSyntax name => model.GetSymbolInfo(name).Symbol,
                _ => null,
            };

            var (parameters, arguments) = symbol switch
            {
                IMethodSymbol method => (method.TypeParameters, method.TypeArguments),
                INamedTypeSymbol type => (type.TypeParameters, type.TypeArguments),
                _ => default,
            };

            if (parameters.IsDefaultOrEmpty)
            {
                yield break;
            }

            // A constraint can name a type parameter of the method, of the type or of an outer type.
            var known = parameters.Zip(arguments).ToDictionary(
                pair => (ITypeSymbol)pair.First,
                pair => pair.Second,
                (IEqualityComparer<ITypeSymbol>)SymbolEqualityComparer.Default);
            for (var outer = symbol.ContainingType; outer != null; outer = outer.ContainingType)
            {
                foreach (var (parameter, argument) in outer.TypeParameters.Zip(outer.TypeArguments))
                {
                    known.TryAdd(parameter, argument);
                }
            }

            foreach (var (parameter, argument) in parameters.Zip(arguments))
            {
                foreach (var constraint in parameter.ConstraintTypes)
                {
                    yield return (argument, Substitute(constraint, known));
                }
            }
        }

        private static ITypeSymbol Substitute(ITypeSymbol type, Dictionary<ITypeSymbol, ITypeSymbol> known)
            => known.TryGetValue(type, out var argument)
                ? argument
                : type is INamedTypeSymbol { IsGenericType: true, IsUnboundGenericType: false, ContainingType: null } generic
                    ? generic.OriginalDefinition.Construct(generic.TypeArguments.Select(item => Substitute(item, known)).ToArray())
                    : type;

        // A record seen as an interface: itself, or as an element or type argument. A type that
        // implements an interface of itself can lead back to the same conversions, which are followed
        // once, or to ever larger types, which the two limits end. The search goes level by level, so
        // it meets each conversion at its smallest depth, and the limits cut off only the deepest ones.
        private static (ITypeSymbol Record, string Member) FindInterfaceView(ITypeSymbol from, ITypeSymbol to, Compilation compilation)
        {
            const int MaxDepth = 8;
            const int MaxConversions = 1000;
            var seen = new HashSet<(ITypeSymbol, ITypeSymbol)>();
            var pending = new Queue<(ITypeSymbol From, ITypeSymbol To, int Depth)>();
            pending.Enqueue((from, to, 0));
            while (pending.Count > 0 && seen.Count < MaxConversions)
            {
                var (source, target, depth) = pending.Dequeue();
                if (source == null || target == null || SymbolEqualityComparer.Default.Equals(source, target) || !seen.Add((source, target)))
                {
                    continue;
                }

                if (target.TypeKind == TypeKind.Interface && IsJsonRecord(source))
                {
                    return (source, target.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat));
                }

                if (depth < MaxDepth)
                {
                    foreach (var (innerSource, innerTarget) in GetInnerConversions(source, target, compilation))
                    {
                        pending.Enqueue((innerSource, innerTarget, depth + 1));
                    }
                }
            }

            return default;
        }

        // The conversions that a conversion consists of.
        private static IEnumerable<(ITypeSymbol From, ITypeSymbol To)> GetInnerConversions(ITypeSymbol from, ITypeSymbol to, Compilation compilation)
        {
            var none = Enumerable.Empty<(ITypeSymbol, ITypeSymbol)>();
            if (from is ITypeParameterSymbol parameter)
            {
                return parameter.ConstraintTypes.Select(type => ((ITypeSymbol)type, to));
            }

            if (IsNullable(from) || IsNullable(to))
            {
                return new[] { (WithoutNullable(from), WithoutNullable(to)) };
            }

            if (from is IArrayTypeSymbol fromArray && to is IArrayTypeSymbol toArray)
            {
                return new[] { (fromArray.ElementType, toArray.ElementType) };
            }

            if (!(to is INamedTypeSymbol { IsGenericType: true } target))
            {
                return none;
            }

            if (target.IsTupleType)
            {
                return from is INamedTypeSymbol { IsTupleType: true } source ? source.TypeArguments.Zip(target.TypeArguments) : none;
            }

            var implementations = from.AllInterfaces.Append(from as INamedTypeSymbol)
                .Where(type => SymbolEqualityComparer.Default.Equals(type?.OriginalDefinition, target.OriginalDefinition))
                .ToList();
            if (implementations.Contains(target, SymbolEqualityComparer.Default))
            {
                return none;
            }

            // An array converts to IList<T> when its elements convert to T, although T is invariant.
            if (from is IArrayTypeSymbol array)
            {
                return target.TypeArguments.Length == 1 && compilation.ClassifyCommonConversion(from, target).IsImplicit
                    ? new[] { (array.ElementType, target.TypeArguments[0]) }
                    : none;
            }

            // Variance. An implementation that does not convert is not used.
            return implementations
                .Where(type => compilation.ClassifyCommonConversion(type, target).IsImplicit)
                .SelectMany(type => target.OriginalDefinition.TypeParameters.Select((item, index) =>
                    item.Variance == VarianceKind.In
                        ? (target.TypeArguments[index], type.TypeArguments[index])
                        : (type.TypeArguments[index], target.TypeArguments[index])));
        }

        private static bool IsNullable(ITypeSymbol type) => type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;

        private static ITypeSymbol WithoutNullable(ITypeSymbol type) => IsNullable(type) ? ((INamedTypeSymbol)type).TypeArguments[0] : type;
        private static (ITypeSymbol Record, string Member) Json(ITypeSymbol type, string member)
            => IsJsonRecord(type) ? (type, member) : default;

        private static (ITypeSymbol Record, string Member) Deconstructed(DeconstructionInfo info)
        {
            var record = info.Method is { IsExtensionMethod: false } method ? Json(method.ContainingType, "Deconstruct") : default;
            return record.Record != null
                ? record
                : info.Nested.Select(Deconstructed).FirstOrDefault(nested => nested.Record != null);
        }

        private static string GetCalledName(InvocationExpressionSyntax call)
            => call.Expression switch
            {
                MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
                MemberBindingExpressionSyntax binding => binding.Name.Identifier.ValueText,
                _ => null,
            };

        private static bool IsSupported(ITypeSymbol type)
        {
            if (type is INamedTypeSymbol { OriginalDefinition: { SpecialType: SpecialType.System_Nullable_T } } nullable)
            {
                type = nullable.TypeArguments[0];
            }

            // C# reports an error type itself.
            return type.TypeKind is TypeKind.Enum or TypeKind.Error
                || type.SpecialType is SpecialType.System_String
                    or SpecialType.System_Boolean
                    or SpecialType.System_Int32
                    or SpecialType.System_Double;
        }

        // The same rules, in the same order, as ConverterContext.GetNameFromAttribute.
        private static string GetKey(IPropertySymbol property)
        {
            var attributes = property.GetAttributes();
            if (attributes.FirstOrDefault(attribute => IsNScriptAttribute(attribute, "ScriptNameAttribute")) is { ConstructorArguments: { Length: 1 } arguments })
            {
                return arguments[0].Value as string;
            }

            var preservesName = attributes.Any(attribute => IsNScriptAttribute(attribute, "PreserveNameAttribute"))
                && !attributes.Any(attribute => IsNScriptAttribute(attribute, "PreserveCaseAttribute"));
            return preservesName ? char.ToLowerInvariant(property.Name[0]) + property.Name.Substring(1) : property.Name;
        }
    }
}