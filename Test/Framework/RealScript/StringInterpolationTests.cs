//-----------------------------------------------------------------------
// <copyright file="StringInterpolationTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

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
            NullText(new NullTextClass(), new NullTextClass(), new NullTextStruct { X = 1 }, new NullTextStruct { X = 2 }, null);
            Falsy(0, false, "", 0.0);
            Others(new RegularExpression("a+"), new int[] { 1, 2 }, () => 1);
            NoRuntimeType(StringInterpolationExtended.Two, StringInterpolationExtended.Two, null, StringInterpolationImported.Two);
            MarkedEnums(StringInterpolationExtended.Two, StringInterpolationImported.Two, null, 1);
            NoOverride((1, "b"), (1, 2), null, new Size { Width = 1 }, new Size(), new KeyValuePair<int, string>(1, "a"));
            Generic("T tuple", (1, 2));
            Generic("T struct", new Size());
            NotClasses(new StringInterpolationJson(), new { A = 1 }, Async("a", null), (1, 2), new Size());
            Console.WriteLine(await Async("a", null));
        }

        // Every use that names the enum at run time; the text stays the number.
        private static void MarkedEnums(StringInterpolationExtended value, StringInterpolationImported imported, StringInterpolationExtended? none, int number)
        {
            object box = value;
            object importedBox = imported;
            object noneBox = none;
            object someBox = (StringInterpolationExtended?)value;
            object numberBox = number;
            object text = "text";
            Console.WriteLine("boxed " + value + imported + StringInterpolationExtended.One + box + importedBox + (noneBox == null ? "null" : "value") + someBox);
            Console.WriteLine("unboxed " + (int)(StringInterpolationExtended)box + (int)(StringInterpolationImported)importedBox);
            Console.WriteLine("cast " + (int)(StringInterpolationExtended)number + (int)(StringInterpolationExtended)(number + 0.7) + (int)(StringInterpolationImported)number);
            Console.WriteLine("is not " + (text is StringInterpolationExtended) + (text is StringInterpolationImported) + (noneBox is StringInterpolationExtended));
            foreach (StringInterpolationExtended item in new object[] { box, value })
            {
                Console.WriteLine("item " + (int)item);
            }

            var array = new[] { StringInterpolationExtended.One, value };
            object arrayBox = array;
            object importedArrayBox = new[] { imported };
            var list = new System.Collections.Generic.List<StringInterpolationExtended>();
            list.Add(value);
            Console.WriteLine("array " + array.Length + (int)array[0] + (int)array[1] + " list " + list.Count + (int)list[0] + " default " + (int)default(StringInterpolationExtended));
            Console.WriteLine("array is " + (arrayBox is StringInterpolationExtended[]) + (importedArrayBox is StringInterpolationImported[]) + (text is StringInterpolationImported[]) + (arrayBox is StringInterpolationImported[]));
            Console.WriteLine("generic " + (int)Same(value) + (int)(StringInterpolationExtended)Boxed(value));

            System.Collections.Generic.IList<StringInterpolationExtended> ilist = list;
            System.Collections.Generic.IList<StringInterpolationImported> importedList = new System.Collections.Generic.List<StringInterpolationImported>();
            ilist.Add(StringInterpolationExtended.One);
            importedList.Add(imported);
            Console.WriteLine("interface " + ilist.Count + (int)ilist[1] + importedList.Count + (int)importedList[0] + Show(new ShowExtended(), value) + Show(new ShowAny<StringInterpolationImported>(), imported));
            Console.WriteLine("base " + IsBase<StringInterpolationExtended>(new ExtendedBase()) + IsBase<StringInterpolationImported>(new ExtendedBase()));
            Console.WriteLine("int " + numberBox + (numberBox is int) + (numberBox is StringInterpolationColor) + typeof(int).FullName);
        }

        private static string Show<T>(IShow<T> show, T value) => show.Show(value);

        private static bool IsBase<T>(object value) => value is EnumBase<T>;

        private interface IShow<T>
        {
            string Show(T value);
        }

        private class ShowExtended : IShow<StringInterpolationExtended>
        {
            public string Show(StringInterpolationExtended value) => "e" + (int)value;
        }

        private class ShowAny<T> : IShow<T>
        {
            public string Show(T value) => "a" + value;
        }

        private class EnumBase<T>
        {
        }

        private class ExtendedBase : EnumBase<StringInterpolationExtended>
        {
        }

        private static T Same<T>(T value) => value;

        private static object Boxed<T>(T value) => value;

        // PR #172: a struct that does not override ToString has none to call.
        private static void NoOverride((int, string) tuple, (int, int)? some, (int, int)? none, Size size, Size? someSize, KeyValuePair<int, string> pair)
        {
            Console.WriteLine($"tuples {tuple} {(1, 2)} {(none == null ? (1, 2) : (3, 4))} {some} [{none}]");
            Console.WriteLine($"structs {size} {new Size()} {someSize} {pair}");
        }

        private static void NotClasses(StringInterpolationJson json, object anonymous, Promise<string> promise, object tuple, object size)
        {
            Console.WriteLine($"not classes {json} {anonymous} {promise} {tuple} {size}");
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

            // As on .NET: a value with no name prints the number.
            Console.WriteLine($"unnamed {(StringInterpolationColor)7} {(StringInterpolationColor)(-1)}");
        }

        // PR #172: a ToString() that returns null prints nothing, as on .NET, and runs once.
        private static void NullText(NullTextClass named, INullText face, NullTextStruct point, NullTextStruct? some, NullTextStruct? none)
        {
            object value = named;
            NullTextClass missing = null;
            NullTextClass.Calls = 0;
            Console.WriteLine($"[{named}]" + $"[{face}][{value}][{point}][{some}][{none}][{missing}] {NullTextClass.Calls} calls");
            Generic("T", named);
            Generic("T struct", point);
            Generic<NullTextClass>("T null", null);
            Generic("T int", 0);
            Generic("T bool", false);
            Generic("T char", 'c');
            Generic("T empty", "");
            GenericStruct(point);
        }

        private static void Falsy(object zero, object no, object empty, object zeroDouble)
        {
            Console.WriteLine($"falsy [{zero}] [{no}] [{empty}] [{zeroDouble}]");
        }

        private static void Others(RegularExpression extended, object array, object function)
        {
            Console.WriteLine($"{extended} {extended}. {array} {(function == null ? "null" : "function")}");
        }

        // PR #172: a hole prints the number of an enum marked as imported or extended.
        private static void NoRuntimeType(StringInterpolationExtended value, StringInterpolationExtended? some, StringInterpolationExtended? none, StringInterpolationImported imported)
        {
            Console.WriteLine($"imported {imported} {StringInterpolationImported.One}");
            Console.WriteLine($"extended {value} {StringInterpolationExtended.One} {some} [{none}]");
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

        private struct Size
        {
            public int Width;
        }

        private struct Point
        {
            public int X;

            public override string ToString() { return $"point {this.X}"; }
        }
    }

    public interface INullText
    {
    }

    public class NullTextClass : INullText
    {
        public static int Calls;

        public override string ToString()
        {
            Calls++;
            return null;
        }
    }

    public struct NullTextStruct
    {
        public int X;

        public override string ToString() { return null; }
    }

    /// <summary>Converted as a dev patch: Main's bundle has no word of the enums After names.</summary>
    public static class StringInterpolationPatch
    {
        public static void Main()
        {
            object box = count;
            Console.WriteLine("main " + box + (box is int) + (int)box + (int)(count + 0.7));
        }

        public static object After(StringInterpolationExtended value, StringInterpolationImported imported)
        {
            object box = value;
            object importedBox = imported;
            string text = "after " + value + imported + box + importedBox + (box is StringInterpolationExtended);
            return text + (int)(StringInterpolationExtended)box + (int)(StringInterpolationImported)importedBox + (int)(StringInterpolationExtended)count;
        }

        private static int count = 1;
    }

    [System.Runtime.CompilerServices.Extended]
    public enum StringInterpolationExtended
    {
        One = 1,
        Two
    }

    [System.Runtime.CompilerServices.ImportedType]
    public enum StringInterpolationImported
    {
        One = 1,
        Two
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

    [JsonType]
    public class StringInterpolationJson
    {
        public extern int A { get; set; }
    }
}
