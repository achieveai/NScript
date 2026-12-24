namespace System
{
    using System.Collections;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [Extended]
    [ScriptName("Function")]
    public class Type
    {
        /// <summary>
        /// Backing field for typeMapping.
        /// </summary>
        [Implement]
        private readonly static Dictionary typeMapping;

        /// <summary>
        /// Type keys of the imported types, see KeyOf.
        /// </summary>
        [Implement]
        private static object importedKeys;

        [Implement]
        private static int importedKeyCount;

        /// <summary>
        /// Set when a variance check met a pair it was already checking, until the outermost check
        /// ends (variantDepth); see CachedVariantMatch.
        /// </summary>
        [Implement]
        private static bool variantCycle;

        [Implement]
        private static int variantDepth;

        [Implement]
        public readonly bool IsDelegate;

        [Implement]
        public readonly bool IsClass;

        [Implement]
        public readonly bool IsEnum;

        [Implement]
        public readonly bool IsStruct;

        [Implement]
        public readonly bool IsInterface;

        [Implement]
        public readonly bool IsNullable;

        [Implement]
        public readonly Type BaseType;

        [Implement]
        public readonly string FullName;

        [IntrinsicField]
        public readonly string Name;

        [Implement]
        public readonly string TypeId;

        [Implement]
        private readonly Dictionary baseInterfaces;

        /// <summary>
        /// This is pointer that is used to store boxed value.
        /// </summary>
        [Implement]
        private readonly object boxedValue;

        /// <summary>
        /// Mapping for enum value to it's string (used for ToString call).
        /// </summary>
        [Implement]
        private readonly object enumValueToStrMap;

        /// <summary>
        /// Mapping from enum string to value (used for Parsing).
        /// </summary>
        [Implement]
        private readonly object enumStrToValueMap;

        /// <summary>
        /// Mapping from enum string to value (used for Parsing).
        /// </summary>
        [Implement]
        private readonly object enumLowerStrToValueMap;

        /// <summary>
        /// Is enum a flags enum.
        /// </summary>
        [Implement]
        private readonly bool isFlagEnum;

        /// <summary>
        /// Backing field for interfaces.
        /// </summary>
        [Implement]
        private readonly Type[] interfaces;

        /// <summary>
        /// Variance of a generic interface's type parameters, one letter each: "o" out, "i" in,
        /// "n" invariant. Undefined when none is variant. Set by RegisterVariantInterface.
        /// </summary>
        [Implement]
        private readonly string genericVariance;

        /// <summary>
        /// Answers of IsInstanceOfType for generic interfaces and arrays that this type matches only by
        /// variance (or does not match): a JS Map by the target type itself, as two imported types may
        /// share a full name. Kept apart from baseInterfaces, which derived types copy.
        /// </summary>
        [Implement]
        private readonly object variantMatches;

        /// <summary>
        /// The slot name each call to a doubled interface's method resolved to, when the class has no
        /// slot for the exact interface the call passed (see FindInterfaceSlot): by slot prefix, then a
        /// JS Map by the interface type itself.
        /// </summary>
        [Implement]
        private readonly Dictionary dispatchSlots;

        /// <summary>
        /// The prefix and interface of each slot name ClosedSlotName made, by the name.
        /// </summary>
        [Implement]
        private readonly static Dictionary closedSlots;

        /// <summary>
        /// Generic Closure (root) for generic type.
        /// </summary>
        private readonly object genericClosure;

        /// <summary>
        /// Generic Parameters for a generic type.
        /// </summary>
        private readonly Type[] genericParameters;

        [PreserveName]
        [IntrinsicField]
        internal readonly object Prototype;

        public static Type GetType(string typeName)
        {
            return (Type)Type.typeMapping[typeName];
        }

        [IntrinsicOperator]
        [Script("return left === right;")]
        public static extern bool operator ==(Type left, Type right);

        [IntrinsicOperator]
        [Script("return left !== right;")]
        public static extern bool operator !=(Type left, Type right);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static extern Type GetTypeFromHandle(RuntimeTypeHandle typeHandle);

        public Type[] GetInterfaces()
        {
            return this.interfaces;
        }

        public extern bool IsAssignableFrom(Type type);

        // A raw value, as server JSON gives, is a value of a struct type by the rule a cast to it
        // follows (RawValue, #232): when it has the JS type of the type's values (#241).
        [Script(@"
            var hit;
            if (instance === null || typeof instance === 'undefined')
                return false;
            if (this === @{[mscorlib]System.Object})
                return true;
            if (!this.@{[mscorlib]System.Type::IsInterface}) {
                if (instance instanceof this || (instance !== null && instance.constructor == this))
                    return true;
                if (this.@{[mscorlib]System.Type::IsStruct} && typeof instance !== 'object')
                    return typeof instance === typeof this.@{[mscorlib]System.Type::GetDefaultValue()}();
                return !!this.@{[mscorlib]System.Type::genericClosure}
                    && @{[mscorlib]System.Type::CachedVariantMatch([mscorlib]System.Type, [mscorlib]System.Type)}(this, instance.constructor);
            }
            else if (!instance.constructor.@{[mscorlib]System.Type::baseInterfaces})
                @{[mscorlib]System.Type::InitializeBaseInterfaces([mscorlib]System.Type)}(instance.constructor);

            // A name hit counts if it is this type, or another bundle's (its own closure). In one bundle,
            // two instantiations can share a name: an imported type argument has no FullName.
            hit = instance.constructor.@{[mscorlib]System.Type::baseInterfaces}
                && instance.constructor.@{[mscorlib]System.Type::baseInterfaces}[this.@{[mscorlib]System.Type::FullName}];
            if (hit && (hit === this || !this.@{[mscorlib]System.Type::genericClosure}
                    || hit.@{[mscorlib]System.Type::genericClosure} !== this.@{[mscorlib]System.Type::genericClosure}))
                return true;
            return !!this.@{[mscorlib]System.Type::genericClosure}
                && @{[mscorlib]System.Type::CachedVariantMatch([mscorlib]System.Type, [mscorlib]System.Type)}(this, instance.constructor);
            ")]
        [KeepInstanceUsage]
        public extern bool IsInstanceOfType(object instance);

        /// <summary>
        /// VariantMatch, kept on the source type by the target type, so a repeated cast costs one
        /// lookup. A source keeps at most 64 settled targets: an outermost check past that starts the
        /// source's cache over, and a nested one keeps no result (its pair is only marked while it is
        /// checked). A program that cycles through more than 64 targets of one source checks them again.
        /// A pair met again while it is checked (class C : I&lt;I&lt;C&gt;&gt; with interface
        /// I&lt;in T&gt;, cast to I&lt;C&gt;) is false there, as in the CLR. A false that leaned on
        /// such a pair is kept only for the outermost check, whose answer is then settled.
        /// </summary>
        [Script(@"
            var cache, rv;
            if (!source)
                return false;
            cache = source.@{[mscorlib]System.Type::variantMatches};
            if (!cache)
                source.@{[mscorlib]System.Type::variantMatches} = cache = new @:Map();
            rv = cache.get(target);
            if (rv === null) {
                @{[mscorlib]System.Type::variantCycle} = true;
                return false;
            }
            if (typeof rv === 'undefined') {
                cache.set(target, null);
                ++@{[mscorlib]System.Type::variantDepth};
                rv = @{[mscorlib]System.Type::VariantMatch([mscorlib]System.Type, [mscorlib]System.Type)}(target, source);
                --@{[mscorlib]System.Type::variantDepth};
                if (cache.size > 64 && @{[mscorlib]System.Type::variantDepth})
                    cache['delete'](target);
                else {
                    if (cache.size > 64)
                        cache.clear();
                    cache.set(target, rv || !@{[mscorlib]System.Type::variantCycle} || !@{[mscorlib]System.Type::variantDepth} ? rv : undefined);
                }
                if (!@{[mscorlib]System.Type::variantDepth})
                    @{[mscorlib]System.Type::variantCycle} = false;
            }
            return rv;
            ")]
        private static extern bool CachedVariantMatch(Type target, Type source);

        /// <summary>
        /// Whether a value of type source is a target by a reference conversion, as C# allows: the same
        /// type, a base class, an implemented interface (with variance), or an array whose element type
        /// converts so. A value type converts only to itself (boxing is not a reference conversion).
        /// An interface is matched by identity, not only by its name: IList&lt;TextAreaElement&gt; and
        /// IList&lt;TableElement&gt; may share one.
        /// </summary>
        [Script(@"
            var t;
            if (target === source)
                return true;
            if (!target || !source || source.@{[mscorlib]System.Type::IsStruct})
                return false;
            if (target === @{[mscorlib]System.Object})
                return true;
            if (target.@{[mscorlib]System.Type::IsInterface}) {
                if (!source.@{[mscorlib]System.Type::baseInterfaces})
                    @{[mscorlib]System.Type::InitializeBaseInterfaces([mscorlib]System.Type)}(source);
                if (source.@{[mscorlib]System.Type::baseInterfaces}
                    && source.@{[mscorlib]System.Type::baseInterfaces}[target.@{[mscorlib]System.Type::FullName}] === target)
                    return true;
            } else {
                for (t = source.@{[mscorlib]System.Type::BaseType}; t; t = t.@{[mscorlib]System.Type::BaseType})
                    if (t === target)
                        return true;
            }

            return !!target.@{[mscorlib]System.Type::genericClosure}
                && @{[mscorlib]System.Type::CachedVariantMatch([mscorlib]System.Type, [mscorlib]System.Type)}(target, source);
            ")]
        private static extern bool IsReferenceAssignable(Type target, Type source);

        /// <summary>
        /// Whether source is a closed generic type target by variance. Source is checked itself, then
        /// each interface it implements, against target's generic definition. Per type argument:
        /// the same type always; an out argument by a reference conversion; an in argument by the
        /// reverse one. An array of S also counts its IList&lt;S&gt;, ICollection&lt;S&gt;,
        /// IEnumerable&lt;S&gt; and S[] as covariant in S, as .NET does.
        /// </summary>
        [Script(@"
            var closure = target.@{[mscorlib]System.Type::genericClosure};
            var variance = target.@{[mscorlib]System.Type::genericVariance};
            var targetArgs = target.@{[mscorlib]System.Type::genericParameters};
            var element = source.@{[mscorlib]System.Type::genericClosure} === @{[mscorlib]System.ArrayG`1}
                ? source.@{[mscorlib]System.Type::genericParameters}[0]
                : null;
            var interfaces = source.@{[mscorlib]System.Type::interfaces} || [];
            var i, k, candidate, args, ok, t, s, v;
            for (i = -1; i < interfaces.length; i++) {
                candidate = i < 0 ? source : interfaces[i];
                args = candidate.@{[mscorlib]System.Type::genericParameters};
                ok = candidate.@{[mscorlib]System.Type::genericClosure} === closure && args.length === targetArgs.length;
                for (k = 0; ok && k < args.length; k++) {
                    t = targetArgs[k];
                    s = args[k];
                    v = variance ? variance.charAt(k) : 'n';
                    if (element && s === element && args.length === 1)
                        v = 'o';
                    if (t === s)
                        ok = true;
                    else if (v === 'o')
                        ok = @{[mscorlib]System.Type::IsReferenceAssignable([mscorlib]System.Type, [mscorlib]System.Type)}(t, s);
                    else if (v === 'i')
                        ok = @{[mscorlib]System.Type::IsReferenceAssignable([mscorlib]System.Type, [mscorlib]System.Type)}(s, t);
                    else
                        ok = false;
                }

                if (ok)
                    return true;
            }

            return false;
            ")]
        private static extern bool VariantMatch(Type target, Type source);

        /// <summary>
        /// The slot of a method of a doubled interface (one some class implements twice, as
        /// C : IPair&lt;int&gt;, IPair&lt;string&gt;) on a class that implements it twice. A call to it passes the
        /// interface type after its count arguments; the slot runs the method FindInterfaceSlot names.
        /// </summary>
        [Script(@"
            return function() {
                return this[@{[mscorlib]System.Type::FindInterfaceSlot([mscorlib]System.Object, [mscorlib]System.String, [mscorlib]System.Type)}(this, prefix, arguments[count] || null)].apply(this, arguments);
            };
            ")]
        internal static extern object InterfaceDispatcher(string prefix, int count);

        /// <summary>
        /// The name of the slot of a doubled interface's method that instance runs for interface iface:
        /// prefix + iface's type id when instance has it, else that of the first instantiation it has
        /// that converts to iface by variance, else of the first one (no iface: a call that passed no
        /// type). The name, not the function, is kept per class and prefix, so a live patch of the slot
        /// reaches it.
        /// </summary>
        [Script(@"
            var name, ctor, slots, cache, ifaces, i;
            if (iface) {
                name = prefix + iface.@{[mscorlib]System.Type::TypeId};
                if (instance[name])
                    return name;
            }

            ctor = instance.constructor;
            slots = ctor.@{[mscorlib]System.Type::dispatchSlots};
            if (!slots)
                ctor.@{[mscorlib]System.Type::dispatchSlots} = slots = {};
            cache = slots[prefix];
            if (!cache)
                slots[prefix] = cache = new @:Map();
            name = cache.get(iface);
            if (!name) {
                ifaces = ctor.@{[mscorlib]System.Type::interfaces} || [];
                for (i = 0; !name && i < ifaces.length; i++)
                    if (instance[prefix + ifaces[i].@{[mscorlib]System.Type::TypeId}]
                            && (!iface || iface.@{[mscorlib]System.Type::genericClosure} === ifaces[i].@{[mscorlib]System.Type::genericClosure}
                                && @{[mscorlib]System.Type::VariantMatch([mscorlib]System.Type, [mscorlib]System.Type)}(iface, ifaces[i])))
                        name = prefix + ifaces[i].@{[mscorlib]System.Type::TypeId};
                if (!name)
                    throw new @:Error('No method ' + prefix + (iface ? iface.@{[mscorlib]System.Type::FullName} : '') + ' on ' + ctor.@{[mscorlib]System.Type::FullName});
                cache.set(iface, name);
            }

            return name;
            ")]
        private static extern string FindInterfaceSlot(object instance, string prefix, Type iface);

        /// <summary>
        /// The name of the slot of a doubled interface's method for one instantiation, as a delegate
        /// binds it: prefix + iface's type id. The name is remembered with its prefix and interface, so
        /// ResolveSlotName finds the slot on an instance that implements the interface only by variance.
        /// </summary>
        [Script(@"
            var name = prefix + iface.@{[mscorlib]System.Type::TypeId};
            if (!@{[mscorlib]System.Type::closedSlots})
                @{[mscorlib]System.Type::closedSlots} = {};
            if (!@{[mscorlib]System.Type::closedSlots}[name])
                @{[mscorlib]System.Type::closedSlots}[name] = [prefix, iface];
            return name;
            ")]
        internal static extern string ClosedSlotName(string prefix, Type iface);

        /// <summary>
        /// The slot a delegate binds for name: name itself, unless instance lacks it and ClosedSlotName
        /// made it, then the slot FindInterfaceSlot names for its interface.
        /// </summary>
        [Script(@"
            var owner = @{[mscorlib]System.Type::closedSlots} && @{[mscorlib]System.Type::closedSlots}[name];
            return name in instance || !owner
                ? name
                : @{[mscorlib]System.Type::FindInterfaceSlot([mscorlib]System.Object, [mscorlib]System.String, [mscorlib]System.Type)}(instance, owner[0], owner[1]);
            ")]
        internal static extern string ResolveSlotName(object instance, string name);

        /// <summary>
        /// Gets what a generic type uses for a type argument that has no TypeId: an imported type.
        /// The key is kept here, and not on the constructor, which other bundles share. No TypeId
        /// has an '@'.
        /// </summary>
        [Script(@"
            var key, keys = @{[mscorlib]System.Type::importedKeys};
            if (!keys)
                @{[mscorlib]System.Type::importedKeys} = keys = new @:WeakMap();
            key = keys.get(type);
            if (!key) {
                key = ""@"" + ++@{[mscorlib]System.Type::importedKeyCount};
                keys.set(type, key);
            }
            return key;
            ")]
        private static extern string KeyOf(Type type);

        [Script(@"return this.@{[mscorlib]System.Type::IsInstanceOfType([mscorlib]System.Object)}(instance) ? instance : null;")]
        public extern object AsType(object instance);

        [Script(@"
            if (this.@{[mscorlib]System.Type::IsInstanceOfType([mscorlib]System.Object)}(instance) || instance === null || typeof instance === ""undefined"") {
                if (this.@{[mscorlib]System.Type::IsStruct})
                    return @{[mscorlib]System.Type::UnBoxTypeInstance([mscorlib]System.Type, [mscorlib]System.Object)}(this, instance);
                return instance;
            }

            throw ""InvalidCast to "" + this.@{[mscorlib]System.Type::FullName};
            ")]
        public extern object CastType(object instance);

        [Script(@"return this.@{[mscorlib]System.Type::FullName} ? this.@{[mscorlib]System.Type::FullName} : this.name;")]
        public extern override string ToLocaleString();

        [Script(@"return this.@{[mscorlib]System.Type::FullName} ? this.@{[mscorlib]System.Type::FullName} : this.name;")]
        public extern override string ToString();

        [Script(@"return obj;")]
        [IgnoreGenericArguments]
        public extern static TTo AS<TFrom, TTo>(TFrom obj);

        [Script(@"
            this.@{[mscorlib]System.Type::IsClass} = true;
            this.@{[mscorlib]System.Type::FullName} = typeName;
            this.@{[mscorlib]System.Type::BaseType} = parentType;
            this.@{[mscorlib]System.Type::interfaces} = parentType ? interfaces.concat(parentType.@{[mscorlib]System.Type::interfaces}) : interfaces;
            if (!@{[mscorlib]System.Type::typeMapping}) { @{[mscorlib]System.Type::typeMapping} = {}; }
            @{[mscorlib]System.Type::typeMapping}[this.@{[mscorlib]System.Type::FullName}] = this;
            if (this.prototype) this.prototype.constructor = this;
        ")]
        internal extern void RegisterReferenceType(
            string typeName,
            Type parentType,
            Type[] interfaces);

        // An [Extended] type writes its members onto a JavaScript prototype, such as Object.prototype.
        // Hidden from for...in, they do not show as keys of every object, nor of a Dictionary (#179).
        // It hides every enumerable key the prototype has; the native ones of Object, Function and Array are not enumerable.
        [Script(@"
            var keys = @:Object.keys(prototype);
            for (var i = 0; i < keys.length; i++) @:Object.defineProperty(prototype, keys[i], { enumerable: false });
        ")]
        internal static extern void HideMembers(object prototype);

        [Script(@"
            this.@{[mscorlib]System.Type::IsStruct} = true;
            this.@{[mscorlib]System.Type::FullName} = typeName;
            this.@{[mscorlib]System.Type::BaseType} = @{[mscorlib]System.ValueType};
            if (this.prototype) this.prototype.constructor = this;
            if (this.prototype) this.prototype.toJSON = @{[mscorlib]System.Type::BoxToJson()};
            this.@{[mscorlib]System.Type::interfaces} = interfaces;
            if (!@{[mscorlib]System.Type::typeMapping}) { @{[mscorlib]System.Type::typeMapping} = {}; }
            @{[mscorlib]System.Type::typeMapping}[this.@{[mscorlib]System.Type::FullName}] = this;
        ")]
        internal extern void RegisterStructType(
            string typeName,
            Type[] interfaces);

        // JSON.stringify calls this on a box, so a boxed value serializes as the value. It is
        // static so that "this" stays the box: an instance [Script] body has "this" rewritten.
        // A plain struct shares the prototype but has no boxed value, so it serializes itself.
        [Script(@"
            var v = this.@{[mscorlib]System.ValueType::boxedValue};
            return typeof v === ""undefined"" ? this : v;
        ")]
        private static extern object BoxToJson();

        [Script(@"
            this.@{[mscorlib]System.Type::IsInterface} = true;
            this.@{[mscorlib]System.Type::FullName} = typeName;
        ")]
        internal extern void RegisterInterface(
            string typeName);

        [Script(@"
            this.@{[mscorlib]System.Type::IsInterface} = true;
            this.@{[mscorlib]System.Type::FullName} = typeName;
            this.@{[mscorlib]System.Type::genericVariance} = variance;
        ")]
        internal extern void RegisterVariantInterface(
            string typeName,
            string variance);

        [Script(@"
            this.@{[mscorlib]System.Type::IsEnum} = true;
            this.@{[mscorlib]System.Type::IsStruct} = true;
            this.@{[mscorlib]System.Type::FullName} = typeName;
            if (this.prototype) this.prototype.constructor = this;
            this.@{[mscorlib]System.Type::isFlagEnum} = isFlag;
            this.@{[mscorlib]System.Type::BaseType} = @{[mscorlib]System.Enum};
            var enumStrToValueMap = this.@{[mscorlib]System.Type::enumStrToValueMap};
            var valueToStr = {};
            var lowerStrToValue = {};
            var keys = ({}).constructor.keys(enumStrToValueMap);
            var i;
            for(i = 0; i < keys.length; i++)
            {
                var key = keys[i];
                valueToStr[enumStrToValueMap[key]] = key;
                lowerStrToValue[key.toLowerCase()] = enumStrToValueMap[key];
            }

            this.@{[mscorlib]System.Type::enumValueToStrMap} = valueToStr;
            this.@{[mscorlib]System.Type::enumLowerStrToValueMap} = lowerStrToValue;
            if (!@{[mscorlib]System.Type::typeMapping}) { @{[mscorlib]System.Type::typeMapping} = {}; }
            @{[mscorlib]System.Type::typeMapping}[this.@{[mscorlib]System.Type::FullName}] = this;
        ")]
        internal extern void RegisterEnum(
            string typeName,
            bool isFlag);


        [Script(@"
            if (type.@{[mscorlib]System.Type::IsNullable}) {
              return type.@{[mscorlib]System.Type::NullableBox([mscorlib]System.Object)}(instance);
            } else if (type.@{[mscorlib]System.Type::IsStruct}) {
              return new (type)(instance);
            } else {
              return instance;
            }")]
        private extern static object BoxTypeInstance(Type type, object instance);

        // What a constant or relational pattern compares, on a value that may hold a box: a raw JS
        // value of the constant's JS type (as JSON gives), the value in a box of the type, or undefined.
        [Script(@"return typeof instance === typeof value ? instance
                : instance instanceof type ? instance.@{[mscorlib]System.ValueType::boxedValue} : undefined;")]
        private extern static object MatchValue(Type type, object instance, object value);

        // What an untyped constant (a library compiled before PR #172) compares: the value, or the
        // number in an enum box, as enums were bare numbers then.
        [Script(@"return instance instanceof @{[mscorlib]System.Enum} ? instance.@{[mscorlib]System.ValueType::boxedValue} : instance;")]
        private extern static object LegacyValue(object instance);

        // A box is an object. A value that is not, such as a raw number from JSON, goes to RawValue.
        // The box of a decimal is a JavaScript Number object, which has no boxedValue and is no other struct.
        [Script(@"
            if (type.@{[mscorlib]System.Type::IsNullable} && instance === null) {
              return null;
            } else if (typeof instance !== ""object"") {
              return @{[mscorlib]System.Type::RawValue([mscorlib]System.Type, [mscorlib]System.Object)}(type, instance);
            } else if (type.@{[mscorlib]System.Type::IsStruct}) {
              if (!(instance instanceof @:Number))
                return instance.@{[mscorlib]System.ValueType::boxedValue};
              if ((type.@{[mscorlib]System.Type::IsNullable} ? type.@{[mscorlib]System.Type::genericParameters}[0] : type) !== @:Number)
                return @{[mscorlib]System.Type::InvalidRawValue([mscorlib]System.Type)}(type);
              return @:Number.prototype.valueOf.call(instance);
            } else {
              return instance;
            }")]
        private extern static object UnBoxTypeInstance(Type type, object instance);

        // A raw value is the value when it has the JS type of the type's values: a number for a number
        // type or enum, a bool for bool (#219, #232). A nullable takes any raw value, as since #219.
        // Anything else, undefined too, is no value of the type, as in .NET.
        [Script(@"
            if (!type.@{[mscorlib]System.Type::IsStruct} || type.@{[mscorlib]System.Type::IsNullable}
                || typeof instance === typeof type.@{[mscorlib]System.Type::GetDefaultValue()}()) {
              return instance;
            }
            return @{[mscorlib]System.Type::InvalidRawValue([mscorlib]System.Type)}(type);")]
        private extern static object RawValue(Type type, object instance);

        private static object InvalidRawValue(Type type)
        {
            throw new InvalidCastException("Unable to cast a raw value to " + type.FullName + ".");
        }

        [Script(@"
            if (type.@{[mscorlib]System.Type::IsStruct}) return type.@{[mscorlib]System.Type::GetDefaultValue()};
            else if (type.@{[mscorlib]System.Type::DefaultConstructor()}) return type.@{[mscorlib]System.Type::DefaultConstructor()};
            else return function() { return null; };")]
        private extern static object GetDefaultConstructor(Type type);

        // An enum is a bare number at run time, so its default is 0 (O10).
        [Script(@"
            if (type.@{[mscorlib]System.Type::IsStruct}) return type.@{[mscorlib]System.Type::GetDefaultValue()}();
            if (type.@{[mscorlib]System.Type::IsEnum}) return 0;
            return null;")]
        private extern static object GetDefaultValueStatic(Type type);

        [Script(@"
            if (this.@{[mscorlib]System.Type::IsStruct}) return this.@{[mscorlib]System.Type::GetDefaultValue()};
            throw ""Default constructor not implemented"";")]
        [KeepInstanceUsage]
        private extern object DefaultConstructor();

        [Script("return null;")]
        [KeepInstanceUsage]
        private extern object GetDefaultValue();

        [Script("return null;")]
        [KeepInstanceUsage]
        private extern object NullableBox(object instance);

        [Script(@"
            if (!type.@{[mscorlib]System.Type::baseInterfaces}) {
                var rv = {};
                var baseType = type.@{[mscorlib]System.Type::BaseType};
                if (baseType != null && baseType != @{[mscorlib]System.Object})
                {
                    if (baseType)
                        @{[mscorlib]System.Type::InitializeBaseInterfaces([mscorlib]System.Type)}(baseType);
                    var baseInterfaces = baseType.@{[mscorlib]System.Type::baseInterfaces};
                    if(baseInterfaces)
                    {
                        var keys = ({}).constructor.keys(baseInterfaces);
                        var i;
                        for (i = 0; i < keys.length; i++)
                        {
                            var key = keys[i];
                            rv[key] = baseInterfaces[key];
                        }
                    }
                }

                var interfaces = type.@{[mscorlib]System.Type::interfaces};
                if (interfaces) {
                    var idx;
                    for(idx = 0; idx < interfaces.length; idx++) {
                        rv[interfaces[idx].@{[mscorlib]System.Type::FullName}] = interfaces[idx];
                    }
                }

                type.@{[mscorlib]System.Type::baseInterfaces} = rv;
            }
        ")]
        private extern static void InitializeBaseInterfaces(Type type);
    }
}