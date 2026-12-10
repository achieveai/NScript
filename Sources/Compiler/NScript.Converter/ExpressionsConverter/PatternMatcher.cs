using NScript.CLR;
using NScript.CLR.AST;
using NScript.Converter.TypeSystemConverter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NScript.Converter.ExpressionsConverter
{
    /// <summary>
    /// Lowers C# patterns to JavaScript boolean expressions over a scrutinee.
    ///
    /// Centralizes the pattern → JS conversion so that both <see cref="IsPatternConverter"/>
    /// and <see cref="SwitchExpressionConverter"/> share the same lowering rules.
    ///
    /// Today supports: ConstantPattern, DeclarationPattern, DiscardPattern,
    /// RelationalPattern (C# 9), BinaryPattern (and/or, C# 9), NegatedPattern (not, C# 9) and
    /// RecursivePattern (property patterns, C# 10 extended property patterns).
    /// Positional patterns are not supported and surface a clear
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
                    var relConstantType = relPattern.ConstantExpression.ResultType;
                    var relConstant = ExpressionConverterBase.Convert(converter, StripEnumCast(relPattern.ConstantExpression));
                    if (relPattern.Typed && CanHoldBox(scrutineeStaticType))
                    {
                        // `> 5` on an object: only an int compares, so the string "7" and a boxed long miss.
                        return new JST.BinaryExpression(
                            relPattern.Location,
                            converter.Scope,
                            ToJsOperator(relPattern.Operator),
                            MatchValue(converter, relConstantType, Testable(converter, scrutinee, scrutineeStaticType), relConstant),
                            relConstant);
                    }

                    // A library compiled before this rule compares the raw value; its enums were bare numbers.
                    var comparison = new JST.BinaryExpression(
                        relPattern.Location,
                        converter.Scope,
                        ToJsOperator(relPattern.Operator),
                        CanHoldBox(scrutineeStaticType) ? LegacyValue(converter, scrutinee) : scrutinee,
                        relConstant);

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

                case RecursivePattern recursivePattern:
                    return LowerRecursivePattern(converter, recursivePattern, scrutinee, scrutineeStaticType, looseEquals);

                default:
                    throw new NotImplementedException(
                        $"Pattern shape '{pattern.GetType().Name}' is not yet supported. "
                        + "See docs/language/csharp9-13-status.md for the supported subset.");
            }
        }

        /// <summary>
        /// A property, extended property or list pattern: the null or type test, then one test per
        /// read, `x != null && x.a === 1 && (t = x.b, t != null && ...)`. Each sub-pattern reads its
        /// member once, keeping it in a temp when it tests it more than once; two sub-patterns on one
        /// member read it twice, which C# allows. A discard reads nothing, as in .NET.
        /// </summary>
        private static JST.Expression LowerRecursivePattern(
            IMethodScopeConverter converter,
            RecursivePattern pattern,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType,
            bool looseEquals)
        {
            var conditions = new List<JST.Expression>();
            var input = scrutinee;
            var declaredType = pattern.DeclaredTypeOpt;
            // `{ } v` reads nothing, so its input has no type; v has the input's type.
            var inputType = pattern.Input.ResultType ?? pattern.VariableOpt?.ResultType;
            if (declaredType == null
                && inputType is { IsValueType: true }
                && !inputType.IsGenericParameter
                && CanHoldBox(scrutineeStaticType)
                && (pattern.VariableOpt != null || pattern.Subpatterns.Any(sub => !(sub.Pattern is DiscardPattern))))
            {
                // `o is Point and { X: 1 }` or `o is Point and { } p`: an earlier pattern narrowed o to
                // a struct, but o is still its box.
                declaredType = inputType;
            }

            if (declaredType != null
                && !converter.ClrKnownReferences.Object.IsSameDefinition(declaredType)
                && !IsSameType(declaredType, scrutineeStaticType))
            {
                // `T { ... } v`: the reads see the value as a T, bound to v or to a temp.
                input = pattern.VariableOpt != null
                    ? ExpressionConverterBase.Convert(converter, pattern.VariableOpt)
                    : new JST.IdentifierExpression(converter.GetTempVariable(), converter.Scope);
                conditions.Add(LowerDeclarationPattern(
                    converter,
                    new DeclarationPattern(
                        pattern.Context,
                        pattern.Location,
                        pattern.VariableOpt,
                        declaredType,
                        null,
                        rejectsNull: true),
                    scrutinee,
                    scrutineeStaticType,
                    bindTo: pattern.VariableOpt == null ? input : null));
            }
            else
            {
                if (pattern.RejectsNull)
                {
                    conditions.Add(new JST.BinaryExpression(
                        pattern.Location,
                        converter.Scope,
                        JST.BinaryOperator.NotEquals,
                        scrutinee,
                        new JST.NullLiteralExpression(converter.Scope)));
                }

                if (pattern.VariableOpt != null)
                {
                    input = ExpressionConverterBase.Convert(converter, pattern.VariableOpt);
                    conditions.Add(new JST.ExpressionsList(
                        pattern.Location,
                        converter.Scope,
                        new JST.BinaryExpression(pattern.Location, converter.Scope, JST.BinaryOperator.Assignment, input, scrutinee),
                        new JST.BooleanLiteralExpression(converter.Scope, true)));
                }
            }

            foreach (var subpattern in pattern.Subpatterns.Where(sub => !(sub.Pattern is DiscardPattern)))
            {
                JST.Expression value;
                converter.PushExpressionReplacement(
                    Tuple.Create<Expression, Func<JST.IdentifierScope, JST.Expression>>(pattern.Input, _ => input));
                try
                {
                    value = ExpressionConverterBase.Convert(converter, subpattern.Access);
                }
                finally
                {
                    converter.PopReplacer();
                }

                if (!NeedsHoisting(subpattern.Pattern))
                {
                    conditions.Add(LowerToCondition(converter, subpattern.Pattern, value, subpattern.Type, looseEquals));
                    continue;
                }

                var temp = new JST.IdentifierExpression(converter.GetTempVariable(), converter.Scope);
                conditions.Add(new JST.ExpressionsList(
                    pattern.Location,
                    converter.Scope,
                    new JST.BinaryExpression(pattern.Location, converter.Scope, JST.BinaryOperator.Assignment, temp, value),
                    LowerToCondition(converter, subpattern.Pattern, temp, subpattern.Type, looseEquals)));
            }

            return conditions.Count == 0
                ? new JST.BooleanLiteralExpression(converter.Scope, true)
                : conditions.Aggregate((left, right) => new JST.BinaryExpression(
                    pattern.Location,
                    converter.Scope,
                    JST.BinaryOperator.LogicalAnd,
                    left,
                    right));
        }

        /// <summary>
        /// True when the lowered pattern reads its scrutinee more than once, or not at all, so a
        /// scrutinee with side effects must first be stored in a temp.
        /// </summary>
        public static bool NeedsHoisting(Pattern pattern) => pattern switch
        {
            // `_ and var x` is `var x`.
            BinaryPattern { Disjunction: false, Left: DiscardPattern } b => NeedsHoisting(b.Right),
            BinaryPattern _ => true,
            RelationalPattern _ => true,
            DiscardPattern _ => true,
            RecursivePattern _ => true,
            NegatedPattern n => NeedsHoisting(n.Inner),
            _ => false,
        };

        /// <summary>
        /// A constant pattern, for <c>is</c>, a switch arm and a <c>case</c> label alike (ADR 0026).
        /// A boxed number, bool or char is an object, which `==` compares through its text: in a
        /// value that can hold a box, such a constant matches a raw JS value (as JSON gives) or a
        /// box of the constant's own type. A string matches only a string. A null keeps `==` with
        /// <paramref name="looseEquals"/>, so it matches undefined. An enum constant compares its
        /// number, and matches only a box of its own enum (N27).
        /// </summary>
        public static JST.Expression LowerConstant(
            IMethodScopeConverter converter,
            ConstantPattern constantPattern,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType,
            bool looseEquals)
        {
            var boxType = constantPattern.Typed ? BoxTypeOf(constantPattern.ConstantExpression.ResultType) : null;
            var constantExpression = StripEnumCast(constantPattern.ConstantExpression);
            var constantType = constantExpression.ResultType;
            var constant = ExpressionConverterBase.Convert(converter, constantExpression);

            // NaN is not equal to itself: double.IsNaN tests it, and a miss (undefined) fails it.
            var isNaN = constantExpression is DoubleLiteral { Value: var number } && double.IsNaN(number);
            if (boxType != null && CanHoldBox(scrutineeStaticType))
            {
                var value = MatchValue(converter, boxType, Testable(converter, scrutinee, scrutineeStaticType), constant);
                return isNaN
                    ? CallStatic(converter, converter.KnownReferences.DoubleIsNaNMethod, value)
                    : new JST.BinaryExpression(scrutinee.Location, converter.Scope, JST.BinaryOperator.StrictEquals, value, constant);
            }

            if (isNaN)
            {
                return CallStatic(converter, converter.KnownReferences.DoubleIsNaNMethod, scrutinee);
            }

            // A library compiled before PR #172 compares with ===, and its enum values were bare numbers.
            if (!constantPattern.Typed
                && !looseEquals
                && constantType != null
                && constantType.IsValueOrEnum()
                && CanHoldBox(scrutineeStaticType))
            {
                scrutinee = LegacyValue(converter, scrutinee);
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
            => (constantPattern.Typed
                    && BoxTypeOf(constantPattern.ConstantExpression.ResultType) != null
                    && CanHoldBox(switchValueType))
                || constantPattern.ConstantExpression is DoubleLiteral { Value: var number } && double.IsNaN(number);

        /// <summary>
        /// The value a JS switch compares. A constant from a library compiled before PR #172 met enums
        /// as bare numbers, so on a value that can hold a box an enum box gives its number.
        /// </summary>
        public static JST.Expression LegacySwitchValue(
            IMethodScopeConverter converter,
            SwitchStatement statement,
            JST.Expression switchValue)
            => CanHoldBox(statement.SwitchValue.ResultType)
                && statement.CaseBlocks
                    .SelectMany(caseBlock => caseBlock.cases)
                    .Any(label => label is ConstantPattern { Typed: false } constant
                        && constant.ConstantExpression.ResultType is { } type
                        && type.IsValueOrEnum())
                ? LegacyValue(converter, switchValue)
                : switchValue;

        // The type a constant has in a box.
        private static Mono.Cecil.TypeReference BoxTypeOf(Mono.Cecil.TypeReference constantType)
            => constantType == null || !(constantType.IsValueType || constantType.Resolve()?.IsEnum == true)
                ? null
                : constantType;

        // A null type is a reference type the caller did not name.
        private static bool CanHoldBox(Mono.Cecil.TypeReference type)
            => type == null || !type.IsValueType || type.FullName == "System.Enum";

        /// <summary>
        /// The static type a pattern may trust for its scrutinee. A `?:` reports the type of its first
        /// branch, so with branches of two types the value is tested at run time; null stands for
        /// that. A throw branch takes the other's type, and T with T? is a T? (a raw T or null, never
        /// a box): Stage 1 drops both conversions.
        /// </summary>
        public static Mono.Cecil.TypeReference StaticTypeOf(CLR.AST.Expression scrutinee)
        {
            if (!(scrutinee is ConditionalOperatorExpression conditional))
            {
                return scrutinee.ResultType;
            }

            if (conditional.TrueCase is ThrowExpression)
            {
                return StaticTypeOf(conditional.FalseCase);
            }

            if (conditional.FalseCase is ThrowExpression)
            {
                return StaticTypeOf(conditional.TrueCase);
            }

            var trueType = StaticTypeOf(conditional.TrueCase);
            var falseType = StaticTypeOf(conditional.FalseCase);
            return trueType == null || falseType == null ? null
                : IsSameType(trueType, falseType) || IsNullableOf(trueType, falseType) ? trueType
                : IsNullableOf(falseType, trueType) ? falseType
                : null;
        }

        private static bool IsNullableOf(Mono.Cecil.TypeReference nullable, Mono.Cecil.TypeReference type)
            => nullable is Mono.Cecil.GenericInstanceType { GenericArguments: { Count: 1 } arguments } instance
                && instance.ElementType.FullName == "System.Nullable`1"
                && IsSameType(arguments[0], type);

        // Stage 1 casts an enum constant to its enum to name its type: the number is what is compared.
        private static CLR.AST.Expression StripEnumCast(CLR.AST.Expression constant)
            => constant is TypeCheckExpression { CheckType: TypeCheckType.CastType } cast
                && cast.Type.Resolve()?.IsEnum == true
                    ? cast.Expression
                    : constant;

        // A value of a type parameter is a raw JS value even when T is a value type: box it, so it
        // is tested as the same value in an object would be.
        private static JST.Expression Testable(
            IMethodScopeConverter converter,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType)
            => scrutineeStaticType is { IsGenericParameter: true }
                ? CallStatic(converter, converter.KnownReferences.BoxMethod, TypeOf(converter, scrutineeStaticType), scrutinee)
                : scrutinee;

        private static JST.Expression MatchValue(
            IMethodScopeConverter converter,
            Mono.Cecil.TypeReference type,
            JST.Expression value,
            JST.Expression constant)
            => CallStatic(converter, converter.KnownReferences.MatchValueMethod, TypeOf(converter, type), value, constant);

        private static JST.Expression LegacyValue(IMethodScopeConverter converter, JST.Expression value)
            => CallStatic(converter, converter.KnownReferences.LegacyValueMethod, value);

        // A type parameter is its type argument at run time; another type is its definition.
        private static JST.Expression TypeOf(IMethodScopeConverter converter, Mono.Cecil.TypeReference type)
            => JST.IdentifierExpression.Create(
                null,
                converter.Scope,
                converter.Resolve(type));

        private static JST.Expression CallStatic(
            IMethodScopeConverter converter,
            Mono.Cecil.MethodReference method,
            params JST.Expression[] arguments)
            => MethodCallExpressionConverter.CreateMethodCallExpression(
                new MethodCallContext(method, null, converter.Scope),
                arguments,
                converter,
                converter.RuntimeManager);

        /// <summary>
        /// Shared declaration-pattern lowering used by both <c>is</c> and <c>switch</c>.
        /// The optional <paramref name="whenExpression"/> is appended via logical-AND when the
        /// type check succeeds, matching switch-arm semantics. <c>is</c> patterns pass <c>null</c>
        /// (their `when` clauses are surfaced via <see cref="DeclarationPattern.WhenExpressionOpt"/>
        /// and dispatched through <see cref="LowerToCondition"/>).
        /// A pattern without a variable binds the matched value to <paramref name="bindTo"/>, if given.
        /// </summary>
        public static JST.Expression LowerDeclarationPattern(
            IMethodScopeConverter converter,
            DeclarationPattern declarationPattern,
            JST.Expression scrutinee,
            Mono.Cecil.TypeReference scrutineeStaticType,
            CLR.AST.Expression whenExpression = null,
            JST.Expression bindTo = null)
        {
            JST.Expression variableAccess = declarationPattern.VariableOpt != null
                ? ExpressionConverterBase.Convert(converter, declarationPattern.VariableOpt)
                : bindTo;

            JST.Expression typeCheck;
            if (variableAccess == null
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
                // `var` and value types always match, (y = x, true): `|| true` would give x itself
                // when x is truthy, so `bool b = o is var y` held o.
                var bind = new JST.BinaryExpression(
                    null,
                    converter.Scope,
                    JST.BinaryOperator.Assignment,
                    variableAccess,
                    scrutinee);
                typeCheck = declarationPattern.RejectsNull
                    ? new JST.BinaryExpression(
                        null,
                        converter.Scope,
                        JST.BinaryOperator.NotEquals,
                        bind,
                        new JST.NullLiteralExpression(converter.Scope))
                    : new JST.ExpressionsList(
                        null,
                        converter.Scope,
                        bind,
                        new JST.BooleanLiteralExpression(converter.Scope, true));
            }
            else
            {
                // (x is Type2 y) → ((y = Type.AsType(Type2, x)) != null)
                var declaredType = declarationPattern.TypeReference;
                var target = Testable(converter, scrutinee, scrutineeStaticType);
                if (variableAccess != null && (declaredType.IsValueOrEnum() || declaredType.IsGenericParameter))
                {
                    // A value type binds the value, not its box, and reads x once:
                    // ((t = Type.AsType(T, x)) != null && (y = UnBox(T, t), true)).
                    var box = new JST.IdentifierExpression(converter.GetTempVariable(), converter.Scope);
                    var isInstance = new JST.BinaryExpression(
                        declarationPattern.Location,
                        converter.Scope,
                        JST.BinaryOperator.NotEquals,
                        new JST.BinaryExpression(
                            declarationPattern.Location,
                            converter.Scope,
                            JST.BinaryOperator.Assignment,
                            box,
                            MethodCallExpressionConverter.CreateMethodCallExpression(
                                new MethodCallContext(TypeOf(converter, declaredType), converter.KnownReferences.AsTypeMethod, false),
                                new JST.Expression[] { target },
                                converter,
                                converter.RuntimeManager)),
                        new JST.NullLiteralExpression(converter.Scope));
                    var bind = new JST.BinaryExpression(
                        declarationPattern.Location,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        variableAccess,
                        CallStatic(converter, converter.KnownReferences.UnboxMethod, TypeOf(converter, declaredType), box));
                    typeCheck = new JST.BinaryExpression(
                        declarationPattern.Location,
                        converter.Scope,
                        JST.BinaryOperator.LogicalAnd,
                        isInstance,
                        new JST.ExpressionsList(
                            declarationPattern.Location,
                            converter.Scope,
                            bind,
                            new JST.BooleanLiteralExpression(converter.Scope, true)));
                }
                else
                {
                    var asTypeCall = MethodCallExpressionConverter.CreateMethodCallExpression(
                        new MethodCallContext(TypeOf(converter, declaredType), converter.KnownReferences.AsTypeMethod, false),
                        new JST.Expression[] { target },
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
