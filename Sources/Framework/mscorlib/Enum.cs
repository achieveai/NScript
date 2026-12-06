namespace System
{
    using System.Runtime.CompilerServices;

    public abstract class Enum : ValueType
    {
        protected Enum()
        {
        }

        [Script(@"
            var rv = type.@{[mscorlib]System.Type::enumStrToValueMap}[s];
            if (rv === undefined) {
                rv = type.@{[mscorlib]System.Type::enumLowerStrToValueMap}[s.toLowerCase()];
                if (rv === undefined) {
                    throw ""Can't parse "" + s + "" as enum"";
                }
            }
            return new (type)(rv);
            ")]
        public extern static Enum Parse(Type type, string s);

        [Script(@"
            var rv = T.@{[mscorlib]System.Type::enumStrToValueMap}[s];
            if (rv === undefined) {
                rv = T.@{[mscorlib]System.Type::enumLowerStrToValueMap}[s.toLowerCase()];
                if (rv === undefined) {
                    throw ""Can't parse "" + s + "" as enum"";
                }
            }
            return rv;
            ")]
        public extern static T Parse<T>(string s);

        [Script(@"
            var rv = enumType.@{[mscorlib]System.Type::enumValueToStrMap}[value];
            return typeof rv === 'undefined' ? value.toString() : rv;")]
        public extern static string ToString(Type enumType, int value);

        // A boxed enum as text is its number, as an enum is in string + (N27). The value comes
        // without its box, so the name cannot be looked up here.
        [Script(@"return this.toString();")]
        public extern override string ToString();
    }
}