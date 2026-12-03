namespace NScript.Csc.Lib.Test
{
    using System.IO;
    using System.Linq;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// #169: <c>$"..."</c> reaches Stage 1 unlowered and must serialize. Uses the fixture mscorlib:
    /// the host corlib has <c>DefaultInterpolatedStringHandler</c>, which binds another way.
    /// </summary>
    [TestClass]
    public class InterpolatedStringTests
    {
        private static CSharpCompilation CreateCompilation(string source)
        {
            TestAssemblyLoader.LoadAssemblies();
            var mscorlib = MetadataReference.CreateFromFile(
                Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll"));
            return CSharpCompilation.Create(
                "InterpolationProbe",
                new[] { CSharpSyntaxTree.ParseText(source, path: "Probe.cs") },
                new[] { mscorlib },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        }

        private static string[] Emit(string source)
        {
            var compilation = CreateCompilation(source);
            var (resources, _) = SerializationHelper.InjectIntoCompilation(compilation);
            using var output = new MemoryStream();
            return compilation.Emit(output, manifestResources: resources)
                .Diagnostics
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Select(d => d.ToString())
                .ToArray();
        }

        [TestMethod]
        public void PlainHoles_Compile()
        {
            var errors = Emit(
                "public static class Probe { public static string Text(int n, string s) { return $\"n={n} s={s}\"; } }");

            Assert.AreEqual(0, errors.Length, string.Join(", ", errors));
        }

        [TestMethod]
        public void ConstantContext_Compiles()
        {
            var errors = Emit(
                "public static class Probe { const string A = \"a\"; const string B = $\"{A}b\"; public static string Text() { return $\"{A}{B}\" + $\"\"; } }");

            Assert.AreEqual(0, errors.Length, string.Join(", ", errors));
        }

        [DataTestMethod]
        [DataRow("{n:X2}", 1)]
        [DataRow("{n,5}", 1)]
        [DataRow("{n,5:X2} {n:X2}", 2)]
        [DataRow("{$@\"{n:X2}\"}", 1)]
        [DataRow("{n}", 0)]
        [DataRow("{(n > 0 ? 1 : 2)} {{n:X2}}", 0)]
        public void AlignmentAndFormatHoles_AreErrorsOnTheirLine(string holes, int expected)
        {
            var diagnostics = SerializationHelper.GetUnsupportedInterpolations(CreateCompilation(
                $$"""
                public static class Probe
                {
                    public static string Text(int n)
                        => $"{{holes}}";
                }
                """)).ToArray();

            Assert.AreEqual(expected, diagnostics.Length, string.Join(", ", diagnostics.Select(d => d.ToString())));
            foreach (var diagnostic in diagnostics)
            {
                Assert.AreEqual(DiagnosticSeverity.Error, diagnostic.Severity);
                StringAssert.StartsWith(diagnostic.ToString(), "Probe.cs(4,");
            }
        }

        [TestMethod]
        public void FormatHoleThatReachesTheSerializer_ThrowsWithFileAndLine()
        {
            var exception = Assert.ThrowsException<System.NotSupportedException>(() => Emit(
                """
                public static class Probe
                {
                    public static string Text(int n) => $"{n:X2}";
                }
                """));

            StringAssert.StartsWith(exception.Message, "Probe.cs(3): ");
        }
    }
}
