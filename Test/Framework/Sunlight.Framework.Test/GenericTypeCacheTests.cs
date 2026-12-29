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

        private class OtherFirst
        {
        }

        // Minified, a member that NScript puts on Object.prototype can have the same short name as a type's id.
        [Test]
        public static void Member_of_every_object_is_not_taken_for_a_type(Assert assert)
        {
            MakePair<string, int>();
            MakeTriple<string, int, int>();
            MakeTriple<OtherFirst, int, int>(); // Warm only the parent, never its Second child.
            string second = typeof(Second).TypeId;
            string third = typeof(Third).TypeId;
            object secondToken = null;
            object thirdToken = null;
            try
            {
                secondToken = TryAddToEveryObject(second);
                thirdToken = TryAddToEveryObject(third);
                if (secondToken != null)
                {
                    // Generic helpers leave the challenged closed types cold until these calls.
                    assert.IsTrue(IsPair<string, Second>(MakePair<string, Second>()), "the second argument's id is a member of every object");
                    object middle = MakeTriple<string, Second, int>();
                    assert.IsTrue(IsTriple<string, Second, int>(middle), "the middle argument's is");
                    assert.IsTrue(MakeTriple<string, Second, int>().GetType() == middle.GetType(),
                        "and looking the middle one up again finds the type already made");
                    object otherFirstMiddle = MakeTriple<OtherFirst, Second, int>();
                    assert.IsTrue(otherFirstMiddle.GetType() != middle.GetType(),
                        "and a bare middle key must not lend another first argument's type to this one");
                }

                if (thirdToken != null)
                {
                    assert.IsTrue(IsTriple<string, int, Third>(MakeTriple<string, int, Third>()), "the last argument's is");
                }

                assert.IsTrue(secondToken != null, "the second-argument fixture id was installable on Object.prototype");
                assert.IsTrue(thirdToken != null, "the last-argument fixture id was installable on Object.prototype");
            }
            finally
            {
                RestoreOnEveryObject(thirdToken);
                RestoreOnEveryObject(secondToken);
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

        // Installs the bare-name sentinel unless a non-configurable own property forbids it.
        // Returns an opaque restore token, or null when Object.prototype was left untouched.
        [Script(@"
            var desc = @:Object.getOwnPropertyDescriptor(@:Object.prototype, name);
            if (desc && !desc.configurable) { return null; }
            @:Object.defineProperty(@:Object.prototype, name, { value: function() { }, configurable: true });
            return { savedName: name, savedDesc: desc || null };")]
        private static extern object TryAddToEveryObject(string name);

        // Restores the exact saved own descriptor, or deletes our sentinel if none existed.
        [Script(@"
            if (!token) { return; }
            if (token[""savedDesc""]) {
                @:Object.defineProperty(@:Object.prototype, token[""savedName""], token[""savedDesc""]);
            } else {
                delete @:Object.prototype[token[""savedName""]];
            }")]
        private static extern void RestoreOnEveryObject(object token);
    }
}
