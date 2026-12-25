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
    using Mono.Cecil.Cil;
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

        /// <summary>
        /// Whether the type is a record class marked [JsonType]. The first use of a record rejects a
        /// shape that has no JSON form, so that nothing of it is converted before the check.
        /// </summary>
        internal static bool Is(ConverterContext context, TypeDefinition type)
        {
            if (type == null
                || !type.HasCustomAttributes
                || type.CustomAttributes.SelectAttribute(context.KnownReferences.JsonTypeAttribute) == null
                || !type.Methods.Any(method => method.Name == CloneName))
            {
                return false;
            }

            if (!context.ValidJsonRecords.Contains(type))
            {
                Validate(context, type);
                context.ValidJsonRecords.Add(type);
            }

            return true;
        }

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
        private static void Validate(ConverterContext context, TypeDefinition type)
        {
            if (!type.BaseType.IsSameDefinition(context.ClrKnownReferences.Object)
                || type.Interfaces.Any(item => !IsOwnEquatable(item.InterfaceType, type)))
            {
                throw InheritanceError(type);
            }

            if (type.HasGenericParameters)
            {
                throw Error(type, "cannot be generic; type arguments are not available on plain JSON objects.");
            }

            var properties = GetProperties(type);
            ValidateMembers(type, properties);

            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in properties)
            {
                if (!IsSupported(property.PropertyType))
                {
                    throw Error(
                        type,
                        $"cannot use type '{property.PropertyType.Name}' for property '{property.Name}'. Supported types are string, bool, int, double, enums and their nullable forms.");
                }

                var key = GetKey(context, property);
                if (!JsonRecordKey.IsValid(key) || !keys.Add(key))
                {
                    throw Error(type, $"has invalid or duplicate JSON key '{key}'.");
                }
            }
        }

        internal static string GetKey(ConverterContext context, PropertyDefinition property)
            => context.GetNameFromAttribute(property) ?? property.Name;

        // The compiler marks what it generates, except the positional constructor. That constructor
        // only stores its parameters, unless a property of the record's body has an initializer.
        private static void ValidateMembers(TypeDefinition type, List<PropertyDefinition> properties)
        {
            var constructors = type.Methods.Where(method => method.IsConstructor && !IsGenerated(method)).ToList();
            var positional = constructors.FirstOrDefault(method => StoresOnlyParameters(method, properties))
                ?? constructors.OrderByDescending(method => method.Parameters.Count).FirstOrDefault();
            var stored = positional == null ? new HashSet<string>() : GetStoredParameters(positional);

            var extra = type.Properties
                    .FirstOrDefault(property => property.Name != "EqualityContract" && !(properties.Contains(property) && stored.Contains(property.Name)))?.Name
                ?? type.Fields.FirstOrDefault(field => !properties.Any(property => field.Name == BackingField(property)))?.Name
                ?? (constructors.Any(method => method != positional) ? "constructor" : null)
                ?? (properties.Count == 0 ? type.Name : null);
            if (extra != null)
            {
                throw ExtraMemberError(type, extra);
            }

            var custom = type.Methods.FirstOrDefault(method => method != positional && !IsGenerated(method));
            if (custom != null)
            {
                throw custom.Name is "ToString" or "GetHashCode" or "PrintMembers" or "Deconstruct" or EqualsName
                    ? Error(type, $"cannot define '{custom.Name}'; its record members are generated from its JSON properties.")
                    : ExtraMemberError(type, custom.Name);
            }
        }

        private static bool StoresOnlyParameters(MethodDefinition constructor, List<PropertyDefinition> properties)
            => constructor.Parameters.Count == properties.Count
                && GetStoredParameters(constructor).IsSupersetOf(properties.Select(property => property.Name));

        // The properties that the constructor sets to the parameter of the same name.
        private static HashSet<string> GetStoredParameters(MethodDefinition constructor)
            => constructor.Body.Instructions
                .Where(instruction => instruction.OpCode.Code == Code.Stfld)
                .Select(instruction => (((FieldReference)instruction.Operand).Name, Parameter: GetParameter(constructor, instruction.Previous)))
                .Where(store => store.Parameter != null && store.Name == $"<{store.Parameter}>k__BackingField")
                .Select(store => store.Parameter)
                .ToHashSet(StringComparer.Ordinal);

        private static string GetParameter(MethodDefinition method, Instruction load)
        {
            var index = load.OpCode.Code switch
            {
                Code.Ldarg_1 => 0,
                Code.Ldarg_2 => 1,
                Code.Ldarg_3 => 2,
                Code.Ldarg_S or Code.Ldarg => ((ParameterDefinition)load.Operand).Index,
                _ => -1,
            };

            return index >= 0 && index < method.Parameters.Count ? method.Parameters[index].Name : null;
        }

        private static bool IsGenerated(MethodDefinition method)
            => method.CustomAttributes.Any(attribute =>
                attribute.AttributeType.FullName == "System.Runtime.CompilerServices.CompilerGeneratedAttribute");

        private static bool IsOwnEquatable(TypeReference type, TypeDefinition record)
            => type is GenericInstanceType equatable
                && equatable.ElementType.FullName == "System.IEquatable`1"
                && equatable.GenericArguments[0].IsSameDefinition(record);

        private static ApplicationException ExtraMemberError(TypeDefinition type, string member)
            => Error(type, $"supports only positional properties in this version; remove '{member}'.");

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
                && property.DeclaringType.Fields.Any(field => !field.IsStatic && field.Name == BackingField(property));

        private static string BackingField(PropertyDefinition property) => $"<{property.Name}>k__BackingField";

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