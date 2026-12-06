//-----------------------------------------------------------------------
// <copyright file="DelegateMethodConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.ExpressionsConverter
{
    using System.Collections.Generic;
    using NScript.CLR.AST;
    using NScript.Converter.TypeSystemConverter;
    using Mono.Cecil;
    using NScript.CLR;

    /// <summary>
    /// Definition for DelegateMethodConverter
    /// </summary>
    public static class DelegateMethodConverter
    {
        /// <summary>
        /// Converts the specified converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="expression">The expression.</param>
        /// <returns>Expression for creating delegate.</returns>
        public static JST.Expression Convert(
            IMethodScopeConverter converter,
            DelegateMethodExpression expression)
        {
            List<JST.Expression> genericArguments = new List<JST.Expression>();
            var location = expression.Location;

            // As a direct call does, an [IgnoreGenericArguments] method gets no type arguments (O19).
            bool passesGenericArguments = expression.Method.MethodReference.IsGenericInstance
                && converter.RuntimeManager.Context.HasGenericArguments(expression.Method.MethodReference);

            if (passesGenericArguments)
            {
                GenericInstanceMethod genericMethodInstance = (GenericInstanceMethod)expression.Method.MethodReference;
                foreach (var genericType in genericMethodInstance.GenericArguments)
                {
                    genericArguments.Add(
                        JST.IdentifierExpression.Create(
                            location,
                            converter.Scope,
                            converter.Resolve(genericType)));
                }
            }

            if (!expression.Method.MethodReference.HasThis)
            {
                if (passesGenericArguments)
                {
                    List<JST.Expression> args = new List<JST.Expression>();
                    var methodIdentifiers =
                            converter.ResolveStaticMember(expression.Method.MethodReference);

                    // Method name.
                    args.Add(
                        new JST.IdentifierStringExpression(
                            location,
                            converter.Scope,
                            new JST.IdentifierExpression(
                                methodIdentifiers[methodIdentifiers.Count - 1],
                                converter.Scope,
                                location)));

                    // Type reference.
                    args.Add(
                        JST.IdentifierExpression.Create(
                            location,
                            converter.Scope,
                            converter.Resolve(expression.Method.MethodReference.DeclaringType)));

                    // method pointer.
                    args.Add(
                        JST.IdentifierExpression.Create(
                            location,
                            converter.Scope,
                            methodIdentifiers));

                    // generic arguments array.
                    args.Add(
                        new JST.InlineNewArrayInitialization(
                            location,
                            converter.Scope,
                            genericArguments));

                    return MethodCallExpressionConverter.CreateMethodCallExpression(
                        new MethodCallContext(
                            converter.KnownReferences.CreateGenericDelegate,
                            null,
                            converter.Scope),
                        args,
                        converter,
                        converter.RuntimeManager);
                }

                return JST.IdentifierExpression.Create(
                    expression.Location,
                    converter.Scope,
                    converter.ResolveStaticMember(expression.Method.MethodReference));
            }

            bool isVirtualCall = expression.Method is VirtualMethodReferenceExpression;

            JST.Expression objectExpression;
            List<JST.Expression> delegateConverterArgs = new List<JST.Expression>();
            // A live patch bundle binds late, so a patch reaches a handler bound before it.
            MethodReference delegateCreateReference =
                genericArguments.Count > 0
                    ? converter.KnownReferences.CreateGenericDelegate
                    : converter.RuntimeManager.Context.LivePatchHook
                        ? converter.KnownReferences.CreateLateBoundDelegate
                        : converter.KnownReferences.CreateDelegate;

            delegateConverterArgs.Add(
                converter.ResolveMethodSlotName(
                    isVirtualCall
                        ? converter.RuntimeManager.Context.ClrContext.GetBaseSlotForVirtual(expression.Method.MethodReference)
                        : expression.Method.MethodReference,
                    isVirtualCall,
                    converter.Scope));

            if (!isVirtualCall
                && !MethodCallExpressionConverter.IsMethodInstanceCall(
                    expression.Method.MethodReference,
                    converter.RuntimeManager,
                    isVirtualCall))
            {
                switch (expression.Method.LeftExpression)
                {
                    case BoxExpression boxExpr:
                        objectExpression = ExpressionConverterBase.Convert(
                            converter,
                            boxExpr.BoxedExpression);
                        break;
                    default:
                        objectExpression = ExpressionConverterBase.Convert(
                            converter,
                            expression.Method.LeftExpression);
                        break;
                }

                delegateConverterArgs.Add(objectExpression);
                delegateConverterArgs.Add(
                    JST.IdentifierExpression.Create(
                        expression.Location,
                        converter.Scope,
                        converter.ResolveStaticMember(
                            expression.Method.MethodReference)));

                delegateCreateReference = converter.KnownReferences.StaticInstanceCreateDelegate;
            }
            else
            {
                objectExpression = ExpressionConverterBase.Convert(
                    converter,
                    expression.Method.LeftExpression);

                delegateConverterArgs.Add(objectExpression);
            }

            if (genericArguments.Count > 0)
            {
                // method pointer.
                delegateConverterArgs.Add(
                    new JST.IndexExpression(
                        location,
                        converter.Scope,
                        objectExpression,
                        new JST.IdentifierExpression(
                            converter.Resolve(expression.Method.MethodReference),
                            converter.Scope,
                            location)));

                delegateConverterArgs.Add(
                        new JST.InlineNewArrayInitialization(
                            location,
                            converter.Scope,
                            genericArguments));
            }

            return MethodCallExpressionConverter.CreateMethodCallExpression(
                new MethodCallContext(delegateCreateReference, null, converter.Scope),
                delegateConverterArgs,
                converter,
                converter.RuntimeManager);
        }
    }
}