using NScript.CLR;
using NScript.CLR.AST;
using NScript.Converter.TypeSystemConverter;
using System;

namespace NScript.Converter.ExpressionsConverter
{
    /// <summary>
    /// Lowers C# patterns to JavaScript boolean expressions over a scrutinee.
    ///
    /// Centralizes the pattern → JS conversion so that both <see cref="IsPatternConverter"/>
    /// and <see cref="SwitchExpressionConverter"/> share the same lowering rules.
    ///
    /// Today supports: ConstantPattern, DeclarationPattern, DiscardPattern,
    /// RelationalPattern (C# 9), BinaryPattern (and/or, C# 9), NegatedPattern (not, C# 9).
    /// Recursive, list, and slice patterns are not yet supported and surface a clear
    /// <see cref="NotImplementedException"/> with a docs link.
    /// </summary>
    internal static class PatternMatcher
    {
        /// <summary>
        /// Build a JS boolean expression that evaluates whether <paramref name="scrutinee"/>
        /// satisfies <paramref name="pattern"/>. The resulting expression may have side
        /// effects (assignments to declaration-pattern capture variables).
        /// With <paramref name="looseEquals"/> a constant is compared with `==`: null matches
        /// undefined and a number matches its box, as on a plain constant `case` label.
        /// </summary>
        public static JST.Expression LowerToCondition(
            IMethodScopeConverter converter,
            Pattern pattern,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType = null,
            bool looseEquals = false)
        {
            if (pattern is null)
            {
                throw new ArgumentNullException(nameof(pattern));
            }

            switch (pattern)
            {
                case ConstantPattern constantPattern:
                    return LowerConstant(converter, constantPattern, scrutinee, scrutineeStaticType, looseEquals);

                case DiscardPattern _:
                    return new JST.BooleanLiteralExpression(converter.Scope, true);

                case RelationalPattern relPattern:
                    var comparison = new JST.BinaryExpression(
                        relPattern.Location,
                        converter.Scope,
                        ToJsOperator(relPattern.Operator),
                        scrutinee,
                        ExpressionConverterBase.Convert(converter, relPattern.ConstantExpression));

                    // JS takes null for 0: `null < 5` is true.
                    return CanBeNull(converter, scrutineeStaticType)
                        ? new JST.BinaryExpression(
                            relPattern.Location,
                            converter.Scope,
                            JST.BinaryOperator.LogicalAnd,
                            new JST.BinaryExpression(
                                relPattern.Location,
                                converter.Scope,
                                JST.BinaryOperator.NotEquals,
                                scrutinee,
                                new JST.NullLiteralExpression(converter.Scope)),
                            comparison)
                        : comparison;

                case NegatedPattern negPattern:
                    return new JST.UnaryExpression(
                        negPattern.Location,
                        converter.Scope,
                        JST.UnaryOperator.LogicalNot,
                        LowerToCondition(converter, negPattern.Inner, scrutinee, scrutineeStaticType, looseEquals));

                case BinaryPattern { Disjunction: false, Right: DeclarationPattern guard } guarded
                    when guard.VariableOpt == null
                        && !guard.RejectsNull
                        && guard.WhenExpressionOpt != null
                        && converter.ClrKnownReferences.Object.IsSameDefinition(guard.TypeReference):
                    // `P when g`: Stage 1 writes it as `P and var _ when g`, so only the guard is added.
                    // A whole arm `object _ when g` is not such a right side, so it still rejects null.
                    var guardCondition = ExpressionConverterBase.Convert(converter, guard.WhenExpressionOpt);
                    return guarded.Left is DiscardPattern
                        ? guardCondition
                        : new JST.BinaryExpression(
                            guarded.Location,
                            converter.Scope,
                            JST.BinaryOperator.LogicalAnd,
                            LowerToCondition(converter, guarded.Left, scrutinee, scrutineeStaticType, looseEquals),
                            guardCondition);

                case BinaryPattern { Disjunction: false, Left: DiscardPattern } andPattern:
                    // `_ and var x` is how Stage 1 writes `var x`: bind, whatever the scrutinee type.
                    return LowerToCondition(
                        converter,
                        andPattern.Right,
                        scrutinee,
                        andPattern.Right is DeclarationPattern { RejectsNull: false, VariableOpt: { } variable }
                            ? variable.ResultType
                            : scrutineeStaticType,
                        looseEquals);

                case BinaryPattern binPattern:
                    return new JST.BinaryExpression(
                        binPattern.Location,
                        converter.Scope,
                        binPattern.Disjunction ? JST.BinaryOperator.LogicalOr : JST.BinaryOperator.LogicalAnd,
                        LowerToCondition(converter, binPattern.Left, scrutinee, scrutineeStaticType, looseEquals),
                        LowerToCondition(converter, binPattern.Right, scrutinee, scrutineeStaticType, looseEquals));

                case DeclarationPattern declarationPattern:
                    return LowerDeclarationPattern(
                        converter,
                        declarationPattern,
                        scrutinee,
                        scrutineeStaticType,
                        whenExpression: declarationPattern.WhenExpressionOpt);

                default:
                    throw new NotImplementedException(
                        $"Pattern shape '{pattern.GetType().Name}' is not yet supported. "
                        + "See docs/language/csharp9-13-status.md for the supported subset.");
            }
        }

