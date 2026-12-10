//-----------------------------------------------------------------------
// <copyright file="Lang11ListPatternExecutionTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// V8 runtime execution coverage for C# 11 list patterns (<c>[1, 2, ..]</c>) and slice
    /// patterns (<c>..</c>, <c>.. var rest</c>). Same harness shape as
    /// <c>Lang9PatternExecutionTests</c>: <c>Main()</c> prints tokens that are snapshot-compared.
    /// </summary>
    public class Lang11ListPatternExecutionTests
    {
        public static void Main()
        {
            TestExactLength();
            TestSliceWithoutCapture();
            TestSliceWithCapture();
            TestFromEndElements();
            TestNestedSubpatterns();
            TestMismatches();
            TestNullAndEmpty();
            TestListsAndStrings();
            TestSwitchArms();
            TestSwitchStatementLabels();
            TestDesignation();
            TestScrutineeReadOnce();
            TestStringSlice();
            TestObjectElements();
            TestGenericArray();
        }

        private static string YesNo(bool value) => value ? "y" : "n";

        private static void TestExactLength()
        {
            int[] three = { 1, 2, 3 };
            Console.WriteLine("exact:" + YesNo(three is [1, 2, 3]));
            Console.WriteLine("exact-short:" + YesNo(three is [1, 2]));
            Console.WriteLine("exact-long:" + YesNo(three is [1, 2, 3, 4]));
            Console.WriteLine("exact-wrong:" + YesNo(three is [1, 2, 4]));
            Console.WriteLine("exact-discards:" + YesNo(three is [_, _, _]));
            Console.WriteLine("exact-var:" + (three is [var a, _, var c] ? a + "," + c : "n"));
        }

        private static void TestSliceWithoutCapture()
        {
            int[] five = { 1, 2, 3, 4, 5 };
            Console.WriteLine("prefix:" + YesNo(five is [1, 2, ..]));
            Console.WriteLine("suffix:" + YesNo(five is [.., 4, 5]));
            Console.WriteLine("both:" + YesNo(five is [1, .., 5]));
            Console.WriteLine("all:" + YesNo(five is [..]));
            Console.WriteLine("prefix-miss:" + YesNo(five is [2, ..]));
            Console.WriteLine("suffix-miss:" + YesNo(five is [.., 4]));

            // The slice may be empty: [1, .., 2] matches [1, 2].
            int[] two = { 1, 2 };
            Console.WriteLine("empty-slice:" + YesNo(two is [1, .., 2]));
            Console.WriteLine("too-short:" + YesNo(two is [1, _, .., 2]));
        }

        private static string Join(int[] values)
        {
            if (values == null)
            {
                return "null";
            }

            var text = "";
            for (var i = 0; i < values.Length; i++)
            {
                text += (i == 0 ? "" : ",") + values[i];
            }

            return text;
        }

        private static void TestSliceWithCapture()
        {
            int[] five = { 1, 2, 3, 4, 5 };
            Console.WriteLine("rest-mid:" + (five is [1, .. var mid, 5] ? Join(mid) : "n"));
            Console.WriteLine("rest-tail:" + (five is [_, .. var tail] ? Join(tail) : "n"));
            Console.WriteLine("rest-head:" + (five is [.. var head, _, _] ? Join(head) : "n"));
            Console.WriteLine("rest-empty:" + (five is [1, 2, 3, 4, .. var none, 5] ? Join(none) + "|" + none.Length : "n"));

            // A slice with a nested pattern.
            Console.WriteLine("slice-pattern:" + YesNo(five is [1, .. [2, 3, 4], 5]));
            Console.WriteLine("slice-pattern-miss:" + YesNo(five is [1, .. [2, 3], 5]));
            Console.WriteLine("slice-length:" + YesNo(five is [_, .. { Length: 3 }, _]));

            // The same helper as a C# 8 range: `a[1..^1]` is RuntimeHelpers.GetSubArray.
            Console.WriteLine("range:" + Join(five[1..^1]));
            Console.WriteLine("range-from:" + Join(five[2..]));
            Console.WriteLine("range-to:" + Join(five[..2]));
            Console.WriteLine("range-end:" + Join(five[^2..]));
        }

        private static void TestFromEndElements()
        {
            int[] values = { 10, 20, 30, 40 };
            Console.WriteLine("last:" + (values is [.., var last] ? last.ToString() : "n"));
            Console.WriteLine("last-two:" + (values is [.., var x, var y] ? x + "," + y : "n"));
            Console.WriteLine("first-last:" + (values is [var f, .., var l] ? f + "," + l : "n"));
        }

        private static void TestNestedSubpatterns()
        {
            int[] values = { 1, 5, 10 };
            Console.WriteLine("relational:" + YesNo(values is [< 2, > 4 and < 6, >= 10]));
            Console.WriteLine("relational-miss:" + YesNo(values is [< 2, > 5, ..]));
            Console.WriteLine("or:" + YesNo(values is [1 or 2, ..]));
            Console.WriteLine("not:" + YesNo(values is [not 0, ..]));

            int[][] jagged = { new[] { 1, 2 }, new[] { 3 } };
            Console.WriteLine("jagged:" + YesNo(jagged is [[1, ..], [3]]));
            Console.WriteLine("jagged-miss:" + YesNo(jagged is [[1, ..], [4]]));
            Console.WriteLine("jagged-capture:" + (jagged is [[_, var inner], ..] ? inner.ToString() : "n"));

            var points = new[] { new Item("a", 1), new Item("b", 2) };
            Console.WriteLine("props:" + YesNo(points is [{ Name: "a" }, { Value: > 1 }]));
            Console.WriteLine("props-miss:" + YesNo(points is [{ Name: "b" }, ..]));
            Console.WriteLine("props-rest:" + (points is [_, .. var more] ? more.Length + ":" + more[0].Name : "n"));
            Console.WriteLine("in-property:" + YesNo(new Holder(new[] { 7, 8 }) is { Values: [7, ..] }));
            Console.WriteLine("in-property-ext:" + YesNo(new Holder(new[] { 7, 8 }) is { Values.Length: 2, Values: [_, 8] }));
        }

        private static void TestMismatches()
        {
            int[] values = { 1, 2, 3 };
            Console.WriteLine("mis-length:" + YesNo(values is [_, _]));
            Console.WriteLine("mis-min:" + YesNo(values is [_, _, _, _, ..]));
            Console.WriteLine("mis-element:" + YesNo(values is [_, 9, _]));
            Console.WriteLine("mis-last:" + YesNo(values is [.., 9]));
            Console.WriteLine("not-list:" + YesNo(values is not [1, ..]));
        }

        private static void TestNullAndEmpty()
        {
            int[] none = null;
            int[] empty = new int[0];
            Console.WriteLine("null:" + YesNo(none is [..]));
            Console.WriteLine("null-empty:" + YesNo(none is []));
            Console.WriteLine("empty:" + YesNo(empty is []));
            Console.WriteLine("empty-slice:" + YesNo(empty is [..]));
            Console.WriteLine("empty-one:" + YesNo(empty is [_]));
            Console.WriteLine("empty-rest:" + (empty is [.. var rest] ? "len" + rest.Length : "n"));
        }

        private static void TestListsAndStrings()
        {
            // RealScript has its own List<T>; this is the mscorlib one.
            var list = new System.Collections.Generic.List<int> { 4, 5, 6 };
            Console.WriteLine("list:" + YesNo(list is [4, 5, 6]));
            Console.WriteLine("list-prefix:" + YesNo(list is [4, ..]));
            Console.WriteLine("list-last:" + (list is [.., var last] ? last.ToString() : "n"));
            Console.WriteLine("list-miss:" + YesNo(list is [5, ..]));

            System.Collections.Generic.IList<int> ilist = list;
            Console.WriteLine("ilist:" + YesNo(ilist is [_, 5, _]));

            var word = "hello";
            Console.WriteLine("string:" + YesNo(word is ['h', .., 'o']));
            Console.WriteLine("string-miss:" + YesNo(word is ['x', ..]));
            Console.WriteLine("string-len:" + YesNo(word is [_, _, _, _, _]));
        }

        private static string Describe(int[] values)
            => values switch
            {
                null => "null",
                [] => "empty",
                [var only] => "one:" + only,
                [var first, .., var last] when first == last => "same-ends",
                [0, ..] => "starts-zero",
                [.., 0] => "ends-zero",
                [_, _] => "pair",
                _ => "many",
            };

        private static void TestSwitchArms()
        {
            Console.WriteLine(Describe(null));
            Console.WriteLine(Describe(new int[0]));
            Console.WriteLine(Describe(new[] { 7 }));
            Console.WriteLine(Describe(new[] { 3, 9, 3 }));
            Console.WriteLine(Describe(new[] { 0, 1, 2 }));
            Console.WriteLine(Describe(new[] { 1, 2, 0 }));
            Console.WriteLine(Describe(new[] { 1, 2 }));
            Console.WriteLine(Describe(new[] { 1, 2, 3 }));
        }

        private static string Classify(object value)
        {
            switch (value)
            {
                case int[] and [1, ..]:
                    return "case:starts-one";
                case int[] and [.., var last] when last > 100:
                    return "case:big-last";
                case string and [.., '!']:
                    return "case:shout";
                case null:
                    return "case:null";
                default:
                    return "case:other";
            }
        }

        private static void TestSwitchStatementLabels()
        {
            Console.WriteLine(Classify(new[] { 1, 2 }));
            Console.WriteLine(Classify(new[] { 2, 200 }));
            Console.WriteLine(Classify(new[] { 2, 3 }));
            Console.WriteLine(Classify("hey!"));
            Console.WriteLine(Classify("hey"));
            Console.WriteLine(Classify(null));
        }

        private static void TestDesignation()
        {
            object boxed = new[] { 1, 2, 3 };
            Console.WriteLine("typed:" + (boxed is int[] and [1, ..] arr ? "len" + arr.Length : "n"));
            Console.WriteLine("typed-miss:" + YesNo(boxed is string and [..]));
            int[] values = { 1, 2 };
            Console.WriteLine("named:" + (values is [1, _] whole ? Join(whole) : "n"));
        }

        private static int calls;

        private static int[] Fetch()
        {
            calls++;
            return new[] { 1, 2, 3 };
        }

        private static void TestScrutineeReadOnce()
        {
            calls = 0;
            var matched = Fetch() is [1, .., 3];
            Console.WriteLine("once:" + YesNo(matched) + " calls:" + calls);
        }

        private static void TestStringSlice()
        {
            var text = "<tag>";
            Console.WriteLine("str-slice:" + (text is ['<', .. var inner, '>'] ? inner : "n"));
            Console.WriteLine("str-slice-empty:" + ("<>" is ['<', .. var none, '>'] ? "[" + none + "]" : "n"));
            Console.WriteLine("str-slice-pattern:" + YesNo(text is ['<', .. "tag", '>']));

            // Uneven ends, so swapped start and end offsets would show.
            Console.WriteLine("str-slice-head:" + ("hello" is [.. var h, 'o'] ? h : "n"));
            Console.WriteLine("str-slice-uneven:" + ("ab!!" is ['a', .. var m, '!', '!'] ? m : "n"));
        }

        private static void TestObjectElements()
        {
            object[] mixed = { 1, "two", null };
            Console.WriteLine("obj:" + YesNo(mixed is [1, "two", null]));
            Console.WriteLine("obj-type:" + YesNo(mixed is [int, string, _]));
            Console.WriteLine("obj-long:" + YesNo(mixed is [1L, ..]));
        }

        private static int TailLength<T>(T[] values) => values is [_, .. var rest] ? rest.Length : -1;

        private static void TestGenericArray()
        {
            Console.WriteLine("generic-int:" + TailLength(new[] { 1, 2, 3 }));
            Console.WriteLine("generic-string:" + TailLength(new[] { "a", "b" }));
            Console.WriteLine("generic-empty:" + TailLength(new int[0]));
        }

        public class Item
        {
            public Item(string name, int value)
            {
                Name = name;
                Value = value;
            }

            public string Name { get; }

            public int Value { get; }
        }

        public class Holder
        {
            public Holder(int[] values) => Values = values;

            public int[] Values { get; }
        }
    }
}
