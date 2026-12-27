//-----------------------------------------------------------------------
// <copyright file="GenericTypeCacheTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Runtime.CompilerServices;
    using SunlightUnit;

    /// <summary>
    /// #317: a generic type with two or more parameters finds the types it already made, and nothing else.
    /// A generic method names its types when it runs, so each test decides when a type is made.
    /// </summary>
    [TestFixture]
    public class GenericTypeCacheTests
    {
        private class Pair<TFirst, TSecond>
        {
            public TSecond Second;
        }

        private class Triple<TFirst, TSecond, TThird>
        {
            public TThird Third;
        }

        private class Second
        {
        }

        private class Third
        {
        }

        // Minified, a member that NScript puts on Object.prototype can have the same short name as a type's id.
        [Test]
        public static void Member_of_every_object_is_not_taken_for_a_type(Assert assert)
        {
            MakePair<string, int>();
            MakeTriple<string, int, int>();
            string second = typeof(Second).TypeId;
            string third = typeof(Third).TypeId;
            AddToEveryObject(second);
            AddToEveryObject(third);
            try
            {
                assert.IsTrue(MakePair<string, Second>() is Pair<string, Second>, "the second argument's id is a member of every object");
                assert.IsTrue(MakeTriple<string, Second, int>() is Triple<string, Second, int>, "the middle argument's is");
                assert.IsTrue(MakeTriple<string, int, Third>() is Triple<string, int, Third>, "the last argument's is");
            }
            finally
            {
                RemoveFromEveryObject(second);
                RemoveFromEveryObject(third);
            }
        }

        [Test]
        public static void Another_last_argument_keeps_the_types_already_made(Assert assert)
        {
            object pair = MakePair<int, string>();
            object triple = MakeTriple<int, string, string>();

            MakePair<int, bool>();
            MakeTriple<int, string, bool>();
            MakeTriple<int, bool, bool>();

            assert.IsTrue(IsPair<int, string>(pair), "a pair is still of the type that made it");
            assert.IsTrue(MakePair<int, string>().GetType() == pair.GetType(), "and a new one is of the same type");
            assert.IsTrue(IsTriple<int, string, string>(triple), "a triple is still of the type that made it");
            assert.IsTrue(MakeTriple<int, string, string>().GetType() == triple.GetType(), "and a new one is of the same type");
        }

        private static object MakePair<TFirst, TSecond>() => new Pair<TFirst, TSecond>();

        private static object MakeTriple<TFirst, TSecond, TThird>() => new Triple<TFirst, TSecond, TThird>();

        private static bool IsPair<TFirst, TSecond>(object value) => value is Pair<TFirst, TSecond>;

        private static bool IsTriple<TFirst, TSecond, TThird>(object value) => value is Triple<TFirst, TSecond, TThird>;

        // Not enumerable, as NScript's own.
        [Script("@:Object.defineProperty(@:Object.prototype, name, { value: function() { }, configurable: true });")]
        private static extern void AddToEveryObject(string name);

        [Script("delete @:Object.prototype[name];")]
        private static extern void RemoveFromEveryObject(string name);
    }
}
