namespace NScript.Csc.Lib.Test
{
    using System.IO;
    using System.Linq;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// A record marked [JsonType] is a plain JS object (ADR 0027). What such an object cannot do is
    /// an error with file and line (NSC0171).
    /// </summary>
    [TestClass]
    public class JsonRecordDiagnosticsTests
    {
        private const string Dto = "[JsonType] public record Dto(string Name, int Age);\n";

        private const string Generics =
            "public static class G { public static bool Same<T>(T a, T b) where T : IEquatable<T> => a.Equals(b);"
            + " public static bool SameAs<T>(this T a, T b) where T : IEquatable<T> => a.Equals(b);"
            + " public static void Sub<T, U>(U value) where U : T { }"
            + " public static void Read(IEquatable<Dto> value) { }"
            + " public static bool Any<T>(T a, T b) where T : class => a.Equals(b); }"
            + " public class Box<T> where T : IEquatable<T> { public static int Count; } public class Free<T> { }"
            + " public class Bag : System.Collections.IEnumerable { public void Add<T>(T item) where T : IEquatable<T> { } public System.Collections.IEnumerator GetEnumerator() => null; }"
            + " public record Other(int X);\n";

        [DataTestMethod]
        [DataRow("[JsonType] public record Dto(string Name, int Age);")]
        [DataRow("[JsonType] public sealed record Dto(string S, bool B, int I, double D, E V, bool? NB, int? NI, double? ND, E? NV);")]
        [DataRow("[JsonType] public partial record Dto(string Name); public partial record Dto { }")]
        [DataRow("[JsonType] public record Dto([property: ScriptName(\"toJSON2\")] string Name, int Age);")]
        [DataRow("[JsonType] public record Dto([property: ScriptName(\"class\")] int A, [property: ScriptName(\"constructor\")] int B, [property: ScriptName(\"é\")] int C, [property: ScriptName(\"$_1\")] int D);")]
        [DataRow("public record A(int X); public record B(int X, decimal Y) : A(X) { public virtual int Z => 1; public override string ToString() => \"\"; }")]
        [DataRow("public record struct S(int X); public record G<T>(T X);")]
        [DataRow("[JsonType] public class C { public extern int X { get; set; } }")]
        public void SupportedShapes_HaveNoError(string source)
        {
            Assert.AreEqual(string.Empty, string.Join("\n", GetErrors(source)));
        }

