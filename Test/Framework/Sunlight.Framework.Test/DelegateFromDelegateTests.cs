namespace Sunlight.Framework.Test
{
    using System;
    using SunlightUnit;

    /// <summary>
    /// #295: a delegate built from another delegate runs that delegate's callbacks.
    /// </summary>
    [TestFixture]
    public class DelegateFromDelegateTests
    {
        public delegate void OtherAction();

        public delegate int OtherFunc(int value);

        [Test]
        public static void NewDelegateFromADelegateRunsItsCallbacks(Assert assert)
        {
            string trace = "";
            Action a = () => trace += "a ";
            Action b = () => trace += "b ";
            Action ab = a;
            ab += b;

            OtherAction single = new OtherAction(a);
            single();
            assert.Equal(trace, "a ", "A delegate over one callback runs it");

            trace = "";
            OtherAction combined = new OtherAction(ab);
            combined();
            assert.Equal(trace, "a b ", "A delegate over a combination runs every callback in order");

            trace = "";
            ab -= a;
            combined();
            assert.Equal(trace, "a b ", "Later changes to the source variable do not reach the new delegate");

            trace = "";
            OtherAction fromLambda = new OtherAction(() => trace += "l ");
            fromLambda();
            assert.Equal(trace, "l ", "A delegate over a lambda still works");
        }

        [Test]
        public static void NewDelegateFromADelegatePassesArgumentsAndResult(Assert assert)
        {
            Func<int, int> twice = x => x * 2;
            OtherFunc other = new OtherFunc(twice);
            assert.Equal(other(21), 42, "Arguments and the result pass through");
        }

        [Test]
        public static void NewDelegateFromNullThrowsAtConstruction(Assert assert)
        {
            Action none = null;
            string outcome = "no exception";
            try
            {
                OtherAction wrapped = new OtherAction(none);
                outcome = wrapped == null ? "null delegate" : "delegate";
            }
            catch (Exception e)
            {
                outcome = e is ArgumentException ? "ArgumentException" : "other exception";
            }

            assert.Equal(outcome, "ArgumentException", "new D(null delegate) throws ArgumentException, as C# does");
        }

        [Test]
        public static void AWrapperIsItsOwnCallback(Assert assert)
        {
            int calls = 0;
            Action a = () => calls++;

            Action source = a;
            source -= new Action(a);
            assert.IsTrue(source != null, "Removing a wrapper of a leaves a installed");
            source();
            assert.Equal(calls, 1, "a still runs once");

            assert.IsTrue(new Action(a) == new Action(a), "Two wrappers over the same delegate are equal");
            assert.IsFalse(new Action(a) == a, "A wrapper does not equal the delegate it wraps");

            Action handlers = null;
            handlers += new Action(a);
            handlers -= new Action(a);
            assert.IsTrue(handlers == null, "Removing a second wrapper over a removes the first");
        }
    }
}
