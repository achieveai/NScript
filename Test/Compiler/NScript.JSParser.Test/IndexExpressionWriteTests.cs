namespace NScript.JSParser.Test
{
    using System.IO;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using NScript.JST;

    /// <summary>
    /// An IndexExpression with a string-literal key is written as dot access only when the
    /// whole key is a JS identifier; anything else stays a bracket index (#197).
    /// </summary>
    [TestClass]
    public class IndexExpressionWriteTests
    {
        [DataTestMethod]
        [DataRow("1", "a[\"1\"]")]
        [DataRow("1a", "a[\"1a\"]")]
        [DataRow("", "a[\"\"]")]
        [DataRow("-a", "a[\"-a\"]")]
        [DataRow("a-b", "a[\"a-b\"]")]
        [DataRow("a1", "a.a1")]
        [DataRow("_", "a._")]
        [DataRow("$0", "a.$0")]
        [DataRow("Z_$9", "a.Z_$9")]
        public void StringKey_UsesDotOnlyForIdentifiers(string key, string expected)
        {
            Assert.AreEqual(expected, WriteIndex(key));
        }

        [TestMethod]
        public void LoneSurrogateKey_StaysAnEscapedBracketIndex()
        {
            // Built at run time: a lone surrogate in an attribute argument becomes U+FFFD.
            Assert.AreEqual("a[\"\\uD83D\"]", WriteIndex(((char)0xD83D).ToString()));
        }

        private static string WriteIndex(string key)
        {
            IdentifierScope scope = new IdentifierScope(
                new IdentifierScope(true),
                new[] { "a" },
                true);

            IndexExpression index = new IndexExpression(
                null,
                scope,
                new IdentifierExpression(scope.ParameterIdentifiers[0], scope),
                new StringLiteralExpression(scope, key));

            JSWriter writer = new JSWriter(true, false);
            writer.Write(index);
            StringWriter text = new StringWriter();
            writer.Write(text);

            return text.ToString().Trim();
        }
    }
}
