//-----------------------------------------------------------------------
// <copyright file="NumberConstantTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Runtime.CompilerServices;
    using SunlightUnit;

    /// <summary>
    /// #168: each Number constant has the value of the JavaScript property it is named after.
    /// </summary>
    [TestFixture]
    public class NumberConstantTests
    {
        [Script("return Number.MAX_VALUE;")]
        private static extern double NativeMax();

        [Script("return Number.MIN_VALUE;")]
        private static extern double NativeMin();

        [Script("return Number.POSITIVE_INFINITY;")]
        private static extern double NativePositiveInfinity();

        [Script("return Number.NEGATIVE_INFINITY;")]
        private static extern double NativeNegativeInfinity();

        [Script("return v !== v;")]
        private static extern bool IsNativeNaN(double v);

        [Test]
        public static void LargestAndSmallestValues(Assert assert)
        {
            assert.StrictEqual<double>(Number.MAX_VALUE, NativeMax(), "MAX_VALUE");
            assert.StrictEqual<double>(Number.MIN_VALUE, NativeMin(), "MIN_VALUE");
        }

        [Test]
        public static void Infinities(Assert assert)
        {
            assert.StrictEqual<double>(Number.POSITIVE_INFINITY, NativePositiveInfinity(), "POSITIVE_INFINITY");
            assert.StrictEqual<double>(Number.NEGATIVE_INFINITY, NativeNegativeInfinity(), "NEGATIVE_INFINITY");
        }

        [Test]
        public static void NotANumber(Assert assert)
        {
            assert.IsTrue(IsNativeNaN(Number.NaN), "NaN");
        }
    }
}
