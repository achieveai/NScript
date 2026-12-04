//-----------------------------------------------------------------------
// <copyright file="ScopeBlockConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.StatementsConverter
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using NScript.CLR.AST;
    using NScript.Converter.TypeSystemConverter;

    /// <summary>
    /// Definition for ScopeBlockConverter
    /// </summary>
    public static class ScopeBlockConverter
    {
        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="scopeBlock">The scope block.</param>
        /// <returns>Statement block for given scope block.</returns>
        public static JST.Statement Convert(
            IMethodScopeConverter converter,
            ScopeBlock scopeBlock)
            => ScopeBlockConverter.Convert(converter, scopeBlock, null);

        /// <summary>
        /// Converts the specified converter. <paramref name="freshVariable"/> is declared by the
        /// statement that owns the block, once for each run (a catch variable), so it gets no `let`.
        /// </summary>
        internal static JST.Statement Convert(
            IMethodScopeConverter converter,
            ScopeBlock scopeBlock,
            LocalVariable freshVariable)
        {
            converter.PushScopeBlock(scopeBlock);
            try
            {
                if (scopeBlock is ScopeBlock
                    && scopeBlock.GetType() == typeof(ScopeBlock))
                {
                    return ScopeBlockConverter.DeclareCaptured(
                        converter,
                        scopeBlock,
                        ScopeBlockConverter.Convert(converter, (ExplicitBlock)scopeBlock),
                        variable => !ReferenceEquals(variable, freshVariable));
                }
                else
                {
                    return StatementConverterBase.Convert(converter, scopeBlock);
                }
            }
            finally
            {
                converter.PopScopeBlock();
            }
        }

        /// <summary>
        /// JS gives a function one `var` per name, so every lambda made in a loop or block would
        /// share one variable. A local a lambda captures is declared with `let` at the start of
        /// its block, which gives each run of the block a variable of its own, as C# does.
        /// </summary>
        internal static JST.Statement DeclareCaptured(
            IMethodScopeConverter converter,
            ScopeBlock scopeBlock,
            JST.Statement statement,
            Func<LocalVariable, bool> filter = null)
        {
            var declared = scopeBlock.LocalVariables
                .Where(variable => variable.IsHoisted && (filter == null || filter(variable)))
                .Select(variable => converter.ResolveLocal(variable.Name))
                .Distinct()
                .Select(identifier => (JST.Expression)new JST.IdentifierExpression(identifier, converter.Scope))
                .ToList();
            if (declared.Count == 0)
            {
                return statement;
            }

            var statements = new List<JST.Statement> { new JST.VarInitializerStatement(null, converter.Scope, declared, true) };
            if (statement != null && statement.GetType() == typeof(JST.ScopeBlock))
            {
                statements.AddRange(((JST.ScopeBlock)statement).Statements);
            }
            else if (statement != null)
            {
                statements.Add(statement);
            }

            return new JST.ScopeBlock(scopeBlock.Location, converter.Scope, statements);
        }

        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="explicitBlock">The scope block.</param>
        /// <returns>Statement block for given scope block.</returns>
        public static JST.Statement Convert(
            IMethodScopeConverter converter,
            ExplicitBlock explicitBlock)
        {
            if (explicitBlock.Statements.Count > 1)
            {
                List<JST.Statement> statements = new List<JST.Statement>();

                foreach (var statement in explicitBlock.Statements)
                {
                    statements.Add(
                        StatementConverterBase.Convert(
                            converter,
                            statement));
                }

                return new JST.ScopeBlock(
                    explicitBlock.Location,
                    converter.Scope,
                    statements);
            }

            if (explicitBlock.Statements.Count == 1)
            {
                return StatementConverterBase.Convert(converter, (Statement)explicitBlock.Statements[0]);
            }

            return null;
        }
    }
}
