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
        }

        private static T First<T>(IEnumerable<T> items)
        {
            var enumerator = items.GetEnumerator();
            enumerator.MoveNext();
            return enumerator.Current;
        }

        private static string Y(bool b) => b ? "y" : "n";
    }
}
