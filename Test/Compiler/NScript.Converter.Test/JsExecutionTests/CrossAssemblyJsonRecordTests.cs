namespace NScript.Converter.Test.JsExecutionTests
{
    using System;
    using System.IO;
    using System.Linq;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using NScript.CLR;
    using NScript.Csc.Lib.Test;

    /// <summary>
    /// A record marked [JsonType] in one DLL, used from another. JsonRecordExecutionTests has both
    /// in one DLL.
    /// </summary>
    [TestClass]
    public class CrossAssemblyJsonRecordTests
    {
        private const string Usings = "using System;\nusing System.Runtime.CompilerServices;\n";

        private const string Consumer = @"
public static class Program
{
    [Script(""console.info(text);"")]
    private static extern void WriteLine(string text);

    [Script(""return @:JSON.stringify(value);"")]
    private static extern string Stringify(object value);

    private static string Y(bool value) => value ? ""y"" : ""n"";

    public static void Main()
    {
        var ada = new PersonDto(""Ada"", 36);
        var older = ada with { Age = 37 };
        WriteLine(
            Stringify(ada) + "" "" + Stringify(older) + "" "" + ada.Name + ada.Age
            + "" "" + Y(ada == new PersonDto(""Ada"", 36)) + Y(ada == older) + Y(ada != older) + Y(ada.Equals(older with { Age = 36 })));
    }
}";

        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void RecordOfAnotherAssembly_IsAPlainObject(bool isDebug)
        {
            JsExecutionHelper.ExecuteScript(
                "{\"name\":\"Ada\",\"Age\":36} {\"name\":\"Ada\",\"Age\":37} Ada36 ynyy",
                GetScript("[JsonType] public record PersonDto([property: ScriptName(\"name\")] string Name, int Age);", Consumer, isDebug));
        }

        /// <summary>
        /// The compile here has no NSC0171 step, as in a DLL built without it, so the converter must
        /// reject the key itself.
        /// </summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow("a-b")]
        [DataRow("1a")]
        [DataRow("")]
        [DataRow("toString")]
        [DataRow("toLocaleString")]
        [DataRow("toJSON")]
        public void InvalidKey_OfAnotherAssembly_IsAnError(string key)
        {
            var library = "[JsonType] public record PersonDto([property: ScriptName(\"" + key + "\")] string Name, int Age);";
            Exception error = null;
            try
            {
                GetScript(library, Consumer, true);
            }
            catch (Exception exception)
            {
                error = exception;
            }

            StringAssert.Contains(error?.ToString() ?? "no error", $"[JsonType] record 'PersonDto' has invalid or duplicate JSON key '{key}'.");
        }

        internal static string GetScript(string library, string consumer, bool isDebug)
        {
            TestAssemblyLoader.LoadAssemblies();
            string folder = Path.Combine(TestResources.FixtureDirectory, "json-records-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            File.Copy(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll"), Path.Combine(folder, "mscorlib.dll"));
            TestResources.CompileSource(folder, "JsonRecordLibrary", Usings + library, isDebug, "mscorlib");
            TestResources.CompileSource(folder, "JsonRecordConsumer", Usings + consumer, isDebug, "mscorlib", "JsonRecordLibrary");

            using var context = new ClrContext();
            context.LoadAssembly(Path.Combine(folder, "mscorlib.dll"));
            context.LoadAssembly(Path.Combine(folder, "JsonRecordLibrary.dll"));
            context.LoadAssembly(Path.Combine(folder, "JsonRecordConsumer.dll"));
            var entry = context.Modules
                .Single(module => module.Assembly.Name.Name == "JsonRecordConsumer")
                .GetType("Program")
                .Methods.Single(method => method.Name == "Main");

            return JsExecutionHelper.GetScript(context, entry, isDebug);
        }
    }
}