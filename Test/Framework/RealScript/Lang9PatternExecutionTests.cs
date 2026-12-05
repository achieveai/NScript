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
            TestBoxedConstants();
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
            Console.WriteLine("reassign:" + ClearBoxed(1) + " " + ClearBoxed(2) + " " + ClearBoxed(null));
        }

        // PR #172: a constant pattern matches a box only of the constant's own type.
        private static void TestBoxedConstants()
        {
            ushort us = 7;
            ulong ul = 7;
            Shade shade = Shade.Green;
            object int1 = 1, long1 = 1L, int7 = 7, long7 = 7L, usVar = us, usConst = (ushort)7, ulVar = ul, shadeVar = shade;
            Console.WriteLine("boxed:" + IsOne(int1) + IsOne(long1)
                + " " + IsUShort7(int7) + IsUShort7(usVar) + IsUShort7(usConst)
                + " " + IsULong7(long7) + IsULong7(ulVar)
                + " " + IsGreen(int1) + IsGreen(shadeVar));

            // A null pattern on a type parameter has no constant type (review 5): it must not crash Stage 1.
            Console.WriteLine("generic null:" + IsNullOf<string>(null) + IsNullOf("a") + IsNullOf(3) + IsNullOf<int?>(null));
            // An object scrutinee: a boxed int 1 must not take an enum arm of value 1 (review 5).
            Console.WriteLine("enum switch:" + GreenArm(int1) + GreenArm(shadeVar));
        }

        private static string IsOne(object o) => o is 1 ? "y" : "n";

        private static string IsNullOf<T>(T value) => value is null ? "y" : "n";

        private static string GreenArm(object o) => o switch { Shade.Green => "g", _ => "-" };

        private static string IsUShort7(object o) => o is (ushort)7 ? "y" : "n";

        private static string IsULong7(object o) => o is 7UL ? "y" : "n";

        private static string IsGreen(object o) => o is Shade.Green ? "y" : "n";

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

        // The guard clears o; the saved box of 1 still matches `1 when g`.
        private static string ClearBoxed(object o) => o switch
        {
            var v when (o = null) != null => "never",
            null => "null",
            1 when calls >= 0 => "one",
            _ => "object"
        };

        private static string GuardedCall(int x) => Counted(x) switch { 1 when x > 1 => "one", var y when y > 2 => "big", 2 => "two", _ => "other" };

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

    /// <summary>
    /// An unnamed <c>object _ when g</c> as an old Stage 1 wrote it: LegacyPatternTests clears
    /// RejectsNull, which old DLLs read as false, in this AST before converting it.
    /// </summary>
    public static class LegacyGuardTests
    {
        public static void Main()
        {
            Console.WriteLine("legacy:" + ObjectDiscard(null) + " " + ObjectDiscard(3));
        }

        private static bool Yes() => true;

        private static string ObjectDiscard(object o) => o switch { object _ when Yes() => "guard", _ => "fallback" };
    }

    // Read by LegacyPatternTests with the constant casts removed, as in a library compiled before PR #172.
    public static class LegacyConstantTests
    {
        private enum Level
        {
            Low,
            High,
        }

        public static void Main()
        {
            object one = 1;
            int raw = 1;
            object text = "a";
            Console.WriteLine("legacyconst:" + (one is 1 ? "y" : "n") + (one is Level.High ? "y" : "n") + (one switch { Level.High => "y", _ => "n" }) + (raw is 1 ? "y" : "n") + (text is "a" ? "y" : "n"));
        }
    }
}
