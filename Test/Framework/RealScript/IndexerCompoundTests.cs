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
            Rebind();
            RefFromEnd();
            FieldReceiverOnce();
            FieldReceiverValues();
        }

        /// <summary>
        /// Lifted <c>++</c>/<c>op=</c> and <c>??=</c> on a field read its receiver once (#274).
        /// </summary>
        private static void FieldReceiverOnce()
        {
            var box = new FieldBox();
            log = "";
            Pick(box).Count++;
            Pick(box).Count += 2;
            var c = ++Pick(box).Count;
            Pick(box).Name ??= "x";
            Pick(box).Name ??= "y";
            var n = Pick(box).Name ??= "z";
            Console.WriteLine("field receiver once " + c + "," + n + " " + box.Count + "," + box.Name + " " + log);
            log = "";
        }

        /// <summary>
        /// The values of lifted <c>--</c>, <c>op=</c> and <c>??=</c> on a field, and when each
        /// part runs (#274). C# reads the receiver, then the field, then the right side.
        /// </summary>
        private static void FieldReceiverValues()
        {
            var full = new FieldBox { Count = 5 };
            var empty = new FieldBox { Count = null };
            log = "";
            var d1 = Pick(full).Count--;
            var d2 = Pick(empty).Count--;
            Console.WriteLine("field postfix " + Text(d1) + "," + Text(d2) + " " + Text(full.Count) + "," + Text(empty.Count) + " " + log);
            log = "";

            // The right side writes the field and moves the receiver: the old value and the
            // first receiver win.
            var a = new FieldBox { Count = 5 };
            var b = new FieldBox { Count = 50 };
            var holder = new BoxHolder { Box = a };
            var s1 = Pick(holder.Box).Count += Meddle(holder, b);
            var c = new FieldBox { Count = 5 };
            var d = new FieldBox { Count = 50 };
            var holder2 = new BoxHolder { Box = c };
            var s2 = holder2.Box.Count += Meddle(holder2, d);
            var e = new FieldBox { Count = 5 };
            var f = new FieldBox { Count = 50 };
            var holder3 = new BoxHolder { Box = e };
            var s5 = Pick(holder3.Box).Count += MeddleMaybe(holder3, f);
            Console.WriteLine("field rhs " + Text(s1) + "," + Text(s2) + "," + Text(s5) + " " + Text(a.Count) + "," + Text(b.Count) + "," + Text(c.Count) + "," + Text(d.Count) + "," + Text(e.Count) + "," + Text(f.Count) + " " + log);
            log = "";

            // A nullable right side runs even when the field is null.
            var none = new FieldBox { Count = null };
            var s3 = Pick(none).Count += Traced(3);
            var s4 = Pick(full).Count += Traced(null);
            Console.WriteLine("field null rhs " + Text(s3) + "," + Text(s4) + " " + Text(none.Count) + "," + Text(full.Count) + " " + log);
            log = "";

            // A non-nullable right side also runs once on a null field; the result and the
            // store stay null.
            var missing = new FieldBox { Count = null };
            var s6 = Pick(missing).Count += TracedInt(4);
            Console.WriteLine("field null int rhs " + Text(s6) + " " + Text(missing.Count) + " " + log);
            log = "";

            // The fallback runs only on a miss.
            var named = new FieldBox { Name = "a" };
            var unnamed = new FieldBox();
            var hit = Pick(named).Name ??= Fallback("b");
            var miss = Pick(unnamed).Name ??= Fallback("c");
            Console.WriteLine("field coalesce " + hit + "," + miss + " " + named.Name + "," + unnamed.Name + " " + log);
            log = "";
        }

        private static int Meddle(BoxHolder holder, FieldBox next)
        {
            log += "M";
            holder.Box.Count = 100;
            holder.Box = next;
            return 2;
        }

        private static int? MeddleMaybe(BoxHolder holder, FieldBox next) => Meddle(holder, next);

        private static int? Traced(int? value)
        {
            log += "T";
            return value;
        }

        private static int TracedInt(int value)
        {
            log += "T";
            return value;
        }

        private static string Fallback(string value)
        {
            log += "F";
            return value;
        }

        private static string Text(int? value) => value == null ? "null" : "" + value.Value;

        private class BoxHolder
        {
            public FieldBox Box;
        }

        private static FieldBox Pick(FieldBox box)
        {
            log += "P";
            return box;
        }

        private class FieldBox
        {
            public int? Count = 0;

            public string Name;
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

            var m2 = new Maybe();
            m2.Value = 1;
            log = "";
            var n4 = ++m2.Value;
            var n5 = --m2.Value;
            Console.WriteLine("value used lifted prefix " + n4 + "," + n5 + " " + m2.Value + " " + log);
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

            // The right side runs only on a miss, between the getter and the setter.
            var names2 = new Names();
            names2[0] = "x";
            log = "";
            var r5 = names2[0] ??= Load("y");
            var r6 = names2[1] ??= Load("z");
            names2[2] ??= Load("w");
            names2[2] ??= Load("v");
            var m2 = new Maybe();
            m2.Name ??= Load("n");
            var r7 = m2.Name ??= Load("q");
            var r8 = m2.Value ??= Load(4);
            Console.WriteLine("??= lazy " + r5 + "," + r6 + "," + r7 + "," + r8 + " " + names2.Dump() + " " + log);
            log = "";
        }

        private static string Load(string value)
        {
            log += "L" + value;
            return value;
        }

        private static int Load(int value)
        {
            log += "L" + value;
            return value;
        }

        private static Box current;

        private static Box spare;

        private static Box boxA;

        private static Box boxB;

        private static int slot;

        /// <summary>
        /// A getter (or Count) that reassigns the receiver field: C# already chose the receiver
        /// and the index, so the setter still runs on the first box.
        /// </summary>
        private static void Rebind()
        {
            Reset();
            var r1 = current.Number += 5;
            Rebound("rebind +=", r1);

            Reset();
            var r2 = ++current.Number;
            Rebound("rebind pre ++", r2);

            Reset();
            var r3 = current.Number++;
            Rebound("rebind post ++", r3);

            Reset();
            var r4 = current.Text ??= "t";
            Rebound("rebind ??= value", r4);

            Reset();
            current.Text ??= "t";
            Rebound("rebind ??=", 0);

            Reset();
            slot = 1;
            var r5 = current[slot] += 2;
            Rebound("rebind index +=", r5);

            Reset();
            Index end = ^1;
            current[end] = 7;
            Rebound("rebind ^1 =", 0);

            Reset();
            var r6 = current[end] = 8;
            Rebound("rebind ^1 = value", r6);

            Reset();
            var r7 = current[end] += 3;
            Rebound("rebind ^1 +=", r7);

            // The index moves the receiver to a shorter box: C# reads Count on the first one.
            Reset();
            boxA.Size = 4;
            current[^Next()] = 7;
            Rebound("rebind ^next =", 0);

            Reset();
            boxA.Size = 4;
            var r8 = current[^Next()];
            Rebound("rebind ^next read", r8);

            Reset();
            boxA.Size = 4;
            var r9 = current[^Next()] += 2;
            Rebound("rebind ^next +=", r9);
        }

        private static int Next()
        {
            log += "x";
            current = spare;
            return 1;
        }

        private static void Reset()
        {
            boxA = new Box("a");
            boxB = new Box("b");
            current = boxA;
            spare = boxB;
            log = "";
        }

        private static void Rebound(string name, object value)
        {
            Console.WriteLine(name + " " + value + " " + boxA.Dump() + " " + boxB.Dump() + " " + log);
            log = "";
        }

        private class Box
        {
            private readonly string name;

            private int number = 1;

            public int Size = 3;

            private string text;

            public Box(string name)
            {
                this.name = name;
            }

            public int Number
            {
                get { log += "g" + name; current = spare; slot = 9; return number; }
                set { log += "s" + name; number = value; }
            }

            public string Text
            {
                get { log += "g" + name; current = spare; return text; }
                set { log += "s" + name; text = value; }
            }

            public int Count
            {
                get { log += "c" + name; current = spare; return Size; }
            }

            public int this[int i]
            {
                get { log += "g" + name + i; current = spare; slot = 9; return number; }
                set { log += "s" + name + i; number = value; }
            }

            public string Dump() => name + number + (text ?? "-");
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

            // An array element is not a setter, but a receiver with side effects still runs once.
            var arr = new int[] { 1, 2, 3 };
            GetArray(arr)[^1] = 7;
            var a1 = GetArray(arr)[^2] = 5;
            GetArray(arr)[^3] += 10;
            var a2 = ++GetArray(arr)[^1];
            Console.WriteLine("array ^ " + a1 + "," + a2 + " " + arr[0] + "," + arr[1] + "," + arr[2] + " " + log);
            log = "";
        }

        private static int[] arrCurrent;

        private static int[] arrSpare;

        /// <summary>
        /// <c>ref x[^i]</c>: the address is of the element C# chose, and the parts run in
        /// argument order.
        /// </summary>
        private static void RefFromEnd()
        {
            var first = new int[] { 1, 2, 3 };
            arrCurrent = first;
            arrSpare = new int[] { 9, 9 };
            SetRef(ref arrCurrent[^NextArray()]);
            Console.WriteLine("ref ^next " + Join(first) + " " + Join(arrSpare) + " " + log);
            log = "";

            var arr = new int[] { 1, 2, 3 };
            SetRef(ref GetArray(arr)[^1]);
            SetPair(Index(5), ref GetArray(arr)[^Index(2)], Index(6));
            Console.WriteLine("ref array ^ " + Join(arr) + " " + log);
            log = "";

            // A lambda reassigns the local: C# reads Count on the box it already chose.
            var cur = new Box("a");
            var other = new Box("b");
            var firstBox = cur;
            cur.Size = 4;
            Func<int> next = () => { log += "x"; cur = other; return 1; };
            cur[^next()] = 7;
            Console.WriteLine("captured ^next = " + firstBox.Dump() + " " + other.Dump() + " " + log);
            log = "";

            cur = firstBox;
            var r = cur[^next()] += 2;
            Console.WriteLine("captured ^next += " + r + " " + firstBox.Dump() + " " + other.Dump() + " " + log);
            log = "";
        }

        private static int NextArray()
        {
            log += "x";
            arrCurrent = arrSpare;
            return 1;
        }

        private static void SetRef(ref int value)
        {
            value = 7;
        }

        private static void SetPair(int a, ref int value, int b)
        {
            value = a * 10 + b;
        }

        private static string Join(int[] values)
        {
            var text = "";
            for (var i = 0; i < values.Length; i++)
            {
                text += (i == 0 ? "" : ",") + values[i];
            }

            return text;
        }

        private static int[] GetArray(int[] array)
        {
            log += "A";
            return array;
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
