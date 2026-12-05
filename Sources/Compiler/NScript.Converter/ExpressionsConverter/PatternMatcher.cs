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
        /// </summary>
        public static JST.Expression LowerToCondition(
            IMethodScopeConverter converter,
            Pattern pattern,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType = null)
        {
            if (pattern is null)
            {
                throw new ArgumentNullException(nameof(pattern));
            }

            switch (pattern)
            {
                case ConstantPattern constantPattern:
                    return LowerConstant(converter, constantPattern, scrutinee, scrutineeStaticType);

                case DiscardPattern _:
                    return new JST.BooleanLiteralExpression(converter.Scope, true);

                case RelationalPattern relPattern:
                    return new JST.BinaryExpression(
                        relPattern.Location,
                        converter.Scope,
                        ToJsOperator(relPattern.Operator),
                        scrutinee,
                        ExpressionConverterBase.Convert(converter, relPattern.ConstantExpression));

                case NegatedPattern negPattern:
                    return new JST.UnaryExpression(
                        negPattern.Location,
                        converter.Scope,
                        JST.UnaryOperator.LogicalNot,
                        LowerToCondition(converter, negPattern.Inner, scrutinee, scrutineeStaticType));

                case BinaryPattern { Disjunction: false, Left: ConstantPattern, Right: DeclarationPattern guard } binPattern
                    when guard.VariableOpt == null
                        && !guard.RejectsNull
                        && guard.WhenExpressionOpt != null
                        && converter.ClrKnownReferences.Object.IsSameDefinition(guard.TypeReference):
                    // `C when g`: Stage 1 writes it as `C and var _ when g`, so only the guard is added.
                    return new JST.BinaryExpression(
                        binPattern.Location,
                        converter.Scope,
                        JST.BinaryOperator.LogicalAnd,
                        LowerToCondition(converter, binPattern.Left, scrutinee, scrutineeStaticType),
                        ExpressionConverterBase.Convert(converter, guard.WhenExpressionOpt));

                case BinaryPattern binPattern:
                    return new JST.BinaryExpression(
                        binPattern.Location,
                        converter.Scope,
                        binPattern.Disjunction ? JST.BinaryOperator.LogicalOr : JST.BinaryOperator.LogicalAnd,
                        LowerToCondition(converter, binPattern.Left, scrutinee, scrutineeStaticType),
                        LowerToCondition(converter, binPattern.Right, scrutinee, scrutineeStaticType));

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
        /// A constant pattern, for <c>is</c> and a switch arm alike (ADR 0026). A boxed number, bool or
        /// char is an object, which `===` never matches: in a value that can hold a box, such a constant
        /// matches a raw JS value (as JSON gives) or a box of the constant's own type. Anything else is
        /// compared with `===`, as JS `==` would coerce types in ways C# pattern matching does not.
        /// An enum constant is one of these: a boxed enum is its bare number, never a box.
        /// </summary>
        public static JST.Expression LowerConstant(
            IMethodScopeConverter converter,
            ConstantPattern constantPattern,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType)
        {
            var constantExpression = constantPattern.ConstantExpression;
            var boxType = constantPattern.Typed ? BoxTypeOf(constantExpression.ResultType) : null;

            // Stage 1 casts an enum constant to its enum only to name its type: compare the number itself.
            if (constantExpression is TypeCheckExpression { CheckType: TypeCheckType.CastType } cast
                && cast.Type.Resolve()?.IsEnum == true)
            {
                constantExpression = cast.Expression;
            }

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
                JST.BinaryOperator.StrictEquals,
                scrutinee,
                constant);
        }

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
            if (declarationPattern.VariableOpt != null
                && scrutineeStaticType != null
                && declarationPattern.VariableOpt.ResultType.IsSame(scrutineeStaticType))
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
