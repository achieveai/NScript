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
            assert.StrictEqual(dict.Count, 0, "Clear resets Count");
            assert.IsFalse(dict.ContainsKey("toString"), "Clear removes prototype-named keys too");
            assert.IsFalse(dict.Remove("constructor"), "Remove after Clear returns false");
            assert.StrictEqual(dict.Count, 0, "Remove after Clear leaves Count 0");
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

        [Script("return { x: 11, y: 22 };")]
        private static extern Object MakePlainObject();
    }
}
