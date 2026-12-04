//-----------------------------------------------------------------------
// <copyright file="ConverterKnownReferencesTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.Test
{
    using System;
    using System.IO;
    using System.Linq;
    using FluentAssertions;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using NScript.CLR;
    
    /// <summary>
    /// PR #172: a compiler with an mscorlib of an older version says what is missing.
    /// </summary>
    [TestClass]
    public class ConverterKnownReferencesTests
    {
        /// <summary>The mscorlib of the toolset this repository builds.</summary>
        private static string MsCorlibPath()
        {
            var directory = new DirectoryInfo(Path.GetDirectoryName(typeof(ConverterKnownReferencesTests).Assembly.Location));
            while (!Directory.Exists(Path.Combine(directory.FullName, "NScriptToolSet")))
            {
                directory = directory.Parent;
            }

#if DEBUG
            const string Configuration = "Debug";
#else
            const string Configuration = "Release";
#endif
            return Path.Combine(directory.FullName, "NScriptToolSet", "lib", Configuration, "mscorlib.dll");
        }

        [TestMethod]
        public void MissingMember_NamesTheMemberAndThePackages()
        {
            using var context = new ClrContext();
            context.LoadAssembly(MsCorlibPath());
            context.TryGetModuleDefinition("mscorlib", out var mscorlib).Should().BeTrue();

            // The members a new compiler names and an mscorlib before PR #172 does not have.
            var exception = mscorlib.GetType("System.Exception");
            exception.Methods.Remove(exception.Methods.Single(method => method.Name == "InitializeSubclass"));
            var type = mscorlib.GetType("System.Type");
            type.Methods.Remove(type.Methods.Single(method => method.Name == "KeyOf"));
            var references = new ConverterKnownReferences(context);

            Action initializeSubclass = () => _ = references.ExceptionInitializeSubclassMethod;
            initializeSubclass.Should().Throw<InvalidOperationException>().WithMessage(
                "*mscorlib.dll has no System.Exception::InitializeSubclass, which this compiler needs."
                + " Install matching Cs2Jsc and framework packages (the same version).");
            Action keyOf = () => _ = references.KeyOfMethod;
            keyOf.Should().Throw<InvalidOperationException>().WithMessage("*has no System.Type::KeyOf, *");
            references.GetDefaultMethod.Should().NotBeNull("a member mscorlib has resolves as before");
        }

        [TestMethod]
        public void MissingType_NamesTheType()
        {
            using var context = new ClrContext();
            context.LoadAssembly(MsCorlibPath());
            context.TryGetModuleDefinition("mscorlib", out var mscorlib).Should().BeTrue();
            mscorlib.Types.Remove(mscorlib.GetType("System.Collections.Generic.IAsyncEnumerable`1"));
            var references = new ConverterKnownReferences(context);

            Action lookup = () => _ = references.IAsyncEnumerable;
            lookup.Should().Throw<InvalidOperationException>().WithMessage(
                "*has no System.Collections.Generic.IAsyncEnumerable`1, which this compiler needs.*matching Cs2Jsc*");
        }
    }
}
