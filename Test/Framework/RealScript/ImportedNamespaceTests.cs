//-----------------------------------------------------------------------
// <copyright file="ImportedNamespaceTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// An imported type with [ScriptNamespace] and [ScriptName] lives in that namespace (#239):
    /// its constructor and static members emit awbSmiles.SvgDrawer, not SvgDrawer. No global
    /// SvgDrawer exists, so the bare name throws. An empty [ScriptNamespace] is global:
    /// GlobalSvgDrawer, not .GlobalSvgDrawer. [IgnoreNamespace] wins over [ScriptNamespace], also
    /// for a nested type's namespace: Host.Child, not Bindings.Host.Child.
    /// </summary>
    public static class ImportedNamespaceTests
    {
        public static void Main()
        {
            Install();
            var drawer = new ImportedNamespaceDrawer(3);
            Console.WriteLine("ctor " + drawer.Size);
            Console.WriteLine("static " + ImportedNamespaceDrawer.Twice(4));
            Console.WriteLine("global " + new ImportedGlobalDrawer(5).Size);
            Console.WriteLine("nested " + ImportedNamespaceHost.Child.Ping());
        }

        [Script("@:globalThis.awbSmiles = { SvgDrawer: function (a) { this.size = a; } }; @:globalThis.awbSmiles.SvgDrawer.twice = function (a) { return 2 * a; }; @:globalThis.GlobalSvgDrawer = function (a) { this.size = a; }; @:globalThis.Host = { Child: { ping: function () { return 7; } } };")]
        private static extern void Install();
    }

    [ImportedType, ScriptNamespace("awbSmiles"), ScriptName("SvgDrawer")]
    public sealed class ImportedNamespaceDrawer
    {
        public extern int Size { get; }

        public extern ImportedNamespaceDrawer(int a);

        public static extern int Twice(int a);
    }

    [ImportedType, ScriptNamespace(""), ScriptName("GlobalSvgDrawer")]
    public sealed class ImportedGlobalDrawer
    {
        public extern int Size { get; }

        public extern ImportedGlobalDrawer(int a);
    }

    [Extended, IgnoreNamespace, ScriptNamespace("Bindings"), ScriptName("Host")]
    public static class ImportedNamespaceHost
    {
        [Extended]
        public static class Child
        {
            public static extern int Ping();
        }
    }
}
