namespace Sunlight.Framework.Test
{
    using System;
    using SunlightUnit;

    /// <summary>
    /// #291: Delegate.Combine with a null operand returns the other operand, as C# defines it.
    /// </summary>
    [TestFixture]
    public class DelegateCombineTests
    {
        [Test]
        public static void CombiningWithNullReturnsTheOtherDelegate(Assert assert)
        {
            int calls = 0;
            Action a = () => calls++;
            Action none = null;

            Action left = a;
            left += none;
            assert.IsTrue((object)left == (object)a, "a + null is a itself");
            left();
            assert.Equal(calls, 1, "a + null runs a once");

            Action right = none;
            right += a;
            assert.IsTrue((object)right == (object)a, "null + a is a itself");
            assert.IsTrue(right == a, "null + a equals a");

            Action both = none;
            both += none;
            assert.IsTrue(both == null, "null + null is null");

            Action removed = right;
            removed -= a;
            assert.IsTrue(removed == null, "Removing a from null + a leaves nothing");
        }

        private sealed class Source
        {
            public event Action Changed;

            public bool HasOnly(Action handler)
            {
                return this.Changed == handler;
            }
        }

        [Test]
        public static void AnEventWithOneHandlerEqualsThatHandler(Assert assert)
        {
            Action handler = () => { };
            var source = new Source();
            source.Changed += handler;
            assert.IsTrue(source.HasOnly(handler), "The event's delegate is the handler");
        }
    }
}
