namespace NScript.Csc.Lib.Test
{
    using System.IO;
    using System.Linq;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// The serializer cannot write positional and list patterns and threw, which ended the compiler
    /// process with a stack trace. They are errors with file and line; property patterns compile.
    /// </summary>
    [TestClass]
    public class UnsupportedPatternTests
    {
        [DataTestMethod]
        [DataRow("bool b = p is { N: 1 };", 0)]
        [DataRow("bool b = o is { };", 0)]
        [DataRow("bool b = o is not { };", 0)]
        [DataRow("bool b = o is Probe { N: 1 } q;", 0)]
        [DataRow("bool b = p is { Self: { N: 1 } };", 0)]
        [DataRow("bool b = p is { Self.Self.N: 1 };", 0)]
        [DataRow("bool b = p is { Self: (1, 2) };", 1)]
        [DataRow("bool b = p is Probe(1, 2);", 1)]
        [DataRow("bool b = p is (1, 2);", 1)]
        [DataRow("bool b = p is var (x, y);", 1)]
        [DataRow("bool b = a is [1, ..];", 1)]
        [DataRow("switch (o) { case Probe { N: 1 }: break; case string s: break; }", 0)]
        [DataRow("int r = (n, n) switch { (1, 2) => 1, _ => 0 };", 1)]
        [DataRow("int r = p switch { { N: 1 } when n is [1] => 1, _ => 0 };", 1)]
        [DataRow("bool b = 5is { };", 0)]
        [DataRow("On(p is { N: 1 });", 0)]
        [DataRow("On(p is { N: 1 } && a is [1]);", 1)]
        [DataRow("Off(p is { N: 1 });", 0)]
        [DataRow("var (x, y) = p; (x, y) = (y, x);", 0)]
        [DataRow("bool b = n is > 1 and < 5 or 7 && o is not string && (o is (Probe)) && o is string or Probe;", 0)]
        [DataRow("bool b = o is var _ || n is > 0 or _;", 0)]
        [DataRow("if (p is { N: 1 }", 0, false)]
        [DataRow("switch (n) { case 1 when n > 0: break; case (> 3): break; case var z: break; }", 0)]
        public void PositionalAndListPatterns_AreErrorsOnTheirLine(string statement, int expected, bool parses = true)
        {
            TestAssemblyLoader.LoadAssemblies();
            var source = $$"""
                using System.Diagnostics;
                public class Probe
                {
                    public int N;
                    public Probe Self => this;
                    public void Body(Probe p, object o, int[] a, int n)
                    {
                        {{statement}}
                    }

                    public void Deconstruct(out int x, out int y) { x = 1; y = 2; }
                    [Conditional("DROPPED")] public static void Off(bool b) { }
                    public static void On(bool b) { }
                }
                """;
            var compilation = CSharpCompilation.Create(
                "PatternProbe",
                new[] { CSharpSyntaxTree.ParseText(source, path: "Probe.cs") },
                new[] { MetadataReference.CreateFromFile(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll")) },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

            var diagnostics = SerializationHelper.GetUnsupportedSyntax(compilation).ToArray();

            Assert.AreEqual(expected, diagnostics.Length, string.Join(", ", diagnostics.Select(d => d.ToString())));
            foreach (var diagnostic in diagnostics)
            {
                Assert.AreEqual("NSC0170", diagnostic.Id);
                Assert.AreEqual(DiagnosticSeverity.Error, diagnostic.Severity);
                StringAssert.StartsWith(diagnostic.ToString(), "Probe.cs(8,");
            }

            if (expected == 0 && parses)
            {
                // The serializer throws on any such pattern that it reads.
                var (resources, _) = SerializationHelper.InjectIntoCompilation(compilation);
                using var output = new MemoryStream();
                var errors = compilation.Emit(output, manifestResources: resources)
                    .Diagnostics
                    .Where(d => d.Severity == DiagnosticSeverity.Error)
                    .Select(d => d.ToString());
                Assert.AreEqual(string.Empty, string.Join(", ", errors));
            }
        }
    }
}
