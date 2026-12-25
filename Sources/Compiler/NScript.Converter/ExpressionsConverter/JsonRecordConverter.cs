//-----------------------------------------------------------------------
// <copyright file="JsonRecordConverter.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.ExpressionsConverter
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Mono.Cecil;
    using NScript.CLR.AST;
    using NScript.Converter.TypeSystemConverter;

    /// <summary>
    /// Converts the use of a record marked [JsonType], which is a plain JS object (ADR 0027):
    /// construction is an object literal, and copy and equality are static helpers, found by the
    /// static type because the object does not carry one.
    /// </summary>
    internal static class JsonRecordConverter
    {
        /// <summary>
        /// The object literal for <c>new Dto(...)</c>, with one key per constructor parameter.
        /// </summary>
        internal static JST.Expression ConvertNew(
            IMethodScopeConverter converter,
            NewObjectExpression expression,
            MethodReference constructor)
        {
            var type = constructor.DeclaringType.Resolve();
            var properties = JsonRecord.GetProperties(type).ToDictionary(property => property.Name);
            var (args, toPreInject) = MethodCallExpressionConverter.ReorderArgs(
                converter,
                expression.Parameters,
                expression.ArgumentOrderOpt);

            var literal = new JST.InlineObjectInitializer(expression.Location, converter.Scope);
            var parameters = constructor.Resolve().Parameters;
            for (var index = 0; index < parameters.Count; index++)
            {
                if (!properties.TryGetValue(parameters[index].Name, out var property))
                {
                    throw JsonRecord.Error(type, $"supports only positional properties in this version; remove '{parameters[index].Name}'.");
                }

                literal.AddInitializer(converter.Resolve(property), args[index]);
            }

            if (toPreInject == null)
            {
                return literal;
            }

            toPreInject.Add(literal);
            return new JST.ExpressionsList(expression.Location, converter.Scope, toPreInject);
        }

        /// <summary>
        /// Converts a call to a member that the compiler writes for the record, or returns null
        /// when the call is not one.
        /// </summary>
        internal static JST.Expression ConvertCall(IMethodScopeConverter converter, MethodCallExpression call)
        {
            if (!(call.MethodReference is MethodReferenceExpression reference))
            {
                return null;
            }

            var method = reference.MethodReference;
            if (reference.LeftExpression == null)
            {
                var declaringType = method.Name == JsonRecord.InequalityName ? method.DeclaringType.Resolve() : null;
                return JsonRecord.Is(converter.RuntimeManager.Context, declaringType)
                    ? new JST.UnaryExpression(
                        call.Location,
                        converter.Scope,
                        JST.UnaryOperator.LogicalNot,
                        CallHelper(converter, call, new MethodCallContext(JsonRecord.GetEquality(declaringType), call.Location, converter.Scope)))
                    : null;
            }

            // `((object)a).Equals(b)` compares references. The cast is gone from the receiver here,
            // but the method is still the one that object declares.
            var type = method.DeclaringType.Resolve();
            if (!JsonRecord.Is(converter.RuntimeManager.Context, type))
            {
                return null;
            }

            switch (method.Name)
            {
                case JsonRecord.CloneName:
                    return CallHelper(converter, call, new MethodCallContext(Receiver(), JsonRecord.GetClone(type), false));

                // Equals(object) too: the argument has no runtime type to test.
                case JsonRecord.EqualsName when call.Parameters.Count == 1:
                    return CallHelper(converter, call, new MethodCallContext(Receiver(), JsonRecord.GetTypedEquals(type), false));

                // Reading a property throws for a null receiver, as the call does in C#.
                case "GetHashCode":
                    return new JST.ExpressionsList(
                        call.Location,
                        converter.Scope,
                        ReadFirstProperty(converter, type, Receiver()),
                        new JST.NumberLiteralExpression(converter.Scope, 0));

                case "ToString":
                case "Deconstruct":
                    throw Unsupported(type, method.Name);

                default:
                    return null;
            }

            JST.Expression Receiver() => ExpressionConverterBase.Convert(converter, reference.LeftExpression);
        }

        /// <summary>
        /// The body of a helper: copy, equality or the instance Equals.
        /// </summary>
        internal static List<JST.Statement> GetHelperBody(MethodConverter converter)
        {
            var method = converter.MethodDefinition;
            var type = method.DeclaringType;
            var scope = converter.Scope;
            JST.Expression result;

            if (method.Name == JsonRecord.CloneName)
            {
                var copy = new JST.InlineObjectInitializer(null, scope);
                foreach (var property in JsonRecord.GetProperties(type))
                {
                    copy.AddInitializer(
                        converter.Resolve(property),
                        ReadOwn(converter, property, () => converter.ResolveThis(scope, null)));
                }

                result = copy;
            }
            else if (method.Name == JsonRecord.EqualityName)
            {
                result = Equality(
                    converter,
                    type,
                    converter.ResolveArgument(method.Parameters[0].Name),
                    converter.ResolveArgument(method.Parameters[1].Name));
            }
            else
            {
                result = new JST.ExpressionsList(
                    null,
                    scope,
                    ReadFirstProperty(converter, type, converter.ResolveThis(scope, null)),
                    MethodCallExpressionConverter.CreateMethodCallExpression(
                        new MethodCallContext(JsonRecord.GetEquality(type), null, scope),
                        new JST.Expression[]
                        {
                            converter.ResolveThis(scope, null),
                            new JST.IdentifierExpression(converter.ResolveArgument(method.Parameters[0].Name), scope),
                        },
                        converter,
                        converter.RuntimeManager));
            }

            return new List<JST.Statement> { new JST.ReturnStatement(null, scope, result) };
        }

        private static JST.Expression CallHelper(
            IMethodScopeConverter converter,
            MethodCallExpression call,
            MethodCallContext context)
            => MethodCallExpressionConverter.CreateMethodCallExpression(
                context,
                call.Parameters.Select(arg => ExpressionConverterBase.Convert(converter, arg)).ToList(),
                converter,
                converter.RuntimeManager);

        private static ApplicationException Unsupported(TypeDefinition type, string use)
            => JsonRecord.Error(type, $"does not support '{use}' yet.");

        // a === b || (a != null && b != null && <every property is equal>)
        private static JST.Expression Equality(
            IMethodScopeConverter converter,
            TypeDefinition type,
            JST.IIdentifier left,
            JST.IIdentifier right)
        {
            var scope = converter.Scope;
            JST.Expression Left() => new JST.IdentifierExpression(left, scope);
            JST.Expression Right() => new JST.IdentifierExpression(right, scope);

            var fields = Binary(
                scope,
                JST.BinaryOperator.LogicalAnd,
                Binary(scope, JST.BinaryOperator.NotEquals, Left(), new JST.NullLiteralExpression(scope)),
                Binary(scope, JST.BinaryOperator.NotEquals, Right(), new JST.NullLiteralExpression(scope)));

            foreach (var property in JsonRecord.GetProperties(type))
            {
                JST.Expression X() => ReadOwn(converter, property, Left);
                JST.Expression Y() => ReadOwn(converter, property, Right);

                // A key that JSON left out is undefined, and equals null.
                var equal = Binary(
                    scope,
                    JST.BinaryOperator.LogicalOr,
                    Binary(scope, JST.BinaryOperator.StrictEquals, X(), Y()),
                    Binary(
                        scope,
                        JST.BinaryOperator.LogicalAnd,
                        Binary(scope, JST.BinaryOperator.Equals, X(), new JST.NullLiteralExpression(scope)),
                        Binary(scope, JST.BinaryOperator.Equals, Y(), new JST.NullLiteralExpression(scope))));

                // Only NaN differs from itself, and Equals treats NaN as equal to NaN.
                if (JsonRecord.IsDouble(property))
                {
                    equal = Binary(
                        scope,
                        JST.BinaryOperator.LogicalOr,
                        equal,
                        Binary(
                            scope,
                            JST.BinaryOperator.LogicalAnd,
                            Binary(scope, JST.BinaryOperator.StrictNotEquals, X(), X()),
                            Binary(scope, JST.BinaryOperator.StrictNotEquals, Y(), Y())));
                }

                fields = Binary(scope, JST.BinaryOperator.LogicalAnd, fields, equal);
            }

            return Binary(
                scope,
                JST.BinaryOperator.LogicalOr,
                Binary(scope, JST.BinaryOperator.StrictEquals, Left(), Right()),
                fields);
        }

        private static JST.Expression ReadFirstProperty(IMethodScopeConverter converter, TypeDefinition type, JST.Expression value)
            => Read(converter, JsonRecord.GetProperties(type)[0], value);

        private static JST.Expression Read(IMethodScopeConverter converter, PropertyDefinition property, JST.Expression value)
            => new JST.IndexExpression(
                null,
                converter.Scope,
                value,
                new JST.IdentifierExpression(converter.Resolve(property), converter.Scope));

        // Object.prototype.hasOwnProperty.call(value, "key") ? value.key : void 0
        // A key that the JSON left out would otherwise read what every object inherits, such as
        // constructor. The object's own hasOwnProperty can be data.
        private static JST.Expression ReadOwn(IMethodScopeConverter converter, PropertyDefinition property, Func<JST.Expression> value)
        {
            var scope = converter.Scope;
            return new JST.ConditionalOperatorExpression(
                null,
                scope,
                new JST.MethodCallExpression(
                    null,
                    scope,
                    new JST.ScriptLiteralExpression(null, scope, "Object.prototype.hasOwnProperty.call"),
                    value(),
                    new JST.StringLiteralExpression(scope, JsonRecord.GetKey(converter.RuntimeManager.Context, property))),
                Read(converter, property, value()),
                new JST.ScriptLiteralExpression(null, scope, "void 0"));
        }

        private static JST.Expression Binary(
            JST.IdentifierScope scope,
            JST.BinaryOperator op,
            JST.Expression left,
            JST.Expression right)
            => new JST.BinaryExpression(null, scope, op, left, right);
    }
}