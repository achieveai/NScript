//-----------------------------------------------------------------------
// <copyright file="ExceptionHandlerSamples.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// Definition for ExceptionHandlerSamples
    /// </summary>
    public static class ExceptionHandlerSamples
    {
        public static int TryFinallySimple(int arg)
        {
            arg = Class1.GetMoreStatic(arg);

            try
            {
                arg = Class1.GetMoreStatic(arg);
            }
            finally
            {
                Class1.GetMoreStatic(arg);
            }

            return arg - 10;
        }

        public static int TryFinallyWithReturn(int arg)
        {
            try
            {
                if (arg == 0)
                {
                    return Class1.GetMoreStatic(arg);
                }
            }
            finally
            {
                Class1.GetMoreStatic(arg);
            }

            return arg - 1;
        }

        public static int TryCatchSimple(int arg)
        {
            arg = Class1.GetMoreStatic(arg);

            try
            {
                arg = Class1.GetMoreStatic(arg);
            }
            catch(Exception)
            {
                Class1.GetMoreStatic(arg);
            }

            return arg - 10;
        }

        public static int TryCatchWithReturn(int arg)
        {
            try
            {
                if (arg == 0)
                {
                    return Class1.GetMoreStatic(arg);
                }
            }
            catch(Exception ex)
            {
                Class1.GetMoreStatic(arg);
                return 0;
            }

            return arg - 1;
        }

        public static int TryCatchFinallySimple(int arg)
        {
            arg = Class1.GetMoreStatic(arg);

            try
            {
                arg = Class1.GetMoreStatic(arg);
            }
            catch (Exception)
            {
                Class1.GetMoreStatic(arg);
            }
            finally
            {
                arg -= 2;
            }

            return arg - 10;
        }
    }

    /// <summary>
    /// base(...) of an Exception subclass sets Message and Stack (issue #167).
    /// </summary>
    public static class ExceptionSubclassTests
    {
        public static void Main()
        {
            Print("argument", new ArgumentException("arg message"));
            Print("two level", new ArgumentNullException("null message"));
            Print("two level empty", new ArgumentNullException());
            Print("own", new Chained("my message"));
            Print("own this()", new Chained(7));
            Print("own empty", new Chained());
            Print("plain", new Exception("plain message"));

            var field = new MessageField("base text", "field text");
            Print("field", field);
            Console.WriteLine("field [" + field.message + "] message [" + field.Message + "]");

            TypeChecks(new ArgumentException("type"));
            TypeChecks(new ArgumentNullException("type"));
            Rethrow();
            Console.WriteLine("plain class " + new Plain("value").Text);
        }

        private static void Print(string name, Exception toThrow)
        {
            try
            {
                throw toThrow;
            }
            catch (Exception e)
            {
                // The message alone is in the first line of a stack that has no frames.
                string stack = e.Stack ?? "";
                Console.WriteLine(
                    name + " [" + e.Message + "]"
                    + (stack.IndexOf("\n    at ") >= 0 ? " frames" : " no frames")
                    + (stack.IndexOf(e.Message) >= 0 ? " text" : " no text"));
            }
        }

        private static void TypeChecks(object value)
        {
            Console.WriteLine(
                "is"
                + (value is Exception ? " Exception" : "")
                + (value is ArgumentException ? " ArgumentException" : "")
                + (value is ArgumentNullException ? " ArgumentNullException" : "")
                + (value is Chained ? " Chained" : ""));
        }

        private static void Rethrow()
        {
            try
            {
                try
                {
                    throw new Chained("again");
                }
                catch (Exception inner)
                {
                    throw inner;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("rethrow [" + e.Message + "]");
            }
        }

        private class Chained : Exception
        {
            public Chained()
                : base(null)
            {
            }

            public Chained(string message)
                : base(message)
            {
            }

            public Chained(int code)
                : this(code == 7 ? "seven" : "other")
            {
            }
        }

        private class MessageField : Exception
        {
            public string message;

            public MessageField(string text, string message)
                : base(text)
            {
                this.message = message;
            }
        }

        private class Plain
        {
            public Plain(string text)
            {
                this.Text = text;
            }

            public string Text { get; private set; }
        }
    }
}
