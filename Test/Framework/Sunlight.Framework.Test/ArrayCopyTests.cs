//-----------------------------------------------------------------------
// <copyright file="ArrayCopyTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using SunlightUnit;

    /// <summary>
    /// #166: Array.Copy copies and checks as .NET does.
    /// </summary>
    [TestFixture]
    public class ArrayCopyTests
    {
        private struct Point
        {
            public int X;
        }

        private static int[] Numbers() => new int[] { 1, 2, 3, 4, 5 };

        private static string Join(int[] array)
        {
            var text = "";
            for (var i = 0; i < array.Length; i++)
            {
                text += array[i] + ",";
            }

            return text;
        }

        private static string Thrown(Action action)
        {
            try
            {
                action();
                return "nothing";
            }
            catch (Exception e)
            {
                var kind = e is ArgumentNullException ? "null"
                    : e is ArgumentOutOfRangeException ? "range"
                    : e is ArgumentException ? "argument"
                    : "other";
                return kind + " " + e.Message;
            }
        }

        [Test]
        public static void CopiesTheFirstElements(Assert assert)
        {
            var destination = new int[] { 7, 8, 9 };
            Array.Copy(new int[] { 1, 2, 3 }, destination, 2);
            assert.Equal(Join(destination), "1,2,9,", "two elements copied, the third kept");

            Array.Copy(new int[] { 1, 2, 3 }, destination, 3);
            assert.Equal(Join(destination), "1,2,3,", "full length");
        }

        [Test]
        public static void CopiesARange(Assert assert)
        {
            var destination = new int[] { 0, 0, 0, 0 };
            Array.Copy(Numbers(), 3, destination, 1, 2);
            assert.Equal(Join(destination), "0,4,5,0,", "source index above destination index");

            destination = new int[] { 0, 0, 0, 0 };
            Array.Copy(Numbers(), 0, destination, 2, 2);
            assert.Equal(Join(destination), "0,0,1,2,", "source index below destination index");

            Array.Copy(Numbers(), 5, destination, 4, 0);
            assert.Equal(Join(destination), "0,0,1,2,", "length 0 at both ends");
        }

        [Test]
        public static void OverlappingRangesKeepTheSourceValues(Assert assert)
        {
            var up = Numbers();
            Array.Copy(up, 0, up, 1, 4);
            assert.Equal(Join(up), "1,1,2,3,4,", "shift up");

            var down = Numbers();
            Array.Copy(down, 1, down, 0, 4);
            assert.Equal(Join(down), "2,3,4,5,5,", "shift down");

            var same = Numbers();
            Array.Copy(same, 1, same, 1, 3);
            assert.Equal(Join(same), "1,2,3,4,5,", "onto itself");
        }

        [Test]
        public static void CopiesOtherElementTypes(Assert assert)
        {
            var words = new string[2];
            Array.Copy(new string[] { "a", null }, words, 2);
            assert.Equal(words[0], "a", "string");
            assert.IsTrue(words[1] == null, "null element");

            var points = new Point[2];
            Array.Copy(new Point[] { new Point { X = 4 }, new Point { X = 5 } }, 1, points, 0, 1);
            assert.Equal(points[0].X, 5, "struct");
        }

        [Test]
        public static void CopiesWithinATypedArray(Assert assert)
        {
            var native = new Uint8Array(4);
            native[0] = 1;
            native[1] = 2;
            native[2] = 3;
            var bytes = native.GetArray();
            Array.Copy(bytes, 0, bytes, 1, 3);

            assert.Equal(native[0] + "," + native[1] + "," + native[2] + "," + native[3], "1,1,2,3", "the Uint8Array itself changes");
        }

        [Test]
        public static void ChecksItsArguments(Assert assert)
        {
            var five = Numbers();
            assert.Equal(Thrown(() => Array.Copy(null, five, 1)), "null sourceArray", "null source");
            assert.Equal(Thrown(() => Array.Copy(five, null, 1)), "null destinationArray", "null destination");
            assert.Equal(Thrown(() => Array.Copy(five, 0, five, 0, -1)), "range length", "negative length");
            assert.Equal(Thrown(() => Array.Copy(five, -1, five, 0, 1)), "range sourceIndex", "negative source index");
            assert.Equal(Thrown(() => Array.Copy(five, 0, five, -1, 1)), "range destinationIndex", "negative destination index");
            assert.Equal(Thrown(() => Array.Copy(five, 4, new int[9], 0, 2)), "argument sourceArray", "past the end of the source");
            assert.Equal(Thrown(() => Array.Copy(new int[9], 0, five, 4, 2)), "argument destinationArray", "past the end of the destination");
            assert.Equal(Join(five), "1,2,3,4,5,", "a failed call copies nothing");
        }
    }
}
