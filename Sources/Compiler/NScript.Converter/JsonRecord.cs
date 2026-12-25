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
        private const string EqualityContractName = "EqualityContract";
        private const string ObjectConstructor = "call System.Void System.Object::.ctor()";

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
                || type.Interfaces.Any(item => !IsOwnEquatable(context, item.InterfaceType, type)))
            {
                throw InheritanceError(type);
            }

            if (type.HasGenericParameters)
            {
                throw Error(type, "cannot be generic; type arguments are not available on plain JSON objects.");
            }

            var properties = GetProperties(type);
            ValidateMembers(context, type, properties);

            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in properties)
            {
                if (!IsSupported(context, property.PropertyType))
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

        // A referenced assembly has no syntax, so the instructions tell what the compiler wrote. Its
        // marker alone does not: C# lets anyone put [CompilerGenerated] on a member.
        private static void ValidateMembers(ConverterContext context, TypeDefinition type, List<PropertyDefinition> properties)
        {
            var constructors = type.Methods.Where(method => method.IsConstructor && !IsCopyConstructor(method)).ToList();
            var positional = constructors.FirstOrDefault(method => GetComputedMember(method, properties) == null)
                ?? constructors.OrderByDescending(method => method.Parameters.Count).FirstOrDefault();

            var extra = type.Properties
                    .FirstOrDefault(property => property.Name != EqualityContractName && !(properties.Contains(property) && HasPlainAccessors(property)))?.Name
                ?? type.Fields.FirstOrDefault(field => !properties.Any(property => field.Name == BackingField(property)))?.Name
                ?? (constructors.Any(method => method != positional) ? "constructor" : null)
                ?? (positional == null || properties.Count == 0 ? type.Name : GetComputedMember(positional, properties));
            if (extra != null)
            {
                throw ExtraMemberError(type, extra);
            }

            var custom = type.Methods.FirstOrDefault(method => method != positional && !IsGenerated(context, method, properties));
            if (custom != null)
            {
                var name = IsCopyConstructor(custom) ? "copy constructor"
                    : custom.Name == "get_" + EqualityContractName ? EqualityContractName
                    : custom.Name;
                throw name is "copy constructor" or EqualityContractName or "ToString" or "GetHashCode" or "PrintMembers" or "Deconstruct" or EqualsName
                    ? Error(type, $"cannot define '{name}'; its record members are generated from its JSON properties.")
                    : ExtraMemberError(type, name);
            }
        }

        // The object literal takes the arguments as they are, so the constructor must store each
        // parameter in its own property, once, and do nothing else. Returns the first member that
        // breaks this, or null.
        private static string GetComputedMember(MethodDefinition constructor, List<PropertyDefinition> properties)
        {
            var code = GetCode(constructor);
            var unset = properties.ToDictionary(property => "stfld " + GetField(property).FullName);
            var next = 0;
            while (next + 2 < code.Count
                && unset.TryGetValue(code[next + 2], out var property)
                && code[next] == "arg 0"
                && code[next + 1] == "arg " + (GetParameterIndex(constructor, property.Name) + 1))
            {
                unset.Remove(code[next + 2]);
                next += 3;
            }

            if (unset.Count == 0
                && constructor.Parameters.Count == properties.Count
                && !constructor.Body.HasExceptionHandlers
                && code.Skip(next).SequenceEqual(new[] { "arg 0", ObjectConstructor, "ret" }))
            {
                return null;
            }

            var store = code.Skip(next).FirstOrDefault(instruction => instruction.StartsWith("stfld ", StringComparison.Ordinal));
            return properties.FirstOrDefault(property => store == "stfld " + GetField(property).FullName)?.Name
                ?? unset.Values.FirstOrDefault()?.Name
                ?? "constructor";
        }

        private static int GetParameterIndex(MethodDefinition method, string name)
            => method.Parameters.FirstOrDefault(parameter => parameter.Name == name)?.Index ?? -2;

        private static bool HasPlainAccessors(PropertyDefinition property)
        {
            var field = GetField(property).FullName;
            return GetCode(property.GetMethod).SequenceEqual(new[] { "arg 0", "ldfld " + field, "ret" })
                && (property.SetMethod == null
                    || GetCode(property.SetMethod).SequenceEqual(new[] { "arg 0", "arg 1", "stfld " + field, "ret" }));
        }

        // The instructions without nop: a debug build has some, and Roslyn writes the operand of
        // ldarg two bytes too long, which reads as two more.
        private static List<string> GetCode(MethodDefinition method)
            => (method.HasBody ? method.Body.Instructions : Enumerable.Empty<Instruction>())
                .Where(instruction => instruction.OpCode.Code != Code.Nop)
                .Select(instruction => instruction.OpCode.Code switch
                {
                    Code.Ldarg_0 => "arg 0",
                    Code.Ldarg_1 => "arg 1",
                    Code.Ldarg_2 => "arg 2",
                    Code.Ldarg_3 => "arg 3",
                    Code.Ldarg_S or Code.Ldarg => "arg " + (((ParameterDefinition)instruction.Operand).Index + 1),
                    _ => instruction.Operand is MemberReference member
                        ? instruction.OpCode.Name + " " + member.FullName
                        : instruction.OpCode.Name,
                })
                .ToList();

        // Only the converter's own copy, equality and hash code run, so another body in one of these, or
        // in the EqualityContract that the last two read, would be lost. C# allows no other Equals(object),
        // operator or clone method with these parameters, and a call of the rest is an error, so for them
        // the signature is enough.
        private static bool IsGenerated(ConverterContext context, MethodDefinition method, List<PropertyDefinition> properties)
            => method.CustomAttributes.Any(attribute =>
                    IsFramework(context, attribute.AttributeType, "System.Runtime.CompilerServices.CompilerGeneratedAttribute"))
                && method.Name switch
                {
                    ".ctor" => IsCopyConstructor(method) && CopiesFields(method, properties),
                    EqualsName => method.Parameters.Count == 1
                        && (method.Parameters[0].ParameterType.MetadataType == MetadataType.Object
                            || (IsTypedEquals(method) && ReadsEachField(method, properties, 2))),
                    EqualityName or InequalityName => method.Parameters.All(parameter => IsType(parameter.ParameterType, method.DeclaringType)),
                    "GetHashCode" => method.Parameters.Count == 0 && ReadsEachField(method, properties, 1),
                    CloneName or "ToString" => method.Parameters.Count == 0,
                    "PrintMembers" => method.Parameters.Count == 1,
                    "Deconstruct" => method.Parameters.Count == properties.Count,
                    "get_" + EqualityContractName => GetCode(method).SequenceEqual(new[]
                    {
                        "ldtoken " + method.DeclaringType.FullName,
                        "call System.Type System.Type::GetTypeFromHandle(System.RuntimeTypeHandle)",
                        "ret",
                    }),
                    _ => method.IsGetter || method.IsSetter,
                };

        private static bool CopiesFields(MethodDefinition constructor, List<PropertyDefinition> properties)
            => GetCode(constructor).SequenceEqual(
                new[] { "arg 0", ObjectConstructor }
                    .Concat(properties.Select(GetField).SelectMany(field => new[] { "arg 0", "arg 1", "ldfld " + field.FullName, "stfld " + field.FullName }))
                    .Append("ret"));

        // C# code cannot name a backing field, so only the generated methods read them: Equals each one
        // twice, GetHashCode once.
        private static bool ReadsEachField(MethodDefinition method, List<PropertyDefinition> properties, int times)
            => GetCode(method)
                .Where(instruction => instruction.StartsWith("ldfld ", StringComparison.Ordinal))
                .SequenceEqual(properties.SelectMany(property => Enumerable.Repeat("ldfld " + GetField(property).FullName, times)));

        private static bool IsCopyConstructor(MethodDefinition method)
            => method.IsConstructor
                && method.Parameters.Count == 1
                && IsType(method.Parameters[0].ParameterType, method.DeclaringType);

        private static bool IsOwnEquatable(ConverterContext context, TypeReference type, TypeDefinition record)
            => type is GenericInstanceType equatable
                && IsFramework(context, equatable.ElementType, "System.IEquatable`1")
                && IsType(equatable.GenericArguments[0], record);

        // Another assembly can have a type of the same full name.
        private static bool IsFramework(ConverterContext context, TypeReference type, string fullName)
            => type?.FullName == fullName
                && type.Resolve()?.Module == context.ClrKnownReferences.Object.Resolve().Module;

        // IsSameDefinition does not see the outer type, so it takes A.Dto for B.Dto.
        private static bool IsType(TypeReference reference, TypeDefinition type)
            => reference.IsSameDefinition(type) && reference.Resolve() == type;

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
                && IsType(method.Parameters[0].ParameterType, method.DeclaringType);

        // Every property of an auto-property's shape is a JSON key. EqualityContract has no field.
        private static bool IsJsonProperty(PropertyDefinition property)
            => property?.GetMethod != null && GetField(property) != null;

        private static FieldDefinition GetField(PropertyDefinition property)
            => property.DeclaringType.Fields.FirstOrDefault(field => !field.IsStatic && field.Name == BackingField(property));

        private static string BackingField(PropertyDefinition property) => $"<{property.Name}>k__BackingField";

        private static bool IsSupported(ConverterContext context, TypeReference type)
        {
            if (type is GenericInstanceType generic && !IsFramework(context, generic.ElementType, "System.Nullable`1"))
            {
                return false;
            }

            type = Underlying(type);
            return type.MetadataType is MetadataType.String or MetadataType.Boolean or MetadataType.Int32 or MetadataType.Double
                || IsFramework(context, type.Resolve()?.BaseType, "System.Enum");
        }

        // The only generic type that a property can have is Nullable.
        private static TypeReference Underlying(TypeReference type)
            => type is GenericInstanceType nullable ? nullable.GenericArguments[0] : type;
    }
}