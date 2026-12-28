//-----------------------------------------------------------------------
// <copyright file="StringDictionaryTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using SunlightUnit;

    /// <summary>
    /// #308: StringDictionary.Remove must not return true for a missing key or decrement Count,
    /// and keys that happen to name Object.prototype members are ordinary keys.
    /// </summary>
    [TestFixture]
    public class StringDictionaryTests
    {
        [Test]
        public static void RemovingMissingKeysLeavesCountUnchanged(Assert assert)
        {
            var dict = new StringDictionary<int>();
            assert.StrictEqual(dict.Count, 0, "starts empty");
            assert.StrictEqual(dict.Remove("missing"), false, "Remove on an empty dictionary returns false");
            assert.StrictEqual(dict.Count, 0, "count still 0 after a failed Remove");

            dict["a"] = 1;
            assert.StrictEqual(dict.Count, 1, "one key added");
            assert.StrictEqual(dict.Remove("b"), false, "removing an absent key returns false");
            assert.StrictEqual(dict.Remove("a"), true, "removing a present key returns true");
            assert.StrictEqual(dict.Count, 0, "count back to 0");
            assert.StrictEqual(dict.Remove("a"), false, "removing the same key twice returns false the second time");
            assert.StrictEqual(dict.Count, 0, "count stays 0 after double remove");

            dict["a"] = 2;
            dict["b"] = 3;
            int removed;
            assert.IsTrue(dict.TryGetValue("a", out removed) && removed == 2, "value still readable");
            assert.StrictEqual(dict.Count, 2, "count reflects two keys");
            assert.StrictEqual(dict.Remove("b"), true, "remove b");
            assert.StrictEqual(dict.Remove("a"), true, "remove a");
            assert.StrictEqual(dict.Count, 0, "both removed leaves count 0");
        }

        [Test]
        public static void PrototypeNamedKeysAreOrdinaryKeys(Assert assert)
        {
            string[] names = new[] { "constructor", "toString", "hasOwnProperty", "valueOf", "__proto__" };
            var dict = new StringDictionary<int>();

            for (int i = 0; i < names.Length; i++)
            {
                assert.IsFalse(dict.ContainsKey(names[i]), "empty dictionary does not contain " + names[i]);
                assert.IsFalse(dict.Remove(names[i]), "Remove of inherited name " + names[i] + " returns false");
                assert.StrictEqual(dict.Count, 0, "failed Remove of " + names[i] + " leaves Count 0");
            }

            for (int i = 0; i < names.Length; i++)
            {
                dict.Add(names[i], i + 10);
            }

            assert.StrictEqual(dict.Count, names.Length, "Add of prototype-named keys adds every one");
            for (int i = 0; i < names.Length; i++)
            {
                assert.IsTrue(dict.ContainsKey(names[i]), "contains " + names[i]);
                assert.StrictEqual(dict[names[i]], i + 10, "reads back " + names[i]);
                int value;
                assert.IsTrue(dict.TryGetValue(names[i], out value) && value == i + 10, "TryGetValue " + names[i]);
            }

            // Indexer overwrite must not double count.
            dict["__proto__"] = 99;
            assert.StrictEqual(dict["__proto__"], 99, "overwrite __proto__ reads back");
            assert.StrictEqual(dict.Count, names.Length, "overwriting an existing key does not change Count");

            for (int i = 0; i < names.Length; i++)
            {
                assert.IsTrue(dict.Remove(names[i]), "Remove " + names[i] + " returns true");
                assert.StrictEqual(dict.Count, names.Length - 1 - i, "Count drops by exactly one after removing " + names[i]);
            }

            dict["toString"] = 42;
            dict.Clear();
            assert.IsTrue(HasNullPrototypeBacking(dict), "Clear restores a null-prototype backing object (not {})");
            assert.StrictEqual(dict.Count, 0, "Clear resets Count");
            assert.IsFalse(dict.ContainsKey("toString"), "Clear removes prototype-named keys too");
            assert.IsFalse(dict.Remove("constructor"), "Remove after Clear returns false");
            assert.StrictEqual(dict.Count, 0, "Remove after Clear leaves Count 0");

            dict["__proto__"] = 77;
            assert.IsTrue(dict.ContainsKey("__proto__"), "indexer __proto__ after Clear creates own key");
            assert.StrictEqual(dict["__proto__"], 77, "indexer __proto__ after Clear reads back 77");
            assert.StrictEqual(dict.Count, 1, "indexer __proto__ after Clear sets Count 1");

            dict.Clear();
            assert.IsTrue(HasNullPrototypeBacking(dict), "second Clear also restores a null-prototype backing object");
            dict.Add("constructor", 88);
            assert.IsTrue(dict.ContainsKey("constructor"), "Add constructor after Clear creates own key");
            assert.StrictEqual(dict["constructor"], 88, "Add constructor after Clear reads back 88");
            assert.StrictEqual(dict.Count, 1, "Add constructor after Clear sets Count 1");
        }

        [Test]
        public static void DuplicateAddOfPrototypeNamedKeyThrowsOnlyWhenPresent(Assert assert)
        {
            var dict = new StringDictionary<int>();
            dict.Add("constructor", 1);
            assert.Throws(() => dict.Add("constructor", 2));
            assert.StrictEqual(dict.Count, 1, "failed duplicate Add does not change Count");
            assert.StrictEqual(dict["constructor"], 1, "failed duplicate Add leaves value alone");
        }

        [Test]
        public static void WrappingExistingObjectUsesOwnPropertiesOnly(Assert assert)
        {
            var dict = new StringDictionary<int>(MakePlainObject());
            assert.StrictEqual(dict.Count, 2, "counts own properties of wrapped object");
            assert.IsFalse(dict.ContainsKey("toString"), "does not treat inherited toString as own");
            assert.IsFalse(dict.Remove("toString"), "does not remove inherited toString");
            assert.StrictEqual(dict.Count, 2, "failed Remove on inherited key leaves Count unchanged");
            assert.IsTrue(dict.Remove("x"), "removes own key x");
            assert.StrictEqual(dict.Count, 1, "Count decremented once");
            assert.IsTrue(dict["y"] == 22, "own key y still present");
        }

        [Test]
        public static void WrappedPlainObjectHandlesSpecialAndInheritedKeys(Assert assert)
        {
            // (a) __proto__ via indexer on a wrapped plain object (with Object.prototype).
            var a = new StringDictionary<int>(MakePlainObject());
            a["__proto__"] = 7;
            assert.IsTrue(a.ContainsKey("__proto__"), "indexer __proto__ creates own property on wrapped plain object");
            assert.StrictEqual(a["__proto__"], 7, "wrapped __proto__ reads back 7");
            assert.StrictEqual(a.Count, 3, "wrapped __proto__ increments Count to 3");
            a["__proto__"] = 8;
            assert.StrictEqual(a["__proto__"], 8, "overwritten wrapped __proto__ reads back 8");
            assert.StrictEqual(a.Count, 3, "overwriting wrapped __proto__ leaves Count 3");
            assert.IsTrue(a.Remove("__proto__"), "Remove of wrapped __proto__ returns true");
            assert.IsFalse(a.ContainsKey("__proto__"), "wrapped __proto__ gone after Remove");
            assert.StrictEqual(a.Count, 2, "wrapped Count back to 2 after __proto__ Remove");

            // (b) Add("__proto__", ...) and duplicate Add on wrapped plain object.
            var b = new StringDictionary<int>(MakePlainObject());
            b.Add("__proto__", 55);
            assert.IsTrue(b.ContainsKey("__proto__"), "Add __proto__ creates own property on wrapped plain object");
            assert.StrictEqual(b["__proto__"], 55, "Add __proto__ reads back 55");
            assert.StrictEqual(b.Count, 3, "Add __proto__ increments Count to 3");
            assert.Throws(() => b.Add("__proto__", 99));
            assert.StrictEqual(b["__proto__"], 55, "duplicate Add leaves __proto__ value 55");
            assert.StrictEqual(b.Count, 3, "duplicate Add leaves Count 3");
            assert.IsTrue(b.Remove("__proto__"), "Remove after Add __proto__ returns true");
            assert.StrictEqual(b.Count, 2, "Count back to 2 after Add/Remove __proto__");

            // (c) Inherited-name indexer assignment on wrapped plain object.
            var c = new StringDictionary<int>(MakePlainObject());
            c["toString"] = 33;
            assert.IsTrue(c.ContainsKey("toString"), "indexer toString creates own property");
            assert.StrictEqual(c["toString"], 33, "own toString reads back 33");
            assert.StrictEqual(c.Count, 3, "indexer toString increases Count once to 3");
            c["toString"] = 44;
            assert.StrictEqual(c["toString"], 44, "own toString overwritten to 44");
            assert.StrictEqual(c.Count, 3, "overwriting own toString leaves Count 3");
            assert.IsTrue(c.Remove("toString"), "Remove own toString returns true");
            assert.StrictEqual(c.Count, 2, "Count back to 2 after Remove toString");

            // (d) Non-configurable wrapped key cannot be removed; ordinary key still can.
            var locked = new StringDictionary<int>(MakeObjectWithLockedKey());
            assert.StrictEqual(locked.Count, 2, "locked object starts with 2 own keys");
            assert.IsFalse(locked.Remove("locked"), "Remove of non-configurable key returns false");
            assert.IsTrue(locked.ContainsKey("locked"), "non-configurable key still present");
            assert.StrictEqual(locked["locked"], 7, "non-configurable key value unchanged");
            assert.StrictEqual(locked.Count, 2, "Count unchanged after failed Remove of non-configurable key");
            assert.IsTrue(locked.Remove("x"), "Remove of ordinary configurable key still returns true");
            assert.StrictEqual(locked.Count, 1, "Count drops to 1 after removing x");
        }

        [Script("return { x: 11, y: 22 };")]
        private static extern Object MakePlainObject();

        [Script("var o = { x: 11 }; @:Object.defineProperty(o, 'locked', { value: 7, writable: true, enumerable: true, configurable: false }); return o;")]
        private static extern Object MakeObjectWithLockedKey();

        [Script("return @:Object.getPrototypeOf(d.@{[mscorlib]System.Collections.Generic.StringDictionary`1::innerDict}) === null;")]
        private static extern bool HasNullPrototypeBacking(StringDictionary<int> d);
    }
}
