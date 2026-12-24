namespace NScript.Csc.Lib
{
    using JsCsc.Lib.Serialization;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Symbols;
    using Mono.Cecil;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    internal class BoundAstToAstBase
        : BoundAstToNotImplemented<SerializationContext, AstBase>
    {
        private int id = 0;

        /// <summary>
        /// The expression of the innermost expression statement, so a
        /// void-returning operator can tell whether its value is used.
        /// </summary>
        private BoundExpression statementExpression;

        /// <summary>
        /// Numbers the compiler temps. C# names cannot hold <c>$</c>, so a
        /// temp never clashes with a user local.
        /// </summary>
        private int tempId = 0;

        /// <summary>Names for the nameless locals in a body that Roslyn generated.</summary>
        private readonly Dictionary<LocalSymbol, string> synthesizedLocals
            = new Dictionary<LocalSymbol, string>();

        /// <summary>True while reading the <c>GetHashCode</c> that Roslyn generated for a record.</summary>
        private bool isRecordHashCode;

        private LinkedList<(int id, BoundNode nodeBlock, List<string> localFunctions)> scopeBlockStack
            = new LinkedList<(int, BoundNode, List<string>)>();

        public MethodBody GetMethodBody(
            MethodSymbol methodSymbol,
            BoundNode boundNode,
            BoundStatementList initializers,
            SerializationContext arg)
        {
            if (methodSymbol.Name.StartsWith("PostRaw")
                || methodSymbol.Name == "TestNestedFunctionScoped")
            { }

            _ = arg
                .SymbolSerializer
                .GetMethodSpecId(methodSymbol);

            isRecordHashCode = methodSymbol is SynthesizedRecordGetHashCode;
            var parameterBlock =
                boundNode == null
                ? null
                : GetParameterBlock(methodSymbol, boundNode, initializers, arg);

            // TODO: Make note of [Script] Attribute in case of empty body.
            var rv = new MethodBody
            {
                MethodId = arg
                    .SymbolSerializer
                    .GetMethodSpecId(methodSymbol),
                Body = parameterBlock,
                FileName = boundNode?.SyntaxTree.FilePath,
                Location = boundNode?.Syntax.GetSerLoc(),
                BlockKind = GetBlockKind(methodSymbol)
            };

            return rv;
        }

        private ParameterBlock GetParameterBlock(
            MethodSymbol methodSymbol,
            BoundNode boundNode,
            BoundStatementList initializers,
            SerializationContext arg)
            => boundNode switch
            {
                BoundBlock block => Visit(block, arg, methodSymbol, initializers),
                BoundStatementList statements => Visit(statements, arg, methodSymbol),
                _ => throw new NotSupportedException($"Unsupported method body node: {boundNode.Kind}")
            };

        public ParameterSer Visit(ParameterSymbol parameter, SerializationContext arg)
        {
            var attributes = ParameterAttributes.None;
            var paramName = parameter.Name;

            switch (parameter.RefKind)
            {
                case RefKind.Out:
                    attributes = ParameterAttributes.Out;
                    break;

                case RefKind.Ref:
                    attributes = ParameterAttributes.Out | ParameterAttributes.In;
                    break;

                case RefKind.RefReadOnly:
                    paramName = "this";
                    break;
            }

            return new ParameterSer
            {
                Modifier = (int)attributes,
                Type = arg.SymbolSerializer.GetTypeSpecId(parameter.Type),
                Name = paramName
            };
        }

        public ParameterBlock Visit(
            BoundBlock node,
            SerializationContext arg,
            MethodSymbol methodSymbol,
            BoundStatementList parentBlockWithInitializers)
        {
            var rv = new ParameterBlock
            {
                Location = node.Syntax.GetSerLoc(),
                Id = ++id,
                LocalFunctions = new List<string>(),
                BlockKind = GetBlockKind(methodSymbol)
            };

            _ = scopeBlockStack.AddFirst((rv.Id, node, rv.LocalFunctions));

            // Expression can be null for static field initializer constructors.
            rv.IsMethodOwned = true;
            rv.Parameters = methodSymbol
                .Parameters
                .Select(_ => Visit(_, arg))
                .ToList();

            IEnumerable<BoundStatement> statements = null;
            if (parentBlockWithInitializers != null)
            {
                statements = parentBlockWithInitializers
                    .Statements
                    .Where(_ => _ != node);
            }

            if (node != null)
            {
                if (statements != null)
                { statements = statements.Concat(node.Statements); }
                else
                { statements = node.Statements; }
            }

            rv.Statements = statements == null
                ? null
                : statements
                    .Where(_ => !(_ is BoundSequencePointWithSpan))
                    .Select(_ => VisitToStatement(_, arg))
                    .Where(_ => _ != null)
                    .ToList();

            scopeBlockStack.RemoveFirst();
            return rv;
        }

        public ParameterBlock Visit(
            BoundStatementList node,
            SerializationContext arg,
            MethodSymbol methodSymbol)
        {
            var rv = new ParameterBlock
            {
                Location = node.Syntax.GetSerLoc(),
                Id = ++id,
                LocalFunctions = new List<string>(),
                BlockKind = GetBlockKind(methodSymbol),
                IsMethodOwned = true,
                Parameters = methodSymbol
                    .Parameters
                    .Select(_ => Visit(_, arg))
                    .ToList(),
            };

            _ = scopeBlockStack.AddFirst((rv.Id, node, rv.LocalFunctions));
            rv.Statements = node.Statements
                .Where(_ => !(_ is BoundSequencePointWithSpan))
                .Select(_ => VisitToStatement(_, arg))
                .Where(_ => _ != null)
                .ToList();
            scopeBlockStack.RemoveFirst();
            return rv;
        }

        public override AstBase DefaultVisit(BoundNode node, SerializationContext arg)
            => throw new NotImplementedException($"{node.Kind} Visit not implemented");

        public override AstBase VisitAddressOfOperator(BoundAddressOfOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitAnonymousObjectCreationExpression(BoundAnonymousObjectCreationExpression node, SerializationContext arg)
            => new NewAnonymoustype
            {
                Location = node.Syntax.Location.GetSerLoc(),
                Initializers = Enumerable
                    .Range(0, node.Declarations.Length)
                    .Select(_ =>
                    {
                        var property = node.Declarations[_];
                        var expr = node.Arguments[0];
                        return new
                        {
                            key = property.Property.Name,
                            val = (ExpressionSer)Visit(expr, arg)
                        };
                    })
                    .Where(_ => _ != null)
                    .ToDictionary(_ => _.key, _ => _.val)
            };

        public override AstBase VisitAnonymousPropertyDeclaration(BoundAnonymousPropertyDeclaration node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitArgList(BoundArgList node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitArgListOperator(BoundArgListOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitArrayAccess(BoundArrayAccess node, SerializationContext arg)
            // Roslyn binds `a[range]` on an array as an array access with a Range index.
            => node.Indices.Length == 1
                && node.Expression.Type is ArrayTypeSymbol arrayType
                && IsSystemRange(node.Indices[0].Type as NamedTypeSymbol)
                ? CallGetSubArray(
                    arrayType,
                    (ExpressionSer)Visit(node.Expression, arg),
                    (ExpressionSer)Visit(node.Indices[0], arg),
                    node.Syntax.Location.GetSerLoc(),
                    arg)
                : new ElementAccessExpression
            {
                Location = node.Syntax.Location.GetSerLoc(),
                Left = (ExpressionSer)Visit(node.Expression, arg),
                Arguments = node
                    .Indices
                .Select(_ => new MethodCallArg
                {
                    IsByRef = false,
                    Value = (ExpressionSer)Visit(_, arg)
                })
                .ToList()
            };

        public override AstBase VisitArrayCreation(BoundArrayCreation node, SerializationContext arg)
            => new ArrayCreationExpression
            {
                Location = node.Syntax.Location.GetSerLoc(),
                ArrayType = arg.SymbolSerializer.GetTypeSpecId(node.Type),
                ElementType = arg.SymbolSerializer.GetTypeSpecId(((ArrayTypeSymbol)node.Type).ElementType),
                Initializers = node.InitializerOpt?
                    .Initializers
                    .Select(_ => (ExpressionSer)Visit(_, arg))
                    .ToList(),
                Arguments = node.InitializerOpt != null
                    ? null
                    : node.Bounds
                        .Select(_ => (ExpressionSer)Visit(_, arg))
                        .ToList()
            };

        public override AstBase VisitArrayInitialization(BoundArrayInitialization node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitArrayLength(BoundArrayLength node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitAsOperator(BoundAsOperator node, SerializationContext arg)
            => new AsExpression
            {
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type),
                Expression = (ExpressionSer)Visit(node.Operand, arg)
            };

        public override AstBase VisitAssignmentOperator(BoundAssignmentOperator node, SerializationContext arg)
            => node.Left is BoundDiscardExpression
            ? (ExpressionSer)Visit(node.Right, arg)
            : IsReorderedWithEffects(node.Left)
            ? ReorderedIndexerAssignment(node, arg)
            : IsExtensionProperty(node.Left)
            ? ExtensionPropertyAssignment(node, arg)
            : !node.IsRef
                && ((IsSetterTarget(node.Left) && !ReferenceEquals(node, statementExpression))
                    || IsSpilledFromEnd(node.Left))
            ? AssignmentValue(node, arg)
            : new BinaryExpression
            {
                Left = (ExpressionSer)Visit(node.Left, arg),
                Right = (ExpressionSer)Visit(node.Right, arg),
                Operator = (int)CLR.AST.BinaryOperator.Assignment,
                Location = node.Syntax.Location.GetSerLoc()
            };

        /// <summary>
        /// <c>x.P = v</c> calls the setter. A setter call has no value, so used
        /// as a value it becomes <c>(t = v, set(x, t), t)</c>.
        /// </summary>
        private ExpressionSer ExtensionPropertyAssignment(BoundAssignmentOperator node, SerializationContext arg)
        {
            var property = ((BoundPropertyAccess)node.Left).PropertySymbol;
            if (ReferenceEquals(node, statementExpression))
            {
                return ToExtensionCall(
                    property.SetMethod,
                    ((BoundPropertyAccess)node.Left).ReceiverOpt,
                    new[] { node.Right },
                    null,
                    node.Syntax,
                    arg);
            }

            return AssignmentValue(node, arg);
        }

        /// <summary>
        /// <c>x = v</c> used as a value, where the write is a setter call:
        /// <c>(t = v, set(x, t), t)</c> (#226). <c>x[^i] = v</c> whose receiver has side
        /// effects comes here too: a read of it is a sequence, which cannot be written to, so
        /// the receiver and the offset go into temps before the write.
        /// </summary>
        private ExpressionSer AssignmentValue(BoundAssignmentOperator node, SerializationContext arg)
        {
            var effects = new List<ExpressionSer>();
            var access = SpillTarget(node.Left, effects, HasEffects(node.Right), arg);
            if (ReferenceEquals(node, statementExpression) || !access.WriteIsCall)
            {
                effects.Add(access.Write((ExpressionSer)Visit(node.Right, arg)));
                return Sequence(effects, node);
            }

            // The setter can change what the right side reads, so only a
            // constant is read again after it.
            var value = Once(node.Right, effects, false, arg);
            effects.Add(access.Write(value()));
            effects.Add(value());
            return Sequence(effects, node);
        }

        public override AstBase VisitAttribute(BoundAttribute node, SerializationContext arg) => throw new NotImplementedException();

        private AstBase AwaitableValue
        { get; set; }

        public override AstBase VisitAwaitExpression(BoundAwaitExpression node, SerializationContext arg)
        {
            var expr = (ExpressionSer)Visit(node.Expression, arg);
            this.AwaitableValue = expr;
            var methodCall = (MethodCallExpression)Visit(node.AwaitableInfo.GetAwaiter, arg);

            return new AwaitExpression
            {
                GetAwaiterMethodCall = methodCall,
                Expression = expr
            };
        }

        public override AstBase VisitAwaitableValuePlaceholder(BoundAwaitableValuePlaceholder node, SerializationContext arg)
        {
            return AwaitableValue;
        }


        public override AstBase VisitBadExpression(BoundBadExpression node, SerializationContext arg) => null;

        public override AstBase VisitBadStatement(BoundBadStatement node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitBaseReference(BoundBaseReference node, SerializationContext arg)
            => new BaseThisExpression { Location = node.Syntax.Location.GetSerLoc() };

        public override AstBase VisitBinaryOperator(BoundBinaryOperator node, SerializationContext arg)
        {
            var op = node.OperatorKind;
            var isLifted = IsLifted(op);
            _ = IsChecked(op);
            var typeMask = op & BinaryOperatorKind.TypeMask;
            if (typeMask == BinaryOperatorKind.UserDefined)
            {
                return UserDefinedBinaryOperator(
                    node,
                    arg,
                    node.BinaryOperatorMethod!,
                    node.OperatorKind & (BinaryOperatorKind.OpMask | BinaryOperatorKind.Logical),
                    IsLifted(node.OperatorKind));
            }

            var nscriptOp = GetNScriptOperator(op);
            if (isRecordHashCode && typeMask == BinaryOperatorKind.Int)
            {
                return RecordHashCodeStep(node, nscriptOp, arg);
            }

            if (typeMask == BinaryOperatorKind.Delegate
                && (nscriptOp == CLR.AST.BinaryOperator.Equals || nscriptOp == CLR.AST.BinaryOperator.NotEquals)
                && DelegateEqualityMethod(nscriptOp, node, arg) is { } delegateEquality)
            {
                return UserDefinedBinaryOperator(
                    node,
                    arg,
                    delegateEquality,
                    op & (BinaryOperatorKind.OpMask | BinaryOperatorKind.Logical),
                    isLifted);
            }

            if (typeMask <= BinaryOperatorKind.Bool
                || typeMask == BinaryOperatorKind.Enum
                || typeMask == BinaryOperatorKind.Delegate
                || typeMask == BinaryOperatorKind.Dynamic
                || nscriptOp == CLR.AST.BinaryOperator.Equals
                || nscriptOp == CLR.AST.BinaryOperator.NotEquals
                || (nscriptOp == CLR.AST.BinaryOperator.Plus
                    && (typeMask == BinaryOperatorKind.String
                        || typeMask == BinaryOperatorKind.StringAndObject
                        || typeMask == BinaryOperatorKind.ObjectAndString
                        || typeMask == BinaryOperatorKind.EnumAndUnderlying)))
            {
                return new BinaryExpression
                {
                    IsLifted = isLifted,
                    Left = (ExpressionSer)Visit(node.Left, arg),
                    Right = (ExpressionSer)Visit(node.Right, arg),
                    Operator = (int)nscriptOp,
                    Location = node.Syntax.Location.GetSerLoc()
                };
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        /// <summary>
        /// Roslyn combines a record's hash codes as <c>hash * -1521134295 + next</c> and relies on
        /// int overflow. JS numbers do not wrap, so the product loses its low bits and later members
        /// stop counting. This writes <c>(hash * 31 + next) | 0</c> instead, which stays exact.
        /// </summary>
        private AstBase RecordHashCodeStep(
            BoundBinaryOperator node,
            CLR.AST.BinaryOperator nscriptOp,
            SerializationContext arg)
        {
            var isProduct = nscriptOp == CLR.AST.BinaryOperator.Mul;
            var left = (ExpressionSer)Visit(node.Left, arg);
            var step = new BinaryExpression
            {
                // A base record's own GetHashCode may return a number outside int.
                Left = isProduct ? ToInt(left) : left,
                Right = isProduct
                    ? new IntLiteralExpression { Value = 31 }
                    : (ExpressionSer)Visit(node.Right, arg),
                Operator = (int)nscriptOp,
                Location = node.Syntax.Location.GetSerLoc()
            };

            return isProduct ? step : ToInt(step);

            BinaryExpression ToInt(ExpressionSer value) => new BinaryExpression
            {
                Left = value,
                Right = new IntLiteralExpression { Value = 0 },
                Operator = (int)CLR.AST.BinaryOperator.BitwiseOr,
                Location = node.Syntax.Location.GetSerLoc()
            };
        }

        /// <summary>
        /// C# delegate <c>==</c>/<c>!=</c> compares invocation lists, so two separately built
        /// <c>a + b</c> are equal; JS <c>==</c> only matches the same object. Returns System.Delegate's
        /// operator for such a comparison (#290), or null to keep plain JS: when either side is a
        /// constant null, as in <c>handler != null</c>, a reference check is already exact.
        /// </summary>
        private static MethodSymbol DelegateEqualityMethod(
            CLR.AST.BinaryOperator nscriptOp,
            BoundBinaryOperator node,
            SerializationContext arg)
        {
            if (node.Left.ConstantValueOpt?.IsNull == true || node.Right.ConstantValueOpt?.IsNull == true)
            {
                return null;
            }

            return arg.Compilation.GetSpecialType(SpecialType.System_Delegate)
                .GetMembers(nscriptOp == CLR.AST.BinaryOperator.Equals ? "op_Equality" : "op_Inequality")
                .OfType<MethodSymbol>()
                .FirstOrDefault(m => m.ParameterCount == 2);
        }

        private AstBase UserDefinedBinaryOperator(
            BoundBinaryOperator node,
            SerializationContext arg,
            MethodSymbol methodSymbol,
            BinaryOperatorKind binaryOperator,
            bool isLifted)
            => new UserDefinedBinaryOrUnaryOpExpression
            {
                Method = arg.SymbolSerializer.GetMethodSpecId(methodSymbol),
                Arguments = ToArgs(
                       methodSymbol,
                       new List<BoundExpression> { node.Left, node.Right },
                        arg),
                Location = node.Syntax.Location.GetSerLoc(),
                Instance = null,
                IsLifted = isLifted,
                Operator = (int)GetNScriptOperator(binaryOperator)
            };

        public override AstBase VisitBlock(BoundBlock node, SerializationContext arg)
        {
            // The `if` in a body that Roslyn generated, as in a record's ToString, is already
            // lowered to: jump to end when false; consequence; end.
            if (node.Statements.Length == 3
                && node.Statements[0] is BoundConditionalGoto { JumpIfTrue: false } jump
                && node.Statements[2] is BoundLabelStatement end
                && jump.Label == end.Label)
            {
                return new IfStatement
                {
                    Condition = (ExpressionSer)Visit(jump.Condition, arg),
                    TrueStatement = VisitToStatement(node.Statements[1], arg)
                };
            }

            _ = scopeBlockStack.AddFirst((++id, node, new List<string>()));
            try
            {
                return new ExplicitBlockSer
                {
                    Id = id,
                    LocalFunctions = scopeBlockStack.First.Value.localFunctions,
                    Statements = node
                        .Statements
                        .Select(_ => VisitToStatement(_, arg))
                        .Where(_ => _ != null)
                        .ToList()
                };
            }
            finally
            { scopeBlockStack.RemoveFirst(); }
        }

        public override AstBase VisitBreakStatement(BoundBreakStatement node, SerializationContext arg)
            => new BreakStatement { Location = node.Syntax.GetSerLoc() };

        public override AstBase VisitCall(BoundCall node, SerializationContext arg)
        {
            // TODO: validate Method has full TypeInfo, e.g. generic arguments
            var isStatic = node.Method.ContainingSymbol.IsStatic
                || node.Method.IsStatic;

            var argumentOrdering = (node.ArgsToParamsOpt != null
                && node.ArgsToParamsOpt.Length != 0
                && IsJumbled(node.ArgsToParamsOpt.ToList()))
                ? node.ArgsToParamsOpt.ToList()
                : null;

            if (node.Method.MethodKind == MethodKind.DelegateInvoke)
            {
                return new DelegateInvocationExpression
                {
                    Arguments = ToArgs(node.Method, node.Arguments, arg, argumentOrdering),
                    Location = node.Syntax.Location.GetSerLoc(),
                    Instance = (ExpressionSer)Visit(node.ReceiverOpt, arg),
                    ArgumentOrderOpt = argumentOrdering
                };
            }

            if (node.Method.MethodKind == MethodKind.LocalFunction)
            {
                return new LocalMethodCallExpression
                {
                    MethodName = node.Method.Name,
                    ReturnType = arg.SymbolSerializer.GetTypeSpecId(
                                node.Method.ReturnType),
                    Arguments = ToArgs(node.Method, node.Arguments, arg, argumentOrdering),
                    TypeParameters = new List<int>(),
                    Location = node.Syntax.Location.GetSerLoc(),
                    ArgumentOrderOpt = argumentOrdering
                };
            }

            if (node.Method.IsExtensionBlockMember())
            {
                return ToExtensionCall(
                    node.Method,
                    node.ReceiverOpt,
                    node.Arguments,
                    argumentOrdering,
                    node.Syntax,
                    arg);
            }

            return new MethodCallExpression
            {
                Method = arg.SymbolSerializer.GetMethodSpecId(
                        node.Method),
                Arguments = ToArgs(node.Method, node.Arguments, arg, argumentOrdering),
                Location = node.Syntax.Location.GetSerLoc(),
                Instance = !isStatic
                        ? (ExpressionSer)Visit(node.ReceiverOpt, arg)
                        : null,
                ArgumentOrderOpt = argumentOrdering
            };
        }

        public override AstBase VisitCatchBlock(BoundCatchBlock node, SerializationContext arg)
        {
            _ = scopeBlockStack.AddFirst((++id, node, new List<string>()));
            var blockId = id;
            try
            {
                if (node.ExceptionFilterPrologueOpt != null)
                {
                    throw new NotImplementedException("exception filter prologue");
                }

                var statements = new List<StatementSer>();

                // A `when` filter opens the block, marked so it is not read as a throw (O2).
                if (node.ExceptionFilterOpt != null)
                {
                    statements.Add(new ThrowStatement
                    {
                        Location = node.ExceptionFilterOpt.Syntax.Location.GetSerLoc(),
                        IsExceptionFilter = true,
                        Expression = (ExpressionSer)Visit(node.ExceptionFilterOpt, arg)
                    });
                }

                statements.AddRange(node
                    .Body
                    .Statements
                    .Select(_ => VisitToStatement(_, arg))
                    .Where(_ => _ != null));
                return new CatchBlock
                {
                    Block = new ExplicitBlockSer
                    {
                        Id = blockId,
                        LocalFunctions = scopeBlockStack.First.Value.localFunctions,
                        Statements = statements
                    },
                    CatchType = !TypeSymbol.Equals(node.ExceptionTypeOpt, null)
                        ? arg.SymbolSerializer.GetTypeSpecId(node.ExceptionTypeOpt)
                        : (int?)null,
                    LocalVariable = node.ExceptionSourceOpt != null
                        ? ((LocalVariableRefExpression)VisitLocal((BoundLocal)node.ExceptionSourceOpt, arg)).LocalVariable
                        : null
                };
            }
            finally
            {
                scopeBlockStack.RemoveFirst();
            }
        }

        public override AstBase VisitCollectionElementInitializer(BoundCollectionElementInitializer node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitCollectionInitializerExpression(BoundCollectionInitializerExpression node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitCollectionExpression(BoundCollectionExpression node, SerializationContext arg)
        {
            // Phase F1 — array (T[]) target: spread sources include T[] and List<T>.
            // Phase F4 — List<T> target: literal-only and with spread sources
            // whose static type is List<T> or T[]. Lowers to
            // `new List<T>()` + Add/AddRange calls via the existing
            // NewCollectionInitializerExpression pipeline.
            // Phase F5 — list-shaped BCL interface targets
            // (IEnumerable<T> / IList<T> / ICollection<T> /
            // IReadOnlyList<T> / IReadOnlyCollection<T>) collapse to the
            // same `new List<T>()` + Add/AddRange lowering used by F4: every
            // one of these interfaces is implemented by List<T>, and the JS
            // runtime has no notion of an "interface type", so the static
            // type information is preserved at the C# call site only.
            // Phase F5 also adds IEnumerable<T> spread sources for both
            // T[] and List<T> targets via the existing AddRange(IEnumerable<T>)
            // overload (List<T> target) or a synthesised
            // `new List<T>(); AddRange(src); ToArray()` bridge (T[] target).
            // Phase F6 — index/range sub-spreads (`[..src[1..3]]`) ride
            // transparently on top of the C# 8 indices/ranges back-fill: the
            // sub-spread source is rewritten by the VisitImplicitIndexerAccess
            // visitor into a `RuntimeHelpers.GetSubArray<T>(...)` call which
            // then flows through the existing F1 array-source converter.
            //
            // Non-Goals (out of scope, will not be supported):
            //   - [CollectionBuilder]-attributed user types — depend on
            //     Span<T>/ReadOnlySpan<T>, which are Non-Goals for NScript
            //     (see docs/language/limitations.md).
            //   - Span<T> / ReadOnlySpan<T> targets and `params Span<T>`.
            if (node.Type is ArrayTypeSymbol arrayType)
            {
                return VisitArrayCollectionExpression(node, arrayType, arg);
            }

            if (node.Type is NamedTypeSymbol namedType)
            {
                if (IsSystemCollectionsGenericList(namedType))
                {
                    return VisitListCollectionExpression(node, namedType, arg);
                }

                var listFromInterface = TryConstructListFromListShapedInterface(namedType);
                if (listFromInterface is object)
                {
                    return VisitListCollectionExpression(node, listFromInterface, arg);
                }
            }

            throw new NotSupportedException(
                $"Collection expressions targeting '{node.Type}' are not yet supported. " +
                "Phase F4 supports T[] and List<T> targets; Phase F5 supports the five " +
                "list-shaped BCL interface targets (IEnumerable<T>, IList<T>, " +
                "ICollection<T>, IReadOnlyList<T>, IReadOnlyCollection<T>). " +
                "[CollectionBuilder] types and Span<T>/ReadOnlySpan<T> are Non-Goals; " +
                "see docs/language/limitations.md.");
        }

        private AstBase VisitArrayCollectionExpression(
            BoundCollectionExpression node,
            ArrayTypeSymbol arrayType,
            SerializationContext arg)
        {
            var location = node.Syntax.Location.GetSerLoc();
            var elementType = arrayType.ElementType;

            var elements = new List<CollectionExpressionElementSer>(node.Elements.Length);
            foreach (var element in node.Elements)
            {
                CollectionExpressionElementSer serElement;
                if (element is BoundCollectionExpressionSpreadElement spread)
                {
                    serElement = new SpreadElementSer
                    {
                        Location = element.Syntax.Location.GetSerLoc(),
                        Operand = BuildArrayTargetSpreadOperand(spread, arg),
                    };
                }
                else if (element is BoundExpression expr)
                {
                    serElement = new LiteralElementSer
                    {
                        Location = element.Syntax.Location.GetSerLoc(),
                        Operand = (ExpressionSer)Visit(expr, arg),
                    };
                }
                else
                {
                    throw new NotSupportedException(
                        $"Unsupported collection-expression element kind '{element.Kind}'. "
                        + "Supported shapes are literal expressions and spread sources whose static "
                        + "type is T[], List<T>, or one of the list-shaped BCL interfaces.");
                }

                elements.Add(serElement);
            }

            return new CollectionExpressionSer
            {
                Location = location,
                ElementType = arg.SymbolSerializer.GetTypeSpecId(elementType),
                Elements = elements,
            };
        }

        // Builds the serialised operand for a spread element inside a T[]-target
        // collection expression. Array sources pass through unchanged; List<T>
        // sources are normalised by routing through `List<T>.ToArray()` so the
        // existing F1 array-source converter (`ArrayWithSpreadsConverter`) handles
        // both shapes uniformly. IEnumerable<T> sources are bridged through a
        // synthesised `new List<T>(); AddRange(src); ToArray()` chain so they
        // collapse onto the same array-source converter.
        private ExpressionSer BuildArrayTargetSpreadOperand(
            BoundCollectionExpressionSpreadElement spread,
            SerializationContext arg)
        {
            var sourceType = spread.Expression.Type;
            var visitedExpression = (ExpressionSer)Visit(spread.Expression, arg);
            var spreadLocation = spread.Syntax.Location.GetSerLoc();

            if (sourceType is ArrayTypeSymbol)
            {
                return visitedExpression;
            }

            if (sourceType is NamedTypeSymbol namedSource
                && IsSystemCollectionsGenericList(namedSource))
            {
                return BuildToArrayCall(namedSource, visitedExpression, spreadLocation, arg);
            }

            // Phase F5 — IEnumerable<T> spread source. Synthesise
            // `new List<T>(); AddRange(src); ToArray()` so the existing
            // F1 array-source converter handles the result uniformly.
            // The element type is recovered from the IEnumerable<T> the
            // bound expression carries (or the IEnumerable<T> any other
            // list-shaped BCL interface is constructed over).
            if (sourceType is NamedTypeSymbol enumerableSource
                && TryGetListShapedInterfaceElementType(enumerableSource) is TypeSymbol elementType
                && TryFindSiblingListType(enumerableSource) is NamedTypeSymbol siblingList)
            {
                var listOfT = siblingList.Construct(elementType);
                return BuildEnumerableToArrayBridge(
                    listOfT,
                    enumerableSource,
                    visitedExpression,
                    spreadLocation,
                    arg);
            }

            throw new NotSupportedException(
                $"Spread element source type '{sourceType}' is not yet supported "
                + "inside a T[] target collection expression. Phase F5 supports "
                + "T[], List<T>, and the list-shaped BCL interfaces "
                + "(IEnumerable<T>, IList<T>, ICollection<T>, IReadOnlyList<T>, "
                + "IReadOnlyCollection<T>) as spread sources.");
        }

        // Emits a `<source>.ToArray()` MethodCallExpression for a constructed
        // List<T> source. Centralised so the same shape is reused by the
        // direct-List path and the IEnumerable bridge below.
        private static MethodCallExpression BuildToArrayCall(
            NamedTypeSymbol listType,
            ExpressionSer instance,
            JsCsc.Lib.Serialization.LocationSer location,
            SerializationContext arg)
        {
            var toArray = listType
                .GetMembers("ToArray")
                .OfType<MethodSymbol>()
                .FirstOrDefault(m => m.ParameterCount == 0
                    && m.MethodKind == MethodKind.Ordinary);

            if (toArray == null)
            {
                throw new InvalidOperationException(
                    $"Could not find parameterless 'ToArray' method on '{listType}'. "
                    + "Required to lower a List<T> spread source into a T[] target collection expression.");
            }

            return new MethodCallExpression
            {
                Location = location,
                Method = arg.SymbolSerializer.GetMethodSpecId(toArray),
                Instance = instance,
                Arguments = new List<MethodCallArg>(),
            };
        }

        // Bridges an IEnumerable<T>-shaped spread source into a T[] target by
        // synthesising `new List<T>() { AddRange(src) }.ToArray()`. The
        // intermediate List<T> is built via NewCollectionInitializerExpression
        // (the same shape used by VisitListCollectionExpression) so no new
        // ProtoBuf tag or Stage-2 converter is needed; ToArray() collapses the
        // result onto the existing F1 array-source converter path.
        private static ExpressionSer BuildEnumerableToArrayBridge(
            NamedTypeSymbol listType,
            NamedTypeSymbol enumerableSourceType,
            ExpressionSer source,
            JsCsc.Lib.Serialization.LocationSer location,
            SerializationContext arg)
        {
            var ctor = ResolveParameterlessCtor(
                listType,
                "bridge an IEnumerable<T> spread source into a T[] target");

            var addRange = ResolveAddRangeOverload(listType, enumerableSourceType);
            if (addRange == null)
            {
                throw new InvalidOperationException(
                    $"Could not find an 'AddRange' overload on '{listType}' accepting "
                    + $"'{enumerableSourceType}'. Required to bridge an IEnumerable<T> "
                    + "spread source into a T[] target collection expression.");
            }

            var listExpression = new NewCollectionInitializerExpression
            {
                Location = location,
                Type = arg.SymbolSerializer.GetTypeSpecId(listType),
                Method = arg.SymbolSerializer.GetMethodSpecId(ctor),
                Arguments = new List<MethodCallArg>(),
                ItemInitializers = new List<MethodCallExpression>
                {
                    new MethodCallExpression
                    {
                        Location = location,
                        Method = arg.SymbolSerializer.GetMethodSpecId(addRange),
                        Instance = null,
                        Arguments = new List<MethodCallArg>
                        {
                            new MethodCallArg { Value = source },
                        },
                    },
                },
            };

            return BuildToArrayCall(listType, listExpression, location, arg);
        }

        // Lowers a C# 12 collection expression whose target is List<T> into a
        // NewCollectionInitializerExpression: `new List<T>()` plus a sequence of
        // `Add(elem)` / `AddRange(spread)` calls. This reuses the existing
        // collection-initializer Stage-2 path (InlineCollectionInitializationExpression),
        // so no new ProtoBuf tag or Stage-2 converter is needed.
        // Also reused by the F5 BCL-interface dispatch
        // (TryConstructListFromListShapedInterface): when the bound node's
        // static type is IEnumerable<T>/IList<T>/IReadOnlyList<T>/
        // ICollection<T>/IReadOnlyCollection<T>, NScript constructs the
        // sibling List<T> in the same namespace and re-enters here.
        private AstBase VisitListCollectionExpression(
            BoundCollectionExpression node,
            NamedTypeSymbol listType,
            SerializationContext arg)
        {
            var location = node.Syntax.Location.GetSerLoc();

            var ctor = ResolveParameterlessCtor(
                listType,
                "lower a List<T>-target collection expression");

            // For List<T> collection-expression targets Roslyn does NOT
            // pre-resolve each literal element into a
            // BoundCollectionElementInitializer (that shape is reserved for
            // explicit collection-initializer syntax `new List<T>{ 1, 2 }`).
            // Instead, literal elements arrive as raw BoundExpression nodes and
            // we have to look up `Add(T)` on the constructed `List<T>` ourselves.
            // Spread elements arrive as BoundCollectionExpressionSpreadElement
            // and require picking the right `AddRange(...)` overload.
            var addMethod = ResolveAddMethod(listType);
            if (addMethod == null)
            {
                throw new InvalidOperationException(
                    $"Could not find a single-parameter 'Add' overload on '{listType}'. "
                    + "Required to lower a List<T>-target collection expression.");
            }

            var itemInitializers = new List<MethodCallExpression>(node.Elements.Length);
            foreach (var element in node.Elements)
            {
                if (element is BoundCollectionElementInitializer addCall)
                {
                    itemInitializers.Add(new MethodCallExpression
                    {
                        Location = element.Syntax.Location.GetSerLoc(),
                        Method = arg.SymbolSerializer.GetMethodSpecId(addCall.AddMethod),
                        Instance = null,
                        Arguments = ToArgs(addCall.AddMethod, addCall.Arguments, arg),
                    });
                }
                else if (element is BoundCollectionExpressionSpreadElement spread)
                {
                    var addRange = ResolveAddRangeOverload(listType, spread.Expression.Type);
                    if (addRange == null)
                    {
                        throw new InvalidOperationException(
                            $"No 'AddRange' overload on '{listType}' accepts spread source type "
                            + $"'{spread.Expression.Type}'. Required to lower a non-array spread "
                            + "source into a List<T> target.");
                    }

                    itemInitializers.Add(new MethodCallExpression
                    {
                        Location = spread.Syntax.Location.GetSerLoc(),
                        Method = arg.SymbolSerializer.GetMethodSpecId(addRange),
                        Instance = null,
                        Arguments = new List<MethodCallArg>
                        {
                            new MethodCallArg
                            {
                                Value = (ExpressionSer)Visit(spread.Expression, arg),
                            },
                        },
                    });
                }
                else if (element is BoundExpression expr)
                {
                    itemInitializers.Add(new MethodCallExpression
                    {
                        Location = element.Syntax.Location.GetSerLoc(),
                        Method = arg.SymbolSerializer.GetMethodSpecId(addMethod),
                        Instance = null,
                        Arguments = new List<MethodCallArg>
                        {
                            new MethodCallArg
                            {
                                Value = (ExpressionSer)Visit(expr, arg),
                            },
                        },
                    });
                }
                else
                {
                    throw new NotSupportedException(
                        $"Unsupported collection-expression element kind '{element.Kind}'. "
                        + "Phase F4 supports literal expressions and spread sources for List<T> targets.");
                }
            }

            return new NewCollectionInitializerExpression
            {
                Location = location,
                Type = arg.SymbolSerializer.GetTypeSpecId(listType),
                Method = arg.SymbolSerializer.GetMethodSpecId(ctor),
                Arguments = new List<MethodCallArg>(),
                ItemInitializers = itemInitializers,
            };
        }

        // Resolve the parameterless `.ctor()` on `listType`. Throws with a
        // contextual message that names the caller's lowering so failures point
        // at the right collection-expression dispatch path.
        private static MethodSymbol ResolveParameterlessCtor(
            NamedTypeSymbol listType,
            string callerContext)
        {
            var ctor = listType
                .GetMembers(WellKnownMemberNames.InstanceConstructorName)
                .OfType<MethodSymbol>()
                .FirstOrDefault(m => m.ParameterCount == 0);

            if (ctor == null)
            {
                throw new InvalidOperationException(
                    $"Could not find parameterless constructor on '{listType}'. "
                    + $"Required to {callerContext}.");
            }

            return ctor;
        }

        // Resolve `List<T>.Add(T)`. The constructed `listType` already has T
        // substituted in member signatures.
        private static MethodSymbol ResolveAddMethod(NamedTypeSymbol listType)
        {
            return listType
                .GetMembers("Add")
                .OfType<MethodSymbol>()
                .FirstOrDefault(m => m.ParameterCount == 1
                    && m.MethodKind == MethodKind.Ordinary
                    && !m.IsStatic);
        }

        // Picks the best `AddRange(...)` overload on `listType` that accepts a
        // single argument of `sourceType`. Mirrors C# overload resolution: prefer
        // an exact-match overload, then any overload whose parameter the source
        // is assignment-compatible with. Returns null if none qualifies.
        private static MethodSymbol ResolveAddRangeOverload(
            NamedTypeSymbol listType,
            TypeSymbol sourceType)
        {
            var candidates = listType
                .GetMembers("AddRange")
                .OfType<MethodSymbol>()
                .Where(m => m.ParameterCount == 1 && m.MethodKind == MethodKind.Ordinary)
                .ToList();

            var exact = candidates.FirstOrDefault(m => m.Parameters[0].Type
                .Equals(sourceType, TypeCompareKind.AllIgnoreOptions));
            if (exact != null)
            {
                return exact;
            }

            // Fall back to the IEnumerable<T> overload — every supported source
            // (T[], List<T>, IEnumerable<T>) implements IEnumerable<T>.
            return candidates.FirstOrDefault(m =>
                m.Parameters[0].Type is NamedTypeSymbol p
                && p.OriginalDefinition.SpecialType
                    == SpecialType.System_Collections_Generic_IEnumerable_T);
        }

        // True iff `type` is the constructed `System.Collections.Generic.List<T>`.
        private static bool IsSystemCollectionsGenericList(NamedTypeSymbol type)
            => IsSystemCollectionsGenericArity1(type, "List`1");

        // True iff `type` is one of the five list-shaped BCL interfaces in
        // System.Collections.Generic over a single type parameter.
        private static bool IsListShapedSystemCollectionsGenericInterface(NamedTypeSymbol type)
            => IsSystemCollectionsGenericArity1(type, "IEnumerable`1")
                || IsSystemCollectionsGenericArity1(type, "IList`1")
                || IsSystemCollectionsGenericArity1(type, "ICollection`1")
                || IsSystemCollectionsGenericArity1(type, "IReadOnlyList`1")
                || IsSystemCollectionsGenericArity1(type, "IReadOnlyCollection`1");

        // Anchors a name match against the global namespace
        // System.Collections.Generic. Naked metadata-name matching false-
        // positives on user types named e.g. `List<T>` in nested namespaces
        // (per the WI-47 learning recorded after the F4 review).
        private static bool IsSystemCollectionsGenericArity1(NamedTypeSymbol type, string metadataName)
        {
            if (type is null || type.Arity != 1)
            { return false; }

            var def = type.OriginalDefinition;
            if (def?.MetadataName != metadataName)
            { return false; }

            var ns = def.ContainingNamespace;
            return ns != null
                && ns.Name == "Generic"
                && ns.ContainingNamespace?.Name == "Collections"
                && ns.ContainingNamespace?.ContainingNamespace?.Name == "System"
                && ns.ContainingNamespace?.ContainingNamespace?.ContainingNamespace?.IsGlobalNamespace == true;
        }

        // For a target type that is one of the list-shaped BCL interfaces,
        // returns a constructed `System.Collections.Generic.List<T>` over the
        // same element type so the F4 list-target lowering can take over.
        // Returns null when `type` is not one of the five interfaces or when
        // a sibling `List<T>` cannot be located in the same containing
        // namespace (e.g. the test compilation references a stripped
        // mscorlib facade that does not declare `List<T>`).
        private static NamedTypeSymbol TryConstructListFromListShapedInterface(NamedTypeSymbol type)
        {
            if (!IsListShapedSystemCollectionsGenericInterface(type))
            { return null; }

            var elementType = type.TypeArgumentsWithAnnotationsNoUseSiteDiagnostics.FirstOrDefault().Type;
            if (elementType is null)
            { return null; }

            var sibling = TryFindSiblingListType(type);
            if (sibling is null)
            { return null; }

            return sibling.Construct(elementType);
        }

        // Recovers the element type T from a list-shaped BCL interface
        // (IEnumerable<T>/IList<T>/etc.). Returns null for any other type.
        private static TypeSymbol TryGetListShapedInterfaceElementType(NamedTypeSymbol type)
        {
            if (!IsListShapedSystemCollectionsGenericInterface(type))
            { return null; }

            return type.TypeArgumentsWithAnnotationsNoUseSiteDiagnostics.FirstOrDefault().Type;
        }

        // Looks up the unconstructed `List`1` definition in the same
        // System.Collections.Generic namespace that contains `sibling`.
        // Centralised so the interface-target dispatch and the IEnumerable
        // spread bridge share lookup semantics.
        private static NamedTypeSymbol TryFindSiblingListType(NamedTypeSymbol sibling)
        {
            var ns = sibling?.OriginalDefinition?.ContainingNamespace;
            if (ns == null)
            { return null; }

            return ns
                .GetTypeMembers("List", 1)
                .OfType<NamedTypeSymbol>()
                .FirstOrDefault();
        }

        public override AstBase VisitComplexConditionalReceiver(BoundComplexConditionalReceiver node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitCompoundAssignmentOperator(BoundCompoundAssignmentOperator node, SerializationContext arg)
        {
            var op = node.Operator.Kind;
            var isLifted = IsLifted(op);
            _ = IsChecked(op);
            var typeMask = op & BinaryOperatorKind.TypeMask;

            // Roslyn leaves the type bits empty for a C# 14 instance operator.
            if (typeMask == BinaryOperatorKind.UserDefined
                || node.Operator.Method is { IsStatic: false })
            { return UserDefinedCompoundAssignment(node, isLifted, arg); }

            if (IsExtensionProperty(node.Left))
            {
                RequireIdentity(node.LeftConversion, node);
                RequireIdentity(node.FinalConversion, node);
                return AssignBack(
                    node,
                    node.Left,
                    node.Right,
                    false,
                    read => new BinaryExpression
                    {
                        IsLifted = isLifted,
                        Left = read,
                        Right = (ExpressionSer)Visit(node.Right, arg),
                        Operator = (int)GetNScriptOperator(op),
                        Location = node.Syntax.Location.GetSerLoc()
                    },
                    arg);
            }

            var nscriptOp = GetNScriptOperator(op) + 1;
            if (typeMask <= BinaryOperatorKind.Bool
                || typeMask == BinaryOperatorKind.Enum
                || typeMask == BinaryOperatorKind.Delegate
                || nscriptOp == CLR.AST.BinaryOperator.Equals
                || nscriptOp == CLR.AST.BinaryOperator.NotEquals
                || (nscriptOp == CLR.AST.BinaryOperator.PlusAssignment
                    && (typeMask == BinaryOperatorKind.String
                        || typeMask == BinaryOperatorKind.StringAndObject
                        || typeMask == BinaryOperatorKind.ObjectAndString)))
            {
                // A setter call has no value: used as a value, the new value goes into a temp (#226).
                if (IsSetterTarget(node.Left) && !ReferenceEquals(node, statementExpression))
                {
                    return AssignBack(
                        node,
                        node.Left,
                        node.Right,
                        false,
                        read => new BinaryExpression
                        {
                            IsLifted = isLifted,
                            Left = read,
                            Right = (ExpressionSer)Visit(node.Right, arg),
                            Operator = (int)GetNScriptOperator(op),
                            Location = node.Syntax.Location.GetSerLoc()
                        },
                        arg);
                }

                return VisitTargetOnce(
                    node,
                    node.Left,
                    left => new BinaryExpression
                    {
                        IsLifted = isLifted,
                        Left = left,
                        Right = (ExpressionSer)Visit(node.Right, arg),
                        Operator = (int)nscriptOp,
                        Location = node.Syntax.Location.GetSerLoc()
                    },
                    arg,
                    isLifted);
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        public override AstBase VisitConditionalAccess(BoundConditionalAccess node, SerializationContext arg)
            => new ConditionalAccess
            {
                Receiver = (ExpressionSer)Visit(node.Receiver, arg),
                AccessExpression = (ExpressionSer)Visit(node.AccessExpression, arg),
                Location = node.Syntax.Location.GetSerLoc()
            };

        public override AstBase VisitConditionalGoto(BoundConditionalGoto node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitConditionalOperator(BoundConditionalOperator node, SerializationContext arg)
            => new ConditionalExpression
            {
                Condition = (ExpressionSer)Visit(node.Condition, arg),
                TrueExpression = (ExpressionSer)Visit(node.Consequence, arg),
                FalseExpression = (ExpressionSer)Visit(node.Alternative, arg),
                Location = node.Syntax.Location.GetSerLoc()
            };

        public override AstBase VisitConditionalReceiver(
            BoundConditionalReceiver node,
            SerializationContext arg)
            => new ConditionalReceiver
            {
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
            };

        public override AstBase VisitConstantPattern(BoundConstantPattern node, SerializationContext arg)
            => new ConstantPattern
            {
                ConstantExpression = KeepEnumType(node, GetConstantValue(node.ConstantValue.Value) as ExpressionSer, arg),
                RejectsNull = true,
                Location = node.Syntax.GetSerLoc()
            };

        // An enum constant is written as its number; the cast keeps its type, so Stage 2 can tell
        // it from a boxed number of the same value (ADR 0026).
        private static ExpressionSer KeepEnumType(BoundConstantPattern pattern, ExpressionSer constant, SerializationContext arg)
            => pattern.Value.Type is { } type && type.IsEnumType()
                ? new TypeCastExpression { Expression = constant, Type = arg.SymbolSerializer.GetTypeSpecId(type) }
                : constant;

        // An enum constant is written as its number; a cast keeps its enum type, so it boxes as the
        // enum (N27) and a relational pattern compares only that enum.
        private static ExpressionSer KeepEnumType(BoundExpression value, ExpressionSer constant, SerializationContext arg)
            => value.ConstantValueOpt != null && value.Type is { } type && type.IsEnumType()
                ? new TypeCastExpression { Expression = constant, Type = arg.SymbolSerializer.GetTypeSpecId(type) }
                : constant;

        public override AstBase VisitConstructorMethodBody(BoundConstructorMethodBody node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitContinueStatement(BoundContinueStatement node, SerializationContext arg)
            => new ContinueStatement { Location = node.Syntax.GetSerLoc() };

        public override AstBase VisitConversion(BoundConversion node, SerializationContext arg)
        {
            switch (node.ConversionKind)
            {
                case ConversionKind.AnonymousFunction:
                    return VisitLambda((BoundLambda)node.Operand, arg);

                case ConversionKind.MethodGroup:
                    return new DelegateCreationExpression
                    {
                        Method = (ExpressionSer)VisitMethodGroup((BoundMethodGroup)node.Operand, arg),
                        Location = node.Syntax.GetSerLoc(),
                        Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
                    };

                case ConversionKind.Boxing:
                    return new BoxCastExpression
                    { Expression = KeepEnumType(node.Operand, (ExpressionSer)Visit(node.Operand, arg), arg) };

                case ConversionKind.ImplicitReference:
                    return Visit(node.Operand, arg);

                case ConversionKind.ImplicitDynamic:
                case ConversionKind.ExplicitReference:

                // return this.Visit(node.Operand, arg);
                case ConversionKind.ExplicitEnumeration: // Cast to enum from int/short, use cast b'cause we may be using string for enum
                case ConversionKind.ImplicitEnumeration: // Converts int/short to Enum, use cast b'cause we may be using string for enum
                case ConversionKind.ExplicitNumeric:
                case ConversionKind.ExplicitDynamic:

                    // Do we really have to cast, can't we use any other short cut?
                    return new TypeCastExpression
                    {
                        Expression = (ExpressionSer)Visit(node.Operand, arg),
                        Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
                    };

                case ConversionKind.ExplicitNullable:
                    return new NullableToNormal
                    {
                        Expression = (ExpressionSer)Visit(node.Operand, arg),
                    };

                case ConversionKind.Unboxing:
                    return new TypeCastExpression
                    {
                        Expression = (ExpressionSer)Visit(node.Operand, arg),
                        Type = arg.SymbolSerializer.GetTypeSpecId(node.Type),
                        IsUnbox = true
                    };

                case ConversionKind.ImplicitUserDefined:
                case ConversionKind.ExplicitUserDefined:
                    return new MethodCallExpression
                    {
                        Method = arg.SymbolSerializer.GetMethodSpecId(node.SymbolOpt),
                        Arguments = new List<MethodCallArg> { new MethodCallArg { Value = (ExpressionSer)Visit(node.Operand, arg) } },
                    };

                case ConversionKind.DefaultLiteral:
                    return new DefaultValueExpr
                    {
                        Location = node.Syntax.Location.GetSerLoc(),
                        Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
                    };

                case ConversionKind.ImplicitConstant:
                    return GetConstLiteral(node.ConstantValueOpt);

                case ConversionKind.Identity:

                    // This is cast to one of the base types
                    // Should we return this as typeCast Expression in case of interface?
                    return Visit(node.Operand, arg);

                case ConversionKind.NullLiteral:
                    return new NullExpression();

                case ConversionKind.NoConversion:
                case ConversionKind.ImplicitNullable:
                    return Visit(node.Operand, arg);

                case ConversionKind.ImplicitNumeric:
                    return new TypeCastExpression
                    {
                        Expression = (ExpressionSer)Visit(node.Operand, arg),
                        Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
                    };

                case ConversionKind.ImplicitThrow:
                case ConversionKind.Deconstruction:
                case ConversionKind.SwitchExpression:
                case ConversionKind.CollectionExpression:
                case ConversionKind.ObjectCreation:
                    return Visit(node.Operand, arg);

                case ConversionKind.ImplicitTupleLiteral:
                case ConversionKind.ImplicitTuple:
                case ConversionKind.ExplicitTupleLiteral:
                case ConversionKind.ExplicitTuple:
                case ConversionKind.IntPtr:
                case ConversionKind.InterpolatedString:
                case ConversionKind.StackAllocToPointerType:
                case ConversionKind.StackAllocToSpanType:
                case ConversionKind.PinnedObjectToPointer:
                default:
                    throw new NotImplementedException($"{node.ConversionKind} not supported.");
            }
        }

        public override AstBase VisitConvertedStackAllocExpression(BoundConvertedStackAllocExpression node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitConvertedTupleLiteral(BoundConvertedTupleLiteral node, SerializationContext arg)
            => this.Visit(node.SourceTuple, arg);

        public override AstBase VisitDeclarationPattern(BoundDeclarationPattern node, SerializationContext arg)
            => WrapVar(
                node,
                new DeclarationPattern
                {
                    LocalVariableOpt = node.VariableAccess != null
                        ? ((LocalVariableRefExpression)this.VisitLocal((BoundLocal)node.VariableAccess, arg)).LocalVariable
                        : null,
                    DeclaredType = arg.SymbolSerializer.GetTypeSpecId(node.NarrowedType),
                    RejectsNull = RejectsNull(node),
                    Location = node.Syntax.GetSerLoc()
                });

        // `var x` is written as `_ and var x`: it binds whatever Stage 2 takes the value's
        // type to be, and a bare declaration label tests for null.
        private static Pattern WrapVar(BoundPattern node, Pattern pattern)
            => node is BoundDeclarationPattern { IsVar: true }
                ? new BinaryPattern { Left = new DiscardPattern(), Right = pattern }
                : pattern;

        public override AstBase VisitDiscardPattern(BoundDiscardPattern node, SerializationContext arg)
            => new DiscardPattern { Location = node.Syntax.GetSerLoc() };

        // A type pattern is a declaration that binds nothing.
        public override AstBase VisitTypePattern(BoundTypePattern node, SerializationContext arg)
            => new DeclarationPattern
            {
                DeclaredType = arg.SymbolSerializer.GetTypeSpecId(node.DeclaredType.Type),
                RejectsNull = !node.DeclaredType.Type.IsValueType,
                Location = node.Syntax.GetSerLoc()
            };

        private static bool RejectsNull(BoundDeclarationPattern node)
            => !node.IsVar && !node.DeclaredType.Type.IsValueType;

        public override AstBase VisitDeconstructionAssignmentOperator(
            BoundDeconstructionAssignmentOperator node,
            SerializationContext arg)
        {
            var lhsArgs = node.Left.Arguments
                .Select(tupleArg => (ExpressionSer)this.Visit(tupleArg, arg))
                .ToList();
            var rightExpr = (ExpressionSer)Visit(node.Right, arg);

            // When rhs type has a `Deconstruct` method
            if (node.Right.SymbolOpt != null)
            {
                var isExtensionMethod = node.Right.SymbolOpt.IsExtensionMethod;
                var args = isExtensionMethod
                    ? new List<MethodCallArg>() { new MethodCallArg() { Value = rightExpr } }
                    : new List<MethodCallArg>();

                args.AddRange(lhsArgs.Select(_ =>
                    new MethodCallArg()
                    {
                        Value = _,
                        IsByRef = true
                    }));

                rightExpr = new MethodCallExpression()
                {
                    Instance = isExtensionMethod ? null : rightExpr,
                    Method = arg.SymbolSerializer.GetMethodSpecId(node.Right.SymbolOpt),
                    Arguments = args
                };
            }

            return new DeconstructTupleAssignment
            {
                Location = node.Syntax.GetSerLoc(),
                LHSArgs = lhsArgs,
                RightExpr = rightExpr,
                IsMethodCall = node.Right.SymbolOpt != null
            };
        }

        public override AstBase VisitDeconstructionVariablePendingInference(DeconstructionVariablePendingInference node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitDeconstructValuePlaceholder(BoundDeconstructValuePlaceholder node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitDefaultExpression(BoundDefaultExpression node, SerializationContext arg)
            => new DefaultValueExpr
            {
                Location = node.Syntax.Location.GetSerLoc(),
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
            };

        public override AstBase VisitDelegateCreationExpression(BoundDelegateCreationExpression node, SerializationContext arg)
        {
            // new D(d) over a delegate value (not a method group) calls System.Delegate.FromDelegate:
            // it throws on a null d and returns one forwarder to d, as C# does (#295).
            if (node.Argument is not BoundMethodGroup && node.Argument.Type?.IsDelegateType() == true)
            {
                var fromDelegate = arg.Compilation.GetSpecialType(SpecialType.System_Delegate)
                    .GetMembers("FromDelegate")
                    .OfType<MethodSymbol>()
                    .Single(m => m.ParameterCount == 1);
                return new MethodCallExpression
                {
                    Method = arg.SymbolSerializer.GetMethodSpecId(fromDelegate),
                    Arguments = ToArgs(fromDelegate, new List<BoundExpression> { node.Argument }, arg),
                    Location = node.Syntax.Location.GetSerLoc(),
                    Instance = null,
                };
            }

            return new DelegateCreationExpression
            {
                Location = node.Syntax.GetSerLoc(),
                Method = (ExpressionSer)Visit(node.Argument, arg),
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
            };
        }

        public override AstBase VisitDiscardExpression(BoundDiscardExpression node, SerializationContext arg) =>
            new DiscardExpression
            {
                Location = node.Syntax.GetSerLoc(),
            };

        public override AstBase VisitDoStatement(BoundDoStatement node, SerializationContext arg)
            => new DoStatement
            {
                Loop = VisitToStatement(node.Body, arg),
                Condition = (ExpressionSer)Visit(node.Condition, arg)
            };

        public override AstBase VisitDup(BoundDup node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitDynamicCollectionElementInitializer(BoundDynamicCollectionElementInitializer node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitDynamicIndexerAccess(BoundDynamicIndexerAccess node, SerializationContext arg)
            => new DynamicIndexBinderExpression
            {
                Instance = (ExpressionSer)Visit(node.Receiver, arg),
                Index = (ExpressionSer)Visit(node.Arguments[0], arg),
                Location = node.Syntax.GetSerLoc()
            };

        public override AstBase VisitDynamicInvocation(BoundDynamicInvocation node, SerializationContext arg)
            => new DynamicMethodInvocationExpression
            {
                Location = node.Syntax.GetSerLoc(),
                Method = (ExpressionSer)Visit(node.Expression, arg),
                Arguments = node.Arguments
                    .Select(_ =>
                        new MethodCallArg
                        {
                            Location = _.Syntax.GetSerLoc(),
                            Value = (ExpressionSer)Visit(_, arg)
                        })
                    .ToList()
            };

        public override AstBase VisitDynamicMemberAccess(BoundDynamicMemberAccess node, SerializationContext arg)
            => new DynamicMemberExpression
            {
                Instance = (ExpressionSer)Visit(node.Receiver, arg),
                MemberName = node.Name,
                Location = node.Syntax.GetSerLoc()
            };

        public override AstBase VisitDynamicObjectCreationExpression(BoundDynamicObjectCreationExpression node, SerializationContext arg)
            => new NewAnonymoustype
            {
                Location = node.Syntax.Location.GetSerLoc(),
                Initializers = ((BoundObjectInitializerExpression)node.InitializerExpressionOpt)
                    .Initializers
                    .Select(_ =>
                    {
                        if (_.Kind == BoundKind.AssignmentOperator)
                        {
                            var assignOp = (BoundAssignmentOperator)_;
                            var initializerMember = (BoundObjectInitializerMember)assignOp.Left;
                            return new
                            {
                                key = initializerMember.Display,
                                val = (ExpressionSer)Visit(assignOp.Right, arg)
                            };
                        }
                        else
                        {
                            return null;
                        }
                    })
                    .Where(_ => _ != null)
                    .ToDictionary(_ => (string)_.key, _ => _.val)
            };

        public override AstBase VisitDynamicObjectInitializerMember(BoundDynamicObjectInitializerMember node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitEventAccess(BoundEventAccess node, SerializationContext arg)
            => new EventExpression
            {
                Event = arg.SymbolSerializer.GetEventSpecId(node.EventSymbol),
                Instance = !node.EventSymbol.IsStatic
                    ? (ExpressionSer)Visit(node.ReceiverOpt, arg)
                    : null,
                Location = node.Syntax.GetSerLoc()
            };

        public override AstBase VisitEventAssignmentOperator(BoundEventAssignmentOperator node, SerializationContext arg)
            => new MethodCallExpression
            {
                // TODO: Track this as first class Binary Operator.
                Location = node.Syntax.GetSerLoc(),
                Method = arg.SymbolSerializer.GetMethodSpecId(
                    node.IsAddition
                    ? node.Event.AddMethod
                    : node.Event.RemoveMethod),
                Instance = !node.Event.IsStatic
                    ? (ExpressionSer)Visit(node.ReceiverOpt, arg)
                    : null,
                Arguments = new List<MethodCallArg>
                {
                    new MethodCallArg
                    {
                        IsByRef = false,
                        Value = (ExpressionSer)Visit(node.Argument, arg)
                    }
                }
            };

        // C# drops a call to a [Conditional] method whose symbol is undefined, and to a partial
        // method with no implementation, along with its argument evaluation. Roslyn does this
        // while lowering, which runs after these bound trees are captured.
        private static bool IsOmittedCall(BoundExpression expression)
            => expression switch
            {
                BoundCall call => call.Method.CallsAreOmitted(call.SyntaxTree),
                BoundConditionalAccess access => IsOmittedCall(access.AccessExpression),
                _ => false,
            };

        public override AstBase VisitExpressionStatement(BoundExpressionStatement node, SerializationContext arg)
        {
            if (IsOmittedCall(node.Expression))
            {
                return new EmptyStatementSer { Location = node.Syntax.GetSerLoc() };
            }

            statementExpression = node.Expression;
            return new StatementExpressionSer { Expression = (ExpressionSer)Visit(node.Expression, arg) };
        }

        public override AstBase VisitFieldAccess(BoundFieldAccess node, SerializationContext arg)

        // TODO: validate FieldSymbol has full TypeInfo, e.g. generic arguments
        {
            AstBase rv;

            if (node.FieldSymbol.IsConst)
            { rv = GetConstantValue(node.FieldSymbol.ConstantValue); }
            else
            {
                rv = new FieldExpression
                {
                    Field = arg.SymbolSerializer.GetFieldSpecId(
                        node.FieldSymbol.CorrespondingTupleField
                        ?? node.FieldSymbol),
                    Instance = !node.FieldSymbol.IsStatic
                      ? (ExpressionSer)Visit(node.ReceiverOpt, arg)
                      : null
                };
            }

            rv.Location = node.Syntax.GetSerLoc();
            return rv;
        }

        public override AstBase VisitFieldEqualsValue(BoundFieldEqualsValue node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitFieldInfo(BoundFieldInfo node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitFixedLocalCollectionInitializer(BoundFixedLocalCollectionInitializer node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitFixedStatement(BoundFixedStatement node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitForEachDeconstructStep(BoundForEachDeconstructStep node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitForEachStatement(BoundForEachStatement node, SerializationContext arg)
            => WrapInBlock(
                node,
                (id, _) =>
                    new ForEachStatement
                    {
                        BlockId = id,
                        LocalVariableName = node.IterationVariables[0].Name,
                        Collection = (ExpressionSer)Visit(node.Expression, arg),
                        Loop = VisitToStatement(node.Body, arg),
                        GetAwaiterMethodCallOpt = node.EnumeratorInfoOpt?.MoveNextAwaitableInfo?.GetAwaiter == null
                            ? null
                            : (MethodCallExpression)Visit(node.EnumeratorInfoOpt.MoveNextAwaitableInfo.GetAwaiter, arg)
                    });

        public override AstBase VisitForStatement(BoundForStatement node, SerializationContext arg)
        {
            if (node.InnerLocals.IsEmpty || node.Condition == null)
            {
                return WrapInBlock(
                    node,
                    (id, _) =>
                        new ForStatement
                        {
                            BlockId = id,
                            Initializer = VisitToStatement(node.Initializer, arg),
                            Condition = (ExpressionSer)Visit(node.Condition, arg),
                            Iterator = VisitToStatement(node.Increment, arg),
                            Loop = (StatementSer)Visit(node.Body, arg)
                        });
            }

            // A variable the condition declares is new for each run (N20). Its scope is the
            // condition: the loop's block holds it, and a block around the loop holds the
            // variables of the initializer.
            return WrapInBlock(
                node,
                (outerId, _) => new ExplicitBlockSer
                {
                    Id = outerId,
                    LocalFunctions = scopeBlockStack.First.Value.localFunctions,
                    Statements = new List<StatementSer>
                    {
                        WrapInBlock(
                            node.Condition,
                            (id, __) => new ForStatement
                            {
                                BlockId = id,
                                RunScoped = true,
                                Initializer = VisitToStatement(node.Initializer, arg),
                                Condition = (ExpressionSer)Visit(node.Condition, arg),
                                Iterator = VisitToStatement(node.Increment, arg),
                                Loop = (StatementSer)Visit(node.Body, arg)
                            })
                    }
                });
        }

        public override AstBase VisitGlobalStatementInitializer(BoundGlobalStatementInitializer node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitGotoStatement(BoundGotoStatement node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitHoistedFieldAccess(BoundHoistedFieldAccess node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitHostObjectMemberReference(BoundHostObjectMemberReference node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitIfStatement(BoundIfStatement node, SerializationContext arg)
            => new IfStatement
            {
                Condition = (ExpressionSer)Visit(node.Condition, arg),
                TrueStatement = VisitToStatement(node.Consequence, arg),
                FalseStatement = node.AlternativeOpt == null
                    ? null
                    : VisitToStatement(node.AlternativeOpt, arg)
            };

        public override AstBase VisitImplicitReceiver(BoundImplicitReceiver node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitIncrementOperator(BoundIncrementOperator node, SerializationContext arg)
        {
            var typeMask = node.OperatorKind & UnaryOperatorKind.TypeMask;
            if (typeMask == UnaryOperatorKind.UserDefined)
            { return UserDefinedIncrement(node, arg); }

            var isExtension = IsExtensionProperty(node.Operand);

            // A setter call has no value: a used prefix value goes into a temp (#226). Stage 2
            // already keeps a postfix value.
            var keepPrefixValue = !isExtension
                && !IsPostfix(node)
                && (typeMask <= UnaryOperatorKind.Bool || typeMask == UnaryOperatorKind.Enum)
                && IsSetterTarget(node.Operand)
                && !ReferenceEquals(node, statementExpression);

            if (isExtension || keepPrefixValue)
            {
                if (isExtension)
                {
                    if (typeMask > UnaryOperatorKind.Bool && typeMask != UnaryOperatorKind.Enum)
                    { throw new NotImplementedException(); }

                    RequireIdentity(node.OperandConversion, node);
                    RequireIdentity(node.ResultConversion, node);
                }

                var opKind = node.OperatorKind & UnaryOperatorKind.OpMask;
                var isIncrement = opKind == UnaryOperatorKind.PrefixIncrement
                    || opKind == UnaryOperatorKind.PostfixIncrement;
                return AssignBack(
                    node,
                    node.Operand,
                    null,
                    IsPostfix(node),
                    read => new BinaryExpression
                    {
                        IsLifted = IsLifted(node.OperatorKind),
                        Left = read,
                        Right = new IntLiteralExpression { Value = 1 },
                        Operator = (int)(isIncrement
                            ? CLR.AST.BinaryOperator.Plus
                            : CLR.AST.BinaryOperator.Minus),
                        Location = node.Syntax.Location.GetSerLoc()
                    },
                    arg);
            }

            return VisitTargetOnce(
                node,
                node.Operand,
                operand => (ExpressionSer)ConvertUnaryOperator(
                    node.Operand,
                    node.MethodOpt,
                    node.OperatorKind,
                    arg,
                    operand),
                arg,
                IsLifted(node.OperatorKind));
        }

        /// <summary>
        /// C# 14 <c>operator +=</c> is an instance void method that mutates
        /// the left operand. Without one, <c>a += b</c> means
        /// <c>a = a + b</c> with the static operator.
        /// </summary>
        private AstBase UserDefinedCompoundAssignment(
            BoundCompoundAssignmentOperator node,
            bool isLifted,
            SerializationContext arg)
        {
            var method = node.Operator.Method;
            if (!method.IsStatic)
            {
                return InstanceOperatorCall(
                    node,
                    node.Left,
                    method,
                    new[] { node.Right },
                    arg);
            }

            RequireIdentity(node.LeftConversion, node);
            RequireIdentity(node.FinalConversion, node);
            return AssignBack(
                node,
                node.Left,
                node.Right,
                false,
                read =>
                {
                    var args = ToArgs(method, new[] { node.Left, node.Right }, arg);
                    args[0].Value = read;
                    return new UserDefinedBinaryOrUnaryOpExpression
                    {
                        Method = arg.SymbolSerializer.GetMethodSpecId(method),
                        Arguments = args,
                        IsLifted = isLifted,
                        Operator = (int)GetNScriptOperator(
                            node.Operator.Kind & (BinaryOperatorKind.OpMask | BinaryOperatorKind.Logical)),
                        Location = node.Syntax.Location.GetSerLoc()
                    };
                },
                arg);
        }

        /// <summary>
        /// C# 14 instance <c>operator ++</c> mutates the operand. A static
        /// <c>operator ++</c> returns the new value, which is assigned back.
        /// </summary>
        private AstBase UserDefinedIncrement(
            BoundIncrementOperator node,
            SerializationContext arg)
        {
            var method = node.MethodOpt;
            if (!method.IsStatic)
            {
                return InstanceOperatorCall(
                    node,
                    node.Operand,
                    method,
                    Array.Empty<BoundExpression>(),
                    arg);
            }

            RequireIdentity(node.OperandConversion, node);
            RequireIdentity(node.ResultConversion, node);
            return AssignBack(
                node,
                node.Operand,
                null,
                IsPostfix(node),
                read =>
                {
                    var args = ToArgs(method, new[] { node.Operand }, arg);
                    args[0].Value = read;
                    return new UserDefinedBinaryOrUnaryOpExpression
                    {
                        Method = arg.SymbolSerializer.GetMethodSpecId(method),
                        Arguments = args,
                        IsLifted = IsLifted(node.OperatorKind),
                        Operator = (int)GetNScriptOperator(node.OperatorKind),
                        Location = node.Syntax.Location.GetSerLoc()
                    };
                },
                arg);
        }

        /// <summary>
        /// A C# 14 instance operator mutates its target in place. Used as a
        /// value, it yields the target: <c>(t = x, t.op(y), t)</c>. The
        /// operator may reassign <c>x</c>, so the target is never re-read.
        /// </summary>
        private ExpressionSer InstanceOperatorCall(
            BoundExpression node,
            BoundExpression target,
            MethodSymbol method,
            BoundExpression[] arguments,
            SerializationContext arg)
        {
            var effects = new List<ExpressionSer>();
            var valueUsed = !ReferenceEquals(node, statementExpression);
            var receiver = valueUsed
                ? Once(target, effects, false, arg)
                : () => (ExpressionSer)Visit(target, arg);

            if (method.IsExtensionBlockMember())
            {
                var call = ToExtensionCall(method, target, arguments, null, node.Syntax, arg);
                call.Arguments[0].Value = receiver();
                effects.Add(call);
            }
            else
            {
                effects.Add(new MethodCallExpression
                {
                    Method = arg.SymbolSerializer.GetMethodSpecId(method),
                    Arguments = ToArgs(method, arguments, arg),
                    Instance = receiver(),
                    Location = node.Syntax.Location.GetSerLoc()
                });
            }

            if (valueUsed)
            { effects.Add(receiver()); }

            return Sequence(effects, node);
        }

        /// <summary>
        /// Lowers <c>x op= y</c> and <c>x++</c> to <c>x = f(x)</c>. Parts of
        /// <c>x</c> with side effects go into temps, so they run once. A
        /// postfix value is the old value, kept in a temp.
        /// </summary>
        private ExpressionSer AssignBack(
            BoundExpression node,
            BoundExpression target,
            BoundExpression valueOpt,
            bool isPostfix,
            Func<ExpressionSer, ExpressionSer> compute,
            SerializationContext arg)
        {
            var effects = new List<ExpressionSer>();
            var valueUsed = !ReferenceEquals(node, statementExpression);

            // Used as a value, the getter runs on its own before the setter: a getter that
            // reassigns a field must not move the setter to another receiver (#226).
            var access = SpillTarget(
                target,
                effects,
                HasEffects(valueOpt),
                arg,
                valueUsed && (IsSetterTarget(target) || IsExtensionProperty(target)));

            if (valueUsed && isPostfix)
            {
                var old = NewTemp(target.Type, arg);
                effects.Add(Assign(old(), access.Read(), node));
                effects.Add(access.Write(compute(old())));
                effects.Add(old());
            }
            else if (valueUsed && access.WriteIsCall)
            {
                // A setter call has no value, so keep the new value.
                var value = NewTemp(target.Type, arg);
                effects.Add(Assign(value(), compute(access.Read()), node));
                effects.Add(access.Write(value()));
                effects.Add(value());
            }
            else
            {
                effects.Add(access.Write(compute(access.Read())));
            }

            return Sequence(effects, node);
        }

        /// <summary>
        /// Stage 2 turns <c>x op= y</c>, <c>x++</c> and <c>x ??= y</c> on a property, an indexer
        /// or an array element into a getter and a setter call, and each converts the receiver
        /// and the indices again. When one of them has side effects, it goes into a temp first,
        /// in C# order, so it runs once (#217).
        /// </summary>
        private ExpressionSer VisitTargetOnce(
            BoundExpression node,
            BoundExpression target,
            Func<ExpressionSer, ExpressionSer> build,
            SerializationContext arg,
            bool stage2RereadsField = false)
        {
            if (!TargetPartsHaveEffects(target, stage2RereadsField))
            { return build((ExpressionSer)Visit(target, arg)); }

            var effects = new List<ExpressionSer>();
            var access = SpillTarget(target, effects, false, arg);
            effects.Add(build(access.Read()));
            return Sequence(effects, node);
        }

        /// <summary>
        /// True when a receiver or an index of <paramref name="target"/> has side effects.
        /// A field counts only with <paramref name="includeField"/>: JS reads a plain
        /// <c>f().x += 1</c> once, but Stage 2 writes a lifted operator and <c>??=</c> on a
        /// field as a read and a separate write of the same expression (#274).
        /// </summary>
        private static bool TargetPartsHaveEffects(BoundExpression target, bool includeField = false)
        {
            BoundExpression receiverOpt;
            IEnumerable<BoundExpression> indices;
            switch (target)
            {
                case BoundPropertyAccess property when !property.PropertySymbol.IsExtensionBlockMember():
                    receiverOpt = property.PropertySymbol.IsStatic ? null : property.ReceiverOpt;
                    indices = Array.Empty<BoundExpression>();
                    break;

                // A struct receiver stays in place: a temp would hold a copy.
                case BoundFieldAccess field when includeField
                    && !field.FieldSymbol.IsStatic
                    && field.ReceiverOpt?.Type?.IsReferenceType == true:
                    receiverOpt = field.ReceiverOpt;
                    indices = Array.Empty<BoundExpression>();
                    break;

                // A read of it is a sequence of temps, which cannot be written to (#229).
                case BoundIndexerAccess jumbled when IsReorderedWithEffects(jumbled):
                    return true;

                case BoundIndexerAccess indexer:
                    receiverOpt = indexer.Indexer.IsStatic ? null : indexer.ReceiverOpt;
                    indices = indexer.Arguments;
                    break;

                case BoundArrayAccess array:
                    receiverOpt = array.Expression;
                    indices = array.Indices;
                    break;

                // `x[^i]` reads x.Count, a call: the offset always goes into a temp (#228).
                case BoundImplicitIndexerAccess implicitIndex when IsFromEndTarget(implicitIndex):
                    return true;

                default:
                    return false;
            }

            return (receiverOpt is not null and not BoundConditionalReceiver and not BoundBaseReference
                    && HasEffects(receiverOpt))
                || indices.Any(HasEffects);
        }

        private sealed class TargetAccess
        {
            public Func<ExpressionSer> Read;

            public Func<ExpressionSer, ExpressionSer> Write;

            /// <summary>
            /// The write is a setter call, which has no value.
            /// </summary>
            public bool WriteIsCall;
        }

        /// <summary>
        /// Splits <paramref name="target"/> into a reader and a writer. When a
        /// later part has side effects (<paramref name="laterEffects"/>, or an
        /// index), every earlier part goes into a temp, so a later part that
        /// reassigns it cannot change what C# already evaluated. With
        /// <paramref name="callBetween"/>, the getter runs before the write
        /// reads the parts again, so only a local or a parameter is read again.
        /// </summary>
        private TargetAccess SpillTarget(
            BoundExpression target,
            List<ExpressionSer> effects,
            bool laterEffects,
            SerializationContext arg,
            bool callBetween = false)
        {
            var stable = !laterEffects;
            var location = target.Syntax.Location.GetSerLoc();
            Func<ExpressionSer> read;
            switch (target)
            {
                case BoundPropertyAccess { PropertySymbol: var property } extension
                    when property.IsExtensionBlockMember():
                    var extReceiver = property.IsStatic ? null : Once(extension.ReceiverOpt, effects, stable, arg, callBetween);
                    return new TargetAccess
                    {
                        Read = () => AccessorCall(property.GetMethod, extReceiver, null, location, arg),
                        Write = value => AccessorCall(property.SetMethod, extReceiver, value, location, arg),
                        WriteIsCall = true
                    };

                case BoundLocal or BoundParameter:
                    read = () => (ExpressionSer)Visit(target, arg);
                    break;

                case BoundFieldAccess field:
                    var fieldReceiver = field.FieldSymbol.IsStatic ? null : Once(field.ReceiverOpt, effects, stable, arg, callBetween);
                    read = () => new FieldExpression
                    {
                        Field = arg.SymbolSerializer.GetFieldSpecId(
                            field.FieldSymbol.CorrespondingTupleField
                            ?? field.FieldSymbol),
                        Instance = fieldReceiver?.Invoke(),
                        Location = location
                    };
                    break;

                case BoundPropertyAccess property:
                    var propertyReceiver = property.PropertySymbol.IsStatic ? null : Once(property.ReceiverOpt, effects, stable, arg, callBetween);
                    read = () => new PropertyExpression
                    {
                        Property = arg.SymbolSerializer.GetPropertySpecId(property.PropertySymbol),
                        Instance = propertyReceiver?.Invoke(),
                        IsNotVirtual = property.SuppressVirtualCalls,
                        Location = location
                    };
                    break;

                case BoundArrayAccess array:
                    var indexEffects = array.Indices.Any(HasEffects);
                    var arrayRef = Once(array.Expression, effects, stable && !indexEffects, arg, callBetween);
                    var indices = OnceInOrder(array.Indices, effects, stable, arg, callBetween);
                    read = () => new ElementAccessExpression
                    {
                        Left = arrayRef(),
                        Arguments = indices
                            .Select(index => new MethodCallArg { IsByRef = false, Value = index() })
                            .ToList(),
                        Location = location
                    };
                    break;

                // Named arguments out of order: C# evaluates them as written, the indexer takes
                // them in parameter order (#229).
                case BoundIndexerAccess jumbled when ReorderedOrNull(jumbled.ArgsToParamsOpt) is { } order:
                    // Only a local or a parameter is read again: an argument, or a getter
                    // before the write, can reassign a field.
                    var receiverStable = stable
                        && jumbled.ReceiverOpt is BoundLocal or BoundParameter
                        && !jumbled.Arguments.Any(HasEffects);
                    var jumbledReceiver = jumbled.Indexer.IsStatic ? null : Once(jumbled.ReceiverOpt, effects, receiverStable, arg);
                    var jumbledArgs = WrittenOrder(jumbled.Indexer.GetMethod, jumbled.Arguments, order, effects, laterEffects, arg);
                    read = () => new IndexExpression
                    {
                        Property = arg.SymbolSerializer.GetPropertySpecId(jumbled.Indexer),
                        Instance = jumbledReceiver?.Invoke(),
                        Arguments = ToArgs(
                            jumbled.Indexer.GetMethod,
                            jumbled.Arguments,
                            arg,
                            argument => jumbledArgs[jumbled.Arguments.IndexOf(argument)](),
                            order,
                            true)
                    };
                    break;

                case BoundIndexerAccess indexer:
                    var argEffects = indexer.Arguments.Any(HasEffects);
                    var indexerReceiver = indexer.Indexer.IsStatic ? null : Once(indexer.ReceiverOpt, effects, stable && !argEffects, arg, callBetween);
                    var argReaders = OnceInOrder(indexer.Arguments, effects, stable, arg, callBetween);
                    read = () => new IndexExpression
                    {
                        Property = arg.SymbolSerializer.GetPropertySpecId(indexer.Indexer),
                        Instance = indexerReceiver?.Invoke(),
                        Arguments = ToArgs(
                            indexer.Indexer.GetMethod,
                            indexer.Arguments,
                            arg,
                            argument => argReaders[indexer.Arguments.IndexOf(argument)]())
                    };
                    break;

                // `x[^i]` is `x[i.GetOffset(x.Count)]`: the receiver, the index, then Count, once (#228).
                // Count is a call that runs before the write, as a getter does.
                case BoundImplicitIndexerAccess implicitIndex when IsFromEndTarget(implicitIndex):
                    var fromEndReceiver = Once(
                        implicitIndex.Receiver,
                        effects,
                        stable && !HasEffects(implicitIndex.Argument),
                        arg,
                        callBetween || implicitIndex.Receiver.Type is not ArrayTypeSymbol);
                    var getOffset = ResolveGetOffset((NamedTypeSymbol)implicitIndex.Argument.Type);
                    var offset = NewTemp(getOffset.ReturnType, arg);
                    effects.Add(Assign(
                        offset(),
                        IndexOffset(
                            implicitIndex.Receiver.Type,
                            fromEndReceiver(),
                            (ExpressionSer)Visit(implicitIndex.Argument, arg),
                            getOffset,
                            location,
                            arg),
                        target));
                    read = () => IndexedElement(implicitIndex.Receiver.Type, fromEndReceiver(), offset(), location, arg);
                    break;

                default:
                    throw new NotSupportedException(
                        $"A compound assignment to '{target.Syntax}' is not supported, at {target.Syntax.Location}.");
            }

            return new TargetAccess
            {
                Read = read,
                Write = value => Assign(read(), value, target),
                WriteIsCall = IsSetterTarget(target)
            };
        }

        /// <summary>
        /// True when writing <paramref name="target"/> may call a setter, which has no value:
        /// a property, an indexer, or <c>x[^i]</c> on one. A <c>?.</c> receiver is left as it is.
        /// </summary>
        private static bool IsSetterTarget(BoundExpression target)
            => target switch
            {
                BoundPropertyAccess { PropertySymbol: var property } access
                    => !property.IsExtensionBlockMember() && access.ReceiverOpt is not BoundConditionalReceiver,
                BoundIndexerAccess indexer => indexer.ReceiverOpt is not BoundConditionalReceiver,
                BoundImplicitIndexerAccess implicitIndex => IsFromEndTarget(implicitIndex)
                    && implicitIndex.Receiver is not BoundConditionalReceiver
                    && implicitIndex.Receiver.Type is not ArrayTypeSymbol,
                _ => false
            };

        /// <summary>
        /// <c>x[^i]</c> through an <c>int</c> indexer, which NScript lowers to <c>x[i.GetOffset(x.Count)]</c>.
        /// </summary>
        private static bool IsFromEndTarget(BoundImplicitIndexerAccess implicitIndex)
            => implicitIndex.Argument.Type is NamedTypeSymbol argType && IsSystemIndex(argType);

        /// <summary>
        /// Readers for <paramref name="parts"/>, in order. A part that a later
        /// part's side effects could change goes into a temp as well.
        /// </summary>
        private List<Func<ExpressionSer>> OnceInOrder(
            IReadOnlyList<BoundExpression> parts,
            List<ExpressionSer> effects,
            bool stable,
            SerializationContext arg,
            bool callBetween = false)
            => parts
                .Select((part, i) => Once(part, effects, stable && !parts.Skip(i + 1).Any(HasEffects), arg, callBetween))
                .ToList();

        /// <summary>
        /// Calls an extension property accessor's implementation method.
        /// </summary>
        private MethodCallExpression AccessorCall(
            MethodSymbol accessor,
            Func<ExpressionSer> receiverOpt,
            ExpressionSer valueOpt,
            LocationSer location,
            SerializationContext arg)
        {
            var args = new List<MethodCallArg>();
            if (receiverOpt != null)
            { args.Add(new MethodCallArg { Value = receiverOpt() }); }

            if (valueOpt != null)
            { args.Add(new MethodCallArg { Value = valueOpt }); }

            return new MethodCallExpression
            {
                Method = arg.SymbolSerializer.GetMethodSpecId(ToExtensionImplementation(accessor)),
                Arguments = args,
                Location = location
            };
        }

        /// <summary>
        /// Returns a reader for <paramref name="expression"/>. One with side
        /// effects is evaluated once, into a temp. When not
        /// <paramref name="stable"/>, later code may reassign it, so only a
        /// constant, <c>this</c> or <c>base</c> is read again. With
        /// <paramref name="callBetween"/>, a getter runs before the next read, so a field is
        /// not read again either.
        /// </summary>
        private Func<ExpressionSer> Once(
            BoundExpression expression,
            List<ExpressionSer> effects,
            bool stable,
            SerializationContext arg,
            bool callBetween = false)
        {
            if (expression.ConstantValueOpt != null
                || expression is BoundThisReference or BoundBaseReference
                || (stable && (callBetween ? IsUnchangedByCalls(expression) : IsRepeatable(expression))))
            { return () => (ExpressionSer)Visit(expression, arg); }

            var temp = NewTemp(expression.Type, arg);
            effects.Add(Assign(temp(), (ExpressionSer)Visit(expression, arg), expression));
            return temp;
        }

        /// <summary>
        /// A compiler temp in the innermost scope block. Stage 2 declares it
        /// on first use.
        /// </summary>
        private Func<ExpressionSer> NewTemp(TypeSymbol type, SerializationContext arg)
        {
            var name = "$t" + (++tempId);
            var typeId = arg.SymbolSerializer.GetTypeSpecId(type);
            var blockId = scopeBlockStack.First.Value.id;
            return () => new LocalVariableRefExpression
            {
                LocalVariable = new LocalVariableSer
                {
                    Name = name,
                    Type = typeId,
                    BlockId = blockId
                }
            };
        }

        private static BinaryExpression Assign(ExpressionSer left, ExpressionSer right, BoundNode node)
            => new BinaryExpression
            {
                Left = left,
                Right = right,
                Operator = (int)CLR.AST.BinaryOperator.Assignment,
                Location = node.Syntax.Location.GetSerLoc()
            };

        /// <summary>
        /// Joins expressions with the comma operator. The last one is the value.
        /// </summary>
        private static ExpressionSer Sequence(List<ExpressionSer> expressions, BoundNode node)
            => expressions.Aggregate((left, right) => new BinaryExpression
            {
                Left = left,
                Right = right,
                Operator = (int)CLR.AST.BinaryOperator.Comma,
                Location = node.Syntax.Location.GetSerLoc()
            });

        private static bool IsPostfix(BoundIncrementOperator node)
        {
            var opKind = node.OperatorKind & UnaryOperatorKind.OpMask;
            return opKind == UnaryOperatorKind.PostfixIncrement
                || opKind == UnaryOperatorKind.PostfixDecrement;
        }

        private static bool IsExtensionProperty(BoundExpression expression)
            => expression is BoundPropertyAccess { PropertySymbol: var property }
                && property.IsExtensionBlockMember();

        /// <summary>
        /// True when reading <paramref name="expression"/> again has no side
        /// effects. A property getter is a call, so it is not. Built-in
        /// arithmetic and conversions of such parts are not either (#217).
        /// </summary>
        private static bool IsRepeatable(BoundExpression expression)
            => expression switch
            {
                BoundLocal or BoundParameter or BoundThisReference => true,
                BoundFieldAccess field => field.ReceiverOpt == null || IsRepeatable(field.ReceiverOpt),
                BoundBinaryOperator { BinaryOperatorMethod: null } binary
                    when (binary.OperatorKind & BinaryOperatorKind.TypeMask) is <= BinaryOperatorKind.Bool or BinaryOperatorKind.Enum
                    => !HasEffects(binary.Left) && !HasEffects(binary.Right),
                BoundUnaryOperator { MethodOpt: null } unary
                    when (unary.OperatorKind & UnaryOperatorKind.TypeMask) is <= UnaryOperatorKind.Bool or UnaryOperatorKind.Enum
                    => !HasEffects(unary.Operand),
                BoundConversion { Conversion.IsUserDefined: false } conversion => !HasEffects(conversion.Operand),
                _ => false
            };

        /// <summary>
        /// True when a call cannot change what <paramref name="expression"/> reads: a local or
        /// a parameter. A getter can reassign a field, so a field is read before it (#226).
        /// </summary>
        private static bool IsUnchangedByCalls(BoundExpression expression)
            => expression is BoundLocal { LocalSymbol.RefKind: RefKind.None }
                or BoundParameter { ParameterSymbol.RefKind: RefKind.None };

        private static bool HasEffects(BoundExpression expressionOpt)
            => expressionOpt != null
                && expressionOpt.ConstantValueOpt == null
                && !IsRepeatable(expressionOpt);

        private static void RequireIdentity(BoundExpression conversionOpt, BoundExpression node)
        {
            if (conversionOpt is BoundConversion { Conversion.IsIdentity: false })
            {
                throw new NotSupportedException(
                    $"A compound assignment whose operand needs a conversion is not supported, at {node.Syntax.Location}.");
            }
        }

        public override AstBase VisitIndexerAccess(BoundIndexerAccess node, SerializationContext arg)
        {
            if (IsReorderedWithEffects(node))
            {
                var effects = new List<ExpressionSer>();
                effects.Add(SpillTarget(node, effects, false, arg).Read());
                return Sequence(effects, node);
            }

            return new IndexExpression
            {
                Property = arg.SymbolSerializer.GetPropertySpecId(node.Indexer),
                Instance = node.ReceiverOpt != null ? (ExpressionSer)Visit(node.ReceiverOpt, arg) : null,
                Arguments = ToArgs(
                    node.Indexer.GetMethod,
                    node.Arguments,
                    arg,
                    argument => (ExpressionSer)Visit(argument, arg),
                    ReorderedOrNull(node.ArgsToParamsOpt),
                    true)
            };
        }

        /// <summary>
        /// An indexer with named arguments out of order, one of which is more than a constant,
        /// a local or a parameter. C# evaluates the arguments as written and passes them in
        /// parameter order, so they go into temps first (#229): one with side effects runs in
        /// order, and one that can throw (a field read, a cast) throws in order.
        /// </summary>
        private static bool IsReorderedWithEffects(BoundExpression expression)
            => expression is BoundIndexerAccess indexer
                && ReorderedOrNull(indexer.ArgsToParamsOpt) != null
                && !indexer.Arguments.All(IsPlainArgument);

        /// <summary>
        /// A constant, <c>this</c>, a local or a parameter: reading it cannot throw or run code.
        /// </summary>
        private static bool IsPlainArgument(BoundExpression argument)
            => argument.ConstantValueOpt != null
                || argument is BoundThisReference or BoundLocal or BoundParameter;

        /// <summary>
        /// A type that stands for a JavaScript object ([Extended], [ImportedType], [JsonType],
        /// [PseudoInterfaceType], or one with extern members): its fields can be accessors.
        /// </summary>
        private static bool IsNativeType(NamedTypeSymbol type)
            => type.GetAttributes().Any(attribute => attribute.AttributeClass.ToDisplayString()
                    is "System.Runtime.CompilerServices.ExtendedAttribute"
                    or "System.Runtime.CompilerServices.ImportedTypeAttribute"
                    or "System.Runtime.CompilerServices.JsonTypeAttribute"
                    or "System.Runtime.CompilerServices.PseudoInterfaceTypeAttribute")
                || type.GetMembers().OfType<MethodSymbol>().Any(method => method.IsExtern);

        /// <summary>
        /// Readers for <paramref name="arguments"/> named out of order, evaluated in written
        /// order into temps, to be passed in parameter order (#229). Only a constant or
        /// <c>this</c> is read again, or a local or a parameter that nothing after it can
        /// change. A <c>ref</c> or <c>out</c> argument keeps its storage: only the parts of
        /// its address go into temps, and the address is read where C# takes it.
        /// </summary>
        private List<Func<ExpressionSer>> WrittenOrder(
            MethodSymbol method,
            IList<BoundExpression> arguments,
            IList<int> argsToParams,
            List<ExpressionSer> effects,
            bool laterEffects,
            SerializationContext arg)
            => arguments
                .Select((argument, i) =>
                {
                    var refKind = method.Parameters[argsToParams[i]].RefKind;
                    if (refKind is RefKind.Ref or RefKind.Out or RefKind.RefReadOnly)
                    {
                        if (argument is not (BoundFieldAccess or BoundArrayAccess))
                        { return () => (ExpressionSer)Visit(argument, arg); }

                        // C# takes the address here: a null receiver or array throws before
                        // the later arguments run, so read it once at this point. A field of a
                        // native type may be a JS accessor, whose getter must not run: only its
                        // receiver is checked for null.
                        var access = SpillTarget(argument, effects, true, arg);
                        if (argument is BoundArrayAccess)
                        { effects.Add(access.Read()); }
                        else if (argument is BoundFieldAccess { FieldSymbol: var field, ReceiverOpt: not BoundThisReference } fieldAccess
                            && !field.IsStatic)
                        {
                            effects.Add(IsNativeType(field.ContainingType)
                                ? NotNull(((FieldExpression)access.Read()).Instance, fieldAccess, arg)
                                : access.Read());
                        }

                        return access.Read;
                    }

                    var stable = !laterEffects && !arguments.Skip(i + 1).Any(HasEffects);
                    return IsPlainArgument(argument) && (stable || argument is not (BoundLocal or BoundParameter))
                        ? () => (ExpressionSer)Visit(argument, arg)
                        : Once(argument, effects, false, arg);
                })
                .ToList();

        /// <summary>
        /// <c>receiver ?? throw new NullReferenceException()</c>: fails as C# does on a null
        /// receiver, without reading anything from it. Typed object, so Stage 2 checks null and
        /// undefined, not truthiness: a native value can be 0 or "".
        /// </summary>
        private ExpressionSer NotNull(ExpressionSer receiver, BoundFieldAccess field, SerializationContext arg)
        {
            var exception = arg.Compilation.GetTypeByMetadataName("System.NullReferenceException");
            var ctor = exception.InstanceConstructors.First(constructor => constructor.ParameterCount == 0);
            return new NullCoalescingOperatorSer
            {
                Location = field.Syntax.GetSerLoc(),
                Left = receiver,
                Right = (ExpressionSer)Visit(
                    new BoundThrowExpression(field.Syntax, new BoundObjectCreationExpression(field.Syntax, ctor), null),
                    arg),
                Type = arg.SymbolSerializer.GetTypeSpecId(arg.Compilation.GetSpecialType(SpecialType.System_Object))
            };
        }

        /// <summary>
        /// <c>m[col: c(), row: r()] = v</c>: the arguments go into temps, then the setter runs.
        /// Used as a value, the value is kept too, since a setter call has none.
        /// </summary>
        private ExpressionSer ReorderedIndexerAssignment(BoundAssignmentOperator node, SerializationContext arg)
        {
            var effects = new List<ExpressionSer>();
            var access = SpillTarget(node.Left, effects, HasEffects(node.Right), arg);
            if (ReferenceEquals(node, statementExpression))
            {
                effects.Add(access.Write((ExpressionSer)Visit(node.Right, arg)));
            }
            else
            {
                var value = Once(node.Right, effects, false, arg);
                effects.Add(access.Write(value()));
                effects.Add(value());
            }

            return Sequence(effects, node);
        }

        // -----------------------------------------------------------------
        // C# 8 indices and ranges (Phase F6 back-fill).
        //
        // Roslyn binds `^x`, `x..y`, and `arr[index-or-range]` to dedicated
        // bound shapes (BoundFromEndIndexExpression / BoundRangeExpression /
        // BoundImplicitIndexerAccess) that have no overrides on the base
        // BoundAstToNotImplemented class — so they fell through to the
        // default `throw new NotImplementedException()` until this phase.
        //
        // The lowering shape is:
        //   - `^x`              → `new System.Index(x, fromEnd: true)`
        //   - `x..y`            → `new System.Range(x, y)`
        //   - `x..` / `..y` etc → `new System.Range(left ?? Index.Start,
        //                                            right ?? Index.End)`
        //   - `arr[index]`      → `arr[index.GetOffset(arr.Length)]`
        //   - `arr[range]`      → `RuntimeHelpers.GetSubArray<T>(arr, range)`
        //   - `list[index]`     → `list[index.GetOffset(list.Count)]`
        //   - `string[index]`   → `string[index.GetOffset(string.Length)]`
        //
        // Range-based slicing on List<T> / string is intentionally deferred
        // to a separate follow-up: List<T> has no Slice(int, int) member on
        // the NScript facade, and string Substring lowering needs more
        // wiring. Throw with an actionable message rather than emit broken JS.
        // -----------------------------------------------------------------

        public override AstBase VisitFromEndIndexExpression(BoundFromEndIndexExpression node, SerializationContext arg)
        {
            var location = node.Syntax.Location.GetSerLoc();
            if (!(node.Type is NamedTypeSymbol indexType))
            {
                throw new InvalidOperationException(
                    $"Expected NamedTypeSymbol for '^x' expression at {node.Syntax.Location}, "
                    + $"but was '{node.Type?.GetType().Name ?? "null"}'.");
            }
            var ctor = node.MethodOpt ?? IndexCtor(indexType);

            return new NewExpression
            {
                Location = location,
                Type = arg.SymbolSerializer.GetTypeSpecId(indexType),
                Method = arg.SymbolSerializer.GetMethodSpecId(ctor),
                Arguments = new List<MethodCallArg>
                {
                    new MethodCallArg { Value = (ExpressionSer)Visit(node.Operand, arg) },
                    new MethodCallArg { Value = new BoolLiteralExpression { Value = true } },
                },
            };
        }

        public override AstBase VisitRangeExpression(BoundRangeExpression node, SerializationContext arg)
        {
            var location = node.Syntax.Location.GetSerLoc();
            if (!(node.Type is NamedTypeSymbol rangeType))
            {
                throw new InvalidOperationException(
                    $"Expected NamedTypeSymbol for range expression at {node.Syntax.Location}, "
                    + $"but was '{node.Type?.GetType().Name ?? "null"}'.");
            }

            // Always lower to `new Range(Index, Index)` — ignore node.MethodOpt
            // because Roslyn may bind it to a 0/1-parameter factory (Range.All,
            // Range.StartAt, Range.EndAt) for open-ended forms, while we want
            // a uniform 2-parameter ctor emission with synthesised boundaries.
            var ctor = RangeCtor(rangeType);
            if (!(ctor.Parameters[0].Type is NamedTypeSymbol indexType))
            {
                throw new InvalidOperationException(
                    "System.Range..ctor first parameter type must be a NamedTypeSymbol (System.Index).");
            }

            var leftExpr = node.LeftOperandOpt != null
                ? (ExpressionSer)Visit(node.LeftOperandOpt, arg)
                : ResolveIndexBoundary(indexType, "Start", arg, location);
            var rightExpr = node.RightOperandOpt != null
                ? (ExpressionSer)Visit(node.RightOperandOpt, arg)
                : ResolveIndexBoundary(indexType, "End", arg, location);

            return new NewExpression
            {
                Location = location,
                Type = arg.SymbolSerializer.GetTypeSpecId(rangeType),
                Method = arg.SymbolSerializer.GetMethodSpecId(ctor),
                Arguments = new List<MethodCallArg>
                {
                    new MethodCallArg { Value = leftExpr },
                    new MethodCallArg { Value = rightExpr },
                },
            };
        }

        public override AstBase VisitImplicitIndexerAccess(BoundImplicitIndexerAccess node, SerializationContext arg)
        {
            var location = node.Syntax.Location.GetSerLoc();
            var argType = node.Argument.Type as NamedTypeSymbol;

            if (argType is null)
            {
                throw new NotSupportedException(
                    "BoundImplicitIndexerAccess argument has no NamedTypeSymbol type; "
                    + "only System.Index and System.Range arguments are supported.");
            }

            if (IsSystemIndex(argType))
            {
                return LowerImplicitIndexAccess(node, argType, location, arg);
            }

            if (IsSystemRange(argType))
            {
                return LowerImplicitRangeAccess(node, location, arg);
            }

            throw new NotSupportedException(
                $"BoundImplicitIndexerAccess argument type '{argType}' is unsupported. "
                + "Only System.Index and System.Range arguments are recognised.");
        }

        private AstBase LowerImplicitIndexAccess(
            BoundImplicitIndexerAccess node,
            NamedTypeSymbol indexType,
            LocationSer location,
            SerializationContext arg)
        {
            // The receiver is read for the element and for Count: one with side effects goes
            // into a temp first, so it runs once (#228). A write goes to SpillTarget instead
            // (IsSpilledFromEnd), since the sequence below cannot be written to.
            var effects = new List<ExpressionSer>();
            var receiver = IsSpilledFromEnd(node)
                ? Once(node.Receiver, effects, false, arg)
                : SharedReader((ExpressionSer)Visit(node.Receiver, arg));
            var offset = IndexOffset(
                node.Receiver.Type,
                receiver(),
                (ExpressionSer)Visit(node.Argument, arg),
                ResolveGetOffset(indexType),
                location,
                arg);

            effects.Add(IndexedElement(node.Receiver.Type, receiver(), offset, location, arg));
            return Sequence(effects, node);
        }

        private static Func<ExpressionSer> SharedReader(ExpressionSer expression) => () => expression;

        /// <summary>
        /// <c>x[^i]</c> whose receiver must go into a temp first: it has side effects, or the
        /// index has side effects that could reassign it before Count is read (C# reads Count
        /// on the receiver it already evaluated). A lambda can reassign a local, so a local is
        /// spilled too.
        /// </summary>
        private static bool IsSpilledFromEnd(BoundExpression expression)
            => expression is BoundImplicitIndexerAccess implicitIndex
                && IsFromEndTarget(implicitIndex)
                && implicitIndex.Receiver is not (BoundConditionalReceiver or BoundValuePlaceholderBase)
                && (HasEffects(implicitIndex.Receiver)
                    || (IndexHasEffects(implicitIndex.Argument)
                        && implicitIndex.Receiver.ConstantValueOpt == null
                        && implicitIndex.Receiver is not (BoundThisReference or BoundBaseReference)));

        /// <summary>
        /// <c>^n</c> runs code only when <c>n</c> does; any other index, when it has effects.
        /// </summary>
        private static bool IndexHasEffects(BoundExpression index)
            => index is BoundFromEndIndexExpression fromEnd
                ? HasEffects(fromEnd.Operand)
                : HasEffects(index);

        /// <summary>
        /// <c>index.GetOffset(receiver.Length)</c>, or <c>.Count</c>.
        /// </summary>
        private static ExpressionSer IndexOffset(
            TypeSymbol receiverType,
            ExpressionSer receiver,
            ExpressionSer index,
            MethodSymbol getOffset,
            LocationSer location,
            SerializationContext arg)
            => new MethodCallExpression
            {
                Location = location,
                Method = arg.SymbolSerializer.GetMethodSpecId(getOffset),
                Instance = index,
                Arguments = new List<MethodCallArg>
                {
                    new MethodCallArg { Value = BuildLengthOrCountAccess(receiverType, receiver, location, arg) },
                },
            };

        /// <summary>
        /// Element <paramref name="offset"/> of an array, or of a receiver with an <c>int</c> indexer.
        /// </summary>
        private static ExpressionSer IndexedElement(
            TypeSymbol receiverType,
            ExpressionSer receiver,
            ExpressionSer offset,
            LocationSer location,
            SerializationContext arg)
        {
            if (receiverType is ArrayTypeSymbol)
            {
                return new ElementAccessExpression
                {
                    Location = location,
                    Left = receiver,
                    Arguments = new List<MethodCallArg>
                    {
                        new MethodCallArg { Value = offset },
                    },
                };
            }

            var indexerProp = ResolveIntIndexer(receiverType);
            if (indexerProp is null)
            {
                throw new NotSupportedException(
                    $"Index-based indexer access on '{receiverType}' requires an 'int' indexer "
                    + "on the receiver type. Only T[], List<T>, IList<T>, IReadOnlyList<T>, "
                    + "and string are supported in this slice.");
            }

            return new IndexExpression
            {
                Property = arg.SymbolSerializer.GetPropertySpecId(indexerProp),
                Instance = receiver,
                Arguments = new List<MethodCallArg>
                {
                    new MethodCallArg { Value = offset },
                },
            };
        }

        private AstBase LowerImplicitRangeAccess(
            BoundImplicitIndexerAccess node,
            LocationSer location,
            SerializationContext arg)
        {
            if (!(node.Receiver.Type is ArrayTypeSymbol arrayType))
            {
                throw new NotSupportedException(
                    $"Range-based indexer access on '{node.Receiver.Type}' is not supported. "
                    + "Only T[] receivers are supported in Phase F6; List<T> / string range "
                    + "slicing is deferred to a follow-up. Use 'src.ToArray()[range]' or "
                    + "'string.Substring(start, length)' as a workaround.");
            }

            var receiverExpr = (ExpressionSer)Visit(node.Receiver, arg);
            var rangeExpr = (ExpressionSer)Visit(node.Argument, arg);
            return CallGetSubArray(arrayType, receiverExpr, rangeExpr, location, arg);
        }

        // `RuntimeHelpers.GetSubArray<T>(array, range)`.
        private static ExpressionSer CallGetSubArray(
            ArrayTypeSymbol arrayType,
            ExpressionSer receiverExpr,
            ExpressionSer rangeExpr,
            LocationSer location,
            SerializationContext arg)
        {
            // System.Array's assembly: an element type such as Person[] lives in the user's assembly.
            var corlib = arrayType.BaseTypeNoUseSiteDiagnostics?.ContainingAssembly
                ?? arrayType.ElementType.ContainingAssembly;
            var runtimeHelpers = corlib?.GetTypeByMetadataName(
                "System.Runtime.CompilerServices.RuntimeHelpers");
            if (runtimeHelpers is null)
            {
                throw new InvalidOperationException(
                    "System.Runtime.CompilerServices.RuntimeHelpers is required to lower "
                    + "range-based indexer access on arrays. Add the type to the mscorlib facade.");
            }

            var getSubArrayDef = runtimeHelpers
                .GetMembers("GetSubArray")
                .OfType<MethodSymbol>()
                .FirstOrDefault(m => m.IsStatic
                    && m.IsGenericMethod
                    && m.Arity == 1
                    && m.ParameterCount == 2);
            if (getSubArrayDef is null)
            {
                throw new InvalidOperationException(
                    "System.Runtime.CompilerServices.RuntimeHelpers.GetSubArray<T>(T[], Range) "
                    + "is required to lower range-based indexer access on arrays. Add the method "
                    + "to the mscorlib facade.");
            }

            var getSubArray = getSubArrayDef.Construct(arrayType.ElementType);

            return new MethodCallExpression
            {
                Location = location,
                Method = arg.SymbolSerializer.GetMethodSpecId(getSubArray),
                Instance = null,
                Arguments = new List<MethodCallArg>
                {
                    new MethodCallArg { Value = receiverExpr },
                    new MethodCallArg { Value = rangeExpr },
                },
            };
        }

        private static ExpressionSer ResolveIndexBoundary(
            NamedTypeSymbol indexType,
            string propertyName,
            SerializationContext arg,
            LocationSer location)
        {
            var prop = indexType
                .GetMembers(propertyName)
                .OfType<PropertySymbol>()
                .FirstOrDefault(p => p.IsStatic && p.GetMethod != null);
            if (prop is null)
            {
                throw new InvalidOperationException(
                    $"System.Index.{propertyName} static property is required to lower "
                    + "open-ended range expressions ('x..' / '..y' / '..'). Add the property "
                    + "to the mscorlib facade.");
            }

            return new PropertyExpression
            {
                Property = arg.SymbolSerializer.GetPropertySpecId(prop),
                Instance = null,
                IsNotVirtual = false,
                Location = location,
            };
        }

        private static MethodSymbol ResolveGetOffset(NamedTypeSymbol indexType)
        {
            var method = indexType
                .GetMembers("GetOffset")
                .OfType<MethodSymbol>()
                .FirstOrDefault(m => !m.IsStatic
                    && m.ParameterCount == 1
                    && m.Parameters[0].Type.SpecialType == SpecialType.System_Int32);
            if (method is null)
            {
                throw new InvalidOperationException(
                    "System.Index.GetOffset(int) is required to lower index-based indexer "
                    + "access. Add the method to the mscorlib facade.");
            }

            return method;
        }

        private static PropertySymbol ResolveIntIndexer(TypeSymbol receiverType)
        {
            if (!(receiverType is NamedTypeSymbol named))
            {
                return null;
            }

            return named
                .GetMembers(WellKnownMemberNames.Indexer)
                .OfType<PropertySymbol>()
                .FirstOrDefault(p => !p.IsStatic
                    && p.IsIndexer
                    && p.ParameterCount == 1
                    && p.Parameters[0].Type.SpecialType == SpecialType.System_Int32);
        }

        private static ExpressionSer BuildLengthOrCountAccess(
            TypeSymbol receiverType,
            ExpressionSer receiverExpr,
            LocationSer location,
            SerializationContext arg)
        {
            PropertySymbol prop = null;

            if (receiverType is ArrayTypeSymbol arrayType)
            {
                prop = FindInstanceProperty(arrayType.BaseTypeNoUseSiteDiagnostics, "Length");
            }
            else if (receiverType is NamedTypeSymbol named)
            {
                if (named.SpecialType == SpecialType.System_String)
                {
                    prop = FindInstanceProperty(named, "Length");
                }
                else
                {
                    prop = ResolveCountProperty(named);
                }
            }

            if (prop is null)
            {
                throw new NotSupportedException(
                    $"Could not resolve a Length or Count property on receiver type "
                    + $"'{receiverType}'. Required to lower implicit indexer access with an "
                    + "Index or Range argument. Only T[], List<T>, IList<T>, IReadOnlyList<T>, "
                    + "and string are supported in this slice.");
            }

            return new PropertyExpression
            {
                Property = arg.SymbolSerializer.GetPropertySpecId(prop),
                Instance = !prop.IsStatic ? receiverExpr : null,
                IsNotVirtual = false,
                Location = location,
            };
        }

        private static PropertySymbol ResolveCountProperty(NamedTypeSymbol type)
        {
            var direct = FindInstanceProperty(type, "Count");
            if (direct != null)
            {
                return direct;
            }

            foreach (var iface in type.AllInterfacesNoUseSiteDiagnostics)
            {
                var fromIface = FindInstanceProperty(iface, "Count");
                if (fromIface != null)
                {
                    return fromIface;
                }
            }

            return null;
        }

        private static PropertySymbol FindInstanceProperty(TypeSymbol type, string name)
            => type?
                .GetMembers(name)
                .OfType<PropertySymbol>()
                .FirstOrDefault(p => !p.IsStatic && p.ParameterCount == 0);

        // True iff `type` is `System.Index`, anchored to the global namespace.
        private static bool IsSystemIndex(NamedTypeSymbol type)
            => IsSystemNamespaceType(type, "Index");

        // True iff `type` is `System.Range`, anchored to the global namespace.
        private static bool IsSystemRange(NamedTypeSymbol type)
            => IsSystemNamespaceType(type, "Range");

        private static bool IsSystemNamespaceType(NamedTypeSymbol type, string metadataName)
        {
            if (type is null || type.MetadataName != metadataName)
            {
                return false;
            }

            var ns = type.ContainingNamespace;
            return ns?.Name == "System"
                && ns.ContainingNamespace?.IsGlobalNamespace == true;
        }

        public override AstBase VisitInstrumentationPayloadRoot(BoundInstrumentationPayloadRoot node, SerializationContext arg) => throw new NotImplementedException();

        // A JS + chain that starts with a string: each hole is converted by its own toString, in order.
        // Roslyn's own lowering runs after these bound trees are captured.
        public override AstBase VisitInterpolatedString(BoundInterpolatedString node, SerializationContext arg)
        {
            var location = node.Syntax.Location.GetSerLoc();
            if (node.ConstantValueOpt != null)
            {
                var literal = GetConstLiteral(node.ConstantValueOpt);
                literal.Location = location;
                return literal;
            }

            var operands = node.Parts
                .Select(part => part is BoundStringInsert hole
                    ? ToStringOperand(hole, node.Type.BaseTypeNoUseSiteDiagnostics, arg)
                    : (ExpressionSer)Visit(part, arg))
                .ToList();
            if (node.Parts[0] is BoundStringInsert)
            {
                operands.Insert(0, new StringLiteralExpression { Value = string.Empty, Location = location });
            }

            return operands.Aggregate((left, right) => new BinaryExpression
            {
                Left = left,
                Right = right,
                Operator = (int)CLR.AST.BinaryOperator.Plus,
                Location = location
            });
        }

        private ExpressionSer ToStringOperand(BoundStringInsert hole, TypeSymbol objectType, SerializationContext arg)
        {
            // Csc.CreateCompilation reports these as errors; this catches what it cannot see, such as generated code.
            if (hole.Alignment != null || hole.Format != null)
            {
                var span = hole.Syntax.Location.GetMappedLineSpan();
                throw new NotSupportedException(
                    $"{span.Path}({span.StartLinePosition.Line + 1}): {SerializationHelper.UnsupportedInterpolationMessage}");
            }

            var type = hole.Value.Type;
            var value = (ExpressionSer)Visit(hole.Value, arg);
            var isBareNumber = HasNoRuntimeType(type.StrippedType());
            if (type.IsEnumType() && !isBareNumber)
            {
                // A boxed enum is a bare number in JS, so call ToString by name. The cast keeps the
                // type of an enum constant, which is visited as a number.
                return CallToString(
                    type.BaseTypeNoUseSiteDiagnostics,
                    new TypeCastExpression { Expression = value, Type = arg.SymbolSerializer.GetTypeSpecId(type) },
                    arg);
            }

            if (!type.IsReferenceType && !isBareNumber)
            {
                value = new BoxCastExpression { Expression = value };
            }

            ExpressionSer OrEmpty(ExpressionSer expression) => new NullCoalescingOperatorSer
            {
                Left = expression,
                Right = new StringLiteralExpression { Value = string.Empty },
                Type = arg.SymbolSerializer.GetTypeSpecId(objectType)
            };

            if (!type.IsNonNullableValueType() && hole.Value.ConstantValueOpt is not { IsString: true })
            {
                value = OrEmpty(value);
            }

            // The text of an enum, a number, bool, char or string is never null.
            if (type.StrippedType() is var bare
                && (bare.IsEnumType() || bare.SpecialType is >= SpecialType.System_Boolean and <= SpecialType.System_String))
            {
                return value;
            }

            // A struct that does not override ToString (a tuple, say) has none to call: + converts its box.
            if (type is NamedTypeSymbol
                && type.IsNonNullableValueType()
                && !type.GetMembers(WellKnownMemberNames.ObjectToString).Any(member => member.IsOverride))
            {
                return value;
            }

            // Any other ToString may return null, which + would print as "null".
            return OrEmpty(CallToString(objectType, value, arg));
        }

        private static MethodCallExpression CallToString(TypeSymbol declaringType, ExpressionSer instance, SerializationContext arg)
            => new MethodCallExpression
            {
                Method = arg.SymbolSerializer.GetMethodSpecId(declaringType
                    .GetMembers(WellKnownMemberNames.ObjectToString)
                    .OfType<MethodSymbol>()
                    .Single(m => m.ParameterCount == 0)),
                Instance = instance,
                Arguments = new List<MethodCallArg>()
            };

        // A hole prints the number of these enums: a PR #172 ruling, kept when they got a JS type.
        private static bool HasNoRuntimeType(TypeSymbol type)
            => type.IsEnumType()
                && type.GetAttributes().Any(attribute => attribute.AttributeClass.ToDisplayString()
                    is "System.Runtime.CompilerServices.ExtendedAttribute"
                    or "System.Runtime.CompilerServices.ImportedTypeAttribute"
                    or "System.Runtime.CompilerServices.JsonTypeAttribute");

        public override AstBase VisitIsOperator(BoundIsOperator node, SerializationContext arg)
            => new IsExpression
            {
                Location = node.Syntax.Location.GetSerLoc(),
                Expression = (ExpressionSer)Visit(node.Operand, arg),
                Type = arg.SymbolSerializer.GetTypeSpecId((TypeSymbol)node.TargetType.ExpressionSymbol)
            };

        public override AstBase VisitIsPatternExpression(BoundIsPatternExpression node, SerializationContext arg)
            => new IsPatternExpression
            {
                Lhs = Visit(node.Expression, arg) as ExpressionSer,
                Pattern = Visit(node.Pattern, arg) as Pattern
            };

        public override AstBase VisitRelationalPattern(BoundRelationalPattern node, SerializationContext arg)
            => new RelationalPattern
            {
                Operator = (int)GetNScriptOperator(node.Relation),
                ConstantExpression = KeepEnumType(node.Value, GetConstLiteral(node.ConstantValue) as ExpressionSer, arg),
                RejectsNull = true,
                Location = node.Syntax.GetSerLoc()
            };

        public override AstBase VisitBinaryPattern(BoundBinaryPattern node, SerializationContext arg)
            => new BinaryPattern
            {
                Disjunction = node.Disjunction,
                Left = (Pattern)Visit(node.Left, arg),
                Right = (Pattern)Visit(node.Right, arg),
                Location = node.Syntax.GetSerLoc()
            };

        public override AstBase VisitNegatedPattern(BoundNegatedPattern node, SerializationContext arg)
            => new NegatedPattern
            {
                Inner = (Pattern)Visit(node.Negated, arg),
                Location = node.Syntax.GetSerLoc()
            };

        // A property pattern `T { A: p } v`: each member is read off a PatternInputExpression, and
        // Stage 2 tests the value read with its sub-pattern (ADR 0026). C# 10 `{ A.B: p }` is
        // `{ A: { B: p } }`, so a null A fails it. SerializationHelper rejects positional patterns.
        public override AstBase VisitRecursivePattern(BoundRecursivePattern node, SerializationContext arg)
        {
            if (!node.Deconstruction.IsDefaultOrEmpty)
            {
                throw new NotSupportedException(
                    $"Positional patterns are not supported ({node.Syntax.Location}). "
                    + "See docs/language/csharp9-13-status.md.");
            }

            return new RecursivePattern
            {
                DeclaredType = NeedsTypeTest(node)
                    ? arg.SymbolSerializer.GetTypeSpecId(node.DeclaredType.Type)
                    : 0,
                LocalVariableOpt = node.VariableAccess is BoundLocal local
                    ? ((LocalVariableRefExpression)VisitLocal(local, arg)).LocalVariable
                    : null,
                RejectsNull = node.InputType.CanContainNull(),
                Subpatterns = node.Properties.IsDefault
                    ? new List<SubpatternSer>()
                    : node.Properties
                        .Select(property => ToSubpattern(
                            property.Member,
                            node.NarrowedType,
                            (Pattern)Visit(property.Pattern, arg),
                            property.Syntax,
                            arg))
                        .ToList(),
                Location = node.Syntax.GetSerLoc()
            };
        }

        // `T { ... }` on a T or a T? is only a null test, as Roslyn reads it. A type test there would
        // miss a raw T? struct and a [JsonType] object, which are not instances at run time.
        private static bool NeedsTypeTest(BoundRecursivePattern node)
            => node.DeclaredType != null
                && !node.DeclaredType.Type.Equals(node.InputType.StrippedType(), TypeCompareKind.AllIgnoreOptions);

        // `A.B: p` on a value of inputType is `A: { B: p }`.
        private SubpatternSer ToSubpattern(
            BoundPropertySubpatternMember member,
            TypeSymbol inputType,
            Pattern pattern,
            SyntaxNode syntax,
            SerializationContext arg)
        {
            if (member.Receiver == null)
            {
                return ReadMember(member.Symbol, inputType, member.Type, pattern, syntax, arg);
            }

            var hop = new RecursivePattern
            {
                RejectsNull = member.Receiver.Type.CanContainNull(),
                Subpatterns = new List<SubpatternSer>
                {
                    ReadMember(member.Symbol, member.Receiver.Type, member.Type, pattern, syntax, arg)
                },
                Location = syntax.GetSerLoc()
            };
            return ToSubpattern(member.Receiver, inputType, hop, syntax, arg);
        }

        // Reads a field or property off the pattern input, as an ordinary access would.
        private SubpatternSer ReadMember(
            Symbol member,
            TypeSymbol inputType,
            TypeSymbol valueType,
            Pattern pattern,
            SyntaxNode syntax,
            SerializationContext arg)
        {
            var input = new PatternInputExpression
            {
                Type = arg.SymbolSerializer.GetTypeSpecId(inputType),
                Location = syntax.GetSerLoc()
            };
            ExpressionSer access = member switch
            {
                PropertySymbol property when property.IsExtensionBlockMember()
                    => ToExtensionCall(
                        property.GetMethod,
                        new BoundListPatternReceiverPlaceholder(syntax, inputType),
                        Array.Empty<BoundExpression>(),
                        null,
                        syntax,
                        arg),
                PropertySymbol property => new PropertyExpression
                {
                    Property = arg.SymbolSerializer.GetPropertySpecId(property),
                    Instance = input,
                    Location = syntax.GetSerLoc()
                },
                FieldSymbol field => new FieldExpression
                {
                    Field = arg.SymbolSerializer.GetFieldSpecId(field.CorrespondingTupleField ?? field),
                    Instance = input,
                    Location = syntax.GetSerLoc()
                },
                _ => throw new NotSupportedException(
                    $"A property pattern cannot read '{member}' ({syntax.Location}).")
            };

            return new SubpatternSer
            {
                Access = access,
                Type = arg.SymbolSerializer.GetTypeSpecId(valueType),
                Pattern = pattern
            };
        }

        // The value a pattern tests, when Roslyn builds the read (an extension property here).
        public override AstBase VisitListPatternReceiverPlaceholder(BoundListPatternReceiverPlaceholder node, SerializationContext arg)
            => new PatternInputExpression
            {
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type),
                Location = node.Syntax.GetSerLoc()
            };

        // A C# 11 list pattern `[p0, p1, .., q] v` is the property pattern `{ Length: 3 (>= 3 with a
        // slice), [0]: p0, [1]: p1, [Length - 1]: q, slice: s } v` (ADR 0026). Elements are read with
        // an int index, so `[1]` stays `t[1]`. SerializationHelper rejects what this cannot read (NSC0170).
        public override AstBase VisitListPattern(BoundListPattern node, SerializationContext arg)
        {
            var syntax = node.Syntax;
            var count = node.Subpatterns.Length;
            var sliceAt = -1;
            for (var i = 0; i < count; i++)
            {
                if (node.Subpatterns[i] is BoundSlicePattern)
                {
                    sliceAt = i;
                }
            }

            ExpressionSer Input() => new PatternInputExpression
            {
                Type = arg.SymbolSerializer.GetTypeSpecId(node.NarrowedType),
                Location = syntax.GetSerLoc()
            };
            ExpressionSer Length() => node.LengthAccess is BoundArrayLength
                ? BuildLengthOrCountAccess(node.NarrowedType, Input(), syntax.GetSerLoc(), arg)
                : (ExpressionSer)Visit(node.LengthAccess, arg);

            var elements = sliceAt < 0 ? count : count - 1;
            var lengthTest = sliceAt < 0
                ? (Pattern)new ConstantPattern { ConstantExpression = new IntLiteralExpression { Value = elements } }
                : new RelationalPattern
                {
                    Operator = (int)CLR.AST.BinaryOperator.GreaterThanOrEqual,
                    ConstantExpression = new IntLiteralExpression { Value = elements }
                };
            lengthTest.RejectsNull = true;
            lengthTest.Location = syntax.GetSerLoc();

            var subpatterns = new List<SubpatternSer>
            {
                new SubpatternSer
                {
                    Access = Length(),
                    Type = arg.SymbolSerializer.GetTypeSpecId(node.LengthAccess.Type),
                    Pattern = lengthTest
                }
            };

            for (var i = 0; i < count; i++)
            {
                var pattern = node.Subpatterns[i];
                if (pattern is BoundDiscardPattern || pattern is BoundSlicePattern { Pattern: null or BoundDiscardPattern })
                {
                    continue;
                }

                if (pattern is BoundSlicePattern slice)
                {
                    subpatterns.Add(new SubpatternSer
                    {
                        Access = ReadSlice(slice, Input(), sliceAt, count - sliceAt - 1, Length, arg),
                        Type = arg.SymbolSerializer.GetTypeSpecId(slice.Pattern.InputType),
                        Pattern = (Pattern)Visit(slice.Pattern, arg)
                    });
                    continue;
                }

                // Before the slice, element i; after it, element Length - (count - i).
                var index = sliceAt < 0 || i < sliceAt
                    ? (ExpressionSer)new IntLiteralExpression { Value = i }
                    : new BinaryExpression
                    {
                        Operator = (int)CLR.AST.BinaryOperator.Minus,
                        Left = Length(),
                        Right = new IntLiteralExpression { Value = count - i },
                        Location = syntax.GetSerLoc()
                    };
                subpatterns.Add(new SubpatternSer
                {
                    Access = ReadElement(node.IndexerAccess, Input(), index, syntax, arg),
                    Type = arg.SymbolSerializer.GetTypeSpecId(pattern.InputType),
                    Pattern = (Pattern)Visit(pattern, arg)
                });
            }

            return new RecursivePattern
            {
                LocalVariableOpt = node.VariableAccess is BoundLocal local
                    ? ((LocalVariableRefExpression)VisitLocal(local, arg)).LocalVariable
                    : null,
                RejectsNull = node.InputType.CanContainNull(),
                Subpatterns = subpatterns,
                Location = syntax.GetSerLoc()
            };
        }

        // Element `index` (an int) of the list pattern input, through the int indexer Roslyn found.
        private static ExpressionSer ReadElement(
            BoundExpression indexerAccess,
            ExpressionSer input,
            ExpressionSer index,
            SyntaxNode syntax,
            SerializationContext arg)
        {
            var arguments = new List<MethodCallArg> { new MethodCallArg { Value = index } };
            return (indexerAccess as BoundImplicitIndexerAccess)?.IndexerOrSliceAccess switch
            {
                BoundArrayAccess => new ElementAccessExpression
                {
                    Left = input,
                    Arguments = arguments,
                    Location = syntax.GetSerLoc()
                },
                BoundIndexerAccess intIndexer => new IndexExpression
                {
                    Property = arg.SymbolSerializer.GetPropertySpecId(intIndexer.Indexer),
                    Instance = input,
                    Arguments = arguments,
                    Location = syntax.GetSerLoc()
                },
                _ => throw new NotSupportedException(
                    $"A list pattern needs an int indexer to read elements ({syntax.Location}). "
                    + "See docs/language/csharp9-13-status.md.")
            };
        }

        // The `..` part of a list pattern: elements [start, Length - fromEnd). An array is sliced by
        // RuntimeHelpers.GetSubArray, as `a[start..^fromEnd]` is; a string by Substring.
        private ExpressionSer ReadSlice(
            BoundSlicePattern slice,
            ExpressionSer input,
            int start,
            int fromEnd,
            Func<ExpressionSer> length,
            SerializationContext arg)
        {
            var syntax = slice.Syntax;
            var location = syntax.GetSerLoc();
            var inputType = slice.InputType.StrippedType();
            if (inputType is ArrayTypeSymbol { IsSZArray: true } arrayType)
            {
                var range = NewRange((NamedTypeSymbol)slice.ArgumentPlaceholder.Type, start, fromEnd, location, arg);
                return CallGetSubArray(arrayType, input, range, location, arg);
            }

            if (inputType.SpecialType == SpecialType.System_String
                && slice.IndexerAccess is BoundImplicitIndexerAccess { IndexerOrSliceAccess: BoundCall substring })
            {
                return new MethodCallExpression
                {
                    Method = arg.SymbolSerializer.GetMethodSpecId(substring.Method),
                    Instance = input,
                    Arguments = new List<MethodCallArg>
                    {
                        new MethodCallArg { Value = new IntLiteralExpression { Value = start } },
                        new MethodCallArg
                        {
                            Value = new BinaryExpression
                            {
                                Operator = (int)CLR.AST.BinaryOperator.Minus,
                                Left = length(),
                                Right = new IntLiteralExpression { Value = start + fromEnd },
                                Location = location
                            }
                        }
                    },
                    Location = location
                };
            }

            throw new NotSupportedException(
                $"A slice in a list pattern can only capture part of an array or a string ({syntax.Location}). "
                + "See docs/language/csharp9-13-status.md.");
        }

        // `new Range(new Index(start, false), new Index(fromEnd, true))`, that is `start..^fromEnd`.
        private static ExpressionSer NewRange(
            NamedTypeSymbol rangeType,
            int start,
            int fromEnd,
            LocationSer location,
            SerializationContext arg)
        {
            var ctor = RangeCtor(rangeType);
            var indexType = (NamedTypeSymbol)ctor.Parameters[0].Type;
            var indexCtor = IndexCtor(indexType);
            ExpressionSer NewIndex(int value, bool isFromEnd) => new NewExpression
            {
                Location = location,
                Type = arg.SymbolSerializer.GetTypeSpecId(indexType),
                Method = arg.SymbolSerializer.GetMethodSpecId(indexCtor),
                Arguments = new List<MethodCallArg>
                {
                    new MethodCallArg { Value = new IntLiteralExpression { Value = value } },
                    new MethodCallArg { Value = new BoolLiteralExpression { Value = isFromEnd } },
                },
            };

            return new NewExpression
            {
                Location = location,
                Type = arg.SymbolSerializer.GetTypeSpecId(rangeType),
                Method = arg.SymbolSerializer.GetMethodSpecId(ctor),
                Arguments = new List<MethodCallArg>
                {
                    new MethodCallArg { Value = NewIndex(start, false) },
                    new MethodCallArg { Value = NewIndex(fromEnd, true) },
                },
            };
        }

        // System.Index..ctor(int, bool), for `^x` and list pattern slices.
        private static MethodSymbol IndexCtor(NamedTypeSymbol indexType)
            => indexType
                .GetMembers(WellKnownMemberNames.InstanceConstructorName)
                .OfType<MethodSymbol>()
                .FirstOrDefault(m => m.ParameterCount == 2
                    && m.Parameters[0].Type.SpecialType == SpecialType.System_Int32
                    && m.Parameters[1].Type.SpecialType == SpecialType.System_Boolean)
                ?? throw new InvalidOperationException(
                    "System.Index..ctor(int, bool) is required to lower '^x' and list pattern slices. "
                    + "Add the constructor to the mscorlib facade.");

        // System.Range..ctor(Index, Index), for `x..y` and list pattern slices.
        private static MethodSymbol RangeCtor(NamedTypeSymbol rangeType)
            => rangeType
                .GetMembers(WellKnownMemberNames.InstanceConstructorName)
                .OfType<MethodSymbol>()
                .FirstOrDefault(m => m.ParameterCount == 2
                    && IsSystemIndex(m.Parameters[0].Type as NamedTypeSymbol)
                    && IsSystemIndex(m.Parameters[1].Type as NamedTypeSymbol))
                ?? throw new InvalidOperationException(
                    "System.Range..ctor(System.Index, System.Index) is required to lower '..' and list pattern slices. "
                    + "Add the constructor to the mscorlib facade.");

        public override AstBase VisitLabel(BoundLabel node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitLabeledStatement(BoundLabeledStatement node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitLabelStatement(BoundLabelStatement node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitLambda(BoundLambda node, SerializationContext arg)
        {
            var parameterBlock = Visit(
                node.Body,
                arg,
                node.Symbol,
                null);

            return new AnonymousMethodBodyExpr
            {
                Block = parameterBlock,
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
            };
        }

        public override AstBase VisitLocalFunctionStatement(
            BoundLocalFunctionStatement node,
            SerializationContext arg)
        {
            scopeBlockStack.First.Value.localFunctions.Add(node.Symbol.Name);

            var block =
                Visit(
                    node.Body,
                    arg,
                    node.Symbol,
                    null);

            return new LocalMethodStatement
            {
                Block = block,
                ScopeBlockId = scopeBlockStack.First.Value.id,
                MethodId = new LocalMethodIdentitySer
                {
                    MethodName = node.Symbol.Name,
                    ReturnType = arg.SymbolSerializer.GetTypeSpecId(node.Symbol.ReturnType),
                    GenericParameters = node.Symbol.Arity,
                    Parameters = block.Parameters
                }
            };
        }

        public override AstBase VisitLiteral(BoundLiteral node, SerializationContext arg)
        {
            var rv = GetConstLiteral(node.ConstantValueOpt!);
            rv.Location = node.Syntax.Location.GetSerLoc();
            return rv;
        }

        public override AstBase VisitLocal(BoundLocal node, SerializationContext arg)
            => new LocalVariableRefExpression
            {
                LocalVariable = GetLocalVariable(node.LocalSymbol, arg),
                Location = node.Syntax.Location.GetSerLoc()
            };

        public override AstBase VisitLocalDeclaration(BoundLocalDeclaration node, SerializationContext arg)
            => node.InitializerOpt == null
                ? null
                : new BinaryExpression
                {
                    // The statement takes its location from this expression; without it
                    // `var x = <init>;` gets no source map entry (#88).
                    Location = node.Syntax.Location.GetSerLoc(),
                    Operator = (int)CLR.AST.BinaryOperator.Assignment,
                    Left = new LocalVariableRefExpression
                    {
                        Location = node.Syntax.Location.GetSerLoc(),
                        LocalVariable = GetLocalVariable(node.LocalSymbol, arg)
                    },
                    Right = (ExpressionSer)Visit(node.InitializerOpt, arg)
                };

        private LocalVariableSer GetLocalVariable(LocalSymbol localSymbol, SerializationContext arg)
        {
            // A local that Roslyn generated has no name and no scope; it belongs to the method.
            if (localSymbol.ScopeDesignatorOpt == null && string.IsNullOrEmpty(localSymbol.Name))
            {
                if (!synthesizedLocals.TryGetValue(localSymbol, out var name))
                {
                    name = "local" + synthesizedLocals.Count;
                    synthesizedLocals.Add(localSymbol, name);
                }

                return new LocalVariableSer
                {
                    Name = name,
                    Type = arg.SymbolSerializer.GetTypeSpecId(localSymbol.Type),
                    BlockId = scopeBlockStack.Last.Value.id
                };
            }

            // First pass: direct designator match (the common case).
            var id = -1;
            foreach (var node in scopeBlockStack)
            {
                if (node.nodeBlock.Syntax == localSymbol.ScopeDesignatorOpt)
                {
                    id = node.id;
                    break;
                }
            }

            // Fallback: a local whose ScopeDesignator is not itself on the scope stack
            // (e.g. a declaration-pattern variable inside a switch-expression arm — the
            // arm syntax is the designator but switch expressions don't push their arms
            // as block scopes). Walk the designator's syntax ancestors until one matches
            // an active scope; this hoists the local to the nearest enclosing block,
            // which is the natural JS binding site for inline-test assignments emitted
            // by `PatternMatcher.LowerDeclarationPattern`.
            if (id == -1)
            {
                var ancestor = localSymbol.ScopeDesignatorOpt?.Parent;
                while (ancestor != null && id == -1)
                {
                    foreach (var node in scopeBlockStack)
                    {
                        if (node.nodeBlock.Syntax == ancestor)
                        {
                            id = node.id;
                            break;
                        }
                    }
                    ancestor = ancestor.Parent;
                }
            }

            if (id == -1)
            { throw new InvalidOperationException(); }

            return new LocalVariableSer
            {
                Name = localSymbol.MetadataName,
                Type = arg.SymbolSerializer.GetTypeSpecId(localSymbol.Type),
                BlockId = id
            };
        }

        public override AstBase VisitLockStatement(BoundLockStatement node, SerializationContext arg)
            => Visit(node.Body, arg);

        public override AstBase VisitLoweredConditionalAccess(BoundLoweredConditionalAccess node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitMakeRefOperator(BoundMakeRefOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitMaximumMethodDefIndex(BoundMaximumMethodDefIndex node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitMethodDefIndex(BoundMethodDefIndex node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitMethodGroup(BoundMethodGroup node, SerializationContext arg)
        {
            var method = node.Methods[0];
            if (method.MethodKind == MethodKind.LocalFunction)
            {
                return new LocalMethodExpression
                {
                    MethodName = method.Name,
                    ReturnType = arg.SymbolSerializer.GetTypeSpecId(method.ReturnType),
                    GenericParameters = node.TypeArgumentsOpt != null
                        ? node.TypeArgumentsOpt
                            .Select(t => arg.SymbolSerializer.GetTypeSpecId(t.Type))
                            .ToList()
                        : null,
                    Location = node.Syntax.Location.GetSerLoc(),
                };
            }
            else
            {
                return new MethodExpression
                {
                    Location = node.Syntax.Location.GetSerLoc(),
                    Method = arg.SymbolSerializer.GetMethodSpecId(method),
                    GenericParameters = node.TypeArgumentsOpt != null
                        ? node.TypeArgumentsOpt
                            .Select(t => arg.SymbolSerializer.GetTypeSpecId(t.Type))
                            .ToList()
                        : null,
                    Instance = !method.IsStatic
                        ? (ExpressionSer)Visit(node.ReceiverOpt, arg)
                        : null
                };
            }
        }

        public override AstBase VisitMethodInfo(BoundMethodInfo node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitModuleVersionId(BoundModuleVersionId node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitModuleVersionIdString(BoundModuleVersionIdString node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitMultipleLocalDeclarations(BoundMultipleLocalDeclarations node, SerializationContext arg)
        {
            var initializers = node
                    .LocalDeclarations
                    .Select(_ => (ExpressionSer)Visit(_, arg))
                    .Where(e => e != null)
                    .ToList();

            var location = node.Syntax.GetSerLoc();

            return initializers.Any()
                ? (StatementSer)new VariableBlockDeclaration
                {
                    Location = location,
                    Initializers = initializers
                }
                : new EmptyStatementSer { Location = location };
        }

        public override AstBase VisitNameOfOperator(BoundNameOfOperator node, SerializationContext arg)
            => (ExpressionSer)GetConstLiteral(node.ConstantValueOpt);

        public override AstBase VisitNamespaceExpression(BoundNamespaceExpression node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitNewT(BoundNewT node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitNonConstructorMethodBody(BoundNonConstructorMethodBody node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitNoOpStatement(BoundNoOpStatement node, SerializationContext arg)
            => new EmptyStatementSer { Location = node.Syntax.GetSerLoc() };

        public override AstBase VisitNoPiaObjectCreationExpression(BoundNoPiaObjectCreationExpression node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitNullCoalescingOperator(BoundNullCoalescingOperator node, SerializationContext arg)
            => new NullCoalescingOperatorSer
            {
                Location = node.Syntax.GetSerLoc(),
                Left = (ExpressionSer)Visit(node.LeftOperand, arg),
                Right = (ExpressionSer)Visit(node.RightOperand, arg),
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
            };

        public override AstBase VisitNullCoalescingAssignmentOperator(BoundNullCoalescingAssignmentOperator node, SerializationContext arg)
            => IsSetterTarget(node.LeftOperand) || IsExtensionProperty(node.LeftOperand)
            ? CoalesceToSetter(node, arg)
            : VisitTargetOnce(
                node,
                node.LeftOperand,
                left => new NullCoalescingAssignmentSer
                {
                    Location = node.Syntax.GetSerLoc(),
                    Left = left,
                    Right = (ExpressionSer)Visit(node.RightOperand, arg)
                },
                arg,
                true);

        /// <summary>
        /// <c>x ??= v</c> on a property or an indexer is <c>x ?? (x = v)</c>: the getter runs
        /// once, and the setter only when the value is null (#227). Used as a value, the new
        /// value goes into a temp, since a setter call has none.
        /// </summary>
        private ExpressionSer CoalesceToSetter(BoundNullCoalescingAssignmentOperator node, SerializationContext arg)
        {
            var effects = new List<ExpressionSer>();

            // The getter runs before the setter, so the setter must not read a field again.
            var access = SpillTarget(node.LeftOperand, effects, HasEffects(node.RightOperand), arg, true);
            var right = (ExpressionSer)Visit(node.RightOperand, arg);
            ExpressionSer assign;
            if (ReferenceEquals(node, statementExpression) || !access.WriteIsCall)
            { assign = access.Write(right); }
            else
            {
                var value = NewTemp(node.Type, arg);
                assign = Sequence(
                    new List<ExpressionSer> { Assign(value(), right, node), access.Write(value()), value() },
                    node);
            }

            effects.Add(new NullCoalescingOperatorSer
            {
                Location = node.Syntax.GetSerLoc(),
                Left = access.Read(),
                Right = assign,
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type)
            });
            return Sequence(effects, node);
        }

        public override AstBase VisitObjectCreationExpression(BoundObjectCreationExpression node, SerializationContext arg)
        {
            var location = node.Syntax.Location.GetSerLoc();
            var type = arg.SymbolSerializer.GetTypeSpecId(node.Type);
            var method = node.Constructor.IsDefaultValueTypeConstructor()
                ? 0
                : arg.SymbolSerializer.GetMethodSpecId(node.Constructor);

            var argumentOrdering = ReorderedOrNull(node.ArgsToParamsOpt);
            if (node.InitializerExpressionOpt == null)
            {
                return new NewExpression
                {
                    Location = location,
                    Type = type,
                    Method = method,
                    Arguments = ToArgs(node.Constructor, node.Arguments, arg, argumentOrdering),
                    ArgumentOrderOpt = argumentOrdering
                };
            }

            // With an initializer there is no ArgumentOrderOpt: arguments named out of order are
            // passed in parameter order, after temps for those C# must evaluate first (#229).
            var effects = new List<ExpressionSer>();
            List<MethodCallArg> arguments;
            if (argumentOrdering == null)
            { arguments = ToArgs(node.Constructor, node.Arguments, arg); }
            else
            {
                var readers = WrittenOrder(node.Constructor, node.Arguments, argumentOrdering, effects, false, arg);
                arguments = ToArgs(
                    node.Constructor,
                    node.Arguments,
                    arg,
                    argument => readers[node.Arguments.IndexOf(argument)](),
                    argumentOrdering,
                    true);
            }

            if (node.InitializerExpressionOpt is BoundObjectInitializerExpression)
            {
                return AfterEffects(effects, node, new NewInitializerExpression
                {
                    Location = location,
                    Type = type,
                    Method = method,
                    Arguments = arguments,
                    Initializers = ((BoundObjectInitializerExpression)node.InitializerExpressionOpt)
                        .Initializers
                        .Select(_ =>
                        {
                            if (_.Kind == BoundKind.AssignmentOperator)
                            {
                                var assignOp = (BoundAssignmentOperator)_;
                                var initializerMember = (BoundObjectInitializerMember)assignOp.Left;
                                var rv = new ObjectInitilaizer()
                                {
                                    Location = _.Syntax.Location.GetSerLoc(),
                                    Value = (ExpressionSer)Visit(assignOp.Right, arg)
                                };

                                if (initializerMember.MemberSymbol.Kind == SymbolKind.Field)
                                {
                                    rv.Field = arg.SymbolSerializer.GetFieldSpecId(
                                        (FieldSymbol)initializerMember.MemberSymbol);
                                }
                                else
                                {
                                    var propertySymbol = (PropertySymbol)initializerMember.MemberSymbol;
                                    rv.Property = arg.SymbolSerializer.GetPropertySpecId(propertySymbol);
                                    rv.Setter = arg.SymbolSerializer.GetMethodSpecId(propertySymbol.SetMethod);
                                    rv.Getter = propertySymbol.GetMethod != null
                                        ? arg.SymbolSerializer.GetMethodSpecId(propertySymbol.GetMethod)
                                        : 0;

                                    rv.PropertyArgs = InitializerIndexArgs(
                                        propertySymbol.GetMethod,
                                        initializerMember,
                                        HasEffects(assignOp.Right),
                                        arg);
                                }

                                return rv;
                            }
                            else
                            {
                                return null;
                            }
                        })
                        .ToList()
                });
            }
            else
            {
                return AfterEffects(effects, node, new NewCollectionInitializerExpression
                {
                    Location = location,
                    Type = type,
                    Method = method,
                    Arguments = arguments,
                    ItemInitializers = ((BoundCollectionInitializerExpression)node.InitializerExpressionOpt)
                        .Initializers
                        .Select(item =>
                        {
                            if (item.Kind == BoundKind.CollectionElementInitializer)
                            {
                                var elementInitializer = (BoundCollectionElementInitializer)item;
                                return new MethodCallExpression
                                {
                                    Method = arg.SymbolSerializer.GetMethodSpecId(elementInitializer.AddMethod),
                                    Arguments = ToArgs(elementInitializer.AddMethod, elementInitializer.Arguments, arg),
                                    Location = node.Syntax.Location.GetSerLoc(),
                                    Instance = null
                                };
                            }
                            else
                            {
                                throw new NotSupportedException();
                            }
                        })
                        .ToList()
                });
            }
        }

        /// <summary>
        /// The index arguments of <c>[col: c(), row: r()] = v</c> in an object initializer, in
        /// parameter order. Named out of order, they go into temps in written order inside the
        /// first argument, so they run after the constructor and before <c>v</c>, as in C#
        /// (#229).
        /// </summary>
        private List<MethodCallArg> InitializerIndexArgs(
            MethodSymbol getMethod,
            BoundObjectInitializerMember member,
            bool valueEffects,
            SerializationContext arg)
        {
            var order = ReorderedOrNull(member.ArgsToParamsOpt);
            if (order == null || member.Arguments.All(IsPlainArgument))
            {
                return ToArgs(
                    getMethod,
                    member.Arguments,
                    arg,
                    argument => (ExpressionSer)Visit(argument, arg),
                    order,
                    true);
            }

            var effects = new List<ExpressionSer>();
            var readers = WrittenOrder(getMethod, member.Arguments, order, effects, valueEffects, arg);
            var args = ToArgs(
                getMethod,
                member.Arguments,
                arg,
                argument => readers[member.Arguments.IndexOf(argument)](),
                order,
                true);
            effects.Add(args[0].Value);
            args[0].Value = Sequence(effects, member);
            return args;
        }

        /// <summary>
        /// <paramref name="expression"/>, after <paramref name="effects"/> when there are any.
        /// </summary>
        private static ExpressionSer AfterEffects(List<ExpressionSer> effects, BoundNode node, ExpressionSer expression)
        {
            effects.Add(expression);
            return Sequence(effects, node);
        }

        public override AstBase VisitObjectInitializerExpression(BoundObjectInitializerExpression node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitObjectInitializerMember(BoundObjectInitializerMember node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitOutDeconstructVarPendingInference(OutDeconstructVarPendingInference node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitOutVariablePendingInference(OutVariablePendingInference node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitParameter(BoundParameter node, SerializationContext arg)
        {
            var attrs = ParameterAttributes.None;
            var paramSymbol = node.ParameterSymbol;
            if ((paramSymbol.RefKind & RefKind.Ref) != 0)
            { attrs |= ParameterAttributes.Out | ParameterAttributes.In; }
            if ((paramSymbol.RefKind & RefKind.Out) != 0)
            { attrs |= ParameterAttributes.Out; }

            return
                new ParameterReferenceExpression
                {
                    Location = node.Syntax.Location.GetSerLoc(),
                    Parameter = new ParameterSer
                    {
                        Name = node.ParameterSymbol.MetadataName,
                        BlockId = 0,
                        Type = arg.SymbolSerializer.GetTypeSpecId(node.ParameterSymbol.Type),
                        Modifier = (int)attrs
                    }
                };
        }

        public override AstBase VisitParameterEqualsValue(BoundParameterEqualsValue node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitPassByCopy(BoundPassByCopy node, SerializationContext arg) => throw new NotImplementedException();

        /*
        public override AstBase VisitPatternSwitchLabel(BoundPatternSwitchLabel node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitPatternSwitchSection(BoundPatternSwitchSection node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitPatternSwitchStatement(BoundPatternSwitchStatement node, SerializationContext arg) => throw new NotImplementedException();
        */

        public override AstBase VisitPointerElementAccess(BoundPointerElementAccess node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitPointerIndirectionOperator(BoundPointerIndirectionOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitPreviousSubmissionReference(BoundPreviousSubmissionReference node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitPropertyAccess(BoundPropertyAccess node, SerializationContext arg)
            => node.PropertySymbol.IsExtensionBlockMember()
            ? ToExtensionCall(
                node.PropertySymbol.GetMethod,
                node.ReceiverOpt,
                Array.Empty<BoundExpression>(),
                null,
                node.Syntax,
                arg)
            : new PropertyExpression
            {
                Property = arg.SymbolSerializer.GetPropertySpecId(node.PropertySymbol),
                Instance = !node.PropertySymbol.IsStatic ? (ExpressionSer)Visit(node.ReceiverOpt, arg) : null,
                IsNotVirtual = node.SuppressVirtualCalls,
                Location = node.Syntax.Location.GetSerLoc()
            };

        public override AstBase VisitPropertyEqualsValue(BoundPropertyEqualsValue node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitPropertyGroup(BoundPropertyGroup node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitPseudoVariable(BoundPseudoVariable node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitQueryClause(BoundQueryClause node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitRangeVariable(BoundRangeVariable node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitRefTypeOperator(BoundRefTypeOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitRefValueOperator(BoundRefValueOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitReturnStatement(BoundReturnStatement node, SerializationContext arg)
            => new ReturnStatement
            {
                Location = node.Syntax.Location.GetSerLoc(),
                Expression = node.ExpressionOpt != null
                    ? (ExpressionSer)Visit(node.ExpressionOpt, arg)
                    : null
            };

        public override AstBase VisitScope(BoundScope node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitSequence(BoundSequence node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitSequencePoint(BoundSequencePoint node, SerializationContext arg)
            => node.StatementOpt == null
                ? null
                : Visit(node.StatementOpt, arg);

        public override AstBase VisitSequencePointExpression(BoundSequencePointExpression node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitSequencePointWithSpan(BoundSequencePointWithSpan node, SerializationContext arg)
            => node.StatementOpt == null
                ? null
                : Visit(node.StatementOpt, arg);

        public override AstBase VisitSizeOfOperator(BoundSizeOfOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitSourceDocumentIndex(BoundSourceDocumentIndex node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitStackAllocArrayCreation(BoundStackAllocArrayCreation node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitStateMachineScope(BoundStateMachineScope node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitStatementList(BoundStatementList node, SerializationContext arg)
            => new StatementListSer
            {
                Statements = node
                    .Statements
                    .Select(_ => VisitToStatement(_, arg))
                    .Where(_ => _ != null)
                    .ToList()
            };

        public override AstBase VisitStringInsert(BoundStringInsert node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitConvertedSwitchExpression(BoundConvertedSwitchExpression node, SerializationContext arg)
        {
            var arms = new List<Pattern>();
            var exprs = new List<ExpressionSer>();

            foreach (var switchArm in node.SwitchArms)
            {
                arms.Add(GetGuardedPattern(switchArm.Pattern, switchArm.WhenClause, arg));
                exprs.Add(Visit(switchArm.Value, arg) as ExpressionSer);
            }

            // Roslyn throws when no arm matches; without this arm Stage 2 ends the chain in null.
            // A missing constructor is reported by Roslyn itself (CS0656).
            if (node.DefaultLabel != null
                && arg.Compilation.GetWellKnownTypeMember(WellKnownMember.System_InvalidOperationException__ctor) is MethodSymbol ctor)
            {
                var thrown = new BoundObjectCreationExpression(node.Syntax, ctor);
                arms.Add(new DiscardPattern());
                exprs.Add((ExpressionSer)Visit(new BoundThrowExpression(node.Syntax, thrown, null), arg));
            }

            return new SwitchExpression
            {
                SwitchExpr = Visit(node.Expression, arg) as ExpressionSer,
                Patterns = arms,
                Expressions = exprs,
                Type = arg.SymbolSerializer.GetTypeSpecId(node.Type),
            };
        }

        /// <summary>
        /// The pattern of a switch arm or label together with its `when` clause.
        /// </summary>
        private Pattern GetGuardedPattern(BoundPattern boundPattern, BoundExpression whenClause, SerializationContext arg)
        {
            Pattern pattern = boundPattern switch
            {
                // BoundRelationalPattern is a subclass of BoundConstantPattern; it must match first.
                // Delegate to VisitRelationalPattern to avoid duplicating its Location wiring.
                BoundRelationalPattern relPattern => (Pattern)Visit(relPattern, arg),

                BoundConstantPattern constPattern =>
                    new ConstantPattern
                    {
                        ConstantExpression = KeepEnumType(constPattern, GetConstLiteral(constPattern.ConstantValue) as ExpressionSer, arg),
                        RejectsNull = true
                    },

                BoundDeclarationPattern declarationPattern =>
                    new DeclarationPattern
                    {
                        LocalVariableOpt = declarationPattern.VariableAccess is BoundLocal local
                            ? ((LocalVariableRefExpression)VisitLocal(local, arg)).LocalVariable
                            : null,

                        DeclaredType = arg.SymbolSerializer.GetTypeSpecId(declarationPattern.DeclaredType.Type),

                        RejectsNull = RejectsNull(declarationPattern),
                    },

                BoundDiscardPattern _ => new DiscardPattern { },

                // C# 9-11 patterns dispatch through their per-pattern visitors.
                _ => (Pattern)Visit(boundPattern, arg)
            };

            var when = whenClause != null ? (ExpressionSer)Visit(whenClause, arg) : null;
            if (pattern is DeclarationPattern declaration)
            {
                declaration.When = when;
                return WrapVar(boundPattern, pattern);
            }

            if (when == null)
            {
                return pattern;
            }

            // Any other `P when g` is written as `P and var _ when g`: a guard field on every
            // pattern would change the layout and break DLLs of older compilers.
            return new BinaryPattern
            {
                Left = pattern,
                Right = new DeclarationPattern
                {
                    DeclaredType = arg.SymbolSerializer.GetTypeSpecId(
                        arg.Compilation.GetSpecialType(SpecialType.System_Object)),
                    When = when,
                },
            };
        }

        public override AstBase VisitSwitchLabel(BoundSwitchLabel node, SerializationContext arg)
        {
            throw new NotImplementedException();
            // => node.WhenClause != null
            //     ? (ExpressionSer)Visit(node.WhenClause, arg)
            //     : (ExpressionSer)GetConstLiteral(node.ConstantValueOpt);
        }

        public override AstBase VisitSwitchSection(BoundSwitchSection node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitSwitchStatement(BoundSwitchStatement node, SerializationContext arg)
        {
            return WrapInBlock(node, (id, _) =>
            {
                bool isElseIfStatement = false;
                var switchSections = new List<SwitchSectionSer>();
                foreach (var section in node.SwitchSections)
                {
                    switchSections.Add(this.WrapInBlock(section, (id, _) =>
                    {
                        var caseLabels = new List<Pattern>();
                        foreach (var label in section.SwitchLabels)
                        {
                            // Also check BoundSwitchLabel visitor.
                            var pattern = GetGuardedPattern(label.Pattern, label.WhenClause, arg);

                            // A bare discard is `default:`, so `case var _:` is written as `_ and _`.
                            caseLabels.Add(
                                pattern is DiscardPattern && label.Syntax.IsKind(SyntaxKind.CasePatternSwitchLabel)
                                    ? new BinaryPattern { Left = new DiscardPattern(), Right = pattern }
                                    : pattern);
                        }

                        StatementSer blockSer = null;
                        if (section.Statements != null)
                        {
                            if (section.Statements.Length > 1)
                            {
                                blockSer = new BlockSer
                                {
                                    Statements = section.Statements == null
                                                ? null
                                                : section
                                                .Statements
                                                .Select(_ => VisitToStatement(_, arg))
                                                .Where(_ => _ != null)
                                                .ToList()
                                };
                            }
                            else
                            { blockSer = VisitToStatement(section.Statements[0], arg); }
                        }

                        return new SwitchSectionSer
                        {
                            Labels = caseLabels,
                            Block = blockSer,
                            BlockId = id,
                        };
                    }));
                }

                return new SwitchStatement
                {
                    IsIfElseStatement = isElseIfStatement,
                    Blocks = switchSections,
                    SwitchExpression = (ExpressionSer)Visit(node.Expression, arg),
                    BlockId = id,
                };
            });
        }

        public override AstBase VisitThisReference(BoundThisReference node, SerializationContext arg)
            => new ThisExpression { Location = node.Syntax.Location.GetSerLoc() };

        public override AstBase VisitThrowExpression(BoundThrowExpression node, SerializationContext arg)
            => new ThrowExpression
            {
                Location = node.Syntax.Location.GetSerLoc(),
                Expression = (ExpressionSer)Visit(node.Expression, arg)
            };

        public override AstBase VisitThrowStatement(BoundThrowStatement node, SerializationContext arg)
            => new ThrowStatement
            {
                Location = node.Syntax.Location.GetSerLoc(),
                // Null for `throw;`, which throws again what the catch around it caught (O3).
                Expression = node.ExpressionOpt == null
                    ? null
                    : (ExpressionSer)Visit(node.ExpressionOpt, arg)
            };

        public override AstBase VisitTryStatement(BoundTryStatement node, SerializationContext arg)
        {
            var tryCatchBlock = node.CatchBlocks.Length > 0
                ? new TryCatchBlock
                {
                    TryBlock = (StatementSer)Visit(node.TryBlock, arg),
                    CatchBlocks = node.CatchBlocks
                    .Select(_ => (CatchBlock)Visit(_, arg))
                    .ToList()
                }
                : null;

            if (node.FinallyBlockOpt != null)
            {
                return new TryFinallyBlockSer
                {
                    TryBlock = tryCatchBlock ?? (StatementSer)Visit(node.TryBlock, arg),
                    FinallyBlock = VisitToStatement(node.FinallyBlockOpt, arg)
                };
            }

            return tryCatchBlock;
        }

        public override AstBase VisitTupleBinaryOperator(BoundTupleBinaryOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitTupleLiteral(BoundTupleLiteral node, SerializationContext arg)
            => new TupleLiteral
            {
                Location = node.Syntax.Location.GetSerLoc(),
                TupleType = arg.SymbolSerializer.GetTypeSpecId(node.Type),
                TupleArgs = node.Arguments
                    .Select(tupleArg => (ExpressionSer)this.Visit(tupleArg, arg))
                    .ToList(),
            };

        public override AstBase VisitTupleOperandPlaceholder(BoundTupleOperandPlaceholder node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitTypeExpression(BoundTypeExpression node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitTypeOfOperator(BoundTypeOfOperator node, SerializationContext arg)
            => new TypeOfExpression
            {
                Location = node.Syntax.Location.GetSerLoc(),
                Type = arg.SymbolSerializer.GetTypeSpecId((TypeSymbol)node.SourceType.ExpressionSymbol)
            };

        public override AstBase VisitTypeOrInstanceInitializers(BoundTypeOrInstanceInitializers node, SerializationContext arg)
            => VisitStatementList(node, arg);

        public override AstBase VisitTypeOrValueExpression(BoundTypeOrValueExpression node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitUnaryOperator(BoundUnaryOperator node, SerializationContext arg)
            => ConvertUnaryOperator(
                node.Operand,
                node.MethodOpt,
                node.OperatorKind,
                arg);

        private AstBase ConvertUnaryOperator(
            BoundExpression node,
            MethodSymbol methodOpt,
            UnaryOperatorKind op,
            SerializationContext arg,
            ExpressionSer operandOpt = null)
        {
            var isLifted = IsLifted(op);
            _ = IsChecked(op);
            var typeMask = op & UnaryOperatorKind.TypeMask;
            var nscriptOp = GetNScriptOperator(op);
            if (typeMask == UnaryOperatorKind.UserDefined)
            {
                return new UserDefinedBinaryOrUnaryOpExpression
                {
                    Method = arg.SymbolSerializer.GetMethodSpecId(methodOpt),
                    IsLifted = isLifted,
                    Operator = (int)nscriptOp,
                    Location = node.Syntax.Location.GetSerLoc(),
                    Arguments = ToArgs(
                        methodOpt,
                        new BoundExpression[] { node },
                        arg)
                };
            }

            if (typeMask <= UnaryOperatorKind.Bool
                || typeMask == UnaryOperatorKind.Enum)
            {
                return new UnaryExpression
                {
                    IsLifted = isLifted,
                    Expression = operandOpt ?? (ExpressionSer)Visit(node, arg),
                    Operator = (int)nscriptOp,
                    Location = node.Syntax.Location.GetSerLoc()
                };
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        public override AstBase VisitUnboundLambda(UnboundLambda node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitUserDefinedConditionalLogicalOperator(BoundUserDefinedConditionalLogicalOperator node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitUsingStatement(BoundUsingStatement node, SerializationContext arg) => throw new NotImplementedException();

        public override AstBase VisitWhileStatement(BoundWhileStatement node, SerializationContext arg)
            => node.Locals.IsEmpty
                ? new WhileStatement
                {
                    Loop = VisitToStatement(node.Body, arg),
                    Condition = (ExpressionSer)Visit(node.Condition, arg)
                }
                // A variable the condition declares is new for each run (N20): written as
                // `for (; condition;)` whose block is the statement's.
                : WrapInBlock(
                    node,
                    (id, _) => new ForStatement
                    {
                        BlockId = id,
                        RunScoped = true,
                        Condition = (ExpressionSer)Visit(node.Condition, arg),
                        Loop = VisitToStatement(node.Body, arg)
                    });

        /*
        public override AstBase VisitWildcardPattern(BoundWildcardPattern node, SerializationContext arg) => throw new NotImplementedException();
        */

        public override AstBase VisitWithExpression(BoundWithExpression node, SerializationContext arg)
        {
            var location = node.Syntax.GetSerLoc();
            var receiver = (ExpressionSer)Visit(node.Receiver, arg);
            var cloneMethod = node.CloneMethod != null
                ? arg.SymbolSerializer.GetMethodSpecId(node.CloneMethod)
                : 0;
            var type = arg.SymbolSerializer.GetTypeSpecId(node.Type);

            var initializers = node.InitializerExpression
                .Initializers
                .Select(_ =>
                {
                    if (_.Kind != BoundKind.AssignmentOperator)
                    { return null; }

                    var assignOp = (BoundAssignmentOperator)_;
                    var initializerMember = (BoundObjectInitializerMember)assignOp.Left;
                    var rv = new ObjectInitilaizer
                    {
                        Location = _.Syntax.Location.GetSerLoc(),
                        Value = (ExpressionSer)Visit(assignOp.Right, arg)
                    };

                    if (initializerMember.MemberSymbol.Kind == SymbolKind.Field)
                    {
                        rv.Field = arg.SymbolSerializer.GetFieldSpecId(
                            (FieldSymbol)initializerMember.MemberSymbol);
                    }
                    else
                    {
                        var propertySymbol = (PropertySymbol)initializerMember.MemberSymbol;
                        rv.Property = arg.SymbolSerializer.GetPropertySpecId(propertySymbol);
                        rv.Setter = arg.SymbolSerializer.GetMethodSpecId(propertySymbol.SetMethod);
                        rv.Getter = propertySymbol.GetMethod != null
                            ? arg.SymbolSerializer.GetMethodSpecId(propertySymbol.GetMethod)
                            : 0;

                        rv.PropertyArgs = ToArgs(
                            propertySymbol.GetMethod,
                            initializerMember.Arguments,
                            arg,
                            argument => (ExpressionSer)Visit(argument, arg),
                            ReorderedOrNull(initializerMember.ArgsToParamsOpt),
                            true);
                    }

                    return rv;
                })
                .ToList();

            return new WithExpressionSer
            {
                Location = location,
                Receiver = receiver,
                CloneMethod = cloneMethod,
                Type = type,
                Initializers = initializers
            };
        }

        public override AstBase VisitYieldBreakStatement(BoundYieldBreakStatement node, SerializationContext arg)
            => new YieldBreakStatement { Location = node.Syntax.GetSerLoc() };

        public override AstBase VisitYieldReturnStatement(BoundYieldReturnStatement node, SerializationContext arg)
            => new YieldStatement
            {
                Location = node.Syntax.GetSerLoc(),
                Expression = (ExpressionSer)Visit(node.Expression, arg)
            };

        public static AstBase GetConstLiteral(ConstantValue constValue)
        {
            switch (constValue.Discriminator)
            {
                case ConstantValueTypeDiscriminator.Null:
                    return new NullExpression();

                case ConstantValueTypeDiscriminator.Bad:
                    throw new NotImplementedException();
                case ConstantValueTypeDiscriminator.SByte:
                    return new SByteLiteralExpression
                    { Value = constValue.SByteValue };

                case ConstantValueTypeDiscriminator.Byte:
                    return new ByteLiteralExpression
                    { Value = constValue.ByteValue };

                case ConstantValueTypeDiscriminator.Int16:
                    return new ShortLiteralExpression
                    { Value = constValue.Int16Value };

                case ConstantValueTypeDiscriminator.UInt16:
                    return new UShortLiteralExpression
                    { Value = constValue.UInt16Value };

                case ConstantValueTypeDiscriminator.Int32:
                    return new IntLiteralExpression
                    { Value = constValue.Int32Value };

                case ConstantValueTypeDiscriminator.UInt32:
                    return new UIntLiteralExpression
                    { Value = constValue.UInt32Value };

                case ConstantValueTypeDiscriminator.Int64:
                    return new LongLiteralExpression
                    { Value = constValue.Int64Value };

                case ConstantValueTypeDiscriminator.UInt64:
                    return new ULongLiteralExpression
                    { Value = constValue.UInt64Value };

                case ConstantValueTypeDiscriminator.Char:
                    return new CharLiteralExpression
                    { Value = constValue.CharValue };

                case ConstantValueTypeDiscriminator.Boolean:
                    return new BoolLiteralExpression
                    { Value = constValue.BooleanValue };

                case ConstantValueTypeDiscriminator.Single:
                    return new FloatLiteralExpression
                    { Value = constValue.SingleValue };

                case ConstantValueTypeDiscriminator.Double:
                    return new DoubleLiteralExpression
                    { Value = constValue.DoubleValue };

                case ConstantValueTypeDiscriminator.String:
                    return StringLiteralExpression.Create(constValue.StringValue);

                case ConstantValueTypeDiscriminator.Decimal:
                    return new DecimalLiteralExpression
                    { Value = constValue.DecimalValue };

                case ConstantValueTypeDiscriminator.DateTime:
                default:
                    throw new NotImplementedException();
            }
        }

        public static AstBase GetConstantValue(object constValue)
        {
            if (constValue == null)
            { return new NullExpression { }; }

            switch (constValue)
            {
                case bool i:
                    return new BoolLiteralExpression
                    { Value = i };

                case byte i:
                    return new ByteLiteralExpression
                    { Value = i };

                case sbyte i:
                    return new SByteLiteralExpression
                    { Value = i };

                case char i:
                    return new CharLiteralExpression
                    { Value = i };

                case short i:
                    return new ShortLiteralExpression
                    { Value = i };

                case ushort i:
                    return new UShortLiteralExpression
                    { Value = i };

                case int i:
                    return new IntLiteralExpression
                    { Value = i };

                case uint i:
                    return new UIntLiteralExpression
                    { Value = i };

                case long i:
                    return new LongLiteralExpression
                    { Value = i };

                case ulong i:
                    return new ULongLiteralExpression
                    { Value = i };

                case float i:
                    return new FloatLiteralExpression
                    { Value = i };

                case double i:
                    return new DoubleLiteralExpression
                    { Value = i };

                case string i:
                    return StringLiteralExpression.Create(i);

                default:
                    throw new NotImplementedException();
            }
        }

        /// <summary>
        /// C# 14 extension members bind to a member of the hidden extension
        /// grouping type. Roslyn lowers them to the static implementation
        /// method on the enclosing static class, so serialize against that.
        /// </summary>
        internal static MethodSymbol ToExtensionImplementation(MethodSymbol method)
        {
            if (!method.IsExtensionBlockMember())
            { return method; }

            var implementation = method.OriginalDefinition.TryGetCorrespondingExtensionImplementationMethod()
                ?? throw new NotSupportedException(
                    $"No implementation method for extension member '{method.ToDisplayString()}'.");

            return implementation
                .AsMember(method.ContainingSymbol.ContainingType)
                .ConstructIfGeneric(
                    method.ContainingType.TypeArgumentsWithAnnotationsNoUseSiteDiagnostics
                        .Concat(method.TypeArgumentsWithAnnotations));
        }

        /// <summary>
        /// Instance extension members take the receiver as the implementation
        /// method's first parameter.
        /// </summary>
        private MethodCallExpression ToExtensionCall(
            MethodSymbol method,
            BoundExpression receiverOpt,
            IList<BoundExpression> arguments,
            List<int> argumentOrdering,
            SyntaxNode syntax,
            SerializationContext arg)
        {
            var implementation = ToExtensionImplementation(method);
            if (!method.IsStatic)
            {
                arguments = new[] { receiverOpt }.Concat(arguments).ToList();
                argumentOrdering = argumentOrdering == null
                    ? null
                    : new[] { 0 }.Concat(argumentOrdering.Select(i => i + 1)).ToList();
            }

            return new MethodCallExpression
            {
                Method = arg.SymbolSerializer.GetMethodSpecId(implementation),
                Arguments = ToArgs(implementation, arguments, arg, argumentOrdering),
                Location = syntax.Location.GetSerLoc(),
                Instance = null,
                ArgumentOrderOpt = argumentOrdering
            };
        }

        public List<MethodCallArg> ToArgs(
            MethodSymbol method,
            IList<BoundExpression> nodes,
            SerializationContext arg)
            => ToArgs(method, nodes, arg, node => (ExpressionSer)Visit(node, arg));

        /// <summary>
        /// Arguments of a call whose named arguments may be out of order
        /// (<paramref name="argsToParamsOpt"/>). They stay in written order: Stage 2 reorders
        /// them with the call's ArgumentOrderOpt.
        /// </summary>
        private List<MethodCallArg> ToArgs(
            MethodSymbol method,
            IList<BoundExpression> nodes,
            SerializationContext arg,
            IList<int> argsToParamsOpt)
            => ToArgs(method, nodes, arg, node => (ExpressionSer)Visit(node, arg), argsToParamsOpt, false);

        /// <summary>
        /// Named arguments out of order: argument <c>i</c> is for parameter
        /// <c>argsToParams[i]</c> and takes that parameter's ref kind. In written order for
        /// Stage 2 to reorder, or, when <paramref name="parameterOrder"/>, in parameter order
        /// for an indexer or a constructor with an initializer, which have no ArgumentOrderOpt
        /// (#229). The caller keeps C# evaluation order (written order) with temps.
        /// </summary>
        private List<MethodCallArg> ToArgs(
            MethodSymbol method,
            IList<BoundExpression> nodes,
            SerializationContext arg,
            Func<BoundExpression, ExpressionSer> visit,
            IList<int> argsToParamsOpt,
            bool parameterOrder)
        {
            // An expanded params array maps several arguments to one parameter: not handled here.
            if (argsToParamsOpt == null || nodes.Count != method.Parameters.Length)
            { return ToArgs(method, nodes, arg, visit); }

            var args = nodes
                .Select((node, i) =>
                {
                    var parameter = method.Parameters[argsToParamsOpt[i]];
                    var value = visit(node);
                    if (parameter.IsParams && node.Type is { } type && !type.Equals(parameter.Type))
                    {
                        value = new ArrayCreationExpression
                        {
                            ArrayType = arg.SymbolSerializer.GetTypeSpecId(parameter.Type),
                            ElementType = arg.SymbolSerializer.GetTypeSpecId(
                                ((ArrayTypeSymbol)parameter.Type).ElementType),
                            Initializers = new List<ExpressionSer> { value }
                        };
                    }

                    return new MethodCallArg
                    {
                        IsByRef = parameter.RefKind == RefKind.Ref
                            || parameter.RefKind == RefKind.Out
                            || parameter.RefKind == RefKind.RefReadOnly,
                        Value = value
                    };
                })
                .ToList();

            return parameterOrder
                ? args.Select((value, i) => (value, i)).OrderBy(_ => argsToParamsOpt[_.i]).Select(_ => _.value).ToList()
                : args;
        }

        /// <summary>
        /// The parameter of each argument when named arguments are out of order, else null.
        /// </summary>
        private static List<int> ReorderedOrNull(System.Collections.Immutable.ImmutableArray<int> argsToParamsOpt)
            => !argsToParamsOpt.IsDefaultOrEmpty && IsJumbled(argsToParamsOpt)
                ? argsToParamsOpt.ToList()
                : null;

        /// <summary>
        /// Converts the arguments with <paramref name="visit"/>, so a caller that put them in
        /// temps reads the temps.
        /// </summary>
        private List<MethodCallArg> ToArgs(
            MethodSymbol method,
            IList<BoundExpression> nodes,
            SerializationContext arg,
            Func<BoundExpression, ExpressionSer> visit) => Enumerable
                .Range(0, method.Parameters.Length)
                .Select(paramIdx =>
                {
                    var parameter = method.Parameters[paramIdx];

                    if (parameter.IsParams)
                    {
                        if (nodes.Count <= paramIdx)
                        {
                            return new MethodCallArg
                            {
                                Value = new ArrayCreationExpression
                                {
                                    ArrayType = arg.SymbolSerializer.GetTypeSpecId(parameter.Type),
                                    ElementType = arg.SymbolSerializer.GetTypeSpecId(
                                        ((ArrayTypeSymbol)parameter.Type).ElementType),
                                    Initializers = null,
                                    Arguments = new List<ExpressionSer>()
                                        { new IntLiteralExpression { Value = 0 } }
                                }
                            };
                        }
                        else if (nodes.Count == paramIdx + 1
                            && nodes[nodes.Count - 1].Type.Equals(parameter.Type))
                        {
                            return new MethodCallArg
                            {
                                IsByRef = parameter.RefKind == RefKind.Ref
                                    || parameter.RefKind == RefKind.Out
                                    || parameter.RefKind == RefKind.RefReadOnly,
                                Value = visit(nodes[paramIdx])
                            };
                        }

                        return new MethodCallArg
                        {
                            Value = new ArrayCreationExpression
                            {
                                ArrayType = arg.SymbolSerializer.GetTypeSpecId(parameter.Type),
                                ElementType = arg.SymbolSerializer.GetTypeSpecId(
                                    ((ArrayTypeSymbol)parameter.Type).ElementType),
                                Initializers = nodes.Skip(paramIdx)
                                    .Select(visit)
                                    .ToList()
                            }
                        };
                    }
                    else if (nodes.Count > paramIdx)
                    {
                        return new MethodCallArg
                        {
                            IsByRef = parameter.RefKind == RefKind.Ref
                                || parameter.RefKind == RefKind.Out
                                || parameter.RefKind == RefKind.RefReadOnly,
                            Value = visit(nodes[paramIdx])
                        };
                    }
                    else
                    {
                        return new MethodCallArg
                        {
                            Value = (ExpressionSer)GetConstantValue(parameter.ExplicitDefaultValue)
                        };
                    }
                })
                .ToList();

        private static UnaryOperatorKind OperatorToTypeKind(UnaryOperatorKind op)
            => op & UnaryOperatorKind.TypeMask;

        private static bool IsLifted(UnaryOperatorKind op)
            => (op & UnaryOperatorKind.Lifted) != 0;

        public static bool IsChecked(UnaryOperatorKind op)
            => (op & UnaryOperatorKind.Checked) != 0;

        private static BinaryOperatorKind OperatorToTypeKind(BinaryOperatorKind op)
            => op & BinaryOperatorKind.TypeMask;

        private static bool IsLifted(BinaryOperatorKind op)
            => (op & BinaryOperatorKind.Lifted) != 0;

        public static bool IsChecked(BinaryOperatorKind op)
            => (op & BinaryOperatorKind.Checked) != 0;

        public static bool IsLogical(BinaryOperatorKind op)
            => (op & BinaryOperatorKind.Logical) != 0;

        public static CLR.AST.UnaryOperator GetNScriptOperator(UnaryOperatorKind op)
        {
            switch (op & UnaryOperatorKind.OpMask)
            {
                case UnaryOperatorKind.PostfixIncrement:
                    return CLR.AST.UnaryOperator.PostIncrement;

                case UnaryOperatorKind.PostfixDecrement:
                    return CLR.AST.UnaryOperator.PostDecrement;

                case UnaryOperatorKind.PrefixIncrement:
                    return CLR.AST.UnaryOperator.PreIncrement;

                case UnaryOperatorKind.PrefixDecrement:
                    return CLR.AST.UnaryOperator.PreDecrement;

                case UnaryOperatorKind.UnaryPlus:
                    return CLR.AST.UnaryOperator.UnaryPlus;

                case UnaryOperatorKind.UnaryMinus:
                    return CLR.AST.UnaryOperator.UnaryMinus;

                case UnaryOperatorKind.LogicalNegation:
                    return CLR.AST.UnaryOperator.LogicalNot;

                case UnaryOperatorKind.BitwiseComplement:
                    return CLR.AST.UnaryOperator.BitwiseNot;

                case UnaryOperatorKind.True:
                case UnaryOperatorKind.False:
                default:
                    return 0;
            }
        }

        public static CLR.AST.BinaryOperator GetNScriptOperator(BinaryOperatorKind op)
        {
            switch (op & (BinaryOperatorKind.OpMask | BinaryOperatorKind.Logical))
            {
                case BinaryOperatorKind.Multiplication:
                    return CLR.AST.BinaryOperator.Mul;

                case BinaryOperatorKind.Addition:
                    return CLR.AST.BinaryOperator.Plus;

                case BinaryOperatorKind.Subtraction:
                    return CLR.AST.BinaryOperator.Minus;

                case BinaryOperatorKind.Division:
                    return CLR.AST.BinaryOperator.Div;

                case BinaryOperatorKind.Remainder:
                    return CLR.AST.BinaryOperator.Mod;

                case BinaryOperatorKind.LeftShift:
                    return CLR.AST.BinaryOperator.LeftShift;

                case BinaryOperatorKind.RightShift:
                    return CLR.AST.BinaryOperator.RightShift;

                case BinaryOperatorKind.Equal:
                    return CLR.AST.BinaryOperator.Equals;

                case BinaryOperatorKind.NotEqual:
                    return CLR.AST.BinaryOperator.NotEquals;

                case BinaryOperatorKind.GreaterThan:
                    return CLR.AST.BinaryOperator.GreaterThan;

                case BinaryOperatorKind.LessThan:
                    return CLR.AST.BinaryOperator.LessThan;

                case BinaryOperatorKind.GreaterThanOrEqual:
                    return CLR.AST.BinaryOperator.GreaterThanOrEqual;

                case BinaryOperatorKind.LessThanOrEqual:
                    return CLR.AST.BinaryOperator.LessThanOrEqual;

                case BinaryOperatorKind.And:
                    return CLR.AST.BinaryOperator.BitwiseAnd;

                case BinaryOperatorKind.Or:
                    return CLR.AST.BinaryOperator.BitwiseOr;

                case BinaryOperatorKind.Xor:
                    return CLR.AST.BinaryOperator.BitwiseXor;

                case BinaryOperatorKind.LogicalAnd:
                    return CLR.AST.BinaryOperator.LogicalAnd;

                case BinaryOperatorKind.LogicalOr:
                    return CLR.AST.BinaryOperator.LogicalOr;

                default:
                    return 0;
            }
        }

        private T WrapInBlock<T>(BoundNode node, Func<int, List<string>, T> func) where T : StatementSer
        {
            _ = scopeBlockStack.AddFirst((++id, node, new List<string>()));
            try
            { return func(id, scopeBlockStack.Last.Value.localFunctions); }
            finally
            { scopeBlockStack.RemoveFirst(); }
        }

        private StatementSer VisitToStatement(BoundNode node, SerializationContext arg)
        {
            var ser = Visit(node, arg);
            var expressionSer = ser as ExpressionSer;
            if (expressionSer != null)
            {
                return new StatementExpressionSer
                { Expression = expressionSer };
            }

            return (StatementSer)ser;
        }

        private BlockKind GetBlockKind(MethodSymbol symbol)
        {
            return (BlockKind)((symbol.IsAsync ? (int)BlockKind.Async : 0)
                | (symbol.IsIterator ? (int)BlockKind.Iterator : 0));
        }

        private static bool IsJumbled(IList<int> list)
        {
            for (int i = 1; i < list.Count; i++)
            {
                if (list[i - 1] > list[i])
                {
                    return true;
                }
            }

            return false;
        }

    }
}