//-----------------------------------------------------------------------
// <copyright file="ArrayCopyTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

// PR #172: a struct of the user that is named Int32 (its FullName is "Int32") is not System.Int32.
public struct Int32
{
    public int X;
}

namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Web;
    using System.Web.Html;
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

        private interface IShape
        {
        }

        private interface IOther
        {
        }

        private struct Dot : IShape
        {
            public int X;
        }

        private static class StaticHelpers
        {
        }

        private static class GenericHelpers<T>
        {
        }

        private class Receiver
        {
            public int Value = 3;

            public int Read() => this.Value;
        }

        private struct Pair<T>
        {
            public T Value;

            public int Count;
        }

        private class Shape
        {
        }

        private class Circle : Shape, IShape
        {
        }

        private class Other
        {
        }

        private enum Level
        {
            Low,
            High = 5,
        }

        private enum Color
        {
            Red,
            Green,
        }

        [IgnoreNamespace, ScriptName("TypeError"), ImportedType]
        private class NativeTypeError
        {
            public extern NativeTypeError();
        }

        [Script("return new @:Array(2);")]
        private static extern NativeArray<Shape> Holes();

        [Script("return [1, 2];")]
        private static extern object NativeJsArray();

        [Script("return function () {};")]
        private static extern object JsFunction();

        [Script("var copy = @:Object.create(array); copy.constructor = @:Object; return copy;")]
        private static extern Array WithoutElementType(Array array);

        // Counts enumerations of the type registry, which Array.Copy scans for an element that did not fit.
        [Script(@"
            var state = { types: @{[mscorlib]System.Type::typeMapping}, count: 0 };
            @{[mscorlib]System.Type::typeMapping} = new @:Proxy(state.types, { ownKeys: function (o) { ++state.count; return @:Reflect.ownKeys(o); } });
            return state;")]
        private static extern object StartCountingRegistryScans();

        [Script(@"
            @{[mscorlib]System.Type::typeMapping} = state.types;
            return state.count;")]
        private static extern int StopCountingRegistryScans(object state);

        [Script("return @{[mscorlib]System.Type::typeMapping};")]
        private static extern object Registry();

        // How many times copy enumerates the type registry. The registry is restored even if copy throws.
        private static int RegistryScans(Action copy)
        {
            var state = StartCountingRegistryScans();
            int scans;
            try
            {
                copy();
            }
            finally
            {
                scans = StopCountingRegistryScans(state);
            }

            return scans;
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
                    : e is ArrayTypeMismatchException ? "mismatch"
                    : e is InvalidCastException ? "cast"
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

            assert.Equal(Thrown(() => Array.Copy(new int[0], new int[0], 0)), "nothing", "two empty arrays");
            assert.Equal(Thrown(() => Array.Copy(new int[0], 0, destination, 4, 0)), "nothing", "an empty source");
            assert.Equal(Thrown(() => Array.Copy(new int[0], 0, new int[0], 0, 1)), "argument sourceArray", "one element of an empty array");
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

        [Script("return new @:Uint8Array(new @:ArrayBuffer(8));")]
        private static extern Uint8Array NewBytes();

        [Script("return new @:Uint8Array(bytes.buffer, offset, length);")]
        private static extern Uint8Array ByteView(Uint8Array bytes, int offset, int length);

        [Script("return new @:Int32Array(bytes.buffer, offset, length);")]
        private static extern Int32Array IntView(Uint8Array bytes, int offset, int length);

        private static Uint8Array CountedBytes()
        {
            var bytes = NewBytes();
            for (var i = 0; i < 8; i++)
            {
                bytes[i] = (byte)(i + 1);
            }

            return bytes;
        }

        // Two views of one buffer: the indexes alone do not say which way the elements move.
        [Test]
        public static void CopiesBetweenOverlappingViews(Assert assert)
        {
            var bytes = CountedBytes();
            Array.Copy(ByteView(bytes, 0, 4).GetArray(), 0, ByteView(bytes, 2, 4).GetArray(), 0, 4);
            assert.Equal(bytes.Join(), "1,2,1,2,3,4,7,8", "to a view that starts later");

            bytes = CountedBytes();
            Array.Copy(ByteView(bytes, 2, 5).GetArray(), 0, ByteView(bytes, 0, 5).GetArray(), 1, 4);
            assert.Equal(bytes.Join(), "1,3,4,5,6,6,7,8", "to a view that starts earlier, at a higher index");

            bytes = CountedBytes();
            Array.Copy(ByteView(bytes, 0, 2).GetArray(), 0, IntView(bytes, 0, 2).GetArray(), 0, 2);
            assert.Equal(bytes.Join(), "1,0,0,0,2,0,0,0", "bytes widened into ints over themselves");

            bytes = CountedBytes();
            Array.Copy(ByteView(bytes, 0, 4).GetArray(), 1, ByteView(bytes, 4, 4).GetArray(), 0, 2);
            assert.Equal(bytes.Join(), "1,2,3,4,2,3,7,8", "no overlap");
        }

        // PR #172: incompatible elements are refused before anything is written.
        [Test]
        public static void RefusesOtherElementTypes(Assert assert)
        {
            var words = new string[] { "a" };
            assert.Equal(Thrown(() => Array.Copy(new int[] { 1 }, words, 0)), "mismatch System.Int32 to System.String", "length 0");
            assert.Equal(Thrown(() => Array.Copy(new int[] { 1 }, words, 1)), "mismatch System.Int32 to System.String", "length 1");
            assert.Equal(words[0], "a", "nothing is written");
            assert.Equal(Thrown(() => Array.Copy(new int[] { 1 }, words, 2)), "argument sourceArray", "the arguments are checked first");

            Mismatch(assert, "string to int", words, new int[1]);
            Mismatch(assert, "unrelated classes", new Other[] { new Other() }, new Shape[1]);
            Mismatch(assert, "struct to class", new Point[1], new Shape[1]);
            Mismatch(assert, "class to struct", new Shape[1], new Point[1]);
            Mismatch(assert, "an interface to a struct that has it not", new IShape[1], new int[1]);
            Mismatch(assert, "two structs", new Point[1], new int[1]);
            Mismatch(assert, "struct to an interface it has not", new Point[1], new IShape[1]);
            Mismatch(assert, "int[][] to string[][]", new int[][] { new int[1] }, new string[1][]);
            Mismatch(assert, "lists", new List<int>[] { new List<int>() }, new List<string>[1]);
            Mismatch(assert, "int to int?", new int[1], new int?[1]);
            Mismatch(assert, "int? to int", new int?[1], new int[1]);
            Mismatch(assert, "bool to int", new bool[1], new int[1]);
            Mismatch(assert, "int to bool", new int[1], new bool[1]);
            object[] strings = new string[1];
            Mismatch(assert, "a string[] held as object[]", new int[1], strings);
            Mismatch(assert, "lists of two element types that have no name", new List<TextAreaElement>[] { new List<TextAreaElement>() }, new List<TableElement>[1]);
            Mismatch(assert, "a struct named Int32 to int", new global::Int32[] { new global::Int32() }, new int[1]);
            Mismatch(assert, "int to a struct named Int32", new int[1], new global::Int32[1]);
            var lists = new List<TextAreaElement>[1];
            Array.Copy(new List<TextAreaElement>[] { new List<TextAreaElement>() }, lists, 1);
            assert.Equal(lists[0].Count, 0, "a list of such an element type to its own type");
        }

        // PR #172: an array of arrays takes its own type; it goes into object[] as it is. #175: it also goes into an array
        // of arrays whose element type its own converts to by reference, as in .NET. Array.Copy still cannot check one
        // array at a time, so object[][] to string[][] is refused (.NET copies it when each element is a string[]).
        [Test]
        public static void CopiesArraysOfArrays(Assert assert)
        {
            var inner = new string[] { "a" };
            var objectArrays = new object[1][];
            Array.Copy(new string[][] { inner }, objectArrays, 1);
            assert.IsTrue(objectArrays[0] == inner, "string[][] to object[][], as in .NET");
            var circles = new Circle[] { new Circle() };
            var shapes = new Shape[1][];
            Array.Copy(new Circle[][] { circles }, shapes, 1);
            assert.IsTrue(shapes[0] == circles, "Circle[][] to Shape[][], as in .NET");
            Mismatch(assert, "object[][] to string[][]", new object[][] { new string[] { "a" } }, new string[1][]);
            var unsigned = new uint[1][];
            Mismatch(assert, "int[][] to uint[][] (the inner int[] would be read as signed)", new int[][] { new int[] { -1 } }, unsigned);
            assert.IsTrue(unsigned[0] == null, "int[][] to uint[][] writes nothing");
            Mismatch(assert, "int[][] to long[][]", new int[][] { new int[1] }, new long[1][]);
            Mismatch(assert, "int[][] to object[][]", new int[][] { new int[1] }, new object[1][]);
            var words = new string[2][];
            Array.Copy(new object[] { new string[] { "a" } }, words, 1);
            assert.Equal(words[0][0], "a", "an object[] that holds a string[], to string[][]");
            assert.Equal(Thrown(() => Array.Copy(new object[] { new object[1] }, 0, words, 1, 1)).Substring(0, 5), "cast ", "one that holds an object[]");
            assert.IsTrue(words[1] == null, "the object[] is not written");
        }

        // PR #172: an element type Array.Copy cannot check (a generic or array type, an imported type, a delegate)
        // takes only itself, or an element whose prototype is its own; it goes as it is into object[]. Nothing unproven is written.
        // #175: a generic or array element type also goes where it converts by reference, variance included, as in .NET.
        [Test]
        public static void RefusesWhatItCannotProve(Assert assert)
        {
            var tables = new IList<TableElement>[1];
            Mismatch(assert, "List<TextAreaElement>[] to IList<TableElement>[]", new List<TextAreaElement>[] { new List<TextAreaElement>() }, tables);
            assert.IsTrue(tables[0] == null, "the list of another element type is not written");
            var words = new string[] { "a" };
            var wordLists = new IList<object>[1];
            Array.Copy(new string[][] { words }, wordLists, 1);
            assert.IsTrue(wordLists[0] == words, "string[][] to IList<object>[], as in .NET");
            var objectLists = new IList<object>[1];
            Mismatch(assert, "IEnumerable<string>[] to IList<object>[]", new IEnumerable<string>[] { new List<string>() }, objectLists);
            assert.Equal(Thrown(() => Array.Copy(new object[] { new string[] { "a" } }, objectLists, 1)).Substring(0, 5), "cast ", "object[] holding a string[] to IList<object>[]");
            assert.IsTrue(objectLists[0] == null, "nothing is written into IList<object>[]");
            var strings = new List<string>();
            var sequences = new IEnumerable<string>[1];
            Array.Copy(new List<string>[] { strings }, sequences, 1);
            assert.IsTrue(sequences[0] == strings, "List<string>[] to IEnumerable<string>[], as in .NET");
            var objectSequences = new IEnumerable<object>[1];
            Array.Copy(new List<string>[] { strings }, objectSequences, 1);
            assert.IsTrue(objectSequences[0] == strings, "List<string>[] to IEnumerable<object>[], as in .NET");
            sequences = new IEnumerable<string>[1];
            assert.Equal(Thrown(() => Array.Copy(new object[] { new object() }, sequences, 1)).Substring(0, 5), "cast ", "object[] to IEnumerable<string>[]");
            assert.IsTrue(sequences[0] == null, "the plain object is not written");
            var shorts = new ushort[1][];
            Mismatch(assert, "char[][] to ushort[][]", new char[][] { new char[] { 'a' } }, shorts);
            assert.IsTrue(shorts[0] == null, "the char[] is not written");
            assert.Equal(Thrown(() => Array.Copy(new object[] { NullPrototype() }, new IShape[1], 1)).Substring(0, 5), "cast ", "an object with no prototype to an interface");
            assert.Equal(Thrown(() => Array.Copy(new object[] { NullPrototype() }, new Shape[1], 1)).Substring(0, 5), "cast ", "an object with no prototype to a class");

            var list = new List<string>();
            var lists = new IList<string>[1];
            Array.Copy(new IList<string>[] { list }, lists, 1);
            assert.IsTrue(lists[0] == list, "IList<string>[] to its own type");
            var heldLists = new List<string>[1];
            Array.Copy(new object[] { list }, heldLists, 1);
            assert.IsTrue(heldLists[0] == list, "an object[] that holds a List<string>, to List<string>[]");
            var wordArrays = new string[1][];
            Array.Copy(new string[][] { new string[] { "a" } }, wordArrays, 1);
            assert.Equal(wordArrays[0][0], "a", "string[][] to its own type");
            var objects = new object[2];
            Array.Copy(new string[][] { new string[] { "a" }, null }, objects, 2);
            assert.IsTrue(objects[0] is string[], "string[][] to object[]");
            Array.Copy(new IShape[] { new Circle() }, objects, 1);
            assert.IsTrue(objects[0] is Circle, "IShape[] to object[]");
        }

        [Script("return @:Object.create(null);")]
        private static extern object NullPrototype();

        [Script("return 16777217;")]
        private static extern float Unrounded();

        // PR #172: a float[] holds single precision values: 16777217 becomes 16777216, as in .NET.
        [Test]
        public static void RoundsToFloat(Assert assert)
        {
            var floats = new float[] { Unrounded(), 0, Unrounded(), 0.1f };
            Array.Copy(new int[] { 16777217, 16777219 }, 0, floats, 1, 1);
            assert.StrictEqual<double>(floats[1], 16777216, "int to float");
            assert.StrictEqual<double>(floats[0], 16777217d, "only the copied slice, before it");
            assert.StrictEqual<double>(floats[2], 16777217d, "only the copied slice, after it");
            Array.Copy(new long[] { 16777217 }, floats, 1);
            assert.StrictEqual<double>(floats[0], 16777216, "long to float");
            Array.Copy(new uint[] { 4294967295 }, floats, 1);
            assert.StrictEqual<double>(floats[0], 4294967296, "uint to float");
            var copy = new float[1];
            Array.Copy(floats, 3, copy, 0, 1);
            assert.StrictEqual<double>(copy[0], floats[3], "float to float is copied as it is");
        }

        private static void Mismatch(Assert assert, string name, Array source, Array destination)
        {
            assert.IsTrue(Thrown(() => Array.Copy(source, destination, 0)).StartsWith("mismatch "), name + ", length 0");
            assert.IsTrue(Thrown(() => Array.Copy(source, destination, 1)).StartsWith("mismatch "), name + ", length 1");
        }

        [Test]
        public static void WidensNumbers(Assert assert)
        {
            var longs = new long[] { 0, 0 };
            Array.Copy(new int[] { 3, -4 }, longs, 2);
            assert.StrictEqual<double>(longs[1], -4, "int to long");
            var doubles = new double[1];
            Array.Copy(new byte[] { 7 }, doubles, 1);
            assert.StrictEqual<double>(doubles[0], 7, "byte to double");
            var ints = new int[1];
            Array.Copy(new char[] { 'a' }, ints, 1);
            assert.StrictEqual<double>(ints[0], 97, "char to int");

            Array[] order = new Array[] { new sbyte[1], new short[1], new int[1], new long[1], new float[1], new double[1] };
            for (var i = 0; i < order.Length; i++)
            {
                for (var j = 0; j < order.Length; j++)
                {
                    var source = order[i];
                    var destination = order[j];
                    assert.Equal(Thrown(() => Array.Copy(source, destination, 1)) == "nothing", i <= j, "signed " + i.ToString() + " to " + j.ToString());
                }
            }

            order = new Array[] { new byte[1], new ushort[1], new uint[1], new ulong[1], new float[1], new double[1] };
            for (var i = 0; i < order.Length; i++)
            {
                for (var j = 0; j < order.Length; j++)
                {
                    var source = order[i];
                    var destination = order[j];
                    assert.Equal(Thrown(() => Array.Copy(source, destination, 1)) == "nothing", i <= j, "unsigned " + i.ToString() + " to " + j.ToString());
                }
            }

            Array[] signed = new Array[] { new sbyte[1], new short[1], new int[1], new long[1] };
            for (var i = 0; i < signed.Length; i++)
            {
                for (var j = 0; j < signed.Length; j++)
                {
                    var source = signed[i];
                    var destination = order[j];
                    assert.Equal(Thrown(() => Array.Copy(source, destination, 1)) == "nothing", i == j, "signed " + i.ToString() + " to unsigned " + j.ToString());
                    assert.Equal(Thrown(() => Array.Copy(destination, source, 1)) == "nothing", j <= i, "unsigned " + j.ToString() + " to signed " + i.ToString());
                }
            }

            var chars = new char[1];
            assert.Equal(Thrown(() => Array.Copy(chars, new ushort[1], 1)), "nothing", "char to ushort");
            assert.Equal(Thrown(() => Array.Copy(new ushort[1], chars, 1)), "nothing", "ushort to char");
            assert.Equal(Thrown(() => Array.Copy(new byte[1], chars, 1)), "nothing", "byte to char");
            assert.Equal(Thrown(() => Array.Copy(chars, new uint[1], 1)), "nothing", "char to uint");
            assert.Equal(Thrown(() => Array.Copy(chars, new float[1], 1)), "nothing", "char to float");
            assert.Equal(Thrown(() => Array.Copy(new long[1], new float[1], 1)), "nothing", "long to float");
            Mismatch(assert, "char to short", chars, new short[1]);
            Mismatch(assert, "short to char", new short[1], chars);
            Mismatch(assert, "sbyte to char", new sbyte[1], chars);
            Mismatch(assert, "char to byte", chars, new byte[1]);
            Mismatch(assert, "float to long", new float[1], new long[1]);
        }

        // PR #172: .NET keeps the bits. The expected values are from .NET 8, but for 64 bits, which a JS number does not have.
        [Test]
        public static void KeepsTheBitsWhenTheSignChanges(Assert assert)
        {
            var bytes = new byte[] { 7, 7, 7, 7 };
            Array.Copy(new sbyte[] { -1, -128, 127 }, 0, bytes, 1, 2);
            assert.Equal(bytes[0] + "," + bytes[1] + "," + bytes[2] + "," + bytes[3], "7,255,128,7", "sbyte to byte, only the range");
            var sbytes = new sbyte[3];
            Array.Copy(new byte[] { 255, 128, 127 }, sbytes, 3);
            assert.Equal(sbytes[0] + "," + sbytes[1] + "," + sbytes[2], "-1,-128,127", "byte to sbyte");

            var ushorts = new ushort[3];
            Array.Copy(new short[] { -1, -32768, 32767 }, ushorts, 3);
            assert.Equal(ushorts[0] + "," + ushorts[1] + "," + ushorts[2], "65535,32768,32767", "short to ushort");
            var shorts = new short[3];
            Array.Copy(new ushort[] { 65535, 32768, 32767 }, shorts, 3);
            assert.Equal(shorts[0] + "," + shorts[1] + "," + shorts[2], "-1,-32768,32767", "ushort to short");

            var uints = new uint[3];
            Array.Copy(new int[] { -1, int.MinValue, int.MaxValue }, uints, 3);
            assert.Equal(uints[0] + "," + uints[1] + "," + uints[2], "4294967295,2147483648,2147483647", "int to uint");
            var ints = new int[3];
            Array.Copy(new uint[] { 4294967295, 2147483648, 2147483647 }, ints, 3);
            assert.Equal(ints[0] + "," + ints[1] + "," + ints[2], "-1,-2147483648,2147483647", "uint to int");

            var ulongs = new ulong[1];
            Array.Copy(new long[] { -1 }, ulongs, 1);
            assert.Equal("" + ulongs[0], "-1", "long to ulong keeps the number, not .NET");
            var longs = new long[1];
            Array.Copy(new ulong[] { 4294967296 }, longs, 1);
            assert.Equal("" + longs[0], "4294967296", "ulong to long");

            var native = NewBytes();
            Array.Copy(new sbyte[] { -1 }, native.GetArray(), 1);
            assert.Equal((int)native[0], 255, "into a typed array");
        }

        [Test]
        public static void BoxesAndUnboxes(Assert assert)
        {
            var objects = new object[] { null, null };
            Array.Copy(new int[] { 3, 4 }, objects, 2);
            assert.IsTrue(objects[1] is int, "a boxed int is an int");
            assert.IsTrue(!(objects[1] is double), "and not a double");
            assert.Equal((int)objects[1] + 1, 5, "its value");

            var ints = new int[] { 0, 0 };
            Array.Copy(objects, ints, 2);
            assert.StrictEqual<double>(ints[0], 3, "unboxed");

            Array.Copy(new Point[] { new Point { X = 6 } }, objects, 1);
            assert.IsTrue(objects[0] is Point, "a boxed struct");
            assert.Equal(((Point)objects[0]).X, 6, "its field");
            var points = new Point[1];
            Array.Copy(objects, points, 1);
            assert.Equal(points[0].X, 6, "an unboxed struct");

            Array.Copy(new int?[] { null, 8 }, objects, 2);
            assert.IsTrue(objects[0] == null && (int)objects[1] == 8, "int? boxes as null or int");
            var nullables = new int?[] { 1, 1 };
            Array.Copy(objects, nullables, 2);
            assert.IsTrue(!nullables[0].HasValue, "null to int?");
            assert.IsTrue(nullables[1].HasValue && nullables[1].Value == 8, "int to int?");

            objects = new object[] { 1, 2, 3, 4 };
            Array.Copy(new int[] { 5, 6, 7 }, 1, objects, 2, 2);
            assert.IsTrue((int)objects[0] == 1 && (int)objects[1] == 2 && (int)objects[2] == 6 && (int)objects[3] == 7, "a range");

            // An interface, from a struct that has it. A box does not know its struct type.
            var shapes = new IShape[1];
            Array.Copy(new Dot[] { new Dot { X = 2 } }, shapes, 1);
            assert.Equal(((Dot)(object)shapes[0]).X, 2, "a struct to its interface");
            shapes = new IShape[1];
            Array.Copy(new object[] { new Dot { X = 9 } }, shapes, 1);
            assert.Equal(((Dot)(object)shapes[0]).X, 9, "a boxed struct to its interface");
            var dots = new Dot[1];
            Array.Copy(shapes, dots, 1);
            assert.Equal(dots[0].X, 9, "and back");
            assert.Equal(Thrown(() => Array.Copy(new object[] { new Point() }, shapes, 1)).Substring(0, 5), "cast ", "a boxed struct to an interface it has not");
            assert.Equal(Thrown(() => Array.Copy(new object[] { 1 }, shapes, 1)).Substring(0, 5), "cast ", "a boxed int to an interface it has not");
            Array.Copy(new object[] { true, 'c' }, objects, 2);
            assert.IsTrue(objects[0] is bool && objects[1] is char, "boxes stay as they are");
            Array.Copy(new bool[] { false }, objects, 1);
            assert.IsTrue(objects[0] is bool && !(bool)objects[0], "a boxed bool");
            Array.Copy(new char[] { 'd' }, objects, 1);
            assert.IsTrue(objects[0] is char && (char)objects[0] == 'd', "a boxed char");

            assert.Equal(Thrown(() => Array.Copy(new object[] { null }, ints, 1)), "cast System.Object to System.Int32", "null to int");
            assert.Equal(Thrown(() => Array.Copy(new object[] { null }, points, 1)).Substring(0, 5), "cast ", "null to a struct");
            assert.Equal(Thrown(() => Array.Copy(new object[] { "a" }, nullables, 1)).Substring(0, 5), "cast ", "string to int?");
            assert.Equal(Thrown(() => Array.Copy(new object[] { 1.5 }, ints, 1)), "cast System.Object to System.Int32", "double to int");
            assert.Equal(Thrown(() => Array.Copy(new object[] { "a" }, new Point[1], 1)), "cast System.Object to " + typeof(Point).FullName, "string to struct");
            assert.Equal(Join(ints), "3,4,", "a failed cast writes nothing");
        }

        [Test]
        public static void CastsReferences(Assert assert)
        {
            var circle = new Circle();
            var objects = new object[2];
            Array.Copy(new Circle[] { circle, null }, objects, 2);
            assert.IsTrue(objects[0] == (object)circle, "to a base type");
            var circles = new Circle[2];
            Array.Copy(objects, circles, 2);
            assert.IsTrue(circles[0] == circle && circles[1] == null, "back to the derived type");
            var shapes = new IShape[1];
            Array.Copy(new Circle[] { circle }, shapes, 1);
            assert.IsTrue((object)shapes[0] == (object)circle, "Circle[] to IShape[]");
            shapes = new IShape[1];
            Array.Copy(new Shape[] { circle }, shapes, 1);
            assert.IsTrue((object)shapes[0] == (object)circle, "to an interface that this element has");
            Array.Copy(new int[][] { new int[] { 1 } }, objects, 1);
            assert.IsTrue(objects[0] is int[], "an array as an object");
            var holes = new Circle[] { circle };
            Array.Copy(Holes().GetArray(), holes, 1);
            assert.IsTrue(holes[0] == null, "undefined to a derived type");

            shapes = new IShape[1];
            Array.Copy(circles, shapes, 1);
            assert.IsTrue((object)shapes[0] == (object)circle, "to an interface of the class");
            circles = new Circle[2];
            Array.Copy(shapes, circles, 1);
            assert.IsTrue(circles[0] == circle, "from an interface");
            assert.Equal(Thrown(() => Array.Copy(shapes, new Other[1], 1)).Substring(0, 5), "cast ", "from an interface to a class without it");
            assert.Equal(Thrown(() => Array.Copy(shapes, new IOther[1], 1)).Substring(0, 5), "cast ", "to another interface");
            assert.Equal(Thrown(() => Array.Copy(new IShape[1], new IOther[1], 1)), "nothing", "null to another interface");
            Array.Copy(new IShape[] { circle }, objects, 1);
            assert.IsTrue(objects[0] == (object)circle, "an interface as an object");

            assert.Equal(Thrown(() => Array.Copy(new Shape[1], circles, 0)), "nothing", "a base type, length 0");
            var two = new object[] { circle, "text" };
            circles = new Circle[2];
            assert.Equal(Thrown(() => Array.Copy(two, circles, 2)).Substring(0, 5), "cast ", "a string is no Circle");
            assert.IsTrue(circles[0] == circle && circles[1] == null, "as in .NET, the elements before it are copied");
            assert.Equal(Thrown(() => Array.Copy(new Other[] { new Other() }, shapes, 1)).Substring(0, 5), "cast ", "an element without the interface");
            assert.Equal(Thrown(() => Array.Copy(new object[] { (Action)(() => { }) }, shapes, 1)).Substring(0, 5), "cast ", "a delegate");
        }

        // The run-time type of an enum has no underlying type; an enum in an object is a box of its enum.
        [Test]
        public static void CopiesEnums(Assert assert)
        {
            var ints = new int[1];
            Array.Copy(new Level[] { Level.High }, ints, 1);
            assert.StrictEqual<double>(ints[0], 5, "enum to int");
            var levels = new Level[1];
            Array.Copy(ints, levels, 1);
            assert.IsTrue(levels[0] == Level.High, "int to enum");
            var colors = new Color[1];
            Array.Copy(new Level[] { (Level)1 }, colors, 1);
            assert.IsTrue(colors[0] == Color.Green, "enum to enum");

            var objects = new object[1];
            Array.Copy(levels, objects, 1);
            levels[0] = Level.Low;
            Array.Copy(objects, levels, 1);
            assert.IsTrue(levels[0] == Level.High, "boxed and unboxed");
            Array.Copy(new object[] { Level.High }, levels, 1);
            assert.IsTrue(levels[0] + 1 == (Level)6, "a boxed constant");
            Mismatch(assert, "double to enum", new double[1], levels);
            Mismatch(assert, "enum to bool", levels, new bool[1]);
            Mismatch(assert, "enum to string", levels, new string[1]);
            assert.Equal(Thrown(() => Array.Copy(new object[] { "a" }, levels, 1)).Substring(0, 5), "cast ", "string to enum");
        }

        // These have no run-time type Array.Copy can check: each takes only itself, or an element whose prototype is its own.
        [Test]
        public static void CopiesTypesItCannotCheck(Assert assert)
        {
            Action action = () => { };
            var actions = new Action[1];
            Array.Copy(new Action[] { action }, actions, 1);
            assert.IsTrue(actions[0] == action, "a delegate to its own type");
            assert.Equal(Thrown(() => Array.Copy(new object[] { action }, new Action[1], 1)).Substring(0, 5), "cast ", "a delegate held as an object (.NET copies it)");
            var arrays = new Array[1];
            Array.Copy(new int[][] { new int[] { 1, 2 } }, arrays, 1);
            assert.Equal(arrays[0].Length, 2, "an array to Array[]");
            var bytes = new Uint8Array[1];
            Array.Copy(new object[] { new Uint8Array(3) }, bytes, 1);
            assert.Equal(bytes[0].Length, 3, "an imported type held as an object, to its own type");
            assert.Equal(Thrown(() => Array.Copy(new int[1], bytes, 1)).Substring(0, 5), "cast ", "a number to an imported type");
            Mismatch(assert, "from an imported type", bytes, new int[1]);
            Mismatch(assert, "an imported type that extends the JS constructor of a known type", new NativeTypeError[] { new NativeTypeError() }, new string[1]);
            var types = new Type[1];
            Array.Copy(new object[] { typeof(Shape) }, types, 1);
            assert.IsTrue(types[0] == typeof(Shape), "a type held as an object");
            assert.Equal(Thrown(() => Array.Copy(WithoutElementType(new int[] { 1 }), new string[1], 1)), "mismatch an array of another bundle to System.String", "an array that does not know its element type");
            var unknown = new int[] { 7 };
            assert.Equal(Thrown(() => Array.Copy(WithoutElementType(new int[] { 1 }), WithoutElementType(unknown), 1)).Substring(0, 9), "mismatch ", "two arrays that do not know their element types");
            assert.Equal(unknown[0], 7, "two unknown element types: nothing is written");
            var held = new object[1];
            Array.Copy(WithoutElementType(new string[] { "a" }), held, 1);
            assert.IsTrue((string)held[0] == "a", "such an array to object[], as it is");
            var numbers = new Number[1];
            Array.Copy(new int[] { 5 }, numbers, 1);
            assert.IsTrue(numbers[0] == 5, "a number");

            var element = Window.Instance.Document.CreateElement("div");
            Mismatch(assert, "an element to Node[] (.NET copies it)", new Element[] { element }, new Node[1]);
            var objects = new object[1];
            Array.Copy(new Element[] { element }, objects, 1);
            assert.IsTrue(objects[0] == element, "an element as an object");
        }

        // #175: the four copies its review listed copy as .NET 8 does.
        [Test]
        public static void CopiesGenericStructsTypesAndArrays(Assert assert)
        {
            var objects = new object[1];
            Array.Copy(new Pair<int>[] { new Pair<int> { Value = 5, Count = 1 } }, objects, 1);
            assert.IsTrue(objects[0] is Pair<int>, "a closed generic struct is boxed into object[]");
            assert.IsTrue(!(objects[0] is Pair<string>), "as its own closed type");
            assert.Equal(((Pair<int>)objects[0]).Value + "," + ((Pair<int>)objects[0]).Count, "5,1", "its fields");

            var pairs = new Pair<int>[1];
            Array.Copy(new object[] { new Pair<int> { Value = 6, Count = 2 } }, pairs, 1);
            assert.Equal(pairs[0].Value + "," + pairs[0].Count, "6,2", "a boxed generic struct is unboxed into its array");
            assert.Equal(Thrown(() => Array.Copy(new object[] { new Pair<string> { Value = "s" } }, pairs, 1)).Substring(0, 5), "cast ", "a box of another closed type");
            assert.Equal(pairs[0].Value + "," + pairs[0].Count, "6,2", "it writes nothing");
            assert.Equal(Thrown(() => Array.Copy(new object[] { null }, pairs, 1)).Substring(0, 5), "cast ", "null to a generic struct");
            assert.Equal(pairs[0].Value + "," + pairs[0].Count, "6,2", "null writes nothing");

            var types = new Type[] { typeof(Shape) };
            Func<int> bound = new Receiver().Read;
            Func<int> multicast = (Func<int>)Delegate.Combine(bound, (Func<int>)(() => 1));
            assert.Equal(Thrown(() => Array.Copy(new object[] { JsFunction() }, types, 1)).Substring(0, 5), "cast ", "a JS function is no Type");
            assert.IsTrue(types[0] == typeof(Shape), "the JS function is not written");
            assert.Equal(Thrown(() => Array.Copy(new object[] { (Func<int>)(() => 1) }, types, 1)).Substring(0, 5), "cast ", "a lambda is no Type");
            assert.IsTrue(types[0] == typeof(Shape), "the lambda is not written");
            assert.Equal(Thrown(() => Array.Copy(new object[] { bound }, types, 1)).Substring(0, 5), "cast ", "a bound delegate is no Type");
            assert.IsTrue(types[0] == typeof(Shape), "the bound delegate is not written");
            assert.Equal(Thrown(() => Array.Copy(new object[] { multicast }, types, 1)).Substring(0, 5), "cast ", "a multicast delegate is no Type");
            assert.IsTrue(types[0] == typeof(Shape), "the multicast delegate is not written");
            Array.Copy(new object[] { typeof(Pair<int>) }, types, 1);
            assert.IsTrue(types[0] == typeof(Pair<int>), "a closed generic type is a Type");
            Array.Copy(new object[] { typeof(StaticHelpers) }, types, 1);
            assert.IsTrue(types[0] == typeof(StaticHelpers), "a static class is a Type");
            assert.Equal(typeof(StaticHelpers).FullName, typeof(Shape).FullName.Replace("Shape", "StaticHelpers"), "with its name, as other nested types have");
            Array.Copy(new object[] { typeof(GenericHelpers<int>) }, types, 1);
            assert.IsTrue(types[0] == typeof(GenericHelpers<int>), "a closed generic static class is a Type");
            assert.IsTrue(types[0] != typeof(GenericHelpers<string>), "of its own type arguments");
            var three = new Type[] { null, typeof(StaticHelpers), null };
            Array.Copy(new object[] { typeof(Shape), null, typeof(Shape) }, three, 3);
            assert.IsTrue(three[0] == typeof(Shape) && three[1] == null && three[2] == typeof(Shape), "a type twice and a null, in one copy");

            var arrays = new Array[] { new int[2] };
            assert.Equal(Thrown(() => Array.Copy(new object[] { NativeJsArray() }, arrays, 1)).Substring(0, 5), "cast ", "a native JS array is no Array");
            assert.Equal(arrays[0].Length, 2, "it is not written");
            assert.Equal(RegistryScans(() => Array.Copy(new object[] { new string[3] }, arrays, 1)), 0, "an array that fits scans no registry");
            assert.Equal(arrays[0].Length, 3, "an array held as an object");
            assert.IsTrue(RegistryScans(() => Thrown(() => Array.Copy(new object[] { "s" }, arrays, 1))) > 0, "an element that does not fit scans it");
            var registry = Registry();
            assert.Equal(Thrown(() => RegistryScans(() => Array.Copy(new object[] { "s" }, arrays, 1))).Substring(0, 5), "cast ", "a copy that throws out of the counter");
            assert.IsTrue(Registry() == registry, "still gets the registry back");

            var natives = new NativeArray[1];
            var native = NativeJsArray();
            Array.Copy(new object[] { native }, natives, 1);
            assert.IsTrue((object)natives[0] == native, "a native JS array goes into NativeArray[]");
        }

        // System.Array is the base of every array, as in .NET; NativeArray is not.
        [Test]
        public static void ArraysAreSystemArrays(Assert assert)
        {
            assert.IsTrue((object)new int[1] is Array, "an int[] is an Array");
            assert.IsTrue((object)new string[0][] is Array, "a string[][] is an Array");
            assert.IsTrue(!(NativeJsArray() is Array), "a native JS array is not");
            assert.IsTrue(typeof(Array) != typeof(NativeArray), "Array and NativeArray are two types");
            assert.Equal(typeof(int[]).BaseType.FullName, "System.Array", "an array type's base type");
            assert.IsTrue((object)new Array[1] is object[], "Array[] is object[]");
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
