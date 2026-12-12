//-----------------------------------------------------------------------
// <copyright file="NamedArgumentNative.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A JavaScript object whose <c>value</c> is an accessor that counts its reads, for
    /// NamedArgumentTests (#229): an <c>out</c> argument must not call the getter.
    /// </summary>
    [ScriptName("Object"), IgnoreNamespace, Extended]
    public class NamedArgumentNative
    {
        [ScriptName("value")]
        public int Value;

        [Script("var o = {}, stored = 0; o.gets = 0; @:Object.defineProperty(o, 'value', { get: function () { o.gets++; return stored; }, set: function (v) { stored = v; } }); return o;")]
        public static extern NamedArgumentNative Create();

        [Script("return n.gets;")]
        public static extern int Gets(NamedArgumentNative n);
    }
}
