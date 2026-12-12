//-----------------------------------------------------------------------
// <copyright file="IndexerCompoundTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// Compound assignment, <c>??=</c> and <c>++</c>/<c>--</c> on an indexer or property that lowers to
    /// get/set calls evaluate the receiver and the index once (#217). Expected output is from .NET 8.
    /// </summary>
    public static class IndexerCompoundTests
    {
        private static string log = "";

        private static Cells cells = new Cells();

        public static void Main()
        {
            int at = 0;
            cells[at++ % 3] += 5;
            Show("+= index", at);

            cells[at++ % 3] -= 2;
            Show("-= index", at);

            cells[at++ % 3]++;
            Show("++ index", at);

            var old = cells[at++ % 3]--;
            Show("-- index value " + old, at);

            ++cells[at++ % 3];
            Show("pre ++ index", at);

            cells[at++ % 3] *= 10;
            Show("*= index", at);

            Get()[Index(1)] += 100;
            Show("+= receiver and index", at);

            Get().Total += 7;
            Show("+= property receiver", at);

            Get().Total++;
            Show("++ property receiver", at);

            var names = new Names();
            at = 0;
            names[at++] ??= "a";
            names[at++] ??= "b";
            Console.WriteLine("??= index " + names.Dump() + " at " + at + " " + log);
            log = "";

            var list = new System.Collections.Generic.List<int>();
            list.Add(1);
            list.Add(2);
            list.Add(3);
            at = 0;
            list[at++] += 10;
            list[at++]++;
            Console.WriteLine("list " + list[0] + "," + list[1] + "," + list[2] + " at " + at);

            var arr = new int[] { 1, 2, 3 };
            at = 0;
            arr[at++] += 10;
            arr[at++]++;
            Console.WriteLine("array " + arr[0] + "," + arr[1] + "," + arr[2] + " at " + at);

            var lists = new Cells[] { new Cells(), cells };
            at = 0;
            lists[at++][0] += 10;
            Console.WriteLine("nested " + lists[0].Dump() + " / " + lists[1].Dump() + " at " + at + " " + log);
            log = "";

            // A user-defined operator on an indexer element (this used to be a NotSupportedException).
            var amounts = new Amounts();
            at = 0;
            amounts[at++] += 5;
            amounts[at] += 2;
            Console.WriteLine("user operator " + amounts.Dump() + " at " + at + " " + log);
            log = "";

            // A later index changes an earlier one: C# reads the earlier one first.
            var grid = new Grid();
            at = 0;
            grid[at, at++] += 1;
            row = 1;
            grid[row, NextRow()] += 5;
            Console.WriteLine("two indices " + grid.Dump() + " at " + at + " row " + row + " " + log);
            log = "";

            // A struct receiver.
            var pair = new Pair(new int[3]);
            at = 0;
            pair[at++] += 4;
            pair[at++]++;
            Console.WriteLine("struct " + pair.Dump() + " at " + at + " " + log);
            log = "";

            ValueUsed();
            CoalesceAssign();
            FromEnd();
        }

        /// <summary>
        /// The value of <c>++</c>, <c>--</c>, <c>op=</c> and <c>=</c> on a setter (#226).
        /// </summary>
        private static void ValueUsed()
        {
            var c = new Cells();
            var v1 = ++c[0];
            var v2 = c[0] += 5;
            var v3 = c[1]--;
            var v4 = --c[1];
            var v5 = c.Total += 3;
            var v6 = ++c.Total;
            var v7 = c.Total++;
            var v8 = c[2] = 9;
            var v9 = c.Total = 20;
            Console.WriteLine("value used " + v1 + "," + v2 + "," + v3 + "," + v4 + "," + v5 + "," + v6 + "," + v7 + "," + v8 + "," + v9 + " " + c.Dump() + " " + log);
            log = "";

            var v10 = Get()[Index(2)] += 1;
            var v11 = ++Get().Total;
            Console.WriteLine("value used receiver " + v10 + "," + v11 + " " + cells.Dump() + " " + log);
            log = "";

            Func<int> add = () => c[0] += 10;
            Action bump = () => c[0]++;
            bump();
            Console.WriteLine("value used lambda " + add() + " " + c.Dump() + " " + log);
            log = "";

            var m = new Maybe();
            var n1 = ++m.Value;
            m.Value++;
            m.Value = 1;
            m.Value++;
            var n2 = m.Value++;
            var n3 = m.Value += 2;
            Console.WriteLine("value used lifted " + (n1 == null ? "null" : "" + n1) + "," + n2 + "," + n3 + " " + m.Value + " " + log);
            log = "";
        }

        /// <summary>
        /// <c>??=</c> on a setter assigns only when the value is null (#227).
        /// </summary>
        private static void CoalesceAssign()
        {
            var names = new Names();
            names[0] = "x";
            log = "";
            var r1 = names[0] ??= "y";
            var r2 = names[1] ??= "z";
            names[1] ??= "w";
            Console.WriteLine("??= set once " + r1 + "," + r2 + " " + names.Dump() + " " + log);
            log = "";

            var m = new Maybe();
            m.Value ??= 5;
            m.Value ??= 6;
            var r3 = m.Value ??= 7;
            m.Name ??= "n";
            var r4 = m.Name ??= "q";
            Console.WriteLine("??= property " + r3 + "," + r4 + " " + m.Value + "," + m.Name + " " + log);
            log = "";
        }

        /// <summary>
        /// <c>x[^i] op= y</c> through Count and this[int] evaluates the receiver once (#228).
        /// </summary>
        private static void FromEnd()
        {
            var row = new Row();
            GetRow(row)[^1] += 10;
            Console.WriteLine("^1 += " + row.Dump() + " " + log);
            log = "";

            GetRow(row)[^Index(2)]++;
            Console.WriteLine("^i ++ " + row.Dump() + " " + log);
            log = "";

            var w = GetRow(row)[^1] *= 2;
            Console.WriteLine("^1 *= value " + w + " " + row.Dump() + " " + log);
            log = "";

            var read = GetRow(row)[^3];
            Console.WriteLine("^3 read " + read + " " + log);
            log = "";

            GetRow(row)[^2] = 7;
            Console.WriteLine("^2 = " + row.Dump() + " " + log);
            log = "";

            var list = new System.Collections.Generic.List<int>();
            list.Add(1);
            list.Add(2);
            GetList(list)[^1] += 5;
            GetList(list)[^2]--;
            Console.WriteLine("list ^1 " + list[0] + "," + list[1] + " " + log);
            log = "";
        }

        private static Row GetRow(Row row)
        {
            log += "R";
            return row;
        }

        private static System.Collections.Generic.List<int> GetList(System.Collections.Generic.List<int> list)
        {
            log += "L";
            return list;
        }

        private class Maybe
        {
            private int? value;

            private string name;

            public int? Value
            {
                get { log += "gV"; return value; }
                set { log += "sV"; this.value = value; }
            }

            public string Name
            {
                get { log += "gN"; return name; }
                set { log += "sN"; name = value; }
            }
        }

        private class Row
        {
            private int[] data = new int[] { 1, 2, 3 };

            public int Count
            {
                get { log += "c"; return data.Length; }
            }

            public int this[int i]
            {
                get { log += "g" + i; return data[i]; }
                set { log += "s" + i; data[i] = value; }
            }

            public string Dump() => data[0] + "," + data[1] + "," + data[2];
        }

        private static int row;

        private static int NextRow()
        {
            log += "n";
            row = 0;
            return 1;
        }

        private static Cells Get()
        {
            log += "r";
            return cells;
        }

        private static int Index(int i)
        {
            log += "i" + i;
            return i;
        }

        private static void Show(string name, int at)
        {
            Console.WriteLine(name + " " + cells.Dump() + " at " + at + " " + log);
            log = "";
        }

        private class Cells
        {
            private int[] data = new int[3];

            private int total;

            public int this[int i]
            {
                get { log += "g" + i; return data[i]; }
                set { log += "s" + i; data[i] = value; }
            }

            public int Total
            {
                get { log += "gT"; return total; }
                set { log += "sT"; total = value; }
            }

            public string Dump() => data[0] + "," + data[1] + "," + data[2] + " T" + total;
        }

        private class Names
        {
            private string[] data = new string[3];

            public string this[int i]
            {
                get { log += "g" + i; return data[i]; }
                set { log += "s" + i; data[i] = value; }
            }

            public string Dump() => (data[0] ?? "-") + "," + (data[1] ?? "-") + "," + (data[2] ?? "-");
        }

        private class Amount
        {
            public Amount(int value) { Value = value; }

            public int Value { get; }

            public static Amount operator +(Amount amount, int add) => new Amount(amount.Value + add);
        }

        private class Amounts
        {
            private Amount[] data = new Amount[] { new Amount(1), new Amount(2) };

            public Amount this[int i]
            {
                get { log += "g" + i; return data[i]; }
                set { log += "s" + i; data[i] = value; }
            }

            public string Dump() => data[0].Value + "," + data[1].Value;
        }

        private class Grid
        {
            private int[] data = new int[4];

            public int this[int r, int c]
            {
                get { log += "g" + r + c; return data[r * 2 + c]; }
                set { log += "s" + r + c; data[r * 2 + c] = value; }
            }

            public string Dump() => data[0] + "," + data[1] + "," + data[2] + "," + data[3];
        }

        private struct Pair
        {
            private int[] data;

            public Pair(int[] data) { this.data = data; }

            public int this[int i]
            {
                get { log += "g" + i; return data[i]; }
                set { log += "s" + i; data[i] = value; }
            }

            public string Dump() => data[0] + "," + data[1] + "," + data[2];
        }
    }
}
