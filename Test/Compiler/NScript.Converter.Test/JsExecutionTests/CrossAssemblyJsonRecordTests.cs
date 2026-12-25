namespace NScript.Converter.Test.JsExecutionTests
{
    using System;
    using System.IO;
    using System.Linq;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Mono.Cecil;
    using Mono.Cecil.Cil;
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
        [DataRow("\u2E2F")]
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

        /// <summary>
        /// A member that the object cannot carry must stop the compile before any use of it is
        /// converted, with a message that says what to do.
        /// </summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow("private int s; public int Score { get => s; set { s = value; } }", "p.Score = 2;", "Score")]
        [DataRow("private int s; public int Score { get => s; set { s = value; } }", "int n = p.Score;", "Score")]
        [DataRow("public int Score { get; set; } = 5;", "p.Score = 2;", "Score")]
        [DataRow("public int Score { get; set; } = 5;", "var q = new PersonDto(\"a\", 1);", "Score")]
        [DataRow("public int Score { get; set; } = 5;", "var q = new PersonDto(\"a\", 1) with { Age = 2 };", "Score")]
        [DataRow("public int Age { get; init; } = Age * 2;", "var q = new PersonDto(\"a\", 1);", "Age")]
        [DataRow("public int Age { get; init; } = Age == 11 ? 99 : Age;", "var q = new PersonDto(\"a\", 11);", "Age")]
        [DataRow("public int Age { get; init; } = Age != 11 ? Age : 99;", "var q = new PersonDto(\"a\", 11);", "Age")]
        [DataRow("public string Name { get; init; } = Age != 11 ? Name : null;", "var q = new PersonDto(\"a\", 11);", "Name")]
        [DataRow("[CompilerGenerated] public int Next() => Age + 1;", "int n = p.Next();", "Next")]
        [DataRow("[CompilerGenerated] public PersonDto(int age) : this(\"a\", age) { }", "var q = new PersonDto(1);", "constructor")]
        [DataRow("[CompilerGenerated] public string ToString(int x) => Name;", "var s = p.ToString(1);", "ToString", "cannot define 'ToString'; its record members are generated from its JSON properties.")]
        [DataRow("[CompilerGenerated] public static bool operator ==(PersonDto a, int b) => true; [CompilerGenerated] public static bool operator !=(PersonDto a, int b) => true;", "var q = new PersonDto(\"a\", 1);", "op_Equality")]
        [DataRow("[CompilerGenerated] public virtual bool Equals(PersonDto other) => true;", "var q = new PersonDto(\"a\", 1);", "Equals", "cannot define 'Equals'; its record members are generated from its JSON properties.")]
        [DataRow("[CompilerGenerated] public override int GetHashCode() => Age + 1;", "int n = p.GetHashCode();", "GetHashCode", "cannot define 'GetHashCode'; its record members are generated from its JSON properties.")]
        [DataRow("protected virtual Type EqualityContract { [CompilerGenerated] get => Age == 1 ? typeof(int) : typeof(PersonDto); }", "bool same = p.Equals(null);", "EqualityContract", "cannot define 'EqualityContract'; its record members are generated from its JSON properties.")]
        [DataRow("[CompilerGenerated] protected PersonDto(PersonDto other) { Name = \"b\"; }", "var q = new PersonDto(\"a\", 1);", "copy", "cannot define 'copy constructor'; its record members are generated from its JSON properties.")]
        [DataRow("public int Age { [CompilerGenerated] get => field * 2; init; } = Age;", "int n = p.Age;", "Age")]
        [DataRow("public int Age { get; [CompilerGenerated] init => field = value * 2; } = Age;", "int n = p.Age;", "Age")]
        [DataRow("public int Next() => Age + 1;", "int n = p.Next();", "Next")]
        [DataRow("public static int Zero() => 0;", "int n = PersonDto.Zero();", "Zero")]
        [DataRow("public int Extra;", "p.Extra = 2;", "Extra")]
        [DataRow("public PersonDto(int age) : this(\"a\", age) { }", "var q = new PersonDto(1);", "constructor")]
        [DataRow("public override string ToString() => Name;", "var q = new PersonDto(\"a\", 1);", "ToString", "cannot define 'ToString'; its record members are generated from its JSON properties.")]
        public void ExtraMember_OfAnotherAssembly_IsAnError(string member, string use, string name, string message = null)
        {
            CheckExtraMember(member, "class Program { static void Main() { " + use.Replace("p.", "new PersonDto(\"a\", 1).") + " } }", name, message);

            // A DTO that is only a parameter: nothing before the use converts the record.
            CheckExtraMember(member, "class Program { static void Main() { Use(null); } static void Use(PersonDto p) { " + use.Replace("new PersonDto(\"a\", 1) with", "p with") + " } }", name, message);
        }

        private static void CheckExtraMember(string member, string consumer, string name, string message)
        {
            var library = "[JsonType] public record PersonDto(string Name, int Age) { " + member + " }";
            Exception error = null;
            try
            {
                GetScript(library, consumer, true);
            }
            catch (Exception exception)
            {
                error = exception;
            }

            var firstLine = (error?.Message ?? "no error").Split('\n')[0];
            StringAssert.Contains(firstLine, "[JsonType] record 'PersonDto' " + (message ?? $"supports only positional properties in this version; remove '{name}'."));
        }

        /// <summary>C# never stores a property twice, but another compiler can.</summary>
        [TestCategory("CI")]
        [TestMethod]
        public void PropertyStoredTwice_IsAnError()
        {
            CheckError(
                "[JsonType] public record PersonDto(string Name, int Age);",
                "supports only positional properties in this version; remove 'Age'.",
                module =>
                {
                    var code = module.GetType("PersonDto").Methods.Single(method => method.IsConstructor && method.Parameters.Count == 2).Body.Instructions;
                    var store = code.Last(instruction => instruction.OpCode.Code == Code.Stfld);
                    var next = code.IndexOf(store) + 1;
                    code.Insert(next++, Instruction.Create(OpCodes.Ldarg_0));
                    code.Insert(next++, Instruction.Create(OpCodes.Ldarg_2));
                    code.Insert(next, Instruction.Create(OpCodes.Stfld, (FieldReference)store.Operand));
                });
        }

        /// <summary>A type of another assembly than mscorlib is not the framework's, whatever its name.</summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow("namespace System { public interface IEquatable<T> { bool Equals(T other); } }", "[JsonType] public record PersonDto(string Name, int Age) : System.IEquatable<PersonDto>;", "cannot use inheritance")]
        [DataRow("namespace System { public struct Nullable<T> { } }", "[JsonType] public record PersonDto(string Name, System.Nullable<int> Age);", "cannot use type 'Nullable`1' for property 'Age'.")]
        [DataRow("public class Other { public record PersonDto(int X); }", "public class Outer { [JsonType] public record PersonDto(string Name, int Age) : IEquatable<Other.PersonDto> { public bool Equals(Other.PersonDto other) => false; } }", "cannot use inheritance")]
        public void NamesakeType_IsAnError(string type, string record, string message)
            => CheckError(
                type + "\n" + record,
                message,
                consumer: "class Program { static void Main() { object p = new " + (record.Contains("Outer") ? "Outer." : "") + "PersonDto(\"a\", default); } }");

        /// <summary>An attribute of another assembly has no effect, also when it has the full name of NScript's.</summary>
        [TestCategory("CI")]
        [TestMethod]
        public void NamesakeAttribute_IsIgnored()
        {
            JsExecutionHelper.ExecuteScript(
                "{\"Name\":\"Ada\",\"Age\":36} {\"Name\":\"Ada\",\"Age\":37} Ada36 ynyy",
                GetScript(
                    "namespace System.Runtime.CompilerServices { public class ScriptNameAttribute : Attribute { public ScriptNameAttribute(string name) { } } }\n"
                    + "[JsonType] public record PersonDto([property: ScriptName(\"display-name\")] string Name, int Age);",
                    Consumer,
                    true));
        }

        /// <summary>The check of one nested record must not stand for another of the same name.</summary>
        [TestCategory("CI")]
        [TestMethod]
        public void SecondNestedRecordOfOneName_IsChecked()
        {
            CheckError(
                "public class A { [JsonType] public record PersonDto(string Name); }\n"
                + "public class B { [JsonType] public record PersonDto(string Name) { public int Extra; } }",
                "remove 'Extra'.",
                consumer: "class Program { static void Main() { object a = new A.PersonDto(\"a\"); object b = new B.PersonDto(\"a\"); } }");
        }

        /// <summary>The marker is legal on a primary constructor, and says nothing about its body.</summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void MarkedPrimaryConstructor_IsAPlainObject(bool isDebug)
        {
            JsExecutionHelper.ExecuteScript(
                "{\"Name\":\"Ada\",\"Age\":36} {\"Name\":\"Ada\",\"Age\":37} Ada36 ynyy",
                GetScript("[method: CompilerGenerated] [JsonType] public record PersonDto(string Name, int Age);", Consumer, isDebug));
        }

        /// <summary>IL has other instructions for the fourth and for the 256th argument.</summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void RecordWithManyProperties_IsAPlainObject(bool isDebug)
        {
            var indexes = Enumerable.Range(0, 300).ToList();
            JsExecutionHelper.ExecuteScript(
                "{" + string.Join(",", indexes.Select(index => $"\"P{index}\":{index}")) + "}",
                GetScript(
                    "[JsonType] public record Wide(" + string.Join(", ", indexes.Select(index => "int P" + index)) + ");",
                    "public static class Program { [Script(\"console.info(@:JSON.stringify(value));\")] private static extern void Write(object value);"
                        + " public static void Main() { Write(new Wide(" + string.Join(", ", indexes) + ")); } }",
                    isDebug));
        }

        private static void CheckError(string library, string message, Action<ModuleDefinition> edit = null, string consumer = null)
        {
            Exception error = null;
            try
            {
                GetScript(library, consumer ?? "class Program { static void Main() { object p = new PersonDto(\"a\", 1); } }", true, edit);
            }
            catch (Exception exception)
            {
                error = exception;
            }

            var firstLine = (error?.Message ?? "no error").Split('\n')[0];
            StringAssert.Contains(firstLine, "[JsonType] record 'PersonDto' ");
            StringAssert.Contains(firstLine, message);
        }

        private const string InheritedKeysConsumer = @"
public static class Program
{
    [Script(""console.info(text);"")]
    private static extern void WriteLine(string text);

    [Script(""return @:JSON.parse(text);"")]
    private static extern Dto Parse(string text);

    [Script(""return typeof value[key];"")]
    private static extern string TypeOf(object value, string key);

    private static string Y(bool value) => value ? ""y"" : ""n"";

    public static void Main()
    {
        var omitted = Parse(""{\""Age\"":1}"");
        var nulls = Parse(""{\""constructor\"":null,\""hasOwnProperty\"":null,\""valueOf\"":null,\""Age\"":1}"");
        var present = Parse(""{\""constructor\"":\""c\"",\""hasOwnProperty\"":\""h\"",\""valueOf\"":\""v\"",\""Age\"":1}"");
        var copy = omitted with { Age = 2 };
        var presentCopy = present with { Age = 1 };
        WriteLine(
            Y(omitted == nulls) + Y(nulls == omitted) + Y(omitted.Equals(new Dto(null, null, null, 1))) + Y(omitted == present)
            + Y(present == new Dto(""c"", ""h"", ""v"", 1)) + Y(present == presentCopy) + Y(copy == nulls)
            + "" "" + TypeOf(presentCopy, ""constructor"") + "" "" + TypeOf(presentCopy, ""hasOwnProperty"")
            + "" "" + TypeOf(copy, ""constructor"") + "" "" + TypeOf(copy, ""hasOwnProperty"") + "" "" + TypeOf(copy, ""valueOf""));
    }
}";

        private const string InheritedKeysLibrary =
            "[JsonType] public record Dto([property: ScriptName(\"constructor\")] string A, [property: ScriptName(\"hasOwnProperty\")] string B, [property: ScriptName(\"valueOf\")] string C, int Age);";

        /// <summary>
        /// Every object inherits these names, so a key that the JSON left out must not read as the
        /// inherited function. The keys can also hold data, so the object's own functions are not usable.
        /// </summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void KeysThatEveryObjectInherits_AreReadAsData(bool isDebug)
        {
            JsExecutionHelper.ExecuteScript(
                "yyynyyn string string undefined undefined undefined",
                GetScript(InheritedKeysLibrary, InheritedKeysConsumer, isDebug));
        }

        /// <summary>U+00B7 can follow the first character of a JS identifier.</summary>
        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void KeyWithMiddleDot_IsAPlainKey(bool isDebug)
        {
            JsExecutionHelper.ExecuteScript(
                "{\"A\u00B7\":\"Ada\",\"Age\":36} {\"A\u00B7\":\"Ada\",\"Age\":37} Ada36 ynyy",
                GetScript("[JsonType] public record PersonDto([property: ScriptName(\"A\\u00B7\")] string Name, int Age);", Consumer, isDebug));
        }

        internal static string GetScript(string library, string consumer, bool isDebug, Action<ModuleDefinition> edit = null)
        {
            TestAssemblyLoader.LoadAssemblies();
            string folder = Path.Combine(TestResources.FixtureDirectory, "json-records-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            File.Copy(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll"), Path.Combine(folder, "mscorlib.dll"));
            TestResources.CompileSource(folder, "JsonRecordLibrary", Usings + library, isDebug, "mscorlib");
            if (edit != null)
            {
                var path = Path.Combine(folder, "JsonRecordLibrary.dll");
                using var module = ModuleDefinition.ReadModule(path, new ReaderParameters { InMemory = true });
                edit(module);
                module.Write(path);
            }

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