//-----------------------------------------------------------------------
// <copyright file="SwitchStatementConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.StatementsConverter
{
    using NScript.CLR;
    using NScript.CLR.AST;
    using NScript.Converter.ExpressionsConverter;
    using NScript.Converter.TypeSystemConverter;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Definition for SwitchStatementConverter
    /// </summary>
    public static class SwitchStatementConverter
    {
        public static JST.Statement Convert(
            IMethodScopeConverter converter,
            SwitchStatement statement)
        {
            var conversionVariant = GetSwitchConversionVariant(statement);
            var (jsSwitchValue, reusableSwitchValue) = ConvertSwitchValue(
                converter,
                statement,
                conversionVariant);

            converter.PushScopeBlock(statement);

            var caseBlocks = new List<(List<JST.Expression>, JST.Statement)>();

            foreach (var keyValuePair in statement.CaseBlocks)
            {
                List<JST.Expression> cases = new(keyValuePair.cases.Count);

                for (int literalIndex = 0; literalIndex < keyValuePair.cases.Count; literalIndex++)
                {
                    if (keyValuePair.cases[literalIndex] != null)
                    {
                        cases.Add(
                            Convert(
                                converter,
                                keyValuePair.cases[literalIndex],
                                reusableSwitchValue,
                                statement.SwitchValue,
                                conversionVariant));
                    }
                    else
                    {
                        cases.Add(null);
                    }
                }

                caseBlocks.Add(
                        (cases,
                        StatementConverterBase.Convert(
                            converter,
                            keyValuePair.block)));
            }

            var result = ScopeBlockConverter.DeclareCaptured(
                converter,
                statement,
                new JST.SwitchBlockStatement(
                    statement.Location,
                    converter.Scope,
                    jsSwitchValue,
                    caseBlocks));
            converter.PopScopeBlock();
            return result;
        }

        private static JST.Expression Convert(
            IMethodScopeConverter converter,
            Pattern label,
            JST.Expression reusableSwitchValue,
            Expression switchValue,
            ConversionVariant conversionVariant)
        {
            switch (label)
            {
                case ConstantPattern ccl when conversionVariant == ConversionVariant.RegularSwitchValue:
                    return ExpressionConverterBase.Convert(converter, ccl.ConstantExpression);

                case ConstantPattern ccl:
                    return PatternMatcher.LowerConstant(converter, ccl, reusableSwitchValue, switchValue.ResultType, looseEquals: true);

                default:
                    // A `?:` or `??` value reports the type of one side, so a reference type is tested at run time.
                    var switchValueType = switchValue.ResultType;
                    var condition = PatternMatcher.LowerToCondition(
                        converter,
                        label,
                        reusableSwitchValue,
                        switchValueType.IsValueOrEnum() || switchValueType.IsGenericParameter ? switchValueType : null,
                        looseEquals: true);

                    // `switch (true)` compares with ===, so the label must be a real boolean.
                    return IsBoolean(condition)
                        ? condition
                        : new JST.UnaryExpression(
                            null,
                            converter.Scope,
                            JST.UnaryOperator.LogicalNot,
                            new JST.UnaryExpression(
                                null,
                                converter.Scope,
                                JST.UnaryOperator.LogicalNot,
                                condition));
            }
        }

        private static bool IsBoolean(JST.Expression expression) => expression switch
        {
            JST.BooleanLiteralExpression => true,
            JST.UnaryExpression unary => unary.Operator == JST.UnaryOperator.LogicalNot,
            JST.BinaryExpression binary => binary.Operator switch
            {
                JST.BinaryOperator.LogicalAnd or JST.BinaryOperator.LogicalOr
                    => IsBoolean(binary.Left) && IsBoolean(binary.Right),
                JST.BinaryOperator.Equals or JST.BinaryOperator.NotEquals
                    or JST.BinaryOperator.StrictEquals or JST.BinaryOperator.StrictNotEquals
                    or JST.BinaryOperator.LessThan or JST.BinaryOperator.LessThanOrEqual
                    or JST.BinaryOperator.GreaterThan or JST.BinaryOperator.GreaterThanOrEqual => true,
                _ => false,
            },
            _ => false,
        };

        private enum ConversionVariant
        {
            BooleanSwitchValue,
            RegularSwitchValue
        }

        private static (JST.Expression, JST.Expression) ConvertSwitchValue(
            IMethodScopeConverter converter,
            SwitchStatement statement,
            ConversionVariant conversionVariant)
        {
            var switchValue = statement.SwitchValue;
            var jsSwitchValue = ExpressionConverterBase.Convert(converter, switchValue);

            if (conversionVariant == ConversionVariant.RegularSwitchValue)
            {
                // JS: switch(12), switch(o), switch(f()), etc.
                jsSwitchValue = PatternMatcher.LegacySwitchValue(converter, statement, jsSwitchValue);
                return (jsSwitchValue, jsSwitchValue);
            }

            var shouldRequireTempVariable = switchValue switch
            {
                LiteralExpression => false,
                // A guard could reassign the variable.
                VariableReference => statement.CaseBlocks.Any(cb => cb.cases.Any(PatternMatcher.HasGuard)),
                _ => true
            };

            JST.Expression reusableSwitchValue;
            if (shouldRequireTempVariable)
            {
                var tempVarExpr = new JST.IdentifierExpression(converter.GetTempVariable(), converter.Scope);
                var assignmentExpr = new JST.BinaryExpression(switchValue.Location, converter.Scope, JST.BinaryOperator.Assignment, tempVarExpr, jsSwitchValue);

                // JS: switch(temp0 = switchValue, true)
                jsSwitchValue = new JST.ExpressionsList(
                    switchValue.Location,
                    converter.Scope,
                    new JST.Expression[]
                    {
                        assignmentExpr, new JST.BooleanLiteralExpression(converter.Scope, true)
                    });

                reusableSwitchValue = tempVarExpr;
            }
            else
            {
                reusableSwitchValue = jsSwitchValue;
                // JS: switch(true)
                jsSwitchValue = new JST.BooleanLiteralExpression(converter.Scope, true);
            }

            return (jsSwitchValue, reusableSwitchValue);
        }

        private static ConversionVariant GetSwitchConversionVariant(SwitchStatement statement)
        {
            // A JS switch compares with ===, which never matches a box.
            return statement.CaseBlocks
                .SelectMany(cb => cb.cases)
                .Any(cs => cs != null
                    && (cs is not ConstantPattern constant
                        || PatternMatcher.NeedsBoxTest(constant, statement.SwitchValue.ResultType)))
                    ? ConversionVariant.BooleanSwitchValue
                    : ConversionVariant.RegularSwitchValue;
        }
    }
}