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

            SetTo(by: V("b", 5), target: out var output);
            Show("out " + output);

            Show("params array " + Pack(rest: Numbers("a", new[] { 7, 8 }), first: V("f", 1)));

            // An initializer's index arguments run after the constructor and before the value.
            var board = new Board(V("k", 1)) { [col: V("c", 1), row: V("r", 0)] = V("v", 6) };
            Show("initializer effects " + board.Dump());

            var w = m[col: V("c", 0), row: V("r", 0)] = V("v", 3);
            Show("indexer set value " + w + " " + m.Dump());

            int j = 0;
            var w2 = m[col: V("c", 1), row: j] = (j = 1) + 2;
            Show("value changes a later index " + w2 + " " + m.Dump() + " j " + j);

            var at = new Cell { Value = 1 };
            m[col: at.Value, row: 0] += 10;
            Show("indexer += field argument " + m.Dump());

            int r2 = 1;
            var adder = new Adder(by: V("b", 5), target: ref r2) { Z = 1 };
            Show("constructor ref with initializer " + r2 + " " + adder.Z);

            var cell = new Cell();
            new Adder(by: V("b", 4), target: ref Of(cell).Value) { Z = 1 };
            Show("constructor ref field with initializer " + cell.Value);

            var setter = new Setter(by: V("b", 5), output: out var o2) { Z = 2 };
            Show("constructor out with initializer " + o2 + " " + setter.Z);

            // A native field can be a JS accessor: an out argument writes it and never reads it.
            var native = NamedArgumentNative.Create();
            new Setter(by: V("b", 5), output: out Of(native).Value) { Z = 2 };
            var gets = NamedArgumentNative.Gets(native);
            Show("constructor out native field " + native.Value + " gets " + gets);

            // The first argument as written throws first: a null read before a bad cast.
            var pair = new Pair();
            Pair none = null;
            object wrong = "x";
            try
            {
                var e1 = pair[b: none.Next, a: (Pair)wrong];
                Show("exception order none");
            }
            catch (Exception e)
            {
                Show("exception order " + Kind(e));
            }

            try
            {
                new Duo(b: none.Next, a: (Pair)wrong) { Z = 1 };
                Show("exception order constructor none");
            }
            catch (Exception e)
            {
                Show("exception order constructor " + Kind(e));
            }

            // The last index fails before the right side does.
            try
            {
                var e2 = pair[b: pair, a: none.Next] = (Pair)wrong;
                Show("exception order assignment none");
            }
            catch (Exception e)
            {
                Show("exception order assignment " + Kind(e));
            }

            // A ref to a field of null fails where it is written, before later arguments run.
            Cell missing = null;
            try
            {
                new Bumper(target: ref missing.Value, by: V("b", 4)) { Z = 1 };
                Show("constructor ref null none");
            }
            catch (Exception e)
            {
                Show("constructor ref null " + Kind(e));
            }

            // A native field is not read: only its receiver is checked, before later arguments.
            NamedArgumentNative absent = null;
            try
            {
                new Bumper(target: ref absent.Value, by: V("b", 4)) { Z = 1 };
                Show("constructor ref native null none");
            }
            catch (Exception e)
            {
                Show("constructor ref native null " + Kind(e));
            }

            // A native value can be falsy (0) without being null: later arguments run, the write lands.
            var zero = NamedArgumentFalsy.Zero();
            new Bumper(target: ref zero.Slot, by: V("b", 4)) { Z = 1 };
            Show("constructor ref falsy native " + NamedArgumentFalsy.Stored());
        }

        /// <summary>
        /// A bad cast or a null read. NScript throws a bare string for a bad cast, which has no
        /// message; .NET's message says "cast".
        /// </summary>
        private static string Kind(Exception e)
        {
            if (e is NullReferenceException)
            { return "null"; }

            var message = e.Message;
            return string.IsNullOrEmpty(message) || message.ToLower().IndexOf("cast") >= 0 ? "cast" : "null";
        }

        private class Duo
        {
            public Duo(Pair a, Pair b)
            {
                log += "d";
            }

            public int Z { get; set; }
        }

        private class Bumper
        {
            public Bumper(int by, ref int target)
            {
                target += by;
            }

            public int Z { get; set; }
        }

        private class Cell
        {
            public int Value;
        }

        private static Cell Of(Cell cell)
        {
            log += "o";
            return cell;
        }

        private static NamedArgumentNative Of(NamedArgumentNative native)
        {
            log += "o";
            return native;
        }

        private class Pair
        {
            public Pair Next = null;

            public Pair this[Pair a, Pair b]
            {
                get { return a; }
                set { log += "s"; }
            }
        }

        private static int[] Numbers(string name, int[] values)
        {
            log += name;
            return values;
        }

        private static string Pack(int first, params int[] rest) => first + ":" + rest.Length + ":" + rest[0];

        private static void SetTo(out int target, int by) => target = by + 1;

        private class Adder
        {
            public Adder(ref int target, int by)
            {
                target += by;
            }

            public int Z { get; set; }
        }

        private class Setter
        {
            public Setter(out int output, int by)
            {
                output = by + 1;
            }

            public int Z { get; set; }
        }

        private class Board
        {
            private int[] data = new int[4];

            public Board(int k)
            {
                log += "n";
            }

            public int this[int row, int col]
            {
                get { log += "g" + row + col; return data[row * 2 + col]; }
                set { log += "s" + row + col; data[row * 2 + col] = value; }
            }

            public string Dump() => data[0] + "," + data[1] + "," + data[2] + "," + data[3];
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
