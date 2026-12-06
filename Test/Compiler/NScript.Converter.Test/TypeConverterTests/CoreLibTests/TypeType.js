Function.typeId = "b";
Type__typeMapping = null;
Type__importedKeys = null;
Type__importedKeyCount = 0;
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
      return instance.boxedValue;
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
  else if (type.isStruct)
    return instance.boxedValue;
  else
    return instance;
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
ptyp_.isInstanceOfType = function Type__IsInstanceOfType(instance) {
  if (instance === null || typeof instance === "undefined")
    return false;
  if (this === Object)
    return true;
  if (!this.isInterface)
    return instance instanceof this || instance !== null && instance.constructor == this;
  else if (!instance.constructor.baseInterfaces)
    Type__InitializeBaseInterfaces(instance.constructor);
  return instance.constructor.baseInterfaces && instance.constructor.baseInterfaces[this.fullName];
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
Type__RegisterReferenceType(Function, "System.Type", Object, []);