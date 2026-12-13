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

    /// <summary>
    /// A JavaScript value that is falsy (0) but not null, whose <c>slot</c> is an accessor on
    /// Number.prototype: a <c>ref</c> to it must not fail the null check.
    /// </summary>
    [ScriptName("Number"), IgnoreNamespace, Extended]
    public class NamedArgumentFalsy
    {
        [ScriptName("namedArgumentSlot")]
        public int Slot;

        [Script("var stored = 0; @:Object.defineProperty(@:Number.prototype, 'namedArgumentSlot', { configurable: true, get: function () { return stored; }, set: function (v) { stored = v; } }); return 0;")]
        public static extern NamedArgumentFalsy Zero();

        [Script("var zero = 0; return zero.namedArgumentSlot;")]
        public static extern int Stored();
    }
}
