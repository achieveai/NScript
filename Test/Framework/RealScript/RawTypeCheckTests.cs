//-----------------------------------------------------------------------
// <copyright file="RawTypeCheckTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A raw JS value held as object, as server JSON gives, passes a type check of a struct when it
    /// has the JS type of the struct's values, as it passes a cast since #232 (#241). Array.Copy from
    /// object[] takes it the same way (#243). Expected values are .NET 8's, where each raw value is a
    /// box of the checked type, undefined is null, and a raw value of another JS type is a box of
    /// another type.
    /// </summary>
    public static class RawTypeCheckTests
    {
        public struct Point
        {
            public int X;
        }

        public enum Level { Low, High }

        public static void Main()
        {
            TestIs();
            TestAs();
            TestPattern();
            TestRejected();
            TestBoxes();
            TestArrayCopy();
            TestGeneric();
        }

        [Script("return 2;")]
        private static extern object RawInt();

        [Script("return 0;")]
        private static extern object RawZero();

        [Script("return 5 / 2;")]
        private static extern object RawDouble();

        [Script("return true;")]
        private static extern object RawTrue();

        [Script("return false;")]
        private static extern object RawFalse();

        [Script("return 1;")]
        private static extern object RawLevel();

        [Script("return null;")]
        private static extern object RawNull();

        [Script("return undefined;")]
        private static extern object RawUndefined();

        [Script("return \"2\";")]
        private static extern object RawString();

        [Script("return function() { return 1; };")]
        private static extern object RawFunction();

        private static string Y(bool b) => b ? "y" : "n";

        private static string Throws(Action action)
        {
            try
            {
                action();
                return "n";
            }
            catch (InvalidCastException)
            {
                return "c";
            }
            catch (Exception)
            {
                return "x";
            }
        }

        private static void TestIs()
        {
            Console.WriteLine("is "
                + Y(RawInt() is int) + Y(RawZero() is int) + Y(RawDouble() is double)
                + Y(RawTrue() is bool) + Y(RawFalse() is bool) + Y(RawLevel() is Level));
        }

        private static void TestAs()
        {
            int? i = RawInt() as int?;
            int? z = RawZero() as int?;
            double? d = RawDouble() as double?;
            bool? t = RawTrue() as bool?;
            bool? f = RawFalse() as bool?;
            Level? l = RawLevel() as Level?;
            Console.WriteLine("as "
                + Y(i.HasValue) + (i ?? -1) + " "
                + Y(z.HasValue) + (z ?? -1) + " "
                + Y(d.HasValue) + (d ?? -1) + " "
                + Y(t.HasValue) + Y(t ?? false) + " "
                + Y(f.HasValue) + Y(f ?? true) + " "
                + Y(l.HasValue) + (int)(l ?? Level.Low));
        }

        private static void TestPattern()
        {
            string s = "pattern ";
            if (RawInt() is int x)
            {
                s += "i" + (x + 1);
            }

            if (RawZero() is int zx)
            {
                s += "z" + (zx + 1);
            }

            if (RawDouble() is double dx)
            {
                s += "d" + dx;
            }

            if (RawFalse() is bool bx)
            {
                s += "b" + Y(bx);
            }

            if (RawLevel() is Level lx)
            {
                s += "l" + (int)lx;
            }

            Console.WriteLine(s);
            Console.WriteLine("switch " + Kind(RawInt()) + Kind(RawTrue()) + Kind(RawString()) + Kind(RawNull()));
        }

        private static string Kind(object o)
        {
            switch (o)
            {
                case int n:
                    return "i" + n;
                case bool b:
                    return "b" + Y(b);
                case string s:
                    return "s" + s;
                default:
                    return "-";
            }
        }

        // A raw value of another JS type is no value of the type, as in .NET.
        private static void TestRejected()
        {
            Console.WriteLine("rejected "
                + Y(RawString() is int) + Y(RawTrue() is int) + Y(RawInt() is bool)
                + Y(RawUndefined() is int) + Y(RawNull() is int) + Y(RawFunction() is int)
                + Y(RawInt() is Point) + Y(RawInt() is string) + Y(RawString() is Level));
            Console.WriteLine("rejected as "
                + Y((RawString() as int?).HasValue) + Y((RawInt() as bool?).HasValue)
                + Y((RawUndefined() as int?).HasValue) + Y((RawInt() as Point?).HasValue));
        }

        private static void TestBoxes()
        {
            object bi = 5, bt = true, bl = Level.High, bp = new Point();
            Console.WriteLine("box " + Y(bi is int) + Y(bt is bool) + Y(bl is Level) + Y(bp is Point)
                + Y(bi is bool) + Y(bt is int) + Y(bp is int) + ((bi as int?) ?? -1));
        }

        private static void TestArrayCopy()
        {
            object[] objs = { RawInt(), RawZero(), RawInt() };
            int[] ints = new int[3];
            Console.WriteLine("copy int " + Throws(() => Array.Copy(objs, ints, 3)) + " " + ints[0] + ints[1] + ints[2]);

            object[] bools = { RawTrue(), RawFalse() };
            bool[] bs = new bool[2];
            Console.WriteLine("copy bool " + Throws(() => Array.Copy(bools, bs, 2)) + " " + Y(bs[0]) + Y(bs[1]));

            object[] doubles = { RawDouble() };
            double[] ds = new double[1];
            Console.WriteLine("copy double " + Throws(() => Array.Copy(doubles, ds, 1)) + " " + ds[0]);

            object[] levels = { RawLevel() };
            Level[] ls = new Level[1];
            Console.WriteLine("copy enum " + Throws(() => Array.Copy(levels, ls, 1)) + " " + (int)ls[0]);

            object[] mixed = { RawInt(), RawString() };
            int[] mi = new int[2];
            Console.WriteLine("copy mixed " + Throws(() => Array.Copy(mixed, mi, 2)) + " " + mi[0]);
        }

        // Library code checks `value is T` with T bound at run time.
        private static void TestGeneric()
        {
            System.Collections.IList list = new System.Collections.Generic.List<int> { 5, 2 };
            int[] arr = { 5, 2 };
            string set = Throws(() => arr.SetValue(RawZero(), 0));
            Console.WriteLine("generic " + Y(IsT<int>(RawInt())) + Y(IsT<bool>(RawInt())) + " "
                + list.IndexOf(RawInt()) + Y(list.Contains(RawInt())) + " "
                + ((System.Collections.IList)arr).IndexOf(RawInt()) + " " + set + arr[0]);
        }

        private static bool IsT<T>(object o) => o is T;
    }
}
