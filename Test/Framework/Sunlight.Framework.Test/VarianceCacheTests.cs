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

        private static string Targets()
            => CachedTargets(typeof(List<List<Tag>>)) + "," + CachedTargets(typeof(List<Tag>));

        [Test]
        public static void KeepsAtMost64TargetsPerSource(Assert assert)
        {
            object lists = new List<List<Tag>>();
            // The first target needs no nested check: List<Tag> implements IEnumerable<Tag> itself.
            // So List<Tag> sees one target fewer than List<List<Tag>>.
            assert.Equal(Matches<Tag>(lists, 64), 1, "only the first target matches");
            assert.Equal(Targets(), "64,63", "64 targets are all kept");
            assert.Equal(Matches<Tag>(lists, 65), 1, "the same 64, then a 65th");
            assert.Equal(Targets(), "1,64", "the outermost source starts over with the 65th; the nested one keeps its 64th");
            // The outer cache holds only the 65th: the first 63 refill it, the 64th starts it over,
            // then the 65th and 66th. List<Tag> already knows 64 targets and keeps no new one.
            assert.Equal(Matches<Tag>(lists, 66), 1, "a 66th");
            assert.Equal(Targets(), "3,64", "a source met only in nested checks keeps no 65th");
            assert.Equal(Matches<Tag>(lists, 70), 1, "a later round answers the same");
            assert.IsTrue(CachedTargets(typeof(List<List<Tag>>)) <= 64 && CachedTargets(typeof(List<Tag>)) == 64, "and both stay bounded");
            assert.IsTrue(lists is IEnumerable<IEnumerable<object>>, "a variant match after the clear");
            assert.IsTrue(!(lists is IEnumerable<IEnumerable<int>>), "a value type argument still does not vary");
        }
    }
}
