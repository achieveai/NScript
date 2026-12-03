//-----------------------------------------------------------------------
// <copyright file="StringInterpolationTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// Interpolated strings (issue #169). As in StringConcatTests, nothing here may name ToString().
    /// </summary>
    public static class StringInterpolationTests
    {
        private const string Text = "const";
        private const string NoText = null;
        private const string Folded = $"{Text}-folded";
        private static int count = 2;
        private static string trace = "";
        private static string field = $"field {count} {NoText}{Text}";

        public static async Promise Main()
        {
            Values(7, 8, 1.5, 2.5f, true, 'c');
            Objects(new Named(), new Point { X = 3 }, 9);
            Zeros(0, false, '\0', 0, null);
            Nulls(null, null, null);
            Enums(StringInterpolationColor.Green, StringInterpolationFlags.A | StringInterpolationFlags.B, StringInterpolationColor.Green);
            Constants();
            Shapes(7, "s");
            Generic("T int", 5);
            Generic("T class", new Named());
            Generic<string>("T null", null);
            Generic<int?>("T int? null", null);
            GenericStruct(6);
            Order();
            Console.WriteLine(field);
            Func<string, int?, string> lambda = (text, number) => $"{text}|{number}|{text}";
            Console.WriteLine("lambda " + lambda(null, 1) + lambda("x", null));
            Console.WriteLine(await Async("a", null));
        }

        private static void Values(int n, long l, double d, float f, bool b, char c)
        {
            Console.WriteLine($"int {n} long {l} double {d} float {f} bool {b} char {c}");
            Console.WriteLine($"{n}{l}");
            Console.WriteLine($"{n + 1} {(b ? "yes" : "no")} {n} {-n}");
        }

        private static void Objects(Named named, Point point, object boxed)
        {
            Console.WriteLine($"class {named} struct {point} object {boxed}");
        }

        private static void Zeros(int n, bool b, char c, int? zero, int? none)
        {
            Console.WriteLine($"zeros [{n}] [{b}] [{zero}] [{none}]");
            Console.WriteLine($"nul char {$"{c}".Length}");
        }

        private static void Nulls(string text, object value, Named named)
        {
            Console.WriteLine($"{text} start");
            Console.WriteLine($"end {text}");
            Console.WriteLine($"nulls [{text}{text}] [{value}] [{named}] [{null}] [{NoText}]");
            Console.WriteLine("alone [" + $"{text}" + "] " + $"{text}".Length);
            Console.WriteLine("two [" + $"{text}{text}" + "]");
            Console.WriteLine("empty [" + $"" + "]");
            Console.WriteLine($"coalesce {text ?? "a"} {text ?? text ?? "b"} {text} {named?.Text ?? "c"} {value}");
        }

        private static void Enums(StringInterpolationColor color, StringInterpolationFlags flags, StringInterpolationColor? nullable)
        {
            Console.WriteLine($"enum {color} {StringInterpolationColor.Red} {StringInterpolationFlags.A}");

            // Not .NET: a [Flags] combination and a nullable enum print the number.
            Console.WriteLine($"enum numbers {flags} {nullable}");
        }

        private static void Constants()
        {
            const char letter = 'q';
            const int number = 4;
            const double half = 0.5;
            const bool yes = true;
            Console.WriteLine($"{Text} {Folded} {letter} {number} {half} {yes} {5L} {'r'} {"literal"}");
        }

        private static void Shapes(int n, string s)
        {
            Console.WriteLine($"{{n}} {{{n}}}");
            Console.WriteLine($@"{{n}} {n} ""q"" \{s}");
            Console.WriteLine($$"""{n} {{n}} "q" \""");
            Console.WriteLine($"nested {$"<{n}{$"({s})"}>"}");
            Console.WriteLine($"a{n}" + $"b{n}" + $"");
            Console.WriteLine($"{n switch
            {
                7 => "seven",
                _ => "other",
            }} newline hole");

            object boxed = $"object {n}";
            Console.WriteLine(boxed as string);
            string acc = "acc ";
            acc += $"{n}{s}";
            Console.WriteLine(acc);
        }

        private static void Generic<T>(string label, T value)
        {
            Console.WriteLine($"{label} [{value}]");
        }

        private static void GenericStruct<T>(T value) where T : struct
        {
            Console.WriteLine($"T struct [{value}]");
        }

        private static void Order()
        {
            Console.WriteLine($"order {Next(1)}{Next(2)}{Next(3)}" + trace);
        }

        private static int? Next(int n)
        {
            trace += $"|{n}";
            return n;
        }

        private static async Promise<string> Async(string first, string second)
        {
            return $"async {first} {second}{await Later("w")}{second}{first} {await Later(null)}.";
        }

        private static async Promise<string> Later(string text)
        {
            return await Promise<string>.Resolve(text);
        }

        private class Named
        {
            public string Text = "text";

            public override string ToString() { return "named"; }
        }

        private struct Point
        {
            public int X;

            public override string ToString() { return $"point {this.X}"; }
        }
    }

    public enum StringInterpolationColor
    {
        Red,
        Green
    }

    [Flags]
    public enum StringInterpolationFlags
    {
        A = 1,
        B = 2
    }
}
