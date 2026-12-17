namespace Sunlight.Framework.Test
{
    using System;
    using SunlightUnit;

    /// <summary>
    /// A combined (multicast) delegate called again from one of its own callbacks.
    /// </summary>
    [TestFixture]
    public class DelegateReentryTests
    {
        [Test]
        public static void AReentrantCallRunsEveryCallbackOfBothCalls(Assert assert)
        {
            string trace = "";
            bool reentered = false;
            Action combined = null;
            Action a = () =>
            {
                trace += "a ";
                if (!reentered)
                {
                    reentered = true;
                    combined();
                }
            };
            Action b = () => trace += "b ";
            Action c = () => trace += "c ";
            combined = a;
            combined += b;
            combined += c;

            combined();
            assert.Equal(trace, "a a b c b c ", "The outer call finishes its callbacks after the inner call");

            trace = "";
            combined();
            assert.Equal(trace, "a b c ", "A later call runs each callback once");
        }

        [Test]
        public static void AReentrantCallReturnsTheLastCallbacksValue(Assert assert)
        {
            int depth = 0;
            string trace = "";
            Func<int> combined = null;
            Func<int> first = () =>
            {
                trace += "first ";
                if (depth == 0)
                {
                    depth = 1;
                    int inner = combined();
                    trace += "inner=" + inner + " ";
                }

                return 1;
            };
            Func<int> last = () =>
            {
                trace += "last ";
                return 2;
            };
            combined = first;
            combined += last;

            int result = combined();
            assert.Equal(result, 2, "The outer call returns the last callback's value");
            assert.Equal(trace, "first first last inner=2 last ", "Both calls run both callbacks");
        }
    }
}
