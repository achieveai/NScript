//-----------------------------------------------------------------------
// <copyright file="MethodCallExpressionConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.ExpressionsConverter
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using NScript.CLR;
    using NScript.CLR.AST;
    using NScript.Converter.TypeSystemConverter;
    using NScript.Utils;
    using Mono.Cecil;

    /// <summary>
    /// Definition for MethodCallExpressionConverter
    /// </summary>
    public static class MethodCallExpressionConverter
    {
        /// <summary>
        /// Converts the specified method converter.
        /// </summary>
        /// <param name="methodConverter">The method converter.</param>
        /// <param name="methodCallExpression">The method call expression.</param>
        /// <returns>JST.MethodCallExpression</returns>
        public static JST.Expression Convert(
            IMethodScopeConverter methodConverter,
            MethodCallExpression methodCallExpression)
        {
            if (methodCallExpression.MethodReference is MethodReferenceExpression methodReferenceExpression)
            {
                var converterFunc =
                    MethodCallExpressionConverter.ConverterSpecialMethod(
                        methodConverter.RuntimeManager.Context,
                        methodReferenceExpression.MethodReference);

                if (converterFunc != null)
                {
                    return converterFunc(methodConverter, methodCallExpression);
                }
            }

            if (methodCallExpression.MethodReference is LocalFunctionReference localMethodReferenceExpression)
            {
                return SimpleMethodCallConverter(
                    methodConverter,
                    methodCallExpression.Location,
                    new JST.IdentifierExpression(
                        methodConverter.ResolveLocalFunction(
                            localMethodReferenceExpression.Variable.Name),
                        methodConverter.Scope),
                    null,
                    methodCallExpression.Parameters,
                    methodCallExpression.ArgumentOrderOpt,
                    readTargetFirst: false);
            }

            return JsonRecordConverter.ConvertCall(methodConverter, methodCallExpression)
                ?? MethodCallExpressionConverter.ConvertInternal(
                    methodConverter,
                    methodCallExpression);
        }

        /// <summary>
        /// Converts the internal.
        /// </summary>
        /// <param name="methodConverter">The method converter.</param>
        /// <param name="methodCallExpression">The method call expression.</param>
        /// <returns></returns>
        private static JST.Expression ConvertInternal(
            IMethodScopeConverter methodConverter,
            MethodCallExpression methodCallExpression)
        {
            MethodReferenceExpression methodReferenceExpression =
                methodCallExpression.MethodReference as MethodReferenceExpression;

            if (methodReferenceExpression != null)
            {
                if (methodConverter.RuntimeManager.Context.IsExtended(
                        methodReferenceExpression.MethodReference.DeclaringType.Resolve())
                    && methodReferenceExpression.MethodReference.Name == ".ctor")
                {
                    // There is no point of generating call to constructor for Object
                    // and also that constructor is not really implemented.
                    if (!methodConverter.ClrKnownReferences.Exception.IsSame(
                            methodReferenceExpression.MethodReference.DeclaringType))
                    { return null; }

                    // Error never runs for a subclass: set its message and stack instead.
                    methodReferenceExpression = new MethodReferenceExpression(
                        methodReferenceExpression.Context,
                        methodReferenceExpression.Location,
                        methodConverter.KnownReferences.ExceptionInitializeSubclassMethod,
                        methodReferenceExpression.LeftExpression);
                }
            }

            // Here we are trying to re-route virtual calls to static method
            // for enums.
            var virtualRefExpression = methodReferenceExpression as VirtualMethodReferenceExpression;

            BoxExpression boxedExpression =
                virtualRefExpression != null
                    ? virtualRefExpression.LeftExpression as BoxExpression
                    : null;

            var methodDefinition = methodReferenceExpression?.MethodReference.Resolve();
            if (methodDefinition != null
                && MethodCallExpressionConverter.CallsToString(methodConverter, methodReferenceExpression.MethodReference, methodDefinition))
            {
                BinaryExpressionConverter.RecordToString(methodConverter);
            }

            // Risky Move. TODO$: Validate this is working fine.
            bool isVirtualCall = methodReferenceExpression is VirtualMethodReferenceExpression
                && !methodDefinition.IsFinal;

            if (boxedExpression != null)
            {
                var resultTypeReference = boxedExpression.BoxedExpression.ResultType;
                var resultTypeDefinition = resultTypeReference.Resolve();

                // Here we are trying to re-route virtual calls to static method
                // for enums.
                if (virtualRefExpression.MethodReference.Name == "ToString"
                    && resultTypeDefinition != null
                    && methodConverter.ClrKnownReferences.Enum.IsSame(
                        resultTypeDefinition.BaseType))
                {
                    JST.Expression enumExpression =
                        ExpressionConverterBase.Convert(
                            methodConverter,
                            boxedExpression.BoxedExpression);

                    var methodCallContext = new MethodCallContext(
                            methodConverter.KnownReferences.EnumToStringMethod,
                            methodCallExpression.Location,
                            methodConverter.Scope);

                    return MethodCallExpressionConverter.CreateMethodCallExpression(
                        methodCallContext,
                        new JST.Expression[] {
                            JST.IdentifierExpression.Create(
                                null,
                                methodConverter.Scope,
                                methodConverter.RuntimeManager.ResolveType(
                                    (TypeReference)resultTypeReference)),
                             enumExpression
                        },
                        methodConverter,
                        methodConverter.RuntimeManager);
                }

                if (!boxedExpression.BoxedExpression.ResultType.IsGenericParameter)
                {
                    // We have boxed operation as well as virtual method call.
                    // This means we can resolve the real method call and avoid boxing
                    // all together.
                    MethodReference overrideMethod = boxedExpression.BoxedExpression.ResultType.GetOverride(
                        virtualRefExpression.MethodReference);

                    // Note that if we couldn't find the override, then it may be that this type is depending on
                    // object's override method. So let's just use it.
                    methodReferenceExpression = new MethodReferenceExpression(
                        methodReferenceExpression.Context,
                        methodReferenceExpression.Location,
                        overrideMethod ?? virtualRefExpression.MethodReference,
                        boxedExpression.BoxedExpression);
                }
            }

            if (methodReferenceExpression != null)
            {
                MethodCallContext methodCallContext;
                List<JST.Expression> args, toPreInject;

                if (methodReferenceExpression.LeftExpression != null)
                {
                    JST.Expression thisExpression;
                    // Let's generate static method for the method that we want to call.
                    // Value type methods are all implemented as static methods.
                    if (isVirtualCall
                        && methodReferenceExpression.MethodReference.DeclaringType.IsValueOrEnum()
                        && methodReferenceExpression.LeftExpression is LoadAddressExpression expression)
                    {
                        thisExpression =
                            ExpressionConverterBase.Convert(
                                methodConverter,
                                expression
                                    .NestedExpression);
                    }
                    else
                    {
                        thisExpression =
                            ExpressionConverterBase.Convert(
                                methodConverter,
                                methodReferenceExpression.LeftExpression);
                    }

                    (args, toPreInject) = ReorderArgs(
                        methodConverter,
                        ref thisExpression,
                        methodCallExpression.Parameters,
                        methodCallExpression.ArgumentOrderOpt);

                    // An array runs its own members as ArrayImpl's, abstract there though not on Array.
                    var calledMethod = methodReferenceExpression.MethodReference;
                    bool isVirtual = methodReferenceExpression is VirtualMethodReferenceExpression;
                    if (MemberReferenceConverter.TryMapArrayMethod(methodConverter.RuntimeManager.Context, ref calledMethod))
                    {
                        isVirtual = calledMethod.Resolve().IsVirtual;
                    }

                    methodCallContext =
                        new MethodCallContext(
                            thisExpression,
                            calledMethod,
                            isVirtual);
                }
                else
                {
                    (args, toPreInject) = ReorderArgs(
                        methodConverter,
                        methodCallExpression.Parameters,
                        methodCallExpression.ArgumentOrderOpt);

                    methodCallContext = new MethodCallContext(
                        methodReferenceExpression.MethodReference,
                        methodReferenceExpression.Location,
                        methodConverter.Scope);
                }

                var methodCall = CreateMethodCallExpression(
                    methodCallContext,
                    args.ToArray(),
                    methodConverter,
                    methodConverter.RuntimeManager);

                if (toPreInject == null)
                {
                    return methodCall;
                }

                toPreInject.Add(methodCall);

                return new JST.ExpressionsList(
                    methodCallExpression.Location,
                    methodConverter.Scope,
                    toPreInject.ToArray());
            }

            GenericInstanceMethod genericMethod =
                methodReferenceExpression != null
                    ? methodReferenceExpression.MethodReference as GenericInstanceMethod
                    : null;

            return SimpleMethodCallConverter(
                methodConverter,
                methodCallExpression.Location,
                ExpressionConverterBase.Convert(
                    methodConverter,
                    methodCallExpression.MethodReference),
                genericMethod != null 
                    && methodConverter.RuntimeManager.Context.HasGenericArguments(genericMethod)
                    ? genericMethod.GenericArguments
                    : null,
                methodCallExpression.Parameters,
                methodCallExpression.ArgumentOrderOpt,
                readTargetFirst: true);
        }

        /// <param name="readTargetFirst">
        /// True when the target is a delegate value, which an argument may
        /// reassign. C# reads it before the arguments run. A delegate is
        /// bound when created, so calling it from a temp keeps its target.
        /// </param>
        private static JST.Expression SimpleMethodCallConverter(
            IMethodScopeConverter methodConverter,
            Location location,
            JST.Expression methodReference,
            IList<TypeReference> methodGenericArguments,
            IList<Expression> parameters,
            IList<int> argumentOrderOpt,
            bool readTargetFirst)
        {
            List<JST.Expression> genericArguments = null;
            List<JST.Expression> argumentExpressions = null;

            if (methodGenericArguments != null)
            {
                // If we are to ignore GenericArguments, let's skip creating
                // arguments for genericArguments.
                genericArguments =
                    methodGenericArguments.Select(
                        exp => JST.IdentifierExpression.Create(
                            null,
                            methodConverter.Scope,
                            methodConverter.Resolve(exp))).ToList();

                argumentExpressions = new List<JST.Expression>();
                argumentExpressions.AddRange(genericArguments);
            }
            else
            {
                argumentExpressions = new List<JST.Expression>();
            }

            JST.Expression target = readTargetFirst ? methodReference : null;
            var (args, toPreInject) = ReorderArgs(methodConverter, ref target, parameters, argumentOrderOpt);
            methodReference = target ?? methodReference;

            argumentExpressions.AddRange(args);

            var methodCallExpr = new JST.MethodCallExpression(
                location,
                methodConverter.Scope,
                methodReference,
                argumentExpressions);

            if (toPreInject != null)
            {
                toPreInject.Add(methodCallExpr);

                return new JST.ExpressionsList(
                    location,
                    methodConverter.Scope,
                    toPreInject.ToArray());
            }
            else
            {
                return methodCallExpr;
            }
        }

        /// <summary>
        /// Creates the method call expression.
        /// </summary>
        /// <param name="callContext">The call context.</param>
        /// <param name="arguments">The arguments.</param>
        /// <param name="resolver">The resolver.</param>
        /// <param name="runtimeManager">The runtime manager.</param>
        /// <returns>Method call expression.</returns>
        /// <summary>
        /// A call to a method of a doubled interface (RuntimeScopeManager.IsDoubledInterface) passes the
        /// interface type last, so a class that implements it twice can run the method of the one called
        /// (Type.InterfaceDispatcher). In generic code it is the run-time I&lt;T&gt;.
        /// </summary>
        /// <param name="arguments">The JS arguments of the call, to append to.</param>
        /// <param name="methodReference">The called method.</param>
        /// <param name="scope">The scope of the call.</param>
        /// <param name="resolver">The resolver.</param>
        /// <param name="runtimeManager">The runtime manager.</param>
        public static void AddInterfaceArgument(
            IList<JST.Expression> arguments,
            MethodReference methodReference,
            JST.IdentifierScope scope,
            IResolver resolver,
            RuntimeScopeManager runtimeManager)
        {
            TypeDefinition declaringType = methodReference.DeclaringType.Resolve();
            if (declaringType != null
                && declaringType.IsInterface
                && runtimeManager.IsDoubledInterface(declaringType))
            {
                arguments.Add(
                    JST.IdentifierExpression.Create(
                        null,
                        scope,
                        resolver.Resolve(methodReference.DeclaringType)));
            }
        }

        public static JST.Expression CreateMethodCallExpression(
            MethodCallContext callContext,
            IList<JST.Expression> arguments,
            IResolver resolver,
            RuntimeScopeManager runtimeManager)
        {
            MethodReference methodReference = callContext.Method;
            var methodDefinition = methodReference.Resolve();

            // Risky Move. TODO$: Validate this is working fine.
            bool isVirtualCall = callContext.IsVirtual && !methodDefinition.IsFinal;


            // Compiler generated code won't go in here. It's template parser generated code that
            // goes in this.
            if (isVirtualCall)
            { methodReference = runtimeManager.Context.ClrContext.GetBaseSlotForVirtual(methodReference); }

            if (methodReference.HasThis && callContext.ThisExpression == null)
            { throw new ArgumentNullException("thisExpression should not be null"); }

            GenericInstanceMethod genericMethod = methodReference as GenericInstanceMethod;
            List<JST.Expression> genericArguments = new List<JST.Expression>();

            if (genericMethod != null
                && runtimeManager.Context.HasGenericArguments(methodReference))
            {
                // If we are to ignore GenericArguments, let's skip creating
                // arguments for genericArguments.
                genericArguments =
                    genericMethod.GenericArguments.Select(
                        exp => JST.IdentifierExpression.Create(
                            null,
                            callContext.Scope,
                            resolver.Resolve(exp))).ToList();
            }

            if (IsMethodInstanceCall(
                methodReference,
                runtimeManager,
                isVirtualCall))
            {
                genericArguments ??= new List<JST.Expression>();

                if (arguments != null)
                {
                    genericArguments.AddRange(arguments);
                }

                if (callContext.IsVirtual)
                {
                    MethodCallExpressionConverter.AddInterfaceArgument(
                        genericArguments,
                        methodReference,
                        callContext.Scope,
                        resolver,
                        runtimeManager);
                }

                // Converter to instance method call.
                return new JST.MethodCallExpression(
                    callContext.Location,
                    callContext.Scope,
                    new JST.IndexExpression(
                        callContext.Location,
                        callContext.Scope,
                        callContext.ThisExpression,
                        callContext.IsVirtual
                            ? resolver.ResolveVirtualMethod(methodReference, callContext.Scope)
                            : new JST.IdentifierExpression(resolver.Resolve(methodReference), callContext.Scope)),
                    genericArguments);
            }
            else
            {
                List<JST.Expression> argList = new List<JST.Expression>();
                if (genericArguments != null)
                {
                    argList.AddRange(genericArguments);
                }

                if (callContext.ThisExpression != null)
                {
                    argList.Add(callContext.ThisExpression);
                }

                if (arguments != null)
                {
                    argList.AddRange(arguments);
                }

                return new JST.MethodCallExpression(
                    callContext.Location,
                    callContext.Scope,
                    JST.IdentifierExpression.Create(
                        callContext.Location,
                        callContext.Scope,
                        resolver.ResolveStaticMember(methodReference)),
                    argList);
            }
        }

        /// <summary>
        /// Converters the special method.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="methodReference">The method reference.</param>
        /// <returns></returns>
        internal static Func<IMethodScopeConverter, MethodCallExpression, JST.Expression> ConverterSpecialMethod(
            ConverterContext converter,
            MethodReference methodReference)
        {
            if (methodReference.Resolve()?.CustomAttributes.SelectAttribute(
                    converter.KnownReferences.ScriptSkipAttribute) != null)
            {
                return MethodCallExpressionConverter.SkippedCall;
            }

            if (methodReference.Name.StartsWith("op_")
                && null != ((MethodDefinition)methodReference.GetDefinition()).CustomAttributes.SelectAttribute(
                        converter.KnownReferences.IntrinsicOperatorAttribute))
            {
                JST.BinaryOperator? op = null;
                switch (methodReference.Name)
                {
                    case "op_Explicit":
                    case "op_Implicit":
                        return delegate(
                            IMethodScopeConverter methodConverter,
                            MethodCallExpression methodCall)
                        {
                            return ExpressionConverterBase.Convert(
                                methodConverter,
                                methodCall.Parameters[0]);
                        };
                    case "op_Equality":
                        op = JST.BinaryOperator.StrictEquals;
                        break;
                    case "op_Inequality":
                        op = JST.BinaryOperator.StrictNotEquals;
                        break;
                    case "op_GreaterThan":
                        op = JST.BinaryOperator.GreaterThan;
                        break;
                    case "op_GreaterThanOrEqual":
                        op = JST.BinaryOperator.GreaterThanOrEqual;
                        break;
                    case "op_LessThan":
                        op = JST.BinaryOperator.LessThan;
                        break;
                    case "op_LessThanOrEqual":
                        op = JST.BinaryOperator.LessThanOrEqual;
                        break;
                    case "op_Addition":
                        op = JST.BinaryOperator.Plus;
                        break;
                    case "op_Subtraction":
                        op = JST.BinaryOperator.Minus;
                        break;
                    case "op_Multiply":
                        op = JST.BinaryOperator.Mul;
                        break;
                    case "op_Division":
                        op = JST.BinaryOperator.Div;
                        break;
                    case "op_Modulus":
                        op = JST.BinaryOperator.Mod;
                        break;
                    case "op_ExclusiveOr":
                        op = JST.BinaryOperator.BitwiseXor;
                        break;
                    case "op_BitwiseAnd":
                        op = JST.BinaryOperator.BitwiseAnd;
                        break;
                    case "op_BitwiseOr":
                        op = JST.BinaryOperator.BitwiseOr;
                        break;
                    case "op_LogicalAnd":
                        op = JST.BinaryOperator.LogicalAnd;
                        break;
                    case "op_LogicalOr":
                        op = JST.BinaryOperator.LogicalOr;
                        break;
                    case "op_LeftShift":
                        op = JST.BinaryOperator.LeftShift;
                        break;
                    case "op_RightShift":
                    case "op_SignedRightShift":
                        op = JST.BinaryOperator.RightShift;
                        break;
                    case "op_UnsignedRightShift":
                        op = JST.BinaryOperator.UnsignedRightShift;
                        break;
                    case "op_AdditionAssignment":
                        op = JST.BinaryOperator.PlusAssignment;
                        break;
                    case "op_SubtractionAssignment":
                        op = JST.BinaryOperator.MinusAssignment;
                        break;
                    case "op_MultiplyAssignment":
                        op = JST.BinaryOperator.MulAssignment;
                        break;
                    case "op_DivisionAssignment":
                        op = JST.BinaryOperator.DivAssignment;
                        break;
                    case "op_ModulusAssignment":
                        op = JST.BinaryOperator.ModAssignment;
                        break;
                    case "op_ExclusiveOrAssignment":
                        op = JST.BinaryOperator.BitwiseXorAssignment;
                        break;
                    case "op_BitwiseAndAssignment":
                        op = JST.BinaryOperator.BitwiseAndAssignment;
                        break;
                    case "op_BitwiseOrAssignment":
                        op = JST.BinaryOperator.BitwiseOrAssignment;
                        break;
                    case "op_LeftShiftAssignment":
                        op = JST.BinaryOperator.LeftShiftAssignment;
                        break;
                    case "op_RightShiftAssignment":
                    case "op_SignedRightShiftAssignment":
                        op = JST.BinaryOperator.RightShiftAssignment;
                        break;
                    case "op_UnsignedRightShiftAssignment":
                        op = JST.BinaryOperator.UnsignedRightShiftAssignment;
                        break;
                    default:
                        break;
                }

                if (op.HasValue)
                {
                    return (c, e) =>
                        MethodCallExpressionConverter.FuncOperatorToNativeOperator(
                            c,
                            e,
                            op.Value);
                }
            }

            if (methodReference.DeclaringType.FullName == "System.String")
            {
                if (methodReference.Name == "Concat")
                {
                    return MethodCallExpressionConverter.StringConcatConverter;
                }
            }
            else if (methodReference.DeclaringType.FullName == "System.Number")
            {
                string methodName = methodReference.Name;
                if (methodName == "ParseInt"
                    || methodName == "ParseFloat"
                    || methodName == "IsNaN"
                    || methodName == "IsFinite")
                {
                    return MethodCallExpressionConverter.HardCodedAlias;
                }
                else if (methodReference.Name == "op_Explicit"
                    || methodReference.Name == "op_Implicit")
                {
                    string typeName = methodReference.DeclaringType.FullName;

                    if (typeName == "System.Collections.ArrayList"
                        || typeName == "System.Number"
                        || typeName == "System.Int64"
                        || typeName == "System.Int32"
                        || typeName == "System.Int16"
                        || typeName == "System.SByte"
                        || typeName == "System.UInt64"
                        || typeName == "System.UInt32"
                        || typeName == "System.UInt16"
                        || typeName == "System.Byte"
                        || typeName == "System.Single")
                    {
                        return delegate(
                            IMethodScopeConverter methodConverter,
                            MethodCallExpression methodCall)
                        {
                            return ExpressionConverterBase.Convert(
                                methodConverter,
                                methodCall.Parameters[0]);
                        };
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// A call to a [ScriptSkip] method emits no call: an instance method gives its receiver,
        /// a static one its only argument. Any other argument would be dropped, and a reference
        /// argument is not a value, so both are errors.
        /// </summary>
        private static JST.Expression SkippedCall(
            IMethodScopeConverter converter,
            MethodCallExpression methodCall)
        {
            var methodReference = (MethodReferenceExpression)methodCall.MethodReference;
            var receiver = methodReference.LeftExpression;
            if (methodCall.Parameters.Count != (receiver == null ? 1 : 0)
                || methodReference.MethodReference.Parameters.Any(p => p.ParameterType.IsByReference))
            {
                throw new ApplicationException(
                    "A [ScriptSkip] method must be static with one parameter that is not ref, out or in, or an instance method with none.");
            }

            return ExpressionConverterBase.Convert(
                converter,
                receiver ?? methodCall.Parameters[0]);
        }

        /// <summary>
        /// Determines whether the method is the native join, which calls toString on the elements.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="methodReference">The method reference.</param>
        /// <param name="methodDefinition">The method definition.</param>
        /// <returns>true if the method may call a toString that C# code overrides.</returns>
        private static bool CallsToString(
            IMethodScopeConverter converter,
            MethodReference methodReference,
            MethodDefinition methodDefinition)
        {
            return methodDefinition.Name == "Join"
                && methodDefinition.Module == converter.ClrKnownReferences.Object.Module
                && BinaryExpressionConverter.CallsToString(
                    converter,
                    methodReference.DeclaringType is GenericInstanceType arrayType
                        ? arrayType.GenericArguments[0]
                        : methodReference.DeclaringType);
        }

        /// <summary>
        /// Strings the concat converter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="methodCallExpression">The method call expression.</param>
        /// <returns>BinaryExpression that will do concat.</returns>
        private static JST.Expression StringConcatConverter(
            IMethodScopeConverter converter,
            MethodCallExpression methodCallExpression)
        {
            IList<Expression> strParts;

            if (methodCallExpression.Parameters.Count == 1
                && methodCallExpression.Parameters[0] is InlineArrayInitialization)
            {
                strParts = ((InlineArrayInitialization)methodCallExpression.Parameters[0]).ElementInitValues;
            }
            else
            {
                strParts = methodCallExpression.Parameters;
            }

            Location location = methodCallExpression.Location;

            // Only emit plus expression if and only if all the elements are string.
            if (strParts.Count > 0
                && strParts.FirstOrDefault(exp => !exp.ResultType.IsSame(converter.ClrKnownReferences.String)) == null)
            {
                JST.Expression returnValue = ExpressionConverterBase.Convert(
                    converter,
                    strParts[0]);

                for (int iParam = 1; iParam < strParts.Count; iParam++)
                {
                    returnValue = new JST.BinaryExpression(
                        location,
                        converter.Scope,
                        JST.BinaryOperator.Plus,
                        returnValue,
                        ExpressionConverterBase.Convert(
                            converter,
                            strParts[iParam]));
                }

                return returnValue;
            }
            else
            {
                return MethodCallExpressionConverter.ConvertInternal(
                    converter,
                    methodCallExpression);
            }
        }

        /// <summary>
        /// Funcs the operator to native operator.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="methodCallExpression">The method call expression.</param>
        /// <param name="op">The op.</param>
        /// <returns>Change function operator to native operator.</returns>
        private static JST.Expression FuncOperatorToNativeOperator(
            IMethodScopeConverter converter,
            MethodCallExpression methodCallExpression,
            JST.BinaryOperator op)
        {
            return new JST.BinaryExpression(
                methodCallExpression.Location,
                converter.Scope,
                op,
                ExpressionConverterBase.Convert(
                    converter,
                    methodCallExpression.Parameters[0]),
                ExpressionConverterBase.Convert(
                    converter,
                    methodCallExpression.Parameters[1]));
        }

        /// <summary>
        /// Fields the getter.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="methodCall">The method call.</param>
        /// <returns>Field getter expression.</returns>
        private static JST.Expression FieldGetter(
            IMethodScopeConverter converter,
            MethodCallExpression methodCall)
        {
            return new JST.IndexExpression(
                methodCall.Location,
                converter.Scope,
                ExpressionConverterBase.Convert(
                    converter,
                    methodCall.Parameters[0]),
                ExpressionConverterBase.Convert(
                    converter,
                    methodCall.Parameters[1]));
        }

        /// <summary>
        /// Hards the coded alias.
        /// </summary>
        /// <param name="converter">The converter.</param>
        /// <param name="methodCall">The method call.</param>
        /// <returns>Return expression with hardCoded alias.</returns>
        private static JST.Expression HardCodedAlias(
            IMethodScopeConverter converter,
            MethodCallExpression methodCall)
        {
            if (methodCall == null || converter == null)
            {
                throw new InvalidProgramException("Check the implementation of compiler.");
            }

            List<JST.Expression> arguments = new List<JST.Expression>();

            for (int paramIndex = 0; paramIndex < methodCall.Parameters.Count; paramIndex++)
            {
                arguments.Add(
                    ExpressionConverterBase.Convert(
                        converter,
                        methodCall.Parameters[paramIndex]));
            }

            string methodName =
                ((MethodReferenceExpression)methodCall.MethodReference).MethodReference.Name;

            methodName = char.ToLower(methodName[0]) + methodName.Substring(1);

            return new JST.MethodCallExpression(
                methodCall.Location,
                converter.Scope,
                JST.IdentifierExpression.Create(
                    null,
                    converter.Scope,
                    converter.RuntimeManager.ResolveScriptAlias(
                        methodName)),
                arguments);
        }

        public static (List<JST.Expression> Args, List<JST.Expression> ToPreInject) ReorderArgs(
            IMethodScopeConverter methodConverter,
            IList<Expression> arguments,
            IList<int> argumentOrderOpt)
        {
            JST.Expression receiver = null;
            return ReorderArgs(methodConverter, ref receiver, arguments, argumentOrderOpt);
        }

        /// <summary>
        /// Converts the arguments and puts them in parameter order. A receiver
        /// and every argument up to the last reordered one are copied into
        /// temps first, in source order, so they are evaluated in C# order.
        /// A temp is taken after its argument is converted and held until all
        /// arguments are converted, so a call nested in a later argument
        /// can't overwrite it.
        /// </summary>
        public static (List<JST.Expression> Args, List<JST.Expression> ToPreInject) ReorderArgs(
            IMethodScopeConverter methodConverter,
            ref JST.Expression receiver,
            IList<Expression> arguments,
            IList<int> argumentOrderOpt)
        {
            if (argumentOrderOpt == null)
            {
                // Early return in case arguments are in the right order.
                return (
                    arguments
                        .Select(exp => ExpressionConverterBase.Convert(methodConverter, exp))
                        .ToList(),
                    null);
            }

            var argumentOrder = argumentOrderOpt;
            var tmpIdentifiders = new List<JST.IIdentifier>();
            var expressionList = new List<JST.Expression>();

            JST.Expression Spill(JST.Expression value)
            {
                if (value is JST.LiteralExpression || value is JST.ThisExpression)
                {
                    // No temp var required, since nothing can change them.
                    return value;
                }

                var tmpIdentifier = methodConverter.GetTempVariable();
                tmpIdentifiders.Add(tmpIdentifier);

                // Inject side-effect calls in left-to-right order
                expressionList.Add(new JST.BinaryExpression(
                    null,
                    methodConverter.Scope,
                    JST.BinaryOperator.Assignment,
                    new JST.IdentifierExpression(tmpIdentifier, methodConverter.Scope),
                    value));

                return new JST.IdentifierExpression(tmpIdentifier, methodConverter.Scope);
            }

            // Arguments after this one are in order and are evaluated after
            // every temp has been read, so they stay in place.
            int lastReordered = argumentOrder.Count - 1;
            while (lastReordered >= 0 && argumentOrder[lastReordered] == lastReordered)
            {
                lastReordered--;
            }

            // Literals need no temps, so neither does the receiver.
            bool needsTemps = arguments
                .Take(lastReordered + 1)
                .Any(arg => !(arg is LiteralExpression));

            if (!needsTemps)
            {
                lastReordered = -1;
            }
            else if (receiver != null)
            {
                receiver = Spill(receiver);
            }

            var args = new List<JST.Expression>(arguments.Count);
            for (int i = 0; i < arguments.Count; i++)
            {
                var arg = ExpressionConverterBase.Convert(methodConverter, arguments[i]);
                args.Add(i <= lastReordered ? Spill(arg) : arg);
            }

            // Make arguments in correct order
            var orderedArgs = argumentOrder
                .Zip(args)
                .OrderBy(_ => _.Item1)
                .Select(_ => _.Item2)
                .ToList();

            // Release all temp identifiers used.
            tmpIdentifiders.ForEach(methodConverter.ReleaseTempVariable);

            return (orderedArgs, expressionList);
        }

        public static bool IsMethodInstanceCall(
            MethodReference methodReference,
            RuntimeScopeManager runtimeManager,
            bool isVirtualCall)
        {

            // $TODO$ Currently we're not converting methods on Generic Types to static.
            // Fix this in later pass.
            var methodDefinition = methodReference.Resolve();
            isVirtualCall = isVirtualCall && !methodDefinition.IsFinal;

            TypeDefinition declaringTypeDefinition = methodDefinition.DeclaringType;
            bool isExtendedOrPsudo = runtimeManager.Context.IsExtended(declaringTypeDefinition)
                || runtimeManager.Context.IsPsudoType(declaringTypeDefinition);

            return methodReference.HasThis
                && !((methodReference.DeclaringType.IsValueOrEnum()
                        || (runtimeManager.ImplementInstanceAsStatic
                            && !declaringTypeDefinition.HasGenericParameters
                            && !declaringTypeDefinition.IsInterface
                            && !isVirtualCall
                            && methodDefinition.CustomAttributes.SelectAttribute(
                            runtimeManager.Context.KnownReferences.KeepInstanceUsageAttribute) == null))
                    && (!isExtendedOrPsudo
                        || runtimeManager.Context.IsImplemented(methodDefinition)))
                && (isVirtualCall
                    || !isExtendedOrPsudo
                    || !runtimeManager.Context.IsImplemented(methodDefinition)
                    || methodDefinition.CustomAttributes.SelectAttribute(
                            runtimeManager.Context.KnownReferences.KeepInstanceUsageAttribute) != null);
        }
    }
}