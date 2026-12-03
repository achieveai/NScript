namespace System
{
    using System.Collections;
    using System.Runtime.CompilerServices;

    [Extended, IgnoreNamespace]
    public abstract class Array : IList, IEnumerable
    {
        public extern int Length
        {
            [ScriptName("gl")]
            get;
        }

        internal extern Array();

        [ScriptName("srt")]
        public static void Sort<T>(T[] array, Func<T, T, int> comparator)
        {
            ((ArrayG<T>)(object)array).Sort(comparator);
        }

        public static void Copy(Array sourceArray, Array destinationArray, int length)
        {
            Array.Copy(sourceArray, 0, destinationArray, 0, length);
        }

        public static void Copy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length)
        {
            if (object.IsNullOrUndefined(sourceArray))
            { throw new ArgumentNullException("sourceArray"); }

            if (object.IsNullOrUndefined(destinationArray))
            { throw new ArgumentNullException("destinationArray"); }

            if (length < 0)
            { throw new ArgumentOutOfRangeException("length"); }

            if (sourceIndex < 0)
            { throw new ArgumentOutOfRangeException("sourceIndex"); }

            if (destinationIndex < 0)
            { throw new ArgumentOutOfRangeException("destinationIndex"); }

            if (sourceIndex + length > sourceArray.Length)
            { throw new ArgumentException("sourceArray"); }

            if (destinationIndex + length > destinationArray.Length)
            { throw new ArgumentException("destinationArray"); }

            Array.CopyElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length);
        }

        // Source and destination may be one array: going down when it shifts up, no element is overwritten before it is read.
        [Script(@"
            var src = sourceArray.@{[mscorlib]System.ArrayG`1::innerArray},
                dst = destinationArray.@{[mscorlib]System.ArrayG`1::innerArray},
                i;
            if (sourceIndex < destinationIndex)
                for (i = length - 1; i >= 0; i--)
                    dst[destinationIndex + i] = src[sourceIndex + i];
            else
                for (i = 0; i < length; i++)
                    dst[destinationIndex + i] = src[sourceIndex + i];
            ")]
        private extern static void CopyElements(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length);

        [ScriptName("cl")]
        public extern Array Clone();

        [ScriptName("cons")]
        public extern bool Contains(object item);

        [ScriptName("genum")]
        public extern IEnumerator GetEnumerator();

        [ScriptName("iof")]
        public extern int IndexOf(object item);

        [ScriptName("iof1")]
        public extern int IndexOf(object item, int startIndex);

        [ScriptName("rev")]
        public extern void Reverse();

        [ScriptName("gv")]
        public extern object GetValue(int index);

        [ScriptName("sv")]
        public extern void SetValue(int index, object value);

        extern IEnumerator IEnumerable.GetEnumerator();

        extern bool IList.IsFixedSize
        {
            get;
        }

        extern bool IList.IsReadOnly
        {
            get;
        }

        extern object IList.this[int index]
        {
            get;
            set;
        }

        extern int IList.Add(object value);

        extern void IList.Clear();

        extern void IList.Insert(int index, object value);

        extern void IList.Remove(object value);

        extern void IList.RemoveAt(int index);

        extern int ICollection.Count
        { get; }

        extern bool ICollection.IsSynchronized
        { get; }

        extern object ICollection.SyncRoot
        { get; }

        public extern void CopyTo(Array array, int index);
    }

    public abstract class ArrayImpl : IList, IEnumerable
    {
        public abstract int Length
        {
            [ScriptName("gl")]
            get;
        }

        internal ArrayImpl() { }

        [ScriptName("srt")]
        public static void Sort<T>(T[] array, Func<T, T, int> comparator)
        {
            ((ArrayG<T>)(object)array).Sort(comparator);
        }

        [ScriptName("cl")]
        public abstract ArrayImpl Clone();

        [ScriptName("cons")]
        public abstract bool Contains(object item);

        [ScriptName("genum")]
        public abstract IEnumerator GetEnumerator();

        [ScriptName("iof")]
        public abstract int IndexOf(object item);

        [ScriptName("iof1")]
        public abstract int IndexOf(object item, int startIndex);

        [ScriptName("rev")]
        public abstract void Reverse();

        [ScriptName("gv")]
        public abstract object GetValue(int index);

        [ScriptName("sv")]
        public abstract void SetValue(int index, object value);

        [ScriptName("cpt")]
        public abstract void CopyTo(Array array, int index);

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        bool IList.IsFixedSize
        {
            get { return true; }
        }

        bool IList.IsReadOnly
        {
            get { return false; }
        }

        object IList.this[int index]
        {
            get
            {
                return this.GetValue(index);
            }
            set
            {
                this.SetValue(index, value);
            }
        }

        int IList.Add(object value)
        {
            throw new NotSupportedException();
        }

        void IList.Clear()
        {
            throw new NotSupportedException();
        }

        void IList.Insert(int index, object value)
        {
            throw new NotSupportedException();
        }

        void IList.Remove(object value)
        {
            throw new NotSupportedException();
        }

        void IList.RemoveAt(int index)
        {
            throw new NotSupportedException();
        }

        int ICollection.Count
        {
            get { return this.Length; }
        }

        bool ICollection.IsSynchronized
        {
            get { return false; }
        }

        object ICollection.SyncRoot
        {
            get { return this; }
        }
    }
}