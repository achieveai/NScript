//-----------------------------------------------------------------------
// <copyright file="PatternBoxTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// One rule for patterns on boxes (PR #178 review): a type test needs a box of the type, a constant
    /// or relational compares the value in a box of its type (or a raw JS value), a match binds the
    /// unboxed value, and array searches and SetValue follow .NET. Expected values are .NET 8's, except
    /// that `+` prints an enum as its number.
    /// </summary>
    public static class PatternBoxTests
    {
        public enum E { Zero, One, Two }

        public class Base { }

        public class Derived : Base { }

        private static void W(string s) => Console.WriteLine(s);
        private static int IndexOfA(Array a, object x) => a.IndexOf(x);
        private static bool ContainsA(Array a, object x) => a.Contains(x);
        private static void SetA(Array a, int i, object v) => a.SetValue(v, i);
        private static string Y(bool b) => b ? "y" : "n";
        private static void T(string n, Func<string> f) { try { W(n + " " + f()); } catch (Exception e) { W(n + " threw " + e.Message); } }
        private static string Rel(object o) => o switch { > 5 => "big", int => "int", _ => "-" };
        private static string RelS(object o) { switch (o) { case > 5: return "big"; case int: return "int"; default: return "-"; } }
        private static string CondArm(bool f) => (f ? new Derived() : new Base()) switch { Derived => "d", _ => "b" };
        private static string CondIs(bool f) => (f ? new Derived() : new Base()) is Derived ? "d" : "b";
        private static string Gen<T>(object o) => o switch { T => "T", _ => "-" };
        private static string GenIs<T>(object o) => o is T t ? "T" + t : "-";
        private static string GenT<T>(T t) => t is int i ? "i" + (i + 1) : t is string s ? "s" + s : t is E e ? "e" + (int)e : "-";
        private static string GenSw<T>(T t) => t switch { 1 => "one", int => "int", _ => "-" };
        private static string BindArm(object o) => o switch { E x => "E" + ((int)x + 1), int k => "i" + (k * 2), _ => "-" };
        private static string BindCase(object o) { switch (o) { case E x when x == E.Two: return "two"; case int k: return "i" + (k + 1); default: return "-"; } }
        private static string NanArm(object o) => o switch { double.NaN => "nan", double => "d", _ => "-" };
        private static string Many(object o) { switch (o) { case 1: return "1"; case E.One: return "E1"; case "1": return "s"; default: return "-"; } }
        public static void Main()
        {
            T("rel", () => Rel("7") + " " + Rel(7) + " " + Rel(3) + " " + Rel(7L) + " " + Rel(E.Two));
            T("rels", () => RelS("7") + " " + RelS(7) + " " + RelS(3) + " " + RelS(7L));
            object e2 = E.Two, i2 = 2;
            T("relenum", () => Y(e2 is > E.One) + Y(i2 is > E.One) + Y(e2 is > 1));
            T("cond", () => CondArm(false) + CondArm(true) + CondIs(false) + CondIs(true));
            T("gen", () => Gen<string>("x") + Gen<string>(1) + Gen<int>(1) + Gen<E>(E.One) + Gen<int>(E.One) + Gen<Base>(new Derived()) + Gen<Base>(null));
            T("genis", () => GenIs<int>(4) + " " + GenIs<E>(E.Two) + " " + GenIs<string>("s") + " " + GenIs<int>("s"));
            T("gent", () => GenT(4) + GenT("x") + GenT(E.Two) + GenT(2L) + " " + GenSw(1) + GenSw(2) + GenSw(E.One));
            T("parse", () => (int)(E)Enum.Parse(typeof(E), "Two") + Y((E)Enum.Parse(typeof(E), "One") == E.One) + Y(Enum.Parse(typeof(E), "One") is E));
            object z = E.Zero, i50 = 50;
            T("bind", () => Y(z is E e && e == E.Zero) + " " + (i50 is int n ? n + 1 : 0) + " " + BindArm(E.One) + BindArm(4) + " " + BindCase(E.Two) + BindCase(E.One) + BindCase(6));
            object nan = double.NaN, zero = 0.0;
            T("nan", () => Y(nan is double.NaN) + Y(zero is double.NaN) + " " + NanArm(nan) + NanArm(zero) + NanArm(1));
            T("many", () => Many(1) + Many(E.One) + Many("1") + Many(1L));
            object[] a = { null, "x", E.One, 5 };
            T("arr", () => IndexOfA(a, null) + " " + IndexOfA(a, "x") + " " + IndexOfA(a, E.One) + " " + IndexOfA(a, 5) + " " + Y(ContainsA(a, null)) + Y(ContainsA(a, "y")) + Y(ContainsA(a, E.Two)));
            var ea = new E[] { E.Zero, E.Two };
            var ia = new int[] { 3, 5 };
            T("arrv", () => IndexOfA(ea, E.Two) + " " + IndexOfA(ea, 2) + " " + IndexOfA(ia, 5) + " " + IndexOfA(ia, null) + " " + IndexOfA(ia, "5"));
            var nums = new int[] { 5, 6 };
            var objs = new object[] { 1 };
            T("setnull", () => { SetA(nums, 0, null); SetA(objs, 0, null); return nums[0] + " " + (objs[0] == null ? "null" : "x"); });
            T("setbad", () => { var r = ""; try { SetA(nums, 1, "bad"); r = "no"; } catch (InvalidCastException) { r = "ice"; } return r + " " + nums[1]; });
            T("setok", () => { SetA(nums, 1, 9); SetA(ea, 0, E.One); return nums[1] + " " + (int)ea[0]; });
            var fs = new Func<string>[3]; var count = 0;
            try { throw new Exception("m"); } catch (Exception ex) { for (int k = 0; k < 2; k++) { fs[count++] = () => ex.Message + k; } }
            try { throw new Exception("f"); } catch (Exception ex) when (ex.Message == "f") { foreach (var q in new[] { 1 }) { fs[count++] = () => ex.Message + q; } }
            T("catchloop", () => { var s = ""; for (int j = 0; j < count; j++) s += fs[j]() + ","; return s; });
        }
    }
}
