//-----------------------------------------------------------------------
// <copyright file="BclConstantTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Runtime.CompilerServices;
    using SunlightUnit;

    /// <summary>
    /// #166: the numeric constants have .NET's values, but for long.MaxValue, which a JavaScript number
    /// rounds to 2^63. Expected values are computed or read in JavaScript, never taken from the constants.
    /// </summary>
    [TestFixture]
    public class BclConstantTests
    {
        [Script("return @:Math.pow(2, n);")]
        private static extern double Pow2(int n);

        [Script("return @:Math.pow(2, n);")]
        private static extern long LongPow2(int n);

        [Script("return (2 - 1 / @:Math.pow(2, 23)) * @:Math.pow(2, 127);")]
        private static extern float LargestFloat();

        [Script("return @:Math.fround(v) === v;")]
        private static extern bool IsFloat(double v);

        [Script("return Number.MAX_VALUE;")]
        private static extern double LargestDouble();

        [Script("return Number.MIN_VALUE;")]
        private static extern double SmallestDouble();

        [Script("return v !== v;")]
        private static extern bool IsNativeNaN(double v);

        private static int DefaultMax(int max = int.MaxValue) => max;

        private static string Label(int value)
        {
            switch (value)
            {
                case int.MinValue: return "low";
                case int.MaxValue: return "high";
                default: return "between";
            }
        }

        [Test]
        public static void IntegerConstants(Assert assert)
        {
            assert.StrictEqual<double>(int.MaxValue, Pow2(31) - 1, "int.MaxValue");
            assert.StrictEqual<double>(int.MinValue, -Pow2(31), "int.MinValue");
            assert.StrictEqual<double>(uint.MaxValue, Pow2(32) - 1, "uint.MaxValue");
            assert.StrictEqual<double>(short.MaxValue, Pow2(15) - 1, "short.MaxValue");
            assert.StrictEqual<double>(byte.MaxValue, Pow2(8) - 1, "byte.MaxValue");
            assert.StrictEqual<double>(char.MaxValue, Pow2(16) - 1, "char.MaxValue");
            assert.StrictEqual<long>(long.MinValue, -LongPow2(63), "long.MinValue");
            assert.StrictEqual<long>(long.MaxValue, LongPow2(63), "long.MaxValue is one too high: JavaScript has no 2^63 - 1");
        }

        [Test]
        public static void FloatingPointConstants(Assert assert)
        {
            assert.StrictEqual<float>(float.MaxValue, LargestFloat(), "float.MaxValue");
            assert.IsTrue(IsFloat(float.MaxValue), "float.MaxValue is a 32-bit float");
            assert.StrictEqual<double>(double.MaxValue, LargestDouble(), "double.MaxValue");
            assert.StrictEqual<double>(double.MinValue, -LargestDouble(), "double.MinValue");
            assert.StrictEqual<double>(double.Epsilon, SmallestDouble(), "double.Epsilon");
            assert.StrictEqual<double>(double.PositiveInfinity, LargestDouble() * 2, "double.PositiveInfinity");
            assert.StrictEqual<double>(double.NegativeInfinity, LargestDouble() * -2, "double.NegativeInfinity");
            assert.IsTrue(IsNativeNaN(double.NaN), "double.NaN");
        }

        [Test]
        public static void ConstantsWorkAsConstants(Assert assert)
        {
            assert.StrictEqual<double>(DefaultMax(), Pow2(31) - 1, "default parameter");
            assert.Equal(Label(-2147483648) + Label(2147483647) + Label(0), "lowhighbetween", "switch labels");
            assert.Equal(int.MaxValue.ToString(), "2147483647", "ToString");
            assert.StrictEqual<double>(int.MaxValue + int.MinValue, -1, "sum");
        }
    }
}