        /// <summary>
        /// A constant pattern, for <c>is</c>, a switch arm and a <c>case</c> label alike (ADR 0026).
        /// A boxed number, bool or char is an object, which `==` compares through its text: in a
        /// value that can hold a box, such a constant matches a raw JS value (as JSON gives) or a
        /// box of the constant's own type. A string matches only a string. A null keeps `==` with
        /// <paramref name="looseEquals"/>, so it matches undefined. An enum constant compares its
        /// number: a boxed enum is its bare number, never a box.
        /// </summary>
        public static JST.Expression LowerConstant(
            IMethodScopeConverter converter,
            ConstantPattern constantPattern,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType,
            bool looseEquals)
        {
            var constantExpression = constantPattern.ConstantExpression;
            var boxType = constantPattern.Typed ? BoxTypeOf(constantExpression.ResultType) : null;

            // Stage 1 casts an enum constant to its enum only to name its type: compare the number itself.
            if (constantExpression is TypeCheckExpression { CheckType: TypeCheckType.CastType } cast
                && cast.Type.Resolve()?.IsEnum == true)
            {
                constantExpression = cast.Expression;
            }

            var constantType = constantExpression.ResultType;
            var constant = ExpressionConverterBase.Convert(converter, constantExpression);
            if (boxType != null && CanHoldBox(scrutineeStaticType))
            {
                return MethodCallExpressionConverter.CreateMethodCallExpression(
                    new MethodCallContext(
                        converter.KnownReferences.MatchesConstantMethod,
                        scrutinee.Location,
                        converter.Scope),
                    new JST.Expression[]
                    {
                        JST.IdentifierExpression.Create(scrutinee.Location, converter.Scope, converter.Resolve(boxType)),
                        scrutinee,
                        constant,
                    },
                    converter,
                    converter.RuntimeManager);
            }

            return new JST.BinaryExpression(
                scrutinee.Location,
                converter.Scope,
                looseEquals && (constantType == null || !constantType.IsString())
                    ? JST.BinaryOperator.Equals
                    : JST.BinaryOperator.StrictEquals,
                scrutinee,
                constant);
        }

        /// <summary>
        /// True when a <c>case</c> label with this constant must be tested by <see cref="LowerConstant"/>,
        /// not by a JS switch, which compares with `===`.
        /// </summary>
        public static bool NeedsBoxTest(ConstantPattern constantPattern, Mono.Cecil.TypeReference switchValueType)
            => constantPattern.Typed
                && BoxTypeOf(constantPattern.ConstantExpression.ResultType) != null
                && CanHoldBox(switchValueType);

        // The type a constant has in a box. A boxed enum is a bare number, so an enum constant has none.
        private static Mono.Cecil.TypeReference BoxTypeOf(Mono.Cecil.TypeReference constantType)
            => constantType == null || !constantType.IsValueType || constantType.Resolve()?.IsEnum == true
                ? null
                : constantType;

        // A null type is a reference type the caller did not name.
        private static bool CanHoldBox(Mono.Cecil.TypeReference type)
            => type == null || !type.IsValueType || type.FullName == "System.Enum";

