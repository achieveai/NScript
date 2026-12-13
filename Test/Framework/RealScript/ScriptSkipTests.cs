//-----------------------------------------------------------------------
// <copyright file="ScriptSkipTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A call to a [ScriptSkip] method emits no call (#239): a static method gives its only
    /// argument, an instance method its receiver. ScriptSkipProbe and ScriptSkipBox have no
    /// JavaScript object, so an emitted call throws.
    /// </summary>
    public static class ScriptSkipTests
    {
        public static void Main()
        {
            object boxed = "text";
            Console.WriteLine("generic " + ScriptSkipProbe.As<string>(boxed));
            Console.WriteLine("plain " + ScriptSkipProbe.AsString(boxed));
            Console.WriteLine("extension " + boxed.Cast<string>().Length);
            Console.WriteLine("instance " + ScriptSkipProbe.Box(boxed).Text());
        }
    }

    [ImportedType]
    public static class ScriptSkipProbe
    {
        [ScriptSkip]
        public static extern T As<T>(object o);

        [ScriptSkip]
        public static extern string AsString(object o);

        [ScriptSkip]
        public static extern T Cast<T>(this object o);

        [ScriptSkip]
        public static extern ScriptSkipBox Box(object o);
    }

    [ImportedType]
    public sealed class ScriptSkipBox
    {
        [ScriptSkip]
        public extern string Text();
    }
}
