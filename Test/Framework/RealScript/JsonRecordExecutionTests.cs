//-----------------------------------------------------------------------
// <copyright file="JsonRecordExecutionTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A record marked [JsonType] is a plain JavaScript object whose keys are its C# property names,
    /// also in a minified script (ADR 0027).
    /// </summary>
    public static class JsonRecordExecutionTests
    {
        public enum Level { Low, High }

        [JsonType]
        public record PersonDto(string Name, int Age);

        [JsonType]
        public sealed record MixedDto(bool On, double Size, Level Level, int? Count, bool? Flag, double? Ratio, Level? Next);

        [JsonType]
        public record OptionDto(string Name, int Size = 7, int Count = 1);

        private static string log = "";

        public static void Main()
        {
            TestConstruction();
            TestEvaluationOrder();
            TestWith();
            TestEquality();
            TestParsedEquality();
            TestOtherScalars();
            TestTextThroughObject();
            TestSkippedDefault();
            TestPlainObject();
            TestNumbersInEquality();
            TestNullReceiver();
        }

        private static void TestSkippedDefault()
        {
            log = "";
            var value = new OptionDto(
                Count: Number("c", 2),
                Name: Text("t", new PersonDto(Age: Number("p", 3), Name: Text("q", "Ada")).Name));
            Console.WriteLine("skipped default " + log + ":" + Stringify(value));
        }

        private static void TestPlainObject()
        {
            var ada = new PersonDto("Ada", 36);
            Console.WriteLine("new object:" + Shape(ada));
            Console.WriteLine("with object:" + Shape(ada with { Age = 37 }));
            Console.WriteLine("with parsed object:" + Shape(Parse("{\"X\":1,\"Age\":5,\"Name\":\"Bo\"}") with { Age = 6 }));
        }

        private static void TestNumbersInEquality()
        {
            var value = new MixedDto(true, 1.5, Level.High, 2, false, 0.5, null);
            Log("same numbers", value == new MixedDto(true, 1.5, Level.High, 2, false, 0.5, null));
            Log("other Count", value == value with { Count = 3 });
            Log("other Ratio", value == value with { Ratio = 0.25 });

            var missing = ParseMixed("{\"On\":true,\"Size\":1.5,\"Level\":1,\"Flag\":false,\"Next\":null}");
            var nulls = new MixedDto(true, 1.5, Level.High, null, false, null, null);
            Log("missing is null", missing == nulls && nulls == missing && missing.Equals(nulls));
            Log("missing Count is 0", missing == nulls with { Count = 0 });
            Log("missing Ratio is 0", missing == nulls with { Ratio = 0 });
        }

        private static void TestNullReceiver()
        {
            PersonDto none = null;
            var ada = new PersonDto("Ada", 36);

            try { Log("null Equals", none.Equals(ada)); }
            catch (Exception) { Console.WriteLine("null Equals threw"); }

            try { Log("null Equals null", none.Equals(null)); }
            catch (Exception) { Console.WriteLine("null Equals null threw"); }

            try { Console.WriteLine("null GetHashCode:" + none.GetHashCode()); }
            catch (Exception) { Console.WriteLine("null GetHashCode threw"); }
        }

        // The object has no ToString of the record, so these get the text of any plain JS object.
        private static void TestTextThroughObject()
        {
            var p = new PersonDto("Ada", 36);
            object o = p;

            try { Console.WriteLine(p); }
            catch (Exception e) { Console.WriteLine("WriteLine threw " + e.Message); }

            try { Console.WriteLine("object ToString:" + o.ToString()); }
            catch (Exception e) { Console.WriteLine("object ToString threw " + e.Message); }

            try { Console.WriteLine("Concat:" + string.Concat("a", o)); }
            catch (Exception e) { Console.WriteLine("Concat threw " + e.Message); }

            try { Console.WriteLine("generic ToString:" + TextOf(p)); }
            catch (Exception e) { Console.WriteLine("generic ToString threw " + e.Message); }
        }

        private static string TextOf<T>(T value) => value.ToString();

        private static void TestConstruction()
        {
            var ada = new PersonDto("Ada", 36);
            Show("new", ada);
            Console.WriteLine("read:" + ada.Name + "," + ada.Age);
            Show("null name", new PersonDto(null, 0));
            Show("initializer", new PersonDto("Ada", 36) { Age = 37 });

            var parsed = Parse("{\"Name\":\"Bo\",\"Age\":5}");
            Console.WriteLine("parsed:" + parsed.Name + "," + parsed.Age);
        }

        private static void TestEvaluationOrder()
        {
            log = "";
            var named = new PersonDto(Age: Number("F", 36), Name: Text("G", "Ada"));
            Show("named " + log, named);

            log = "";
            var initialized = new PersonDto(Text("a", "Ada"), Number("b", 1)) { Age = Number("c", 2) };
            Show("initializer " + log, initialized);

            log = "";
            var copied = Person("r") with { Age = Number("x", 2), Name = Text("y", "Bo") };
            Show("with " + log, copied);
        }

        private static void TestWith()
        {
            var ada = new PersonDto("Ada", 36);
            var older = ada with { Age = 37 };
            Show("with", older);
            Show("with source", ada);
            Log("with new object", !object.ReferenceEquals(ada, older));
            Show("with nothing", ada with { });
            Show("with twice", ada with { Age = 1 } with { Name = "Bo" });
            Show("with itself", ada with { Age = ada.Age + 1 });
            Show("with drops extra", Parse("{\"Name\":\"Ada\",\"X\":1,\"Age\":36}") with { Age = 2 });
        }

        private static void TestEquality()
        {
            var a = new PersonDto("Ada", 36);
            var b = new PersonDto("Ada", 36);
            PersonDto none = null;
            Log("equal", a == b);
            Log("not unequal", !(a != b));
            Log("Equals", a.Equals(b));
            Log("same", a == a);
            Log("age differs", a == new PersonDto("Ada", 37));
            Log("age differs !=", a != new PersonDto("Ada", 37));
            Log("name differs", a == new PersonDto("Bo", 36));
            Log("null right", a == none);
            Log("null left", none == a);
            Log("null !=", a != none);
            Log("Equals null", a.Equals(none));
            Log("null null", none == null);
            Log("through object", (object)a == (object)b);
            Log("cast to object, Equals", ((object)a).Equals(b));
            object boxed = a;
            Log("object variable, Equals", boxed.Equals(b));
            Log("object variable, Equals same", boxed.Equals(a));
            Log("Equals an object", a.Equals((object)b));
            Log("Equals an object variable", b.Equals(boxed));
            Log("hash", a.GetHashCode() == b.GetHashCode());
            Console.WriteLine("hash value:" + a.GetHashCode());
        }

        private static void TestParsedEquality()
        {
            var built = new PersonDto("Ada", 36);
            var parsed = Parse("{\"Age\":36,\"Name\":\"Ada\"}");
            Log("parsed ==", built == parsed);
            Log("parsed !=", built != parsed);
            Log("parsed Equals", parsed.Equals(built));
            Log("parsed hash", built.GetHashCode() == parsed.GetHashCode());
            Log("missing is not zero", Parse("{\"Name\":\"Ada\"}") == new PersonDto("Ada", 0));
            Log("missing is null", Parse("{\"Name\":null,\"Age\":1}") == Parse("{\"Age\":1}"));
            Log("text is not a number", Parse("{\"Name\":\"Ada\",\"Age\":\"36\"}") == built);
        }

        private static void TestOtherScalars()
        {
            var full = new MixedDto(true, 0.5, Level.High, 3, false, 1.5, Level.Low);
            var empty = new MixedDto(false, 0, Level.Low, null, null, null, null);
            Console.WriteLine("full:" + Stringify(full));
            Console.WriteLine("empty:" + Stringify(empty));
            Log("full equal", full == new MixedDto(true, 0.5, Level.High, 3, false, 1.5, Level.Low));
            Log("null is not false", full == full with { Flag = null });
            Log("enum differs", full == full with { Level = Level.Low });
            Log("null enum is not zero", full == full with { Next = null });
            Log("has value", full.Count.HasValue && !empty.Count.HasValue);
            Log("NaN", full with { Size = double.NaN } == full with { Size = double.NaN });
        }

        [Script("return @:JSON.parse(json);")]
        private static extern PersonDto Parse(string json);

        [Script("return @:JSON.stringify(value);")]
        private static extern string Stringify(object value);

        [Script("return @:JSON.parse(json);")]
        private static extern MixedDto ParseMixed(string json);

        [Script("return (@:Object.getPrototypeOf(value) === @:Object.prototype) + ' ' + @:Reflect.ownKeys(value).join(',');")]
        private static extern string Shape(object value);

        private static PersonDto Person(string step)
        {
            log += step;
            return new PersonDto("Ada", 36);
        }

        private static int Number(string step, int value)
        {
            log += step;
            return value;
        }

        private static string Text(string step, string value)
        {
            log += step;
            return value;
        }

        private static void Show(string label, PersonDto value) => Console.WriteLine(label + ":" + Stringify(value));

        private static void Log(string label, bool value) => Console.WriteLine(label + ":" + (value ? "yes" : "no"));
    }
}