namespace NScript.Converter.Test.JsExecutionTests
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using JsCsc.Lib.Serialization;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Mono.Cecil;
    using NScript.CLR;
    using NScript.Csc.Lib.Test;

    /// <summary>
    /// Runs ASTs in the shape an older Stage 1 wrote, which this converter must still read.
    /// </summary>
    [TestClass]
    public class LegacyPatternTests
    {
        /// <summary>
        /// An old Stage 1 wrote `object _ when g` as a declaration with no variable, a guard, and
        /// RejectsNull false (the field did not exist). Null must still fall through to the next arm.
        /// </summary>
        [TestCategory("CI")]
        [TestMethod]
        public void OldDll_ObjectDiscardWithGuard_LetsNullFallThrough()
        {
            TestAssemblyLoader.LoadAssemblies();
            string fixtures = TestResources.FixtureDirectory;
            string folder = Path.Combine(fixtures, "legacy-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            File.Copy(Path.Combine(fixtures, "mscorlib.dll"), Path.Combine(folder, "mscorlib.dll"));

            using (var module = ModuleDefinition.ReadModule(
                Path.Combine(fixtures, "realScript.debug.dll"),
                new ReaderParameters { InMemory = true }))
            {
                var resource = (EmbeddedResource)module.Resources.Single(res => res.Name == "$$BstInfo$$");
                FullAst ast;
                using (var stream = resource.GetResourceStream())
                {
                    ast = Serializer.Deserialize(stream);
                }

                int cleared = ast.Methods
                    .Where(method => method.FileName.EndsWith("Lang9PatternExecutionTests.cs", StringComparison.OrdinalIgnoreCase))
                    .Sum(method => ClearRejectsNull(method, new HashSet<object>(ReferenceEqualityComparer.Instance)));
                Assert.IsTrue(cleared > 0, "no unnamed guarded declaration found to make legacy");

                var output = new MemoryStream();
                Serializer.Serialize(output, ast);
                module.Resources.Remove(resource);
                module.Resources.Add(new EmbeddedResource(resource.Name, resource.Attributes, output.ToArray()));
                module.Write(Path.Combine(folder, "realScript.debug.dll"));
            }

            var context = new ClrContext();
            context.LoadAssembly(Path.Combine(folder, "mscorlib.dll"));
            context.LoadAssembly(Path.Combine(folder, "realScript.debug.dll"));
            var entry = context.Modules
                .Single(module => module.Assembly.Name.Name == "realScript.debug")
                .GetType("RealScript.LegacyGuardTests")
                .Methods.Single(method => method.Name == "Main");

            JsExecutionHelper.ExecuteScript(
                "legacy:fallback guard",
                JsExecutionHelper.GetScript(context, entry, true));
        }

        // Clears RejectsNull on every unnamed declaration with a guard, as old DLLs read it.
        private static int ClearRejectsNull(object node, HashSet<object> seen)
        {
            if (node == null || node is string || node.GetType().IsValueType || !seen.Add(node))
            {
                return 0;
            }

            int cleared = 0;
            if (node is DeclarationPattern { LocalVariableOpt: null, When: not null, RejectsNull: true } pattern)
            {
                pattern.RejectsNull = false;
                cleared++;
            }

            if (node is IEnumerable items)
            {
                foreach (var item in items)
                {
                    cleared += ClearRejectsNull(item, seen);
                }

                return cleared;
            }

            foreach (var property in node.GetType().GetProperties().Where(p => p.GetIndexParameters().Length == 0))
            {
                cleared += ClearRejectsNull(property.GetValue(node), seen);
            }

            return cleared;
        }
    }
}