        [DataTestMethod]
        [DataRow("public record A(int X);\n[JsonType] public record B(int X) : A(X);", "2,26", "'B' cannot use inheritance; plain JSON objects have no runtime type. Declare all properties on one record.")]
        [DataRow("[JsonType] public record A(int X);\npublic record B(int X) : A(X);", "2,15", "'B' cannot use inheritance")]
        [DataRow("public interface I { }\n[JsonType] public record B(int X) : I;", "2,26", "'B' cannot use inheritance")]
        [DataRow("[JsonType] public abstract record A(int X);", "1,35", "'A' cannot use inheritance")]
        [DataRow("[JsonType] public record struct S(int X);", "1,33", "'S' must be a record class; record structs are not supported.")]
        [DataRow("[JsonType] public record G<T>(int X);", "1,26", "'G' cannot be generic; type arguments are not available on plain JSON objects.")]
        [DataRow("public class O<T> { [JsonType] public record G(int X); }", "1,46", "'G' cannot be generic")]
        [DataRow("[JsonType] public record N { public int Size { get; init; } }", "1,41", "supports only positional properties in this version; remove 'Size'.")]
        [DataRow("[JsonType] public record N;", "1,26", "'N' must have at least one positional property.")]
        [DataRow("[JsonType] public record P(int X) { public int Twice => X * 2; }", "1,48", "remove 'Twice'.")]
        [DataRow("[JsonType] public record P(int X) { public int F; }", "1,48", "remove 'F'.")]
        [DataRow("[JsonType] public record P(int X) { public int M() => 1; }", "1,48", "remove 'M'.")]
        [DataRow("[JsonType] public record P(int X) { public P(string s) : this(1) { } }", "1,44", "remove 'constructor'.")]
        [DataRow("[JsonType] public record P(int X) { public int X { get; init; } = X; }", "1,48", "remove 'X'.")]
        [DataRow("[JsonType] public record P(int X) { public virtual int V => 1; }", "1,56", "cannot declare virtual or abstract member 'V'.")]
        [DataRow("[JsonType] public record P(int X) { protected P(P other) { } }", "1,47", "cannot define 'copy constructor'; its record members are generated from its JSON properties.")]
        [DataRow("[JsonType] public record P(int X) { public virtual bool Equals(P other) => true; }", "1,57", "cannot define 'Equals'")]
        [DataRow("[JsonType] public record P(int X) { public override int GetHashCode() => 1; }", "1,57", "cannot define 'GetHashCode'")]
        [DataRow("[JsonType] public record P(int X) { public override string ToString() => \"\"; }", "1,60", "cannot define 'ToString'")]
        [DataRow("[JsonType] public record P(decimal X);", "1,36", "'P' cannot use type 'decimal' for property 'X'. Supported types are string, bool, int, double, enums and their nullable forms.")]
        [DataRow("[JsonType] public record P(DateTime X);", "1,37", "cannot use type 'DateTime' for property 'X'.")]
        [DataRow("[JsonType] public record P(long X);", "1,33", "cannot use type 'long'")]
        [DataRow("[JsonType] public record P(int[] X);", "1,34", "cannot use type 'int[]'")]
        [DataRow("[JsonType] public record P(object X);", "1,35", "cannot use type 'object'")]
        [DataRow("[JsonType] public record P(int toJSON);", "1,32", "has invalid or duplicate JSON key 'toJSON'.")]
        [DataRow("[JsonType] public record P([property: ScriptName(\"__proto__\")] int X);", "1,68", "has invalid or duplicate JSON key '__proto__'.")]
        [DataRow("[JsonType] public record P(int X, [property: ScriptName(\"X\")] int Y);", "1,67", "has invalid or duplicate JSON key 'X'.")]
        [DataRow("[JsonType] public record P([property: ScriptName(\"a-b\")] int X);", "1,62", "has invalid or duplicate JSON key 'a-b'.")]
        [DataRow("[JsonType] public record P([property: ScriptName(\"1a\")] int X);", "1,61", "has invalid or duplicate JSON key '1a'.")]
        [DataRow("[JsonType] public record P([property: ScriptName(\"\")] int X);", "1,59", "has invalid or duplicate JSON key ''.")]
        [DataRow("[JsonType] public record P(string toString);", "1,35", "has invalid or duplicate JSON key 'toString'.")]
        [DataRow("[JsonType] public record P([property: ScriptName(\"toLocaleString\")] int X);", "1,73", "has invalid or duplicate JSON key 'toLocaleString'.")]
        [DataRow("[JsonType] public record P([property: ScriptName(\"toString\")] int X);", "1,67", "has invalid or duplicate JSON key 'toString'.")]
        public void UnsupportedShapes_AreErrorsAtTheMember(string source, string position, string message)
        {
            AssertError(source, position, message);
        }

        [DataTestMethod]
        [DataRow("string s = p.ToString();", "ToString")]
        [DataRow("string s = p?.ToString();", "ToString")]
        [DataRow("string s = $\"{p}\";", "ToString")]
        [DataRow("string s = \"a\" + p;", "ToString")]
        [DataRow("string s = \"\"; s += p;", "ToString")]
        [DataRow("var (n, a) = p;", "Deconstruct")]
        [DataRow("string n; int a; (n, a) = p;", "Deconstruct")]
        [DataRow("foreach (var (n, a) in new[] { p }) { }", "Deconstruct")]
        [DataRow("p.Deconstruct(out var n, out var a);", "Deconstruct")]
        [DataRow("Func<Dto, bool> f = p.Equals;", "Equals")]
        [DataRow("IEquatable<Dto> e = p;", "IEquatable<Dto>")]
        [DataRow("bool b = ((IEquatable<Dto>)p).Equals(p);", "IEquatable<Dto>")]
        public void UnsupportedUses_AreErrorsOnTheirLine(string statement, string member)
        {
            var error = GetErrors(Dto + "public class Probe { public void Body(Dto p) {\n" + statement + " } }").Single();

            StringAssert.StartsWith(error, "Probe.cs(5,");
            StringAssert.EndsWith(error, $"error NSC0171: [JsonType] record 'Dto' does not support '{member}' yet.");
        }

