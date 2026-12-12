//-----------------------------------------------------------------------
// <copyright file="RawUnboxTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A raw JS value held as object, as server JSON gives, unboxes to the value (#232). A real box
    /// still unboxes. Expected values are .NET 8's, where each raw value is a box of the cast's type.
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

        public static void Main()
        {
            TestRaw();
            TestBoxes();
        }

        [Script("return 2;")]
        private static extern object RawInt();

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

        private static T Cast<T>(object o) => (T)o;

        private static string Y(bool b) => b ? "y" : "n";

        private static void TestRaw()
        {
            object i = RawInt(), d = RawDouble(), t = RawTrue(), f = RawFalse();
            object l = RawLong(), c = RawChar(), b = RawByte(), fl = RawFloat();
            Console.WriteLine("int " + (int)i + " " + ((int)i + 1) + " " + Cast<int>(i));
            Console.WriteLine("double " + (double)d + " " + Cast<double>(d));
            Console.WriteLine("bool " + Y((bool)t) + Y((bool)f) + Y(Cast<bool>(t)) + Y(!(bool)f));
            Console.WriteLine("long " + (long)l);
            Console.WriteLine("char " + (int)(char)c + " " + Y((char)c == 'A'));
            Console.WriteLine("byte " + (byte)b + " float " + (float)fl);

            int? n = (int?)i;
            bool? nb = (bool?)t;
            double? nd = (double?)d;
            object none = null;
            int? nn = (int?)none;
            Console.WriteLine("nullable " + Y(n.HasValue) + n.Value + " " + Y(nb.Value) + " " + nd.Value + " " + Y(nn.HasValue));

            object rebox = (int)i;
            Console.WriteLine("rebox " + Y(rebox is int) + (int)rebox);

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
            object bi = 5, bd = 1.25, bt = true, bc = 'B', bl = 4L;
            object bp = new Point(3);
            object bn = (int?)7;
            Console.WriteLine("box " + (int)bi + " " + (double)bd + " " + Y((bool)bt) + " " + (int)(char)bc + " " + (long)bl);
            Console.WriteLine("box struct " + ((Point)bp).X + " " + Cast<Point>(bp).X);
            Console.WriteLine("box nullable " + (int)bn + " " + ((int?)bn).Value + " " + Cast<int>(bi));
        }
    }
}
