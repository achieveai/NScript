//-----------------------------------------------------------------------
// <copyright file="BinaryExpressionConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.ExpressionsConverter
{
    using System;
    using System.Collections.Generic;
    using NScript.CLR;
    using NScript.CLR.AST;
    using NScript.Converter.TypeSystemConverter;
    using NScript.Utils;
    using Mono.Cecil;
    using System.Diagnostics;

    /// <summary>
    /// Definition for BinaryExpressionConverter
    /// </summary>
    public static class BinaryExpressionConverter
    {
        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="expression">The expression.</param>
        /// <returns></returns>
        public static JST.Expression Convert(
            IMethodScopeConverter converter,
            BinaryExpression expression)
        {
            if (expression.Left is DiscardExpression)
            {
                Debug.Assert(expression.IsAssignmentOperator);
                return ExpressionConverterBase.Convert(converter, expression);
            }

            if (expression.IsAssignmentOperator &&
                BinaryExpressionConverter.IsResolvingToFunctionCall(expression.Left))
            {
                return BinaryExpressionConverter.ConvertFunctionAssignmentExpression(
                    converter,
                    expression);
            }

            return BinaryExpressionConverter.ConvertInternal(
                converter,
                expression.Location,
                expression.Left,
                expression.Operator,
                expression.Right,
                expression.ResultType);
        }

        /// <summary>
        /// Determines whether the specified expressionis resolving to function call.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>
        /// <c>true</c> if the specified expression is resolving to function call ; otherwise, <c>false</c>.
        /// </returns>
        internal static bool IsResolvingToFunctionCall(
            Expression expression)
        {
            // TODO:
            // Once we add attribute support for Script# with import attribute fix
            // code below.
            if (expression is VariableAddressReference ||
                expression is PropertyReferenceExpression ||
                expression is EventReferenceExpression ||
                expression is ArrayElementExpression)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Converts the function assignment expression.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="expression">The expression.</param>
        /// <returns>Converted expression</returns>
        internal static JST.Expression ConvertFunctionAssignmentExpression(
            IMethodScopeConverter converter,
            BinaryExpression expression)
        {
            List<JST.Expression> arguments = new List<JST.Expression>();

            if (BinaryExpressionConverter.IsIntrinsicExpression(
                converter,
                expression.Left))
            {
                return BinaryExpressionConverter.ConvertInternal(
                    converter,
                    expression.Location,
                    expression.Left,
                    expression.Operator,
                    expression.Right,
                    expression.ResultType);
            }
            else if (expression.Left is EventReferenceExpression)
            {
                return EventReferenceConverter.Convert(
                    converter,
                    expression.Left as EventReferenceExpression,
                    expression.Right,
                    expression.Operator);
            }

            BinaryOperator op = expression.Operator;
            switch (expression.Operator)
            {
                case BinaryOperator.Assignment:
                    return BinaryExpressionConverter.GetWriteFunction(
                        converter,
                        expression.Left,
                        ExpressionConverterBase.Convert(converter, expression.Right));

                case BinaryOperator.BitwiseAndAssignment:
                    op = BinaryOperator.BitwiseAnd;
                    break;
                case BinaryOperator.BitwiseOrAssignment:
                    op = BinaryOperator.BitwiseOr;
                    break;
                case BinaryOperator.BitwiseXorAssignment:
                    op = BinaryOperator.BitwiseXor;
                    break;
                case BinaryOperator.DivAssignment:
                    op = BinaryOperator.Div;
                    break;
                case BinaryOperator.LeftShiftAssignment:
                    op = BinaryOperator.LeftShift;
                    break;
                case BinaryOperator.MinusAssignment:
                    op = BinaryOperator.Minus;
                    break;
                case BinaryOperator.ModAssignment:
                    op = BinaryOperator.Mod;
                    break;
                case BinaryOperator.PlusAssignment:
                    op = BinaryOperator.Plus;
                    break;
                case BinaryOperator.RightShiftAssignment:
                    op = BinaryOperator.RightShift;
                    break;
                case BinaryOperator.MulAssignment:
                    op = BinaryOperator.Mul;
                    break;
                case BinaryOperator.UnsignedRightShiftAssignment:
                    op = BinaryOperator.UnsignedRightShift;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return BinaryExpressionConverter.GetWriteFunction(
                converter,
                expression.Left,
                BinaryExpressionConverter.ConvertInternal(
                    converter,
                    expression.Location,
                    expression.Left,
                    op,
                    expression.Right,
                    expression.ResultType));
        }

        /// <summary>
        /// Gets the write function.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="expression">The expression.</param>
        /// <param name="arguments">The arguments.</param>
        /// <returns>Function for write operation.</returns>
        internal static JST.Expression GetWriteFunction(
            IMethodScopeConverter converter,
            Expression expression,
            JST.Expression value)
        {
            switch(expression)
            {
                case VariableAddressReference refVariable:
                    return
                        new JST.MethodCallExpression(
                            expression.Location,
                            converter.Scope,
                            VariableAddressReferenceConverter.Convert(
                                converter,
                                refVariable,
                                false),
                            value);
                case ArrayElementExpression arrayElementExpression:
                    expression = PropertyReferenceConverter.ConvertToPropertyReference(
                        converter.RuntimeManager.Context,
                        arrayElementExpression);
                    return GetWriteFunction(
                        converter,
                        expression,
                        value);
                case PropertyReferenceExpression propertyReferenceExpression:
                    return PropertyReferenceConverter.Convert(
                        converter,
                        propertyReferenceExpression,
                        value);
            }

            throw new NotSupportedException("Only VariableAddressReference and PropertyReferenceExpression is used");
        }

        /// <summary>
        /// Gets an intrinsic expression.
        /// </summary>
        /// <param name="converter">  The converter. </param>
        /// <param name="expression"> The expression. </param>
        /// <returns>
        /// The intrinsic expression.
        /// </returns>
        internal static bool IsIntrinsicExpression(
            IMethodScopeConverter converter,
            Expression expression)
        {
            ArrayElementExpression arrayElementExpression = expression as ArrayElementExpression;
            if (arrayElementExpression != null)
            {
                expression = PropertyReferenceConverter.ConvertToPropertyReference(
                    converter.RuntimeManager.Context,
                    arrayElementExpression);
            }

            PropertyReferenceExpression propertyReferenceExpression = expression as PropertyReferenceExpression;
            if (propertyReferenceExpression != null)
            {
                PropertyDefinition propertyDefinition = propertyReferenceExpression.PropertyReference.Resolve();
                return converter.RuntimeManager.Context.IsIntrinsicProperty(propertyDefinition);
            }

            return false;
        }

        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="location">The location.</param>
        /// <param name="leftExpression">The left expression.</param>
        /// <param name="op">The op.</param>
        /// <param name="rightExpression">The right expression.</param>
        /// <returns>Converted expression</returns>
        internal static JST.Expression ConvertInternal(
            IMethodScopeConverter converter,
            Location location,
            Expression leftExpression,
            BinaryOperator op,
            Expression rightExpression,
            TypeReference resultType)
        {
            JST.BinaryOperator jstOperator;
            bool isAssignmentOp = false;
            // A comma is never lifted: it runs both sides, and a null on the left skips nothing.
            bool isLifted = op != BinaryOperator.Comma
                && resultType.IsSameDefinition(converter.ClrKnownReferences.NullableType);

            if (isLifted)
            {
                resultType = ((GenericInstanceType)resultType).GenericArguments[0];
            }

            switch (op)
            {
                case BinaryOperator.Assignment:
                    jstOperator = JST.BinaryOperator.Assignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.BitwiseAnd:
                    jstOperator = JST.BinaryOperator.BitwiseAnd;
                    break;
                case BinaryOperator.BitwiseAndAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.BitwiseAnd
                        : JST.BinaryOperator.BitwiseAndAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.BitwiseOr:
                    jstOperator = JST.BinaryOperator.BitwiseOr;
                    break;
                case BinaryOperator.BitwiseOrAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.BitwiseOr
                        : JST.BinaryOperator.BitwiseOrAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.BitwiseXor:
                    jstOperator = JST.BinaryOperator.BitwiseXor;
                    break;
                case BinaryOperator.BitwiseXorAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.BitwiseXor
                        : JST.BinaryOperator.BitwiseXorAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.Comma:
                    jstOperator = JST.BinaryOperator.Comma;
                    break;
                case BinaryOperator.Div:
                    jstOperator = JST.BinaryOperator.Div;
                    break;
                case BinaryOperator.DivAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.Div
                        : JST.BinaryOperator.DivAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.Equals:
                    jstOperator = JST.BinaryOperator.StrictEquals;
                    break;
                case BinaryOperator.GreaterThan:
                    jstOperator = JST.BinaryOperator.GreaterThan;
                    break;
                case BinaryOperator.GreaterThanOrEqual:
                    jstOperator = JST.BinaryOperator.GreaterThanOrEqual;
                    break;
                case BinaryOperator.IsTypeOf:
                    throw new NotImplementedException();
                case BinaryOperator.LeftShift:
                    jstOperator = JST.BinaryOperator.LeftShift;
                    break;
                case BinaryOperator.LeftShiftAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.LeftShift
                        : JST.BinaryOperator.LeftShiftAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.LessThan:
                    jstOperator = JST.BinaryOperator.LessThan;
                    break;
                case BinaryOperator.LessThanOrEqual:
                    jstOperator = JST.BinaryOperator.LessThanOrEqual;
                    break;
                case BinaryOperator.LogicalAnd:
                    jstOperator = JST.BinaryOperator.LogicalAnd;
                    break;
                case BinaryOperator.LogicalOr:
                    jstOperator = JST.BinaryOperator.LogicalOr;
                    break;
                case BinaryOperator.Minus:
                    jstOperator = JST.BinaryOperator.Minus;
                    break;
                case BinaryOperator.MinusAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.Minus
                        : JST.BinaryOperator.MinusAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.Mod:
                    jstOperator = JST.BinaryOperator.Mod;
                    break;
                case BinaryOperator.ModAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.Mod
                        : JST.BinaryOperator.ModAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.NotEquals:
                    jstOperator = JST.BinaryOperator.StrictNotEquals;
                    break;
                case BinaryOperator.Plus:
                    jstOperator = JST.BinaryOperator.Plus;
                    break;
                case BinaryOperator.PlusAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.Plus
                        : JST.BinaryOperator.PlusAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.RightShift:
                    jstOperator = JST.BinaryOperator.RightShift;
                    break;
                case BinaryOperator.RightShiftAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.RightShift
                        : JST.BinaryOperator.RightShiftAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.Mul:
                    jstOperator = JST.BinaryOperator.Mul;
                    break;
                case BinaryOperator.MulAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.Mul
                        : JST.BinaryOperator.MulAssignment;
                    isAssignmentOp = true;
                    break;
                case BinaryOperator.UnsignedRightShift:
                    jstOperator = JST.BinaryOperator.UnsignedRightShift;
                    break;
                case BinaryOperator.UnsignedRightShiftAssignment:
                    jstOperator = isLifted
                        ? JST.BinaryOperator.UnsignedRightShift
                        : JST.BinaryOperator.UnsignedRightShiftAssignment;
                    isAssignmentOp = true;
                    break;
                default:
                    throw new InvalidOperationException();
            }

            JST.Expression leftJstExpression;
            JST.Expression rightJstExpression;
            JST.Expression leftConditionPartExpression = null;
            JST.Expression rightConditionPartExpression = null;
            JST.Expression leftStoreExpression = null;

            // Lifted binary op becomes
            // left === null || right === null ? null : left [op] right;
            // So let's modify the left and right so that we can change
            // the expression as above.
            if (isLifted
                && op != BinaryOperator.Assignment
                && leftExpression.ResultType.IsSameDefinition(converter.ClrKnownReferences.NullableType))
            {
                if (leftExpression is FromNullable)
                {
                    leftConditionPartExpression = ExpressionConverterBase.Convert(
                        converter,
                        ((FromNullable)leftExpression).InnerExpression);
                }
                else
                {
                    leftConditionPartExpression = ExpressionConverterBase.Convert(
                        converter,
                        leftExpression);
                }

                leftJstExpression = leftConditionPartExpression;
                if (BinaryExpressionConverter.MayHaveSideEffects(leftConditionPartExpression))
                {
                    if (isAssignmentOp)
                    {
                        leftStoreExpression = leftJstExpression;
                    }

                    var tmpVar = converter.GetTempVariable();

                    leftConditionPartExpression = new JST.BinaryExpression(
                        leftConditionPartExpression.Location,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        new JST.IdentifierExpression(
                            tmpVar,
                            converter.Scope,
                            leftConditionPartExpression.Location),
                        leftConditionPartExpression);

                    leftJstExpression = new JST.IdentifierExpression(
                        tmpVar,
                        converter.Scope,
                        leftConditionPartExpression.Location);
                }
            }
            else
            {
                leftJstExpression = ExpressionConverterBase.Convert(
                    converter,
                    leftExpression);
            }

            if (isLifted
                && op != BinaryOperator.Assignment
                && rightExpression.ResultType.IsSameDefinition(converter.ClrKnownReferences.NullableType))
            {
                if (rightExpression is FromNullable)
                {
                    rightConditionPartExpression = ExpressionConverterBase.Convert(
                        converter,
                        ((FromNullable)rightExpression).InnerExpression);
                    rightJstExpression = rightConditionPartExpression;
                }
                else
                {
                    rightConditionPartExpression = ExpressionConverterBase.Convert(
                        converter,
                        rightExpression);
                    rightJstExpression = rightConditionPartExpression;
                }

                if (BinaryExpressionConverter.MayHaveSideEffects(rightConditionPartExpression))
                {
                    var tmpVar = converter.GetTempVariable();

                    rightConditionPartExpression = new JST.BinaryExpression(
                        rightConditionPartExpression.Location,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        new JST.IdentifierExpression(
                            tmpVar,
                            converter.Scope,
                            rightConditionPartExpression.Location),
                        rightConditionPartExpression);

                    rightJstExpression = new JST.IdentifierExpression(
                        tmpVar,
                        converter.Scope,
                        rightConditionPartExpression.Location);
                }
            }
            else
            {
                rightJstExpression = ExpressionConverterBase.Convert(
                    converter,
                    rightExpression);
            }

            // C# reads both operands before it checks for null. A right side that runs code runs
            // even when the left is null, and after the left is read: (l = a, r = f(), l === null
            // || r === null ? null : l + r). It stays inside the store, so a.b.c += f() still
            // picks a.b before f() runs (#274).
            List<JST.Expression> operandsFirst = null;
            if (leftConditionPartExpression != null
                && !BinaryExpressionConverter.IsPure(rightConditionPartExpression ?? rightJstExpression))
            {
                operandsFirst = new List<JST.Expression>();
                if (ReferenceEquals(leftConditionPartExpression, leftJstExpression))
                {
                    if (isAssignmentOp)
                    {
                        leftStoreExpression = leftJstExpression;
                    }

                    leftConditionPartExpression = BinaryExpressionConverter.ToTemp(
                        converter,
                        leftJstExpression,
                        out leftJstExpression);
                }

                operandsFirst.Add(leftConditionPartExpression);
                leftConditionPartExpression = leftJstExpression;

                if (rightConditionPartExpression == null
                    || ReferenceEquals(rightConditionPartExpression, rightJstExpression))
                {
                    operandsFirst.Add(BinaryExpressionConverter.ToTemp(
                        converter,
                        rightJstExpression,
                        out rightJstExpression));
                }
                else
                {
                    operandsFirst.Add(rightConditionPartExpression);
                }

                if (rightConditionPartExpression != null)
                {
                    rightConditionPartExpression = rightJstExpression;
                }
            }

            if (jstOperator == JST.BinaryOperator.StrictNotEquals
                || jstOperator == JST.BinaryOperator.StrictEquals)
            {
                if (leftJstExpression is JST.NullLiteralExpression
                    || rightJstExpression is JST.NullLiteralExpression)
                {
                    var expression = leftJstExpression is JST.NullLiteralExpression
                        ? rightExpression
                        : leftExpression;

                    var isIgnorable = BinaryExpressionConverter. GetNullCompareResult(
                        converter,
                        expression.ResultType,
                        op);

                    if (isIgnorable.HasValue)
                    {
                        return new JST.BooleanLiteralExpression(converter.Scope, isIgnorable.Value);
                    }

                    if (BinaryExpressionConverter.IsEqualsIgnorable(expression.ResultType))
                    {
                        var rvExp = leftJstExpression is JST.NullLiteralExpression
                            ? rightJstExpression
                            : leftJstExpression;

                        rvExp = new JST.UnaryExpression(
                            rvExp.Location,
                            rvExp.Scope,
                            JST.UnaryOperator.LogicalNot,
                            rvExp);

                        if (jstOperator != JST.BinaryOperator.StrictEquals)
                        {
                            rvExp = new JST.UnaryExpression(
                                rvExp.Location,
                                rvExp.Scope,
                                JST.UnaryOperator.LogicalNot,
                                rvExp);
                        }

                        return rvExp;
                    }

                    jstOperator = jstOperator == JST.BinaryOperator.StrictEquals
                        ? JST.BinaryOperator.Equals
                        : JST.BinaryOperator.NotEquals;
                }
                else if (BinaryExpressionConverter.IsEqualsIgnorable(rightExpression.ResultType)
                        || BinaryExpressionConverter.IsEqualsIgnorable(leftExpression.ResultType)
                    || (BinaryExpressionConverter.GetNullCompareResult(
                            converter,
                            leftExpression.ResultType,
                            op).HasValue
                        && BinaryExpressionConverter.GetNullCompareResult(
                            converter,
                            leftExpression.ResultType,
                            op).HasValue))
                {
                    if (jstOperator == JST.BinaryOperator.StrictEquals)
                    {
                        jstOperator = JST.BinaryOperator.Equals;
                    }
                    else if (jstOperator == JST.BinaryOperator.StrictNotEquals)
                    {
                        jstOperator = JST.BinaryOperator.NotEquals;
                    }
                }
            }

            JST.Expression rv = null;
            // When ever we divide an int by another int, it becomes double in JS.
            // So we need to convert this double back to int and that is done by BitwiseOr of the
            // result and zero.
            if (BinaryExpressionConverter.IsIntBased(resultType)
                && (jstOperator == JST.BinaryOperator.Div
                    || jstOperator == JST.BinaryOperator.DivAssignment))
            {
                rv = new JST.BinaryExpression(
                    location,
                    converter.Scope,
                    JST.BinaryOperator.BitwiseOr,
                    new JST.BinaryExpression(
                        location,
                        converter.Scope,
                        JST.BinaryOperator.Div,
                        leftJstExpression,
                        rightJstExpression),
                    new JST.NumberLiteralExpression(converter.Scope, 0));

                if (jstOperator == JST.BinaryOperator.DivAssignment)
                {
                    rv = new JST.BinaryExpression(
                        location,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        leftJstExpression,
                        rv);
                }
            }
            else if (resultType.IsDelegate()
                && (jstOperator == JST.BinaryOperator.Plus
                    || jstOperator == JST.BinaryOperator.PlusAssignment
                    || jstOperator == JST.BinaryOperator.Minus
                    || jstOperator == JST.BinaryOperator.MinusAssignment))
            {
                rv = new JST.MethodCallExpression(
                    location,
                    converter.Scope,
                    JST.IdentifierExpression.Create(
                    location,
                    converter.Scope,
                    converter.ResolveStaticMember(
                        jstOperator == JST.BinaryOperator.Plus || jstOperator == JST.BinaryOperator.PlusAssignment
                            ? converter.KnownReferences.DelegateCombineMethod
                            : converter.KnownReferences.DelegateRemoveMethod)),
                    leftJstExpression,
                    rightJstExpression);

                if (isAssignmentOp)
                {
                    rv = new JST.BinaryExpression(
                        location,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        leftJstExpression,
                        rv);
                }
            }
            else
            {
                if ((jstOperator == JST.BinaryOperator.Plus || jstOperator == JST.BinaryOperator.PlusAssignment)
                    && (CallsToString(converter, leftExpression) || CallsToString(converter, rightExpression)))
                {
                    BinaryExpressionConverter.RecordToString(converter);
                }

                rv = new JST.BinaryExpression(
                    location,
                    converter.Scope,
                    jstOperator,
                    leftJstExpression,
                    rightJstExpression);
            }

            if (isLifted)
            {
                JST.Expression leftCondition = null,
                    rightCondition = null,
                    condition = null;

                if (leftConditionPartExpression != null)
                {
                    leftCondition = new JST.BinaryExpression(
                        location,
                        converter.Scope,
                        JST.BinaryOperator.StrictEquals,
                        leftConditionPartExpression,
                        new JST.NullLiteralExpression(converter.Scope));
                }

                if (rightConditionPartExpression != null)
                {
                    rightCondition = new JST.BinaryExpression(
                        location,
                        converter.Scope,
                        JST.BinaryOperator.StrictEquals,
                        rightConditionPartExpression,
                        new JST.NullLiteralExpression(converter.Scope));
                }

                if (rightCondition != null && leftCondition != null)
                {
                    condition = new JST.BinaryExpression(
                        location,
                        converter.Scope,
                        JST.BinaryOperator.LogicalOr,
                        leftCondition,
                        rightCondition);
                }
                else if (rightCondition != null)
                {
                    condition = rightCondition;
                }
                else
                {
                    condition = leftCondition;
                }

                if (condition != null)
                {
                    rv = new JST.ConditionalOperatorExpression(
                        location,
                        converter.Scope,
                        condition,
                        new JST.NullLiteralExpression(converter.Scope),
                        rv);
                }

                if (operandsFirst != null)
                {
                    for (int i = operandsFirst.Count - 1; i >= 0; i--)
                    {
                        rv = new JST.BinaryExpression(
                            location,
                            converter.Scope,
                            JST.BinaryOperator.Comma,
                            operandsFirst[i],
                            rv);
                    }
                }

                if (isAssignmentOp && op != BinaryOperator.Assignment)
                {
                    rv = new JST.BinaryExpression(
                        location,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        leftStoreExpression ?? leftJstExpression,
                        rv);
                }
            }

            return rv;
        }

        /// <summary>
        /// Determines whether the operand of a JS + is an object that JS converts with toString.
        /// Only a string + has such an operand: a boxed value, a class or a type parameter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="operand">The operand.</param>
        /// <returns>true if JS may call toString on the operand.</returns>
        private static bool CallsToString(
            IMethodScopeConverter converter,
            Expression operand)
        {
            switch (operand)
            {
                // A throw (text ?? throw e) has no type.
                case NullLiteral _:
                case ThrowExpression _:
                    return false;

                // The AST drops reference conversions, so these may report the type of one value
                // and hold the other. The hole of a string is text ?? "", typed as object.
                case NullConditional coalesce:
                    return CallsToString(converter, coalesce.FirstChoice) || CallsToString(converter, coalesce.Alternate);
                case ConditionalOperatorExpression choice:
                    return CallsToString(converter, choice.TrueCase) || CallsToString(converter, choice.FalseCase);
                case NullCoalsecingAssignmentExpression assignment:
                    return CallsToString(converter, assignment.Left);
                case BinaryExpression { Operator: BinaryOperator.Assignment } assignment:
                    return CallsToString(converter, assignment.Right);

                // A sequence has the value of its last part: (t = receiver, t.f ??= v) (#274).
                case BinaryExpression { Operator: BinaryOperator.Comma } sequence:
                    return CallsToString(converter, sequence.Right);

                // The same for the element of an array and the result of a delegate chosen that way.
                case ArrayElementExpression { Array: ConditionalOperatorExpression or NullCoalsecingAssignmentExpression or BinaryExpression }:
                case MethodCallExpression { MethodReference: ConditionalOperatorExpression or NullCoalsecingAssignmentExpression or BinaryExpression }:
                    return true;

                // These have no type: an awaitable of one's own, and a[1..][0].
                case AwaitExpression { Expression: { ResultType: not GenericInstanceType } }:
                case ArrayElementExpression { Array: { ResultType: not ArrayType } }:
                    return true;
            }

            // Not every expression has a type. An unused toString costs less than a missing one.
            return operand.ResultType is not TypeReference type || CallsToString(converter, type);
        }

        /// <summary>
        /// Determines whether JS converts a value of the type with a toString that C# code may override.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="type">The type.</param>
        /// <returns>true if JS may call toString on the value.</returns>
        internal static bool CallsToString(
            IMethodScopeConverter converter,
            TypeReference type)
        {
            return type.IsGenericParameter
                || (!type.IsSame(converter.ClrKnownReferences.String)
                    && !(type.Resolve() ?? type).IsValueOrEnum());
        }

        /// <summary>
        /// Records the use of Object.ToString where JS calls toString itself, so that the overrides
        /// stay in the bundle (ADR 0022).
        /// </summary>
        /// <param name="converter">The converter.</param>
        internal static void RecordToString(IMethodScopeConverter converter)
        {
            converter.ResolveVirtualMethod(converter.KnownReferences.ToStringMethod, converter.Scope);
        }

        /// <summary>
        /// Determines whether the specified type reference base is int based.
        /// </summary>
        /// <param name="paramDef">The type reference base.</param>
        /// <returns>
        /// <c>true</c> if the specified type reference base is int based; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsIntBased(TypeReference typeReference)
        {
            return typeReference.IsIntegerOrEnum();
        }

        /// <summary>
        /// Determines whether the specified type reference base is float based.
        /// </summary>
        /// <param name="typeReferenceBase">The type reference base.</param>
        /// <returns>
        /// <c>true</c> if the specified type reference base is float based; otherwise, <c>false</c>.
        /// </returns>
        internal static bool IsFloatBased(TypeReference typeReferenceBase)
        {
            return typeReferenceBase.IsDouble()
                || typeReferenceBase.FullName == "System.Number";
        }

        /// <summary>
        /// Determines whether reading the expression runs no code: a name, a literal, <c>this</c>,
        /// or a member or element of those.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>true if reading it runs no code.</returns>
        private static bool IsPure(JST.Expression expression)
        {
            switch (expression)
            {
                case JST.IdentifierExpression _:
                case JST.ThisExpression _:
                case JST.NumberLiteralExpression _:
                case JST.StringLiteralExpression _:
                case JST.BooleanLiteralExpression _:
                case JST.NullLiteralExpression _:
                    return true;
                case JST.IndexExpression index:
                    return BinaryExpressionConverter.IsPure(index.LeftExpression)
                        && BinaryExpressionConverter.IsPure(index.RightExpression);
                default:
                    return false;
            }
        }

        /// <summary>
        /// Stores the value in a new temp.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="value">The value.</param>
        /// <param name="read">A read of the temp.</param>
        /// <returns><c>temp = value</c>.</returns>
        private static JST.Expression ToTemp(
            IMethodScopeConverter converter,
            JST.Expression value,
            out JST.Expression read)
        {
            var tmpVar = converter.GetTempVariable();
            read = new JST.IdentifierExpression(tmpVar, converter.Scope, value.Location);
            return new JST.BinaryExpression(
                value.Location,
                converter.Scope,
                JST.BinaryOperator.Assignment,
                new JST.IdentifierExpression(tmpVar, converter.Scope, value.Location),
                value);
        }

        /// <summary>
        /// Mays the have side effects.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>True if may have side effects.</returns>
        private static bool MayHaveSideEffects(JST.Expression expression)
        {
            if (expression is JST.IdentifierExpression)
            {
                return false;
            }

            if (expression is JST.IndexExpression)
            {
                JST.IndexExpression indexer = (JST.IndexExpression)expression;
                return BinaryExpressionConverter.MayHaveSideEffects(indexer.LeftExpression);
            }

            return true;
        }

        private static bool IsEqualsIgnorable(TypeReference typeReference)
        {
            if (typeReference.IsArray)
            {
                return true;
            }

            if (typeReference is GenericParameter)
            {
                return false;
            }

            if (!typeReference.IsArray
                && typeReference.IsValueOrEnum())
            {
                return false;
            }

            if (typeReference.IsString()
                || (typeReference.Resolve().Name == "Object"
                    && typeReference.Resolve().Namespace == "System"))
            {
                return false;
            }

            return true;
        }

        private static bool? GetNullCompareResult(
            IMethodScopeConverter converter,
            TypeReference typeReference,
            BinaryOperator binaryOperator)
        {
            if (typeReference.IsValueOrEnum()
                && !typeReference.Resolve().IsSameDefinition(converter.ClrKnownReferences.NullableType))
            {
                return binaryOperator == BinaryOperator.Equals
                    ? false
                    : true;
            }

            return null;
        }
    }
}