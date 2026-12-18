//-----------------------------------------------------------------------
// <copyright file="StringConformanceTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using SunlightUnit;

    /// <summary>
    /// mscorlib string methods must match .NET (#129, #130).
    /// </summary>
    [TestFixture]
    public class StringConformanceTests
    {
        [Test]
        public static void TrimEndTrimsOnlyTheEnd(Assert assert)
        {
            assert.Equal("  a  ".TrimEnd(), "  a", "TrimEnd trims the end");
            assert.Equal("  a  ".TrimStart(), "a  ", "TrimStart trims the start");
            assert.Equal("  a  ".Trim(), "a", "Trim trims both");
        }

        [Test]
        public static void ReplaceReplacesEveryMatch(Assert assert)
        {
            assert.Equal("a-b-c".Replace("-", "+"), "a+b+c", "Replace replaces every match");
            assert.Equal("a.b".Replace(".", "$&"), "a$&b", "replacement text is literal");
            assert.Equal("a-b".Replace("-", null), "ab", "null replacement removes");
            assert.Equal("a-b-c".ReplaceFirst("-", "+"), "a+b-c", "ReplaceFirst still replaces one");
            assert.Equal("a.b.c".ReplaceFirst(".", "$&"), "a$&b.c", "ReplaceFirst replacement is literal");
            assert.Equal("abc".ReplaceFirst("x", "y"), "abc", "ReplaceFirst with no match");
            assert.Throws(() => "abc".Replace("", "x"), (object e) => true, "empty oldText throws, as in .NET");
        }

        // PR 146 review R2: ReplaceFirst replaces one match even when the regex has the g flag.
        [Test]
        public static void RegexReplaceFirstReplacesOneMatch(Assert assert)
        {
            var global = new RegularExpression("\\d", "g");
            assert.Equal("a1b2c3".ReplaceFirst(global, "#"), "a#b2c3", "a global regex replaces only the first match");
            assert.IsTrue(global.Global, "the caller's regex keeps its g flag");
            assert.Equal("A1b2".ReplaceFirst(new RegularExpression("[a-z]\\d", "gi"), "#"), "#b2", "other flags still apply");
            assert.Equal("a1b2c3".ReplaceFirst(new RegularExpression("\\d"), "#"), "a#b2c3", "a non-global regex replaces the first match");
            assert.Equal("a1b2c3".Replace(global, "#"), "a#b#c#", "Replace with a global regex still replaces every match");
        }

        [Test]
        public static void RegexReplaceUsesNativeSemantics(Assert assert)
        {
            assert.Equal("see $a$ and $b$".Replace(new RegularExpression("\\$(.*?)\\$", "g"), "\\($1\\)"), "see \\(a\\) and \\(b\\)", "$1 expands with g");
            assert.Equal("a b b".Replace(new RegularExpression("b"), "X"), "a X b", "no g flag replaces only the first match");
            assert.Equal("abc".Replace(new RegularExpression("b"), "[$&]"), "a[b]c", "$& expands");
            assert.Equal("abc".Replace(new RegularExpression("b"), "$$"), "a$c", "$$ is a literal dollar");
            assert.Equal("abc".Replace("b", "$1"), "a$1c", "string overload keeps $1 literal");
            assert.Equal("Aaa".Replace(new RegularExpression("a", "i"), null), "aa", "null replacement deletes the match and the i flag is kept");
        }

        private static int OrdinalSign(string a, string b)
        {
            var result = string.CompareOrdinal(a, b);
            return result < 0 ? -1 : result > 0 ? 1 : 0;
        }

        // #166
        [Test]
        public static void CompareOrdinalOrdersAsNetDoes(Assert assert)
        {
            assert.Equal(OrdinalSign("a", "b"), -1, "a before b");
            assert.Equal(OrdinalSign("a", "B"), 1, "upper case first");
            assert.Equal(OrdinalSign("ab", "abc"), -1, "a prefix first");
            assert.Equal(OrdinalSign("abc", "abc"), 0, "equal");
            assert.Equal(OrdinalSign(null, ""), -1, "null before the empty string");
            assert.Equal(OrdinalSign("", null), 1, "the empty string after null");
            assert.Equal(OrdinalSign(null, null), 0, "null equals null");
            assert.Equal(OrdinalSign("z", "é"), -1, "z before e acute, by code and not by language");
            assert.Equal(OrdinalSign("é", "é"), -1, "two spellings of e acute are not equal");
            assert.Equal(OrdinalSign("😀", "�"), -1, "UTF-16 code units, not code points");
        }

        // #170
        [Test]
        public static void ToLowerAndToUpperUseDotNetNames(Assert assert)
        {
            assert.Equal("DIV".ToLower(), "div", "ToLower");
            assert.Equal("div".ToUpper(), "DIV", "ToUpper");
            assert.Equal("DIV".ToLowerInvariant(), "div", "ToLowerInvariant");
            assert.Equal("div".ToUpperInvariant(), "DIV", "ToUpperInvariant");
            assert.Equal("ÄÖ Straße".ToLower(), "äö straße", "ToLower handles non-ASCII");
            assert.Equal("äö".ToUpper(), "ÄÖ", "ToUpper handles non-ASCII");
            assert.Equal("ÄÖ".ToLowerInvariant(), "äö", "ToLowerInvariant handles non-ASCII");
            assert.Equal("äö".ToUpperInvariant(), "ÄÖ", "ToUpperInvariant handles non-ASCII");
            assert.Equal("".ToLower(), "", "empty string");
            assert.Equal("Mixed 1-2".ToLower(), "Mixed 1-2".ToLowerCase(), "ToLower matches ToLowerCase");
            assert.Equal("Mixed 1-2".ToUpper(), "Mixed 1-2".ToUpperCase(), "ToUpper matches ToUpperCase");
        }

        // #170: a null receiver throws, like ToLowerCase and like .NET's NullReferenceException.
        [Test]
        public static void ToLowerAndToUpperThrowOnNull(Assert assert)
        {
            string s = null;
            assert.Throws(() => s.ToLowerCase(), (object e) => true, "ToLowerCase throws on null");
            assert.Throws(() => s.ToLower(), (object e) => true, "ToLower throws on null");
            assert.Throws(() => s.ToUpper(), (object e) => true, "ToUpper throws on null");
            assert.Throws(() => s.ToLowerInvariant(), (object e) => true, "ToLowerInvariant throws on null");
            assert.Throws(() => s.ToUpperInvariant(), (object e) => true, "ToUpperInvariant throws on null");
        }

        // #173: a lone surrogate in a literal keeps its code unit.
        [Test]
        public static void LoneSurrogateLiteralsKeepTheirCodeUnit(Assert assert)
        {
            var lone = "\uD83D";
            assert.Equal((int)lone.CharCodeAt(0), 0xD83D, "high");
            assert.Equal((int)"a\uDE00b".CharCodeAt(1), 0xDE00, "low");
            assert.Equal((int)"\uD83D\uDE00".CharCodeAt(0), 0xD83D, "pair");
            assert.Equal((int)string.FromCharCode((char)0xD83D).CharCodeAt(0), 0xD83D, "run time");
        }
    }
}
