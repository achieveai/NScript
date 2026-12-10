//-----------------------------------------------------------------------
// <copyright file="Lang10PatternExecutionTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// V8 runtime execution coverage for property patterns (C# 8) and extended property
    /// patterns (C# 10, <c>{ A.B: p }</c>). Same harness shape as
    /// <c>Lang9PatternExecutionTests</c>: <c>Main()</c> prints tokens that are snapshot-compared.
    /// </summary>
    public class Lang10PatternExecutionTests
    {
        public static void Main()
        {
            TestPropertyPattern();
            TestExtendedPropertyPattern();
            TestNullOnIntermediateHop();
            TestEmptyPropertyPattern();
            TestTypedPropertyPattern();
            TestCaptureInsidePropertyPattern();
            TestSwitchExpressionArms();
            TestSwitchStatementLabels();
            TestScrutineeAndGettersReadOnce();
            TestValueTypes();
            TestGenericMember();
            TestObjectMember();
            TestLogicalCombinations();
            TestExtensionProperty();
            TestPatternValueIsBool();
            TestNarrowedInputs();
            TestConditionalInputs(true);
            TestConditionalInputs(false);
            TestInterfaces();
        }

        private static void TestPropertyPattern()
        {
            var ann = new Person("Ann", 30, null);
            Console.WriteLine(ann is { Name: "Ann", Age: > 18 } ? "prop:y" : "prop:n");
            Console.WriteLine(ann is { Name: "Bob" } ? "prop:y" : "prop:n");
            Console.WriteLine(ann is { Age: < 18 } ? "prop:y" : "prop:n");
            Person nobody = null;
            Console.WriteLine(nobody is { Age: 30 } ? "prop:y" : "prop:n");

            // A public field reads like a property.
            Console.WriteLine(ann is { Tag: 7 } ? "field:y" : "field:n");
        }

        private static void TestExtendedPropertyPattern()
        {
            var ann = new Person("Ann", 30, new Address("Paris", new Country("FR")));
            Console.WriteLine(ann is { Home.City: "Paris" } ? "ext:y" : "ext:n");
            Console.WriteLine(ann is { Home.City: "Rome" } ? "ext:y" : "ext:n");
            Console.WriteLine(ann is { Home.Country.Code: "FR" } ? "ext3:y" : "ext3:n");
            Console.WriteLine(ann is { Home.Country.Code: "IT" } ? "ext3:y" : "ext3:n");
            Console.WriteLine(ann is { Name: "Ann", Home.City: "Paris", Home.Country.Code: "FR" } ? "mix:y" : "mix:n");
        }

        // A null on any hop fails the pattern; it never throws.
        private static void TestNullOnIntermediateHop()
        {
            var homeless = new Person("Cy", 40, null);
            Console.WriteLine(homeless is { Home.City: "Paris" } ? "hop1:y" : "hop1:n");
            Console.WriteLine(homeless is { Home.Country.Code: "FR" } ? "hop1b:y" : "hop1b:n");
            var stateless = new Person("Di", 50, new Address("Nowhere", null));
            Console.WriteLine(stateless is { Home.Country.Code: "FR" } ? "hop2:y" : "hop2:n");
            Console.WriteLine(stateless is { Home.Country: null } ? "hop2null:y" : "hop2null:n");
            Console.WriteLine(stateless is { Home.City: null } ? "citynull:y" : "citynull:n");
            Console.WriteLine(homeless is { Home: null, Name: "Cy" } ? "homenull:y" : "homenull:n");
        }

        private static void TestEmptyPropertyPattern()
        {
            object some = "x";
            object none = null;
            Console.WriteLine(some is { } ? "empty:y" : "empty:n");
            Console.WriteLine(none is { } ? "empty:y" : "empty:n");
            Console.WriteLine(none is not { } ? "notempty:y" : "notempty:n");
            Console.WriteLine(some is { } s ? "bound:" + s : "bound:n");
        }

        private static void TestTypedPropertyPattern()
        {
            object o = new Person("Ann", 30, null);
            object other = "Ann";
            Console.WriteLine(o is Person { Age: 30 } ? "typed:y" : "typed:n");
            Console.WriteLine(other is Person { Age: 30 } ? "typed:y" : "typed:n");
            Console.WriteLine(o is Person { Age: 30 } p ? "typedvar:" + p.Name : "typedvar:n");
            Console.WriteLine(o is Person { Age: 31 } q ? "typedvar:" + q.Name : "typedvar:n");
            Console.WriteLine(other is string { Length: 3 } text ? "len:" + text : "len:n");

            // A derived type read through its base.
            Person e = new Employee("Ed", 45, null, "Ops");
            Console.WriteLine(e is Employee { Team: "Ops", Age: 45 } ? "derived:y" : "derived:n");
            Console.WriteLine(e is Employee { Team: "Dev" } ? "derived:y" : "derived:n");
        }

        private static void TestCaptureInsidePropertyPattern()
        {
            var ann = new Person("Ann", 30, new Address("Paris", new Country("FR")));
            if (ann is { Home.City: var city, Age: var age })
            {
                Console.WriteLine("capture:" + city + ":" + age);
            }

            if (ann is { Home: { Country: Country { Code: var code } } })
            {
                Console.WriteLine("nested:" + code);
            }
        }

        private static string Describe(object value)
            => value switch
            {
                Person { Home.City: "Paris" } => "parisian",
                Person { Age: > 60 } => "senior",
                Person { Name: var n } when n.Length > 3 => "long:" + n,
                Person => "person",
                { } => "other",
                null => "null",
            };

        private static void TestSwitchExpressionArms()
        {
            Console.WriteLine(Describe(new Person("Ann", 30, new Address("Paris", null))));
            Console.WriteLine(Describe(new Person("Bo", 70, null)));
            Console.WriteLine(Describe(new Person("Carla", 20, null)));
            Console.WriteLine(Describe(new Person("Di", 20, null)));
            Console.WriteLine(Describe(5));
            Console.WriteLine(Describe(null));
        }

        private static string Classify(Person person)
        {
            switch (person)
            {
                case { Home.Country.Code: "FR" }:
                    return "case:fr";
                case { Age: >= 18 } adult when adult.Name == "Ann":
                    return "case:ann";
                case { Age: >= 18 }:
                    return "case:adult";
                case null:
                    return "case:null";
                default:
                    return "case:minor";
            }
        }

        private static void TestSwitchStatementLabels()
        {
            Console.WriteLine(Classify(new Person("Zed", 30, new Address("Lyon", new Country("FR")))));
            Console.WriteLine(Classify(new Person("Ann", 30, null)));
            Console.WriteLine(Classify(new Person("Bo", 30, null)));
            Console.WriteLine(Classify(new Person("Kid", 5, null)));
            Console.WriteLine(Classify(null));
        }

        private static int nextCalls;

        private static Counter Next()
        {
            nextCalls++;
            return new Counter();
        }

        private static void TestScrutineeAndGettersReadOnce()
        {
            nextCalls = 0;
            var matched = Next() is { Value: > 0 and < 5, Value: 1 };
            Console.WriteLine("once:" + (matched ? "y" : "n") + " calls:" + nextCalls);

            var counter = new Counter();
            matched = counter is { Value: > 0 and < 5 };
            Console.WriteLine("getter:" + (matched ? "y" : "n") + " reads:" + counter.Reads);

            // A discard reads nothing.
            counter = new Counter();
            matched = counter is { Value: _ };
            Console.WriteLine("discard:" + (matched ? "y" : "n") + " reads:" + counter.Reads);
        }

        private static void TestValueTypes()
        {
            var point = new Point(1, 2);
            Console.WriteLine(point is { X: 1, Y: 2 } ? "struct:y" : "struct:n");
            Console.WriteLine(point is { X: 2 } ? "struct:y" : "struct:n");

            object boxed = point;
            Console.WriteLine(boxed is Point { Y: 2 } ? "boxed:y" : "boxed:n");
            Console.WriteLine(boxed is Point { Y: 3 } ? "boxed:y" : "boxed:n");
            Console.WriteLine(boxed is Point { X: var bx } ? "boxedvar:" + bx : "boxedvar:n");

            int? some = 5;
            int? none = null;
            Console.WriteLine(some is { } v ? "nullable:" + v : "nullable:n");
            Console.WriteLine(none is { } w ? "nullable:" + w : "nullable:n");

            var line = new Line(new Point(0, 0), new Point(3, 4));
            Console.WriteLine(line is { End.X: 3, End.Y: 4 } ? "structhop:y" : "structhop:n");
        }

        private static void TestGenericMember()
        {
            var box = new Holder<int>(5);
            Console.WriteLine(box is { Value: 5 } ? "generic:y" : "generic:n");
            Console.WriteLine(box is { Value: > 5 } ? "generic:y" : "generic:n");
            var named = new Holder<string>("n");
            Console.WriteLine(named is { Value.Length: 1 } ? "genericext:y" : "genericext:n");
            Console.WriteLine("generic-t:" + (HasValue(box) ? "y" : "n") + (HasValue(new Holder<string>(null)) ? "y" : "n"));
        }

        // A value of type T is tested in the generic method itself.
        private static bool HasValue<T>(Holder<T> holder)
            => holder is { Value: { } };

        private static void TestObjectMember()
        {
            var bag = new Bag { Item = 5 };
            Console.WriteLine(bag is { Item: 5 } ? "obj:y" : "obj:n");
            Console.WriteLine(bag is { Item: 5L } ? "objlong:y" : "objlong:n");
            Console.WriteLine(bag is { Item: int i } ? "objint:" + i : "objint:n");
            bag.Item = "five";
            Console.WriteLine(bag is { Item: string { Length: 4 } } ? "objstr:y" : "objstr:n");
        }

        private static void TestLogicalCombinations()
        {
            var ann = new Person("Ann", 30, new Address("Paris", null));
            Console.WriteLine(ann is { Home.City: "Paris" } or { Age: > 60 } ? "or:y" : "or:n");
            Console.WriteLine(ann is not { Home.City: "Paris" } ? "not:y" : "not:n");
            Console.WriteLine(ann is { Home.City: "Rome" or "Paris" } ? "inner-or:y" : "inner-or:n");
        }

        // A C# 14 extension property reads like any other member.
        private static void TestExtensionProperty()
        {
            var ann = new Person("Ann", 30, new Address("Paris", null));
            Console.WriteLine(ann is { IsAdult: true, NameLength: 3 } ? "extprop:y" : "extprop:n");
            Console.WriteLine(ann is { Home.City.Length: 5, IsAdult: false } ? "extprop:y" : "extprop:n");
        }

        // The value of `is` is a real bool, also when a `var` capture ends the pattern.
        private static void TestPatternValueIsBool()
        {
            var ann = new Person("Ann", 30, null);
            bool captured = ann is { Name: var name };
            Console.WriteLine("varbool:" + (captured == true ? "y" : "n"));
            object some = "text";
            bool bare = some is var all;
            Console.WriteLine("barevar:" + (bare == true ? "y" : "n") + ":" + all);
        }

        // A struct reached through `and`, a T? tested as T, and a redundant type name.
        private static void TestNarrowedInputs()
        {
            object boxed = new Point(1, 2);
            Console.WriteLine(boxed is Point and { X: 1 } ? "and-struct:y" : "and-struct:n");
            Console.WriteLine(boxed is Point and { X: var ax } ? "and-var:" + ax : "and-var:n");
            Console.WriteLine(boxed is Point and { X: 2 } ? "and-struct:y" : "and-struct:n");

            Point? some = new Point(1, 2);
            Point? none = null;
            Console.WriteLine(some is Point { X: 1 } ? "nullable-typed:y" : "nullable-typed:n");
            Console.WriteLine(none is Point { X: 1 } ? "nullable-typed:y" : "nullable-typed:n");
            Console.WriteLine(some is { Y: 2 } ? "nullable-prop:y" : "nullable-prop:n");
            Console.WriteLine(boxed is Point and { } bound ? "and-bind:" + bound.X : "and-bind:n");
        }

        // A `?:` of a T and a T?, or of a T and a throw, holds a raw T or null, never a box.
        private static void TestConditionalInputs(bool flag)
        {
            var point = new Point(1, 2);
            Point? none = null;
            Point? some = point;
            Console.WriteLine((flag ? point : none) is { X: 1 } ? "cond-nullable:y" : "cond-nullable:n");
            Console.WriteLine((flag ? none : point) is { X: 1 } ? "cond-nullable2:y" : "cond-nullable2:n");
            Console.WriteLine((flag ? point : some) is { X: 1 } c ? "cond-bind:" + c.Y : "cond-bind:n");
            Console.WriteLine((flag ? point : none) switch { { X: 1 } => "cond-switch:one", null => "cond-switch:null", _ => "cond-switch:other" });
            if (flag)
            {
                Console.WriteLine((flag ? point : throw new InvalidOperationException()) is { X: 1 } ? "cond-throw:y" : "cond-throw:n");
            }
        }

        // An interface input is read through the interface; an interface type is tested at run time.
        private static void TestInterfaces()
        {
            IShape square = new Square(2);
            object shape = square;
            object text = "text";
            Console.WriteLine(square is { Area: 4 } ? "iface:y" : "iface:n");
            Console.WriteLine(square is { Area: 5 } ? "iface:y" : "iface:n");
            Console.WriteLine(shape is IShape { Area: 4 } sh ? "iface-typed:" + sh.Area : "iface-typed:n");
            Console.WriteLine(text is IShape { Area: 4 } ? "iface-typed:y" : "iface-typed:n");
        }

        public interface IShape
        {
            int Area { get; }
        }

        public class Square : IShape
        {
            private readonly int side;

            public Square(int side) => this.side = side;

            public int Area => side * side;
        }

        public class Country
        {
            public Country(string code) => Code = code;

            public string Code { get; }
        }

        public class Address
        {
            public Address(string city, Country country)
            {
                City = city;
                Country = country;
            }

            public string City { get; }

            public Country Country { get; }
        }

        public class Person
        {
            public int Tag = 7;

            public Person(string name, int age, Address home)
            {
                Name = name;
                Age = age;
                Home = home;
            }

            public string Name { get; }

            public int Age { get; }

            public Address Home { get; }
        }

        public class Employee : Person
        {
            public Employee(string name, int age, Address home, string team)
                : base(name, age, home)
                => Team = team;

            public string Team { get; }
        }

        public class Counter
        {
            public int Reads;

            public int Value
            {
                get
                {
                    Reads++;
                    return 1;
                }
            }
        }

        public struct Point
        {
            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }

            public int X { get; }

            public int Y { get; }
        }

        public struct Line
        {
            public Line(Point start, Point end)
            {
                Start = start;
                End = end;
            }

            public Point Start { get; }

            public Point End { get; }
        }

        public class Holder<T>
        {
            public Holder(T value) => Value = value;

            public T Value { get; }
        }

        public class Bag
        {
            public object Item { get; set; }
        }
    }

    public static class Lang10PatternExtensions
    {
        extension(Lang10PatternExecutionTests.Person person)
        {
            public bool IsAdult => person.Age >= 18;

            public int NameLength => person.Name.Length;
        }
    }
}
