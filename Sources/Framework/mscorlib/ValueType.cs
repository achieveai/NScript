namespace System
{
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public abstract class ValueType
    {
        private object boxedValue;

        protected ValueType()
        {
        }

        // Two boxes are equal when they hold the same type and value, as in .NET (N27).
        [Script(@"return obj2 !== null && typeof obj2 === ""object"" && obj2.constructor === this.constructor
            && obj2.@{[mscorlib]System.ValueType::boxedValue} === this.@{[mscorlib]System.ValueType::boxedValue};")]
        public extern override bool Equals(object obj2);

        // Equal boxes give equal codes; a number gives its integer part, as an int or an enum does in .NET.
        [Script(@"var value = this.@{[mscorlib]System.ValueType::boxedValue};
            return typeof value === ""number"" ? value | 0 : value === true ? 1 : 0;")]
        public extern override int GetHashCode();
    }
}

