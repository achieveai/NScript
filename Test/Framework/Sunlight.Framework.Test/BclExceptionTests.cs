//-----------------------------------------------------------------------
// <copyright file="BclExceptionTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections.Generic;
    using SunlightUnit;

    /// <summary>
    /// #166: the common .NET exception types exist, carry their message and have .NET's base
    /// type where mscorlib has it.
    /// </summary>
    [TestFixture]
    public class BclExceptionTests
    {
        private static void Check(Assert assert, string name, Exception withMessage, Exception empty, Func<object, bool> isType)
        {
            try
            {
                throw withMessage;
            }
            catch (Exception e)
            {
                assert.IsTrue(isType(e), name + " is its type when caught");
                assert.Equal(e.Message, "m", name + " message");
            }

            assert.IsTrue(isType(empty), name + " () is its type");
            assert.Equal(empty.Message, "", name + " () has an empty message");
            assert.IsTrue(!isType(new NotSupportedException("m")), name + " is not every exception");
        }

        [Test]
        public static void EachTypeCarriesItsMessage(Assert assert)
        {
            Check(assert, "InvalidOperationException", new InvalidOperationException("m"), new InvalidOperationException(), e => e is InvalidOperationException);
            Check(assert, "ArgumentOutOfRangeException", new ArgumentOutOfRangeException("m"), new ArgumentOutOfRangeException(), e => e is ArgumentOutOfRangeException);
            Check(assert, "IndexOutOfRangeException", new IndexOutOfRangeException("m"), new IndexOutOfRangeException(), e => e is IndexOutOfRangeException);
            Check(assert, "FormatException", new FormatException("m"), new FormatException(), e => e is FormatException);
            Check(assert, "OverflowException", new OverflowException("m"), new OverflowException(), e => e is OverflowException);
            Check(assert, "InvalidCastException", new InvalidCastException("m"), new InvalidCastException(), e => e is InvalidCastException);
            Check(assert, "NullReferenceException", new NullReferenceException("m"), new NullReferenceException(), e => e is NullReferenceException);
            Check(assert, "ObjectDisposedException", new ObjectDisposedException("m"), new ObjectDisposedException(), e => e is ObjectDisposedException);
            Check(assert, "KeyNotFoundException", new KeyNotFoundException("m"), new KeyNotFoundException(), e => e is KeyNotFoundException);
            Check(assert, "TimeoutException", new TimeoutException("m"), new TimeoutException(), e => e is TimeoutException);
            Check(assert, "OperationCanceledException", new OperationCanceledException("m"), new OperationCanceledException(), e => e is OperationCanceledException);
            Check(assert, "DivideByZeroException", new DivideByZeroException("m"), new DivideByZeroException(), e => e is DivideByZeroException);
        }

        [Test]
        public static void BaseTypes(Assert assert)
        {
            object range = new ArgumentOutOfRangeException("m");
            object disposed = new ObjectDisposedException("m");
            object timeout = new TimeoutException("m");

            assert.IsTrue(range is ArgumentException, "ArgumentOutOfRangeException is an ArgumentException");
            assert.IsTrue(disposed is InvalidOperationException, "ObjectDisposedException is an InvalidOperationException");
            assert.IsTrue(!(timeout is InvalidOperationException), "TimeoutException is not");
        }
    }
}
