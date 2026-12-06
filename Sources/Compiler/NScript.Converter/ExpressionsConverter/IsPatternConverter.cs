using NScript.CLR.AST;
using NScript.Converter.TypeSystemConverter;
using System.Collections.Generic;

namespace NScript.Converter.ExpressionsConverter
{
    public static class IsPatternConverter
    {
        public static JST.Expression Convert(IMethodScopeConverter converter, IsPatternExpression isPattern)
        {
            var lhs = ExpressionConverterBase.Convert(converter, isPattern.Lhs);

            // Binary (and/or) patterns reference the scrutinee in both branches, a relational
            // pattern may test it for null first, and a discard does not read it at all.
            // Reusing a JST node with side effects would emit it twice and re-evaluate.
            // Mirror SwitchExpressionConverter: hoist non-trivial scrutinees to a temp.
            var lhsNeedsHoisting =
                NeedsHoisting(isPattern.Pattern)
                && !(isPattern.Lhs is VariableReference || isPattern.Lhs is LiteralExpression);

            if (!lhsNeedsHoisting)
            {
                return PatternMatcher.LowerToCondition(
                    converter,
                    isPattern.Pattern,
                    lhs,
                    PatternMatcher.StaticTypeOf(isPattern.Lhs));
            }

            var tmpIdent = JST.IdentifierExpression.Create(
                null,
                converter.Scope,
                new List<JST.IIdentifier> { converter.GetTempVariable() });
            var assign = new JST.BinaryExpression(
                null,
                converter.Scope,
                JST.BinaryOperator.Assignment,
                tmpIdent,
                lhs);
            var condition = PatternMatcher.LowerToCondition(
                converter,
                isPattern.Pattern,
                tmpIdent,
                PatternMatcher.StaticTypeOf(isPattern.Lhs));

            return new JST.ExpressionsList(null, converter.Scope, assign, condition);
        }

        private static bool NeedsHoisting(Pattern pattern) => pattern switch
        {
            // `_ and var x` is `var x`.
            BinaryPattern { Disjunction: false, Left: DiscardPattern } b => NeedsHoisting(b.Right),
            BinaryPattern _ => true,
            RelationalPattern _ => true,
            DiscardPattern _ => true,
            NegatedPattern n => NeedsHoisting(n.Inner),
            _ => false,
        };
    }
}
