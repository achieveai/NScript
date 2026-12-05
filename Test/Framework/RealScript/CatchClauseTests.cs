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

        private class CatchError : Exception
        {
            public CatchError(string message)
                : base(message)
            {
            }
        }
    }
}
