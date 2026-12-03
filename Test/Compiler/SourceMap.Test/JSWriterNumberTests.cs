using System.Globalization;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NScript.JST;

namespace OwaSourceMapper.Test
{
    /// <summary>
    /// #168: a number literal is written as JavaScript reads it, whatever the culture of the
    /// machine that compiles. Each test sets the culture that gives the wrong text.
    /// </summary>
    [TestClass]
    public class JSWriterNumberTests
    {
        private CultureInfo savedCulture;

        [TestInitialize]
        public void SaveCulture() => this.savedCulture = CultureInfo.CurrentCulture;

        [TestCleanup]
        public void RestoreCulture() => CultureInfo.CurrentCulture = this.savedCulture;

        private static string Print(string culture, Expression literal)
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);
            var writer = new JSWriter(isIndented: false, isOptimized: false);
            literal.Write(writer);
            using var text = new StringWriter();
            writer.Write(text);
            return text.ToString().Trim();
        }

        [TestMethod]
        [DataRow("en-US", double.PositiveInfinity, "Infinity")]
        [DataRow("en-US", double.NegativeInfinity, "-Infinity")]
        [DataRow("en-US", double.NaN, "NaN")]
        [DataRow("de-DE", 1.5, "1.5")]
        [DataRow("en-US", double.MaxValue, "1.7976931348623157E+308")]
        [DataRow("en-US", double.Epsilon, "5E-324")]
        public void DoubleLiteral(string culture, double value, string expected)
            => Assert.AreEqual(expected, Print(culture, new DoubleLiteralExpression(null, value)));

        [TestMethod]
        [DataRow("en-US", long.MinValue, "-9.223372036854776E+18")]
        [DataRow("en-US", (long)int.MinValue, "-2147483648")]
        [DataRow("en-US", -1L, "-1")]
        [DataRow("en-US", 0L, "0")]
        [DataRow("en-US", long.MaxValue, "9223372036854775807")]
        public void NumberLiteral(string culture, long value, string expected)
            => Assert.AreEqual(expected, Print(culture, new NumberLiteralExpression(null, value)));
    }
}
