//-----------------------------------------------------------------------
// <copyright file="ScriptBodyLiteralTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.JSParser.Test
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// [Script] bodies are parsed into JST and written back out. A body that holds only a
    /// comment must parse, and a string literal must keep its value: the parser decodes its
    /// escapes once, the writer encodes them once.
    /// </summary>
    [TestClass]
    public class ScriptBodyLiteralTests
    {
        [DataTestMethod]
        [DataRow("/* only a comment */")]
        [DataRow("// only a comment")]
        [DataRow("  \r\n  ")]
        public void Parse_BodyWithNoStatements_WritesNothing(string body)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, string.Empty);
        }

        [TestMethod]
        public void Parse_CommentsBetweenStatements_AreDropped()
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(
                "b = a; /* block */ a = b; // line",
                "b = a;\r\na = b;",
                "b", "a");
        }

        [TestMethod]
        public void Parse_CommentInsideExpression_IsDropped()
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(
                "/* lead */ b = a /* mid */ + a;\r\n// tail",
                "b = a + a;",
                "b", "a");
        }

        [TestMethod]
        public void Parse_SyntaxError_StillThrows()
        {
            Assert.ThrowsException<System.ApplicationException>(
                () => JSParserAndGeneratorHelper.ParseAndGenerateTest("b = = ;", string.Empty, "b"));
        }

        [DataTestMethod]
        [DataRow(@"b = '\n';", @"b = ""\n"";")]
        [DataRow(@"b = 'a\r\nb';", @"b = ""a\r\nb"";")]
        [DataRow(@"b = '\\';", @"b = ""\\"";")]
        [DataRow(@"b = 'it\'s';", @"b = ""it's"";")]
        [DataRow(@"b = ""say \""hi\"""";", @"b = ""say \""hi\"""";")]
        [DataRow(@"b = '\" + "u0041" + @"\x42\C';", @"b = ""ABC"";")]
        [DataRow(@"b = 'plain';", @"b = ""plain"";")]
        public void Parse_StringLiteralEscapes_AreEncodedOnce(string body, string expected)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected, "b");
        }

        // #242: a number literal other than a decimal integer is written as its source text.
        [DataTestMethod]
        [DataRow("b = 42;")]
        [DataRow("b = 2.5;")]
        [DataRow("b = 1e3;")]
        [DataRow("b = 1.5E-3;")]
        [DataRow("b = .5;")]
        [DataRow("b = 2.;")]
        [DataRow("b = 0x1F;")]
        [DataRow("b = 9223372036854775807;")]
        [DataRow("b = 9223372036854775808;")]
        [DataRow("b = 99999999999999999999;")]
        [DataRow("b = a - -2.5;")]
        [DataRow("b = 0;")]
        public void Parse_NumberLiteral_IsWrittenUnchanged(string body)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, body, "b", "a");
        }

        // #262: a legacy octal becomes the value sloppy-mode JS reads, so strict code still
        // parses it. With an 8 or a 9 it is decimal.
        [DataTestMethod]
        [DataRow("b = 010;", "b = 8;")]
        [DataRow("b = 00;", "b = 0;")]
        [DataRow("b = 0777;", "b = 511;")]
        [DataRow("b = 08;", "b = 8;")]
        [DataRow("b = 019;", "b = 19;")]
        [DataRow("b = (08).toString();", "b = (8).toString();")]
        [DataRow("b = (010).toString();", "b = (8).toString();")]
        public void Parse_LegacyOctal_IsWrittenAsItsValue(string body, string expected)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected, "b", "a");
        }

        // A string that is not in a directive prologue stays a plain statement: the writer
        // drops parens, an empty statement and a singleton block, so it writes the string in
        // parentheses. A legacy octal is its value either way.
        [DataTestMethod]
        [DataRow(@"('use strict'); return 010;")]
        [DataRow(@"; ""use strict""; return 010;")]
        [DataRow(@"{ ""use strict""; } return 010;")]
        [DataRow(@"return 1; 'use strict'; return 010;")]
        public void Parse_DirectiveLikeString_StaysAPlainStatement(string body)
        {
            string expected = body.StartsWith("return 1;")
                ? "return 1;\r\n(\"use strict\");\r\nreturn 8;"
                : "(\"use strict\");\r\nreturn 8;";
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected);
        }

        [TestMethod]
        public void Parse_CommaExpression_EndsDirectivePrologue()
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(
                @"'a', 'b'; 'use strict'; return 1;",
                "\"a\", \"b\";\r\n(\"use strict\");\r\nreturn 1;");
        }

        [TestMethod]
        public void Parse_CommaExpressionWithLeadingFunction_PreservesExpressionContext()
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(
                @"(function noop() {}), 1; return 7;",
                "(function noop() { }, 1);\r\nreturn 7;");
        }

        // An escaped lookalike belongs to the prologue but is not a Use Strict Directive.
        // Keep it bare and escaped: parentheses would end the prologue, while decoding it to
        // "use strict" would activate strict mode.
        [DataTestMethod]
        [DataRow(@"'use\x20strict'; return 010;")]
        [DataRow(@"'use\040strict'; return 010;")]
        public void Parse_EscapedStrictLookalike_StaysANonStrictDirective(string body)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, "\"use\\x20strict\";\r\nreturn 8;");
        }

        // Every leading bare string belongs to the directive prologue. Only the exact,
        // unescaped 'use strict' spelling is a Use Strict Directive.
        [DataTestMethod]
        [DataRow(@"'use strict'; return 1;", "\"use strict\";\r\nreturn 1;")]
        [DataRow(@"""use strict""; 'other'; return 1;", "\"use strict\";\r\n\"other\";\r\nreturn 1;")]
        [DataRow(@"'other'; 'use strict'; return 1;", "\"other\";\r\n\"use strict\";\r\nreturn 1;")]
        [DataRow(@"'use\x20strict'; 'use strict'; return 1;", "\"use\\x20strict\";\r\n\"use strict\";\r\nreturn 1;")]
        [DataRow(@"return function () { 'other'; 'use\x20strict'; 'use strict'; var x = 1; return x; };", "return function() {\r\n  \"other\";\r\n  \"use\\x20strict\";\r\n  \"use strict\";\r\n  var x;\r\n  x = 1;\r\n  return x;\r\n};")]
        [DataRow(@"return function () { 'use strict'; ('use strict'); return 1; };", "return function() {\r\n  \"use strict\";\r\n  (\"use strict\");\r\n  return 1;\r\n};")]
        public void Parse_DirectivePrologue_IsPreserved(string body, string expected)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected);
        }

        // Past a long, a legacy octal is written as its exact decimal value (2^63 here).
        [DataTestMethod]
        [DataRow(@"return 01000000000000000000000;", "return 9223372036854775808;")]
        [DataRow(@"return 0777777777777777777777;", "return 9223372036854775807;")]
        [DataRow(@"return 09223372036854775808;", "return 9223372036854775808;")]
        public void Parse_LegacyOctalPastLong_IsItsExactValue(string body, string expected)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected);
        }

        // #269: a quoted object key is the string's value, not its source text.
        [DataTestMethod]
        [DataRow("b = { 'text/plain': a };", "b = {\r\n  \"text/plain\": a\r\n};")]
        [DataRow("b = { \"x-y\": a };", "b = {\r\n  \"x-y\": a\r\n};")]
        [DataRow("b = { 'it\\'s': a };", "b = {\r\n  \"it's\": a\r\n};")]
        [DataRow("b = { '\\u0022': a };", "b = {\r\n  \"\\\"\": a\r\n};")]
        public void Parse_QuotedObjectKey_DropsTheQuotes(string body, string expected)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected, "b", "a");
        }

        // \0 alone is NUL, and an 8 or 9 after it is a plain digit. The writer emits NUL raw.
        [DataTestMethod]
        [DataRow(@"b = '\0';", "b = \"\0\";")]
        [DataRow(@"b = '\08';", "b = \"\08\";")]
        public void Parse_NulEscape_IsDecoded(string body, string expected)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected, "b");
        }

        // A legacy octal escape is its code: '\01' is U+0001, not NUL then '1'. So it no
        // longer collides with '\x001' (NUL then '1'), and both properties survive.
        [TestMethod]
        public void Parse_OctalEscapeKeys_StayDistinct()
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(
                @"b = { '\01': 1, '\x001': 2 };",
                "b = {\r\n  \"\u0001\": 1,\r\n  \"\u00001\": 2\r\n};",
                "b");
        }

        [TestMethod]
        public void Parse_NumberLiteralInReturn_IsWrittenUnchanged()
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest("return .5;", "return .5;");
        }

        // A digit-only number before a member dot needs parens: 42.toString() does not parse.
        // A number with a dot, exponent or hex prefix is fine without them.
        [DataTestMethod]
        [DataRow("b = (42).toString();", "b = (42).toString();")]
        [DataRow("b = (99999999999999999999).toString();", "b = (99999999999999999999).toString();")]
        [DataRow("b = (2.5).toString();", "b = 2.5.toString();")]
        [DataRow("b = (1e3).toString();", "b = 1e3.toString();")]
        [DataRow("b = (0x1F).toString();", "b = 0x1F.toString();")]
        [DataRow("b = (42)['x-y'];", "b = 42[\"x-y\"];")]
        public void Write_NumberBeforeMemberDot_IsParenthesized(string body, string expected)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected, "b", "a");
        }

        // #272: compact output drops spaces, so digits + dot + toString need grouping to be valid JS.
        [TestMethod]
        public void Write_OversizedNumberBeforeMemberDot_IsParenthesizedInCompactMode()
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(
                "b = (99999999999999999999).toString();",
                "b=(99999999999999999999).toString();",
                true,
                "b");
        }

        // Minified output must keep a unary + or - apart from a + or - before it:
        // a++a reads as (a++)a. A postfix ++ before a binary + already reads right.
        [DataTestMethod]
        [DataRow("b = a + +a;", "b=a+ +a;")]
        [DataRow("b = a + +2.5;", "b=a+ +2.5;")]
        [DataRow("b = a + ++a;", "b=a+ ++a;")]
        [DataRow("b = a - -2.5;", "b=a- -2.5;")]
        [DataRow("b = a - -a;", "b=a- -a;")]
        [DataRow("b = a - --a;", "b=a- --a;")]
        [DataRow("b = a++ + a;", "b=a+++a;")]
        [DataRow("b = a + a;", "b=a+a;")]
        [DataRow("b = +a;", "b=+a;")]
        public void Write_Optimized_UnaryAfterSameSign_KeepsASpace(string body, string expected)
        {
            JSParserAndGeneratorHelper.ParseAndGenerateTest(body, expected, true, "b", "a");
        }
    }
}
