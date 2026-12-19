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
        var framework = FrameworkPaths("mscorlib.dll", "SunlightUnit.dll");
        var dir = Directory.CreateTempSubdirectory("nscript-discoverer-").FullName;
        try
        {
            File.Copy(framework[1], Path.Combine(dir, "SunlightUnit.dll"));
            var testDll = Path.Combine(dir, "Probe.Test.dll");
            var compilation = CSharpCompilation.Create(
                "Probe.Test",
                new[] { CSharpSyntaxTree.ParseText(Source) },
                framework.Select(path => MetadataReference.CreateFromFile(path)),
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

    /// <summary>
    /// #256: a test DLL whose SunlightUnit.dll is not beside it can't be read. Discovery says
    /// so instead of finding no tests.
    /// </summary>
    [TestMethod]
    public void MissingSunlightUnitFailsLoudly()
    {
        const string Source = @"
using SunlightUnit;

namespace Probe
{
    [TestFixture]
    public class ProbeTests
    {
        [Test]
        public void Runs() { }
    }
}";
        var framework = FrameworkPaths("mscorlib.dll", "SunlightUnit.dll");
        var dir = Directory.CreateTempSubdirectory("nscript-discoverer-").FullName;
        try
        {
            var testDll = Path.Combine(dir, "Probe.Test.dll");
            var compilation = CSharpCompilation.Create(
                "Probe.Test",
                new[] { CSharpSyntaxTree.ParseText(Source) },
                framework.Select(path => MetadataReference.CreateFromFile(path)),
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var emit = compilation.Emit(testDll);
            Assert.IsTrue(emit.Success, string.Join("\n", emit.Diagnostics));

            var error = Assert.ThrowsException<FileNotFoundException>(() => Discoverer.GetTests(testDll));
            StringAssert.Contains(error.Message, "SunlightUnit");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>
    /// The paths of <paramref name="fileNames"/> in NScriptToolSet/lib/&lt;configuration&gt;. That folder
    /// is build output, so a fresh checkout lacks it; say what to build instead of failing in setup.
    /// </summary>
    /// <exception cref="FileNotFoundException">One or more of the assemblies is missing.</exception>
    private static string[] FrameworkPaths(params string[] fileNames)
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
        var libDir = Path.Combine(directory.FullName, "NScriptToolSet", "lib", Configuration);
        var paths = Array.ConvertAll(fileNames, fileName => Path.Combine(libDir, fileName));
        var missing = Array.FindAll(paths, path => !File.Exists(path));
        if (missing.Length > 0)
        {
            throw new FileNotFoundException(
                $"These tests need the {Configuration} framework build, which is missing: "
                + string.Join(", ", missing)
                + $". Build it from the repo root with: dotnet build NScript_Full.sln -c {Configuration}",
                missing[0]);
        }

        return paths;
    }
}
