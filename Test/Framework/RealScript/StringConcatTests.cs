//-----------------------------------------------------------------------
// <copyright file="StringConcatTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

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
            Throws("kept");
            Throws(null);
        }

        // PR #172: a throw expression has no type.
        private static void Throws(string text)
        {
            try
            {
                Console.WriteLine("throw " + (text ?? throw new ArgumentNullException("text")));
                Console.WriteLine($"hole {text ?? throw new ArgumentNullException("text")}");
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine("thrown " + e.Message);
            }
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

    /// <summary>
    /// Each entry point is a bundle of its own, so one conversion cannot keep the overrides of another.
    /// </summary>
    public static class StringConversionTests
    {
        private static readonly object named = new Named();

        private static readonly object boxed = 7;

        // Nothing here converts an object to a string, so JavaScript's own toString has to stay.
        public static void None()
        {
            string text = "a";
            string nothing = null;
            int n = 2;
            int? some = 3;
            text += "b" + text + nothing + null;
            text = $"{text}{nothing}-{(n + 1 == 3 ? "three" : "other")}";
            n += n + (some + 1).Value;
            Func<string, string> lambda = value => value + text;
            Func<string, string> method = new Named().Text;
            try
            {
                throw new ArgumentException(lambda(method("c")));
            }
            catch (ArgumentException e)
            {
                text = string.Concat(e.Message, text, string.Concat("d", "e", "f"));
            }

            Console.WriteLine(text + Native() + (n == 8 ? " n" : " wrong n") + (named == boxed ? " same" : ""));
        }

        public static void PlusBoxed() { Console.WriteLine("x" + 7); }

        public static void PlusClass() { Console.WriteLine(new Named() + "x"); }

        public static void PlusObject() { Console.WriteLine("x" + named); }

        public static void PlusNullable()
        {
            int? some = 7;
            Console.WriteLine("x" + some);
        }

        public static void PlusChar()
        {
            char c = 'c';
            Console.WriteLine("x" + c);
        }

        public static void PlusGeneric() { Console.WriteLine(Generic(7)); }

        public static void PlusCoalesce()
        {
            object none = null;
            Console.WriteLine("x" + (none ?? named));
        }

        public static void PlusConditional() { Console.WriteLine("x" + (boxed == null ? (object)"s" : named)); }

        public static void PlusConditionalNull() { Console.WriteLine("x" + (boxed == null ? null : named)); }

        public static void PlusConditionalNested() { Console.WriteLine("x" + (boxed == null ? "s" : named == null ? (object)"t" : named)); }

        public static void PlusCoalesceAssign()
        {
            object some = named;
            Console.WriteLine("x" + (some ??= "s"));
        }

        public static void PlusCoalesceAssignElement()
        {
            object[] some = new object[] { named };
            Console.WriteLine("x" + (some[0] ??= "s"));
        }

        // A receiver call goes into a temp first, so the ??= sits at the end of a sequence (#274).
        public static void PlusCoalesceAssignField()
        {
            var slot = new Slot { Value = named };
            Console.WriteLine("x" + (Pick(slot).Value ??= "s"));
        }

        public static void PlusCoalesceAssignFieldNull()
        {
            var slot = new Slot();
            Console.WriteLine("x" + (Pick(slot).Value ??= "s") + ((string)slot.Value).Length);
        }

        private static Slot Pick(Slot slot) => slot;

        private class Slot
        {
            public object Value;
        }

        public static void PlusAssign()
        {
            object some = null;
            Console.WriteLine("x" + (some = boxed == null ? (object)"s" : named));
            Console.WriteLine(some == null ? "n" : "");
        }

        public static void PlusSwitch() { Console.WriteLine("x" + (Text() switch { "a" => (object)"s", _ => named })); }

        public static void PlusAccess()
        {
            Holder holder = new Holder { Value = named };
            Console.WriteLine("x" + holder?.Value);
        }

        public static void PlusArrays()
        {
            string[] texts = new string[] { "s" };
            object[] objects = new object[] { named };
            Console.WriteLine("x" + (boxed == null ? (object[])texts : objects)[0]);
        }

        public static void PlusDelegate()
        {
            Func<string> text = () => "s";
            Func<object> value = () => named;
            Console.WriteLine("x" + (boxed == null ? (Func<object>)text : value)());
        }

        public static void AssignConditional()
        {
            string text = "x";
            text += boxed == null ? (object)"s" : named;
            Console.WriteLine(text);
        }

        public static void AssignCoalesceAssign()
        {
            object some = named;
            string[] texts = new string[] { "x" };
            texts[0] += some ??= "s";
            Console.WriteLine(texts[0]);
        }

        public static void HoleConditional() { Console.WriteLine($"x{(boxed == null ? (object)"s" : named)}"); }

        public static void HoleCoalesceAssign()
        {
            object some = named;
            Console.WriteLine($"x{some ??= "s"}");
        }

        public static void AssignLocal()
        {
            string text = "x";
            text += 7;
            Console.WriteLine(text);
        }

        public static void AssignElement()
        {
            string[] texts = new string[] { "x" };
            texts[0] += named;
            Console.WriteLine(texts[0]);
        }

        public static void AssignObject()
        {
            object text = named;
            text += "x";
            Console.WriteLine((string)text);
        }

        public static void HoleBoxed() { Console.WriteLine($"x{boxed}"); }

        public static void HoleNumber()
        {
            int n = 7;
            Console.WriteLine($"x{n}");
        }

        public static void Lambda()
        {
            Func<object, string> lambda = value => "x" + value;
            Console.WriteLine(lambda(named));
        }

        public static void Format() { Console.WriteLine(string.Format("x{0}", named)); }

        public static void ConcatArray() { Console.WriteLine(string.Concat(new object[] { "x", 7, null, named, 8, 9 })); }

        public static void Concat() { Console.WriteLine(string.Concat("x", named)); }

        public static void Join()
        {
            NativeArray array = new NativeArray(0);
            array.Push(named);
            array.Push(boxed);
            Console.WriteLine(array.Join("-"));
        }

        public static void JoinTyped()
        {
            NativeArray<object> array = new NativeArray<object>(0);
            array.Push(named);
            array.Push(boxed);
            Console.WriteLine(array.Join());
        }

        public static void JoinNumbers()
        {
            NativeArray<int> array = new NativeArray<int>(0);
            array.Push(7);
            array.Push(8);
            Console.WriteLine(array.Join() + Native());
        }

        private static string Generic<T>(T value) { return "x" + value; }

        private static string Text() { return "b"; }

        [Script("return @:Promise.toString().indexOf('native code') > 0 && (function (a) { return a; }).toString().indexOf('return') > 0 ? ' native' : ' replaced';")]
        private static extern string Native();

        private class Holder
        {
            public object Value;
        }

        private class Named
        {
            public string Text(string text) { return text; }

            public override string ToString() { return "named"; }
        }
    }
}
