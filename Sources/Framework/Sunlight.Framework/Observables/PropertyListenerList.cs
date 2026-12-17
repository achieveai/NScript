namespace Sunlight.Framework.Observables
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The listeners of one property of an <see cref="ObservableObject"/>. Adding and removing a
    /// listener cost O(1) amortized, so N rows listening to one shared property mount and retire
    /// in O(N) total; a combined delegate copied its whole list on every add and remove.
    /// Behaves like that delegate: listeners run in add order, a duplicate runs once per add,
    /// removal takes the last occurrence, a combined callback joins as its parts and leaves as its
    /// last whole run of parts, and a fire runs the listeners present when it started.
    /// </summary>
    internal sealed class PropertyListenerList
    {
        /// <summary>Compaction never runs below this many slots.</summary>
        private const int MinCompactSlots = 32;

        /// <summary>Listeners in add order; a removed one leaves a null slot until compaction.</summary>
        private NativeArray<Action<INotifyPropertyChanged, string>> slots =
            new NativeArray<Action<INotifyPropertyChanged, string>>(0);

        /// <summary>
        /// Per slot, the slot of the same listener's previous occurrence, or -1. Removal always
        /// takes the last occurrence, so the previous one is still live when it is needed.
        /// </summary>
        private NativeArray<int> previousSlots = new NativeArray<int>(0);

        /// <summary>Native Map from listener to the slot of its last occurrence.</summary>
        private object lastSlotOf = NewMap();

        private int live;

        private int activeFires;

        /// <summary>
        /// True while an active fire iterates <see cref="slots"/>; the next change copies the
        /// array first so that fire still sees the listeners it started with.
        /// </summary>
        private bool slotsShared;

        public int Count
        {
            get { return this.live; }
        }

        public void Add(Action<INotifyPropertyChanged, string> listener)
        {
            NativeArray<Action<INotifyPropertyChanged, string>> parts = PartsOf(listener);
            if (parts == null)
            {
                this.AddOne(listener);
                return;
            }

            for (int i = 0; i < parts.Length; i++)
            {
                this.AddOne(parts[i]);
            }
        }

        /// <summary>
        /// Removes the last occurrence of <paramref name="listener"/>, if any. A combined callback
        /// removes the last run of live slots that holds exactly its parts.
        /// </summary>
        public void Remove(Action<INotifyPropertyChanged, string> listener)
        {
            NativeArray<Action<INotifyPropertyChanged, string>> parts = PartsOf(listener);
            if (parts == null)
            {
                this.RemoveOne(listener);
            }
            else
            {
                this.RemoveRun(parts);
            }
        }

        /// <summary>Calls every listener present now; a listener that throws ends the fire.</summary>
        public void Fire(INotifyPropertyChanged sender, string propertyName)
        {
            NativeArray<Action<INotifyPropertyChanged, string>> snapshot = this.slots;
            int count = snapshot.Length;
            this.activeFires++;
            this.slotsShared = true;
            try
            {
                for (int i = 0; i < count; i++)
                {
                    Action<INotifyPropertyChanged, string> listener = snapshot[i];
                    if ((object)listener != null)
                    {
                        listener(sender, propertyName);
                    }
                }
            }
            finally
            {
                // Only the outermost fire may release the array: an outer fire still iterates it.
                this.activeFires--;
                if (this.activeFires == 0)
                {
                    this.slotsShared = false;
                }
            }
        }

        private void AddOne(Action<INotifyPropertyChanged, string> listener)
        {
            this.Unshare();
            int slot = this.slots.Length;
            this.slots.Push(listener);
            this.previousSlots.Push(MapGet(this.lastSlotOf, listener));
            MapSet(this.lastSlotOf, listener, slot);
            this.live++;
        }

        private void RemoveOne(Action<INotifyPropertyChanged, string> listener)
        {
            int slot = MapGet(this.lastSlotOf, listener);
            if (slot < 0)
            {
                return;
            }

            this.Unshare();
            this.slots[slot] = null;
            this.live--;

            int previous = this.previousSlots[slot];
            if (previous >= 0)
            {
                MapSet(this.lastSlotOf, listener, previous);
            }
            else
            {
                MapDelete(this.lastSlotOf, listener);
            }

            if (this.slots.Length >= MinCompactSlots && this.live * 2 < this.slots.Length)
            {
                this.Compact();
            }
        }

        /// <summary>
        /// Delegate.Remove for a combined callback: finds the last run of live slots equal to
        /// <paramref name="parts"/> and drops it. O(N); combined listeners are rare.
        /// </summary>
        private void RemoveRun(NativeArray<Action<INotifyPropertyChanged, string>> parts)
        {
            var liveSlots = new NativeArray<int>(0);
            for (int i = 0; i < this.slots.Length; i++)
            {
                if ((object)this.slots[i] != null)
                {
                    liveSlots.Push(i);
                }
            }

            for (int start = liveSlots.Length - parts.Length; start >= 0; start--)
            {
                bool match = true;
                for (int j = 0; j < parts.Length; j++)
                {
                    if ((object)this.slots[liveSlots[start + j]] != (object)parts[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                {
                    this.Unshare();
                    for (int j = 0; j < parts.Length; j++)
                    {
                        this.slots[liveSlots[start + j]] = null;
                    }

                    this.live -= parts.Length;

                    // Parts may sit before later copies of themselves, so rebuild the links.
                    this.Compact();
                    return;
                }
            }
        }

        private void Unshare()
        {
            if (this.slotsShared)
            {
                this.slots = this.slots.Slice(0, this.slots.Length);
                this.slotsShared = false;
            }
        }

        /// <summary>Drops the null slots and rebuilds the map and previous-occurrence links.</summary>
        private void Compact()
        {
            var compacted = new NativeArray<Action<INotifyPropertyChanged, string>>(0);
            var previous = new NativeArray<int>(0);
            object map = NewMap();
            for (int i = 0; i < this.slots.Length; i++)
            {
                Action<INotifyPropertyChanged, string> listener = this.slots[i];
                if ((object)listener != null)
                {
                    previous.Push(MapGet(map, listener));
                    MapSet(map, listener, compacted.Length);
                    compacted.Push(listener);
                }
            }

            // A new array: an active fire keeps iterating the old one.
            this.slots = compacted;
            this.previousSlots = previous;
            this.lastSlotOf = map;
            this.slotsShared = false;
        }

        /// <summary>The parts of a combined callback (see Delegate.Combine), or null.</summary>
        [Script("return listener && listener.funcs ? listener.funcs : null;")]
        private static extern NativeArray<Action<INotifyPropertyChanged, string>> PartsOf(
            Action<INotifyPropertyChanged, string> listener);

        // The framework runs in browser windows; Map is in every browser it supports.
        [Script("return new window.Map();")]
        private static extern object NewMap();

        /// <summary>The slot stored for <paramref name="key"/>, or -1.</summary>
        [Script("var slot = map.get(key); return slot === undefined ? -1 : slot;")]
        private static extern int MapGet(object map, object key);

        [Script("map.set(key, slot);")]
        private static extern void MapSet(object map, object key, int slot);

        [Script("map[\"delete\"](key);")]
        private static extern void MapDelete(object map, object key);
    }
}
