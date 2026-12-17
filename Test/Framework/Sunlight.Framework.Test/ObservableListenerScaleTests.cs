namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using Sunlight.Framework.Observables;
    using SunlightUnit;

    /// <summary>
    /// Many rows listening to one shared property: each row adds a listener on mount and
    /// removes it on retire. bench-listeners.mjs sets window.listenerBenchSizes to time it;
    /// otherwise this runs once at a small size as a correctness check.
    /// </summary>
    [TestFixture]
    public class ObservableListenerScaleTests
    {
        private class SharedLeaf : ObservableObject
        {
            private int value;

            public int Value
            {
                get { return this.value; }

                set
                {
                    this.value = value;
                    this.FirePropertyChanged("Value");
                }
            }
        }

        [Script("return window.listenerBenchSizes || null;")]
        private static extern NativeArray<int> BenchSizes();

        [Script("(window.listenerBenchResults = window.listenerBenchResults || []).push(result);")]
        private static extern void Report(string result);

        [Script("return window.performance.now();")]
        private static extern double Now();

        [Test]
        public static void RowsMountAndRetireOnASharedProperty(Assert assert)
        {
            NativeArray<int> sizes = BenchSizes();
            if (sizes == null)
            {
                sizes = new NativeArray<int>(0);
                sizes.Push(2000);
            }

            for (int s = 0; s < sizes.Length; s++)
            {
                MountAndRetire(assert, sizes[s], false);
                MountAndRetire(assert, sizes[s], true);
            }
        }

        /// <summary>
        /// With <paramref name="withDuplicate"/>, one shared listener is also added twice up
        /// front, so the list holds duplicates while the rows retire.
        /// </summary>
        private static void MountAndRetire(Assert assert, int count, bool withDuplicate)
        {
            var leaf = new SharedLeaf();
            int calls = 0;
            int sharedCalls = 0;
            Action<INotifyPropertyChanged, string> shared = (sender, propName) => sharedCalls++;
            var rows = new List<Action<INotifyPropertyChanged, string>>();
            for (int i = 0; i < count; i++)
            {
                rows.Add((sender, propName) => calls++);
            }

            if (withDuplicate)
            {
                leaf.AddPropertyChangedListener("Value", shared);
                leaf.AddPropertyChangedListener("Value", shared);
            }

            double start = Now();
            for (int i = 0; i < count; i++)
            {
                leaf.AddPropertyChangedListener("Value", rows[i]);
            }

            double mounted = Now();
            leaf.Value = 1;
            assert.Equal(calls, count, "Every mounted row hears the shared property, N=" + count);

            // Rows retire oldest first, as a list clear or a scroll-away does.
            double retireStart = Now();
            for (int i = 0; i < count; i++)
            {
                leaf.RemovePropertyChangedListener("Value", rows[i]);
            }

            double retired = Now();
            calls = 0;
            sharedCalls = 0;
            leaf.Value = 2;
            assert.Equal(calls, 0, "No retired row hears the shared property, N=" + count);
            assert.Equal(sharedCalls, withDuplicate ? 2 : 0, "The duplicated listener still runs once per add");

            Report(
                "{\"n\":" + count
                + ",\"mode\":\"" + (withDuplicate ? "duplicate" : "plain") + "\""
                + ",\"mountMs\":" + (mounted - start)
                + ",\"retireMs\":" + (retired - retireStart) + "}");
        }
    }
}
