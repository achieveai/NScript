namespace System
{
    using System.Runtime.CompilerServices;

    [ScriptName("Function"), IgnoreNamespace]
    public abstract class Delegate
    {
        [PreserveCase]
        private static readonly Delegate Null;

        protected extern Delegate(object target, string method);

        protected extern Delegate(Type target, string method);

        /// <summary>
        /// C# delegate equality: the same function, or combined delegates with the same callbacks in
        /// the same order. The compiler calls this for every delegate == and != except a comparison
        /// with a constant null (#290).
        /// </summary>
        [Script(@"
            var j, leftArr, rightArr;
            if (left == right)
                return true;
            if (!left || !right)
                return false;
            if (typeof left.funcs == ""undefined"")
                return false;
            if (typeof right.funcs == ""undefined"") {
                return false;
            } else {
                leftArr = left.funcs;
                rightArr = right.funcs;
                if (leftArr.length != rightArr.length) return false;
                for(j = 0; j < leftArr.length; ++j) {
                    if (leftArr[j] != rightArr[j]) {
                        return false;
                    }
                }
                return true;
            }
        ")]
        public extern static bool operator == (Delegate left, Delegate right);

        public static bool operator != (Delegate left, Delegate right)
        {
            return !(left == right);
        }

        /// <summary>
        /// As in C#: a null operand returns the other one, so one handler stays that handler.
        /// </summary>
        [Script(@"
            var rv, funcs;
            if (b == null)
                return a == null ? null : a;
            if (a == null)
                return b;
            funcs = typeof a.funcs != ""undefined"" ? a.funcs.concat() : [a];
            funcs = funcs.concat(typeof b.funcs != ""undefined"" ? b.funcs : [b]);
            rv = @{[mscorlib]System.Delegate::CreateJoinedArray([mscorlib]System.NativeArray)}(funcs);
            rv.@{[mscorlib]System.Type::FullName} = 'Multicast Delegate';
            return rv;
        ")]
        public static extern Delegate Combine(Delegate a, Delegate b);

        [Script(@"
            if (!func.@{[mscorlib]System.Type::IsDelegate}) {
                return func.@{[mscorlib]System.Type::IsDelegate} = true;
            }
            return func;
        ")]
        public static extern Delegate Create(Function func);

        [Script(@"
            if (!(functionName in instance))
                functionName = @{[mscorlib]System.Type::ResolveSlotName([mscorlib]System.Object, [mscorlib]System.String)}(instance, functionName);
            var rv, func = instance[functionName];
            var fn = ""__@"" + functionName;
            if (!(fn in instance)) {
                instance[fn] = function() {
                    return func.apply(instance, arguments);
                };
                instance[fn].@{[mscorlib]System.Type::FullName} = (instance.constructor.@{[mscorlib]System.Type::FullName} || instance.constructor.name) + '::' + functionName;
                instance[fn].@{[mscorlib]System.Type::IsDelegate} = true;
            }

            return instance[fn];
        ")]
        internal static extern Delegate Create(
            string functionName,
            object instance);

        /// <summary>
        /// Dev mode's <see cref="Create(string, object)"/>: the delegate reads the method from
        /// the instance at each call, so a live patch reaches handlers bound before it.
        /// </summary>
        [Script(@"
            if (!(functionName in instance))
                functionName = @{[mscorlib]System.Type::ResolveSlotName([mscorlib]System.Object, [mscorlib]System.String)}(instance, functionName);
            var fn = ""__@"" + functionName;
            if (!(fn in instance)) {
                instance[fn] = function() {
                    return instance[functionName].apply(instance, arguments);
                };
                instance[fn].@{[mscorlib]System.Type::FullName} = (instance.constructor.@{[mscorlib]System.Type::FullName} || instance.constructor.name) + '::' + functionName;
                instance[fn].@{[mscorlib]System.Type::IsDelegate} = true;
            }

            return instance[fn];
        ")]
        internal static extern Delegate CreateLateBound(
            string functionName,
            object instance);

        [Script(@"
            var fn = ""__@"" + functionName;
            if (!(fn in instance)) {
                instance[fn] = function() {
                    return f.apply(instance, [instance].concat(Array.prototype.slice.call(arguments)));
                };
                instance[fn].@{[mscorlib]System.Type::FullName} = '::' + functionName;
                instance[fn].@{[mscorlib]System.Type::IsDelegate} = true;
            }

            return instance[fn];
        ")]
        internal static extern Delegate StaticInstanceCreate(
            string functionName,
            object instance,
            Function f);

        [Script(@"
            var rv, i, fn = ""__@"" + functionName;
            for(i = 0; i < genericArguments.length; ++i) {
                fn = fn + ""_@"" + (genericArguments[i].@{[mscorlib]System.Type::TypeId} || @{[mscorlib]System.Type::KeyOf([mscorlib]System.Type)}(genericArguments[i])) + ""@"";
            }
            if (!(fn in instanceOrType)) {
                instanceOrType[fn] = function() {
                    return f.apply(instanceOrType, genericArguments.concat(Array.prototype.slice.call(arguments)));
                };
                instanceOrType[fn].@{[mscorlib]System.Type::FullName} = (instanceOrType.constructor.@{[mscorlib]System.Type::FullName} || instanceOrType.constructor.name) + '::' + functionName;
                instanceOrType[fn].@{[mscorlib]System.Type::IsDelegate} = true;
            }

            return instanceOrType[fn];
        ")]
        internal static extern Delegate CreateGeneric(
            string functionName,
            object instanceOrType,
            Function f,
            NativeArray genericArguments);

        [Script(@"
            return @{[mscorlib]System.Delegate::CreateGeneric([mscorlib]System.String, [mscorlib]System.Object, [mscorlib]System.Function, [mscorlib]System.NativeArray)}(
                functionName,
                instance,
                instance[functionName],
                genericArguments);
            ")]
        internal static extern Delegate CreateInstanceGeneric(
            string functionName,
            object instance,
            NativeArray genericArguments);

        [Script(@"
            var rv, i, j, idx, fullMatch, valArr;
            if (source == null)
                return null;
            if (value == null)
                return source;
            if (source == value)
                return null;
            if (typeof source.funcs == ""undefined"")
                return source;
            var newArr = [].concat(source.funcs);
            if (typeof value.funcs != ""undefined"") {
                valArr= value.funcs;
                for(i = newArr.length - valArr.length; i >= 0; --i) {
                    fullMatch = true;
                    for(j = 0; j < valArr.length; ++j) {
                        if (newArr[i + j] != valArr[j]) {
                            fullMatch = false;
                            break;
                        }
                    }

                    if (fullMatch) {
                        newArr.splice(i, valArr.length);
                        break;
                    }
                }
            } else {
                for(i = newArr.length -1; i >= 0; --i) {
                    if (newArr[i] === value) {
                        newArr.splice(i, 1);
                        break;
                    }
                }
            }

            if (newArr.length == 0)
                return null;
            else if (newArr.length == 1)
                return newArr[0];
            else if (newArr.length == source.funcs.length)
                return source;
            rv = @{[mscorlib]System.Delegate::CreateJoinedArray([mscorlib]System.NativeArray)}(newArr);
            rv.@{[mscorlib]System.Type::FullName} = 'Multicast Delegate';
            return rv;
        ")]
        public static extern Delegate Remove(Delegate source, Delegate value);

        /// <summary>
        /// <c>new D(source)</c> over a delegate value (#295). As in C#, a null source throws, and the
        /// result is one callback that runs <paramref name="source"/>: removing it from a delegate
        /// that holds <paramref name="source"/> removes nothing, while two wrappers over the same
        /// source are equal. The compiler emits this call; user code writes <c>new D(source)</c>.
        /// </summary>
        public static Delegate FromDelegate(Delegate source)
        {
            if (source == null)
            {
                throw new ArgumentException("Delegate to an instance method cannot have null 'this'.");
            }

            return Forwarder(source);
        }

        /// <summary>
        /// The forwarder for <paramref name="source"/>, cached on it so repeated wrappers are the
        /// same function.
        /// </summary>
        [Script(@"
            var fn = ""__@Invoke"";
            if (!(fn in source)) {
                source[fn] = function() {
                    return source.apply(this, arguments);
                };
                source[fn].@{[mscorlib]System.Type::FullName} = '::Invoke';
                source[fn].@{[mscorlib]System.Type::IsDelegate} = true;
            }

            return source[fn];
        ")]
        private static extern Delegate Forwarder(Delegate source);

        /// <summary>
        /// The combined delegate over <paramref name="array"/>. Its loop index is local to each
        /// call, so a callback that calls the same delegate again does not cut the outer call short.
        /// </summary>
        [Script(@"
            var rv = function() {
                var i, rv1;
                for(i = 0; i < array.length; ++i) rv1 = array[i].apply(null, arguments);
                return rv1;
            };
            rv.funcs = array;
            rv.@{[mscorlib]System.Type::IsDelegate} = true;
            return rv;
        ")]
        private static extern Delegate CreateJoinedArray(NativeArray array);
    }
}

