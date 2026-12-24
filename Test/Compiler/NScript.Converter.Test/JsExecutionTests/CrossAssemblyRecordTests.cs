namespace NScript.Converter.Test.JsExecutionTests
{
    using System;
    using System.IO;
    using System.Linq;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using NScript.CLR;
    using NScript.Csc.Lib.Test;

    /// <summary>
    /// A record in one DLL, used and inherited from another. RecordExecutionTests has both in one DLL.
    /// </summary>
    [TestClass]
    public class CrossAssemblyRecordTests
    {
        private const string Library = @"
namespace RecordLibrary
{
    public record Person(string Name, int Age);
    public record Pair<T>(T First, T Second);
    public record struct Point(int X, int Y);
}";

        private const string Consumer = @"
namespace RecordConsumer
{
    using RecordLibrary;

    public record Employee(string Name, int Age, string Title) : Person(Name, Age);

    internal static class Console
    {
        [System.Runtime.CompilerServices.Script(""console.info(text);"")]
        internal static extern void WriteLine(string text);
    }
    public static class Program
    {
        private static string Y(bool value) => value ? ""y"" : ""n"";

        public static void Main()
        {
            var ada = new Person(""Ada"", 36);
            var (name, age) = ada;
            Person employee = new Employee(""Ada"", 36, ""Chief"");
            Person sameEmployee = new Employee(""Ada"", 36, ""Chief"");
            Console.WriteLine(
                ""library "" + Y(ada == new Person(""Ada"", 36)) + Y(ada == (ada with { Age = 37 })) + Y(ada.GetHashCode() == new Person(""Ada"", 36).GetHashCode())
                + "" "" + (ada with { Age = 37 }).ToString() + "" "" + name + age
                + "" generic "" + Y(new Pair<int>(1, 2) == new Pair<int>(1, 2)) + Y(new Pair<int>(1, 2) == new Pair<int>(1, 3))
                + "" struct "" + Y(new Point(1, 2) == new Point(1, 2)) + Y(new Point(1, 2) == new Point(1, 3))
                + "" derived "" + Y(employee == sameEmployee) + Y(employee == ada) + Y(ada == employee) + Y(employee == (employee with { Age = 37 }))
                + "" "" + (employee with { Age = 37 }).ToString());
        }
    }
}";

        [TestCategory("CI")]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void RecordsOfAnotherAssembly_KeepTheirMembers(bool isDebug)
        {
            TestAssemblyLoader.LoadAssemblies();
            string folder = Path.Combine(TestResources.FixtureDirectory, "records-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            File.Copy(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll"), Path.Combine(folder, "mscorlib.dll"));
            TestResources.CompileSource(folder, "RecordLibrary", Library, isDebug, "mscorlib");
            TestResources.CompileSource(folder, "RecordConsumer", Consumer, isDebug, "mscorlib", "RecordLibrary");

            using var context = new ClrContext();
            context.LoadAssembly(Path.Combine(folder, "mscorlib.dll"));
            context.LoadAssembly(Path.Combine(folder, "RecordLibrary.dll"));
            context.LoadAssembly(Path.Combine(folder, "RecordConsumer.dll"));
            var entry = context.Modules
                .Single(module => module.Assembly.Name.Name == "RecordConsumer")
                .GetType("RecordConsumer.Program")
                .Methods.Single(method => method.Name == "Main");

            JsExecutionHelper.ExecuteScript(
                "library yny Person { Name = Ada, Age = 37 } Ada36 generic yn struct yn derived ynnn Employee { Name = Ada, Age = 37, Title = Chief }",
                JsExecutionHelper.GetScript(context, entry, isDebug));
        }
    }
}
