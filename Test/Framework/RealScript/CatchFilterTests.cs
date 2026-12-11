//-----------------------------------------------------------------------
// <copyright file="CatchFilterTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// `when` filters as .NET runs them (issue #179): a filter that throws is false and the first
    /// exception goes on to the later catches, and each catch has its own variable. Expected output is from .NET 8.
    /// </summary>
    public static class CatchFilterTests
    {
        private static string log;

        public static void Main()
        {
            Console.WriteLine("throwing filter next " + ThrowingFilterNext());
            Console.WriteLine("throwing filter rethrows " + ThrowingFilterRethrows());
            Console.WriteLine("throwing filter nested " + ThrowingFilterNested());
            Console.WriteLine("null filter " + NullFilter());
            Console.WriteLine("throwing then true " + ThrowingThenTrue(new FilterA("x")) + " " + ThrowingThenTrue(new FilterA("y")));
            Console.WriteLine("throwing then rethrow " + ThrowingThenRethrow());
            Console.WriteLine("throwing in loop " + ThrowingInLoop());
            Console.WriteLine("caught inside filter " + CaughtInsideFilter());
            Console.WriteLine("own variable " + OwnVariable());
            Console.WriteLine("own variable both captured " + OwnVariableBothCaptured());
            Console.WriteLine("own pattern variable " + OwnPatternVariable());
            Console.WriteLine("typed miss next " + TypedMissNext(new FilterA("a")) + " " + TypedMissNext(new FilterB("b")) + " " + TypedMissNext(new FormatException("f")));
            Console.WriteLine("typed miss rethrows " + TypedMissRethrows());
            Console.WriteLine("nested chain in filtered body " + NestedChainInFilteredBody());
        }

        private static string Kind(Exception e)
            => e is FilterA ? "A"
                : e is FilterB ? "B"
                : e is InvalidOperationException ? "IOE"
                : e is FormatException ? "FE"
                : "Ex";

        private static bool Boom(Exception e)
        {
            log += "boom;";
            throw new InvalidOperationException("boom " + e.Message);
        }

        private static string ThrowingFilterNext()
        {
            var r = "";
            try
            {
                try
                {
                    throw new FilterA("a");
                }
                catch (FilterA e) when (Boom(e))
                {
                    r += "1";
                }
                catch (Exception e)
                {
                    r += "2:" + Kind(e);
                }
            }
            catch (Exception e)
            {
                r += "outer:" + Kind(e);
            }

            return r;
        }

        private static string ThrowingFilterRethrows()
        {
            try
            {
                try
                {
                    throw new FilterA("a");
                }
                catch (FilterA e) when (Boom(e))
                {
                    return "1";
                }
            }
            catch (Exception e)
            {
                return "outer:" + Kind(e) + e.Message;
            }
        }

        // The chain with the throwing filter sits in a try whose own catch has a filter.
        private static string ThrowingFilterNested()
        {
            log = "";
            try
            {
                try
                {
                    try
                    {
                        throw new FilterA("n");
                    }
                    catch (FilterA e) when (Boom(e))
                    {
                        return "inner";
                    }
                    finally
                    {
                        log += "finally;";
                    }
                }
                catch (Exception e) when (e is FilterA && e.Message == "n")
                {
                    return "middle:" + Kind(e) + " " + log;
                }
            }
            catch (Exception e)
            {
                return "outer:" + Kind(e);
            }
        }

        // A filter that fails at run time (a null dereference) is false too.
        private static string NullFilter()
        {
            string text = null;
            try
            {
                throw new FilterA("a");
            }
            catch (FilterA) when (text.Length > 0)
            {
                return "1";
            }
            catch (FilterA e)
            {
                return "2:" + Kind(e);
            }
        }

        private static string ThrowingThenTrue(Exception x)
        {
            log = "";
            try
            {
                throw x;
            }
            catch (FilterA e) when (Boom(e))
            {
                return "1";
            }
            catch (FilterA e) when (e.Message == "x")
            {
                return "2:" + e.Message + " " + log;
            }
            catch
            {
                return "3 " + log;
            }
        }

        private static string ThrowingThenRethrow()
        {
            try
            {
                try
                {
                    throw new FilterA("r");
                }
                catch (FilterA e) when (Boom(e))
                {
                    return "1";
                }
                catch (FilterA e)
                {
                    e = null;
                    throw;
                }
            }
            catch (Exception e)
            {
                return "outer:" + Kind(e) + e.Message;
            }
        }

        // A filter that was true in one run and threw in the next does not keep the first answer.
        private static string ThrowingInLoop()
        {
            var r = "";
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    throw new FilterA("l" + i);
                }
                catch (FilterA e) when (i == 1 ? Boom(e) : i == 0)
                {
                    r += "t" + i;
                }
                catch (FilterA e)
                {
                    r += "c" + i + e.Message;
                }

                r += " ";
            }

            return r.Trim();
        }

        // A filter that catches its own exception returns its value as usual.
        private static string CaughtInsideFilter()
        {
            try
            {
                throw new FilterA("a");
            }
            catch (FilterA e) when (Safe(e))
            {
                return "1:" + e.Message;
            }
            catch (FilterA)
            {
                return "2";
            }
        }

        private static bool Safe(Exception e)
        {
            try
            {
                return Boom(e);
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        }

        // A false filter keeps a lambda over its `e`; the next catch's `e` is another variable.
        private static string OwnVariable()
        {
            Func<object> saved = null;
            try
            {
                throw new FilterA("a");
            }
            catch (FilterA e) when ((saved = () => e) != null && false)
            {
                return "1";
            }
            catch (Exception e)
            {
                e = new FilterB("b");
            }

            return Kind((Exception)saved());
        }

        private static string OwnVariableBothCaptured()
        {
            Func<object> first = null;
            Func<object> second = null;
            try
            {
                throw new FilterA("a");
            }
            catch (FilterA e) when ((first = () => e) != null && false)
            {
                return "1";
            }
            catch (Exception e)
            {
                second = () => e;
                e = new FilterB("b");
            }

            return Kind((Exception)first()) + Kind((Exception)second());
        }

        // A filter's pattern variable is the catch's own, as its `e` is.
        private static string OwnPatternVariable()
        {
            Func<object> saved = null;
            try
            {
                throw new FilterA("a");
            }
            catch (Exception e) when (e is FilterA a && (saved = () => a) != null && false)
            {
                return "1";
            }
            catch (Exception e) when (e is FilterA a)
            {
                a = null;
                return Kind((Exception)saved()) + (a == null ? "null" : "set");
            }
        }

        private static string TypedMissNext(Exception x)
        {
            try
            {
                throw x;
            }
            catch (FilterB e)
            {
                return "B:" + e.Message;
            }
            catch (FilterA e) when (e.Message == "a")
            {
                return "A:" + e.Message;
            }
            catch (Exception e)
            {
                return "Ex:" + Kind(e);
            }
        }

        // A filtered chain inside the block of a filtered catch whose lambda captures `e`: the inner filter is
        // false and its next catch takes the value, the outer block ends as usual, and the outer later catch does not run.
        private static string NestedChainInFilteredBody()
        {
            var r = "";
            Func<object> saved = null;
            try
            {
                throw new FilterA("o");
            }
            catch (FilterA e) when ((saved = () => e) != null)
            {
                try
                {
                    throw new FilterB("i");
                }
                catch (FilterB b) when (b.Message == "no")
                {
                    r += "inner1;";
                }
                catch (FilterB b)
                {
                    r += "inner2:" + b.Message + ";";
                }

                r += "outer1:" + Kind((Exception)saved()) + ";";
            }
            catch (Exception e)
            {
                r += "outer2:" + Kind(e) + ";";
            }

            return r;
        }

        private static string TypedMissRethrows()
        {
            try
            {
                try
                {
                    throw new FormatException("f");
                }
                catch (FilterB)
                {
                    return "B";
                }
                catch (FilterA e) when (e.Message == "a")
                {
                    return "A";
                }
            }
            catch (Exception e)
            {
                return "outer:" + Kind(e) + e.Message;
            }
        }

        private class FilterA : Exception
        {
            public FilterA(string message)
                : base(message)
            {
            }
        }

        private class FilterB : Exception
        {
            public FilterB(string message)
                : base(message)
            {
            }
        }
    }
}
