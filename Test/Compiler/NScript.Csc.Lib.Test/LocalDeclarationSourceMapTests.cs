namespace NScript.Csc.Lib.Test
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.Json;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using NScript.Converter;

    /// <summary>
    /// #88: <c>var x = new Foo();</c> had no source map entry, so DevTools could not stop on it.
    /// Builds a small program from C# to JS and reads the written .map.
    /// </summary>
    [TestClass]
    public class LocalDeclarationSourceMapTests
    {
        private const string Source =
            "namespace Probe\n" +
            "{\n" +
            "    public class Foo { }\n" +
            "    public static class Program\n" +
            "    {\n" +
            "        [System.Runtime.CompilerServices.EntryPoint]\n" +
            "        public static void Main()\n" +
            "        {\n" +
            "            var foo = new Foo();\n" +             // line 9
            "            Use(foo);\n" +                        // line 10
            "        }\n" +
            "        public static void Use(Foo foo) { }\n" +
            "    }\n" +
            "}\n";

        [TestMethod]
        [TestCategory("Integration")] // Compiles the fixture mscorlib once (~5 s), then one small build.
        public void VarDeclarationWithInitializer_HasSourceMapEntryOnItsLine()
        {
            _ = TestResources.MscorlibMethods;
            var dir = Path.Combine(TestResources.FixtureDirectory, "nscript-localdecl-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            var mscorlib = Path.Combine(dir, "mscorlib.dll");
            File.Copy(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll"), mscorlib);

            var program = Path.Combine(dir, "Program.cs");
            var compilation = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create(
                "probe",
                new[] { Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(Source, path: program, encoding: Encoding.UTF8) },
                new[] { Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(mscorlib) },
                new Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions(
                    Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary,
                    concurrentBuild: false));
            Assert.IsNotNull(SerializationHelper.ExpressionVisitMap(compilation, dir, "probe.dll"), "The probe must compile.");

            var outJs = Path.Combine(dir, "probe.js");
            using var builder = new Builder(
                outJs,
                1,
                Path.Combine(dir, "probe.dll"),
                new[] { mscorlib },
                Array.Empty<IConverterPlugin>(),
                (minify: false, uglify: false, optimize: false));
            Builder.ResetProcessState();
            Assert.IsTrue(builder.Execute(), "The build failed.");

            var map = File.ReadAllText(Path.ChangeExtension(outJs, ".map"));
            var lines = MappedLines(map, "Program.cs");
            Assert.IsTrue(lines.Contains(10), "Control: the call on line 10 must be mapped. Mapped: " + string.Join(" ", lines));
            Assert.IsTrue(lines.Contains(9), "var foo = new Foo(); (line 9) has no mapping. Mapped: " + string.Join(" ", lines));
        }

        /// <summary>The 1-based lines of the source ending in <paramref name="sourceSuffix"/> that have a mapping.</summary>
        private static SortedSet<int> MappedLines(string mapJson, string sourceSuffix)
        {
            using var doc = JsonDocument.Parse(mapJson);
            var sources = doc.RootElement.GetProperty("sources").EnumerateArray().Select(s => s.GetString()).ToList();
            var wanted = sources.FindIndex(s => s.EndsWith(sourceSuffix, StringComparison.Ordinal));
            Assert.IsTrue(wanted >= 0, sourceSuffix + " is not a source of the map: " + string.Join(", ", sources));

            var lines = new SortedSet<int>();
            int file = 0, line = 0;
            foreach (var segment in doc.RootElement.GetProperty("mappings").GetString().Split(';', ',').Where(s => s.Length > 0))
            {
                var fields = DecodeVlq(segment);
                if (fields.Count >= 4)
                {
                    file += fields[1];
                    line += fields[2];
                    if (file == wanted)
                    {
                        lines.Add(line + 1);
                    }
                }
            }

            return lines;
        }

        private static List<int> DecodeVlq(string segment)
        {
            const string Base64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
            var values = new List<int>();
            int value = 0, shift = 0;
            foreach (var c in segment)
            {
                var digit = Base64.IndexOf(c);
                value |= (digit & 31) << shift;
                if ((digit & 32) != 0)
                {
                    shift += 5;
                    continue;
                }

                values.Add((value & 1) != 0 ? -(value >> 1) : value >> 1);
                value = 0;
                shift = 0;
            }

            return values;
        }
    }
}
