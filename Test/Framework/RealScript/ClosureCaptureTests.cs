//-----------------------------------------------------------------------
// <copyright file="ClosureCaptureTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// A lambda captures the variable of one run of its block, as in C#: each run of a loop
    /// body, and each catch, has a variable of its own (N10). Expected values are .NET 8's.
    /// </summary>
    public static class ClosureCaptureTests
    {
        private static System.Collections.Generic.List<Func<int>> fs = new System.Collections.Generic.List<Func<int>>();

        public static void Main()
        {
            foreach (var x in A()) fs.Add(() => x); Check("foreach array", "123");
            var l = new System.Collections.Generic.List<int>(); l.Add(1); l.Add(2); l.Add(3);
            foreach (var x in l) fs.Add(() => x); Check("foreach List", "123");
            foreach (var x in new Three()) fs.Add(() => x); Check("foreach custom", "123");
            foreach (var x in A()) { var y = x * 2; fs.Add(() => y); } Check("foreach body local", "246");
            for (int i = 0; i < 3; i++) { int c = i; fs.Add(() => c); } Check("for copied local", "012");
            for (int i = 0; i < 3; i++) fs.Add(() => i); Check("for variable is shared", "333");
            int n = 0; while (n < 3) { int c = n++; fs.Add(() => c); } Check("while local", "012");
            n = 0; do { int c = n++; fs.Add(() => c); } while (n < 3); Check("do local", "012");
            foreach (var x in A()) foreach (var y in A()) if (y < 3) fs.Add(() => x * 10 + y); Check("nested foreach", "111221223132");
            for (int i = 0; i < 2; i++) { int o = i; for (int j = 0; j < 2; j++) { int q = j; fs.Add(() => o * 10 + q); } } Check("nested for", "011011".Length == 6 ? "011011" : "");
            foreach (var x in A()) { Func<int> f = () => x; var k = f(); fs.Add(() => 0); if (k != x) Console.WriteLine("run inside wrong"); } Check("run inside", "000");
            foreach (var x in A()) { if (x == 2) continue; fs.Add(() => x); } Check("continue", "13");
            foreach (var x in A()) { if (x == 3) break; fs.Add(() => x); } Check("break", "12");
            var r = Ret(); Console.WriteLine("return value " + r()); Check("return inside", "12");
            foreach (var x in A()) { try { fs.Add(() => x); if (x == 2) throw new Exception("e"); } catch (Exception) { int z = x * 10; fs.Add(() => z); } } Check("try/catch", "12203");
            foreach (var x in A()) { switch (x) { case 2: int z = x; fs.Add(() => z); break; default: int w = -x; fs.Add(() => w); break; } } Check("switch section", "-12-3");
            for (int i = 0; i < 3; i++) { int c = 0; Action add = () => c++; add(); add(); fs.Add(() => c); } Check("fresh counter", "222");
            foreach (var x in A()) { int L() => x; fs.Add(L); } Check("local function", "123");
            foreach (var x in A()) { Func<int, Func<int>> g = a => () => a + x; fs.Add(g(10)); } Check("nested lambda", "111213");
            { int c = 1; fs.Add(() => c); } { int c = 2; fs.Add(() => c); } Check("sibling blocks, no loop", "12");
            foreach (var x in A()) { if (x is int v && v > 0) fs.Add(() => v); } Check("pattern variable", "123");
            foreach (var x in A()) { Func<int> f = () => { var t = 0; foreach (var y in A()) { t += y * x; } return t; }; fs.Add(f); } Check("loop in lambda", "61218");
            Param(1); Param(2); Check("parameter", "12");
            for (int i = 0; i < 3; i++) { int u; if (i == 0) u = 5; else u = i; fs.Add(() => u); } Check("late init", "512");

            var ms = new System.Collections.Generic.List<Func<string>>();
            foreach (var x in A()) { try { Msg(x); } catch (Exception e) { ms.Add(() => e.Message); } }
            Console.WriteLine("captured catch variable " + ms[0]() + ms[1]() + ms[2]());
            foreach (var y in Get(out var z)) fs.Add(() => z + y); Check("out variable in collection", "8910");
            for (int i = F(out var q); i < 7; i++) fs.Add(() => q); Check("out variable in for", "55");
            foreach (var x in A()) { if (F(out var w) == 5) { w += x; fs.Add(() => w); } } Check("out variable in body", "678");
            foreach (var x in A()) { var t = (x, x * 2); fs.Add(() => t.Item2); } Check("tuple local", "246");
            foreach (var x in A()) { var (a, b) = (x, x * 2); fs.Add(() => a + b); } Check("deconstruction", "369");
            foreach (var x in A()) { int Outer() { int Inner() => x; return Inner(); } fs.Add(Outer); } Check("nested local functions", "123");
            foreach (var x in A()) { int Fact(int n) => n < 2 ? x : n * Fact(n - 1); fs.Add(() => Fact(3)); } Check("recursive local function", "61218");
            foreach (var x in A()) { var y = x switch { 1 => 10, var o => o * 2 }; fs.Add(() => y); } Check("switch expression", "1046");
            Func<int> late = null; foreach (var x in A()) { var old = late; late = () => x + (old == null ? 0 : old()); } fs.Add(late); Check("chain", "6");
            if (A().Length == 3) { int c = 4; fs.Add(() => c); } Check("if block", "4");
            int shared = 0; foreach (var x in A()) { fs.Add(() => shared); shared += x; } Check("outer local is shared", "666");
            { int s = 1; s++; Console.WriteLine("plain " + s); } { int s = 9; fs.Add(() => s); s = 8; } Check("same name, one captured", "8");
            Action rec = null; int depth = 0; rec = () => { int me = depth++; if (me < 2) rec(); fs.Add(() => me); }; rec(); Check("recursive lambda", "210");
            foreach (var kv in A()) { Action<int> act = v => { foreach (var u in A()) { if (u == v) fs.Add(() => u * 10 + kv); } }; act(kv); } Check("loop in lambda in loop", "112233");
            int st = 0; while (Step(ref st, out var v)) fs.Add(() => v); Check("while condition out var", "123");
            for (st = 0; Step(ref st, out var v);) fs.Add(() => v); Check("for condition out var", "123");
            st = 0; while (Step(ref st, out var v)) { if (v == 2) continue; fs.Add(() => v); } Check("while condition continue", "13");
            st = 0; while (Step(ref st, out var v)) { if (v == 3) break; fs.Add(() => v); } Check("while condition break", "12");
            st = 0; while (Box(ref st) is int v) fs.Add(() => v); Check("while condition pattern", "123");
            st = 0; while (Step(ref st, out var v)) { int w = v * 10; fs.Add(() => v + w); } Check("while condition and body", "112233");
            for (st = 0; Step(ref st, out var v); st += 0) fs.Add(() => v); Check("for condition with iterator", "123");
            st = 0; while (Step(ref st, out var v)) { int c = 0; Action inc = () => { c++; v += 100; }; inc(); fs.Add(() => v + c); } Check("while condition written by lambda", "102103104");
            st = 0; while (Step(ref st, out var v)) while (Step2(v, out var u)) fs.Add(() => v * 10 + u); Check("nested while", "112131");
            st = 0; while (Step(ref st, out var v)) { } fs.Add(() => st); Check("while condition, nothing captured", "4");
            st = 0; for (int i = 0; i < 3 && Step(ref st, out var v); i++) fs.Add(() => i * 10 + v); Check("for initializer and condition", "313233");
            new Toolbar().Build();
        }

        private static string Run()
        {
            var s = "";
            for (int k = 0; k < fs.Count; k++)
            {
                s += fs[k]();
            }

            fs = new System.Collections.Generic.List<Func<int>>();
            return s;
        }

        private static void Check(string name, string expected)
        {
            var got = Run();
            Console.WriteLine(name + " " + got + (got == expected ? "" : " want " + expected));
        }

        private static int[] A() => new int[] { 1, 2, 3 };

        private static void Param(int p) { fs.Add(() => p); }

        private static Func<int> Ret() { foreach (var x in A()) { if (x == 2) { fs.Add(() => x); return () => x; } fs.Add(() => x); } return null; }

        private static int[] Get(out int z) { z = 7; return A(); }

        private static int F(out int z) { z = 5; return 5; }

        private static int n2;

        private static bool Step(ref int k, out int v) { v = ++k; return k <= 3; }

        private static bool Step2(int v, out int u) { u = ++n2; if (n2 > 1) { n2 = 0; return false; } return true; }

        private static object Box(ref int k) => ++k <= 3 ? (object)k : null;

        private static string Msg(int x) { if (x > 0) throw new Exception("e" + x); return ""; }

        /// <summary>
        /// Issue #176: one button per name, made in a loop by an instance method. Each click lambda
        /// captures `this` and the run's name, and is passed to a call. Every button toggled "c".
        /// </summary>
        private class Toolbar
        {
            private readonly System.Collections.Generic.List<Action> clicks = new System.Collections.Generic.List<Action>();
            private string toggled = "";

            public void Build()
            {
                var names = new[] { "a", "b", "c" };
                for (var i = 0; i < names.Length; i++) { var name = names[i]; this.Button(name, () => this.Toggle(name)); }
                Console.WriteLine("toolbar for " + this.First() + " " + this.ClickAll());
                foreach (var name in names) this.Button(name, () => this.Toggle(name));
                Console.WriteLine("toolbar foreach " + this.First() + " " + this.ClickAll());
                var k = 0; while (k < names.Length) { var name = names[k++]; this.Button(name, () => this.Toggle(name)); }
                Console.WriteLine("toolbar while " + this.First() + " " + this.ClickAll());
            }

            private void Button(string key, Action click) => this.clicks.Add(click);

            private void Toggle(string key) => this.toggled += key;

            private string First()
            {
                this.toggled = "";
                this.clicks[0]();
                return this.toggled;
            }

            private string ClickAll()
            {
                this.toggled = "";
                for (var i = 0; i < this.clicks.Count; i++) this.clicks[i]();
                this.clicks.Clear();
                return this.toggled;
            }
        }

        private class Three : System.Collections.Generic.IEnumerable<int>
        {
            public System.Collections.Generic.IEnumerator<int> GetEnumerator() { var l = new System.Collections.Generic.List<int>(); l.Add(1); l.Add(2); l.Add(3); return l.GetEnumerator(); }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => this.GetEnumerator();
        }
    }
}
