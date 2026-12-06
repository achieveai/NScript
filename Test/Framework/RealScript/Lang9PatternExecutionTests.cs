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
            TestSwitchStatementGuards();
            TestSwitchStatementPatterns();
            TestSwitchStatementNull();
            TestSwitchStatementValueType();
            TestNestedDiscard();
            TestConstantAgainstBox();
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

        // A `case` label keeps its guard, and a guard that reassigns the switch variable changes no later label.
        private static void TestSwitchStatementGuards()
        {
            Console.WriteLine("stmt:" + CaseConstant(1, true) + " " + CaseConstant(1, false) + " " + CaseConstant(2, false));
            Console.WriteLine("stmt:" + CaseReassign(1));
            Console.WriteLine("stmt:" + CaseRelational(7, true) + " " + CaseRelational(1, true) + " " + CaseRelational(1, false)
                + " " + CaseRelational(-1, true) + " " + CaseRelational(3, true));
            Console.WriteLine("stmt:" + CaseDefaultFirst(1, true) + " " + CaseDefaultFirst(1, false) + " " + CaseDefaultFirst(2, false));
            Console.WriteLine("stmt:" + CaseEnum(Shade.Red, true) + " " + CaseEnum(Shade.Red, false) + " " + CaseEnum(Shade.Green, true));
            calls = 0;
            Console.WriteLine("stmt:" + CaseCall(5) + calls);
            Console.WriteLine("stmt:" + CaseInLoop(true) + " " + CaseInLoop(false));
        }

        private static string CaseConstant(int x, bool g)
        {
            switch (x)
            {
                case 1 when g:
                    return "one";
                case 2:
                    return "two";
                default:
                    return "other";
            }
        }

        private static string CaseReassign(int x)
        {
            switch (x)
            {
                case 1 when (x = 2) == 5:
                    return "never";
                case 2:
                    return "two";
                case int y when y == 1:
                    return "y1";
                default:
                    return "other";
            }
        }

        private static string CaseRelational(int x, bool g)
        {
            switch (x)
            {
                case > 5 when g:
                    return "big";
                case 1 or 2 when g:
                    return "low";
                case < 0:
                    return "negative";
                case var _ when !g:
                    return "off";
                default:
                    return "other";
            }
        }

        private static string CaseDefaultFirst(int x, bool g)
        {
            switch (x)
            {
                default:
                    return "other";
                case 1 when g:
                    return "one";
                case 2:
                    return "two";
            }
        }

        private static string CaseEnum(Shade shade, bool g)
        {
            switch (shade)
            {
                case Shade.Red when g:
                    return "guarded";
                case Shade.Red:
                    return "red";
                default:
                    return "other";
            }
        }

        private static string CaseCall(int x)
        {
            switch (Counted(x))
            {
                case > 3 when calls > 1:
                    return "twice";
                case > 3:
                    return "once";
                default:
                    return "other";
            }
        }

        private static string CaseInLoop(bool g)
        {
            string rv = "";
            for (int i = 0; i < 4; i++)
            {
                switch (i)
                {
                    case 1 when g:
                        continue;
                    case > 2:
                        rv += "x";
                        break;
                    default:
                        rv += i;
                        break;
                }
            }

            return rv;
        }

        // A label takes every pattern a switch arm takes.
        private static void TestSwitchStatementPatterns()
        {
            Console.WriteLine("stmt:" + CaseType("x") + " " + CaseType(new Derived()) + " " + CaseType(new BaseClass()) + " "
                + CaseType(null) + " " + CaseType(new object()));
            Console.WriteLine("stmt:" + CaseVar("x") + " " + CaseVar("") + " " + CaseVar(null));
            Console.WriteLine("stmt:" + CaseVarDiscard(1) + " " + CaseVarDiscard(2) + " " + CaseVarBeforeDefault(1) + " " + CaseVarBeforeDefault(2));
            Console.WriteLine("stmt:" + CaseBoxed(5, true) + " " + CaseBoxed(5, false) + " " + CaseBoxed(6, false) + " " + CaseBoxed("5x", true));
            Console.WriteLine("stmt:" + CaseInt(1) + " " + CaseInt(0) + " " + CaseInt(7));
            Console.WriteLine("stmt:" + CaseText("a") + " " + CaseText("abcd") + " " + CaseText("") + "." + CaseText(null));
        }

        private static string CaseType(object o)
        {
            switch (o)
            {
                case string:
                    return "string";
                case Derived:
                    return "derived";
                case BaseClass:
                    return "base";
                case null:
                    return "null";
                case not BaseClass:
                    return "other";
            }
        }

        private static string CaseVar(string s)
        {
            switch (s)
            {
                case "x":
                    return "x";
                case var t:
                    return t == null ? "var:null" : "var:" + t;
            }
        }

        private static string CaseVarDiscard(int x)
        {
            switch (x)
            {
                case 1:
                    return "one";
                case var _:
                    return "any";
            }
        }

        private static string CaseVarBeforeDefault(int x)
        {
            switch (x)
            {
                case 1:
                    return "one";
                case var _:
                    return "any";
                default:
                    return "default";
            }
        }

        private static string CaseBoxed(object o, bool g)
        {
            switch (o)
            {
                case 5 when g:
                    return "guarded";
                case 5:
                    return "five";
                case 6 or 7:
                    return "more";
                default:
                    return "other";
            }
        }

        private static string CaseInt(int x)
        {
            switch (x)
            {
                case 1:
                    return "one";
                case int y when y > 5:
                    return "big" + y;
                case int y:
                    return "int" + y;
            }
        }

        private static string CaseText(string s)
        {
            switch (s)
            {
                case string t when t.Length < 3:
                    return "short" + t;
                case string t:
                    return "long" + t;
                default:
                    return "null";
            }
        }

        // JavaScript's undefined is null to a label, as it is to `==`.
        private static void TestSwitchStatementNull()
        {
            string undefined = Undefined();
            Console.WriteLine("stmt:" + CaseNull(null, true) + " " + CaseNull(null, false) + " " + CaseNull("a", true) + " " + CaseNull("b", true));
            Console.WriteLine("stmt:" + CaseNull(undefined, true) + " " + CaseNull(undefined, false) + " " + CaseNotNull(undefined) + " "
                + CaseNotNull("") + " " + CaseOrNull(undefined) + " " + CaseOrNull("a") + " " + CaseOrNull("b"));
        }

        private static string CaseNull(string s, bool g)
        {
            switch (s)
            {
                case null when g:
                    return "guarded";
                case null:
                    return "null";
                case "a":
                    return "a";
                default:
                    return "other";
            }
        }

        private static string CaseNotNull(string s)
        {
            switch (s)
            {
                case not null:
                    return "some";
                default:
                    return "none";
            }
        }

        private static string CaseOrNull(string s)
        {
            switch (s)
            {
                case "a" or null:
                    return "a/null";
                default:
                    return "other";
            }
        }

        // What a label matches depends on the value, not on the type of one side of `?:`.
        private static void TestSwitchStatementValueType()
        {
            Console.WriteLine("stmt:" + CaseConditional(true, new Derived(), null) + " " + CaseConditional(false, null, new BaseClass()));
            Console.WriteLine("stmt:" + CaseConditionalVar(false, "x", "y") + " " + CaseConditionalVar(false, "x", null) + " "
                + CaseCastVar("x") + " " + CaseCastObject("x") + " " + CaseCastObject(null));
            Console.WriteLine("stmt:" + CaseNested(new One()) + " " + CaseNested(new Two()) + " " + ArmNested(new One()) + " " + ArmNested(new Two()));
            Console.WriteLine("stmt:" + CaseNullable(null) + " " + CaseNullable(3) + " " + CaseNullable(7));
            Console.WriteLine("rel:" + ArmNullable(null) + " " + ArmNullable(3) + " " + ArmNullable(7) + " " + NotNullable(null) + " " + NotNullable(7));
            calls = 0;
            Console.WriteLine("rel:" + (CountedOrNull(3) is < 5 ? "y" : "n") + calls + (CountedOrNull(null) is not < 5 ? "y" : "n") + calls);
            Console.WriteLine("stmt:" + CaseNestedVar("x") + " " + CaseNestedVar(null) + " " + CaseNestedVarText("x") + " " + CaseNestedVarText(null)
                + " " + CaseNestedVarText("no"));
            Console.WriteLine("stmt:" + CaseGeneric("x") + " " + CaseGeneric<string>(null) + " " + CaseGeneric(0));
            Console.WriteLine("stmt:" + CaseBool(true, true) + " " + CaseBool(true, false) + " " + CaseBool(false, true));
            Console.WriteLine("stmt:" + CaseGrouped(1, true) + " " + CaseGrouped(1, false) + " " + CaseGrouped(2, false));
        }

        private static string CaseConditional(bool first, Derived d, BaseClass b)
        {
            switch (first ? d : b)
            {
                case Derived x:
                    return "derived";
                default:
                    return "base";
            }
        }

        private static string CaseConditionalVar(bool first, string s, object o)
        {
            switch (first ? s : o)
            {
                case var x:
                    return x == null ? "var:null" : "var";
            }
        }

        private static string CaseCastVar(string s)
        {
            switch ((object)s)
            {
                case var x:
                    return "var";
            }
        }

        private static string CaseCastObject(string s)
        {
            switch ((object)s)
            {
                case object x:
                    return "object";
                default:
                    return "null";
            }
        }

        private static string CaseNested(First.Options o)
        {
            switch (o)
            {
                case Second.Options s:
                    return "second";
                default:
                    return "first";
            }
        }

        private static string ArmNested(First.Options o) => o switch { Second.Options s => "second", _ => "first" };

        private static string CaseNullable(int? n)
        {
            switch (n)
            {
                case < 5:
                    return "less";
                case null:
                    return "null";
                default:
                    return "more";
            }
        }

        private static string ArmNullable(int? n) => n switch { < 5 => "less", null => "null", _ => "more" };

        private static int? CountedOrNull(int? n)
        {
            calls++;
            return n;
        }

        private static string CaseNestedVar(object o)
        {
            switch (o)
            {
                case not null and var x:
                    return "var" + x;
                default:
                    return "null";
            }
        }

        private static string CaseNestedVarText(string s)
        {
            switch (s)
            {
                case var t and not "no":
                    return "var" + (t ?? ":null");
                default:
                    return "no";
            }
        }

        private static string NotNullable(int? n) => n is not < 5 ? "y" : "n";

        private static string CaseGeneric<T>(T x)
        {
            switch (x)
            {
                case T t:
                    return "T";
                default:
                    return "null";
            }
        }

        private static string CaseBool(bool b, bool g)
        {
            switch (b)
            {
                case true when g:
                    return "guarded";
                case true:
                    return "true";
                default:
                    return "false";
            }
        }

        private static string CaseGrouped(int x, bool g)
        {
            switch (x)
            {
                case 1 when g:
                case 2:
                    return "both";
                default:
                    return "other";
            }
        }

        // A discard matches all, and the value is still read once.
        private static void TestNestedDiscard()
        {
            calls = 0;
            Console.WriteLine("discard:" + (Counted(1) is var _ ? "y" : "n") + calls + (Counted(1) is > 0 or _ ? "y" : "n") + calls);
            Console.WriteLine("discard:" + DiscardArm(1) + " " + DiscardArm(0));
        }

        private static string DiscardArm(int x) => x switch { > 0 and _ => "more", _ => "other" };

        // A boxed number, bool or char is an object: a constant matches a box of its own type only.
        private static void TestConstantAgainstBox()
        {
            Console.WriteLine("box label+pattern " + BoxS(5) + " " + BoxS("5"));
            Console.WriteLine("box label only " + BoxS5(5) + " " + BoxS5("5") + " " + BoxS2(5));
            Console.WriteLine("box label 0 " + BoxS3("") + " " + BoxS3("0") + " " + BoxS3(0) + " " + BoxS3(false));
            Console.WriteLine("box label true " + BoxS4(1) + " " + BoxS4("1") + " " + BoxS4(true));
            Console.WriteLine("box label char " + BoxS6('a') + " " + BoxS6(97));
            Console.WriteLine("box arm and is " + BoxX(5) + " " + BoxI(5));
            // Not 1, nor `is 1`. Shade.Green boxed from a constant is a Shade box, as in .NET (N27).
            object[] values = { 5, "5", true, 5L, Shade.Green, 'a', 97, 1.5 };
            foreach (var value in values)
            {
                Console.WriteLine("box all " + BoxLabel(value) + "/" + BoxMix(value) + "/" + BoxArm(value) + "/" + BoxIs(value) + "/" + BoxGeneric(value));
            }

            Console.WriteLine("box generic " + BoxGeneric(5) + BoxGeneric("5") + BoxGeneric(6));
        }

        private static string BoxS(object o) { switch (o) { case "5": return "text5"; case 5: return "int5"; case string s: return "string"; default: return "other"; } }

        private static string BoxS2(object o) { switch (o) { case "5": return "text5"; default: return "other"; } }

        private static string BoxS3(object o) { switch (o) { case 0: return "zero"; case string s: return "string"; default: return "other"; } }

        private static string BoxS4(object o) { switch (o) { case true: return "true"; case string s: return "string"; default: return "other"; } }

        private static string BoxS5(object o) { switch (o) { case 5: return "int5"; default: return "other"; } }

        private static string BoxS6(object o) { switch (o) { case 'a': return "char"; case string s: return "string"; default: return "other"; } }

        private static string BoxX(object o) => o switch { "5" => "text5", 5 => "int5", _ => "other" };

        private static string BoxI(object o) => o is "5" ? "text5" : o is 5 ? "int5" : "no";

        private static string BoxLabel(object o) { switch (o) { case 5: return "5"; case "5": return "s5"; case true: return "t"; case 'a': return "a"; case 1.5: return "d"; case Shade.Green: return "G"; default: return "-"; } }

        private static string BoxMix(object o) { switch (o) { case 5: return "5"; case "5": return "s5"; case true: return "t"; case Shade.Green: return "G"; case string s: return "str"; default: return "-"; } }

        private static string BoxArm(object o) => o switch { 5 => "5", "5" => "s5", true => "t", Shade.Green => "G", _ => "-" };

        private static string BoxIs(object o) => (o is 5 ? "5" : "") + (o is "5" ? "s5" : "") + (o is true ? "t" : "") + (o is Shade.Green ? "G" : "") + (o is 5L ? "L" : "");

        private static string BoxGeneric<T>(T value) { switch (value) { case 5: return "5"; case "5": return "s5"; default: return "-"; } }

        [System.Runtime.CompilerServices.Script("var u; return u;")]
        private static extern string Undefined();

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
            Console.WriteLine("legacyconst:" + (one is 1 ? "y" : "n") + (one is Level.High ? "y" : "n") + (one switch { Level.High => "y", _ => "n" }) + (raw is 1 ? "y" : "n") + (text is "a" ? "y" : "n")
                + " " + Legacy(Level.High));
        }

        // An enum variable is boxed as its enum now; that library's constants still find it, as they
        // found the bare number it used to be.
        private static string Legacy(Level level)
        {
            object boxed = level;
            string label;
            switch (boxed)
            {
                case Level.High:
                    label = "y";
                    break;
                default:
                    label = "n";
                    break;
            }

            return (boxed is Level.High ? "y" : "n") + (boxed switch { Level.High => "y", _ => "n" }) + label + (boxed is > Level.Low ? "y" : "n");
        }
    }
}
