//-----------------------------------------------------------------------
// <copyright file="IsObjectTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// `x is object` (and `is` to a type x already has) is false for null (N24). Expected values are .NET 8's.
    /// </summary>
    public static class IsObjectTests
    {
        private static void W(string s) => Console.WriteLine(s);

        private static string B(bool b) => b ? "y" : "n";
        private static object Get(object o) => o;

        private static bool Yes() => true;

        // `object _ when g` matches any non-null value, a string too (N23).
        private static string M(object o) => o switch { object _ when Yes() => "guard", _ => "fallback" };

        private static string N(object o) => o switch { object x when Yes() => "guard", _ => "fallback" };

        public static void Main()
        {
            object n = null, s = "x", i = 5;
            string str = null, str2 = "t";
            int? ni = null, ni2 = 3;
            W("is object " + B(n is object) + B(s is object) + B(i is object));
            W("call is object " + B(Get(null) is object) + B(Get(1) is object));
            W("string is object " + B(str is object) + B(str2 is object));
            W("nullable is object " + B(ni is object) + B(ni2 is object));
            W("not object " + B(n is not object) + B(s is not object));
            W("switch " + (n switch { object => "obj", _ => "null" }) + " " + (s switch { object => "obj", _ => "null" }));
            W("is object o " + (n is object o1 ? "y" : "n") + (s is object o2 ? "y" + o2 : "n"));
            Func<int> one = () => 1;
            W("discard guard " + M(null) + " " + M(3) + " " + M("s") + " " + M(true) + " " + M('c') + " " + M(one));
            W("named guard " + N(null) + " " + N(3) + " " + N("s") + " " + N(true));
        }
    }
}
