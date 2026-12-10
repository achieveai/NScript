namespace NScript.Csc.Lib.Test
{
    using System.Collections.Generic;
    using System.IO;
    using JsCsc.Lib.Serialization;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// #173: a string literal goes through $$BstInfo$$ (NetSerializer, UTF-8 strings) with every
    /// UTF-16 code unit, including a lone surrogate.
    /// </summary>
    [TestClass]
    public class StringLiteralRoundTripTests
    {
        // Not DataRow: attribute strings are stored as UTF-8 too, so a lone surrogate would not reach the test.
        [TestMethod]
        public void StringLiteralKeepsEveryCodeUnit()
        {
            foreach (var value in new[] { "\uD83D", "a\uDE00b", "\uDE00\uD83D", "\uD83D\uDE00", "plain text", "", null })
            {
                var literal = RoundTrip(StringLiteralExpression.Create(value));

                Assert.AreEqual(value, literal.GetString(), "units: " + Units(value));
            }
        }

        [TestMethod]
        public void OnlyALoneSurrogateStoresUnits()
        {
            Assert.IsNotNull(StringLiteralExpression.Create("a\uDE00b").Units, "lone surrogate");
            Assert.IsNull(StringLiteralExpression.Create("\uD83D\uDE00").Units, "pair");
            Assert.IsNull(StringLiteralExpression.Create("plain").Units, "plain");
        }

        private static string Units(string value)
            => value == null ? "null" : string.Join(" ", System.Linq.Enumerable.Select(value, ch => ((int)ch).ToString("X4")));

        private static StringLiteralExpression RoundTrip(StringLiteralExpression literal)
        {
            var fullAst = new FullAst
            {
                Methods = new List<MethodBody>
                {
                    new MethodBody
                    {
                        Body = new ParameterBlock
                        {
                            Statements = new List<StatementSer> { new ReturnStatement { Expression = literal } }
                        }
                    }
                }
            };

            using var stream = new MemoryStream();
            Serializer.Serialize(stream, fullAst, Serializer.SerializationKind.NetSerializer);
            stream.Position = 0;
            var read = Serializer.Deserialize(stream, Serializer.SerializationKind.NetSerializer);
            return (StringLiteralExpression)((ReturnStatement)read.Methods[0].Body.Statements[0]).Expression;
        }
    }
}
