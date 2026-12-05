namespace System
{
    using System.Runtime.CompilerServices;

    public struct Int64
    {
        // JavaScript has no 64-bit integer: it reads this one as 2^63.
        public const long MaxValue = 9223372036854775807L;
        public const long MinValue = -9223372036854775808L;

        [Script("return parseInt(s);")]
        public extern static long Parse(string s);

        [Script("return parseInt(s, radix);")]
        public extern static long Parse(string s, int radix);

        public string Format(string format)
        {
            return this.ToString(10);
        }

        public string LocaleFormat(string format)
        {
            return this.Format(format);
        }

        [Script("return this.toString(radix);")]
        public extern string ToString(int radix);

        public override string ToString()
        {
            return this.ToString(10);
        }

        public override string ToLocaleString()
        {
            return this.ToString();
        }
    }
}