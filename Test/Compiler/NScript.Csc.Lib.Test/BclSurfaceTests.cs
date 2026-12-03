namespace NScript.Csc.Lib.Test
{
    using System.IO;
    using System.Linq;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// #166: the BCL members that code shared with a .NET build needs exist in mscorlib, and
    /// the constants work where C# wants a constant.
    /// </summary>
    [TestClass]
    public class BclSurfaceTests
    {
        private static readonly string[] Members =
        {
            "Use(int.MaxValue);",
            "Use(int.MinValue);",
            "Use(uint.MaxValue);",
            "Use(long.MaxValue);",
            "Use(long.MinValue);",
            "Use(short.MaxValue);",
            "Use(byte.MaxValue);",
            "Use(char.MaxValue);",
            "Use(float.MaxValue);",
            "Use(double.MaxValue);",
            "Use(double.MinValue);",
            "Use(double.Epsilon);",
            "Use(double.NaN);",
            "Use(double.PositiveInfinity);",
            "Use(double.NegativeInfinity);",
            "Array.Copy(array, array, 1);",
            "Array.Copy(array, 0, array, 0, 1);",
            "Use(string.CompareOrdinal(\"a\", \"b\"));",
            "Use(new InvalidOperationException(\"m\"));",
            "Use(new ArgumentOutOfRangeException(\"m\"));",
            "Use(new IndexOutOfRangeException(\"m\"));",
            "Use(new FormatException(\"m\"));",
            "Use(new OverflowException(\"m\"));",
            "Use(new InvalidCastException(\"m\"));",
            "Use(new NullReferenceException(\"m\"));",
            "Use(new ObjectDisposedException(\"m\"));",
            "Use(new KeyNotFoundException(\"m\"));",
            "Use(new TimeoutException(\"m\"));",
            "Use(new OperationCanceledException(\"m\"));",
            "Use(new DivideByZeroException(\"m\"));",
        };

        private static string[] Errors(string source)
        {
            TestAssemblyLoader.LoadAssemblies();
            var mscorlib = MetadataReference.CreateFromFile(
                Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll"));
            var compilation = CSharpCompilation.Create(
                "BclSurfaceProbe",
                new[] { CSharpSyntaxTree.ParseText("using System; using System.Collections.Generic;\n" + source) },
                new[] { mscorlib },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            return compilation.GetDiagnostics()
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Select(d => d.Id + ": " + d.GetMessage())
                .ToArray();
        }

        private static void AssertCompiles(string source)
        {
            var errors = Errors(source);
            Assert.AreEqual(0, errors.Length, errors.Length + " errors:\n" + string.Join("\n", errors));
        }

        [TestMethod]
        public void EveryMemberExists()
        {
            Assert.AreEqual(30, Members.Length);
            AssertCompiles(
                "class P { void Use(object o) { } void M(int[] array) {\n" + string.Join("\n", Members) + "\n} }");
        }

        [TestMethod]
        public void ConstantsWorkWhereConstantsAreRequired()
            => AssertCompiles(@"
                class LimitAttribute : Attribute { public LimitAttribute(int max, double nan) { } }
                [Limit(int.MaxValue, double.NaN)]
                class P
                {
                    const long Low = long.MinValue;
                    const double High = double.PositiveInfinity;
                    int Default(int max = int.MaxValue, char c = char.MaxValue, float f = float.MaxValue) { return max; }
                    int Label(int i)
                    {
                        switch (i) { case int.MinValue: return 1; case short.MaxValue: return 2; case byte.MaxValue: return 3; default: return 0; }
                    }
                }");

        [TestMethod]
        public void ExceptionsHaveTheirNetBaseWhereItExists()
            => AssertCompiles(@"
                class P
                {
                    ArgumentException a = new ArgumentOutOfRangeException();
                    InvalidOperationException i = new ObjectDisposedException();
                }");
    }
}
