namespace System
{
    using System.Runtime.CompilerServices;

    public struct Double
    {
        public const double MaxValue = 1.7976931348623157E+308;
        public const double MinValue = -1.7976931348623157E+308;
        public const double Epsilon = 4.9406564584124654E-324;
        public const double NaN = 0.0 / 0.0;
        public const double PositiveInfinity = 1.0 / 0.0;
        public const double NegativeInfinity = -1.0 / 0.0;

        // `x is double.NaN` calls this; a miss in a pattern passes undefined, which is not NaN.
        [Script("return d !== d;")]
        public extern static bool IsNaN(double d);

        [Script("return this.toString(radix);")]
        public extern string ToString(int radix);

        [Script("return parseFloat(s);")]
        public extern static double Parse(string s);

        public string Format(string format)
        {
            return this.ToPrecision();
        }

        public string LocaleFormat(string format)
        {
            return this.Format(format);
        }

        [Script("return this.toExponential();")]
        public extern string ToExponential();

        [Script("return this.toExponential(fractionDigits);")]
        public extern string ToExponential(int fractionDigits);

        [Script("return this.toFixed();")]
        public extern string ToFixed();

        [Script("return this.toFixed(fractionDigits);")]
        public extern string ToFixed(int fractionDigits);

        [Script("return this.toPrecision();")]
        public extern string ToPrecision();

        [Script("return this.toPrecision(precision);")]
        public extern string ToPrecision(int precision);

        [Script("return this.toString();")]
        public extern override string ToString();

        public override string ToLocaleString()
        {
            return this.ToString();
        }
    }
}