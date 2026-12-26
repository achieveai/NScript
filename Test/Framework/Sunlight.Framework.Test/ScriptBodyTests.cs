//-----------------------------------------------------------------------
// <copyright file="ScriptBodyTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Runtime.CompilerServices;
    using SunlightUnit;

    /// <summary>
    /// [Script] bodies with try/catch, 'for (var ...)', regex literals and multi-property
    /// object literals compile and run (#136).
    /// </summary>
    [TestFixture]
    public class ScriptBodyTests
    {
        [Script(@"try { return @:JSON.parse(text).v; } catch (e) { return -1; }")]
        private static extern int ParseOrDefault(string text);

        [Script(@"try { a = a + 1; } finally { a = a * 10; } return a;")]
        private static extern int TryFinally(int a);

        [Script(@"var n = 0; for (var i = 0; i < a; i = i + 1) { n = n + i; } return n;")]
        private static extern int SumBelow(int a);

        [Script(@"return /^a+$/.test(s);")]
        private static extern bool OnlyAs(string s);

        [Script(@"var o = { x: a, y: a + 1, z: a + 2 }; return o.x + o.y + o.z;")]
        private static extern int SumOfThree(int a);

        [Test]
        public static void TryCatchCatchesTheThrow(Assert assert)
        {
            assert.Equal(ParseOrDefault("{\"v\":7}"), 7, "try body result");
            assert.Equal(ParseOrDefault("not json"), -1, "catch result");
            assert.Equal(TryFinally(1), 20, "finally runs after try");
        }

        [Test]
        public static void ForVarLoops(Assert assert)
        {
            assert.Equal(SumBelow(4), 6, "0+1+2+3");
        }

        [Test]
        public static void RegexLiteralMatches(Assert assert)
        {
            assert.Equal(OnlyAs("aaa"), true, "matches");
            assert.Equal(OnlyAs("ab"), false, "does not match");
        }

        [Test]
        public static void ObjectLiteralKeepsEveryProperty(Assert assert)
        {
            assert.Equal(SumOfThree(1), 6, "1+2+3");
            assert.Equal(Join3(Make3("x", "y", "z")), "x|y|z", "#142: returned literal keeps the middle property");
            assert.Equal(QuotedKeys("v", "w"), "v|w", "#269: a quoted key is read back by its value");
        }

        [Script(@"var o = { 'a-b': x, ""c/d"": y }; return o['a-b'] + '|' + o['c/d'];")]
        private static extern string QuotedKeys(string x, string y);

        [Script(@"return 010;")]
        private static extern double LegacyOctal();

        [Test]
        public static void LegacyOctalKeepsItsValue(Assert assert)
        {
            assert.StrictEqual(LegacyOctal(), 8.0, "#262: 010 is octal 8, as the browser reads it");
        }

        // Each body below is sloppy unless the source starts it with a genuine 'use strict'.
        // A plain call's this is the global object in sloppy code and undefined in strict code.
        [Script(@"'use\040strict'; return 01000000000000000000000;")]
        private static extern double OctalPastLongAfterEscapedString();

        [Script(@"('use strict'); return typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterParenthesizedString();

        [Script(@"'use\x20strict'; return typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterEscapedString();

        [Script(@"; 'use strict'; return typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterEmptyStatement();

        [Script(@"{ 'use strict'; } return typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterBlock();

        [Script(@"'a', 'b'; 'use strict'; return typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterCommaExpression();

        [Script(@"'use strict'; return typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterDirective();

        [Script(@"'other'; 'use strict'; return typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterOrdinaryPrefix();

        [Script(@"'use\x20strict'; 'use strict'; return typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterEscapedPrefixAndDirective();

        [Script(@"return (function () { 'other'; 'use\x20strict'; 'use strict'; var x = 1; return x === 1 && typeof (function () { return this; })() === 'undefined'; })();")]
        private static extern bool StrictInsideFunctionAfterPrefixesWithUsedLocal();

        [Script(@"'use strict'; var y = 1; return y === 1 && typeof (function () { return this; })() === 'undefined';")]
        private static extern bool StrictAfterDirectiveWithVar();

        [Script(@"return (function () { 'use strict'; var x = 1; return typeof (function () { return this; })() === 'undefined'; })();")]
        private static extern bool StrictInsideFunctionWithDirective();

        [Test]
        public static void OnlyAGenuineDirectiveMakesABodyStrict(Assert assert)
        {
            assert.StrictEqual(OctalPastLongAfterEscapedString(), Math.Pow(2, 63), "#262: 01000000000000000000000 is 2^63 after an escaped 'use strict'");
            assert.StrictEqual(StrictAfterParenthesizedString(), false, "('use strict') is not a directive");
            assert.StrictEqual(StrictAfterEscapedString(), false, "'use\\x20strict' is not a directive");
            assert.StrictEqual(StrictAfterEmptyStatement(), false, "a 'use strict' after ';' is not a directive");
            assert.StrictEqual(StrictAfterBlock(), false, "a 'use strict' in a block is not a directive");
            assert.StrictEqual(StrictAfterCommaExpression(), false, "a comma-expression statement ends the directive prologue");
            assert.StrictEqual(StrictAfterDirective(), true, "a genuine 'use strict' makes the body strict");
            assert.StrictEqual(StrictAfterOrdinaryPrefix(), true, "an ordinary string before 'use strict' stays in the directive prologue");
            assert.StrictEqual(StrictAfterEscapedPrefixAndDirective(), true, "an escaped lookalike stays non-strict while the later genuine directive takes effect");
            assert.StrictEqual(StrictInsideFunctionAfterPrefixesWithUsedLocal(), true, "an inline function writes its whole prologue before a hoisted used local");
            assert.StrictEqual(StrictAfterDirectiveWithVar(), true, "a genuine 'use strict' before a var makes the body strict");
            assert.StrictEqual(StrictInsideFunctionWithDirective(), true, "a genuine 'use strict' makes its function strict");
        }

        [Script(@"(function noop() {}), 1; return 7;")]
        private static extern int CommaExpressionStartingWithFunction();

        [Test]
        public static void CommaExpressionKeepsLeadingFunctionInExpressionContext(Assert assert)
        {
            assert.StrictEqual(CommaExpressionStartingWithFunction(), 7, "a comma statement keeps a leading function in expression context");
        }

        [Script(@"return { a: x, b: y, c: z };")]
        private static extern object Make3(string x, string y, string z);

        [Script(@"return o.a + '|' + o.b + '|' + o.c;")]
        private static extern string Join3(object o);

        [Script(@"return 2.5;")]
        private static extern double Fraction();

        [Script(@"return 1e3;")]
        private static extern double Exponent();

        [Script(@"return .5;")]
        private static extern double LeadingDot();

        [Script(@"return 0x1F;")]
        private static extern double Hex();

        [Script(@"return a - -1.5E-1;")]
        private static extern double MinusNegative(double a);

        [Script(@"return a + +2.5;")]
        private static extern double PlusPositive(double a);

        [Script(@"return (42).toString() + '|' + (99999999999999999999).toString();")]
        private static extern string DigitsToString();

        // #242
        [Test]
        public static void NumberLiteralsKeepTheirValue(Assert assert)
        {
            assert.StrictEqual(Fraction(), 2.5, "2.5");
            assert.StrictEqual(Exponent(), 1000.0, "1e3");
            assert.StrictEqual(LeadingDot(), 0.5, ".5");
            assert.StrictEqual(Hex(), 31.0, "0x1F");
            assert.StrictEqual(MinusNegative(1), 1.15, "a - -1.5E-1");
            assert.StrictEqual(PlusPositive(1), 3.5, "a + +2.5");
            assert.StrictEqual(DigitsToString(), "42|100000000000000000000", "(42).toString() and a literal past long");
        }
    }
}
