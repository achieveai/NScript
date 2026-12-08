//-----------------------------------------------------------------------
// <copyright file="JsExecutionHelper.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.Test.JsExecutionTests
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    // using NScript.CLR.Test;
    using NScript.CLR;
    using NScript.Csc.Lib.Test;
    using NScript.Converter.ExpressionsConverter;
    using NScript.Converter.TypeSystemConverter;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Mono.Cecil;
    using Microsoft.ClearScript.JavaScript;
    using System.Threading.Tasks;
    using NScript.JST;

    /// <summary>
    /// Definition for JsExecutionHelper
    /// </summary>
    public static class JsExecutionHelper
    {
        /// <summary>
        /// Gets the script.
        /// </summary>
        /// <param name="isDebug">if set to <c>true</c> [is debug].</param>
        /// <param name="classNames">The class names.</param>
        /// <returns>Script for given classes.</returns>
        public static string GetScript(
            bool isDebug,
            bool isMcs,
            Tuple<string, string> entryPoint,
            bool minify = true,
            bool instanceAsStatic = false)
            => JsExecutionHelper.GetScript(
                isMcs ? TestAssemblyLoader.McsContext : TestAssemblyLoader.Context,
                TestAssemblyLoader.GetMethodDefinition(entryPoint.Item1, entryPoint.Item2, isDebug, isMcs),
                isDebug,
                minify,
                instanceAsStatic);

        /// <summary>
        /// Gets the script that runs an entry point of an assembly loaded in the given context;
        /// with <paramref name="livePatchHook"/>, as a live patch bundle emits it (late-bound delegates).
        /// </summary>
        public static string GetScript(
            ClrContext clrContext,
            MethodDefinition methodDefinition,
            bool isDebug,
            bool minify = true,
            bool instanceAsStatic = false,
            bool livePatchHook = false)
        {
            RuntimeScopeManager runtimeScopeManager = new RuntimeScopeManager(
                new ConverterContext(clrContext) { LivePatchHook = livePatchHook },
                instanceAsStatic);

            // The full Builder pipeline scans the entry-point module for
            // [ModuleInitializer] methods and emits their invocations before
            // the entry point. Mirror that here so execution-style tests that
            // depend on initializer side effects (Lang9FeatureExecutionTests)
            // observe the same pre-Main ordering.
            List<MethodDefinition> moduleInitializers = CollectModuleInitializers(
                runtimeScopeManager.Context,
                methodDefinition.Module);

            List<MethodDefinition> methodsToConvert = new List<MethodDefinition> { methodDefinition };
            methodsToConvert.AddRange(moduleInitializers);

            List<JST.Statement> statements =
                runtimeScopeManager.Convert(methodsToConvert);

            foreach (var initializer in moduleInitializers)
            {
                statements.Add(
                    JST.ExpressionStatement.CreateMethodCallExpression(
                        new JST.IdentifierExpression(
                            runtimeScopeManager.ResolveFunctionName(initializer),
                            runtimeScopeManager.Scope)));
            }

            MethodCallContext callContext = new MethodCallContext(
                methodDefinition,
                null,
                runtimeScopeManager.Scope);

            statements.Add(
                new JST.ExpressionStatement(
                    null,
                    runtimeScopeManager.Scope,
                    MethodCallExpressionConverter.CreateMethodCallExpression(
                        callContext,
                        new JST.Expression[0],
                        runtimeScopeManager.GetTypeConverter(methodDefinition.DeclaringType.Resolve()),
                        runtimeScopeManager)));

            if (minify)
            {
                IdentifierScope.IdentifierMinifiedNamer.MinifyNames(
                    runtimeScopeManager.Scope,
                    !isDebug);

                IdentifierScope.IdentifierMinifiedNamer.MinifyNames(
                    runtimeScopeManager.JSBaseObjectScopeManager.InstanceScope,
                    !isDebug);
            }

            return ConverterTestHelpers.GetScriptString(statements);
        }

        private static List<MethodDefinition> CollectModuleInitializers(
            ConverterContext context,
            ModuleDefinition module)
        {
            var result = new List<MethodDefinition>();

            if (module == null)
            {
                return result;
            }

            foreach (var type in module.Types)
            {
                if (type.IsInterface || type.HasGenericParameters)
                {
                    continue;
                }

                foreach (var method in type.Methods)
                {
                    if (method.HasGenericParameters
                        || method.HasAssociatedMember()
                        || !method.IsStatic
                        || method.HasParameters
                        || method.Parameters.Count != 0
                        || method.ReturnType.FullName != context.ClrKnownReferences.Void.FullName)
                    {
                        continue;
                    }

                    if (method.CustomAttributes.SelectAttribute(context.KnownReferences.ModuleInitializerAttribute) != null)
                    {
                        result.Add(method);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Executes the script.
        /// </summary>
        /// <param name="output">The output.</param>
        /// <param name="isDebug">if set to <c>true</c> [is debug].</param>
        /// <param name="entryPoint">The class names.</param>
        public static void ExecuteScript(
            string output,
            bool isDebug,
            Tuple<string, string> entryPoint,
            bool isMcs = false,
            bool instanceAsStatic = false)
            => JsExecutionHelper.ExecuteScript(
                output,
                JsExecutionHelper.GetScript(isDebug, isMcs, entryPoint, true, instanceAsStatic));

        /// <summary>
        /// Runs a script and compares its console with Results/<paramref name="output"/>.txt, or with
        /// <paramref name="output"/> itself when there is no such file.
        /// </summary>
        public static void ExecuteScript(string output, string script)
        {
            JsConsole jsConsole = new JsConsole();
            // Jint.JintEngine engine = new Jint.JintEngine(Jint.Options.Ecmascript3);
            using (var engine = new Microsoft.ClearScript.V8.V8ScriptEngine())
            {
                System.Diagnostics.Debug.WriteLine("==================== Script generated ====================");
                System.Diagnostics.Debug.WriteLine(script);

                // engine.SetDebugMode(true);
                engine.AddHostObject("console", jsConsole);
                engine.Execute(script);
            }

            string outputContent = "NScript.Converter.Test.JsExecutionTests.Results." + output + ".txt";
            outputContent = ConverterTestHelpers.GetResourceString(outputContent);

            if (!string.IsNullOrEmpty(outputContent))
            {
                output = outputContent;
            }

            string consoleString = JsExecutionHelper.GetConsoleString(jsConsole);
            System.Diagnostics.Debug.WriteLine("==================== Script Console ====================");
            System.Diagnostics.Debug.WriteLine(consoleString);

            Assert.AreEqual(
                output,
                consoleString);
        }

        public static async Task ExecuteAsyncScript(
            string output,
            bool isDebug,
            Tuple<string, string> entryPoint,
            bool isMcs = false,
            bool instanceAsStatic = false)
        {
            JsConsole jsConsole = new JsConsole();
            // Jint.JintEngine engine = new Jint.JintEngine(Jint.Options.Ecmascript3);
            using (var engine = new Microsoft.ClearScript.V8.V8ScriptEngine())
            {
                string script = JsExecutionHelper.GetScript(
                    isDebug,
                    isMcs,
                    entryPoint,
                    true,
                    instanceAsStatic);

                System.Diagnostics.Debug.WriteLine("==================== Script generated ====================");
                System.Diagnostics.Debug.WriteLine(script);

                // engine.SetDebugMode(true);
                engine.AddHostObject("console", jsConsole);
                var x = engine.Evaluate(script);
                var tsk = (x as object).ToTask();
                await tsk;
            }

            string outputContent = "NScript.Converter.Test.JsExecutionTests.Results." + output + ".txt";
            outputContent = ConverterTestHelpers.GetResourceString(outputContent);

            if (!string.IsNullOrEmpty(outputContent))
            {
                output = outputContent;
            }

            string consoleString = JsExecutionHelper.GetConsoleString(jsConsole);
            System.Diagnostics.Debug.WriteLine("==================== Script Console ====================");
            System.Diagnostics.Debug.WriteLine(consoleString);

            Assert.AreEqual(
                output,
                consoleString);
        }

        /// <summary>
        /// Gets the test file.
        /// </summary>
        /// <param name="testFile">The test file.</param>
        /// <returns>Text from the testFile.</returns>
        public static string GetTestFile(string testFile)
        {
            string script = null;
            using (var stream = typeof(ConverterTestHelpers)
                .Assembly.GetManifestResourceStream(testFile))
            {
                if (stream != null)
                {
                    System.IO.TextReader reader = new System.IO.StreamReader(stream);
                    script = reader.ReadToEnd().Trim();
                }
            }

            return script;
        }

        /// <summary>
        /// Gets the console string.
        /// </summary>
        /// <param name="jsConsole">The js console.</param>
        /// <returns>JsConsole string.</returns>
        private static string GetConsoleString(JsConsole jsConsole)
        {
            StringBuilder sb = new StringBuilder();
            jsConsole.LogLines.ForEach(str => sb.AppendLine(str));
            return sb.ToString().Trim();
        }
    }
}