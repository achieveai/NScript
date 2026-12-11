//-----------------------------------------------------------------------
// <copyright file="DiscardGuardTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// `_ when g` and `var _ when g` arms build and match any value, null too (N22). Expected values are .NET 8's.
    /// </summary>
    public static class DiscardGuardTests
    {
        private static void W(string s) => Console.WriteLine(s);

        private static int calls;

        private static bool G(object o) { calls++; return o is string; }
        private static string A(object o) => o switch { _ when G(o) => "g", _ => "other" };
        private static string B(object o) => o switch { var _ when G(o) => "g", _ => "other" };
        private static string C(int i) => i switch { _ when i > 5 => "big", _ => "small" };
        private static string D(object o) { switch (o) { case var _ when G(o): return "g"; default: return "other"; } }
        private static string E(string s) => s switch { _ when s == null => "null", var _ when s.Length > 2 => "long", _ => "short" };

        // The only arm is `_ when g`: a false guard leaves no arm. .NET throws SwitchExpressionException,
        // NScript InvalidOperationException, its base (#179).
#pragma warning disable CS8509
        private static string Only(object o, bool g) => o switch { _ when g => "yes" };
#pragma warning restore CS8509

        private static string OnlyFalse()
        {
            try
            {
                return Only(1, false);
            }
            catch (InvalidOperationException)
            {
                return "throws";
            }
        }

        // A guard on a constant case label is kept (N25).
        private static int labelCalls;

        private static bool LG(int i) { labelCalls++; return i > 5; }

        private static string LA(int i) { switch (i) { case 1 when i > 5: return "big"; case 1: return "one"; default: return "-"; } }

        private static string LB(object o) { switch (o) { case 1 when o == null: return "never"; case string s: return "s"; default: return "-"; } }

        private static string LC(int i) { switch (i) { case 1 when LG(i): return "g1"; case 7 when LG(i): return "g7"; case 7: return "seven"; default: return "-"; } }

        private static string LD(string s) { switch (s) { case "a" when s.Length > 1: return "never"; case "a": return "a"; default: return "-"; } }

        private static string LF(int i) { switch (i) { case 1 when i > 5: case 2: return "two"; default: return "-"; } }

        public static void Main()
        {
            W("only arm " + Only(1, true) + " " + OnlyFalse());
            W("discard " + A("s") + A(1) + A(null));
            W("var discard " + B("s") + B(1) + B(null));
            W("int " + C(9) + C(1));
            W("stmt " + D("s") + D(1) + D(null));
            W("string " + E(null) + E("abc") + E("a"));
            W("calls " + calls);
            W("int guard " + LA(1) + " " + LA(2));
            W("object guard " + LB("x") + " " + LB(1));
            W("guard calls " + LC(1) + " " + LC(7) + " " + LC(9) + " " + labelCalls);
            W("string guard " + LD("a") + " " + LD("b"));
            W("shared section " + LF(1) + " " + LF(2));
        }
    }
}
