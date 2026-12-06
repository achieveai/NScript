//-----------------------------------------------------------------------
// <copyright file="CatchClauseTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// `throw;`, several catch blocks and exception filters. Expected output is from .NET 8.
    /// </summary>
    public static class CatchClauseTests
    {
        private static Exception last;

        public static void Main()
        {
            Console.WriteLine(Rethrow());
            Console.WriteLine(RethrowAssigned());
            Console.WriteLine(RethrowThroughFinally());
            Console.WriteLine(RethrowInner());
            Console.WriteLine(RethrowAfterInner());
            Console.WriteLine(RethrowCaptured());

            Console.WriteLine("chain " + Chain(new FormatException("f")) + " " + Chain(new ArgumentNullException("n")) + " " + Chain(new CatchError("c")));
            Console.WriteLine("chain miss " + ChainMiss(new FormatException("f")) + " " + ChainMiss(new CatchError("c")) + " " + ChainMiss(new ArgumentException("a")));
            Console.WriteLine("chain finally " + ChainFinally(new FormatException("f")) + " " + ChainFinally(new CatchError("c")) + " " + ChainFinally(new ArgumentException("a")));
            Console.WriteLine("chain any " + ChainAny(new CatchError("c")) + " " + ChainAny(new FormatException("f")));
            Console.WriteLine("chain rethrow " + ChainRethrow(new CatchError("c")) + " " + ChainRethrow(new FormatException("f")));
            Console.WriteLine("chain captured " + ChainCaptured(new CatchError("c")) + " " + ChainCaptured(new FormatException("f")));
            Console.WriteLine("chain T " + ChainGeneric<ArgumentException>(new ArgumentNullException("n")) + " " + ChainGeneric<ArgumentException>(new FormatException("f")));

            Console.WriteLine("filter " + Filter(new CatchError("x")) + " " + Filter(new CatchError("y")) + " " + Filter(new FormatException("f")));
            Console.WriteLine("filter miss " + FilterMiss(new CatchError("x")) + " " + FilterMiss(new CatchError("y")));
            calls = 0;
            Console.WriteLine("filter no type " + FilterNoType(true) + " " + FilterNoType(false) + " " + calls);
            calls = 0;
            Console.WriteLine("filter finally " + FilterFinally(new CatchError("ab")) + " " + FilterFinally(new CatchError("a")) + " " + FilterFinally(new FormatException("f")) + " " + calls);
            Console.WriteLine("filter order " + FilterOrder(new ArgumentNullException("a")) + " " + FilterOrder(new ArgumentException("a")) + " " + FilterOrder(new ArgumentException("b")) + " " + FilterOrder(new CatchError("c")));
            Console.WriteLine("filter declares " + FilterDeclares(new ArgumentException("a")) + " " + FilterDeclares(new ArgumentException("b")));
            Console.WriteLine("filter captured " + FilterCaptured(new CatchError("x")) + " " + FilterCaptured(new CatchError("y")));
            Console.WriteLine("filter rethrow " + FilterRethrow(new CatchError("x")));
            Console.WriteLine("filter declares captured " + FilterDeclaresCaptured(new ArgumentException("a")) + " " + FilterDeclaresCaptured(new ArgumentException("z")));
        }

        // Records what it throws, so a catch can tell the same object from another.
        private static void Thrower(Exception e)
        {
            last = e;
            throw e;
        }

        private static string Same(Exception e) => e == last ? "same" : "other";

        private static string Kind(Exception e)
            => e is ArgumentNullException ? "ANE"
                : e is ArgumentException ? "AE"
                : e is FormatException ? "FE"
                : e is CatchError ? "CE"
                : "Ex";

        private static string Rethrow()
        {
            try
            {
                try
                {
                    Thrower(new CatchError("a"));
                }
                catch
                {
                    throw;
                }
            }
            catch (Exception e)
            {
                return "rethrow " + Same(e) + " " + e.Message;
            }

            return "-";
        }

        private static string RethrowAssigned()
        {
            try
            {
                try
                {
                    Thrower(new CatchError("b"));
                }
                catch (Exception e)
                {
                    e = null;
                    throw;
                }
            }
            catch (Exception e)
            {
                return "assigned " + Same(e);
            }

            return "-";
        }

        private static string RethrowThroughFinally()
        {
            var s = "";
            try
            {
                try
                {
                    Thrower(new CatchError("c"));
                }
                catch (CatchError)
                {
                    try
                    {
                        throw;
                    }
                    finally
                    {
                        s += "f";
                    }
                }
            }
            catch (Exception e)
            {
                return "finally " + s + " " + Same(e);
            }

            return "-";
        }

        private static string RethrowInner()
        {
            try
            {
                try
                {
                    Thrower(new CatchError("d"));
                }
                catch (CatchError)
                {
                    try
                    {
                        Thrower(new FormatException("x"));
                    }
                    catch (FormatException)
                    {
                        throw;
                    }
                }
            }
            catch (Exception e)
            {
                return "inner " + Kind(e) + " " + Same(e);
            }

            return "-";
        }

        private static string RethrowAfterInner()
        {
            try
            {
                try
                {
                    Thrower(new CatchError("e"));
                }
                catch (CatchError e)
                {
                    try
                    {
                        Thrower(new FormatException("x"));
                    }
                    catch (FormatException)
                    {
                        e = null;
                    }

                    throw;
                }
            }
            catch (Exception e)
            {
                return "after inner " + Kind(e) + " " + Same(e);
            }

            return "-";
        }

        private static string RethrowCaptured()
        {
            Func<string> read = null;
            try
            {
                try
                {
                    Thrower(new CatchError("g"));
                }
                catch (CatchError e)
                {
                    read = () => e == null ? "null" : e.Message;
                    e = null;
                    throw;
                }
            }
            catch (Exception e)
            {
                return "captured " + Kind(e) + " " + Same(e) + " " + read();
            }

            return "-";
        }

        private static string Chain(Exception x)
        {
            try
            {
                throw x;
            }
            catch (FormatException)
            {
                return "FE";
            }
            catch (ArgumentException a)
            {
                return "AE:" + Kind(a);
            }
            catch (Exception)
            {
                return "Ex";
            }
        }

        private static string ChainMiss(Exception x)
        {
            try
            {
                try
                {
                    throw x;
                }
                catch (FormatException)
                {
                    return "FE";
                }
                catch (ArgumentException)
                {
                    return "AE";
                }
            }
            catch (Exception e)
            {
                return "out:" + Kind(e);
            }
        }

        private static string ChainFinally(Exception x)
        {
            var s = "";
            try
            {
                try
                {
                    throw x;
                }
                catch (FormatException f)
                {
                    s += "FE" + f.Message;
                }
                catch (CatchError c)
                {
                    s += "CE" + c.Message;
                }
                finally
                {
                    s += "!";
                }
            }
            catch (Exception)
            {
                s += "out";
            }

            return s;
        }

        private static string ChainAny(Exception x)
        {
            try
            {
                throw x;
            }
            catch (CatchError e)
            {
                return "CE" + e.Message;
            }
            catch
            {
                return "any";
            }
        }

        private static string ChainRethrow(Exception x)
        {
            try
            {
                try
                {
                    throw x;
                }
                catch (CatchError e)
                {
                    e = null;
                    throw;
                }
                catch (Exception)
                {
                    return "Ex";
                }
            }
            catch (Exception e)
            {
                return "re:" + Kind(e);
            }
        }

        private static string ChainCaptured(Exception x)
        {
            Func<string> read;
            try
            {
                throw x;
            }
            catch (CatchError e)
            {
                read = () => "CE" + e.Message;
            }
            catch (Exception e)
            {
                read = () => "Ex" + e.Message;
            }

            return read();
        }

        private static string ChainGeneric<T>(Exception x)
            where T : Exception
        {
            try
            {
                throw x;
            }
            catch (T e)
            {
                return "T:" + Kind(e);
            }
            catch (Exception e)
            {
                return "Ex:" + Kind(e);
            }
        }

        private static int calls;

        private static bool Count(bool value)
        {
            calls++;
            return value;
        }

        private static bool Check(Func<bool> test) => test();

        private static string Filter(Exception x)
        {
            try
            {
                throw x;
            }
            catch (CatchError e) when (e.Message == "x")
            {
                return "x";
            }
            catch (CatchError e)
            {
                return "other:" + e.Message;
            }
            catch (Exception)
            {
                return "Ex";
            }
        }

        private static string FilterMiss(Exception x)
        {
            try
            {
                try
                {
                    throw x;
                }
                catch (CatchError e) when (e.Message == "x")
                {
                    return "x";
                }
            }
            catch (Exception e)
            {
                return "out:" + e.Message;
            }
        }

        private static string FilterNoType(bool take)
        {
            try
            {
                try
                {
                    throw new CatchError("m");
                }
                catch when (Count(take))
                {
                    return "took";
                }
            }
            catch (Exception)
            {
                return "out";
            }
        }

        private static string FilterFinally(Exception x)
        {
            var s = "";
            try
            {
                try
                {
                    throw x;
                }
                catch (CatchError e) when (Count(e.Message.Length > 1))
                {
                    s += "long";
                }
                catch (FormatException) when (Count(true))
                {
                    s += "FE";
                }
                finally
                {
                    s += "!";
                }
            }
            catch (Exception)
            {
                s += "out";
            }

            return s;
        }

        private static string FilterOrder(Exception x)
        {
            try
            {
                throw x;
            }
            catch (Exception e) when (e is ArgumentNullException)
            {
                return "ANE";
            }
            catch (ArgumentException e) when (e.Message == "a")
            {
                return "AE-a";
            }
            catch (ArgumentException)
            {
                return "AE";
            }
            catch
            {
                return "any";
            }
        }

        private static string FilterDeclares(Exception x)
        {
            try
            {
                throw x;
            }
            catch (Exception e) when (e is ArgumentException a && a.Message == "a")
            {
                return "a:" + a.Message;
            }
            catch (Exception e)
            {
                return "e:" + e.Message;
            }
        }

        // The filter sets `a`, which a lambda in the block captures.
        private static string FilterDeclaresCaptured(Exception x)
        {
            try
            {
                throw x;
            }
            catch (Exception e) when (e is ArgumentException a && a.Message == "a")
            {
                Func<string> read = () => a.Message + e.Message;
                return "a:" + read();
            }
            catch (Exception e)
            {
                return "e:" + e.Message;
            }
        }

        private static string FilterCaptured(Exception x)
        {
            try
            {
                throw x;
            }
            catch (CatchError e) when (Check(() => e.Message == "x"))
            {
                Func<string> read = () => "x" + e.Message;
                return read();
            }
            catch (CatchError e)
            {
                return "other:" + e.Message;
            }
        }

        private static string FilterRethrow(Exception x)
        {
            try
            {
                try
                {
                    throw x;
                }
                catch (CatchError e) when (e.Message == "x")
                {
                    e = null;
                    throw;
                }
            }
            catch (Exception e)
            {
                return Kind(e) + e.Message;
            }
        }

        private class CatchError : Exception
        {
            public CatchError(string message)
                : base(message)
            {
            }
        }
    }

    /// <summary>
    /// A `when` filter as a Stage 1 older than O2 wrote it, which dropped the filter: LegacyPatternTests
    /// removes the filter from this AST before converting it, and the block runs as if it had none.
    /// </summary>
    public static class LegacyCatchFilterTests
    {
        public static void Main()
        {
            Console.WriteLine("legacyfilter:" + Filtered(new FormatException("y")));
        }

        private static string Filtered(Exception x)
        {
            try
            {
                throw x;
            }
            catch (Exception e) when (e.Message == "x")
            {
                return "x";
            }
            catch
            {
                return "any";
            }
        }
    }
}
