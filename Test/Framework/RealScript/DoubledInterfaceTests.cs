//-----------------------------------------------------------------------
// <copyright file="DoubledInterfaceTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// A class that implements one generic interface with two sets of type arguments (#175). An interface
    /// method's slot is named after the generic definition, so such a call also passes the interface type
    /// and the class picks the implementation by it. Expected values are .NET 8's.
    /// </summary>
    public static class DoubledInterfaceTests
    {
        public interface IPair<T>
        {
            string Add(T item);

            string Count(params T[] items);
        }

        public interface ISource<out T>
        {
            T Get();
        }

        public class Animal
        {
            public string Name = "animal";
        }

        public class Cat : Animal
        {
            public Cat()
            {
                this.Name = "cat";
            }
        }

        public class Both : IPair<int>, IPair<string>
        {
            public string Add(int item) => "int:" + item;

            public string Add(string item) => "string:" + item;

            string IPair<int>.Count(params int[] items) => "int#" + items.Length;

            string IPair<string>.Count(params string[] items) => "string#" + items.Length;
        }

        public class BaseInt : IPair<int>
        {
            public string Add(int item) => "base:" + item;

            public string Count(params int[] items) => "base#" + items.Length;
        }

        public class DerivedString : BaseInt, IPair<string>
        {
            public string Add(string item) => "derived:" + item;

            public string Count(params string[] items) => "derived#" + items.Length;
        }

        public class TwoSources : ISource<Cat>, ISource<string>
        {
            Cat ISource<Cat>.Get() => new Cat();

            string ISource<string>.Get() => "text";
        }

        public class OneSource : ISource<Cat>
        {
            public Cat Get() => new Cat();
        }

        public static void Main()
        {
            var both = new Both();
            IPair<int> asInt = both;
            IPair<string> asString = both;
            Console.WriteLine(
                "implicit " + asInt.Add(1) + " " + asString.Add("x") + " " + asInt.Count(1, 2) + " " + asString.Count("p")
                + " " + asString.Count());

            Console.WriteLine(
                "generic " + CallAdd(both, "g") + " " + CallPair<int>(both, 5) + " " + CallPair<string>(both, "q")
                + " " + CountPair<int>(both, 7));

            object boxed = (object)both;
            Console.WriteLine(
                "cast " + ((IPair<string>)boxed).Add("c") + " " + ((IPair<int>)boxed).Add(3)
                + " " + (boxed is IPair<string> s && s.Add("p") == "string:p" ? "y" : "n"));

            var derived = new DerivedString();
            IPair<int> derivedInt = derived;
            IPair<string> derivedString = derived;
            Console.WriteLine(
                "hierarchy " + derivedInt.Add(1) + " " + derivedString.Add("y") + " " + derivedInt.Count(1)
                + " " + derivedString.Count("a", "b"));

            ISource<Animal> animals = new TwoSources();
            ISource<string> texts = new TwoSources();
            ISource<Animal> single = new OneSource();
            Console.WriteLine("variant " + animals.Get().Name + " " + texts.Get() + " " + single.Get().Name);

            // A delegate binds the slot of its view's instantiation; through a variant view, the class may
            // only have the slot of the instantiation the view converts from.
            Func<Animal> fromBoth = animals.Get;
            Func<Animal> fromOne = single.Get;
            Func<string> fromText = texts.Get;
            Func<string, string> add = asString.Add;
            Console.WriteLine("delegates " + fromBoth().Name + " " + fromOne().Name + " " + fromText() + " " + add("d"));

            object round = asString;
            Console.WriteLine(
                "identity " + (ReferenceEquals(round, both) ? "y" : "n") + (round is Both ? "y" : "n")
                + (ReferenceEquals(asInt, asString) ? "y" : "n"));
        }

        private static string CallAdd<T>(T target, string value)
            where T : IPair<string>
            => target.Add(value);

        private static string CallPair<T>(IPair<T> pair, T value) => pair.Add(value);

        private static string CountPair<T>(IPair<T> pair, T value) => pair.Count(value, value, value);
    }
}
