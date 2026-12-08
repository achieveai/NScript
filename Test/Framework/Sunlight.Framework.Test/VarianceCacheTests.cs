//-----------------------------------------------------------------------
// <copyright file="VarianceCacheTests.cs" company="">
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
    /// #175: the variance cache on a source type keeps at most 64 settled targets.
    /// </summary>
    [TestFixture]
    public class VarianceCacheTests
    {
        private class Box<T>
        {
        }

        // Only this test uses it, so no other test has filled the caches of its types.
        private class Tag
        {
        }

        // How many targets the source type keeps, or -1 before its first variant check.
        [Script("var m = type.@{[mscorlib]System.Type::variantMatches}; return m ? m.size : -1;")]
        private static extern int CachedTargets(Type type);

        // n checks of o against IEnumerable<IEnumerable<T>>, IEnumerable<IEnumerable<Box<T>>>, ...
        // Each asks o's type, and in it List<Tag>, about a new target.
        private static int Matches<T>(object o, int n)
            => n == 0 ? 0 : (o is IEnumerable<IEnumerable<T>> ? 1 : 0) + Matches<Box<T>>(o, n - 1);

        [Test]
        public static void KeepsAtMost64TargetsPerSource(Assert assert)
        {
            object lists = new List<List<Tag>>();
            assert.Equal(Matches<Tag>(lists, 70), 1, "only the first target matches");
            assert.Equal(CachedTargets(typeof(List<List<Tag>>)), 6, "the outermost source starts over past 64: 70 - 65 + 1");
            assert.Equal(CachedTargets(typeof(List<Tag>)), 64, "a source met only in nested checks stops at 64");
            assert.Equal(Matches<Tag>(lists, 70), 1, "the second round answers the same");
            assert.IsTrue(CachedTargets(typeof(List<List<Tag>>)) <= 65, "and stays bounded");
            assert.IsTrue(lists is IEnumerable<IEnumerable<object>>, "a variant match after the clear");
            assert.IsTrue(!(lists is IEnumerable<IEnumerable<int>>), "a value type argument still does not vary");
        }
    }
}