        /// <summary>
        /// Shared declaration-pattern lowering used by both <c>is</c> and <c>switch</c>.
        /// The optional <paramref name="whenExpression"/> is appended via logical-AND when the
        /// type check succeeds, matching switch-arm semantics. <c>is</c> patterns pass <c>null</c>
        /// (their `when` clauses are surfaced via <see cref="DeclarationPattern.WhenExpressionOpt"/>
        /// and dispatched through <see cref="LowerToCondition"/>).
        /// </summary>
        public static JST.Expression LowerDeclarationPattern(
            IMethodScopeConverter converter,
            DeclarationPattern declarationPattern,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType,
            CLR.AST.Expression whenExpression = null)
        {
            JST.Expression variableAccess = declarationPattern.VariableOpt != null
                ? ExpressionConverterBase.Convert(converter, declarationPattern.VariableOpt)
                : null;

            JST.Expression typeCheck;
            if (declarationPattern.VariableOpt == null
                && (converter.ClrKnownReferences.Object.IsSameDefinition(declarationPattern.TypeReference)
                    || IsSameType(declarationPattern.TypeReference, scrutineeStaticType)))
            {
                // `object` or the same static type, and nothing to bind (`T =>`, `T _`): only null fails.
                // Older DLLs leave RejectsNull unset here, so it is not asked.
                typeCheck = new JST.BinaryExpression(
                    null,
                    converter.Scope,
                    JST.BinaryOperator.NotEquals,
                    scrutinee,
                    new JST.NullLiteralExpression(converter.Scope));
            }
            else if (declarationPattern.VariableOpt != null
                && (IsSameType(declarationPattern.VariableOpt.ResultType, scrutineeStaticType)
                    || (declarationPattern.RejectsNull
                        && converter.ClrKnownReferences.Object.IsSameDefinition(declarationPattern.TypeReference))))
            {
                // Same static type: just bind. A named type matches unless null, ((y = x) != null);
                // `var` and value types always match, ((y = x) || true).
                typeCheck = new JST.BinaryExpression(
                    null,
                    converter.Scope,
                    declarationPattern.RejectsNull
                        ? JST.BinaryOperator.NotEquals
                        : JST.BinaryOperator.LogicalOr,
                    new JST.BinaryExpression(
                        null,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        variableAccess,
                        scrutinee),
                    declarationPattern.RejectsNull
                        ? new JST.NullLiteralExpression(converter.Scope)
                        : new JST.BooleanLiteralExpression(converter.Scope, true));
            }
            else
            {
                // (x is Type2 y) → ((y = Type.AsType(Type2, x)) != null)
                // Match SwitchExpressionConverter: resolve to TypeDefinition for stable identifiers
                // across generic/forwarded references.
                var ty = declarationPattern.TypeReference.Resolve();
                var methodReference = converter.KnownReferences.AsTypeMethod;
                var typeRefExpr = JST.IdentifierExpression.Create(null, converter.Scope, converter.Resolve(ty));
                var asTypeCall = MethodCallExpressionConverter.CreateMethodCallExpression(
                    new MethodCallContext(typeRefExpr, methodReference, false),
                    new JST.Expression[] { scrutinee },
                    converter,
                    converter.RuntimeManager);

                JST.Expression rhs = variableAccess != null
                    ? new JST.BinaryExpression(
                        declarationPattern.Location,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        variableAccess,
                        asTypeCall)
                    : asTypeCall;

                typeCheck = new JST.BinaryExpression(
                    declarationPattern.Location,
                    converter.Scope,
                    JST.BinaryOperator.NotEquals,
                    rhs,
                    new JST.NullLiteralExpression(converter.Scope));
            }

            if (whenExpression == null)
            {
                return typeCheck;
            }

            var whenExpr = ExpressionConverterBase.Convert(converter, whenExpression);
            return new JST.BinaryExpression(
                null,
                converter.Scope,
                JST.BinaryOperator.LogicalAnd,
                typeCheck,
                whenExpr);
        }

        // IsSame alone takes nested types of one name for one type.
        private static bool IsSameType(Mono.Cecil.TypeReference left, Mono.Cecil.TypeReference right)
            => right != null && left.IsSame(right) && left.FullName == right.FullName;

        private static bool CanBeNull(IMethodScopeConverter converter, Mono.Cecil.TypeReference type)
            => type == null
                || !type.IsValueOrEnum()
                || (type.IsGenericInstance && type.Resolve().IsSameDefinition(converter.ClrKnownReferences.NullableType));

        /// <summary>
        /// True when the pattern runs a `when` clause, which could reassign the scrutinee variable.
        /// </summary>
        public static bool HasGuard(Pattern pattern) => pattern switch
        {
            DeclarationPattern declaration => declaration.WhenExpressionOpt != null,
            BinaryPattern binary => HasGuard(binary.Left) || HasGuard(binary.Right),
            _ => false,
        };

        private static JST.BinaryOperator ToJsOperator(CLR.AST.BinaryOperator op)
            => op switch
            {
                CLR.AST.BinaryOperator.LessThan => JST.BinaryOperator.LessThan,
                CLR.AST.BinaryOperator.LessThanOrEqual => JST.BinaryOperator.LessThanOrEqual,
                CLR.AST.BinaryOperator.GreaterThan => JST.BinaryOperator.GreaterThan,
                CLR.AST.BinaryOperator.GreaterThanOrEqual => JST.BinaryOperator.GreaterThanOrEqual,
                CLR.AST.BinaryOperator.Equals => JST.BinaryOperator.StrictEquals,
                CLR.AST.BinaryOperator.NotEquals => JST.BinaryOperator.StrictNotEquals,
                _ => throw new NotImplementedException(
                    $"Relational pattern operator {op} is not supported.")
            };
    }
}
