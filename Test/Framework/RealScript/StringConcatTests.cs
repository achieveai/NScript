//-----------------------------------------------------------------------
// <copyright file="StringConcatTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    /// <summary>
    /// String + non-string operand (issue #164). JS calls toString on the operand itself,
    /// so nothing here may name ToString() or reach Console.WriteLine(object): one such call
    /// keeps every override in the bundle and the test passes without the fix.
    /// </summary>
    public static class StringConcatTests
    {
        private static string trace = "";

        public static void Main()
        {
            Primitives(7, 8, 1.5, 2.5f, true, 'c');
            Objects();
            Assignments();
            Generic("T int ", 5);
            Generic("T class ", new Named());
            Order();
            Unchanged(StringConcatColor.Green, null);
        }

        private static void Primitives(int n, long l, double d, float f, bool b, char c)
        {
            Console.WriteLine("int " + n);
            Console.WriteLine("long " + l);
            Console.WriteLine("double " + d);
            Console.WriteLine("float " + f);
            Console.WriteLine("bool " + b);
            Console.WriteLine("char " + c);
            Console.WriteLine(n + " value first " + l);

            int zero = 0;
            int? some = 4;
            Console.WriteLine("zero " + zero);
            Console.WriteLine("int? " + some);
        }

        private static void Objects()
        {
            object boxed = 9;
            object named = new Named();
            Console.WriteLine("class " + new Named());
            Console.WriteLine("derived " + new DerivedNamed());
            Console.WriteLine("struct " + new Point { X = 3 });
            Console.WriteLine("object int " + boxed);
            Console.WriteLine("object class " + named);
        }

        private static void Assignments()
        {
            int n = 7;
            string local = "local ";
            local += n;
            local += new Named();
            Console.WriteLine(local);

            Holder holder = new Holder();
            holder.Field += n;
            holder.Property += n;
            holder[0] += n;
            Console.WriteLine(holder.Field);
            Console.WriteLine(holder.Property);
            Console.WriteLine(holder[0]);
        }

        private static void Generic<T>(string label, T value)
        {
            Console.WriteLine(label + value);
        }

        private static void Order()
        {
            string result = Next(1) + "-" + Next(2) + "-" + Next(3);
            Console.WriteLine("order " + result + trace);
        }

        private static int Next(int n)
        {
            trace += "|" + n;
            return n;
        }

        // Not .NET: an enum prints its number and null prints "null".
        private static void Unchanged(StringConcatColor color, string text)
        {
            Console.WriteLine("enum " + color);
            Console.WriteLine("null " + text);
        }

        private class Named
        {
            public override string ToString() { return "named"; }
        }

        private class DerivedNamed : Named
        {
        }

        private struct Point
        {
            public int X;

            public override string ToString() { return "point " + X; }
        }

        private class Holder
        {
            private string item = "indexer ";

            public string Field = "field ";

            public string Property { get; set; } = "property ";

            public string this[int index]
            {
                get { return this.item; }
                set { this.item = value; }
            }
        }
    }

    public enum StringConcatColor
    {
        Red,
        Green
    }

    /// <summary>
    /// string.Format calls value.toString() from script (issue #164). Has its own entry point
    /// so no other code keeps the overrides.
    /// </summary>
    public static class StringFormatTests
    {
        public static void Main()
        {
            int n = 7;
            Console.WriteLine(string.Format("{0}", n));
        }
    }
}
