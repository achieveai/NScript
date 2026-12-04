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
            int conversion = Array.GetConversion(from, to, false);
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

        // The element type of an array, or of an array type; undefined for anything else, also for an array of another bundle.
        [Script(@"
            var type = typeof value === 'function' ? value : value.constructor;
            return type.prototype instanceof @{[mscorlib]System.ArrayImpl} ? type.@{[mscorlib]System.Type::genericParameters}[0] : undefined;
            ")]
        private extern static Type GetElementType(object value);

        // T for a T?. Null for a type that cannot be checked: a type this bundle did not register (an imported type may
        // inherit the FullName of the type its JS constructor extends), a variant generic interface of a reference type,
        // a delegate, and the types that share a JS constructor with others (Array, Type, Delegate, Number, decimal).
        // Closed types of one generic type can share a FullName (an imported type argument has none); the name map keeps one of them.
        [Script(@"
            var known, args, i;
            if (type && type.@{[mscorlib]System.Type::IsNullable})
                type = type.@{[mscorlib]System.Type::genericParameters}[0];
            if (!type || type === @:Array || type === @:Number || type === @:Function || type.prototype instanceof @:Function)
                return null;
            known = @{[mscorlib]System.Type::typeMapping}[type.@{[mscorlib]System.Type::FullName}];
            args = type.@{[mscorlib]System.Type::genericParameters} || [];
            for (i = 0; type.@{[mscorlib]System.Type::isVariant} && i < args.length; i++)
                if (!args[i].@{[mscorlib]System.Type::IsStruct} && !args[i].@{[mscorlib]System.Type::IsEnum})
                    return null;
            return type.@{[mscorlib]System.Type::IsInterface} || known === type
                || known && type.@{[mscorlib]System.Type::genericClosure} && known.@{[mscorlib]System.Type::genericClosure} === type.@{[mscorlib]System.Type::genericClosure} ? type : null;
            ")]
        private extern static Type GetCheckedType(Type type);

        // Gives each copied element the value it has in the element type: the bits of an integer of the same size
        // and the other sign, or a float. Typed arrays did this while copying; 64 bits are kept as they are.
        [Script(@"
            var dst = destinationArray.@{[mscorlib]System.ArrayG`1::innerArray},
                views = [@{[mscorlib]System.SByte}, @:Int8Array, @{[mscorlib]System.Byte}, @:Uint8Array, @{[mscorlib]System.Int16}, @:Int16Array,
                    @{[mscorlib]System.UInt16}, @:Uint16Array, @{[mscorlib]System.Int32}, @:Int32Array, @{[mscorlib]System.UInt32}, @:Uint32Array,
                    @{[mscorlib]System.Single}, @:Float32Array],
                view = views[views.indexOf(to) + 1],
                i;
            for (i = destinationIndex; views.indexOf(to) >= 0 && i < destinationIndex + length; i++)
                dst[i] = view.of(dst[i])[0];
            ")]
        private extern static void Reinterpret(Array destinationArray, int destinationIndex, int length, Type to);

        // 0: the elements are copied as they are, 1: each one is boxed, unboxed or cast, 2: each one is rewritten (Reinterpret),
        // 3: a type cannot be checked, so the elements are copied as they are, -1: mismatch. Element types of two array types
        // compare as .NET casts arrays: a reference type is covariant, a number type takes only itself and an enum (an int[]
        // would be read as a uint[] with its signed values).
        private static int GetConversion(Type from, Type to, bool elements)
        {
            Type source = Array.GetCheckedType(from);
            Type target = Array.GetCheckedType(to);
            if (from == to)
            { return 0; }

            if (source == null || target == null)
            { return 3; }

            bool isValue = source.IsStruct || source.IsEnum;
            bool toValue = target.IsStruct || target.IsEnum;
            if (isValue && toValue)
            {
                int conversion = source == from && target == to ? Array.GetNumberConversion(source, target) : -1;
                return !elements ? conversion : conversion == 0 && Array.GetNumberConversion(target, source) == 0 ? 0 : -1;
            }

            if (elements && (isValue || toValue))
            { return -1; }

            if (!object.IsNullOrUndefined(Array.GetElementType(source)) && !object.IsNullOrUndefined(Array.GetElementType(target)))
            { return Array.GetConversion(Array.GetElementType(source), Array.GetElementType(target), true); }

            if (Array.IsBaseOf(target, source))
            { return isValue ? 1 : 0; }

            return !isValue && (Array.IsBaseOf(source, target) || !toValue && (source.IsInterface || target.IsInterface)) ? 1 : -1;
        }

        // A signed size is negative. An enum does not know its underlying type at run time: 0 goes with any integer.
        // 2: the sign changes, or the value becomes a float.
        [Script(@"
            var types = [@{[mscorlib]System.SByte}, @{[mscorlib]System.Int16}, @{[mscorlib]System.Int32}, @{[mscorlib]System.Int64},
                    @{[mscorlib]System.Byte}, @{[mscorlib]System.Char}, @{[mscorlib]System.UInt16}, @{[mscorlib]System.UInt32},
                    @{[mscorlib]System.UInt64}, @{[mscorlib]System.Single}, @{[mscorlib]System.Double}],
                sizes = [-8, -16, -32, -64, 8, 16, 16, 32, 64, 65, 66],
                a = from.@{[mscorlib]System.Type::IsEnum} ? 0 : sizes[types.indexOf(from)],
                b = to.@{[mscorlib]System.Type::IsEnum} ? 0 : sizes[types.indexOf(to)];
            if (b > 64 ? a <= b : a === 0 || b === 0 ? a <= 64 && b <= 64 : a < 0 ? b <= a : b < 0 ? -b > a : b >= a)
                return b === 65 && a !== 65 ? 2 : 0;
            return a === -b && from !== @{[mscorlib]System.Char} && to !== @{[mscorlib]System.Char} ? 2 : -1;
            ")]
        private extern static int GetNumberConversion(Type from, Type to);

        // Object is the base of an interface too. As in .NET, a T[] is also an IList<U> (ICollection<U>, ...) of each U that
        // a T[] casts to as an array.
        [Script(@"
            var name, interfaces;
            if (baseType === @{[mscorlib]System.Object})
                return true;
            if (baseType.@{[mscorlib]System.Type::IsInterface}) {
                @{[mscorlib]System.Type::InitializeBaseInterfaces([mscorlib]System.Type)}(type);
                interfaces = type.@{[mscorlib]System.Type::baseInterfaces};
                if (interfaces[baseType.@{[mscorlib]System.Type::FullName}])
                    return true;
                if (!(type.prototype instanceof @{[mscorlib]System.ArrayImpl}) || !baseType.@{[mscorlib]System.Type::genericClosure})
                    return false;
                for (name in interfaces)
                    if (interfaces[name].@{[mscorlib]System.Type::genericClosure} === baseType.@{[mscorlib]System.Type::genericClosure}
                        && @{[mscorlib]System.Array::GetConversion([mscorlib]System.Type, [mscorlib]System.Type, [mscorlib]System.Boolean)}(
                            type.@{[mscorlib]System.Type::genericParameters}[0], baseType.@{[mscorlib]System.Type::genericParameters}[0], true) === 0)
                        return true;
                return false;
            }
            while (type && type !== baseType)
                type = type.@{[mscorlib]System.Type::BaseType};
            return !!type;
            ")]
        private extern static bool IsBaseOf(Type baseType, Type type);

        // False at the first element that does not fit; as in .NET, the ones before it are copied.
        // An enum boxed in an object is a bare number, or an int box when it is a constant.
        // A box does not know its struct type, so its interfaces are found by the struct types it is an instance of.
        // An array fits the element type of its covariant array types.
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
                    fits = typeof value !== 'function' && (target.@{[mscorlib]System.Type::IsInstanceOfType([mscorlib]System.Object)}(value)
                        || value instanceof @{[mscorlib]System.ArrayImpl} && @{[mscorlib]System.Array::GetConversion([mscorlib]System.Type, [mscorlib]System.Type, [mscorlib]System.Boolean)}(value.constructor, to, false) === 0);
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