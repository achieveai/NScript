//-----------------------------------------------------------------------
// <copyright file="RawUnboxTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A raw JS value held as object, as server JSON gives, unboxes to the value when it has the JS
    /// type of the cast's values (#232). Any other raw value throws, and a real box still unboxes.
    /// Expected values are .NET 8's, where each raw value is a box of the cast's type, undefined is
    /// null, and a raw value of another JS type is a box of another type.
    /// </summary>
    public static class RawUnboxTests
    {
        public struct Point
        {
            public int X;

            public Point(int x)
            {
                this.X = x;
            }
        }

        public enum Level { Low, High }

        private static int sink;

        public static void Main()
        {
            TestRaw();
            TestBoxes();
            TestInvalid();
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

        [Script("return 9007199254740991;")]
        private static extern object RawLong();

        [Script("return 65;")]
        private static extern object RawChar();

        [Script("return 200;")]
        private static extern object RawByte();

        [Script("return 3 / 2;")]
        private static extern object RawFloat();

        [Script("return null;")]
        private static extern object RawNull();

        [Script("return undefined;")]
        private static extern object RawUndefined();

        [Script("return \"2\";")]
        private static extern object RawString();

        [Script("return \"false\";")]
        private static extern object RawFalseString();

        [Script("return function() { return 1; };")]
        private static extern object RawFunction();

        // Strict: undefined is not false.
        [Script("return value === false;")]
        private static extern bool IsExactlyFalse(bool value);

        private static T Cast<T>(object o) => (T)o;

        private static string Y(bool b) => b ? "y" : "n";

        private static string Throws(Action action)
        {
            try
            {
                action();
                return "n";
            }
            catch (Exception)
            {
                return "y";
            }
        }

        // "c" only for InvalidCastException; "x" for any other exception, "n" for none.
        private static string CastFails(Action action)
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

        private static void TestRaw()
        {
            object i = RawInt(), d = RawDouble(), t = RawTrue(), f = RawFalse();
            object l = RawLong(), c = RawChar(), b = RawByte(), fl = RawFloat(), z = RawZero();
            Console.WriteLine("int " + (int)i + " " + ((int)i + 1) + " " + Cast<int>(i));
            Console.WriteLine("zero " + (int)z + " " + Cast<int>(z) + " " + ((int)z + 1));
            Console.WriteLine("double " + (double)d + " " + Cast<double>(d));
            Console.WriteLine("bool " + Y((bool)t) + Y((bool)f) + Y(Cast<bool>(t)) + Y(!(bool)f));
            Console.WriteLine("false " + Y(IsExactlyFalse((bool)f)) + Y(IsExactlyFalse(Cast<bool>(f))) + Y(IsExactlyFalse(((bool?)f).Value)));
            Console.WriteLine("long " + (long)l);
            Console.WriteLine("char " + (int)(char)c + " " + Y((char)c == 'A'));
            Console.WriteLine("byte " + (byte)b + " float " + (float)fl);
            Console.WriteLine("enum " + (int)(Level)RawInt() + (int)Cast<Level>(z));

            int? n = (int?)i;
            int? nz = (int?)z;
            bool? nb = (bool?)t;
            double? nd = (double?)d;
            object none = null;
            int? nn = (int?)none;
            Console.WriteLine("nullable " + Y(n.HasValue) + n.Value + " " + Y(nb.Value) + " " + nd.Value + " " + Y(nn.HasValue) + " " + Y(nz.HasValue) + nz.Value);
            Console.WriteLine("nullable null " + Y(((int?)RawNull()).HasValue) + Y(((int?)RawUndefined()).HasValue));

            object rebox = (int)i;
            Console.WriteLine("rebox " + Y(rebox is int) + (int)rebox);

            object roundTrip = (int?)null;
            Console.WriteLine("null round trip " + Y(roundTrip == null) + Y(((int?)roundTrip).HasValue));

            object[] all = { RawInt(), RawInt(), RawInt() };
            int sum = 0;
            foreach (int x in all)
            {
                sum += x;
            }

            Console.WriteLine("foreach " + sum);
        }

        private static void TestBoxes()
        {
            object bi = 5, bd = 1.25, bt = true, bc = 'B', bl = 4L, bf = false;
            object bp = new Point(3);
            object bn = (int?)7;
            Console.WriteLine("box " + (int)bi + " " + (double)bd + " " + Y((bool)bt) + " " + (int)(char)bc + " " + (long)bl);
            Console.WriteLine("box false " + Y(IsExactlyFalse((bool)bf)) + Y(IsExactlyFalse(Cast<bool>(bf))));
            Console.WriteLine("box struct " + ((Point)bp).X + " " + Cast<Point>(bp).X);
            Console.WriteLine("box nullable " + (int)bn + " " + ((int?)bn).Value + " " + Cast<int>(bi));

            object[] boxes = { 1, 2, 3 };
            int sum = 0;
            foreach (int x in boxes)
            {
                sum += x;
            }

            Console.WriteLine("box foreach " + sum);
        }

        // A raw value of another JS type is no value of the type: the cast throws InvalidCastException
        // (#232). Null and undefined (null in .NET) only have to throw: .NET throws another exception.
        private static void TestInvalid()
        {
            Console.WriteLine("invalid null "
                + Throws(() => sink = (int)RawUndefined())
                + Throws(() => sink = Cast<int>(RawUndefined()))
                + Throws(() => sink = (int)RawNull())
                + Throws(() => sink = Cast<int>(RawNull()))
                + Throws(() => sink = (int)(Level)RawUndefined()));
            Console.WriteLine("invalid int "
                + CastFails(() => sink = (int)RawString())
                + CastFails(() => sink = Cast<int>(RawString()))
                + CastFails(() => sink = (int)RawFunction())
                + CastFails(() => sink = Cast<int>(RawFunction())));
            Console.WriteLine("invalid other "
                + CastFails(() => sink = (bool)RawFalseString() ? 1 : 0)
                + CastFails(() => sink = Cast<bool>(RawFalseString()) ? 1 : 0)
                + CastFails(() => sink = (bool)RawInt() ? 1 : 0)
                + CastFails(() => sink = ((Point)RawInt()).X)
                + CastFails(() => sink = Cast<Point>(RawInt()).X)
                + CastFails(() => sink = (int)(Level)RawString()));

            // A rejected value leaves the list as it was: the cast throws before anything is written.
            IList list = new System.Collections.Generic.List<int>();
            list.Add(7);
            string added = Throws(() => list.Add(RawUndefined()))
                + Throws(() => list.Add(RawString()))
                + Throws(() => list.Add(RawFunction()))
                + Throws(() => list[0] = RawString());
            System.Collections.Generic.List<int> ints = (System.Collections.Generic.List<int>)list;
            Console.WriteLine("list add " + added + " " + list.Count + " " + (ints[0] + 1));
            list.Add(RawInt());
            list.Add(RawZero());
            Console.WriteLine("list add raw " + list.Count + " " + (ints[0] + 1) + " " + (ints[1] + 1) + " " + (ints[2] + 1));
        }
    }
}
