namespace Sunlight.Framework.Test
{
    using System;
    using SunlightUnit;

    /// <summary>
    /// #290: delegate == and != compare invocation lists, as C# defines them.
    /// </summary>
    [TestFixture]
    public class DelegateEqualityTests
    {
        /// <summary>Same shape as Action, a different delegate type.</summary>
        public delegate void OtherAction();

        private static void Callback()
        {
        }

        private static void OtherCallback()
        {
        }

        /// <summary>
        /// Pins a documented limit (docs/language/limitations.md): an NScript delegate is a plain JS
        /// function with no delegate type, so == through System.Delegate compares callbacks only.
        /// C# would say false for both comparisons below.
        /// </summary>
        [Test]
        public static void DelegateTypesAreNotCompared(Assert assert)
        {
            Action action = Callback;
            OtherAction other = Callback;
            assert.IsTrue((Delegate)action == (Delegate)other, "One method as two delegate types compares equal");

            Action actions = action;
            actions += OtherCallback;
            OtherAction others = other;
            others += OtherCallback;
            assert.IsTrue((Delegate)actions == (Delegate)others, "Combinations of the same callbacks compare equal across types");
            assert.IsTrue(!((Delegate)actions != (Delegate)others), "!= agrees across types");
        }

        [Test]
        public static void CombinationsOfTheSameCallbacksAreEqual(Assert assert)
        {
            Action a = () => { };
            Action b = () => { };
            Action c = () => { };
            Action ab1 = a;
            ab1 += b;
            Action ab2 = a;
            ab2 += b;
            Action ba = b;
            ba += a;
            Action abc = ab1;
            abc += c;
            Action ac = a;
            ac += c;

            assert.IsTrue((object)ab1 != (object)ab2, "The two combinations are separate objects");
            assert.IsTrue(ab1 == ab2, "Same callbacks in the same order are equal");
            assert.IsTrue(!(ab1 != ab2), "!= agrees with ==");
            assert.IsTrue(ab1 != ba, "Order matters");
            assert.IsTrue(ab1 != ac, "Same first callback, different second: not equal");
            assert.IsTrue(!(ab1 == ac), "== agrees on a later-slot difference");
            assert.IsTrue(ab1 != abc, "A longer list is not equal");
            assert.IsTrue(ab1 != a, "A combination is not equal to one of its parts");
            assert.IsTrue(a == a, "A delegate equals itself");
            assert.IsTrue(a != b, "Different callbacks are not equal");

            Delegate d1 = ab1;
            Delegate d2 = ab2;
            assert.IsTrue(d1 == d2, "The same holds for operands typed Delegate");
            assert.IsTrue(!(d1 != d2), "!= agrees for operands typed Delegate");
        }

        [Test]
        public static void NullComparesLikeCSharp(Assert assert)
        {
            Action a = () => { };
            Action ab = a;
            ab += a;
            Action none = null;
            Action alsoNone = null;

            assert.IsTrue(a != null, "A delegate is not null");
            assert.IsTrue(!(ab == null), "A combination is not null");
            assert.IsTrue(none == null, "A null delegate is null");
            assert.IsTrue(none == alsoNone, "Two null variables are equal");
            assert.IsTrue(a != none, "A delegate differs from a null variable");
            assert.IsTrue(none != ab, "A null variable differs from a combination");
        }
    }
}
