//-----------------------------------------------------------------------
// <copyright file="InternalArrayImpl.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Definition for Array[] implementation
    /// </summary>
    internal class ArrayG<T> : ArrayImpl, IList<T>
    {
        private readonly NativeArray<T> innerArray;

        public ArrayG(int size)
        {
            this.innerArray = new NativeArray<T>(size);

            T def = default(T);
            for (int i = 0; i < size; i++)
            {
                this.innerArray[i] = def;
            }
        }

        public ArrayG(NativeArray<T> nativeArray)
        {
            this.innerArray = nativeArray;
        }

        public override int Length
        {
            get { return this.innerArray.Length; }
        }

        public extern T this[int index]
        {
            [Script(@"
                var arr = this.@{[mscorlib]System.ArrayG`1::innerArray};
                if (index < 0 || index >= arr.length) throw new @{[mscorlib]System.Exception}(""index "" + index + "" out of range"");
                return arr[index];
                ")]
            get;

            [Script(@"
                var arr = this.@{[mscorlib]System.ArrayG`1::innerArray};
                if (index < 0 || index >= arr.length) throw new @{[mscorlib]System.Exception}(""index "" + index + "" out of range"");
                return arr[index] = value;
                ")]
            set;
        }

        bool ICollection<T>.IsReadOnly
        {
            get { return false; }
        }

        int ICollection<T>.Count
        {
            get { return this.innerArray.Length; }
        }

        internal NativeArray<T> InnerArray
        {
            get { return this.innerArray; }
        }

        public override sealed ArrayImpl Clone()
        {
            return new ArrayG<T>(
                this.innerArray.Slice(0, this.innerArray.Length));
        }

        public override sealed bool Contains(object item)
        {
            return this.IndexOf(item) >= 0;
        }

        public override sealed int IndexOf(object item)
        {
            return this.IndexOf(item, 0);
        }

        // As .NET: null finds a null; a value of another type finds nothing; a box in an object
        // array is found by Equals, so an equal box of the same type counts. A start outside
        // [0, Length] throws (#179).
        public override sealed int IndexOf(object item, int startIndex)
        {
            var array = this.innerArray;
            if (startIndex < 0 || startIndex > array.Length)
            {
                throw new ArgumentOutOfRangeException("startIndex");
            }

            if (item == null)
            {
                if (typeof(T).IsStruct)
                {
                    return -1;
                }

                for (int i = startIndex; i < array.Length; i++)
                {
                    if (array[i] == null)
                    {
                        return i;
                    }
                }

                return -1;
            }

            if (!(item is T))
            {
                return -1;
            }

            if (typeof(T).IsStruct)
            {
                return array.IndexOf((T)item, startIndex);
            }

            for (int i = startIndex; i < array.Length; i++)
            {
                object element = array[i];
                if (object.ReferenceEquals(element, item) || (element is ValueType && element.Equals(item)))
                {
                    return i;
                }
            }

            return -1;
        }

        public override sealed void Reverse()
        {
            this.innerArray.Reverse();
        }

        [Script(@"
            this.@{[mscorlib]System.ArrayG`1::innerArray}.sort(compareCallback);
            ")]
        public extern void Sort(Func<T, T, int> compareCallback);

        public override sealed object GetValue(int index)
        {
            this.CheckIndex(index);
            return this[index];
        }

        // As .NET: an index outside the array throws first; null stores the default; a number box
        // widens into a number array; any other value that is not a T throws before anything is written.
        public override sealed void SetValue(object value, int index)
        {
            this.CheckIndex(index);
            if (value == null)
            {
                this[index] = default(T);
            }
            else if (value is T)
            {
                this[index] = (T)value;
            }
            else if (!typeof(T).IsEnum && IsNumber(default(T)) && value is ValueType && HoldsNumber(value))
            {
                this[index] = BoxedValue(value);
            }
            else
            {
                throw new InvalidCastException();
            }
        }

        [Script("return typeof value === 'number';")]
        private static extern bool IsNumber(T value);

        // GetValue and SetValue throw IndexOutOfRangeException, as .NET does (#179).
        private void CheckIndex(int index)
        {
            if (index < 0 || index >= this.innerArray.Length)
            {
                throw new IndexOutOfRangeException();
            }
        }

        [Script("return typeof value.@{[mscorlib]System.ValueType::boxedValue} === 'number';")]
        private static extern bool HoldsNumber(object value);

        [Script("return value.@{[mscorlib]System.ValueType::boxedValue};")]
        private static extern T BoxedValue(object value);

        public int IndexOf(T item)
        {
            return this.innerArray.IndexOf((T)item, 0);
        }

        void IList<T>.Insert(int index, T item)
        {
            throw new Exception("Not Implemented.");
        }

        void IList<T>.RemoveAt(int index)
        {
            throw new Exception("Not Implemented.");
        }

        void ICollection<T>.Add(T item)
        {
            throw new Exception("Not Implemented.");
        }

        void ICollection<T>.Clear()
        {
            throw new Exception("Not Implemented.");
        }

        public bool Contains(T item)
        {
            return this.innerArray.IndexOf(item, 0) != -1;
        }

        public void CopyTo(T[] arr, int index)
        {
            var nativeArray = this.innerArray;
            var length = nativeArray.Length;
            var nativeArrDst = (NativeArray<T>)arr;
            if (nativeArrDst.Length < index + nativeArray.Length)
            {
                throw new Exception("can't copy, dest array too small.");
            }

            for (int i = 0; i < length; i++)
            {
                nativeArrDst[i + index] = nativeArray[i];
            }
        }

        public override sealed void CopyTo(Array array, int index)
        {
            T[] arr = (T[])array;
            this.CopyTo(arr, index);
        }

        bool ICollection<T>.Remove(T item)
        {
            return this.innerArray.IndexOf(item, 0) != -1;
        }

        public override sealed IEnumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return new Enumerator(this);
        }

        private class Enumerator : Collections.Generic.IEnumerator<T>
        {
            int currentIndex;
            ArrayG<T> array;

            public Enumerator(ArrayG<T> array)
            {
                this.currentIndex = -1;
                this.array = array;
            }

            public bool MoveNext()
            {
                return ++this.currentIndex < this.array.Length;
            }

            public void Reset()
            {
                this.currentIndex = -1;
            }

            public T Current
            {
                get
                {
                    return this.array[this.currentIndex];
                }
            }

            object Collections.IEnumerator.Current
            {
                get { return this.Current; }
            }

            public void Dispose()
            { }
        }

    }
}