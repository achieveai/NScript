//-----------------------------------------------------------------------
// <copyright file="GenericSamples.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    public class TestGeneric<T>
    {
        public class TestSubClass
        {
            public static T Foo<V>(T bar, T foo)
            {
                return bar;
            }
        }

        public class TestSubClass2<U>
        {
            public static U Foo<V>(T t, U u, V v)
            {
                return u;
            }
        }

        public T Foo(T bar)
        {
            return bar;
        }

        public T Foo(TestGeneric<T> bar)
        {
            return default(T);
        }

        public T Foo<V>(TestGeneric<T> bar, TestGeneric<V> b)
        {
            return default(T);
        }

        public T Foo<V>(TestGeneric<V> bar)
        {
            return default(T);
        }
    }

    public class TestGeneric
    {
        public int Foo(int bar)
        {
            return bar;
        }

        public int GenericTypeMethod(int bar)
        {
            return (new TestGeneric<int>()).Foo(bar);
        }

        public Too Foo<Too, Uoo>(Too bar, Uoo var2)
            where Too : struct
            where Uoo : class
        {
            return bar;
        }

        public T Foo<T, U>(U bar, T foo)
        {
            return TestGeneric<T>.TestSubClass.Foo<bool>(foo, foo);
        }
    }

    /// <summary>
    /// Definition for GenericSamples
    /// </summary>
    public class GenericSamples
    {
        public static List<GenericSamples> NewGenericObject()
        {
            return new List<GenericSamples>();
        }

        public static List<T> NewGenericObject2<T>() where T : GenericSamples
        {
            return new List<T>();
        }

        public int GenericMethodCall(string bar, int foo)
        {
            return TestGeneric<int>.TestSubClass.Foo<bool>(foo, foo);
        }

        public T GenericMethodCall2<T, U>(U bar, T foo)
        {
            return TestGeneric<T>.TestSubClass.Foo<bool>(foo, foo);
        }

        public T GenericMethodCall3<T, U>(U bar, T foo)
        {
            return TestGeneric<U>.TestSubClass2<T>.Foo<bool>(bar, foo, true);
        }

        public T GetDefaultValue<T>() where T : new()
        {
            return default(T);
        }
    }

    public class GenericSamples<T>
    {
        public static List<T> NewGenericObject()
        {
            return new List<T>();
        }
    }

    public class GenericSamplesList : List<GenericSamples>
    {
        public GenericSamplesList(int count)
        {
        }

        public override void InsertAt(GenericSamples elem, int index)
        {
            base.InsertAt(elem, index);
        }

        public override void RemoveAt(int index)
        {
            base.RemoveAt(index);
        }
    }

    public class GenericRegressions
    {
        string target;

        public static void GenericStructBoxing(IDictionary<string, int> dict)
        {
            var tmp_ = dict.GetEnumerator();
            try
            {
                while (tmp_.MoveNext())
                {
                    var kvPair = tmp_.Current;
                    Console.WriteLine(kvPair.Key + " -> " + kvPair.Value);
                }
            }
            finally
            {
                if (tmp_ != null)
                {
                    tmp_.Dispose();
                }
            }
        }

        public static T TestGenericInterfacePropertyCall<T>(IEnumerable<T> t)
        {
            var tmp_ = t.GetEnumerator();
            try
            {
                while (tmp_.MoveNext())
                {
                    var i = tmp_.Current;
                    return i;
                }
            }
            finally
            {
                if (tmp_ != null)
                {
                    tmp_.Dispose();
                }
            }

            return default(T);
        }

        public static void TestGenericMethodCalls()
        {
            var tmp = new TestGeneric<int>();
            var tmp1 = new TestGeneric<long>();
            var tmp2 = new TestGeneric<int>();
            tmp.Foo(1);
            tmp.Foo(tmp2);
            tmp.Foo<int>(tmp2);
            tmp.Foo<long>(tmp2, tmp1);
        }

        public static bool IsW3wc(string target)
        {
            return true;
        }

        [IgnoreGenericArguments]
        public void AddEvent<T, U>(
            string name,
            Action<T, U> action,
            bool onCapture = false)
        {
            bool isW3wc = GenericRegressions.IsW3wc(this.target);
        }
    }

    public class MultiArgGeneric<T, U>
        where T : new()
        where U : new()
    {
        public static T t;
        public static U u;

        public MultiArgGeneric() { }

        public string GetValue()
        {
            return t.ToString() + u.ToString();
        }
    }

    public class MultiArgGeneric<T, U, V>
        : MultiArgGeneric<T, U>
        where T : new()
        where U : new()
        where V : new()
    {
        public static V v;

        public MultiArgGeneric() { }

        public string GetValue()
        {
            return base.GetValue() + v.ToString();
        }
    }

    /// <summary>
    /// An imported type has no type id of its own, and still is its own type argument (PR #172).
    /// </summary>
    public static class ImportedGenericTests
    {
        public static void Main()
        {
            object bytes = new List<Uint8Array>();
            Write("list same", bytes is List<Uint8Array>);
            Write("list other", bytes is List<Int8Array>);
            Write("list own id", bytes is List<RegularExpression>);
            Write("list class", bytes is List<Plain>);
            Write("list JsonType", (object)new List<JsonA>() is List<JsonB>);

            object nested = new List<List<Uint8Array>>();
            Write("nested same", nested is List<List<Uint8Array>>);
            Write("nested other", nested is List<List<Int8Array>>);

            Write("first same", (object)new Pair<Uint8Array, int>() is Pair<Uint8Array, int>);
            Write("first other", (object)new Pair<Uint8Array, int>() is Pair<Int8Array, int>);
            Write("second same", (object)new Pair<int, Uint8Array>() is Pair<int, Uint8Array>);
            Write("second other", (object)new Pair<Plain, Uint8Array>() is Pair<Plain, Int8Array>);
            Write("both same", IsPair<Int16Array, Int32Array>(new Pair<Int16Array, Int32Array>()));
            Write("both swapped", IsPair<Int32Array, Int16Array>(new Pair<Int16Array, Int32Array>()));

            Write("method same", Is<Uint8Array>(Make<Uint8Array>()));
            Write("method other", Is<Int8Array>(Make<Uint8Array>()));
            Write("named then method", Is<Uint8Array>(bytes));
            Write("method then named", Make<Uint8Array>() is List<Uint8Array>);
            Write("one type object", TypeOfList<Uint8Array>() == typeof(List<Uint8Array>));
            Write("nested method same", Make<List<Uint8Array>>() is List<List<Uint8Array>>);
            Write("nested method other", Make<List<Uint8Array>>() is List<List<Int8Array>>);
            Write("only in methods", Is<Uint32Array>(Make<Uint32Array>()));
            Write("only in methods other", Is<Float32Array>(Make<Uint32Array>()));

            Holder<Uint8Array>.Count = 3;
            Holder<Plain>.Count = 5;
            Console.WriteLine("static same " + Holder<Uint8Array>.Count);
            Console.WriteLine("static other " + Holder<Int8Array>.Count);
            Console.WriteLine("static class " + Holder<Plain>.Count + " " + Holder<JsonA>.Count);
            Holder<Uint8Array>.Add();
            AddTo<Uint8Array>();
            Console.WriteLine("static methods " + Holder<Uint8Array>.Count + " " + Holder<Int8Array>.Count);

            Write("class method same", new Holder<Uint8Array>().IsList(new Holder<Uint8Array>().MakeList()));
            Write("class method other", new Holder<Int8Array>().IsList(new Holder<Uint8Array>().MakeList()));

            Func<object, bool> isBytes = Is<Uint8Array>;
            Func<object, bool> isSigned = Is<Int8Array>;
            Write("delegate same", isBytes(bytes));
            Write("delegate other", isSigned(bytes));

            var items = new System.Collections.Generic.List<Uint8Array>();
            items.Add(null);
            items.Add(null);
            Console.WriteLine("foreach " + CountOf(items));
            int yielded = 0;
            foreach (Uint8Array item in Repeat<Uint8Array>(null))
            {
                yielded++;
            }

            Console.WriteLine("yield " + yielded);
            Write("nothing written", typeof(Uint8Array).TypeId == null && WrittenNames(typeof(Uint8Array)) == "");
        }

        private static void Write(string name, bool value)
        {
            Console.WriteLine(name + (value ? " true" : " false"));
        }

        private static object Make<T>()
        {
            return new List<T>();
        }

        private static bool Is<T>(object value)
        {
            return value is List<T>;
        }

        private static bool IsPair<A, B>(object value)
        {
            return value is Pair<A, B>;
        }

        private static Type TypeOfList<T>()
        {
            return typeof(List<T>);
        }

        private static void AddTo<T>()
        {
            Holder<T>.Add();
        }

        private static int CountOf<T>(IEnumerable<T> items)
        {
            int count = 0;
            foreach (T item in items)
            {
                count++;
            }

            return count;
        }

        private static IEnumerable<T> Repeat<T>(T item)
        {
            yield return item;
            yield return item;
        }

        [Script("return @:Object.keys(type).join();")]
        private static extern string WrittenNames(Type type);

        private class List<T>
        {
        }

        private class Holder<T>
        {
            public static int Count;

            public static void Add()
            {
                Count++;
            }

            public object MakeList()
            {
                return new List<T>();
            }

            public bool IsList(object value)
            {
                return value is List<T>;
            }
        }

        private class Pair<A, B>
        {
        }

        private class Plain
        {
        }

        [JsonType]
        private class JsonA
        {
            public extern int Value { get; set; }
        }

        [JsonType]
        private class JsonB
        {
            public extern int Value { get; set; }
        }
    }
}
