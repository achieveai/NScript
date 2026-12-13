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
    /// JavaScript object, so an emitted call throws. ScriptSkipManaged has a body, which counts
    /// its runs. Each statement with a skipped literal calls Next() once; the counts prove it.
    /// </summary>
    public static class ScriptSkipTests
    {
        private static int nextCalls;

        public static void Main()
        {
            object boxed = "text";
            Console.WriteLine("generic " + ScriptSkipProbe.As<string>(boxed));
            Console.WriteLine("plain " + ScriptSkipProbe.AsString(boxed));
            Console.WriteLine("extension " + boxed.Cast<string>().Length);
            Console.WriteLine("instance " + ScriptSkipProbe.Box(boxed).Text());

            // A skipped call as a statement leaves an object literal there, or at its start.
            ScriptSkipProbe.Skip(new { A = Next() });
            ScriptSkipProbe.Skip(new { A = Next() }).ToString();
            ScriptSkipProbe.As<ScriptSkipBox>(new { A = Next() }).Size = 1;
            Console.WriteLine("statement " + nextCalls);

            // The literal also starts a postfix ++ on a field, and a conditional's condition.
            ScriptSkipProbe.As<ScriptSkipFieldBox>(new { A = Next() }).Size++;
            Console.WriteLine("postfix " + nextCalls);
            _ = ScriptSkipProbe.As<ScriptSkipFieldBox>(new { A = Next() }).Size > 0 ? 1 : 2;
            Console.WriteLine("conditional " + nextCalls);

            Console.WriteLine("managed " + boxed.As<string>() + " " + ScriptSkipManaged.BodyRuns);
        }

        private static int Next()
        {
            return ++nextCalls;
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

        [ScriptSkip]
        public static extern object Skip(object o);

        [ScriptSkip]
        public static extern object Nothing();

        [ScriptSkip]
        public static extern object Two(object a, object b);

        [ScriptSkip]
        public static extern int Read(ref int x);

        [ScriptSkip]
        public static extern int Take(out int x);
    }

    [ImportedType]
    public sealed class ScriptSkipBox
    {
        public extern int Size { get; set; }

        [ScriptSkip]
        public extern string Text();

        [ScriptSkip]
        public extern string TextOf(int i);
    }

    public sealed class ScriptSkipFieldBox
    {
        public int Size;
    }

    public static class ScriptSkipManaged
    {
        public static int BodyRuns;

        [ScriptSkip]
        public static T As<T>(this object o) where T : class
        {
            BodyRuns++;
            return (T)o;
        }
    }

    /// <summary>
    /// Each method calls a [ScriptSkip] method whose call cannot be skipped: the build fails at
    /// that call.
    /// </summary>
    public static class ScriptSkipMisuse
    {
        public static object StaticNoArgs()
        {
            return ScriptSkipProbe.Nothing();
        }

        public static object StaticTwoArgs()
        {
            return ScriptSkipProbe.Two(1, 2);
        }

        public static string InstanceOneArg()
        {
            return ScriptSkipProbe.Box(null).TextOf(1);
        }

        public static int ByRef()
        {
            int n = 1;
            return ScriptSkipProbe.Read(ref n);
        }

        public static int Out()
        {
            return ScriptSkipProbe.Take(out int n) + n;
        }
    }
}
