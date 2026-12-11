namespace NScript.Csc.Lib.Test
{
    using System.IO;
    using System.Linq;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Mono.Cecil;
    using NScript.CLR;

    /// <summary>
    /// #198: the C# compiler writes a lone surrogate in an attribute string as bytes that are
    /// not valid UTF-8 (ED A0 BD for \uD83D), and Cecil reads them as U+FFFD.
    /// <see cref="AttributeStrings.RestoreLoneSurrogates"/> reads them again from the blob.
    /// </summary>
    [TestClass]
    public class AttributeStringsTests
    {
        // Escapes stay text here (verbatim string): the compiled source holds "\uD83D".
        private const string Source = @"
using System;

public enum Kind : short { A = 1, B = 2 }

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public sealed class TextAttribute : Attribute
{
    public TextAttribute(string text) { }
    public TextAttribute(Kind kind, string text, string[] texts, object boxed, int number, char unit) { }
    public string Field;
    public string Property { get; set; }
    public object Boxed { get; set; }
    public Kind KindProperty { get; set; }
    public Type TypeProperty { get; set; }
}

[Text(Kind.B, ""x\uDE00"", new[] { ""\uD83D"", null, ""ok"" }, ""\uDC00"", 7, '\uD800',
    TypeProperty = typeof(Kind), Field = ""f\uDBFF"", KindProperty = Kind.A, Boxed = new[] { ""\uDFFF"" }, Property = ""😀�"")]
public class Shapes { }

[Text(""plain 😀 �"")]
public class Valid { }

public class Members
{
    [Text(""\uD801"")]
    public int Field;

    [return: Text(""\uD802"")]
    public int Method([Text(""\uD803"")] int value) => value;
}
";

        [TestMethod]
        public void EveryArgumentShapeKeepsItsLoneSurrogate()
        {
            var module = Compile();
            AttributeStrings.RestoreLoneSurrogates(module);

            var shapes = module.GetType("Shapes").CustomAttributes.Single();
            var arguments = shapes.ConstructorArguments;
            Assert.AreEqual((short)2, arguments[0].Value, "enum before the strings");
            Assert.AreEqual("x\uDE00", arguments[1].Value);
            CollectionAssert.AreEqual(
                new[] { "\uD83D", null, "ok" },
                ((CustomAttributeArgument[])arguments[2].Value).Select(item => (string)item.Value).ToArray());
            Assert.AreEqual("\uDC00", ((CustomAttributeArgument)arguments[3].Value).Value, "boxed in object");
            Assert.AreEqual(7, arguments[4].Value);
            Assert.AreEqual('\uD800', arguments[5].Value);

            Assert.AreEqual("f\uDBFF", shapes.Fields.Single(named => named.Name == "Field").Argument.Value);
            Assert.AreEqual("😀�", Property(shapes, "Property"), "a pair and U+FFFD stay");
            Assert.AreEqual((short)1, Property(shapes, "KindProperty"));
            Assert.AreEqual("Kind", ((TypeReference)Property(shapes, "TypeProperty")).FullName);
            var boxed = (CustomAttributeArgument[])((CustomAttributeArgument)Property(shapes, "Boxed")).Value;
            Assert.AreEqual("\uDFFF", boxed.Single().Value, "array boxed in object");
        }

        [TestMethod]
        public void MemberAttributesKeepTheirLoneSurrogate()
        {
            var module = Compile();
            AttributeStrings.RestoreLoneSurrogates(module);

            var members = module.GetType("Members");
            var method = members.Methods.Single(m => m.Name == "Method");
            Assert.AreEqual("\uD801", Text(members.Fields.Single().CustomAttributes.Single()), "field");
            Assert.AreEqual("\uD802", Text(method.MethodReturnType.CustomAttributes.Single()), "return");
            Assert.AreEqual("\uD803", Text(method.Parameters.Single().CustomAttributes.Single()), "parameter");
        }

        [TestMethod]
        public void ValidTextReadsAsCecilReadsIt()
        {
            var module = Compile();
            AttributeStrings.RestoreLoneSurrogates(module);

            Assert.AreEqual("plain 😀 �", Text(module.GetType("Valid").CustomAttributes.Single()));
        }

        [TestMethod]
        public void DecodeKeepsOnlySurrogateSequences()
        {
            Assert.AreEqual("a\uD83Db", Decode(0x61, 0xED, 0xA0, 0xBD, 0x62), "high");
            Assert.AreEqual("\uDE00", Decode(0xED, 0xB8, 0x80), "low");
            Assert.AreEqual("😀", Decode(0xF0, 0x9F, 0x98, 0x80), "pair");
            Assert.AreEqual("😀", Decode(0xED, 0xA0, 0xBD, 0xED, 0xB8, 0x80), "two lone units make a pair");
            Assert.AreEqual("��", Decode(0xED, 0xA0), "cut short: as Encoding.UTF8");
            Assert.AreEqual("�", Decode(0xEF, 0xBF, 0xBD), "U+FFFD itself");
        }

        private static string Decode(params byte[] bytes) => AttributeStrings.Decode(bytes, 0, bytes.Length);

        private static string Text(CustomAttribute attribute) => (string)attribute.ConstructorArguments.Single().Value;

        private static object Property(CustomAttribute attribute, string name)
            => attribute.Properties.Single(named => named.Name == name).Argument.Value;

        private static ModuleDefinition Compile()
        {
            var compilation = CSharpCompilation.Create(
                "AttributeStrings",
                new[] { CSharpSyntaxTree.ParseText(Source) },
                new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var dll = new MemoryStream();
            var result = compilation.Emit(dll);
            Assert.IsTrue(result.Success, string.Join("\n", result.Diagnostics));
            dll.Position = 0;
            return ModuleDefinition.ReadModule(dll);
        }
    }
}
