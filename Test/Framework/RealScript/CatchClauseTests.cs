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

        private class CatchError : Exception
        {
            public CatchError(string message)
                : base(message)
            {
            }
        }
    }
}
