//-----------------------------------------------------------------------
// <copyright file="MemberReferenceConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.ExpressionsConverter
{
    using NScript.CLR;
    using NScript.CLR.AST;
    using NScript.Converter.TypeSystemConverter;
    using Mono.Cecil;
    using System;

    /// <summary>
    /// Definition for MemberReferenceConverter
    /// </summary>
    public static class MemberReferenceConverter
    {
        /// <summary>
        /// Converts the specified method converter.
        /// </summary>
        /// <param name="methodConverter">The method converter.</param>
        /// <param name="memberReference">The member reference.</param>
        /// <returns>Expression for the member references.</returns>
        public static JST.Expression Convert(
            IMethodScopeConverter methodConverter,
            MemberReferenceExpression memberReference)
        {
            MemberReference memberRef = memberReference.MemberReference;
            MemberReferenceConverter.FixMethodReference(
                methodConverter.RuntimeManager.Context,
                ref memberRef);

            if (memberReference.LeftExpression == null)
            {
                // This expression conversion may change later on to single Static method identifier.
                // for now let's keep it this way.
                if (memberRef is FieldReference)
                {
                    return JST.IdentifierExpression.Create(
                        memberReference.Location,
                        methodConverter.Scope,
                        methodConverter.ResolveStaticMember(
                            (FieldReference)memberRef));
                }

                return JST.IdentifierExpression.Create(
                    memberReference.Location,
                    methodConverter.Scope,
                    methodConverter.ResolveStaticMember(
                        (MethodReference)memberRef));
            }

            JST.IIdentifier methodIdentifier =
                memberRef is FieldReference
                    ? methodConverter.Resolve((FieldReference)memberRef)
                    : methodConverter.Resolve((MethodReference)memberRef);

            return new JST.IndexExpression(
                memberReference.Location,
                methodConverter.Scope,
                ExpressionConverterBase.Convert(
                    methodConverter,
                    memberReference.LeftExpression),
                new JST.IdentifierExpression(
                    methodIdentifier, methodConverter.Scope));
        }

        /// <summary>
        /// Converts the specified method converter.
        /// </summary>
        /// <param name="methodConverter">The method converter.</param>
        /// <param name="virtualMethodReference">The virtual method reference.</param>
        /// <returns>Expression for given virtual method.</returns>
        public static JST.Expression Convert(
            IMethodScopeConverter methodConverter,
            VirtualMethodReferenceExpression virtualMethodReference)
        {
            MemberReference methodReference = virtualMethodReference.MethodReference;
            MemberReferenceConverter.FixMethodReference(
                methodConverter.RuntimeManager.Context,
                ref methodReference);

            // A doubled interface's method, taken as a delegate, is its exact instantiation's slot: the
            // delegate's calls pass no interface type for the class to dispatch on.
            TypeDefinition declaringType = methodReference.DeclaringType.Resolve();
            if (declaringType != null
                && declaringType.IsInterface
                && methodConverter.RuntimeManager.IsDoubledInterface(declaringType))
            {
                return new JST.IndexExpression(
                    virtualMethodReference.Location,
                    methodConverter.Scope,
                    ExpressionConverterBase.Convert(
                        methodConverter,
                        virtualMethodReference.LeftExpression),
                    methodConverter.RuntimeManager.ResolveClosedVirtualMethod(
                        (MethodReference)methodReference,
                        methodConverter.Scope,
                        methodConverter.Resolve));
            }

            return new JST.IndexExpression(
                virtualMethodReference.Location,
                methodConverter.Scope,
                ExpressionConverterBase.Convert(
                    methodConverter,
                    virtualMethodReference.LeftExpression),
                methodConverter.ResolveVirtualMethod(
                    (MethodReference)methodReference,
                    methodConverter.Scope));
        }

        public static void FixMethodReference<T>(
            ConverterContext context,
            ref T memberReference) where T : MemberReference
        {
            ConverterKnownReferences converterKnownReferences = context.KnownReferences;
            if (!memberReference.DeclaringType.IsSame(context.ClrContext.KnownReferences.SystemArray))
            {
                return;
            }

            MethodReference methodReference = memberReference as MethodReference;
            PropertyReference propertyReference = memberReference as PropertyReference;
            if (methodReference != null)
            {
                memberReference = (T)(object)(MemberReferenceConverter.MapArrayMethod(converterKnownReferences, methodReference)
                    ?? throw new ApplicationException(
                        string.Format(
                            "Are we missing SystemArray method {0} to ArrayImpl mapping?",
                            methodReference)));
            }
            else if (propertyReference != null)
            {
                if (propertyReference.IsSame(converterKnownReferences.ArrayLengthProperty))
                {
                    memberReference = (T)(object)converterKnownReferences.ArrayImplLengthProperty;
                }
            }
        }

        /// <summary>
        /// Gives the ArrayImpl method that runs an instance method of System.Array, which the array
        /// itself carries (O6, O9). Leaves any other method, such as a static one, unchanged.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="methodReference">The method called.</param>
        /// <returns>true when the method was replaced.</returns>
        public static bool TryMapArrayMethod(
            ConverterContext context,
            ref MethodReference methodReference)
        {
            if (!methodReference.DeclaringType.IsSame(context.ClrContext.KnownReferences.SystemArray))
            {
                return false;
            }

            var mapped = MemberReferenceConverter.MapArrayMethod(context.KnownReferences, methodReference);
            if (mapped == null)
            {
                return false;
            }

            methodReference = mapped;
            return true;
        }

        // The ArrayImpl method for a method of System.Array, or null when it has none.
        private static MethodReference MapArrayMethod(
            ConverterKnownReferences converterKnownReferences,
            MethodReference methodReference)
        {
            if (methodReference.IsSame(converterKnownReferences.ArrayCloneMethod))
            {
                return converterKnownReferences.ArrayImplCloneMethod;
            }
            else if (methodReference.IsSame(converterKnownReferences.ArrayContainsMethod))
            {
                return converterKnownReferences.ArrayImplContainsMethod;
            }
            else if (methodReference.IsSame(converterKnownReferences.ArrayReverseMethod))
            {
                return converterKnownReferences.ArrayImplReverseMethod;
            }
            else if (methodReference.IsSame(converterKnownReferences.ArrayIndexOf1Method))
            {
                return converterKnownReferences.ArrayImplIndexOf1Method;
            }
            else if (methodReference.IsSame(converterKnownReferences.ArrayIndexOf2Method))
            {
                return converterKnownReferences.ArrayImplIndexOf2Method;
            }
            else if (methodReference.IsSame(converterKnownReferences.ArrayGetEnumeratorMethod))
            {
                return converterKnownReferences.ArrayImplGetEnumeratorMethod;
            }
            else if (methodReference.IsSame(converterKnownReferences.ArrayLengthGetter))
            {
                return converterKnownReferences.ArrayImplLengthGetter;
            }
            else if (methodReference.IsSame(converterKnownReferences.ArraySetValue))
            {
                return converterKnownReferences.ArrayImplSetValue;
            }
            else if (methodReference.IsSame(converterKnownReferences.ArrayGetValue))
            {
                return converterKnownReferences.ArrayImplGetValue;
            }

            return null;
        }
    }
}