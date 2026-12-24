//-----------------------------------------------------------------------
// <copyright file="RecordExecutionTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Runs the members Roslyn writes for a record: clone, copy constructor, equality, hash
    /// code, <c>ToString</c> and <c>Deconstruct</c>. <c>Lang9RecordTests</c> only compiles them.
    /// </summary>
    public class RecordExecutionTests
    {
        public record Person(string Name, int Age);

        public record Employee(string Name, int Age, string Title) : Person(Name, Age);

        public sealed record Nominal
        {
            public string Name { get; init; }
            public bool Active { get; init; }
        }

        public record Empty;

        public sealed record Holder(Person Owner, int? Score);

        public record struct Point(int X, int Y);

        public record Custom(string Name)
        {
            public override string ToString() => "custom " + this.Name;
        }

        public record Wide(int A, int B, int C, int D, int E, int F);

        public enum Color
        {
            Red,
            Green
        }

        public record Pair<T>(T First, T Second);

        public abstract record Shape(string Name);

        public sealed record Circle(string Name, double Radius) : Shape(Name);

        public partial record Split(int A);

        public partial record Split
        {
            public int B { get; init; }
            public int C;
        }

        public record Mixed(Color Color, double Size, char Letter, bool On);

        public record Tagged(Color Color, double Size, char Letter);

        public struct Vec
        {
            public int X;
            public string Name;
        }

        public record WithStruct(Vec Vec);

        public record WithTuple((int, string) Pair);

        public record Dated(DateTime At);

        public record Priced(decimal Price);

        public record Flag(bool On);

        public record SameLength(string Name)
        {
            public virtual bool Equals(SameLength other) => other is not null && other.Name.Length == this.Name.Length;

            public override int GetHashCode() => this.Name.Length * 1000;
        }

        public record Clash(int local0, string builder);

        public record Notifier(int Id)
        {
            public event Action Changed;

            public void Raise() => this.Changed?.Invoke();
        }

        public record WideHash(int A)
        {
            public override int GetHashCode()
            {
                int big = 2000000000;
                return big * big * 2;
            }
        }

        public record WideHashChild(int A, int B) : WideHash(A);

        public class Outer<T>
        {
            public record Inner<U>(U First, T Second)
            {
                public static bool FirstDefaultsToNull() => default(U) == null;

                public static bool SecondDefaultsToNull() => default(T) == null;
            }
        }

        public static void Main()
        {
            TestCopy();
            TestDeconstruct();
            TestEquality();
            TestHashCode();
            TestToString();
            TestInheritance();
            TestRecordStruct();
            TestOtherShapes();
        }

        // A decimal as JSON gives it: converting an int to decimal throws in NScript.
        [Script("return value;")]
        private static extern decimal RawDecimal(double value);

        private static void Log(string label, bool value) => Console.WriteLine(label + (value ? "yes" : "no"));

        private static void TestCopy()
        {
            var ada = new Person("Ada", 36);
            var older = ada with { Age = 37 };
            Console.WriteLine("with:" + older.Name + "," + older.Age.ToString() + "," + ada.Age.ToString());
            Log("with:new object:", !object.ReferenceEquals(ada, older));

            var nominal = new Nominal { Name = "n", Active = true };
            var renamed = nominal with { Name = "m" };
            Console.WriteLine("with:nominal:" + renamed.Name + "," + nominal.Name);
            Log("with:nominal keeps:", renamed.Active);
        }

        private static void TestDeconstruct()
        {
            var (name, age) = new Person("Ada", 36);
            Console.WriteLine("deconstruct:" + name + "," + age.ToString());
        }

        private static void TestEquality()
        {
            var a = new Person("Ada", 36);
            var b = new Person("Ada", 36);
            Person none = null;
            Log("eq:same values:", a == b);
            Log("eq:Equals:", a.Equals(b));
            Log("eq:object Equals:", a.Equals((object)b));
            Log("eq:other type:", a.Equals((object)"Ada"));
            Log("eq:changed:", a == b with { Age = 1 });
            Log("eq:!=:", a != b);
            Log("eq:null:", a == none);
            Log("eq:null null:", none == null);
            Log("eq:null name:", new Person(null, 1) == new Person(null, 1));
            Log("eq:null and name:", new Person(null, 1) == new Person("x", 1));
            Log("eq:empty:", new Empty() == new Empty());
            Log("eq:nested:", new Holder(a, 5) == new Holder(b, 5));
            Log("eq:nested changed:", new Holder(a, 5) == new Holder(b with { Name = "Bo" }, 5));
            Log("eq:null score:", new Holder(a, null) == new Holder(b, null));
            Log("eq:null and zero score:", new Holder(a, null) == new Holder(b, 0));
            Log("eq:comparer:", EqualityComparer<Person>.Default.Equals(a, b));
        }

        private static void TestHashCode()
        {
            var a = new Person("Ada", 36);
            Log("hash:equal values:", a.GetHashCode() == new Person("Ada", 36).GetHashCode());
            Log("hash:differs by age:", a.GetHashCode() != new Person("Ada", 37).GetHashCode());
            Log("hash:differs by name:", a.GetHashCode() != new Person("Bob", 36).GetHashCode());

            var wide = new Wide(1, 2, 3, 4, 5, 6).GetHashCode();
            Log("hash:is an int:", wide == (wide | 0));
            Log("hash:last field counts:", wide != new Wide(1, 2, 3, 4, 5, 7).GetHashCode());
        }

        private static void TestToString()
        {
            Console.WriteLine(new Person("Ada", 36).ToString());
            Console.WriteLine(new Person(null, 0).ToString());
            Console.WriteLine(new Empty().ToString());
            Console.WriteLine(new Holder(new Person("Ada", 36), 5).ToString());
            Console.WriteLine(new Holder(null, null).ToString());
            Console.WriteLine(new Custom("c").ToString());
        }

        private static void TestInheritance()
        {
            var employee = new Employee("Ada", 36, "Engineer");
            Person person = employee;
            var copy = person with { Age = 37 };
            Console.WriteLine("derived:" + copy.ToString());
            Log("derived:keeps type:", copy is Employee);
            Log("derived:equal:", employee == new Employee("Ada", 36, "Engineer"));
            Log("derived:title differs:", employee == new Employee("Ada", 36, "Chief"));
            Log("derived:through base:", person == new Employee("Ada", 36, "Engineer"));
            var younger = employee with { Age = 1 };
            Person youngerPerson = younger;
            Log("derived:inherited differs:", employee == younger);
            Log("derived:inherited differs through base:", person == youngerPerson);
            Log("derived:base is not derived:", new Person("Ada", 36) == person);
            Log("derived:derived is not base:", person == new Person("Ada", 36));
        }

        private static void TestRecordStruct()
        {
            var a = new Point(1, 2);
            Log("struct:equal:", a == new Point(1, 2));
            Log("struct:differs:", a == new Point(1, 3));
            Log("struct:boxed:", a.Equals((object)new Point(1, 2)));
            Log("struct:hash:", a.GetHashCode() == new Point(1, 2).GetHashCode());
            Console.WriteLine(a.ToString());
            var (x, y) = a;
            Console.WriteLine("struct:deconstruct:" + x.ToString() + "," + y.ToString());
        }

        private static void TestOtherShapes()
        {
            Log("generic:equal:", new Pair<int>(1, 2) == new Pair<int>(1, 2));
            Log("generic:differs:", new Pair<string>("a", "b") == new Pair<string>("a", "c"));
            Log("generic:nested:", new Pair<Point>(new Point(1, 2), new Point(3, 4)) == new Pair<Point>(new Point(1, 2), new Point(3, 4)));
            Console.WriteLine((new Pair<int>(1, 2) with { Second = 5 }).ToString());
            Log("generic:in a generic type:", new Outer<int>.Inner<string>("a", 1) == new Outer<int>.Inner<string>("a", 1));
            Log("generic:in a generic type, string defaults to null:", Outer<int>.Inner<string>.FirstDefaultsToNull());
            Log("generic:in a generic type, int defaults to null:", Outer<int>.Inner<string>.SecondDefaultsToNull());
            Log("generic:in a generic type differs:", new Outer<int>.Inner<string>("a", 1) == new Outer<int>.Inner<string>("a", 2));
            Console.WriteLine((new Outer<int>.Inner<string>("a", 1) with { First = "b" }).ToString());

            Shape shape = new Circle("c", 1.5);
            Log("abstract:equal:", shape == new Circle("c", 1.5));
            Log("abstract:differs:", shape == new Circle("c", 1.25));
            Console.WriteLine((shape with { Name = "d" }).ToString());

            var split = new Split(1) { B = 2, C = 3 };
            Log("partial:equal:", split == new Split(1) { B = 2, C = 3 });
            Log("partial:field differs:", split == new Split(1) { B = 2, C = 4 });
            Console.WriteLine((split with { C = 9 }).ToString());

            var mixed = new Mixed(Color.Green, 0.5, 'x', true);
            Log("mixed:equal:", mixed == new Mixed(Color.Green, 0.5, 'x', true));
            Log("mixed:enum differs:", mixed == new Mixed(Color.Red, 0.5, 'x', true));
            Log("mixed:hash:", mixed.GetHashCode() == new Mixed(Color.Green, 0.5, 'x', true).GetHashCode());
            Log("mixed:nan:", new Mixed(Color.Red, double.NaN, 'x', true) == new Mixed(Color.Red, double.NaN, 'x', true));
            Console.WriteLine(new Tagged(Color.Green, 0.5, 'x').ToString());

            Log("custom:Equals:", new SameLength("ab") == new SameLength("cd"));
            Console.WriteLine("custom:hash:" + new SameLength("ab").GetHashCode().ToString());

            Console.WriteLine(new Clash(1, "b").ToString());

            var raised = 0;
            var notifier = new Notifier(1);
            Action onChanged = () => raised++;
            notifier.Changed += onChanged;
            notifier.Raise();
            Log("event:handler differs:", notifier == new Notifier(1));
            notifier.Changed -= onChanged;
            notifier.Raise();
            Console.WriteLine("event:raised:" + raised.ToString());
            Log("event:equal:", notifier == new Notifier(1));

            var vec = new WithStruct(new Vec { X = 1, Name = "a" });
            var sameVec = new WithStruct(new Vec { X = 1, Name = "a" });
            Log("struct member:hash:", vec.GetHashCode() == sameVec.GetHashCode());
            // .NET prints yes for this and for the tuple below: it compares both by value.
            Log("struct member:equal:", vec == sameVec);
            Log("struct member:differs:", vec == new WithStruct(new Vec { X = 1, Name = "b" }));

            Log("tuple member:hash:", new WithTuple((1, "a")).GetHashCode() == new WithTuple((1, "a")).GetHashCode());
            Log("tuple member:equal:", new WithTuple((1, "a")) == new WithTuple((1, "a")));
            Log("tuple member:differs:", new WithTuple((1, "a")) == new WithTuple((1, "b")));

            Log("date member:equal:", new Dated(new DateTime(2020, 1, 1)) == new Dated(new DateTime(2020, 1, 1)));
            Log("date member:differs:", new Dated(new DateTime(2020, 1, 1)) == new Dated(new DateTime(2020, 1, 2)));

            Log("decimal member:equal:", new Priced(RawDecimal(5)) == new Priced(RawDecimal(5)));
            Log("decimal member:differs:", new Priced(RawDecimal(5)) == new Priced(RawDecimal(6)));

            // .NET prints True.
            Console.WriteLine(new Flag(true).ToString());

            Log("hash:child of a wide hash:", new WideHashChild(1, 2).GetHashCode() != new WideHashChild(1, 3).GetHashCode());
        }
    }
}