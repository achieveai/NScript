//-----------------------------------------------------------------------
// <copyright file="NamedArgumentTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// Named arguments out of order are evaluated as written and passed in parameter order (#229).
    /// Expected output is from .NET 8.
    /// </summary>
    public static class NamedArgumentTests
    {
        private static string log = "";

        public static void Main()
        {
            var m = new Matrix();
            m[col: V("c", 1), row: V("r", 0)] = 5;
            Show("indexer set " + m.Dump());

            var x = m[col: V("c", 1), row: V("r", 0)];
            Show("indexer get " + x);

            m[col: V("c", 0), row: V("r", 1)] += 7;
            Show("indexer += " + m.Dump());

            Get(m)[col: V("c", 1), row: V("r", 0)] += 1;
            Show("indexer receiver " + m.Dump());

            var y = m[col: 1, row: 0];
            Show("indexer constants " + y);

            var n = new Matrix { [col: 1, row: 0] = 4 };
            Show("indexer initializer " + n.Dump());

            int i = 0;
            m[col: i++, row: i] = 9;
            Show("indexer later reads earlier " + m.Dump() + " i " + i);

            Show("static method " + Sub(b: V("b", 10), a: V("a", 3)));
            Show("instance method " + m.Sub(b: V("b", 10), a: V("a", 3)));
            Show("default skipped " + Three(c: V("c", 3), a: V("a", 1)));

            Func<int, int, int> sub = (a, b) => a - b;
            Show("delegate " + sub(arg2: V("b", 10), arg1: V("a", 3)));

            int Local(int a, int b) => a - b;
            Show("local function " + Local(b: V("b", 10), a: V("a", 3)));

            var p = new Point(y: V("y", 2), x: V("x", 1));
            Show("constructor " + p.X + "," + p.Y);

            var q = new Point(y: V("y", 2), x: V("x", 1)) { Z = V("z", 3) };
            Show("constructor with initializer " + q.X + "," + q.Y + "," + q.Z);

            var s = new Point(y: 2, x: 1) { Z = 3 };
            Show("constructor constants with initializer " + s.X + "," + s.Y + "," + s.Z);

            int r = 1;
            AddTo(by: V("b", 5), target: ref r);
            Show("ref " + r);
        }

        private static int V(string name, int value)
        {
            log += name;
            return value;
        }

        private static Matrix Get(Matrix m)
        {
            log += "m";
            return m;
        }

        private static void Show(string text)
        {
            Console.WriteLine(text + " " + log);
            log = "";
        }

        private static int Sub(int a, int b) => a - b;

        private static int Three(int a, int b = 20, int c = 0) => a * 100 + b * 10 + c;

        private static void AddTo(ref int target, int by) => target += by;

        private class Point
        {
            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }

            public int X { get; }

            public int Y { get; }

            public int Z { get; set; }
        }

        private class Matrix
        {
            private int[] data = new int[4];

            public int this[int row, int col]
            {
                get { log += "g" + row + col; return data[row * 2 + col]; }
                set { log += "s" + row + col; data[row * 2 + col] = value; }
            }

            public int Sub(int a, int b) => a - b;

            public string Dump() => data[0] + "," + data[1] + "," + data[2] + "," + data[3];
        }
    }
}
