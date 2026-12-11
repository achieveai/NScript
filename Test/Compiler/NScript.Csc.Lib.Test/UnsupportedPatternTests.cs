namespace NScript.Csc.Lib.Test
{
    using System.IO;
    using System.Linq;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// The serializer cannot write positional patterns, nor list patterns it cannot read, and threw,
    /// which ended the compiler process with a stack trace. They are errors with file and line;
    /// property patterns and list patterns on arrays, strings and int-indexed lists compile.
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
        [DataRow("bool b = a is [1, ..];", 0)]
        [DataRow("bool b = a is [1, .., > 2] or [];", 0)]
        [DataRow("bool b = a is [_, .. var rest, _] && rest.Length > 0;", 0)]
        [DataRow("bool b = a is [.. [1, 2], 3];", 0)]
        [DataRow("bool b = ps is [{ N: 1 }, .. var more];", 0)]
        [DataRow("bool b = str is ['a', .. var tail];", 0)]
        [DataRow("bool b = l is [1, .., var last] && last > 0;", 0)]
        [DataRow("bool b = na is [1, ..];", 0)]
        [DataRow("bool b = na is [1, .. var tail];", 1)]
        [DataRow("bool b = na is [1, .. _];", 0)]
        [DataRow("bool b = ix is [1, ..];", 1)]
        [DataRow("bool b = p is { Self: (1, 2) } && a is [1];", 1)]
        [DataRow("switch (o) { case Probe { N: 1 }: break; case string s: break; }", 0)]
        [DataRow("int r = (n, n) switch { (1, 2) => 1, _ => 0 };", 1)]
        [DataRow("int r = p switch { { N: 1 } when a is [1] => 1, _ => 0 };", 0)]
        [DataRow("int r = p switch { { N: 1 } when ix is [1] => 1, _ => 0 };", 1)]
        [DataRow("bool b = 5is { };", 0)]
        [DataRow("On(p is { N: 1 });", 0)]
        [DataRow("On(p is { N: 1 } && ix is [1]);", 1)]
        [DataRow("Off(p is { N: 1 });", 0)]
        [DataRow("Off(p is (1, 2));", 0)]
        [DataRow("Unwritten(p is (1, 2));", 0)]
        [DataRow("var (x, y) = p; (x, y) = (y, x);", 0)]
        [DataRow("bool b = n is > 1 and < 5 or 7 && o is not string && (o is (Probe)) && o is string or Probe;", 0)]
        [DataRow("bool b = o is var _ || n is > 0 or _;", 0)]
        [DataRow("if (p is { N: 1 }", 0, false)]
        [DataRow("switch (n) { case 1 when n > 0: break; case (> 3): break; case var z: break; }", 0)]
        public void UnsupportedPatterns_AreErrorsOnTheirLine(string statement, int expected, bool parses = true)
        {
            var compilation = UnsupportedPatternTests.Compile(statement);
            var diagnostics = SerializationHelper.GetUnsupportedSyntax(compilation).ToArray();

            Assert.AreEqual(expected, diagnostics.Length, string.Join(", ", diagnostics.Select(d => d.ToString())));
            foreach (var diagnostic in diagnostics)
            {
                Assert.AreEqual("NSC0170", diagnostic.Id);
                Assert.AreEqual(DiagnosticSeverity.Error, diagnostic.Severity);
                StringAssert.StartsWith(diagnostic.ToString(), "Probe.cs(10,");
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

        /// <summary>Each kind of NSC0170 says what to write instead (#179).</summary>
        [DataTestMethod]
        [DataRow("bool b = p is (1, 2);", "'when' clause")]
        [DataRow("int r = (n, n) switch { (1, 2) => 1, _ => 0 };", "'when' clause")]
        [DataRow("bool b = ix is [1, ..];", "list pattern reads an array")]
        public void UnsupportedPatterns_SayWhatToWriteInstead(string statement, string advice)
        {
            var diagnostic = SerializationHelper.GetUnsupportedSyntax(UnsupportedPatternTests.Compile(statement)).Single();

            StringAssert.Contains(diagnostic.GetMessage(), advice);
        }

        private static CSharpCompilation Compile(string statement)
        {
            TestAssemblyLoader.LoadAssemblies();
            var source = $$"""
                using System;
                using System.Collections.Generic;
                using System.Diagnostics;
                public partial class Probe
                {
                    public int N;
                    public Probe Self => this;
                    public void Body(Probe p, object o, int[] a, int n, string str, List<int> l, NativeArray<int> na, ByIndex ix, Probe[] ps)
                    {
                        {{statement}}
                    }

                    public void Deconstruct(out int x, out int y) { x = 1; y = 2; }
                    [Conditional("DROPPED")] public static void Off(bool b) { }
                    partial void Unwritten(bool b);
                    public static void On(bool b) { }
                }

                public class ByIndex
                {
                    public int Length => 0;
                    public int this[Index i] => 0;
                }
                """;
            return CSharpCompilation.Create(
                "PatternProbe",
                new[] { CSharpSyntaxTree.ParseText(source, path: "Probe.cs") },
                new[] { MetadataReference.CreateFromFile(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll")) },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        }
    }
}
