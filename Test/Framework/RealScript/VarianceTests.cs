//-----------------------------------------------------------------------
// <copyright file="VarianceTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections.Generic;
    using Generic = System.Collections.Generic;

    /// <summary>
    /// Generic interface variance and array covariance (#175). An interface method's slot is named after
    /// the interface's generic definition, so a List&lt;Cat&gt; serves calls made through
    /// IEnumerable&lt;Animal&gt;; is, as and casts match by variance. Expected values are .NET 8's.
    /// </summary>
    public static class VarianceTests
    {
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

        public class Dog : Animal
        {
        }

        public class CatList : Generic.List<Cat>
        {
        }

        public class ByName : IEqualityComparer<Animal>
        {
            public bool Equals(Animal a, Animal b) => a.Name == b.Name;

            public int GetHashCode(Animal a) => 1;
        }

        public interface IContra<in T>
        {
        }

        // C : I<I<C>> with I contravariant: C to I<C> asks C to I<C> again. The CLR answers no.
        public class SelfContra : IContra<IContra<SelfContra>>
        {
        }

        public static void Main()
        {
            var cats = new Generic.List<Cat> { new Cat(), new Cat() };
            IEnumerable<Animal> animals = cats;
            IEnumerator<Animal> en = animals.GetEnumerator();
            en.MoveNext();
            Cat[] catArray = { new Cat() };
            IEnumerable<Animal> fromArray = catArray;
            IEqualityComparer<Cat> comparer = new ByName();
            Console.WriteLine(
                "call " + en.Current.Name + " " + First(animals).Name + " " + First<Animal>(catArray).Name
                + " " + Y(fromArray.GetEnumerator().MoveNext()) + Y(comparer.Equals(new Cat(), new Cat())));

            object list = cats;
            Console.WriteLine(
                "is list " + Y(list is IEnumerable<Animal>) + Y(list is IEnumerable<object>) + Y(list is IEnumerable<Dog>)
                + Y(list is Generic.IList<Animal>) + Y(list is IEnumerable<string>) + Y(list is IEnumerable<Animal>));

            object ints = new Generic.List<int>();
            Console.WriteLine("is ints " + Y(ints is IEnumerable<int>) + Y(ints is IEnumerable<object>));

            object byName = new ByName();
            Console.WriteLine(
                "is comparer " + Y(byName is IEqualityComparer<Cat>) + Y(byName is IEqualityComparer<Animal>)
                + Y(byName is IEqualityComparer<object>));

            object array = new Cat[1];
            object intArray = new int[1];
            Console.WriteLine(
                "is array " + Y(array is Animal[]) + Y(array is object[]) + Y(array is Dog[]) + Y(array is Generic.IList<Animal>)
                + Y(array is IEnumerable<Animal>) + Y(array is Generic.IList<Dog>) + Y(intArray is object[])
                + Y(intArray is IEnumerable<object>) + Y(intArray is Generic.IList<int>));

            object nested = new Generic.List<Generic.List<Cat>>();
            object derived = new CatList();
            Console.WriteLine(
                "is other " + Y(nested is IEnumerable<IEnumerable<Animal>>) + Y(nested is IEnumerable<Generic.IList<Animal>>)
                + Y(derived is IEnumerable<Animal>) + Y(derived is Generic.List<Animal>));

            string cast = string.Empty;
            try
            {
                cast = Y(((IEnumerable<Animal>)list) != null) + Y((list as IEnumerable<Dog>) == null);
                cast += Y(((IEnumerable<Dog>)list) != null);
            }
            catch
            {
                cast += "-";
            }

            Console.WriteLine("cast " + cast);

            object text = "s";
            Console.WriteLine(
                "as array " + Y((array as object[]) != null) + Y((new string[1] as object) as object[] != null)
                + Y((intArray as object[]) == null) + Y((text as object[]) == null));

            object self = new SelfContra();
            Console.WriteLine(
                "cycle " + Y(self is IContra<SelfContra>) + Y(self is IContra<SelfContra>)
                + Y(self is IContra<IContra<SelfContra>>));

            // Two imported types: their array types have one FullName, ArrayG`1<null>; the cache tells
            // them apart by the type object. Not .NET: these types exist only in JS.
            object bytes = new Generic.List<Uint8Array[]>();
            object signed = new Generic.List<Int8Array[]>();
            Console.WriteLine(
                "imported " + ImportedChecks(bytes, signed) + " " + ImportedChecks(bytes, signed)
                + " " + Y((object)new Uint8Array[1] is Int8Array[]) + " " + ImportedArrayVarianceCacheUsesTargetIdentity());

            // Two closed types of one generic struct: each box knows its own.
            var intValue = new Holder<int> { Value = 1 };
            object intBox = intValue;
            object stringBox = new Holder<string> { Value = "s" };
            Console.WriteLine(
                "struct boxes " + Y(intBox is Holder<int>) + Y(intBox is Holder<string>) + Y(stringBox is Holder<string>)
                + Y(stringBox is Holder<int>) + Y(intBox.GetType() == typeof(Holder<int>))
                + Y(intBox.GetType() != stringBox.GetType()) + Y(ReferenceEquals(intBox, (object)intValue))
                + " " + ((Holder<int>)intBox).Value + ((Holder<string>)stringBox).Value);

            // This static class registers itself, as typeof gives it; System.Type's initializer runs first.
            Console.WriteLine("registry " + Y(Type.GetType(typeof(VarianceTests).FullName) == typeof(VarianceTests)));
        }

        public struct Holder<T>
        {
            public T Value;
        }

        public interface IOutPair<out A, out B>
        {
        }

        // One source class per order, so each order starts with a cold cache.
        public class BytesFirst : IOutPair<Uint8Array[], string>
        {
        }

        public class SignedFirst : IOutPair<Uint8Array[], string>
        {
        }

        // IOutPair<Uint8Array[], object> and IOutPair<Int8Array[], object> have one FullName; both
        // need a variance check (string to object), so the cache must tell them apart by identity.
        private static string ImportedArrayVarianceCacheUsesTargetIdentity()
        {
            object bytesFirst = new BytesFirst();
            object signedFirst = new SignedFirst();
            var cold = Y(bytesFirst is IOutPair<Uint8Array[], object>) + Y(bytesFirst is IOutPair<Int8Array[], object>)
                + Y(signedFirst is IOutPair<Int8Array[], object>) + Y(signedFirst is IOutPair<Uint8Array[], object>);
            var warm = Y(bytesFirst is IOutPair<Int8Array[], object>) + Y(bytesFirst is IOutPair<Uint8Array[], object>)
                + Y(signedFirst is IOutPair<Uint8Array[], object>) + Y(signedFirst is IOutPair<Int8Array[], object>);
            return cold + " " + warm;
        }

        // The second call hits the cache.
        private static string ImportedChecks(object bytes, object signed)
            => Y(bytes is IEnumerable<Uint8Array[]>) + Y(bytes is IEnumerable<Int8Array[]>)
                + Y(signed is IEnumerable<Int8Array[]>) + Y(signed is IEnumerable<Uint8Array[]>);

        private static T First<T>(IEnumerable<T> items)
        {
            var enumerator = items.GetEnumerator();
            enumerator.MoveNext();
            return enumerator.Current;
        }

        private static string Y(bool b) => b ? "y" : "n";
    }
}
