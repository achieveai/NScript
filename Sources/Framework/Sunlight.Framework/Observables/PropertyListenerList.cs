namespace Sunlight.Framework.Observables
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The listeners of one property of an <see cref="ObservableObject"/>. Adding and removing
    /// cost O(1) amortized, so N rows listening to one shared property mount and retire in O(N)
    /// total; a combined delegate copied its whole list on every add and remove.
    /// Behaves like that delegate: listeners run in add order, a duplicate runs once per add,
    /// removal takes the last occurrence, and a fire runs the listeners present when it started.
    /// </summary>
    internal sealed class PropertyListenerList
    {
        /// <summary>Compaction never runs below this many slots.</summary>
        private const int MinCompactSlots = 32;

        /// <summary>Listeners in add order; a removed one leaves a null slot until compaction.</summary>
        private NativeArray<Action<INotifyPropertyChanged, string>> slots =
            new NativeArray<Action<INotifyPropertyChanged, string>>(0);

        /// <summary>Native Map from listener to the slot of its last occurrence.</summary>
        private readonly object lastSlotOf = NewMap();

        /// <summary>Adds beyond the first for listeners already present; removal must then search.</summary>
        private int duplicates;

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
            this.Unshare();
            int slot = this.slots.Length;
            this.slots.Push(listener);
            if (MapGet(this.lastSlotOf, listener) >= 0)
            {
                this.duplicates++;
            }

            MapSet(this.lastSlotOf, listener, slot);
            this.live++;
        }

        /// <summary>Removes the last occurrence of <paramref name="listener"/>, if any.</summary>
        public void Remove(Action<INotifyPropertyChanged, string> listener)
        {
            int slot = MapGet(this.lastSlotOf, listener);
            if (slot < 0)
            {
                return;
            }

            this.Unshare();
            this.slots[slot] = null;
            this.live--;

            int earlier = -1;
            if (this.duplicates > 0)
            {
                for (int i = slot - 1; i >= 0; i--)
                {
                    if ((object)this.slots[i] == (object)listener)
                    {
                        earlier = i;
                        break;
                    }
                }
            }

            if (earlier >= 0)
            {
                this.duplicates--;
                MapSet(this.lastSlotOf, listener, earlier);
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
                this.activeFires--;
                if (this.activeFires == 0)
                {
                    this.slotsShared = false;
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

        /// <summary>Drops the null slots. Slots move, so the map is rebuilt; in order, so each
        /// listener ends on its last occurrence.</summary>
        private void Compact()
        {
            var compacted = new NativeArray<Action<INotifyPropertyChanged, string>>(0);
            for (int i = 0; i < this.slots.Length; i++)
            {
                Action<INotifyPropertyChanged, string> listener = this.slots[i];
                if ((object)listener != null)
                {
                    MapSet(this.lastSlotOf, listener, compacted.Length);
                    compacted.Push(listener);
                }
            }

            // A new array: an active fire keeps iterating the old one.
            this.slots = compacted;
            this.slotsShared = false;
        }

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
