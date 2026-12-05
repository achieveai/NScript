//-----------------------------------------------------------------------
// <copyright file="ExceptionHandlerSamples.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;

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

    /// <summary>
    /// A catch with a type takes only that type (PR #172); anything else passes on unchanged.
    /// </summary>
    public static class TypedCatchTests
    {
        public static async Promise Main()
        {
            Func<Action, string> typed = Typed;
            Run("exact", typed, () => throw new ArgumentException("arg"));
            Run("derived", typed, () => throw new ArgumentNullException("null"));
            Run("unrelated", typed, () => throw new NotSupportedException("other"));
            Run("base", typed, () => throw new Exception("plain"));
            Run("native", typed, () => ReadMissing(null));
            Run("string", typed, () => ThrowAny("text"));
            Run("number", typed, () => ThrowNumber());
            Run("null", typed, () => ThrowAny(null));
            Run("undefined", typed, () => ThrowUndefined());
            Run("bare object", typed, () => ThrowBareObject());
            Run("constructor getter throws", typed, () => ThrowWithConstructorGetter());
            Run("plain object naming the type", typed, () => ThrowNaming(typeof(ArgumentException)));
            Run("none", typed, () => { });

            Run("no variable match", NoVariable, () => throw new ArgumentException("arg"));
            Run("no variable other", NoVariable, () => throw new NotSupportedException("other"));
            Run("captured match", Captured, () => throw new ArgumentException("arg"));
            Run("captured other", Captured, () => throw new NotSupportedException("other"));
            Run("empty body other", EmptyBody, () => throw new NotSupportedException("other"));

            Run("T match", Generic<ArgumentException>, () => throw new ArgumentNullException("null"));
            Run("T other", Generic<ArgumentException>, () => throw new NotSupportedException("other"));
            Run("T constructor getter throws", Generic<ArgumentException>, () => ThrowWithConstructorGetter());
            Run("T plain object naming the type", Generic<ArgumentException>, () => ThrowNaming(typeof(ArgumentException)));
            Run("T Exception string", GenericAny<Exception>, () => ThrowAny("text"));
            Run("T Exception plain object", GenericAny<Exception>, () => ThrowBareObject());
            Run("T Exception null", GenericAny<Exception>, () => ThrowAny(null));
            Run("T string", GenericAny<ArgumentException>, () => ThrowAny("text"));
            Run("T of class match", new Catcher<ArgumentException>().Run, () => throw new ArgumentException("arg"));
            Run("T of class other", new Catcher<ArgumentException>().Run, () => throw new NotSupportedException("other"));
            Run("generic exception match", GenericException, () => throw new CodeException<int>(5));
            Run("generic exception other", GenericException, () => throw new CodeException<string>("s"));

            Run("Exception native", All, () => ReadMissing(null));
            Run("Exception string", All, () => ThrowAny("text"));
            Run("no type string", NoType, () => ThrowAny("text"));
            Run("no type null", NoType, () => ThrowAny(null));
            Run("extended", Extended, () => throw new NotSupportedException("other"));
            Run("ignored T", body => Ignored<ArgumentException>(body), () => throw new NotSupportedException("other"));
            Run("ignored T argument", body => IgnoredArgument<int>(body), () => throw new NotSupportedException("other"));

            SameObject();
            Console.WriteLine("async match " + await Async(new ArgumentException("arg")));
            Console.WriteLine("async other " + await AsyncOuter(new NotSupportedException("other")));
        }

        private static void Run(string name, Func<Action, string> test, Action body)
        {
            trace = "";
            string result;
            try
            {
                result = test(body);
            }
            catch (Exception outer)
            {
                result = "outer " + Describe(outer);
            }

            Console.WriteLine(name + ": " + result + trace);
        }

        private static string trace;

        private static string Typed(Action body)
        {
            try
            {
                body();
                return "nothing";
            }
            catch (ArgumentException e)
            {
                return "caught " + e.Message;
            }
            finally
            {
                trace += " finally";
            }
        }

        [IgnoreGenericArguments]
        private static string Ignored<T>(Action body) where T : Exception
        {
            try
            {
                body();
            }
            catch (T)
            {
                return "caught";
            }

            return "nothing";
        }

        [IgnoreGenericArguments]
        private static string IgnoredArgument<T>(Action body)
        {
            try
            {
                body();
            }
            catch (CodeException<T>)
            {
                return "caught";
            }

            return "nothing";
        }

        private static string NoVariable(Action body)
        {
            try
            {
                body();
            }
            catch (ArgumentException)
            {
                return "caught";
            }

            return "nothing";
        }

        private static string Captured(Action body)
        {
            try
            {
                body();
            }
            catch (ArgumentException e)
            {
                Func<string> text = () => e.Message;
                return "caught " + text();
            }

            return "nothing";
        }

        private static string EmptyBody(Action body)
        {
            try
            {
                body();
            }
            catch (ArgumentException)
            {
            }

            return "nothing";
        }

        private static string Generic<T>(Action body) where T : Exception
        {
            try
            {
                body();
            }
            catch (T e)
            {
                return "caught " + e.Message;
            }

            return "nothing";
        }

        private static string GenericAny<T>(Action body) where T : Exception
        {
            try
            {
                body();
            }
            catch (T e)
            {
                return "caught " + DescribeValue(e);
            }

            return "nothing";
        }

        private static string GenericException(Action body)
        {
            try
            {
                body();
            }
            catch (CodeException<int> e)
            {
                return "caught " + (e.Code + 1);
            }

            return "nothing";
        }

        private static string All(Action body)
        {
            try
            {
                body();
            }
            catch (Exception e)
            {
                return "caught " + Describe(e);
            }

            return "nothing";
        }

        private static string NoType(Action body)
        {
            try
            {
                body();
            }
            catch
            {
                return "caught";
            }

            return "nothing";
        }

        // No run-time type, so there is nothing to test: it stays a catch of everything.
        private static string Extended(Action body)
        {
            try
            {
                body();
            }
            catch (ExtendedException e)
            {
                return "caught " + e.Message;
            }

            return "nothing";
        }

        private static void SameObject()
        {
            var thrown = new NotSupportedException("same");
            string stack = thrown.Stack;
            try
            {
                Typed(() => throw thrown);
            }
            catch (Exception e)
            {
                Console.WriteLine("same object " + (e == thrown) + " stack " + (e.Stack == stack));
            }
        }

        private static async Promise<string> Async(Exception toThrow)
        {
            trace = "";
            try
            {
                await Later();
                throw toThrow;
            }
            catch (ArgumentException e)
            {
                await Later();
                return "caught " + e.Message + trace;
            }
            finally
            {
                trace += " finally";
            }
        }

        private static async Promise<string> AsyncOuter(Exception toThrow)
        {
            try
            {
                return await Async(toThrow);
            }
            catch (NotSupportedException e)
            {
                return "outer " + e.Message + trace;
            }
        }

        private static async Promise Later()
        {
        }

        [Script("return e === null ? 'null' : typeof e !== 'object' ? typeof e : e.message ? e.message : 'object';")]
        private static extern string DescribeValue(object e);

        private static string Describe(Exception e)
        {
            string text = DescribeValue(e);
            return text.IndexOf("missing") >= 0 ? "native" : text;
        }

        [Script("return value.missing;")]
        private static extern object ReadMissing(object value);

        [Script("throw value;")]
        private static extern void ThrowAny(object value);

        [Script("throw 7;")]
        private static extern void ThrowNumber();

        [Script("throw undefined;")]
        private static extern void ThrowUndefined();

        [Script("throw @:Object.create(null);")]
        private static extern void ThrowBareObject();

        // The catch test must not read constructor: its getter would replace the error.
        [Script("var e = { message: 'original' }; @:Object.defineProperty(e, 'constructor', { get: function () { throw { message: 'getter' }; } }); throw e;")]
        private static extern void ThrowWithConstructorGetter();

        // Not an instance, though its constructor property names the catch type.
        [Script("throw { message: 'plain', constructor: type };")]
        private static extern void ThrowNaming(Type type);

        private class Catcher<T> where T : Exception
        {
            public string Run(Action body)
            {
                try
                {
                    body();
                }
                catch (T e)
                {
                    return "caught " + e.Message;
                }

                return "nothing";
            }
        }

        private class CodeException<T> : Exception
        {
            public CodeException(T code)
                : base("code")
            {
                this.Code = code;
            }

            public T Code { get; private set; }
        }

        [Extended]
        [ScriptName("NotLoadedException")]
        private class ExtendedException : Exception
        {
            public extern ExtendedException(string message);
        }
    }
}
