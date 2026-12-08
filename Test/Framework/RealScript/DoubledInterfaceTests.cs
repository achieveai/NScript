//-----------------------------------------------------------------------
// <copyright file="DoubledInterfaceTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections.Generic;
    using System.Threading;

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

        // Four views on one class. Only the runtime builds the TypeId of an array or imported type
        // argument.
        public class ArrayPairs : IPair<string[]>, IPair<Uint8Array>, IPair<int>, IPair<string>
        {
            public string Add(string[] item) => "strings:" + item.Length;

            public string Add(Uint8Array item) => "bytes:" + item.Length;

            public string Add(int item) => "int:" + item;

            public string Add(string item) => "string:" + item;

            string IPair<string[]>.Count(params string[][] items) => "strings#" + items.Length;

            string IPair<Uint8Array>.Count(params Uint8Array[] items) => "bytes#" + items.Length;

            string IPair<int>.Count(params int[] items) => "int#" + items.Length;

            string IPair<string>.Count(params string[] items) => "string#" + items.Length;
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
                + " " + (boxed is IPair<string> s && s.Add("p") == "string:p" ? "y" : "n")
                + (new BaseInt() is IPair<string> notString ? notString.Add("x") : "n"));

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

            var arrayPairs = new ArrayPairs();
            IPair<string[]> strings = arrayPairs;
            IPair<Uint8Array> bytes = arrayPairs;
            IPair<int> fourInt = arrayPairs;
            IPair<string> fourString = arrayPairs;
            Func<string[], string> addStrings = strings.Add;
            Func<Uint8Array, string> addBytes = bytes.Add;
            Func<int, string> addInt = fourInt.Add;
            Func<string, string> addString = fourString.Add;
            Console.WriteLine(
                "arrays " + strings.Add(new string[2]) + " " + bytes.Add(new Uint8Array(3)) + " " + fourInt.Add(7)
                + " " + fourString.Add("t") + " " + strings.Count(new string[1]) + " " + bytes.Count() + " " + fourInt.Count(1, 2)
                + " " + fourString.Count("a", "b", "c"));
            Console.WriteLine(
                "array delegates " + addStrings(new string[4]) + " " + addBytes(new Uint8Array(5)) + " " + addInt(8)
                + " " + addString("u") + " " + CallPair(bytes, new Uint8Array(6)) + " " + CallPair(fourInt, 9));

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

    /// <summary>
    /// An await foreach over a doubled IAsyncEnumerable passes GetAsyncEnumerator's token before the
    /// interface type (#175). Expected values are .NET 8's.
    /// </summary>
    public static class DoubledAsyncEnumerableTests
    {
        public class Both : IAsyncEnumerable<int>, IAsyncEnumerable<string>
        {
            IAsyncEnumerator<int> IAsyncEnumerable<int>.GetAsyncEnumerator(CancellationToken token)
                => Ints().GetAsyncEnumerator(token);

            IAsyncEnumerator<string> IAsyncEnumerable<string>.GetAsyncEnumerator(CancellationToken token)
                => Strings().GetAsyncEnumerator(token);

            private static async IAsyncEnumerable<int> Ints()
            {
                yield return 1;
                yield return 2;
            }

            private static async IAsyncEnumerable<string> Strings()
            {
                yield return "a";
                yield return "b";
            }
        }

        public static async void Main()
        {
            IAsyncEnumerable<string> strings = new Both();
            IAsyncEnumerable<int> ints = new Both();
            var text = "";
            await foreach (var item in strings)
            {
                text += item;
            }

            await foreach (var item in ints)
            {
                text += item;
            }

            Console.WriteLine("await foreach " + text);
        }
    }
}
