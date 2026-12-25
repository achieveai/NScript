namespace NScript.Csc.Lib.Test
{
    using System;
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
            + " public record Other(int X);"
            + " public class Label { public static string operator +(Label a, Dto b) => \"\"; public static Label operator +(Label a, int b) => a; }"
            + " public class Sum { public static implicit operator Sum(string s) => null; public static string operator +(Sum a, Dto b) => \"\"; }"
            + " public class Parts { public void Deconstruct(out Dto a, out int b) { a = null; b = 0; } }"
            + " public class Outer { public void Deconstruct(out Parts a, out int b) { a = null; b = 0; } }"
            + " public static class Extensions { public static void Deconstruct(this Other o, out Dto a, out int b) { a = null; b = 0; } }"
            + " public interface ISource<out T> { T Get(); }"
            + " public abstract class Exact : ISource<Dto>, ISource<IEquatable<Dto>> { Dto ISource<Dto>.Get() => null; IEquatable<Dto> ISource<IEquatable<Dto>>.Get() => null; }"
            + " public abstract class Second : ISource<Other>, ISource<Dto> { Other ISource<Other>.Get() => null; Dto ISource<Dto>.Get() => null; }\n";

        [DataTestMethod]
        [DataRow("[JsonType] public record Dto(string Name, int Age);")]
        [DataRow("[JsonType] public sealed record Dto(string S, bool B, int I, double D, E V, bool? NB, int? NI, double? ND, E? NV);")]
        [DataRow("[JsonType] public partial record Dto(string Name); public partial record Dto { }")]
        [DataRow("[JsonType] public record Dto([property: ScriptName(\"toJSON2\")] string Name, int Age);")]
        [DataRow("[JsonType] public record Dto([property: ScriptName(\"class\")] int A, [property: ScriptName(\"constructor\")] int B, [property: ScriptName(\"é\")] int C, [property: ScriptName(\"$_1\")] int D);")]
        [DataRow("public record A(int X); public record B(int X, decimal Y) : A(X) { public virtual int Z => 1; public override string ToString() => \"\"; }")]
        [DataRow("public record struct S(int X); public record G<T>(T X);")]
        [DataRow("[JsonType] public class C { public extern int X { get; set; } }")]
        [DataRow("namespace OtherSerializer { public class ScriptNameAttribute : Attribute { public ScriptNameAttribute(string name) { } } public class PreserveNameAttribute : Attribute { } }\n[JsonType] public record Dto([property: OtherSerializer.ScriptName(\"display-name\")] string Name, [property: OtherSerializer.PreserveName] int ToString2);")]
        [DataRow("[JsonType] public record Dto([property: ScriptName(\"A\\u00B7\")] string Name, [property: ScriptName(\"\\u2118\")] int Age);")]
        [DataRow("[JsonType] public record Dto([property: PreserveCase] int ImportedExtension, int ToJSON);")]
        [DataRow("[JsonType] public record Dto(int X) : IEquatable<Dto>;")]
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
        [DataRow("namespace Domain { public interface IEquatable<T> { } }\n[JsonType] public record B(int X) : Domain.IEquatable<B>;", "2,26", "'B' cannot use inheritance")]
        [DataRow("public record O(int X);\n[JsonType] public record B(int X) : IEquatable<O> { public bool Equals(O other) => false; }", "2,26", "'B' cannot use inheritance")]
        [DataRow("[JsonType] public record P([property: PreserveName] int ImportedExtension);", "1,57", "has invalid or duplicate JSON key 'importedExtension'.")]
        [DataRow("[JsonType] public record P([property: PreserveName] int X, int x);", "1,64", "has invalid or duplicate JSON key 'x'.")]
        [DataRow("[JsonType] public record P([property: ScriptName(\"\\u2E2F\")] int X);", "1,65", "has invalid or duplicate JSON key '\u2E2F'.")]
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

        private const string Namesakes = @"
namespace System { public interface IEquatable<T> { } }
namespace System.Runtime.CompilerServices
{
    public class JsonTypeAttribute : Attribute { }
    public class ScriptNameAttribute : Attribute { public ScriptNameAttribute(string name) { } }
    public class PreserveNameAttribute : Attribute { }
    public class PreserveCaseAttribute : Attribute { }
}";

        /// <summary>
        /// The converter knows the framework's types by their assembly, so another assembly's type of
        /// the same full name must not count here either.
        /// </summary>
        [DataTestMethod]
        [DataRow("[JsonType] public record P([property: foreign::System.Runtime.CompilerServices.ScriptName(\"display-name\")] int X);", null)]
        [DataRow("[JsonType] public record P([property: foreign::System.Runtime.CompilerServices.PreserveName] int ImportedExtension);", null)]
        [DataRow("[foreign::System.Runtime.CompilerServices.JsonType] public record P(decimal X) { public int M() => 1; }", null)]
        [DataRow("[JsonType] public record P([property: PreserveName, foreign::System.Runtime.CompilerServices.PreserveCase] int ImportedExtension);", "has invalid or duplicate JSON key 'importedExtension'.")]
        [DataRow("[JsonType] public record P(int X) : foreign::System.IEquatable<P>;", "cannot use inheritance")]
        [DataRow("public class MyJsonAttribute : JsonTypeAttribute { }\n[MyJson] public record P(decimal X);", "cannot use type 'decimal'")]
        public void NamesakesOfAnotherAssembly_AreNotTheFramework(string source, string message)
        {
            TestAssemblyLoader.LoadAssemblies();
            var mscorlib = MetadataReference.CreateFromFile(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll"));
            var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary);
            using var library = new MemoryStream();
            var result = CSharpCompilation.Create("Foreign", new[] { CSharpSyntaxTree.ParseText("using System;" + Namesakes) }, new[] { mscorlib }, options).Emit(library);
            Assert.IsTrue(result.Success, string.Join("\n", result.Diagnostics));

            var compilation = CSharpCompilation.Create(
                "Probe",
                new[] { CSharpSyntaxTree.ParseText("extern alias foreign;\nusing System;\nusing System.Runtime.CompilerServices;\n" + source) },
                new MetadataReference[] { mscorlib, MetadataReference.CreateFromImage(library.ToArray()).WithAliases(new[] { "foreign" }) },
                options);
            Assert.AreEqual(string.Empty, string.Join("\n", compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error)));

            var errors = SerializationHelper.GetUnsupportedSyntax(compilation).Select(error => error.GetMessage()).ToList();
            Assert.AreEqual(message == null ? 0 : 1, errors.Count, string.Join("\n", errors));
            StringAssert.Contains(string.Concat(errors), message ?? string.Empty);
        }

        /// <summary>The converter also accepts a class derived from the attribute, here in the record's own DLL.</summary>
        [TestMethod]
        public void ReferencedRecordWithDerivedAttribute_IsChecked()
        {
            using var library = new MemoryStream();
            Assert.IsTrue(Compile("public class MyJsonAttribute : JsonTypeAttribute { } public class Outer { [MyJson] public record Dto(int X); }").Emit(library).Success);
            var compilation = CSharpCompilation.Create(
                "JsonRecordConsumer",
                new[] { CSharpSyntaxTree.ParseText("public class Probe { public string Body(Outer.Dto p) => p.ToString(); }") },
                new MetadataReference[]
                {
                    MetadataReference.CreateFromFile(Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll")),
                    MetadataReference.CreateFromImage(library.ToArray()),
                },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var error = SerializationHelper.GetUnsupportedSyntax(compilation).SingleOrDefault();

            StringAssert.Contains(error?.GetMessage() ?? "no error", "does not support 'ToString' yet.");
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
        [DataRow("(IEquatable<Dto> x, int y) = new Parts();")]
        [DataRow("(IEquatable<Dto> x, string y) = (p, null);")]
        [DataRow("((IEquatable<Dto> x, int y), int z) = (new Parts(), 1);")]
        [DataRow("foreach ((IEquatable<Dto> x, int y) in new Parts[1]) { }")]
        [DataRow("((IEquatable<Dto> x, int y), int z) = new Outer();")]
        [DataRow("(IEquatable<Dto> x, int y) = new Other(1);")]
        [DataRow("Dto[] s = { p }; IEquatable<Dto>[] a = [..s];")]
        [DataRow("System.Collections.Generic.List<Dto> s = null; System.Collections.Generic.List<IEquatable<Dto>> a = [..s];")]
        [DataRow("Dto[] s = { p }; System.Collections.Generic.IEnumerable<IEquatable<Dto>> a = [..s];")]
        [DataRow("IEquatable<Dto>[] a = [p];")]
        [DataRow("(Dto, int)? t = null; (IEquatable<Dto>, int)? u = t;")]
        [DataRow("(Dto, int) t = (p, 1); (IEquatable<Dto>, int)? u = t;")]
        [DataRow("(Dto, int)? t = null; var u = ((IEquatable<Dto>, int))t;")]
        [DataRow("Dto[] a = { p }; System.Collections.Generic.IList<IEquatable<Dto>> l = a;")]
        [DataRow("Dto[] a = { p }; System.Collections.Generic.ICollection<IEquatable<Dto>> l = a;")]
        [DataRow("Dto[] a = { p }; var l = (System.Collections.Generic.IList<IEquatable<Dto>>)a;")]
        [DataRow("Dto[] a = { p }; var l = a as System.Collections.Generic.IList<IEquatable<Dto>>;")]
        [DataRow("Dto[] a = { p }; G.Sub<System.Collections.Generic.IList<IEquatable<Dto>>, Dto[]>(a);")]
        [DataRow("Dto[][] a = null; System.Collections.Generic.IList<IEquatable<Dto>[]> l = a;")]
        [DataRow("Action<IEquatable<Dto>> f = null; Action<Dto> g = f;")]
        [DataRow("Second s = null; ISource<IEquatable<Dto>> i = s;")]
        [DataRow("G.Read(p);")]
        [DataRow("Dto other = null; IEquatable<Dto> x = p ?? other;")]
        [DataRow("Dto other = null; IEquatable<Dto> x = p != null ? p : other;")]
        [DataRow("IEquatable<Dto> x = null; x ??= p;")]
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
        [DataRow("string s = nameof(Box<Dto>) + nameof(Box<Dto>.Count);")]
        [DataRow("Dto[] a = { p }; System.Collections.Generic.IList<Dto> l = a; System.Collections.Generic.IList<object> o = a;")]
        [DataRow("(Dto, int) t = (p, 1); (Dto, int)? u = t; (object, int)? v = t;")]
        [DataRow("System.Collections.Generic.IList<Dto> l = null; bool b = l is System.Collections.Generic.IList<IEquatable<Dto>>; var x = l as System.Collections.Generic.IList<IEquatable<Dto>>;")]
        [DataRow("Exact e = null; ISource<IEquatable<Dto>> i = e;")]
        [DataRow("Label label = null; string s = label + p; s = label + p + \"a\";")]
        [DataRow("Sum sum = null; sum += p;")]
        [DataRow("Second s = null; ISource<object> i = s; ISource<Dto> j = s;")]
        [DataRow("(object x, int y) = new Parts(); (Dto z, _) = new Parts(); foreach (var (a, b) in new Parts[1]) { }")]
        [DataRow("Dto[] s = { p }; Dto[] a = [..s, p]; object[] o = [..s]; System.Collections.Generic.List<Dto> l = [..s];")]
        [DataRow("var l = new System.Collections.Generic.List<Dto> { p }; l.Add(p); System.Collections.Generic.IEnumerable<Dto> all = l; System.Collections.Generic.IEnumerable<object> o = l; foreach (var x in l) { }")]
        [DataRow("Action<object> f = null; Action<Dto> g = f; Func<object, Dto> h = null; Func<Dto, object> k = h;")]
        [DataRow("object o = p; bool b = ((object)p).Equals(o); System.Collections.Generic.IEnumerable<Dto> all = new[] { p };")]
        public void SupportedUses_HaveNoError(string statement)
        {
            Assert.AreEqual(
                string.Empty,
                string.Join("\n", GetErrors(Dto + Generics + "public class Probe { [System.Diagnostics.Conditional(\"DROPPED\")] static void Off(string s) { } public void Body(Dto p) {\n" + statement + " } }")));
        }

        /// <summary>
        /// NScript has no LINQ, so this declares what it uses. The check only needs the C# compilation.
        /// </summary>
        [DataTestMethod]
        [DataRow("async Promise<Dto> Load() { var x = await Load(); return x with { Age = 2 }; } Promise<Dto> t = Load();", 0)]
        [DataRow("async Promise<IEquatable<Dto>> Load() { await Load(); return p; } var t = Load();", 1)]
        [DataRow("List<Dto> l = new List<Dto> { p }.Where(x => x.Age > 1).Select(x => x with { Age = 2 }).ToList();", 0)]
        [DataRow("var l = from x in new[] { p } where x == p orderby x.Name select new { x, x.Age }; var g = new[] { p }.GroupBy(x => x.Name).ToDictionary(x => x.Key, x => x.First());", 0)]
        [DataRow("var l = new[] { p }.Select(x => (IEquatable<Dto>)x).ToList();", 1)]
        public void AsyncAndLinq_AreChecked(string statement, int errors)
        {
            const string Linq = @"
public interface IGrouping<out K, out T> : IEnumerable<T> { K Key { get; } }
public static class Enumerable
{
    public static IEnumerable<T> Where<T>(this IEnumerable<T> s, Func<T, bool> f) => null;
    public static IEnumerable<R> Select<T, R>(this IEnumerable<T> s, Func<T, R> f) => null;
    public static IEnumerable<T> OrderBy<T, K>(this IEnumerable<T> s, Func<T, K> f) => null;
    public static IEnumerable<IGrouping<K, T>> GroupBy<T, K>(this IEnumerable<T> s, Func<T, K> f) => null;
    public static Dictionary<K, V> ToDictionary<T, K, V>(this IEnumerable<T> s, Func<T, K> k, Func<T, V> v) => null;
    public static T First<T>(this IEnumerable<T> s) => default;
    public static List<T> ToList<T>(this IEnumerable<T> s) => null;
}
";
            var found = GetErrors("using System.Collections.Generic;\n" + Dto + Linq + "public class Probe { public void Body(Dto p) { " + statement + " } }");

            Assert.AreEqual(errors, found.Length, string.Join("\n", found));
        }

        /// <summary>
        /// Interfaces whose conversions lead back to themselves, or to ever larger types. A stack
        /// overflow here ends the test process.
        /// </summary>
        [DataTestMethod]
        [DataRow("interface I<T> { } class A : I<I<A>> { static void F(A a) { var x = (I<A>)a; } }")]
        [DataRow("interface I<T> { } class A : I<I<A>> { static bool F(A a) => a is I<A>; }")]
        [DataRow("interface I<T> { } class A { static object F<T>(T a) where T : I<I<T>> => (I<T>)a; }")]
        [DataRow("interface I<out T> { } class N<T> : I<I<N<N<T>>>> { static object F(N<T> a) => (I<N<T>>)a; }")]
        [DataRow("interface I<in T> { } class A : I<I<A>> { static object F(A a) => (I<A>)a; }")]
        [DataRow("interface I<in T> { } class N<T> : I<I<N<N<T>>>> { static object F(N<T> a) => (I<N<T>>)a; }")]
        public void RecursiveInterfaces_AreChecked(string source)
        {
            Assert.AreEqual(string.Empty, string.Join("\n", GetErrors(Dto + source)));
        }

        /// <summary>
        /// Each of the types converts to the target in many ways. Following every path would take minutes.
        /// </summary>
        [TestMethod]
        [Timeout(60000)]
        public void WideRecursiveInterfaces_AreCheckedInTime()
        {
            Assert.AreEqual(string.Empty, string.Join("\n", GetErrors(Dto + GetWideInterfaces(12, "object"))));
        }

        /// <summary>
        /// The shortest way to the record is within the depth limit; the search also meets the same
        /// types on longer ways.
        /// </summary>
        [TestMethod]
        [Timeout(60000)]
        public void WideRecursiveInterfaces_StillFindARecord()
        {
            var error = GetErrors(Dto + GetWideInterfaces(12, "IEquatable<Dto>", ", I<Dto>")).Single();

            StringAssert.EndsWith(error, "does not support 'IEquatable<Dto>' yet.");
        }

        /// <summary>
        /// The types grow at every level, so no conversion repeats. Following all of them would take minutes.
        /// </summary>
        [TestMethod]
        [Timeout(60000)]
        public void WideGrowingInterfaces_AreCheckedInTime()
        {
            var names = Enumerable.Range(0, 6).Select(index => "M" + index).ToList();
            var source = "interface I<out T> { }\n"
                + string.Concat(names.Select(name => $"class {name}<T> {{ }}\n"))
                + $"class N<T> : {string.Join(", ", names.Select(name => $"I<N<{name}<T>>>"))} {{ }}\n"
                + "class Use { static void F(N<int> a) { I<I<I<I<I<I<I<I<object>>>>>>>> x = a; } }";

            Assert.AreEqual(string.Empty, string.Join("\n", GetErrors(Dto + source)));
        }

        private static string GetWideInterfaces(int count, string innermost, string last = "")
        {
            var names = Enumerable.Range(0, count).Select(index => "C" + index).ToList();
            var bases = string.Join(", ", names.Select(name => $"I<{name}>")) + last;
            var target = string.Concat(Enumerable.Repeat("I<", 8)) + innermost + new string('>', 8);
            return "interface I<out T> { }\n"
                + string.Concat(names.Select(name => $"class {name} : {bases} {{ }}\n"))
                + $"class Use {{ static void F(C0 c) {{ {target} x = c; }} }}";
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