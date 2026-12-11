//-----------------------------------------------------------------------
// <copyright file="AttributeStrings.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.CLR
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using Mono.Cecil;
    using Mono.Collections.Generic;

    /// <summary>
    /// Gives attribute string arguments back their lone surrogates (#198). The C# compiler
    /// writes a lone surrogate in an attribute string as three bytes that are not valid UTF-8
    /// (ED A0 BD for \uD83D). Cecil decodes each byte as U+FFFD. This reads the strings of such
    /// an attribute again from its blob and keeps the code unit, so every reader of the
    /// arguments sees the string the source had.
    /// </summary>
    public static class AttributeStrings
    {
        /// <summary>
        /// Fixes the string arguments of every attribute in the module whose blob holds a lone
        /// surrogate. A module without one is left alone: only its attribute table is scanned.
        /// </summary>
        public static void RestoreLoneSurrogates(ModuleDefinition module)
        {
            if (!module.GetCustomAttributes().Any(attribute => HasLoneSurrogate(attribute.GetBlob())))
            {
                return;
            }

            foreach (var provider in Providers(module))
            {
                foreach (var attribute in provider.CustomAttributes)
                {
                    if (HasLoneSurrogate(attribute.GetBlob()))
                    {
                        Restore(attribute);
                    }
                }
            }
        }

        /// <summary>
        /// Decodes UTF-8 as <see cref="Encoding.UTF8"/> does, except that a three-byte sequence
        /// of a surrogate code unit gives that unit instead of three U+FFFD.
        /// </summary>
        public static string Decode(byte[] bytes, int index, int count)
        {
            var text = new StringBuilder(count);
            int start = index, end = index + count;
            for (int i = index; i + 2 < end; i++)
            {
                if (IsLoneSurrogate(bytes, i))
                {
                    text.Append(Encoding.UTF8.GetString(bytes, start, i - start))
                        .Append((char)(((bytes[i] & 0x0F) << 12) | ((bytes[i + 1] & 0x3F) << 6) | (bytes[i + 2] & 0x3F)));
                    start = i + 3;
                    i += 2;
                }
            }

            return text.Append(Encoding.UTF8.GetString(bytes, start, end - start)).ToString();
        }

        // In UTF-8, ED takes a second byte of 80-9F; A0-BF makes it a surrogate (D800-DFFF).
        private static bool IsLoneSurrogate(byte[] bytes, int i)
            => bytes[i] == 0xED && bytes[i + 1] >= 0xA0 && bytes[i + 1] <= 0xBF
            && bytes[i + 2] >= 0x80 && bytes[i + 2] <= 0xBF;

        private static bool HasLoneSurrogate(byte[] blob)
        {
            for (int i = 0; i + 2 < blob.Length; i++)
            {
                if (IsLoneSurrogate(blob, i))
                {
                    return true;
                }
            }

            return false;
        }

        private static IEnumerable<ICustomAttributeProvider> Providers(ModuleDefinition module)
        {
            if (module.Assembly != null)
            {
                yield return module.Assembly;
            }

            yield return module;
            foreach (var type in module.GetTypes())
            {
                yield return type;
                foreach (var provider in type.GenericParameters
                    .Concat<ICustomAttributeProvider>(type.Interfaces)
                    .Concat(type.Fields)
                    .Concat(type.Properties)
                    .Concat(type.Events))
                {
                    yield return provider;
                }

                foreach (var method in type.Methods)
                {
                    yield return method;
                    yield return method.MethodReturnType;
                    foreach (var provider in method.Parameters.Concat<ICustomAttributeProvider>(method.GenericParameters))
                    {
                        yield return provider;
                    }
                }
            }
        }

        /// <summary>
        /// Reads the blob along the arguments Cecil decoded and swaps in the strings. If the
        /// blob does not match them, the attribute stays as Cecil read it.
        /// </summary>
        private static void Restore(CustomAttribute attribute)
        {
            var reader = new BlobReader(attribute.GetBlob());
            var arguments = attribute.ConstructorArguments.ToArray();
            var fields = attribute.Fields.ToArray();
            var properties = attribute.Properties.ToArray();
            if (!attribute.IsResolved)
            {
                // Cecil could not resolve an enum type of an argument and read no arguments.
                return;
            }

            try
            {
                if (reader.UInt16() != 1)
                {
                    return;
                }

                for (int i = 0; i < arguments.Length; i++)
                {
                    arguments[i] = reader.Argument(arguments[i]);
                }

                int fieldIndex = 0, propertyIndex = 0;
                for (int count = reader.UInt16(); count > 0; count--)
                {
                    var kind = reader.Byte();
                    if (kind != 0x53 && kind != 0x54)
                    {
                        return;
                    }

                    var named = kind == 0x53 ? fields : properties;
                    var index = kind == 0x53 ? fieldIndex++ : propertyIndex++;
                    reader.SkipFieldOrPropType();
                    if (index >= named.Length || reader.String() != named[index].Name)
                    {
                        return;
                    }

                    named[index] = new CustomAttributeNamedArgument(named[index].Name, reader.Argument(named[index].Argument));
                }

                if (!reader.AtEnd || fieldIndex != fields.Length || propertyIndex != properties.Length)
                {
                    return;
                }
            }
            catch (InvalidDataException)
            {
                return;
            }

            Replace(attribute.ConstructorArguments, arguments);
            Replace(attribute.Fields, fields);
            Replace(attribute.Properties, properties);
        }

        private static void Replace<T>(Collection<T> collection, T[] items)
        {
            for (int i = 0; i < items.Length; i++)
            {
                collection[i] = items[i];
            }
        }

        /// <summary>Reads a custom attribute blob (ECMA-335 II.23.3).</summary>
        private sealed class BlobReader
        {
            private readonly byte[] blob;
            private int position;

            public BlobReader(byte[] blob)
            {
                this.blob = blob;
            }

            public bool AtEnd => this.position == this.blob.Length;

            /// <summary>
            /// Reads the value Cecil decoded as <paramref name="argument"/> and returns it with
            /// its strings read again. Cecil's shapes: an array holds an argument per element, a
            /// boxed object (declared <c>object</c>) holds an argument, an enum holds its number.
            /// </summary>
            public CustomAttributeArgument Argument(CustomAttributeArgument argument)
            {
                var type = argument.Type;
                if (type.IsArray)
                {
                    var length = this.UInt32();
                    if (length == uint.MaxValue)
                    {
                        return argument;
                    }

                    var items = ((CustomAttributeArgument[])argument.Value).ToArray();
                    if (items.Length != length)
                    {
                        throw new InvalidDataException();
                    }

                    for (int i = 0; i < items.Length; i++)
                    {
                        items[i] = this.Argument(items[i]);
                    }

                    return new CustomAttributeArgument(type, items);
                }

                if (type.MetadataType == MetadataType.Object)
                {
                    this.SkipFieldOrPropType();
                    return new CustomAttributeArgument(type, this.Argument((CustomAttributeArgument)argument.Value));
                }

                if (type.MetadataType == MetadataType.String)
                {
                    return new CustomAttributeArgument(type, this.String());
                }

                if (type.FullName == "System.Type")
                {
                    this.String();
                    return argument;
                }

                this.Skip(argument.Value switch
                {
                    bool or byte or sbyte => 1,
                    char or short or ushort => 2,
                    int or uint or float => 4,
                    long or ulong or double => 8,
                    _ => throw new InvalidDataException(),
                });
                return argument;
            }

            /// <summary>Skips a FieldOrPropType: a tag, an enum's type name, an array's element type.</summary>
            public void SkipFieldOrPropType()
            {
                switch (this.Byte())
                {
                    case 0x1D:
                        this.SkipFieldOrPropType();
                        break;
                    case 0x55:
                        this.String();
                        break;
                }
            }

            /// <summary>Reads a SerString: 0xFF for null, else a packed length and UTF-8.</summary>
            public string String()
            {
                if (this.Peek() == 0xFF)
                {
                    this.position++;
                    return null;
                }

                var length = this.PackedLength();
                this.Need(length);
                var text = Decode(this.blob, this.position, length);
                this.position += length;
                return text;
            }

            public byte Byte()
            {
                this.Need(1);
                return this.blob[this.position++];
            }

            public ushort UInt16()
            {
                this.Need(2);
                var value = BitConverter.ToUInt16(this.blob, this.position);
                this.position += 2;
                return value;
            }

            private uint UInt32()
            {
                this.Need(4);
                var value = BitConverter.ToUInt32(this.blob, this.position);
                this.position += 4;
                return value;
            }

            private byte Peek()
            {
                this.Need(1);
                return this.blob[this.position];
            }

            private int PackedLength()
            {
                var first = this.Byte();
                if ((first & 0x80) == 0)
                {
                    return first;
                }

                if ((first & 0xC0) == 0x80)
                {
                    return ((first & 0x3F) << 8) | this.Byte();
                }

                return ((first & 0x1F) << 24) | (this.Byte() << 16) | (this.Byte() << 8) | this.Byte();
            }

            private void Skip(int count)
            {
                this.Need(count);
                this.position += count;
            }

            private void Need(int count)
            {
                if (count < 0 || this.position + count > this.blob.Length)
                {
                    throw new InvalidDataException();
                }
            }
        }
    }
}
