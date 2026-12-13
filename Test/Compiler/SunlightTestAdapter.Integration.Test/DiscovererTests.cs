// -----------------------------------------------------------------------
// <copyright file="DiscovererTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace SunlightTestAdapter.Integration.Test;

using System;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Discovery reads a test DLL compiled against NScript's mscorlib.
/// </summary>
[TestClass]
public class DiscovererTests
{
    /// <summary>
    /// #239: NScript's mscorlib is not beside the test DLL, so its reference resolves to the
    /// runtime's mscorlib, which has no [ImportedType] or [JsonType]. Discovery still finds the tests.
    /// </summary>
    [TestMethod]
    public void FindsTestsInAnAssemblyWithNScriptOnlyAttributes()
    {
        const string Source = @"
using System.Runtime.CompilerServices;
using SunlightUnit;

[ImportedType, IgnoreNamespace, ScriptName(""KeyboardEvent"")]
public class DomKeyEvent { }

[JsonType]
public class DomEventInit { }

namespace Probe
{
    [TestFixture]
    public class ProbeTests
    {
        [Test]
        public void Runs() { }
    }
}";
        var lib = FrameworkLibDirectory();
        var dir = Directory.CreateTempSubdirectory("nscript-discoverer-").FullName;
        try
        {
            File.Copy(Path.Combine(lib, "SunlightUnit.dll"), Path.Combine(dir, "SunlightUnit.dll"));
            var testDll = Path.Combine(dir, "Probe.Test.dll");
            var compilation = CSharpCompilation.Create(
                "Probe.Test",
                new[] { CSharpSyntaxTree.ParseText(Source) },
                new[]
                {
                    MetadataReference.CreateFromFile(Path.Combine(lib, "mscorlib.dll")),
                    MetadataReference.CreateFromFile(Path.Combine(lib, "SunlightUnit.dll")),
                },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var emit = compilation.Emit(testDll);
            Assert.IsTrue(emit.Success, string.Join("\n", emit.Diagnostics));

            var tests = Discoverer.GetTests(testDll);

            CollectionAssert.AreEqual(
                new[] { "Probe.ProbeTests.Runs" },
                tests.Select(t => t.FullyQualifiedName).ToArray());
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>The NScript framework DLLs this repository builds.</summary>
    private static string FrameworkLibDirectory()
    {
        var directory = new DirectoryInfo(Path.GetDirectoryName(typeof(DiscovererTests).Assembly.Location)!);
        while (!Directory.Exists(Path.Combine(directory.FullName, "NScriptToolSet")))
        {
            directory = directory.Parent
                ?? throw new InvalidOperationException("No NScriptToolSet folder above the test assembly.");
        }

#if DEBUG
        const string Configuration = "Debug";
#else
        const string Configuration = "Release";
#endif
        return Path.Combine(directory.FullName, "NScriptToolSet", "lib", Configuration);
    }
}
