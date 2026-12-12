//-----------------------------------------------------------------------
// <copyright file="OutPassThroughTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// A method passes its own <c>ref</c> or <c>out</c> parameter on as another call's <c>ref</c> or
    /// <c>out</c> argument (#218). Expected output is from .NET 8.
    /// </summary>
    public static class OutPassThroughTests
    {
        public static void Main()
        {
            Forward(out var a);
            Console.WriteLine("out on " + a);

            int b = 10;
            AddTwice(ref b);
            Console.WriteLine("ref on " + b);

            int c = 0;
            RefToOut(ref c);
            Console.WriteLine("ref on as out " + c);

            var lines = new[] { "<table>", "a", "</table>" };
            var rows = Rows(lines, 0, 0, out var end);
            Console.WriteLine("rows " + (rows == null ? "null" : rows.Length.ToString()) + " end " + end);
            rows = Rows(lines, 1, 0, out end);
            Console.WriteLine("rows " + (rows == null ? "null" : rows.Length.ToString()) + " end " + end);
        }

        private static void Forward(out int x) => Set(out x, 7);

        private static void Set(out int x, int value) => x = value;

        private static void AddTwice(ref int x)
        {
            Add(ref x, 1);
            x += 100;
            Add(ref x, 2);
        }

        private static void Add(ref int x, int y) => x += y;

        private static void RefToOut(ref int x) => Set(out x, x + 5);

        // The shape #218 was found in: the out parameter is assigned, early returns, then passed on.
        private static string[][] Rows(string[] lines, int start, int depth, out int end)
        {
            end = -1;
            if (start >= lines.Length || lines[start] != "<table>") return null;
            if (depth >= 5) return null;
            var shape = Shape(lines, start, out end);
            if (shape == null) return null;
            var rows = new string[shape.Length][];
            for (var r = 0; r < shape.Length; r++) { rows[r] = new string[shape[r]]; }
            return rows;
        }

        private static int[] Shape(string[] lines, int start, out int end)
        {
            end = lines.Length;
            return new[] { 1, 2 };
        }
    }
}
