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
                Assert.AreEqual("NSC0169", diagnostic.Id);
                Assert.AreEqual(DiagnosticSeverity.Error, diagnostic.Severity);
                StringAssert.StartsWith(diagnostic.ToString(), "Probe.cs(4,");
            }
        }

        /// <summary>PR #172: C# drops these calls with their receiver and arguments, so their holes are never read.</summary>
        [DataTestMethod]
        [DataRow("Off($\"{n:X2}\");", 0)]
        [DataRow("On($\"{n:X2}\");", 1)]
        [DataRow("Off(Text($\"{n:X2}\"));", 0)]
        [DataRow("On(Text($\"{n:X2}\"));", 1)]
        [DataRow("Off($\"{n:X2}\"); On($\"{n,4}\");", 1)]
        [DataRow("Run(() => Off($\"{n:X2}\"));", 0)]
        [DataRow("Run(() => On($\"{n:X2}\"));", 1)]
        [DataRow("Make($\"{n:X2}\").InstanceOff();", 0)]
        [DataRow("Make($\"{n:X2}\")?.InstanceOff();", 0)]
        [DataRow("Make(null)?.InstanceOff($\"{n:X2}\");", 0)]
        [DataRow("Make(null)?.Self?.InstanceOff($\"{n:X2}\");", 0)]
        [DataRow("Make($\"{n:X2}\")?.InstanceOn();", 1)]
        [DataRow("Make(null)?.InstanceOn($\"{n:X2}\");", 1)]
        [DataRow("Make(null).ExtensionOff($\"{n:X2}\");", 0)]
        [DataRow("Make(null).ExtensionOn($\"{n:X2}\");", 1)]
        [DataRow("NotImplemented($\"{n:X2}\");", 0)]
        [DataRow("for (; n < 3; Off($\"{n:X2}\"), n++) { }", 0)]
        [DataRow("Off(null, $\"{n:X2}\");", 1)]
        public void HolesInOmittedCalls_AreNotErrors(string statement, int expected)
        {
            var source = $$"""
                #define KEPT
                using System;
                using System.Diagnostics;
                public partial class Probe
                {
                    public void Body(int n)
                    {
                        {{statement}}
                    }

                    public Probe Self => this;
                    public static Probe Make(string s) => null;
                    public static string Text(string s) => s;
                    public static void Run(Action a) { }
                    [Conditional("DROPPED")] public static void Off(string s) { }
                    [Conditional("KEPT")] public static void On(string s) { }
                    [Conditional("DROPPED")] public void InstanceOff(string s = null) { }
                    [Conditional("KEPT")] public void InstanceOn(string s = null) { }
                    partial void NotImplemented(string s);
                }

                public static class Extensions
                {
                    [Conditional("DROPPED")] public static void ExtensionOff(this Probe p, string s) { }
                    [Conditional("KEPT")] public static void ExtensionOn(this Probe p, string s) { }
                }
                """;

            var diagnostics = SerializationHelper.GetUnsupportedInterpolations(CreateCompilation(source))
                .Select(d => d.ToString())
                .ToArray();

            Assert.AreEqual(expected, diagnostics.Length, string.Join(", ", diagnostics));
            foreach (var diagnostic in diagnostics)
            {
                StringAssert.StartsWith(diagnostic, "Probe.cs(8,");
                StringAssert.Contains(diagnostic, "NSC0169");
            }

            if (expected == 0)
            {
                // The serializer throws on any hole that it reads.
                var errors = Emit(source);
                Assert.AreEqual(0, errors.Length, string.Join(", ", errors));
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
