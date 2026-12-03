//-----------------------------------------------------------------------
// <copyright file="Lang9PatternExecutionTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// V8 runtime execution coverage for the C# 9-10 pattern-matching family.
    /// Mirrors the harness shape of <c>Lang8FeatureExecutionTests</c>: a single
    /// <c>Main()</c> drives feature-specific helpers whose <c>Console.WriteLine</c>
    /// output is captured by <c>JsConsole</c> and snapshot-compared.
    ///
    /// Output convention: helpers emit string tokens (e.g. "rel:y" / "rel:n")
    /// so the snapshot stays stable regardless of <c>bool.ToString()</c>
    /// casing differences between .NET and the JS runtime.
    /// </summary>
    public class Lang9PatternExecutionTests
    {
        public static void Main()
        {
            TestRelationalPattern();
            TestRelationalLeGePattern();
            TestBinaryAndPattern();
            TestBinaryOrPattern();
            TestNegatedPattern();
            TestSwitchRelationalArm();
            TestSwitchDeclarationArm();
            TestTypeTestPattern();
            TestSwitchNoMatchingArm();
            TestSwitchEnumNoMatchingArm();
            TestSwitchScrutineeEvaluatedOnce();
            TestSwitchConstantArmGuard();
            TestSameTypeDeclarationPattern();
            TestSwitchGuardReassignsScrutinee();
            TestSwitchArmGuards();
            TestTypePattern();
        }

        private static void TestRelationalPattern()
        {
            int x = 10;
            Console.WriteLine(x is > 5 ? "rel:y" : "rel:n");
            Console.WriteLine(x is > 50 ? "rel:y" : "rel:n");
        }

        // Each relational operator (`<`, `<=`, `>`, `>=`) lowers to a distinct
        // JS binary expression in `PatternMatcher.LowerToCondition`; the
        // boundary cases below would catch an off-by-one swap between
        // inclusive and exclusive forms.
        private static void TestRelationalLeGePattern()
        {
            int x = 10;
            Console.WriteLine(x is <= 10 ? "le:y" : "le:n");
            Console.WriteLine(x is <= 9 ? "le:y" : "le:n");
            Console.WriteLine(x is >= 10 ? "ge:y" : "ge:n");
            Console.WriteLine(x is >= 11 ? "ge:y" : "ge:n");
        }

        private static void TestBinaryAndPattern()
        {
            int a = 50;
            Console.WriteLine(a is > 0 and < 100 ? "and:y" : "and:n");
            int b = 150;
            Console.WriteLine(b is > 0 and < 100 ? "and:y" : "and:n");
        }

        private static void TestBinaryOrPattern()
        {
            int a = -5;
            Console.WriteLine(a is < 0 or > 100 ? "or:y" : "or:n");
            int b = 50;
            Console.WriteLine(b is < 0 or > 100 ? "or:y" : "or:n");
        }

        private static void TestNegatedPattern()
        {
            int a = 42;
            Console.WriteLine(a is not 42 ? "not:y" : "not:n");
            int b = 43;
            Console.WriteLine(b is not 42 ? "not:y" : "not:n");
        }

        // NOTE: `ParenthesizedPattern` against a boxed (`object`) scrutinee
        // (the shape covered by the existing `Lang10Features.cs::
        // ParenthesizedConstantPattern` compile-only fixture) currently
        // mismatches at runtime — `object o = 5; o is (5)` evaluates to
        // false through V8. Tracked as a runtime gap in
        // `docs/language/csharp9-13-status.md`; no runtime coverage emitted
        // here until the lowering is corrected.

        private static void TestSwitchRelationalArm()
        {
            Console.WriteLine(Sign(-10));
            Console.WriteLine(Sign(0));
            Console.WriteLine(Sign(10));
        }

        private static int Sign(int x) => x switch
        {
            < 0 => -1,
            0 => 0,
            _ => 1
        };

        // Declaration patterns inside switch-expression arms exercise scope
        // resolution for the pattern-bound local (`s`/`d`/`b`): the local's
        // syntactic `ScopeDesignator` is the arm syntax, which is NOT itself
        // pushed as a block scope. The Stage-1 `GetLocalVariable` walks up to
        // the nearest enclosing block so the local is hoisted to the enclosing
        // method body — its natural JS binding site for the inline
        // `(local = AsType(T, scrutinee)) != null` test emitted by
        // `PatternMatcher.LowerDeclarationPattern`.
        private static void TestSwitchDeclarationArm()
        {
            Console.WriteLine(Describe("hello"));
            Console.WriteLine(Describe(42));
            Console.WriteLine(Describe(true));
            Console.WriteLine(Describe(null));
        }

        private static string Describe(object o) => o switch
        {
            string s => "s:" + s,
            int i => "i:" + i.ToString(),
            bool b => "b:" + (b ? "t" : "f"),
            null => "null",
            _ => "?"
        };

        private static void TestTypeTestPattern()
        {
            BaseClass d = new Derived();
            Console.WriteLine(d is Derived ? "type:y" : "type:n");
            BaseClass b = new BaseClass();
            Console.WriteLine(b is Derived ? "type:y" : "type:n");
        }

        // #166: without a matching arm a switch expression throws, as on .NET; it must not give null.
        private static void TestSwitchNoMatchingArm()
        {
            Console.WriteLine("switch:" + Run(() => Name(1)));
            Console.WriteLine("switch:" + Run(() => Name(3)));
        }

        private static string Name(int x) => x switch { 1 => "one", 2 => "two" };

        private enum Shade
        {
            Red,
            Green,
        }

        private static void TestSwitchEnumNoMatchingArm()
        {
            var unnamed = (Shade)5;
            Console.WriteLine("enum:" + Run(() => ShadeName(Shade.Green)));
            Console.WriteLine("enum:" + Run(() => ShadeName(unnamed)));
        }

        private static string ShadeName(Shade shade) => shade switch { Shade.Red => "red", Shade.Green => "green" };

        private static int calls;

        private static void TestSwitchScrutineeEvaluatedOnce()
        {
            calls = 0;
            Console.WriteLine("nested:" + Run(() => Nested(1, 1)) + " calls:" + calls);
            calls = 0;
            Console.WriteLine("nested:" + Run(() => Nested(1, 9)) + " calls:" + calls);
            calls = 0;
            Console.WriteLine("nested:" + Run(() => Nested(9, 1)) + " calls:" + calls);
        }

        private static string Nested(int outer, int inner) => Counted(outer) switch
        {
            1 => inner switch { 1 => "a", 2 => "b" },
            2 => "c"
        };

        private static int Counted(int x)
        {
            calls++;
            return x;
        }

        // PR #172: a constant arm keeps its `when` clause.
        private static void TestSwitchConstantArmGuard()
        {
            Console.WriteLine("guard:" + Guarded(1, true, false) + " " + Guarded(1, false, true) + " " + Guarded(1, false, false)
                + " " + Guarded(2, true, true));
            Console.WriteLine("guard:" + Run(() => OnlyGuarded(1)) + " " + Run(() => OnlyGuarded(0)));
            Console.WriteLine("guard:" + GuardedNull(null, true) + " " + GuardedNull(null, false) + " " + GuardedNull("x", true));
            Console.WriteLine("guard:" + GuardedEnum(Shade.Green, true) + " " + GuardedEnum(Shade.Green, false));
            Console.WriteLine("guard:" + GuardedText("a", true) + " " + GuardedText("a", false));
        }

        private static string Guarded(int x, bool a, bool b) => x switch
        {
            1 when a || b => "guarded",
            1 => "plain",
            _ => "other"
        };

        private static string OnlyGuarded(int x) => x switch { 1 when x > 1 => "42", 0 when x < 1 => "zero" };

        private static string GuardedNull(object o, bool a) => o switch { null when a => "null", _ => "other" };

        private static string GuardedEnum(Shade shade, bool a) => shade switch { Shade.Green when a => "green", _ => "other" };

        private static string GuardedText(string s, bool a) => s switch { "a" when a => "a", _ => "other" };

        // PR #172: an explicit type does not match null, even when it is the static type; `var` does.
        private static void TestSameTypeDeclarationPattern()
        {
            Console.WriteLine("same:" + Run(() => OnlyString("x")) + " " + Run(() => OnlyString("")) + "." + Run(() => OnlyString(null)));
            Console.WriteLine("same:" + NullArm("x") + " " + NullArm(null));
            Console.WriteLine("same:" + VarArm("x") + " " + VarArm(null));
            Console.WriteLine("same:" + WhenArm("x") + " " + WhenArm(null));
            Console.WriteLine("same:" + ClassArm(new Derived()) + " " + ClassArm(null));
            Console.WriteLine("same:" + IntArm(0) + " " + IntArm(3));
            Console.WriteLine("same:" + GenericArm<string>("x") + " " + GenericArm<string>(null) + " " + GenericArm<int>(0));
            Console.WriteLine("is:" + IsString("x") + " " + IsString("") + " " + IsString(null) + " " + IsNotString("x") + " " + IsNotString(null));
            Console.WriteLine("is:" + IsVar("x") + " " + IsVar(null) + " " + IsInt(0));
            Console.WriteLine("is:" + IsShort("x") + " " + IsShort("xxx") + " " + IsShort(null));
        }

        private static string OnlyString(string s) => s switch { string t => t };

        private static string NullArm(string s) => s switch { string t => "s:" + t, null => "null" };

        private static string VarArm(string s) => s switch { var t => t == null ? "var:null" : "var:" + t };

        private static string WhenArm(string s) => s switch { string t when t.Length == 1 => "one", _ => "other" };

        private static string ClassArm(Derived d) => d switch { Derived e => e == d ? "derived" : "wrong", _ => "null" };

        private static string IntArm(int x) => x switch { int y => "int:" + y };

        private static string GenericArm<T>(T x) => x switch { T y => "T", _ => "null" };

        private static string IsString(string s) => s is string t && t == s ? "y" : "n";

        private static string IsNotString(string s) => s is not string t ? "y" : t;

        private static string IsVar(string s) => s is var t && t == s ? "y" : "n";

        private static string IsInt(int x) => x is int y && y == x ? "y" : "n";

        private static string IsShort(string s) => s is string t and not "xxx" ? t : "n";

        // PR #172: a guard that reassigns the scrutinee variable must not change which later arm matches.
        private static void TestSwitchGuardReassignsScrutinee()
        {
            Console.WriteLine("reassign:" + ReassignLocal() + " " + ReassignParameter(1) + " " + ReassignCaptured(1));
            calls = 0;
            Console.WriteLine("reassign:" + GuardedCall(2) + " calls:" + calls);
        }

        private static string ReassignLocal()
        {
            int x = 1;
            string rv = x switch
            {
                var v when (x = 2) == 0 => "never",
                2 => "two",
                1 => "one",
                _ => "other"
            };
            return rv + x;
        }

        private static string ReassignParameter(int x) => x switch
        {
            1 when (x = 2) == 0 => "never",
            2 => "two",
            int y => "y" + y
        };

        private static string ReassignCaptured(int x)
        {
            Func<bool> set = () => { x = 2; return false; };
            return x switch { int y when set() => "never", 2 => "two", _ => "other" + x };
        }

        private static string GuardedCall(int x) => Counted(x) switch { 1 when x > 1 => "one", var y when y > 2 => "big", 2 => "two", _ => "other" };

        // A guard is kept on every kind of arm, not only on constants and declarations.
        private static void TestSwitchArmGuards()
        {
            Console.WriteLine("arm:" + GuardedArm(7, true) + " " + GuardedArm(7, false) + " " + GuardedArm(2, true)
                + " " + GuardedArm(2, false) + " " + GuardedArm(1, false) + " " + GuardedArm(3, true) + " " + GuardedArm(3, false));
            Console.WriteLine("arm:" + GuardedNotNull("x", true) + " " + GuardedNotNull("x", false) + " " + GuardedNotNull(null, true));
            Console.WriteLine("arm:" + GuardedCapture("x") + " " + GuardedCapture("xx") + " " + GuardedCapture("no") + " " + GuardedCapture(null));
            Console.WriteLine("arm:" + GuardedReassign(3));
            calls = 0;
            Console.WriteLine("arm:" + (Counted(6) switch { > 5 when calls > 1 => "twice", > 5 => "once", _ => "none" }) + calls);
        }

        private static string GuardedArm(int x, bool g) => x switch
        {
            > 5 when g => "big",
            1 or 2 when g => "low",
            _ when !g => "off",
            _ => "other"
        };

        private static string GuardedNotNull(string s, bool g) => s switch { not null when g => "text", null => "null", _ => "other" };

        private static string GuardedCapture(string s) => s switch { string t and not "no" when t.Length < 2 => t, _ => "other" };

        private static string GuardedReassign(int x) => x switch { > 0 when (x = -1) == 5 => "never", > 0 => "still", _ => "lost" };

        // `T =>` and `T or U` test the type and bind nothing.
        private static void TestTypePattern()
        {
            Console.WriteLine("typepattern:" + TypeArm("x") + " " + TypeArm(5) + " " + TypeArm(new Derived()) + " "
                + TypeArm(new BaseClass()) + " " + TypeArm(null) + " " + TypeArm(true));
            Console.WriteLine("typepattern:" + TypeArmGuard("x", true) + " " + TypeArmGuard("x", false) + " " + TypeArmGuard(null, true)
                + " " + ObjectArmGuard("x", true) + " " + ObjectArmGuard(null, true));
            Console.WriteLine("typepattern:" + SameType(new Derived()) + " " + SameType(null) + " " + SameObject("x") + " " + SameObject(null)
                + " " + SameValue(0) + " " + SameGeneric("x") + " " + SameGeneric<string>(null));
            Console.WriteLine("typepattern:" + EitherType("x") + " " + EitherType(5) + " " + EitherType(new Derived()) + " " + EitherType(null));
            Console.WriteLine("typepattern:" + NotType("x") + " " + NotType(5) + " " + NotType(null) + " " + Discarded("x") + " " + Discarded(null));
            Console.WriteLine("typepattern:" + TextIsObject("x") + " " + TextIsObject(null) + " " + NumberIsObject(0) + " " + NotObject("x") + " " + NotObject(null));
            Console.WriteLine("typepattern:" + NestedType(new One()) + " " + NestedType(new Two()) + " " + NestedType(null));
        }

        private static string TypeArm(object o) => o switch
        {
            string => "string",
            int => "int",
            Derived => "derived",
            BaseClass => "base",
            null => "null",
            _ => "other"
        };

        private static string TypeArmGuard(object o, bool g) => o switch { string when g => "string", _ => "other" };

        private static string ObjectArmGuard(string s, bool g) => s switch { object when g => "object", _ => "other" };

        private static string SameType(Derived d) => d switch { Derived => "derived", _ => "null" };

        private static string SameObject(object o) => o switch { object => "object", _ => "null" };

        private static string SameValue(int x) => x switch { int => "int" };

        private static string SameGeneric<T>(T x) => x switch { T => "T", _ => "null" };

        private static string EitherType(object o) => o is string or BaseClass ? "y" : "n";

        private static string NotType(object o) => o is not string ? "y" : "n";

        private static string Discarded(string s) => s switch { string _ => "text", _ => "null" };

        private static string TextIsObject(string s) => s switch { object => "object", _ => "null" };

        private static string NumberIsObject(int x) => x switch { object => "object" };

        private static string NotObject(string s) => s is not object ? "y" : "n";

        // Two nested types with one name are two types.
        private static string NestedType(First.Options o) => o switch { Second.Options => "second", First.Options => "first", _ => "null" };

        private class First
        {
            public interface Options { }
        }

        private class Second
        {
            public interface Options : First.Options { }
        }

        private class One : First.Options { }

        private class Two : Second.Options { }

        private static string Run(Func<string> f)
        {
            try
            {
                return f();
            }
            catch (Exception e)
            {
                return e is InvalidOperationException ? "throws" : "other";
            }
        }

        private class BaseClass { }

        private class Derived : BaseClass { }
    }
}
