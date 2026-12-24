Function.typeId = "b";
Type__typeMapping = null;
Type__importedKeys = null;
Type__importedKeyCount = 0;
Type__variantCycle = false;
Type__variantDepth = 0;
Type__closedSlots = null;
function Type__GetType(typeName) {
  return Type__CastType(Function, Type__typeMapping[typeName]);
}
function Type__op_Equality(left, right) {
  return left === right;
}
function Type__op_Inequality(left, right) {
  return left !== right;
}
function Type__GetInterfaces(this_) {
  return this_.interfaces;
}
function Type__CachedVariantMatch(target, source) {
  var cache, rv;
  if (!source)
    return false;
  cache = source.variantMatches;
  if (!cache)
    source.variantMatches = cache = new Map();
  rv = cache.get(target);
  if (rv === null) {
    Type__variantCycle = true;
    return false;
  }
  if (typeof rv === "undefined") {
    cache.set(target, null);
    ++Type__variantDepth;
    rv = Type__VariantMatch(target, source);
    --Type__variantDepth;
    if (cache.size > 64 && Type__variantDepth)
      cache["delete"](target);
    else {
      if (cache.size > 64)
        cache.clear();
      cache.set(target, rv || !Type__variantCycle || !Type__variantDepth ? rv : undefined);
    }
    if (!Type__variantDepth)
      Type__variantCycle = false;
  }
  return rv;
}
function Type__IsReferenceAssignable(target, source) {
  var t;
  if (target === source)
    return true;
  if (!target || !source || source.isStruct)
    return false;
  if (target === Object)
    return true;
  if (target.isInterface) {
    if (!source.baseInterfaces)
      Type__InitializeBaseInterfaces(source);
    if (source.baseInterfaces && source.baseInterfaces[target.fullName] === target)
      return true;
  }
  else
    for (t = source.baseType; t; t = t.baseType)
      if (t === target)
        return true;
  return !!target.genericClosure && Type__CachedVariantMatch(target, source);
}
function Type__VariantMatch(target, source) {
  var closure, variance, targetArgs, element, interfaces, i, candidate, args, ok, k, t, s, v;
  closure = target.genericClosure;
  variance = target.genericVariance;
  targetArgs = target.genericParameters;
  element = source.genericClosure === ArrayG ? source.genericParameters[0] : null;
  interfaces = source.interfaces || [];
  for (i = -1; i < interfaces.length; i++) {
    candidate = i < 0 ? source : interfaces[i];
    args = candidate.genericParameters;
    ok = candidate.genericClosure === closure && args.length === targetArgs.length;
    for (k = 0; ok && k < args.length; k++) {
      t = targetArgs[k];
      s = args[k];
      v = variance ? variance.charAt(k) : "n";
      if (element && s === element && args.length === 1)
        v = "o";
      if (t === s)
        ok = true;
      else if (v === "o")
        ok = Type__IsReferenceAssignable(t, s);
      else if (v === "i")
        ok = Type__IsReferenceAssignable(s, t);
      else
        ok = false;
    }
    if (ok)
      return true;
  }
  return false;
}
function Type__InterfaceDispatcher(prefix, count) {
  return function() {
      return this[Type__FindInterfaceSlot(this, prefix, arguments[count] || null)].apply(this, arguments);
  };
}
function Type__FindInterfaceSlot(instance, prefix, iface) {
  var name, ctor, slots, cache, ifaces, i;
  if (iface) {
    name = prefix + iface.typeId;
    if (instance[name])
      return name;
  }
  ctor = instance.constructor;
  slots = ctor.dispatchSlots;
  if (!slots)
    ctor.dispatchSlots = slots = { };
  cache = slots[prefix];
  if (!cache)
    slots[prefix] = cache = new Map();
  name = cache.get(iface);
  if (!name) {
    ifaces = ctor.interfaces || [];
    for (i = 0; !name && i < ifaces.length; i++)
      if (instance[prefix + ifaces[i].typeId] && (!iface || iface.genericClosure === ifaces[i].genericClosure && Type__VariantMatch(iface, ifaces[i])))
        name = prefix + ifaces[i].typeId;
    if (!name)
      throw new Error("No method " + prefix + (iface ? iface.fullName : "") + " on " + ctor.fullName);
    cache.set(iface, name);
  }
  return name;
}
function Type__ClosedSlotName(prefix, iface) {
  var name;
  name = prefix + iface.typeId;
  if (!Type__closedSlots)
    Type__closedSlots = { };
  if (!Type__closedSlots[name])
    Type__closedSlots[name] = [prefix, iface];
  return name;
}
function Type__ResolveSlotName(instance, name) {
  var owner;
  owner = Type__closedSlots && Type__closedSlots[name];
  return name in instance || !owner ? name : Type__FindInterfaceSlot(instance, owner[0], owner[1]);
}
function Type__KeyOf(type) {
  var keys, key;
  keys = Type__importedKeys;
  if (!keys)
    Type__importedKeys = keys = new WeakMap();
  key = keys.get(type);
  if (!key) {
    key = "@" + ++Type__importedKeyCount;
    keys.set(type, key);
  }
  return key;
}
function Type__AsType(this_, instance) {
  return this_.isInstanceOfType(instance) ? instance : null;
}
function Type__CastType(this_, instance) {
  if (this_.isInstanceOfType(instance) || instance === null || typeof instance === "undefined") {
    if (this_.isStruct)
      return Type__UnBoxTypeInstance(this_, instance);
    return instance;
  }
  throw "InvalidCast to " + this_.fullName;
}
function Type__ToLocaleString(this_) {
  return this_.fullName ? this_.fullName : this_.name;
}
function Type__ToString(this_) {
  return this_.fullName ? this_.fullName : this_.name;
}
function Type__AS(obj) {
  return obj;
}
function Type__RegisterReferenceType(this_, typeName, parentType, interfaces) {
  this_.isClass = true;
  this_.fullName = typeName;
  this_.baseType = parentType;
  this_.interfaces = parentType ? interfaces.concat(parentType.interfaces) : interfaces;
  if (!Type__typeMapping)
    Type__typeMapping = { };
  Type__typeMapping[this_.fullName] = this_;
  if (this_.prototype)
    this_.prototype.constructor = this_;
}
function Type__HideMembers(prototype) {
  var keys, i;
  keys = Object.keys(prototype);
  for (i = 0; i < keys.length; i++)
    Object.defineProperty(prototype, keys[i], {
      "enumerable": false
    });
}
function Type__RegisterStructType(this_, typeName, interfaces) {
  this_.isStruct = true;
  this_.fullName = typeName;
  this_.baseType = ValueType;
  if (this_.prototype)
    this_.prototype.constructor = this_;
  if (this_.prototype)
    this_.prototype.toJSON = Type__BoxToJson;
  this_.interfaces = interfaces;
  if (!Type__typeMapping)
    Type__typeMapping = { };
  Type__typeMapping[this_.fullName] = this_;
}
function Type__BoxToJson() {
  var v;
  v = this.boxedValue;
  return typeof v === "undefined" ? this : v;
}
function Type__RegisterInterface(this_, typeName) {
  this_.isInterface = true;
  this_.fullName = typeName;
}
function Type__RegisterVariantInterface(this_, typeName, variance) {
  this_.isInterface = true;
  this_.fullName = typeName;
  this_.genericVariance = variance;
}
function Type__RegisterEnum(this_, typeName, isFlag) {
  var enumStrToValueMap, valueToStr, lowerStrToValue, keys, i, key;
  this_.isEnum = true;
  this_.isStruct = true;
  this_.fullName = typeName;
  if (this_.prototype)
    this_.prototype.constructor = this_;
  this_.isFlagEnum = isFlag;
  this_.baseType = Enum;
  enumStrToValueMap = this_.enumStrToValueMap;
  valueToStr = { };
  lowerStrToValue = { };
  keys = { }.constructor.keys(enumStrToValueMap);
  for (i = 0; i < keys.length; i++) {
    key = keys[i];
    valueToStr[enumStrToValueMap[key]] = key;
    lowerStrToValue[key.toLowerCase()] = enumStrToValueMap[key];
  }
  this_.enumValueToStrMap = valueToStr;
  this_.enumLowerStrToValueMap = lowerStrToValue;
  if (!Type__typeMapping)
    Type__typeMapping = { };
  Type__typeMapping[this_.fullName] = this_;
}
function Type__BoxTypeInstance(type, instance) {
  if (type.isNullable)
    return type.nullableBox(instance);
  else if (type.isStruct)
    return new type(instance);
  else
    return instance;
}
function Type__MatchValue(type, instance, value) {
  return typeof instance === typeof value ? instance : instance instanceof type ? instance.boxedValue : undefined;
}
function Type__LegacyValue(instance) {
  return instance instanceof Enum ? instance.boxedValue : instance;
}
function Type__UnBoxTypeInstance(type, instance) {
  if (type.isNullable && instance === null)
    return null;
  else if (typeof instance !== "object")
    return Type__RawValue(type, instance);
  else if (type.isStruct) {
    if (!(instance instanceof Number))
      return instance.boxedValue;
    if ((type.isNullable ? type.genericParameters[0] : type) !== Number)
      return Type__InvalidRawValue(type);
    return Number.prototype.valueOf.call(instance);
  }
  else
    return instance;
}
function Type__RawValue(type, instance) {
  if (!type.isStruct || type.isNullable || typeof instance === typeof type.getDefaultValue())
    return instance;
  return Type__InvalidRawValue(type);
}
function Type__InvalidRawValue(type) {
  throw InvalidCastException_factory("Unable to cast a raw value to " + type.fullName + ".");
}
function Type__GetDefaultConstructor(type) {
  if (type.isStruct)
    return type.getDefaultValue;
  else if (type.defaultConstructor)
    return type.defaultConstructor;
  else
    return function() {
        return null;
    };
}
function Type__GetDefaultValueStatic(type) {
  if (type.isStruct)
    return type.getDefaultValue();
  if (type.isEnum)
    return 0;
  return null;
}
function Type__InitializeBaseInterfaces(type) {
  var rv, baseType, baseInterfaces, keys, i, key, interfaces, idx;
  if (!type.baseInterfaces) {
    rv = { };
    baseType = type.baseType;
    if (baseType != null && baseType != Object) {
      if (baseType)
        Type__InitializeBaseInterfaces(baseType);
      baseInterfaces = baseType.baseInterfaces;
      if (baseInterfaces) {
        keys = { }.constructor.keys(baseInterfaces);
        for (i = 0; i < keys.length; i++) {
          key = keys[i];
          rv[key] = baseInterfaces[key];
        }
      }
    }
    interfaces = type.interfaces;
    if (interfaces)
      for (idx = 0; idx < interfaces.length; idx++)
        rv[interfaces[idx].fullName] = interfaces[idx];
    type.baseInterfaces = rv;
  }
}
function Type____ctor(this_) { }
function Type_factory() {
  var this_;
  this_ = new Function();
  Type____ctor(this_);
  return this_;
}
Function.defaultConstructor = Type_factory;
ptyp_ = Function.prototype;
ptyp_.isDelegate = false;
ptyp_.isClass = false;
ptyp_.isEnum = false;
ptyp_.isStruct = false;
ptyp_.isInterface = false;
ptyp_.isNullable = false;
ptyp_.baseType = null;
ptyp_.fullName = null;
ptyp_.typeId = null;
ptyp_.baseInterfaces = null;
ptyp_.boxedValue = null;
ptyp_.enumValueToStrMap = null;
ptyp_.enumStrToValueMap = null;
ptyp_.enumLowerStrToValueMap = null;
ptyp_.isFlagEnum = false;
ptyp_.interfaces = null;
ptyp_.genericVariance = null;
ptyp_.variantMatches = null;
ptyp_.dispatchSlots = null;
ptyp_.isInstanceOfType = function Type__IsInstanceOfType(instance) {
  var hit;
  if (instance === null || typeof instance === "undefined")
    return false;
  if (this === Object)
    return true;
  if (!this.isInterface) {
    if (instance instanceof this || instance !== null && instance.constructor == this)
      return true;
    if (this.isStruct && typeof instance !== "object")
      return typeof instance === typeof this.getDefaultValue();
    return !!this.genericClosure && Type__CachedVariantMatch(this, instance.constructor);
  }
  else if (!instance.constructor.baseInterfaces)
    Type__InitializeBaseInterfaces(instance.constructor);
  hit = instance.constructor.baseInterfaces && instance.constructor.baseInterfaces[this.fullName];
  if (hit && (hit === this || !this.genericClosure || hit.genericClosure !== this.genericClosure))
    return true;
  return !!this.genericClosure && Type__CachedVariantMatch(this, instance.constructor);
};
ptyp_.defaultConstructor = function Type__DefaultConstructor() {
  if (this.isStruct)
    return this.getDefaultValue;
  throw "Default constructor not implemented";
};
ptyp_.getDefaultValue = function Type__GetDefaultValue() {
  return null;
};
ptyp_.nullableBox = function Type__NullableBox(instance) {
  return null;
};
ptyp_.toLocaleString = function() {
  return Type__ToLocaleString(this);
};
ptyp_.toString = function() {
  return Type__ToString(this);
};
Type__HideMembers(ptyp_);
Type__RegisterReferenceType(Function, "System.Type", Object, []);