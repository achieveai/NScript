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
        public static void Main()
        {
            W("discard " + A("s") + A(1) + A(null));
            W("var discard " + B("s") + B(1) + B(null));
            W("int " + C(9) + C(1));
            W("stmt " + D("s") + D(1) + D(null));
            W("string " + E(null) + E("abc") + E("a"));
            W("calls " + calls);
        }
    }
}
