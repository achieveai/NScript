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
            JsExecutionHelper.ExecuteScript(
                "legacy:fallback guard",
                ConvertLegacy("LegacyGuardTests", method => Visit(method, ClearRejectsNull)));
        }

        /// <summary>
        /// A Stage 1 older than PR #172 left RejectsNull false on a constant pattern. Such a constant keeps
        /// that compiler's === (a box never matches it), so a boxed int 1 matches neither 1 nor E.One; an int or a string still matches.
        /// An enum box, which was a bare number then, still matches its constant in `is`, an arm, a label and a relational.
        /// </summary>
        [TestCategory("CI")]
        [TestMethod]
        public void OldDll_ConstantWithNoTypeMark_ComparesStrictly()
        {
            JsExecutionHelper.ExecuteScript(
                "legacyconst:nnnyy yyyy",
                ConvertLegacy("LegacyConstantTests", method => Visit(method, ClearTyped)));
        }

        /// <summary>
        /// A Stage 1 older than O2 dropped a catch block's `when` filter and wrote no filter statement
        /// (ThrowStatement.IsExceptionFilter reads false). Such a block still converts, with no filter.
        /// </summary>
        [TestCategory("CI")]
        [TestMethod]
        public void OldDll_CatchWithNoFilterStatement_RunsWithoutFilter()
        {
            JsExecutionHelper.ExecuteScript(
                "legacyfilter:x",
                ConvertLegacy("LegacyCatchFilterTests", method => Visit(method, DropExceptionFilter), "CatchClauseTests.cs"));
        }

        // Writes realScript.debug.dll with the methods of fileName made legacy, and converts Main of the type.
        private static string ConvertLegacy(
            string typeName,
            Func<object, int> makeLegacy,
            string fileName = "Lang9PatternExecutionTests.cs")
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

                int changed = ast.Methods
                    .Where(method => method.FileName.EndsWith(fileName, StringComparison.OrdinalIgnoreCase))
                    .Sum(makeLegacy);
                Assert.IsTrue(changed > 0, "nothing found to make legacy");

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
                .GetType("RealScript." + typeName)
                .Methods.Single(method => method.Name == "Main");

            return JsExecutionHelper.GetScript(context, entry, true);
        }

        // Clears RejectsNull on an unnamed declaration with a guard, as old DLLs read it.
        private static int ClearRejectsNull(object node)
        {
            if (node is DeclarationPattern { LocalVariableOpt: null, When: not null, RejectsNull: true } pattern)
            {
                pattern.RejectsNull = false;
                return 1;
            }

            return 0;
        }

        // Clears RejectsNull on a constant or relational pattern, as a library compiled before PR #172 reads it.
        private static int ClearTyped(object node)
        {
            if (node is ConstantPattern { RejectsNull: true } pattern)
            {
                pattern.RejectsNull = false;

                // Nor did it cast an enum constant to its enum.
                if (pattern.ConstantExpression is TypeCastExpression cast)
                {
                    pattern.ConstantExpression = cast.Expression;
                }

                return 1;
            }

            if (node is RelationalPattern { RejectsNull: true } relational)
            {
                relational.RejectsNull = false;
                if (relational.ConstantExpression is TypeCastExpression relationalCast)
                {
                    relational.ConstantExpression = relationalCast.Expression;
                }

                return 1;
            }

            return 0;
        }

        // Removes the filter statement that opens a catch block, as a Stage 1 older than O2 never wrote it.
        private static int DropExceptionFilter(object node)
        {
            if (node is ExplicitBlockSer { Statements: { Count: > 0 } statements }
                && statements[0] is ThrowStatement { IsExceptionFilter: true })
            {
                statements.RemoveAt(0);
                return 1;
            }

            return 0;
        }

        // Applies change to every node under root, once each, and counts the nodes it changed.
        private static int Visit(object root, Func<object, int> change)
        {
            var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
            var pending = new Stack<object>();
            pending.Push(root);
            int changed = 0;
            while (pending.Count > 0)
            {
                var node = pending.Pop();
                if (node == null || node is string || node.GetType().IsValueType || !seen.Add(node))
                {
                    continue;
                }

                changed += change(node);
                if (node is IEnumerable items)
                {
                    foreach (var item in items)
                    {
                        pending.Push(item);
                    }

                    continue;
                }

                foreach (var property in node.GetType().GetProperties().Where(p => p.GetIndexParameters().Length == 0))
                {
                    pending.Push(property.GetValue(node));
                }
            }

            return changed;
        }
    }
}
