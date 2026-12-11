//-----------------------------------------------------------------------
// <copyright file="JumpStatementConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.StatementsConverter
{
    using System.Collections.Generic;
    using NScript.CLR.AST;
    using NScript.Converter.TypeSystemConverter;

    /// <summary>
    /// Definition for JumpStatementConverter
    /// </summary>
    public static class JumpStatementConverter
    {
        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="statement">The statement.</param>
        /// <returns>IfBlockStatement</returns>
        public static JST.Statement Convert(
            IMethodScopeConverter converter,
            BreakStatement statement)
        {
            return new JST.BreakStatement(
                statement.Location,
                converter.Scope);
        }

        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="statement">The statement.</param>
        /// <returns>The continue, after a copy of its loop's iterator when the body runs it (#179).</returns>
        public static JST.Statement Convert(
            IMethodScopeConverter converter,
            ContinueStatement statement)
        {
            JST.Statement jump = new JST.ContinueStatement(
                statement.Location,
                converter.Scope);
            var iterator = ForLoopConverter.ContinueIterator(converter);
            return iterator == null
                ? jump
                : ForLoopConverter.Join(converter, statement.Location, iterator, jump);
        }
    }
}
