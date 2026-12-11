//-----------------------------------------------------------------------
// <copyright file="EnumBoxTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Boxing an [Extended] enum builds valid JS and unboxes to its value (N26). A boxed enum keeps its
    /// enum type (N27). Expected values are .NET 8's, except that `+` prints an enum as its number.
    /// </summary>
    public static class EnumBoxTests
    {
        [Extended]
        public enum Ext { A = 1, B = 2 }

        public enum Plain { Zero, One }

        public static void Main()
        {
            Ext x = Ext.B;
            Plain p = Plain.One;
            object ox = x, op = p;
            Console.WriteLine("unbox " + (int)(Ext)ox + " " + (int)(Plain)op);
            Console.WriteLine("round trip " + ((Ext)ox == Ext.B ? "y" : "n") + ((Plain)op == Plain.One ? "y" : "n"));
            object[] all = { Ext.A, x, p };
            Console.WriteLine("array " + (int)(Ext)all[0] + (int)(Ext)all[1] + (int)(Plain)all[2]);
            TestBoxKeepsType(ox);
            TestRawNumber(RawOne(), RawTwo());
        }

        [Script("return 1;")]
        private static extern object RawOne();

        [Script("return 2;")]
        private static extern object RawTwo();

        private static T Cast<T>(object o) => (T)o;

        // A raw number, as server JSON gives, casts to an enum (#219).
        private static void TestRawNumber(object one, object two)
        {
            Plain? n = (Plain?)one;
            Console.WriteLine("raw " + (int)(Plain)one + (int)(Ext)two + (int)Cast<Plain>(one) + (int)n);
            Console.WriteLine("raw equals " + Y((Plain)one == Plain.One) + Y((Ext)two == Ext.B));
            object boxed = (Plain)one;
            Console.WriteLine("raw box " + Y(boxed is Plain) + (int)(Plain)boxed);
        }

        private static object Box(Plain p) => p;

        private static object BoxT<T>(T t) => t;

        private static string Y(bool b) => b ? "y" : "n";

        private static string Arm(object o) => o switch { Plain.One => "one", 1 => "int1", Plain e => "P" + (int)e, int => "int", _ => "-" };

        private static string Label(object o)
        {
            switch (o)
            {
                case Plain.One:
                    return "one";
                case Plain:
                    return "P";
                default:
                    return "-";
            }
        }

        // An enum label next to a type label: the empty string is not Plain.Zero (N33).
        private static string ZeroLabel(object o)
        {
            switch (o)
            {
                case Plain.Zero:
                    return "z";
                case string:
                    return "s";
                default:
                    return "-";
            }
        }

        // A constant, a variable and a generic box of Plain.One, next to a boxed int 1.
        private static void TestBoxKeepsType(object ext)
        {
            object c = Plain.One, v = Box(Plain.One), g = BoxT(Plain.One), i1 = 1;
            Console.WriteLine("is " + Y(c is Plain) + Y(v is Plain) + Y(g is Plain) + Y(i1 is Plain) + Y(ext is Ext));
            Console.WriteLine("is int " + Y(c is int) + Y(v is int) + Y(g is int) + Y(i1 is int) + Y(ext is int));
            Console.WriteLine("type " + Y(c.GetType() == typeof(Plain)) + Y(g.GetType() == typeof(Plain)) + Y(i1.GetType() == typeof(int)));
            Console.WriteLine("arm " + Arm(c) + " " + Arm(v) + " " + Arm(g) + " " + Arm(i1) + " " + Arm(Plain.Zero));
            Console.WriteLine("label " + Label(c) + " " + Label(Plain.Zero) + " " + Label(i1));
            Console.WriteLine("label text " + ZeroLabel("") + ZeroLabel(Plain.Zero) + ZeroLabel(0));
            Console.WriteLine("equals " + Y(c.Equals(v)) + Y(g.Equals(Plain.One)) + Y(c.Equals(i1)) + Y(i1.Equals(c)) + Y(c.GetHashCode() == v.GetHashCode()) + Y(c.GetHashCode() != 0));
            var shades = new[] { Plain.Zero, Plain.One };
            Console.WriteLine("index " + shades.IndexOf(Plain.One) + Y(shades.Contains(Plain.Zero)));
            Plain? n = Plain.One;
            object on = n;
            Console.WriteLine("nullable " + Y(on is Plain) + (int)(Plain)on);
            Console.WriteLine("plus " + c + Plain.Zero);
        }
    }
}
