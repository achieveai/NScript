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
            => ScopeBlockConverter.Convert(converter, scopeBlock, (LocalVariable)null);

        /// <summary>
        /// Converts the specified converter. <paramref name="freshVariable"/> is declared by the
        /// statement that owns the block, once for each run (a catch variable), so it gets no `let`.
        /// </summary>
        internal static JST.Statement Convert(
            IMethodScopeConverter converter,
            ScopeBlock scopeBlock,
            LocalVariable freshVariable)
            => ScopeBlockConverter.Convert(
                converter,
                scopeBlock,
                variable => !ReferenceEquals(variable, freshVariable));

        /// <summary>
        /// Converts the specified converter, giving a `let` only to the captured locals
        /// <paramref name="declaredHere"/> accepts; the statement that owns the block declares the others.
        /// </summary>
        internal static JST.Statement Convert(
            IMethodScopeConverter converter,
            ScopeBlock scopeBlock,
            Func<LocalVariable, bool> declaredHere)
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
                        declaredHere);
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
            var declaration = ScopeBlockConverter.DeclareCaptured(
                converter,
                scopeBlock.LocalVariables.Where(variable => filter == null || filter(variable)));
            if (declaration == null)
            {
                return statement;
            }

            var statements = new List<JST.Statement> { declaration };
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
        /// `let` for the variables a lambda captures, or null when it captures none. A loop puts it
        /// in its head for the variables its condition declares: JS gives each run its own (N20).
        /// </summary>
        internal static JST.VarInitializerStatement DeclareCaptured(
            IMethodScopeConverter converter,
            IEnumerable<LocalVariable> variables)
        {
            var declared = variables
                .Where(variable => variable.IsHoisted)
                .Select(variable => converter.ResolveLocal(variable.Name))
                .Distinct()
                .Select(identifier => (JST.Expression)new JST.IdentifierExpression(identifier, converter.Scope))
                .ToList();
            return declared.Count == 0
                ? null
                : new JST.VarInitializerStatement(null, converter.Scope, declared, true);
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
