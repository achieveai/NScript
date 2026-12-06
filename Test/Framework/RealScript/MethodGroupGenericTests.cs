//-----------------------------------------------------------------------
// <copyright file="MethodGroupGenericTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A method group of an [IgnoreGenericArguments] method passes no type, as a direct call does (O19).
    /// </summary>
    public class MethodGroupGenericTests
    {
        private string name = "obj";

        public static void Main()
        {
            Console.WriteLine("direct " + Ignored<MethodGroupGenericTests>("x"));
            Console.WriteLine("group " + Call(Ignored<MethodGroupGenericTests>));
            Func<string, string> f = Ignored<string>;
            Console.WriteLine("stored " + f("x"));
            Console.WriteLine("normal " + Call(Normal<MethodGroupGenericTests>));
            var o = new MethodGroupGenericTests();
            Console.WriteLine("instance " + Call(o.IgnoredInstance<string>));
        }

        [IgnoreGenericArguments]
        private static string Ignored<T>(string a) => "ignored " + a;

        private static string Normal<T>(string a) => "normal " + a + (typeof(T) == typeof(MethodGroupGenericTests) ? " T" : " other");

        [IgnoreGenericArguments]
        private string IgnoredInstance<T>(string a) => "ignored " + this.name + " " + a;

        private static string Call(Func<string, string> f) => f("x");
    }
}