        /// <summary>
        /// The object has no IEquatable method, so generic code that needs the interface, or an
        /// interface-typed view of the object, would fail at run time.
        /// </summary>
        [DataTestMethod]
        [DataRow("bool b = G.Same(p, p);")]
        [DataRow("bool b = G.Same<Dto>(p, p);")]
        [DataRow("bool b = p.SameAs(p);")]
        [DataRow("Func<Dto, Dto, bool> f = G.Same;")]
        [DataRow("G.Sub<IEquatable<Dto>, Dto>(p);")]
        [DataRow("object b = new Box<Dto>();")]
        [DataRow("Box<Dto> b = null;")]
        [DataRow("int n = Box<Dto>.Count;")]
        [DataRow("Free<Box<Dto>> b = null;")]
        [DataRow("foreach (IEquatable<Dto> x in new[] { p }) { }")]
        [DataRow("foreach ((IEquatable<Dto> x, int y) in new[] { (p, 1) }) { }")]
        [DataRow("(IEquatable<Dto> x, int y) = (p, 1);")]
        [DataRow("var all = new Bag { p };")]
        [DataRow("void Inner<T>(T a) where T : Dto => G.Sub<IEquatable<Dto>, T>(a);")]
        [DataRow("G.Read(p);")]
        [DataRow("IEquatable<Dto>[] all = { p };")]
        [DataRow("IEquatable<Dto>[] all = new Dto[1];")]
        [DataRow("System.Collections.Generic.IEnumerable<IEquatable<Dto>> all = new Dto[1];")]
        [DataRow("(IEquatable<Dto>, int) x = (p, 1);")]
        [DataRow("Func<Dto> make = null; Func<IEquatable<Dto>> f = make;")]
        [DataRow("Action<Dto> f = G.Read;")]
        [DataRow("object o = null; IEquatable<Dto> e = (Dto)o;")]
        [DataRow("var e = p as IEquatable<Dto>;")]
        [DataRow("bool b = p is IEquatable<Dto> e;")]
        public void InterfaceUses_AreErrorsOnTheirLine(string statement)
        {
            var error = GetErrors(Dto + Generics + "public class Probe { public void Body(Dto p) {\n" + statement + " } }").First();

            StringAssert.StartsWith(error, "Probe.cs(6,");
            StringAssert.EndsWith(error, "error NSC0171: [JsonType] record 'Dto' does not support 'IEquatable<Dto>' yet.");
        }

        [DataTestMethod]
        [DataRow("public class D : Box<Dto> { }")]
        [DataRow("public class D { public Box<Dto> Field; }")]
        [DataRow("public class D { public Box<Dto> Property { get; set; } }")]
        [DataRow("public class D { public void M(Box<Dto> parameter) { } }")]
        [DataRow("public class D { public Box<Dto> M() => null; }")]
        [DataRow("public class D<T> where T : Box<Dto> { }")]
        public void ConstrainedTypeArguments_InDeclarations_AreErrors(string declaration)
        {
            var error = GetErrors(Dto + Generics + declaration).Single();

            StringAssert.StartsWith(error, "Probe.cs(5,");
            StringAssert.EndsWith(error, "does not support 'IEquatable<Dto>' yet.");
        }

        [DataTestMethod]
        [DataRow("bool b = p == p && p != null && p.Equals(p) && p.GetHashCode() == 0;")]
        [DataRow("var q = p with { Age = 2 };")]
        [DataRow("string s = p.Name + p.Age + $\"{p.Name}{p.Age}\" + p.Age.ToString();")]
        [DataRow("bool b = p is { Age: 1 };")]
        [DataRow("var (x, y) = (p, 1);")]
        [DataRow("Off(p.ToString());")]
        [DataRow("bool b = G.Any(p, p) && G.Any<Dto>(p, p); object f = new Free<Dto>();")]
        [DataRow("var o1 = new Other(1); bool b = G.Same(o1, o1); object f = new Box<Other>(); foreach (object o in new[] { p }) { }")]
        [DataRow("object[] all = new Dto[1]; Func<Dto> make = null; Func<object> f = make;")]
        [DataRow("object o = p; bool b = ((object)p).Equals(o); System.Collections.Generic.IEnumerable<Dto> all = new[] { p };")]
        public void SupportedUses_HaveNoError(string statement)
        {
            Assert.AreEqual(
                string.Empty,
                string.Join("\n", GetErrors(Dto + Generics + "public class Probe { [System.Diagnostics.Conditional(\"DROPPED\")] static void Off(string s) { } public void Body(Dto p) {\n" + statement + " } }")));
        }

