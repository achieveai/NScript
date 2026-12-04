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

            Type from = Array.GetElementType(sourceArray);
            Type to = Array.GetElementType(destinationArray);
            int conversion = from == to ? 0 : Array.GetConversion(from, to);
            if (conversion < 0)
            { throw new ArrayTypeMismatchException(from.FullName + " to " + to.FullName); }

            if (conversion == 1)
            {
                if (!Array.ConvertElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length, from, to))
                { throw new InvalidCastException(from.FullName + " to " + to.FullName); }

                return;
            }

            Array.CopyElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length);
            if (conversion == 2)
            { Array.Reinterpret(destinationArray, destinationIndex, length, to); }
        }

        // Source and destination may be one array: going down when it shifts up, no element is overwritten before it is read.
        // Two typed arrays may be views of one buffer, where the indexes do not tell; set reads all of its source first.
        [Script(@"
            var src = sourceArray.@{[mscorlib]System.ArrayG`1::innerArray},
                dst = destinationArray.@{[mscorlib]System.ArrayG`1::innerArray},
                i;
            if (src.buffer && dst.buffer)
                dst.set(src.subarray(sourceIndex, sourceIndex + length), destinationIndex);
            else if (sourceIndex < destinationIndex)
                for (i = length - 1; i >= 0; i--)
                    dst[destinationIndex + i] = src[sourceIndex + i];
            else
                for (i = 0; i < length; i++)
                    dst[destinationIndex + i] = src[sourceIndex + i];
            ")]
        private extern static void CopyElements(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length);

        // Undefined for an array that is not an ArrayG of this bundle.
        [Script(@"return (array.constructor.@{[mscorlib]System.Type::genericParameters} || [])[0];")]
        private extern static Type GetElementType(Array array);

        // T for a T?. Null for a type that cannot be checked: an imported type (it may inherit the FullName of the
        // type its JS constructor extends), a delegate, and the types that share a JS constructor with others
        // (Array, Type, Delegate, Number, decimal).
        [Script(@"
            if (type && type.@{[mscorlib]System.Type::IsNullable})
                type = type.@{[mscorlib]System.Type::genericParameters}[0];
            return type && (type.@{[mscorlib]System.Type::IsInterface} || @{[mscorlib]System.Type::typeMapping}[type.@{[mscorlib]System.Type::FullName}] === type)
                && type !== @:Array && type !== @:Number && type !== @:Function && !(type.prototype instanceof @:Function) ? type : null;
            ")]
        private extern static Type GetCheckedType(Type type);

        // The bits of an integer of the same size and the other sign. Typed arrays did this while copying; 64 bits are kept as they are.
        [Script(@"
            var dst = destinationArray.@{[mscorlib]System.ArrayG`1::innerArray},
                view = { SByte: @:Int8Array, Byte: @:Uint8Array, Int16: @:Int16Array, UInt16: @:Uint16Array, Int32: @:Int32Array, UInt32: @:Uint32Array }[to.@{[mscorlib]System.Type::FullName}.replace('System.', '')],
                i;
            for (i = destinationIndex; view && i < destinationIndex + length; i++)
                dst[i] = view.of(dst[i])[0];
            ")]
        private extern static void Reinterpret(Array destinationArray, int destinationIndex, int length, Type to);

        // 0: the elements are copied as they are, 1: each one is boxed, unboxed or cast, 2: the sign changes, -1: mismatch.
        private static int GetConversion(Type from, Type to)
        {
            Type source = Array.GetCheckedType(from);
            Type target = Array.GetCheckedType(to);
            if (source == null || target == null)
            { return 0; }

            bool isValue = source.IsStruct || source.IsEnum;
            bool toValue = target.IsStruct || target.IsEnum;
            if (isValue && toValue)
            { return source == from && target == to ? Array.GetNumberConversion(source, target) : -1; }

            if (Array.IsBaseOf(target, source))
            { return isValue ? 1 : 0; }

            return !isValue && (Array.IsBaseOf(source, target) || !toValue && (source.IsInterface || target.IsInterface)) ? 1 : -1;
        }

        // A signed size is negative. An enum does not know its underlying type at run time: 0 goes with any integer.
        [Script(@"
            var sizes = { SByte: -8, Int16: -16, Int32: -32, Int64: -64, Byte: 8, Char: 16, UInt16: 16, UInt32: 32, UInt64: 64, Single: 65, Double: 66 },
                a = from.@{[mscorlib]System.Type::IsEnum} ? 0 : sizes[from.@{[mscorlib]System.Type::FullName}.replace('System.', '')],
                b = to.@{[mscorlib]System.Type::IsEnum} ? 0 : sizes[to.@{[mscorlib]System.Type::FullName}.replace('System.', '')];
            if (b > 64 ? a <= b : a === 0 || b === 0 ? a <= 64 && b <= 64 : a < 0 ? b <= a : b < 0 ? -b > a : b >= a)
                return 0;
            return a === -b && from !== @{[mscorlib]System.Char} && to !== @{[mscorlib]System.Char} ? 2 : -1;
            ")]
        private extern static int GetNumberConversion(Type from, Type to);

        [Script(@"
            if (baseType.@{[mscorlib]System.Type::IsInterface}) {
                @{[mscorlib]System.Type::InitializeBaseInterfaces([mscorlib]System.Type)}(type);
                return !!type.@{[mscorlib]System.Type::baseInterfaces}[baseType.@{[mscorlib]System.Type::FullName}];
            }
            while (type && type !== baseType)
                type = type.@{[mscorlib]System.Type::BaseType};
            return !!type;
            ")]
        private extern static bool IsBaseOf(Type baseType, Type type);

        // False at the first element that does not fit; as in .NET, the ones before it are copied.
        // An enum boxed in an object is a bare number, or an int box when it is a constant.
        // A box does not know its struct type, so its interfaces are found by the struct types it is an instance of.
        [Script(@"
            var src = sourceArray.@{[mscorlib]System.ArrayG`1::innerArray},
                dst = destinationArray.@{[mscorlib]System.ArrayG`1::innerArray},
                target = @{[mscorlib]System.Array::GetCheckedType([mscorlib]System.Type)}(to),
                box = from.@{[mscorlib]System.Type::IsStruct} || from.@{[mscorlib]System.Type::IsEnum},
                unbox = target.@{[mscorlib]System.Type::IsStruct} || target.@{[mscorlib]System.Type::IsEnum},
                types = @{[mscorlib]System.Type::typeMapping},
                i, value, fits, name;
            for (i = 0; i < length; i++) {
                value = src[sourceIndex + i];
                if (value === null || typeof value === 'undefined')
                    fits = !unbox || target !== to;
                else if (box) {
                    fits = true;
                    value = @{[mscorlib]System.Type::BoxTypeInstance([mscorlib]System.Type, [mscorlib]System.Object)}(from, value);
                } else {
                    fits = typeof value !== 'function' && target.@{[mscorlib]System.Type::IsInstanceOfType([mscorlib]System.Object)}(value);
                    if (unbox && typeof value === 'object')
                        value = value.@{[mscorlib]System.ValueType::boxedValue};
                    fits = fits || target.@{[mscorlib]System.Type::IsEnum} && typeof value === 'number';
                    if (!fits)
                        for (name in types)
                            fits = fits || types[name].@{[mscorlib]System.Type::IsStruct} && value instanceof types[name] && @{[mscorlib]System.Array::IsBaseOf([mscorlib]System.Type, [mscorlib]System.Type)}(target, types[name]);
                }
                if (!fits)
                    return false;
                dst[destinationIndex + i] = value;
            }
            return true;
            ")]
        private extern static bool ConvertElements(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length, Type from, Type to);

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