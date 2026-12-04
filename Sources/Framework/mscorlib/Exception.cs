namespace System
{
    using System.Collections;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;

    [ScriptName("Error"), IgnoreNamespace, Extended]
    public class Exception
    {
        public extern Exception(string message);

        [ScriptAlias("Error.createError")]
        public extern static Exception Create(string message, Dictionary errorInfo);

        [ScriptAlias("Error.createError")]
        public extern static Exception Create(string message, Dictionary errorInfo, Exception innerException);

        [IntrinsicProperty]
        public static extern int? StackTraceLimit
        { get; set; }

        [IntrinsicProperty]
        public extern Exception InnerException
        { get; }

        [IntrinsicProperty]
        public extern object this[string key]
        { get; }

        [IntrinsicProperty]
        public extern string Message
        { get; }

        [IntrinsicProperty]
        public extern string ColumnNumber
        { get; }

        [IntrinsicProperty]
        public extern string LineNumber
        { get; }

        [IntrinsicProperty]
        public extern string FileName
        { get; }

        [IntrinsicProperty]
        public extern string Stack
        { get; }

        // The compiler calls this for base(message) of a subclass: Error itself never runs there.
        // captureStackTrace gets no constructor: it has returned, so V8 would drop every frame.
        [Script(@"
            if (message != null) this.message = message;
            if (@:Error.captureStackTrace) @:Error.captureStackTrace(this);
            else @:Object.defineProperty(this, 'stack', { value: new @:Error(this.message).stack, writable: true, configurable: true });
            ")]
        internal extern void InitializeSubclass(string message);
    }

    public class ArgumentException : Exception
    {
        public ArgumentException()
            : base(null)
        {
        }

        public ArgumentException(string message)
            : base(message)
        {
        }
    }

    public class ArgumentNullException : ArgumentException
    {
        public ArgumentNullException()
        {
        }

        public ArgumentNullException(string message)
            : base(message)
        {
        }
    }

    public class ArgumentOutOfRangeException : ArgumentException
    {
        public ArgumentOutOfRangeException()
        {
        }

        public ArgumentOutOfRangeException(string message)
            : base(message)
        {
        }
    }

    public class InvalidProgramException : Exception
    {
        public InvalidProgramException()
            : base(null)
        {
        }

        public InvalidProgramException(string message)
            : base(message)
        {
        }
    }

    public class NotSupportedException : Exception
    {
        public NotSupportedException()
            : base(null)
        {
        }

        public NotSupportedException(string message)
            : base(message)
        {
        }
    }

    public class NotImplementedException : Exception
    {
        public NotImplementedException()
            : base(null)
        {
        }

        public NotImplementedException(string message)
            : base(message)
        {
        }
    }

    public class InvalidOperationException : Exception
    {
        public InvalidOperationException()
            : base(null)
        {
        }

        public InvalidOperationException(string message)
            : base(message)
        {
        }
    }

    public class ObjectDisposedException : InvalidOperationException
    {
        public ObjectDisposedException()
        {
        }

        public ObjectDisposedException(string message)
            : base(message)
        {
        }
    }

    public class IndexOutOfRangeException : Exception
    {
        public IndexOutOfRangeException()
            : base(null)
        {
        }

        public IndexOutOfRangeException(string message)
            : base(message)
        {
        }
    }

    public class FormatException : Exception
    {
        public FormatException()
            : base(null)
        {
        }

        public FormatException(string message)
            : base(message)
        {
        }
    }

    public class OverflowException : Exception
    {
        public OverflowException()
            : base(null)
        {
        }

        public OverflowException(string message)
            : base(message)
        {
        }
    }

    public class InvalidCastException : Exception
    {
        public InvalidCastException()
            : base(null)
        {
        }

        public InvalidCastException(string message)
            : base(message)
        {
        }
    }

    public class ArrayTypeMismatchException : Exception
    {
        public ArrayTypeMismatchException()
            : base(null)
        {
        }

        public ArrayTypeMismatchException(string message)
            : base(message)
        {
        }
    }

    public class NullReferenceException : Exception
    {
        public NullReferenceException()
            : base(null)
        {
        }

        public NullReferenceException(string message)
            : base(message)
        {
        }
    }

    public class TimeoutException : Exception
    {
        public TimeoutException()
            : base(null)
        {
        }

        public TimeoutException(string message)
            : base(message)
        {
        }
    }

    public class OperationCanceledException : Exception
    {
        public OperationCanceledException()
            : base(null)
        {
        }

        public OperationCanceledException(string message)
            : base(message)
        {
        }
    }

    public class DivideByZeroException : Exception
    {
        public DivideByZeroException()
            : base(null)
        {
        }

        public DivideByZeroException(string message)
            : base(message)
        {
        }
    }

    public class EventBasedException : Exception
    {
        private readonly Event _evt;

        public EventBasedException(Event evt)
            :base(evt.Type)
        { _evt = evt; }

        public EventBasedException(
            string message,
            Event evt)
            :base(message)
        { _evt = evt; }

        public Event Event
        { get { return _evt; } }
    }
}

namespace System.Collections.Generic
{
    public class KeyNotFoundException : Exception
    {
        public KeyNotFoundException()
            : base(null)
        {
        }

        public KeyNotFoundException(string message)
            : base(message)
        {
        }
    }
}