        [DataTestMethod]
        [DataRow("string s = $\"{p}\";", "ToString")]
        [DataRow("Func<Dto, bool> f = p.Equals;", "Equals")]
        [DataRow("IEquatable<Dto> e = p;", "IEquatable<Dto>")]
        [DataRow("bool b = G.Same(p, p);", "IEquatable<Dto>")]
        [DataRow("object b = new Box<Dto>();", "IEquatable<Dto>")]
        [DataRow("foreach (IEquatable<Dto> x in new[] { p }) { }", "IEquatable<Dto>")]
        public void UnsupportedUses_OfAReferencedRecord_AreErrors(string statement, string member)
        {
            using var library = new MemoryStream();
            var result = Compile(Dto + Generics).Emit(library);
            Assert.IsTrue(result.Success, string.Join("\n", result.Diagnostics));

            var compilation = CSharpCompilation.Create(
                "JsonRecordConsumer",
                new[] { CSharpSyntaxTree.ParseText("using System;\npublic class Probe { public void Body(Dto p) { " + statement + " } }", path: "Probe.cs") },
                new MetadataReference[]
                {
                    MetadataReference.CreateFromFile(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll")),
                    MetadataReference.CreateFromImage(library.ToArray()),
                },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var error = SerializationHelper.GetUnsupportedSyntax(compilation).Single().ToString();

            StringAssert.EndsWith(error, $"error NSC0171: [JsonType] record 'Dto' does not support '{member}' yet.");
        }

        /// <summary>
        /// The converter writes a JSON record's members, so the bodies Roslyn generates for it are
        /// not serialized. An ordinary record's still are.
        /// </summary>
        [TestMethod]
        public void GeneratedMembers_AreSerializedOnlyForAnOrdinaryRecord()
        {
            var compilation = Compile(Dto + "public record Plain(string Name, int Age);");
            var (resources, bodies) = SerializationHelper.InjectIntoCompilation(compilation);
            var result = compilation.Emit(new MemoryStream(), manifestResources: resources);
            Assert.IsTrue(result.Success, string.Join("\n", result.Diagnostics));

            var generated = new[] { "Equals", "GetHashCode", "PrintMembers", "ToString" };
            string[] Names(string type) => bodies.Keys
                .Where(method => method.ContainingType.Name == type && generated.Contains(method.Name))
                .Select(method => method.Name)
                .Distinct()
                .OrderBy(name => name)
                .ToArray();

            CollectionAssert.AreEqual(generated, Names("Plain"));
            CollectionAssert.AreEqual(new string[0], Names("Dto"));
        }

        private static void AssertError(string source, string position, string message)
        {
            var line = int.Parse(position.Split(',')[0]) + 2;
            var errors = GetErrors(source);

            Assert.AreEqual(1, errors.Length, string.Join("\n", errors));
            StringAssert.StartsWith(errors[0], $"Probe.cs({line},{position.Split(',')[1]}): error NSC0171: [JsonType] record '");
            StringAssert.Contains(errors[0], message);
        }

        private static string[] GetErrors(string source)
        {
            var compilation = Compile(source);
            var compilerErrors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error);
            Assert.AreEqual(string.Empty, string.Join("\n", compilerErrors));
            return SerializationHelper.GetUnsupportedSyntax(compilation).Select(d => d.ToString()).ToArray();
        }

        private static CSharpCompilation Compile(string source)
        {
            TestAssemblyLoader.LoadAssemblies();
            return CSharpCompilation.Create(
                "JsonRecordProbe",
                new[]
                {
                    CSharpSyntaxTree.ParseText("using System;\nusing System.Runtime.CompilerServices;\n" + source, path: "Probe.cs"),
                    CSharpSyntaxTree.ParseText("public enum E { A, B }"),
                },
                new[] { MetadataReference.CreateFromFile(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll")) },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        }
    }
}