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
