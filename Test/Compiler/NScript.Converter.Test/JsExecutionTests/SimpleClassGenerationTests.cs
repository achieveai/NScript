//-----------------------------------------------------------------------
// <copyright file="SimpleClassGenerationTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.Test.JsExecutionTests
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using Mono.Cecil;
    using NScript.Converter.TypeSystemConverter;
    // using NScript.CLR.Test;
    using NScript.Csc.Lib.Test;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// Definition for SimpleClassGenerationTests
    /// </summary>
    [TestClass]
    public class SimpleClassGenerationTests
    {
        /// <summary>
        /// Setups this instance.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            TestAssemblyLoader.LoadAssemblies();
        }

        /// <summary>
        /// A live patch bundle binds delegates late (Delegate.CreateLateBound). Through a variant view
        /// of a doubled interface, the bound slot is missing and the late bind finds it by variance.
        /// </summary>
        [TestCategory("CI")]
        [TestMethod]
        public void DoubledInterfacesBindLateInALivePatchBundle()
        {
            string script = JsExecutionHelper.GetScript(
                TestAssemblyLoader.McsContext,
                TestAssemblyLoader.GetMethodDefinition("DoubledInterfaceTests", "Main", true, true),
                true,
                livePatchHook: true);
            Assert.IsTrue(script.Contains("CreateLateBound"), "the delegates bind late");
            JsExecutionHelper.ExecuteScript("DoubledInterfaceTests", script);
        }

        /// <summary>
        /// #239: an imported type's [ScriptNamespace] holds with [ScriptName], for its constructor
        /// and its static members. There is no global SvgDrawer. An empty [ScriptNamespace] is
        /// global, with no leading dot. [IgnoreNamespace] wins, also for a nested type.
        /// </summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void ImportedTypeKeepsItsScriptNamespace(bool isDebug)
        {
            string script = JsExecutionHelper.GetScript(
                isDebug,
                true,
                Tuple.Create("ImportedNamespaceTests", "Main"));
            Assert.IsTrue(script.Contains("new awbSmiles.SvgDrawer("), "the constructor keeps the namespace");
            Assert.IsTrue(script.Contains("new GlobalSvgDrawer("), "an empty namespace is global");
            Assert.IsTrue(Regex.IsMatch(script, @"(?<![\w.$])Host\.Child\.ping\("), "[IgnoreNamespace] drops the parent's namespace");
            JsExecutionHelper.ExecuteScript("ImportedNamespaceTests", script);
        }

        /// <summary>
        /// #173: a lone surrogate in a literal survives Stage 1 and is written as a \uXXXX escape,
        /// in debug and in a minified retail script. A pair stays as it is. #198: the same for a
        /// [Script] body, whose string Stage 2 reads from the attribute blob.
        /// </summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void LoneSurrogateLiteralsKeepTheirCodeUnit(bool isDebug)
        {
            string script = JsExecutionHelper.GetScript(
                isDebug,
                true,
                Tuple.Create("LoneSurrogateTests", "Main"));
            Assert.IsTrue(script.Contains("\"\\uD83D\""), "a lone high surrogate is escaped");
            Assert.IsTrue(script.Contains("\"a\\uDE00b\""), "a lone low surrogate is escaped");
            Assert.IsTrue(script.Contains("\"\uD83D\uDE00\""), "a pair stays as it is");
            Assert.IsTrue(Regex.IsMatch(script, @"return\s*""\\uD83D"""), "a [Script] body keeps its lone surrogate");
            JsExecutionHelper.ExecuteScript("LoneSurrogateTests", script);
        }

        /// <summary>
        /// #239: a call to a [ScriptSkip] method, generic or not, emits its first argument and
        /// no call. ScriptSkipProbe has no JavaScript object to call.
        /// </summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void ScriptSkipCallEmitsItsArgument(bool isDebug)
        {
            string script = JsExecutionHelper.GetScript(
                isDebug,
                true,
                Tuple.Create("ScriptSkipTests", "Main"));
            Assert.IsFalse(script.Contains("ScriptSkipProbe"), "no call to a [ScriptSkip] method");
            JsExecutionHelper.ExecuteScript("ScriptSkipTests", script);
        }

        /// <summary>
        /// #239: a [ScriptSkip] call that would drop an argument, or pass a reference, fails the
        /// build at the call.
        /// </summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow("StaticNoArgs", "ScriptSkipProbe.Nothing()")]
        [DataRow("StaticTwoArgs", "ScriptSkipProbe.Two(1, 2)")]
        [DataRow("InstanceOneArg", ".TextOf(1)")]
        [DataRow("ByRef", "ScriptSkipProbe.Read(ref n)")]
        [DataRow("Out", "ScriptSkipProbe.Take(out int n)")]
        public void ScriptSkipCallThatCannotBeSkippedFailsAtTheCall(string method, string call)
        {
            var error = Assert.ThrowsException<ConverterLocationException>(
                () => JsExecutionHelper.GetScript(true, true, Tuple.Create("ScriptSkipMisuse", method)));
            StringAssert.Contains(error.Message, "[ScriptSkip]");
            Assert.IsNotNull(error.Location, "the error has the call's location");
            string line = System.IO.File.ReadAllLines(error.Location.FileName)[error.Location.StartLine - 1];
            StringAssert.Contains(line, call);
        }

        [TestCategory("CI")]
        [DataTestMethod]
        [TestMethod]
        [DataRow(TestType.Debug, "FactorialCalculator", "Main", false, false, false)]
        [DataRow(TestType.Debug, "FactorialCalculator", "Main", false, false, true)]
        [DataRow(TestType.Debug, "ForEachLoopTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "GetMin", "RunTest", false, false, false)]
        [DataRow(TestType.Debug, "GetMin", "RunTest", false, false, true)]
        [DataRow(TestType.Debug, "QuickSort", "RunTest", false, false, false)]
        [DataRow(TestType.Debug, "QuickSort", "RunTest", false, false, true)]
        [DataRow(TestType.Debug, "TestArithmetics", "Main", false, false, false)]
        [DataRow(TestType.Debug, "TestArithmetics", "Main", false, false, true)]
        [DataRow(TestType.Debug, "TestControlFlow", "Main", false, false, false)]
        [DataRow(TestType.Debug, "TestControlFlow", "Main", false, false, true)]
        [DataRow(TestType.Debug, "TestInitializer", "Main", false, false, false)]
        [DataRow(TestType.Debug, "TestInitializer", "Main", false, false, true)]
        [DataRow(TestType.Debug, "TestDelegates", "Main", false, false, false)]
        [DataRow(TestType.Debug, "TestDelegates", "Main", false, false, true)]
        [DataRow(TestType.Debug, "TestGenerics", "Main", false, false, false)]
        [DataRow(TestType.Debug, "TestGenerics", "Main", false, false, true)]
        [DataRow(TestType.Debug, "NullableTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "NullableTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "TupleTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "TupleTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "YieldReturnTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "YieldReturnTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "TestStdlib", "Main", true, false, false)]
        [DataRow(TestType.Debug, "TestStdlib", "Main", true, false, true)]
        [DataRow(TestType.Debug, "TestAsyncAwait", "Main", false, true, false)]
        [DataRow(TestType.Debug, "TestAsyncAwait", "Main", false, true, true)]
        [DataRow(TestType.Debug, "Lang8FeatureExecutionTests", "Main", false, true, false)]
        [DataRow(TestType.Debug, "ClosureCaptureTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "ClosureCaptureTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "ForIteratorTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "ForIteratorTests", "Main", false, false, true)]
        [DataRow(TestType.Retail, "ForIteratorTests", "Main", false, false, false)]
        [DataRow(TestType.Retail, "ForIteratorTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "MethodGroupGenericTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "DictionaryForeachTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "IsObjectTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "DiscardGuardTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "EnumBoxTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "RawUnboxTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "BoxSearchTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "BoxSearchTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "EqualityComparerExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "EqualityComparerExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Retail, "EqualityComparerExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Retail, "EqualityComparerExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "MethodGroupGenericTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "DictionaryForeachTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "IsObjectTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "DiscardGuardTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "EnumBoxTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "RawUnboxTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "RawTypeCheckTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "RawTypeCheckTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "VarianceTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "VarianceTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "DoubledInterfaceTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "DoubledInterfaceTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "DoubledAsyncEnumerableTests", "Main", false, true, false)]
        [DataRow(TestType.Debug, "DoubledAsyncEnumerableTests", "Main", false, true, true)]
        [DataRow(TestType.Debug, "CatchClauseTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "CatchClauseTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "PatternBoxTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "PatternBoxTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "ArrayInstanceTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "ArrayInstanceTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "Lang9PatternExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "Lang9PatternExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "Lang10PatternExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "Lang10PatternExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "Lang11ListPatternExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "Lang11ListPatternExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "Lang9FeatureExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "RecordExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "RecordExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Retail, "RecordExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Retail, "RecordExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "JsonRecordExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "JsonRecordExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Retail, "JsonRecordExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Retail, "JsonRecordExecutionTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "Lang13ExecutionTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "StringConcatTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "StringConcatTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "StringFormatTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "StringFormatTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "StringInterpolationTests", "Main", false, true, false)]
        [DataRow(TestType.Debug, "StringInterpolationTests", "Main", false, true, true)]
        [DataRow(TestType.Debug, "ExceptionSubclassTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "ExceptionSubclassTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "TypedCatchTests", "Main", false, true, false)]
        [DataRow(TestType.Debug, "TypedCatchTests", "Main", false, true, true)]
        [DataRow(TestType.Debug, "CatchFilterTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "CatchFilterTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "ImportedGenericTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "ImportedGenericTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "IndexerCompoundTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "IndexerCompoundTests", "Main", false, false, true)]
        [DataRow(TestType.Retail, "IndexerCompoundTests", "Main", false, false, false)]
        [DataRow(TestType.Retail, "IndexerCompoundTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "OutPassThroughTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "OutPassThroughTests", "Main", false, false, true)]
        [DataRow(TestType.Retail, "OutPassThroughTests", "Main", false, false, false)]
        [DataRow(TestType.Retail, "OutPassThroughTests", "Main", false, false, true)]
        [DataRow(TestType.Debug, "NamedArgumentTests", "Main", false, false, false)]
        [DataRow(TestType.Debug, "NamedArgumentTests", "Main", false, false, true)]
        [DataRow(TestType.Retail, "NamedArgumentTests", "Main", false, false, false)]
        [DataRow(TestType.Retail, "NamedArgumentTests", "Main", false, false, true)]
        public void TestMcs(
            TestType testType,
            string className,
            string entryPointMethod,
            bool isDisabled = false,
            bool isAsyncEntryPoint = false,
            bool instanceAsStatic = false)
        {
            if (isDisabled)
            { return; }

            if ((testType & TestType.Debug) == TestType.Debug)
            {
                if (isAsyncEntryPoint)
                {
                    JsExecutionHelper.ExecuteAsyncScript(
                        className,
                        true,
                        Tuple.Create(className, entryPointMethod),
                        true,
                        instanceAsStatic).Wait();
                }
                else
                {
                    JsExecutionHelper.ExecuteScript(
                        className,
                        true,
                        Tuple.Create(className, entryPointMethod),
                        true,
                        instanceAsStatic);
                }
            }

            if ((testType & TestType.Retail) == TestType.Retail)
            {
                JsExecutionHelper.ExecuteScript(
                    className,
                    false,
                    Tuple.Create(className, entryPointMethod),
                    true,
                    instanceAsStatic);
            }
        }

        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow("PlusBoxed", "x7")]
        [DataRow("PlusClass", "namedx")]
        [DataRow("PlusObject", "xnamed")]
        [DataRow("PlusNullable", "x7")]
        [DataRow("PlusChar", "xc")]
        [DataRow("PlusGeneric", "x7")]
        [DataRow("PlusCoalesce", "xnamed")]
        [DataRow("PlusConditional", "xnamed")]
        [DataRow("PlusConditionalNull", "xnamed")]
        [DataRow("PlusConditionalNested", "xnamed")]
        [DataRow("PlusCoalesceAssign", "xnamed")]
        [DataRow("PlusCoalesceAssignElement", "xnamed")]
        [DataRow("PlusCoalesceAssignField", "xnamed")]
        [DataRow("PlusCoalesceAssignFieldNull", "xs1")]
        [DataRow("PlusAssign", "xnamed")]
        [DataRow("PlusSwitch", "xnamed")]
        [DataRow("PlusAccess", "xnamed")]
        [DataRow("PlusArrays", "xnamed")]
        [DataRow("PlusDelegate", "xnamed")]
        [DataRow("AssignLocal", "x7")]
        [DataRow("AssignElement", "xnamed")]
        [DataRow("AssignObject", "namedx")]
        [DataRow("AssignConditional", "xnamed")]
        [DataRow("AssignCoalesceAssign", "xnamed")]
        [DataRow("HoleConditional", "xnamed")]
        [DataRow("HoleCoalesceAssign", "xnamed")]
        [DataRow("HoleBoxed", "x7")]
        [DataRow("HoleNumber", "x7")]
        [DataRow("Lambda", "xnamed")]
        [DataRow("Format", "xnamed")]
        [DataRow("ConcatArray", "x7named89")]
        [DataRow("Concat", "xnamed")]
        [DataRow("Join", "named-7")]
        [DataRow("JoinTyped", "named,7")]
        [DataRow("JoinNumbers", "7,8 native")]
        [DataRow("None", "cabanullnull-threeabanullnull-threedef native n")]
        public void StringConversionIsSeen(string entryPoint, string expected)
        {
            foreach (bool instanceAsStatic in new[] { false, true })
            {
                JsExecutionHelper.ExecuteScript(
                    expected,
                    true,
                    Tuple.Create("StringConversionTests", entryPoint),
                    true,
                    instanceAsStatic);
            }
        }

        /// <summary>A bundle with no word of a marked enum does not have it, so a patch that first names it is a full emit.</summary>
        [TestMethod]
        public void PatchThatFirstNamesAMarkedEnum_IsAMiss()
        {
            var manager = new RuntimeScopeManager(new ConverterContext(TestAssemblyLoader.Context) { DevMode = true }, false);
            var main = TestAssemblyLoader.GetMethodDefinition("StringInterpolationPatch", "Main", true);
            manager.Convert(new List<MethodDefinition> { main });
            manager.AcceptDemand();
            int virtualMethods = manager.VirtualMethodsUsedCount;

            var after = TestAssemblyLoader.GetMethodDefinition(main.DeclaringType, "After");
            var converter = manager.TypeConverters[main.DeclaringType];
            converter.AddMethodToImplementation(after);
            Assert.IsNotNull(converter.ImplementedMethod(after));
            StringAssert.StartsWith(manager.TakeNewMethods(virtualMethods, new List<MethodDefinition>()), "type RealScript.StringInterpolation");
        }
    }
}