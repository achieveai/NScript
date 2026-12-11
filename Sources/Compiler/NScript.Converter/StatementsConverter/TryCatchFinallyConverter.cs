//-----------------------------------------------------------------------
// <copyright file="TryCatchFinallyConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.StatementsConverter
{
    using System.Collections.Generic;
    using System.Linq;
    using NScript.CLR.AST;
    using NScript.Converter.TypeSystemConverter;
    using NScript.Converter.ExpressionsConverter;
    using Mono.Cecil;

    /// <summary>
    /// Definition for TryCatchFinallyConverter
    /// </summary>
    public static class TryCatchFinallyConverter
    {
        /// <summary>
        /// The catch blocks being converted, innermost first: `throw;` throws what the innermost caught.
        /// </summary>
        [System.ThreadStatic]
        private static Stack<CatchFrame> catchFrames;

        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="statement">The statement.</param>
        /// <returns>Try -catch-finally block.</returns>
        public static JST.Statement Convert(
            IMethodScopeConverter converter,
            TryCatchFinally statement)
        {
            var catchBlocks = statement.Handlers.Where(handler => handler.IsCatchBlock).ToList();
            JST.CatchHandler catchHandler = catchBlocks.Count == 0
                ? null
                : catchBlocks.Count == 1 && catchBlocks[0].Filter == null
                    ? TryCatchFinallyConverter.ConvertCatchHandler(converter, catchBlocks[0])
                    : TryCatchFinallyConverter.ConvertCatchChain(converter, catchBlocks);
            JST.ScopeBlock finallyBlock = null;

            if (!statement.Handlers[statement.Handlers.Count - 1].IsCatchBlock)
            {
                finallyBlock = TryCatchFinallyConverter.ToScopeBlock(
                    converter,
                    ScopeBlockConverter.Convert(
                        converter,
                        statement.Handlers[statement.Handlers.Count - 1].Block));
            }

            JST.ScopeBlock tryBlock = TryCatchFinallyConverter.ToScopeBlock(
                converter,
                StatementConverterBase.Convert(
                    converter,
                    statement.TryBlock));

            return new JST.TryCatchFinalyBlock(
                converter.Scope,
                tryBlock,
                catchHandler,
                finallyBlock,
                statement.Location);
        }

        /// <summary>
        /// Wraps a converted body in the block JavaScript requires. A body with nothing in it,
        /// such as a sole dropped call, converts to null and becomes an empty block.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="statement">The converted body, or null when it is empty.</param>
        /// <returns>The body as a scope block.</returns>
        private static JST.ScopeBlock ToScopeBlock(
            IMethodScopeConverter converter,
            JST.Statement statement)
        {
            if (statement is JST.ScopeBlock block)
            {
                return block;
            }

            var statements = new List<JST.Statement>();
            if (statement == null)
            {
                return new JST.ScopeBlock(null, converter.Scope, statements);
            }

            statements.Add(statement);
            return new JST.ScopeBlock(statement.Location, statement.Scope, statements);
        }

        /// <summary>
        /// Converts the catch handler.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="handler">The handler.</param>
        /// <returns>Catch handler</returns>
        private static JST.CatchHandler ConvertCatchHandler(
            IMethodScopeConverter converter,
            HandlerBlock handler)
        {
            JST.IdentifierExpression catchVariable = null;

            converter.PushScopeBlock(handler.Block);
            try
            {
                if (handler.CatchVariable != null)
                {
                    catchVariable = (JST.IdentifierExpression)ExpressionConverterBase.Convert(
                        converter,
                        handler.CatchVariable);
                }
                else
                {
                    catchVariable =
                        new JST.IdentifierExpression(
                            converter.GetTempVariable(),
                            converter.Scope);
                }

                // A catch with no variable rethrows its own parameter; one with a variable keeps a copy,
                // as the block may assign the variable.
                var frame = new CatchFrame
                {
                    Caught = handler.CatchVariable == null ? catchVariable.Identifier : null
                };

                (TryCatchFinallyConverter.catchFrames ??= new Stack<CatchFrame>()).Push(frame);
                JST.ScopeBlock catchBlock;
                try
                {
                    // The catch clause declares its variable afresh each time, so the block does not.
                    catchBlock = TryCatchFinallyConverter.ToScopeBlock(
                        converter,
                        ScopeBlockConverter.Convert(
                            converter,
                            handler.Block,
                            handler.CatchVariable?.Variable as LocalVariable));
                }
                finally
                {
                    TryCatchFinallyConverter.catchFrames.Pop();
                }

                if (frame.Caught != null && handler.CatchVariable != null)
                {
                    var statements = new List<JST.Statement>
                    {
                        new JST.ExpressionStatement(
                            handler.Location,
                            converter.Scope,
                            new JST.BinaryExpression(
                                handler.Location,
                                converter.Scope,
                                JST.BinaryOperator.Assignment,
                                new JST.IdentifierExpression(frame.Caught, converter.Scope),
                                catchVariable))
                    };

                    statements.AddRange(catchBlock.Statements);
                    catchBlock = new JST.ScopeBlock(catchBlock.Location, catchBlock.Scope, statements);
                }

                if (TryCatchFinallyConverter.HasTypeTest(converter, handler.CatchType))
                {
                    List<JST.Statement> statements = new List<JST.Statement>
                    {
                        TryCatchFinallyConverter.CreateTypeTest(converter, handler, catchVariable)
                    };

                    statements.AddRange(catchBlock.Statements);
                    catchBlock = new JST.ScopeBlock(catchBlock.Location, catchBlock.Scope, statements);
                }

                return new JST.CatchHandler(
                    converter.Scope,
                    catchVariable,
                    catchBlock,
                    handler.Location);
            }
            finally
            {
                converter.PopScopeBlock();
            }
        }

        /// <summary>
        /// Converts several catch blocks, or one with a `when` filter, to one JS catch. Its parameter takes
        /// the caught value, and `if` / `else` give it to the first block whose type it has and whose
        /// filter is true; no match throws it again:
        /// <c>catch (t) { if (t instanceof A) { a = t; ... } else { m = false; if (t instanceof B) { try { m = (b = t, f(b)); } catch (x) { } } if (m) { ... } else throw t; } }</c>.
        /// A filter that throws is false, as in .NET, and the caught value goes on to the later blocks.
        /// A block with no type test and no filter (<c>Exception</c>, or a type with no run-time type)
        /// takes everything, so the blocks after it never run. Each block declares the locals a lambda
        /// captures with `let` before its test. A filtered block's `let`s scope only that block, and the
        /// later blocks follow it under <c>if (!m)</c>: a lambda a false filter made keeps its own variable.
        /// Unlike .NET, a filter runs after the finally blocks inside the try.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="handlers">The catch blocks, in order.</param>
        /// <returns>The catch handler.</returns>
        private static JST.CatchHandler ConvertCatchChain(
            IMethodScopeConverter converter,
            IList<HandlerBlock> handlers)
        {
            // Never released: it is the catch parameter, and every `throw;` in the blocks throws it.
            var caught = converter.GetTempVariable();
            // Whether the filter being tested took the value. Taken before the blocks are converted, so no
            // code in them uses it: `if (!m)` reads it after the block has run.
            JST.IIdentifier matched = handlers.Any(handler => handler.Filter != null) ? converter.GetTempVariable() : null;
            JST.IIdentifier ignored = matched != null ? converter.GetTempVariable() : null;
            var arms = new List<(JST.Expression test, JST.Expression filter, List<JST.IIdentifier> captured, JST.ScopeBlock body)>();
            (TryCatchFinallyConverter.catchFrames ??= new Stack<CatchFrame>()).Push(new CatchFrame { Caught = caught });
            try
            {
                foreach (var handler in handlers)
                {
                    converter.PushScopeBlock(handler.Block);
                    try
                    {
                        var statements = new List<JST.Statement>();
                        var captured = new List<JST.IIdentifier>();
                        JST.Expression bind = null;

                        // The filter may set a local a lambda in the block captures (`when (e is A a)`), so every
                        // captured local of the block gets its `let` before the test, not at the start of the block.
                        foreach (var local in handler.Block.LocalVariables.Where(local => local.IsHoisted))
                        {
                            var identifier = converter.ResolveLocal(local.Name);
                            if (!captured.Contains(identifier))
                            {
                                captured.Add(identifier);
                            }
                        }

                        if (handler.CatchVariable != null)
                        {
                            var variable = (JST.IdentifierExpression)ExpressionConverterBase.Convert(
                                converter,
                                handler.CatchVariable);

                            // A variable a lambda captures gets a `let` for each catch, before the test.
                            if (handler.CatchVariable.Variable is LocalVariable { IsHoisted: true }
                                && !captured.Contains(variable.Identifier))
                            {
                                captured.Add(variable.Identifier);
                            }

                            bind = new JST.BinaryExpression(
                                handler.Location,
                                converter.Scope,
                                JST.BinaryOperator.Assignment,
                                variable,
                                new JST.IdentifierExpression(caught, converter.Scope));
                        }

                        JST.Expression test = TryCatchFinallyConverter.HasTypeTest(converter, handler.CatchType)
                            ? TryCatchFinallyConverter.CreateIsInstance(
                                converter,
                                handler,
                                new JST.IdentifierExpression(caught, converter.Scope))
                            : null;

                        // The filter reads the variable, so it sets it first: `(a = t, filter)`.
                        JST.Expression filter = null;
                        if (handler.Filter != null)
                        {
                            filter = ExpressionConverterBase.Convert(converter, handler.Filter);
                            if (bind != null)
                            {
                                filter = new JST.ExpressionsList(handler.Location, converter.Scope, bind, filter);
                            }
                        }
                        else if (bind != null)
                        {
                            statements.Add(new JST.ExpressionStatement(handler.Location, converter.Scope, bind));
                        }

                        statements.AddRange(TryCatchFinallyConverter.ToScopeBlock(
                            converter,
                            ScopeBlockConverter.Convert(converter, handler.Block, _ => false)).Statements);

                        arms.Add((test, filter, captured, new JST.ScopeBlock(handler.Location, converter.Scope, statements)));
                    }
                    finally
                    {
                        converter.PopScopeBlock();
                    }
                }
            }
            finally
            {
                TryCatchFinallyConverter.catchFrames.Pop();
            }

            // Built from the last block up; a block with no test and no filter ends the chain.
            var last = handlers[handlers.Count - 1];
            JST.ScopeBlock chain = new JST.ScopeBlock(
                last.Location,
                converter.Scope,
                new List<JST.Statement>
                {
                    new JST.ThrowStatement(
                        last.Location,
                        converter.Scope,
                        new JST.IdentifierExpression(caught, converter.Scope),
                        true)
                });
            for (int index = arms.Count - 1; index >= 0; index--)
            {
                var arm = arms[index];
                var location = handlers[index].Location;
                var statements = new List<JST.Statement>();
                if (arm.captured.Count > 0)
                {
                    statements.Add(new JST.VarInitializerStatement(
                        null,
                        converter.Scope,
                        arm.captured
                            .Select(identifier => (JST.Expression)new JST.IdentifierExpression(identifier, converter.Scope))
                            .ToList(),
                        true));
                }

                if (arm.filter == null)
                {
                    if (arm.test == null)
                    {
                        statements.AddRange(arm.body.Statements);
                    }
                    else
                    {
                        statements.Add(new JST.IfBlockStatement(location, converter.Scope, arm.test, arm.body, chain));
                    }

                    chain = new JST.ScopeBlock(location, converter.Scope, statements);
                    continue;
                }

                // `m = false; if (test) { try { m = (a = t, filter); } catch (x) { } }`: a filter that throws is false.
                JST.Statement runFilter = new JST.TryCatchFinalyBlock(
                    converter.Scope,
                    new JST.ScopeBlock(
                        location,
                        converter.Scope,
                        new List<JST.Statement>
                        {
                            TryCatchFinallyConverter.CreateAssignment(converter, location, matched, arm.filter)
                        }),
                    new JST.CatchHandler(
                        converter.Scope,
                        new JST.IdentifierExpression(ignored, converter.Scope),
                        new JST.ScopeBlock(location, converter.Scope, new List<JST.Statement>()),
                        location),
                    null,
                    location);
                if (arm.test != null)
                {
                    runFilter = new JST.IfBlockStatement(
                        location,
                        converter.Scope,
                        arm.test,
                        new JST.ScopeBlock(location, converter.Scope, new List<JST.Statement> { runFilter }),
                        null);
                }

                statements.Add(TryCatchFinallyConverter.CreateAssignment(
                    converter,
                    location,
                    matched,
                    new JST.BooleanLiteralExpression(converter.Scope, false)));
                statements.Add(runFilter);
                if (arm.captured.Count == 0)
                {
                    statements.Add(new JST.IfBlockStatement(
                        location,
                        converter.Scope,
                        new JST.IdentifierExpression(matched, converter.Scope),
                        arm.body,
                        chain));
                    chain = new JST.ScopeBlock(location, converter.Scope, statements);
                    continue;
                }

                // The later blocks are outside this block's `let`s, so they get variables of their own:
                // `{ let a; m = false; ...; if (m) { ... } } if (!m) { ... }`.
                statements.Add(new JST.IfBlockStatement(
                    location,
                    converter.Scope,
                    new JST.IdentifierExpression(matched, converter.Scope),
                    arm.body,
                    null));
                chain = new JST.ScopeBlock(
                    location,
                    converter.Scope,
                    new List<JST.Statement>
                    {
                        new JST.ScopeBlock(location, converter.Scope, statements),
                        new JST.IfBlockStatement(
                            location,
                            converter.Scope,
                            new JST.UnaryExpression(
                                location,
                                converter.Scope,
                                JST.UnaryOperator.LogicalNot,
                                new JST.IdentifierExpression(matched, converter.Scope)),
                            chain,
                            null)
                    });
            }

            if (matched != null)
            {
                converter.ReleaseTempVariable(matched);
                converter.ReleaseTempVariable(ignored);
            }

            return new JST.CatchHandler(
                converter.Scope,
                new JST.IdentifierExpression(caught, converter.Scope),
                chain,
                handlers[0].Location);
        }

        /// <summary>
        /// Creates `variable = value;`.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="location">The location of the statement.</param>
        /// <param name="variable">The variable.</param>
        /// <param name="value">The value.</param>
        /// <returns>The assignment statement.</returns>
        private static JST.Statement CreateAssignment(
            IMethodScopeConverter converter,
            NScript.Utils.Location location,
            JST.IIdentifier variable,
            JST.Expression value)
            => new JST.ExpressionStatement(
                location,
                converter.Scope,
                new JST.BinaryExpression(
                    location,
                    converter.Scope,
                    JST.BinaryOperator.Assignment,
                    new JST.IdentifierExpression(variable, converter.Scope),
                    value));

        /// <summary>
        /// Creates `throw;`: it throws again the value the innermost catch caught, even when the block
        /// has assigned the catch variable since.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="location">The location of the statement.</param>
        /// <returns>The throw statement.</returns>
        internal static JST.Statement CreateRethrow(
            IMethodScopeConverter converter,
            NScript.Utils.Location location)
        {
            if (TryCatchFinallyConverter.catchFrames == null || TryCatchFinallyConverter.catchFrames.Count == 0)
            {
                throw new System.InvalidOperationException("`throw;` outside a catch block");
            }

            // Never released: a catch around this one may still hold its own copy.
            var frame = TryCatchFinallyConverter.catchFrames.Peek();
            frame.Caught ??= converter.GetTempVariable();
            return new JST.ThrowStatement(
                location,
                converter.Scope,
                new JST.IdentifierExpression(frame.Caught, converter.Scope),
                writeOnNewLine: true);
        }

        /// <summary>
        /// Determines whether the catch takes only some values. Exception, like every type without
        /// a run-time type of its own, takes everything: JavaScript can throw any value.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="catchType">Type of the catch.</param>
        /// <returns>true if the caught value has to be tested.</returns>
        private static bool HasTypeTest(
            IMethodScopeConverter converter,
            TypeReference catchType)
        {
            // A generic parameter has no definition; its type is tested at run time.
            TypeDefinition typeDefinition = catchType.Resolve();
            return !converter.RuntimeManager.Context.IsExtended(typeDefinition)
                && !TryCatchFinallyConverter.UsesIgnoredArgument(converter, catchType)
                && (typeDefinition == null
                    || !converter.RuntimeManager.Context.IsPsudoType(typeDefinition));
        }

        /// <summary>
        /// Determines whether the type depends on a type argument that is not passed at run time.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="type">The type.</param>
        /// <returns>true if the type is not known at run time.</returns>
        private static bool UsesIgnoredArgument(
            IMethodScopeConverter converter,
            TypeReference type)
            => type is GenericParameter parameter
                ? parameter.Owner is MethodReference method
                    && !converter.RuntimeManager.Context.HasGenericArguments(method)
                : type is GenericInstanceType instance
                    && instance.GenericArguments.Any(
                        argument => TryCatchFinallyConverter.UsesIgnoredArgument(converter, argument));

        /// <summary>
        /// Creates the statement that throws the caught value again when it is not of the catch type.
        /// An exception class, or the class a type parameter stands for, is tested with instanceof alone, which
        /// reads only prototypes: any value can be thrown, and reading its constructor could throw, or name the
        /// class without being one. A type parameter that stands for Exception takes everything, as
        /// <c>catch (Exception)</c> does.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="handler">The handler.</param>
        /// <param name="catchVariable">The catch variable.</param>
        /// <returns>The test statement.</returns>
        private static JST.Statement CreateTypeTest(
            IMethodScopeConverter converter,
            HandlerBlock handler,
            JST.IdentifierExpression catchVariable)
            => new JST.IfBlockStatement(
                handler.Location,
                converter.Scope,
                new JST.UnaryExpression(
                    handler.Location,
                    converter.Scope,
                    JST.UnaryOperator.LogicalNot,
                    TryCatchFinallyConverter.CreateIsInstance(converter, handler, catchVariable)),
                new JST.ScopeBlock(
                    handler.Location,
                    converter.Scope,
                    new List<JST.Statement>
                    {
                        new JST.ThrowStatement(handler.Location, converter.Scope, catchVariable, true)
                    }),
                null);

        /// <summary>
        /// Creates the test that the caught value has the catch type. An exception class, or the class
        /// a type parameter stands for, is tested with instanceof alone (see <see cref="CreateTypeTest"/>).
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="handler">The handler.</param>
        /// <param name="value">The caught value.</param>
        /// <returns>The test.</returns>
        private static JST.Expression CreateIsInstance(
            IMethodScopeConverter converter,
            HandlerBlock handler,
            JST.Expression value)
        {
            JST.Expression catchType = JST.IdentifierExpression.Create(
                handler.Location,
                converter.Scope,
                converter.Resolve(handler.CatchType));
            JST.Expression isInstance = new JST.BinaryExpression(
                handler.Location,
                converter.Scope,
                JST.BinaryOperator.InstanceOf,
                value,
                catchType);
            if (handler.CatchType is GenericParameter)
            {
                isInstance = new JST.BinaryExpression(
                    handler.Location,
                    converter.Scope,
                    JST.BinaryOperator.LogicalOr,
                    new JST.BinaryExpression(
                        handler.Location,
                        converter.Scope,
                        JST.BinaryOperator.StrictEquals,
                        JST.IdentifierExpression.Create(handler.Location, converter.Scope, converter.Resolve(handler.CatchType)),
                        JST.IdentifierExpression.Create(
                            handler.Location,
                            converter.Scope,
                            converter.Resolve(converter.ClrKnownReferences.Exception))),
                    isInstance);
            }

            return isInstance;
        }

        /// <summary>
        /// A catch block being converted.
        /// </summary>
        private sealed class CatchFrame
        {
            /// <summary>
            /// Gets or sets the variable that holds the caught value, or null until a `throw;` needs one.
            /// </summary>
            public JST.IIdentifier Caught { get; set; }
        }
    }
}
