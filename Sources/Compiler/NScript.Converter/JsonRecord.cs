//-----------------------------------------------------------------------
// <copyright file="JsonRecord.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Mono.Cecil;
    using NScript.CLR;
    using NScript.Utils;

    /// <summary>
    /// The metadata side of a record marked [JsonType] (ADR 0027). Nothing here asks for a type
    /// kind, because <see cref="ConverterContext.GetTypeKind"/> uses it.
    /// </summary>
    internal static class JsonRecord
    {
        internal const string CloneName = "<Clone>$";
        internal const string EqualityName = "op_Equality";
        internal const string InequalityName = "op_Inequality";
        internal const string EqualsName = "Equals";


        /// <summary>Whether the type is a record class marked [JsonType].</summary>
        internal static bool Is(ConverterContext context, TypeDefinition type)
            => type != null
                && type.HasCustomAttributes
                && type.CustomAttributes.SelectAttribute(context.KnownReferences.JsonTypeAttribute) != null
                && type.Methods.Any(method => method.Name == CloneName);

        /// <summary>Whether the method is the accessor of a JSON property, which is a plain JS property.</summary>
        internal static bool IsAccessor(ConverterContext context, MethodDefinition method)
            => (method.IsGetter || method.IsSetter)
                && method.HasThis
                && Is(context, method.DeclaringType)
                && IsJsonProperty(method.GetPropertyDefinition());

        /// <summary>
        /// Whether the record runs the method: only the copy and equality helpers have a JS body,
        /// and the converter writes those.
        /// </summary>
        internal static bool IsHelper(MethodDefinition method)
            => method.Name == CloneName
                || method.Name == EqualityName
                || IsTypedEquals(method);

        /// <summary>The JSON properties, in declaration order.</summary>
        internal static List<PropertyDefinition> GetProperties(TypeDefinition type)
            => type.Properties.Where(IsJsonProperty).ToList();

        internal static MethodDefinition GetClone(TypeDefinition type)
            => type.Methods.Single(method => method.Name == CloneName);

        internal static MethodDefinition GetEquality(TypeDefinition type)
            => type.Methods.Single(method => method.Name == EqualityName);

        internal static MethodDefinition GetTypedEquals(TypeDefinition type)
            => type.Methods.Single(IsTypedEquals);

        /// <summary>
        /// Rejects a shape that has no JSON form. NScript.Csc.Lib reports the same with a source
        /// location (NSC0171); this covers an assembly built without that check.
        /// </summary>
        internal static void Validate(ConverterContext context, TypeDefinition type)
        {
            if (!type.BaseType.IsSameDefinition(context.ClrKnownReferences.Object))
            {
                throw InheritanceError(type);
            }

            if (type.HasGenericParameters)
            {
                throw Error(type, "cannot be generic; type arguments are not available on plain JSON objects.");
            }

            var properties = GetProperties(type);
            var extra = type.Properties.FirstOrDefault(property => property.Name != "EqualityContract" && !properties.Contains(property));
            if (extra != null || properties.Count == 0)
            {
                throw Error(type, $"supports only positional properties in this version; remove '{extra?.Name ?? type.Name}'.");
            }

            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in properties)
            {
                if (!IsSupported(property.PropertyType))
                {
                    throw Error(
                        type,
                        $"cannot use type '{property.PropertyType.Name}' for property '{property.Name}'. Supported types are string, bool, int, double, enums and their nullable forms.");
                }

                var key = context.GetNameFromAttribute(property) ?? property.Name;
                if (!JsonRecordKey.IsValid(key) || !keys.Add(key))
                {
                    throw Error(type, $"has invalid or duplicate JSON key '{key}'.");
                }
            }
        }

        internal static ApplicationException InheritanceError(TypeDefinition type)
            => Error(type, "cannot use inheritance; plain JSON objects have no runtime type. Declare all properties on one record.");

        internal static ApplicationException Error(TypeDefinition type, string message)
            => new ApplicationException($"[JsonType] record '{type.Name}' {message}");

        internal static bool IsDouble(PropertyDefinition property)
            => Underlying(property.PropertyType).MetadataType == MetadataType.Double;

        private static bool IsTypedEquals(MethodDefinition method)
            => method.Name == EqualsName
                && method.Parameters.Count == 1
                && method.Parameters[0].ParameterType.IsSame(method.DeclaringType);

        // Every property of an auto-property's shape is a JSON key. EqualityContract has no field.
        private static bool IsJsonProperty(PropertyDefinition property)
            => property?.GetMethod != null
                && property.DeclaringType.Fields.Any(field => !field.IsStatic && field.Name == $"<{property.Name}>k__BackingField");

        private static bool IsSupported(TypeReference type)
        {
            type = Underlying(type);
            return type.MetadataType is MetadataType.String or MetadataType.Boolean or MetadataType.Int32 or MetadataType.Double
                || type.Resolve()?.IsEnum == true;
        }

        private static TypeReference Underlying(TypeReference type)
            => type is GenericInstanceType nullable && nullable.ElementType.FullName == "System.Nullable`1"
                ? nullable.GenericArguments[0]
                : type;
    }
}