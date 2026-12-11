//-----------------------------------------------------------------------
// <copyright file="ForLoopConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.StatementsConverter
{
    using System.Collections.Generic;
    using System.Linq;
    using NScript.CLR.AST;
    using NScript.Converter.ExpressionsConverter;
    using NScript.Converter.TypeSystemConverter;
    using Mono.Cecil;
    using NScript.CLR;
    using System;

    /// <summary>
    /// Definition for ForLoopConverter
    /// </summary>
    public static class ForLoopConverter
    {
        /// <summary>
        /// The loops being converted, innermost first, each with the iterator a `continue` in its
        /// body runs first: a run-scoped loop's, or null.
        /// </summary>
        [System.ThreadStatic]
        private static Stack<Statement> continueIterators;

        /// <summary>
        /// Converts a loop's body, in which a `continue` runs <paramref name="iterator"/> first.
        /// A nested loop passes null, so a `continue` in it is plain.
        /// </summary>
        internal static T ConvertBody<T>(Statement iterator, Func<T> convert)
        {
            (ForLoopConverter.continueIterators ??= new Stack<Statement>()).Push(iterator);
            try
            {
                return convert();
            }
            finally
            {
                ForLoopConverter.continueIterators.Pop();
            }
        }

        /// <summary>
        /// The statements a `continue` runs before it jumps: a copy of its loop's iterator, or none.
        /// </summary>
        internal static JST.Statement ContinueIterator(IMethodScopeConverter converter)
            => ForLoopConverter.continueIterators?.Count > 0
                ? StatementConverterBase.Convert(converter, ForLoopConverter.continueIterators.Peek())
                : null;

        /// <summary>
        /// The statements of <paramref name="first"/>, then those of <paramref name="last"/>, in one block.
        /// </summary>
        internal static JST.ScopeBlock Join(
            IMethodScopeConverter converter,
            NScript.Utils.Location location,
            JST.Statement first,
            JST.Statement last)
        {
            var statements = new List<JST.Statement>();
            foreach (var statement in new[] { first, last })
            {
                if (statement != null && statement.GetType() == typeof(JST.ScopeBlock))
                {
                    statements.AddRange(((JST.ScopeBlock)statement).Statements);
                }
                else if (statement != null)
                {
                    statements.Add(statement);
                }
            }

            return new JST.ScopeBlock(location, converter.Scope, statements);
        }

        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="forLoop">For loop.</param>
        /// <returns>ForLoop</returns>
        public static JST.Statement Convert(
            IMethodScopeConverter converter,
            ForLoop forLoop)
        {
            converter.PushScopeBlock(forLoop);
            try
            {
                // The variables of a run-scoped loop are its condition's: `let` in the head gives each run its own.
                var runVariables = forLoop.RunScoped
                    ? ScopeBlockConverter.DeclareCaptured(converter, forLoop.LocalVariables)
                    : null;
                var condition = ExpressionConverterBase.Convert(converter, forLoop.Condition);
                var initializer = StatementConverterBase.Convert(converter, forLoop.InitializeStatement);
                var iterator = StatementConverterBase.Convert(converter, forLoop.IncrementStatement);

                // JavaScript gives the next run its copy of v before `for`'s iterator, so a run-scoped
                // loop runs its iterator at the end of the body, and before each `continue` of the loop:
                // `for (let v; condition;) { body; iterator; }`. Unlike C#, a `continue` inside a
                // try runs the iterator inside it: before the finally, and an exception the iterator
                // throws goes to the try's catch, after which the body goes on.
                var bodyRunsIterator = forLoop.RunScoped && iterator != null;
                var body = ForLoopConverter.ConvertBody(
                    bodyRunsIterator ? forLoop.IncrementStatement : null,
                    () => StatementConverterBase.Convert(converter, forLoop.Loop));
                if (bodyRunsIterator)
                {
                    body = ForLoopConverter.Join(converter, forLoop.Loop?.Location ?? forLoop.Location, body, iterator);
                    iterator = null;
                }

                JST.Statement loop = new JST.ForLoop(
                    forLoop.Location,
                    converter.Scope,
                    condition,
                    runVariables ?? initializer,
                    iterator,
                    body);

                // `init; for (let v; condition; ...)`: each run has its own v, as in C#.
                if (runVariables != null && initializer != null)
                {
                    loop = new JST.ScopeBlock(
                        forLoop.Location,
                        converter.Scope,
                        new System.Collections.Generic.List<JST.Statement> { initializer, loop });
                }

                return forLoop.RunScoped
                    ? loop
                    : ScopeBlockConverter.DeclareCaptured(converter, forLoop, loop);
            }
            finally
            {
                converter.PopScopeBlock();
            }
        }

        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="forEachLoop">For each loop.</param>
        /// <returns>Converted foreach loop.</returns>
        public static JST.Statement Convert(
            IMethodScopeConverter converter,
            ForEachLoop forEachLoop)
            => ForLoopConverter.ConvertBody(null, () => ForLoopConverter.ConvertForEach(converter, forEachLoop));

        private static JST.Statement ConvertForEach(
            IMethodScopeConverter converter,
            ForEachLoop forEachLoop)
        {
            converter.PushScopeBlock(forEachLoop);
            try
            {
                if (forEachLoop.Collection.ResultType.FullName == "System.Collections.Dictionary")
                {
                    return ForLoopConverter.ConvertDictionary(
                        converter,
                        forEachLoop);
                }

                // for (enumTemp1 = collection.GetEnumerator(); await enumTemp1.MoveNext();) {
                //      looopVariable = enumTemp1.Current
                // 

                var forLoopInitialization = GetForLoopInitialization(
                    converter,
                    forEachLoop,
                    out var enumeratorTempIdentifierExpr);

                var condition = GetForLoopCondition(
                    converter,
                    enumeratorTempIdentifierExpr,
                    forEachLoop);

                return ScopeBlockConverter.DeclareCaptured(
                    converter,
                    forEachLoop,
                    new JST.ForLoop(
                        forEachLoop.Location,
                        converter.Scope,
                        condition,
                        forLoopInitialization,
                        null,
                        GetScopeBlock(
                            converter,
                            enumeratorTempIdentifierExpr,
                            forEachLoop.Variable,
                            forEachLoop.Scope,
                            forEachLoop)),
                    variable => variable != forEachLoop.Variable);
            }
            finally
            {
                converter.PopScopeBlock();
            }
        }

        private static JST.Statement ConvertDictionary(
            IMethodScopeConverter converter,
            ForEachLoop forEachLoop)
        {
            TypeReference dictionaryEntryTypeReference = converter.KnownReferences.DictionaryEntry;
            PropertyReference keyReference = converter.KnownReferences.DictEntryKey;
            PropertyReference valueReference = converter.KnownReferences.DictEntryValue;

            JST.IIdentifier keyIdentifier = converter.GetTempVariable();
            JST.IIdentifier dictIdentifier = converter.GetTempVariable();

            List<JST.Statement> statements = new List<JST.Statement>();
            JST.ScopeBlock scopeBlock = new JST.ScopeBlock(
                forEachLoop.Scope.Location,
                converter.Scope,
                statements);

            JST.ForInLoop forInLoop = new JST.ForInLoop(
                forEachLoop.Location,
                converter.Scope,
                new JST.BinaryExpression(
                    forEachLoop.Collection.Location,
                    converter.Scope,
                    JST.BinaryOperator.Assignment,
                    new JST.IdentifierExpression(dictIdentifier, converter.Scope),
                    ExpressionConverterBase.Convert(
                        converter,
                        forEachLoop.Collection)),
                new JST.IdentifierExpression(keyIdentifier, converter.Scope),
                scopeBlock);

            // Let's add first statement that initializes dictionaryEntry
            JST.InlineObjectInitializer dictEntry = new JST.InlineObjectInitializer(
                null,
                converter.Scope);

            dictEntry.AddInitializer(
                converter.Resolve(keyReference),
                new JST.IdentifierExpression(keyIdentifier, converter.Scope));

            dictEntry.AddInitializer(
                converter.Resolve(valueReference),
                new JST.IndexExpression(
                    null,
                    converter.Scope,
                    new JST.IdentifierExpression(dictIdentifier, converter.Scope),
                    new JST.IdentifierExpression(keyIdentifier, converter.Scope),
                    true));

            // The variable exists only if the body reads it, and a dropped call may have been
            // the only reader.
            if (forEachLoop.Variable != null)
            {
                JST.Expression initDictEntry = new JST.BinaryExpression(
                    forEachLoop.Collection.Location,
                    converter.Scope,
                    JST.BinaryOperator.Assignment,
                    new JST.IdentifierExpression(
                        converter.ResolveLocal(forEachLoop.Variable.Name),
                        converter.Scope),
                    dictEntry);

                statements.Add(new JST.ExpressionStatement(null, converter.Scope, initDictEntry));
            }

            // The body's own block: its locals resolve, and the ones a lambda captures get `let` (N21).
            var body = ScopeBlockConverter.Convert(converter, forEachLoop.Scope);
            if (body is JST.ScopeBlock bodyBlock && body.GetType() == typeof(JST.ScopeBlock))
            {
                statements.AddRange(bodyBlock.Statements);
            }
            else if (body != null)
            {
                statements.Add(body);
            }

            // Each run has its own entry, as in C#.
            var entryDeclaration = forEachLoop.Variable == null
                ? null
                : ScopeBlockConverter.DeclareCaptured(converter, new[] { forEachLoop.Variable });
            if (entryDeclaration != null)
            {
                statements.Insert(0, entryDeclaration);
            }

            return ScopeBlockConverter.DeclareCaptured(
                converter,
                forEachLoop,
                forInLoop,
                variable => variable != forEachLoop.Variable);
        }

        /// <summary>
        /// Gets the current expression.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="expectedType">The type to unbox to, or null when nothing reads the value.</param>
        /// <param name="enumerator">The enumerator.</param>
        /// <returns></returns>
        private static JST.Expression GetCurrentExpression(
            IMethodScopeConverter converter,
            TypeReference expectedType,
            JST.Expression enumerator,
            ForEachLoop forEachLoop)
        {
            var isAsyncEnumerator = forEachLoop.IsAsync;

            var getCurrentFunc = isAsyncEnumerator
                ? converter.KnownReferences.GetCurrentIAsyncEnumeratorMethod
                : converter.KnownReferences.GetCurrentIEnumeratorMethod;

            if (isAsyncEnumerator)
            {
                getCurrentFunc = getCurrentFunc.FixGenericTypeArguments(forEachLoop.Collection.ResultType);
            }

            JST.Expression rv = new JST.MethodCallExpression(
                enumerator.Location,
                converter.Scope,
                new JST.IndexExpression(
                    enumerator.Location,
                    converter.Scope,
                    enumerator,
                    converter.ResolveVirtualMethod(
                        getCurrentFunc,
                        converter.Scope)),
                ForLoopConverter.InterfaceArguments(converter, getCurrentFunc));

            // Here we can check if genericParameter is restricted to referenceTypes
            // but for now not needed.
            if (!forEachLoop.IsAsync
                && expectedType != null
                && (expectedType.IsValueOrEnum()
                || expectedType.IsGenericParameter))
            {
                rv = MethodCallExpressionConverter.CreateMethodCallExpression(
                    new MethodCallContext(
                        converter.KnownReferences.UnboxMethod,
                        enumerator.Location,
                        converter.Scope),
                    new JST.Expression[]
                    {
                        JST.IdentifierExpression.Create(
                            enumerator.Location,
                            converter.Scope,
                            converter.Resolve(expectedType)),
                        rv
                    },
                    converter,
                    converter.RuntimeManager);
            }

            return rv;
        }

        // The arguments of an enumerator call: none, or the interface type if it is doubled (a class
        // implements IAsyncEnumerable<A> and IAsyncEnumerable<B>, say). The type goes after every
        // parameter, so a doubled call passes their defaults first (GetAsyncEnumerator's token).
        private static List<JST.Expression> InterfaceArguments(IMethodScopeConverter converter, MethodReference method)
        {
            var rv = new List<JST.Expression>();
            MethodCallExpressionConverter.AddInterfaceArgument(rv, method, converter.Scope, converter, converter.RuntimeManager);
            if (rv.Count > 0)
            {
                rv.InsertRange(
                    0,
                    method.Parameters.Select(
                        p => DefaultValueConverter.GetDefaultValue(
                            converter,
                            converter.RuntimeManager,
                            converter.Scope,
                            p.ParameterType)));
            }

            return rv;
        }

        private static JST.Statement GetForLoopInitialization(
            IMethodScopeConverter converter,
            ForEachLoop forEachLoop,
            out JST.IdentifierExpression enumeratorTempIdentifier)
        {
            var getAsyncEnumerator = forEachLoop.IsAsync;

            // TODO: Generic case
            var method = getAsyncEnumerator
                ? converter.KnownReferences.GetAsyncEnumeratorIAsyncEnumerableMethod
                : converter.KnownReferences.GetEnumeratorIEnumerableMethod;

            if (getAsyncEnumerator)
            {
                method = method.FixGenericTypeArguments(forEachLoop.Collection.ResultType);
            }

            enumeratorTempIdentifier = new JST.IdentifierExpression(
                converter.GetTempVariable(),
                converter.Scope);

            JST.ExpressionStatement collectionAssignmentStatement = null;

            var collectionExpr = ExpressionConverterBase.Convert(converter, forEachLoop.Collection);

            if (forEachLoop.Collection is not VariableReference)
            {
                var collectionTempIdentifier= new JST.IdentifierExpression(
                    converter.GetTempVariable(),
                    converter.Scope);

                collectionAssignmentStatement = new JST.ExpressionStatement(
                    null,
                    converter.Scope,
                    new JST.BinaryExpression(
                        null,
                        converter.Scope,
                        JST.BinaryOperator.Assignment,
                        collectionTempIdentifier,
                        collectionExpr));

                collectionExpr = collectionTempIdentifier;
            }

            var enumeratorAssignmentStatement = new JST.ExpressionStatement(
                null,
                converter.Scope,
                new JST.BinaryExpression(
                    null,
                    converter.Scope,
                    JST.BinaryOperator.Assignment,
                    enumeratorTempIdentifier,
                    new JST.MethodCallExpression(
                        forEachLoop.Location,
                        converter.Scope,
                        new JST.IndexExpression(
                            forEachLoop.Location,
                            converter.Scope,
                            collectionExpr,
                            converter.ResolveVirtualMethod(
                                method,
                                converter.Scope)),
                        ForLoopConverter.InterfaceArguments(converter, method))));

            if (collectionAssignmentStatement == null)
            {
                return enumeratorAssignmentStatement;
            }
            else
            {
                return new JST.ScopeBlock(
                    null,
                    converter.Scope,
                    new()
                    {
                    collectionAssignmentStatement,
                    enumeratorAssignmentStatement
                    });
            }
        }

        private static JST.Expression GetForLoopCondition(
            IMethodScopeConverter converter,
            JST.IdentifierExpression enumeratorIdentifier,
            ForEachLoop forEachLoop)
        {
            var method = forEachLoop.IsAsync
                ? converter.KnownReferences.GetMoveNextAsyncIAsyncEnumeratorMethod(
                    forEachLoop.Collection.ResultType)
                : converter.KnownReferences.MoveNextEnumeratorMethod;

            // if (forEachLoop.IsAsync)
            // {
            //     method = method.FixGenericTypeArguments(forEachLoop.Collection.ResultType);
            // }

            JST.Expression rv = new JST.MethodCallExpression(
                forEachLoop.Location,
                converter.Scope,
                new JST.IndexExpression(
                    forEachLoop.Location,
                    converter.Scope,
                    enumeratorIdentifier,
                    converter.ResolveVirtualMethod(
                        method,
                        converter.Scope)),
                ForLoopConverter.InterfaceArguments(converter, method));

            if (forEachLoop.IsAsync)
            {
                // Wrap in an await expression
                rv = new JST.AwaitExpression(forEachLoop.Collection.Location, converter.Scope, rv);
            }

            return rv;
        }

        /// <summary>
        /// Gets the scope block.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="enumerator">The enumerator.</param>
        /// <param name="loopVariable">The loop variable.</param>
        /// <param name="scopeBlock">The scope block.</param>
        /// <returns>Scope block for foreachBlock</returns>
        private static JST.ScopeBlock GetScopeBlock(
            IMethodScopeConverter converter,
            JST.Expression enumerator,
            LocalVariable loopVariable,
            ScopeBlock scopeBlock,
            ForEachLoop forEachLoop)
        {
            JST.Statement block =
                ScopeBlockConverter.Convert(
                    converter,
                    scopeBlock);

            List<JST.Statement> statements = new List<JST.Statement>();
            JST.ScopeBlock returnValue = block as JST.ScopeBlock;

            if (returnValue != null)
            {
                statements.AddRange(returnValue.Statements);
            }
            else if (block != null)
            {
                statements.Add(block);
            }

            // The variable exists only if the body reads it, and a dropped call may have been
            // the only reader. Current still runs: it can have side effects.
            statements.Insert(
                0,
                new JST.ExpressionStatement(
                    enumerator.Location,
                    converter.Scope,
                    loopVariable == null
                        ? GetCurrentExpression(converter, null, enumerator, forEachLoop)
                        : new JST.BinaryExpression(
                            enumerator.Location,
                            converter.Scope,
                            JST.BinaryOperator.Assignment,
                            new JST.IdentifierExpression(
                                converter.ResolveLocal(
                                    loopVariable.Name),
                                converter.Scope),
                            GetCurrentExpression(
                                converter,
                                loopVariable.Type,
                                enumerator,
                                forEachLoop))));

            return (JST.ScopeBlock)ScopeBlockConverter.DeclareCaptured(
                converter,
                forEachLoop,
                new JST.ScopeBlock(
                    scopeBlock.Location,
                    converter.Scope,
                    statements),
                variable => variable == loopVariable);
        }
    }
}