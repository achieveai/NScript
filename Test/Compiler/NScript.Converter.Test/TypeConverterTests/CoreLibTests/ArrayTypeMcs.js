function Array__Sort(T, array, comparator) {
  var ArrayG_$T$_;
  ArrayG_$T$_ = ArrayG(T, true);
  array.sort(comparator);
}
function Array__Copya(sourceArray, destinationArray, length) {
  Array__Copy(sourceArray, 0, destinationArray, 0, length);
}
function Array__Copy(sourceArray, sourceIndex, destinationArray, destinationIndex, length) {
  var from, to, conversion;
  if (Object__IsNullOrUndefined(sourceArray))
    throw ArgumentNullException_factory("sourceArray");
  if (Object__IsNullOrUndefined(destinationArray))
    throw ArgumentNullException_factory("destinationArray");
  if (length < 0)
    throw ArgumentOutOfRangeException_factory("length");
  if (sourceIndex < 0)
    throw ArgumentOutOfRangeException_factory("sourceIndex");
  if (destinationIndex < 0)
    throw ArgumentOutOfRangeException_factory("destinationIndex");
  if (sourceIndex + length > sourceArray.gl())
    throw ArgumentException_factory("sourceArray");
  if (destinationIndex + length > destinationArray.gl())
    throw ArgumentException_factory("destinationArray");
  from = Array__GetElementType(sourceArray);
  to = Array__GetElementType(destinationArray);
  conversion = Array__GetConversion(from, to);
  if (conversion < 0)
    throw ArrayTypeMismatchException_factory(Array__NameOf(from) + " to " + Array__NameOf(to));
  if (conversion == 1) {
    if (!Array__ConvertElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length, from, to))
      throw InvalidCastException_factory(Array__NameOf(from) + " to " + Array__NameOf(to));
    return;
  }
  Array__CopyElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length);
  if (conversion == 2)
    Array__Reinterpret(destinationArray, destinationIndex, length, to);
}
function Array__CopyElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length) {
  var src, dst, i;
  src = sourceArray.innerArray, dst = destinationArray.innerArray;
  if (src.buffer && dst.buffer)
    dst.set(src.subarray(sourceIndex, sourceIndex + length), destinationIndex);
  else if (sourceIndex < destinationIndex) {
    for (i = length - 1; i >= 0; i--)
      dst[destinationIndex + i] = src[sourceIndex + i];
  }
  else
    for (i = 0; i < length; i++)
      dst[destinationIndex + i] = src[sourceIndex + i];
}
function Array__GetElementType(value) {
  var type;
  type = typeof value === "function" ? value : value.constructor;
  return type.prototype instanceof ArrayImpl ? type.genericParameters[0] : undefined;
}
function Array__GetCheckedType(type) {
  if (type && type.isNullable)
    type = type.genericParameters[0];
  if (!type || type === Array || type === Number || type === Function || type.prototype instanceof Function || type.genericClosure || type.prototype instanceof ArrayImpl)
    return null;
  return type.isInterface === true || Type__typeMapping[type.fullName] === type ? type : null;
}
function Array__NameOf(type) {
  return Object__IsNullOrUndefined(type) ? "an array of another bundle" : type.fullName;
}
function Array__Reinterpret(destinationArray, destinationIndex, length, to) {
  var dst, views, view, i;
  dst = destinationArray.innerArray, views = [SByte, Int8Array, Byte, Uint8Array, Int16, Int16Array, UInt16, Uint16Array, Int32, Int32Array, UInt32, Uint32Array, Single, Float32Array], view = views[views.indexOf(to) + 1];
  for (i = destinationIndex; views.indexOf(to) >= 0 && i < destinationIndex + length; i++)
    dst[i] = view.of(dst[i])[0];
}
function Array__GetConversion(from, to) {
  var source, target, isValue, toValue;
  if (from === to && !Object__IsNullOrUndefined(from))
    return 0;
  if (Array__IsVariantReferenceCopy(from, to))
    return 0;
  if (to === ArrayImpl && !Object__IsNullOrUndefined(from) && !Object__IsNullOrUndefined(Array__GetElementType(from)))
    return 0;
  source = Array__GetCheckedType(from);
  target = Array__GetCheckedType(to);
  if (target === null)
    return source !== null && !Object__IsNullOrUndefined(to) ? 1 : -1;
  if (source === null)
    return to !== Object ? -1 : !Object__IsNullOrUndefined(from) && from.isStruct ? 1 : 0;
  isValue = source.isStruct || source.isEnum;
  toValue = target.isStruct || target.isEnum;
  if (isValue && toValue)
    return source === from && target === to ? Array__GetNumberConversion(source, target) : -1;
  if (Array__IsBaseOf(target, source))
    return isValue ? 1 : 0;
  return !isValue && (Array__IsBaseOf(source, target) || !toValue && (source.isInterface || target.isInterface)) ? 1 : -1;
}
function Array__GetNumberConversion(from, to) {
  var types, sizes, a, b;
  types = [SByte, Int16, Int32, Int64, Byte, Char, UInt16, UInt32, UInt64, Single, Double], sizes = [ -8, -16, -32, -64, 8, 16, 16, 32, 64, 65, 66], a = from.isEnum ? 0 : sizes[types.indexOf(from)], b = to.isEnum ? 0 : sizes[types.indexOf(to)];
  if (b > 64 ? a <= b : a === 0 || b === 0 ? a <= 64 && b <= 64 : a < 0 ? b <= a : b < 0 ? -b > a : b >= a)
    return b === 65 && a !== 65 ? 2 : 0;
  return a === -b && from !== Char && to !== Char ? 2 : -1;
}
function Array__IsVariantReferenceCopy(from, to) {
  return !!from && !!to && !from.isStruct && !to.isStruct && !!(from.genericClosure || to.genericClosure) && Type__IsReferenceAssignable(to, from);
}
function Array__IsBaseOf(baseType, type) {
  if (baseType === Object)
    return true;
  if (baseType.isInterface) {
    Type__InitializeBaseInterfaces(type);
    return type.baseInterfaces[baseType.fullName] === baseType;
  }
  while (type && type !== baseType)
    type = type.baseType;
  return !!type;
}
function Array__ConvertElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length, from, to) {
  var src, dst, target, box, unbox, types, i, value, fits, name;
  src = sourceArray.innerArray, dst = destinationArray.innerArray, target = Array__GetCheckedType(to), box = from.isStruct || from.isEnum, unbox = !!target && (target.isStruct || target.isEnum), types = Type__typeMapping;
  for (i = 0; i < length; i++) {
    value = src[sourceIndex + i];
    if (value === null || typeof value === "undefined")
      fits = target ? !unbox || target !== to : !to.isStruct;
    else if (!target) {
      fits = to === Function ? typeof value === "function" && !!value.typeId && !value.isDelegate : Object.getPrototypeOf(value) === to.prototype;
      if (fits && to.isStruct)
        value = value.boxedValue;
    }
    else if (box) {
      fits = true;
      value = Type__BoxTypeInstance(from, value);
    }
    else {
      fits = typeof value !== "function" && Object.getPrototypeOf(value) !== null && target.isInstanceOfType(value);
      if (unbox && typeof value === "object")
        value = value.boxedValue;
      fits = fits || target.isEnum && typeof value === "number";
      if (!fits)
        for (name in types)
          if (!fits)
            fits = types[name].isStruct && value instanceof types[name] && Array__IsBaseOf(target, types[name]);
    }
    if (!fits)
      return false;
    dst[destinationIndex + i] = value;
  }
  return true;
}
function ArrayImpl() { }
ArrayImpl.typeId = "b";
function ArrayImpl__Sort(T, array, comparator) {
  var ArrayG_$T$_;
  ArrayG_$T$_ = ArrayG(T, true);
  array.sort(comparator);
}
ptyp_ = ArrayImpl.prototype;
ptyp_.__ctor = function ArrayImpl____ctor() { };
ptyp_.system__Collections__IEnumerable__GetEnumerator = function ArrayImpl__System__Collections__IEnumerable__GetEnumerator() {
  return this.genum();
};
ptyp_.system__Collections__IList__get_IsFixedSize = function ArrayImpl__System__Collections__IList__get_IsFixedSize() {
  return true;
};
ptyp_.system__Collections__IList__get_IsReadOnly = function ArrayImpl__System__Collections__IList__get_IsReadOnly() {
  return false;
};
ptyp_.system__Collections__IList__get_Item = function ArrayImpl__System__Collections__IList__get_Item(index) {
  return this.gv(index);
};
ptyp_.system__Collections__IList__set_Item = function ArrayImpl__System__Collections__IList__set_Item(index, value) {
  this.sv(index, value);
};
ptyp_.system__Collections__IList__Add = function ArrayImpl__System__Collections__IList__Add(value) {
  throw NotSupportedException_factory();
};
ptyp_.system__Collections__IList__Clear = function ArrayImpl__System__Collections__IList__Clear() {
  throw NotSupportedException_factory();
};
ptyp_.system__Collections__IList__Insert = function ArrayImpl__System__Collections__IList__Insert(index, value) {
  throw NotSupportedException_factory();
};
ptyp_.system__Collections__IList__Remove = function ArrayImpl__System__Collections__IList__Remove(value) {
  throw NotSupportedException_factory();
};
ptyp_.system__Collections__IList__RemoveAt = function ArrayImpl__System__Collections__IList__RemoveAt(index) {
  throw NotSupportedException_factory();
};
ptyp_.system__Collections__ICollection__get_Count = function ArrayImpl__System__Collections__ICollection__get_Count() {
  return this.gl();
};
ptyp_.system__Collections__ICollection__get_IsSynchronized = function ArrayImpl__System__Collections__ICollection__get_IsSynchronized() {
  return false;
};
ptyp_.system__Collections__ICollection__get_SyncRoot = function ArrayImpl__System__Collections__ICollection__get_SyncRoot() {
  return this;
};
ptyp_.V_GetEnumerator_c = ptyp_.system__Collections__IEnumerable__GetEnumerator;
ptyp_.V_get_IsFixedSize_d = ptyp_.system__Collections__IList__get_IsFixedSize;
ptyp_.V_get_IsReadOnly_d = ptyp_.system__Collections__IList__get_IsReadOnly;
ptyp_.V_get_Item_d = ptyp_.system__Collections__IList__get_Item;
ptyp_.V_set_Item_d = ptyp_.system__Collections__IList__set_Item;
ptyp_.V_Add_d = ptyp_.system__Collections__IList__Add;
ptyp_.V_Clear_d = ptyp_.system__Collections__IList__Clear;
ptyp_.V_Insert_d = ptyp_.system__Collections__IList__Insert;
ptyp_.V_Remove_d = ptyp_.system__Collections__IList__Remove;
ptyp_.V_RemoveAt_d = ptyp_.system__Collections__IList__RemoveAt;
ptyp_.V_get_Count_e = ptyp_.system__Collections__ICollection__get_Count;
ptyp_.V_get_IsSynchronized_e = ptyp_.system__Collections__ICollection__get_IsSynchronized;
ptyp_.V_get_SyncRoot_e = ptyp_.system__Collections__ICollection__get_SyncRoot;
ptyp_.V_Contains_d = function(arg0) {
  return this.cons(arg0);
};
ptyp_.V_IndexOf_d = function(arg0) {
  return this.iof(arg0);
};
ptyp_.V_CopyTo_e = function(arg0, arg1) {
  return this.cpt(arg0, arg1);
};
Type__RegisterReferenceType(ArrayImpl, "System.Array", Object, [IList, ICollection, IEnumerable]);
function NativeArray$1__GetNativeArray(array) {
  return array ? array.innerArray : null;
}
function NativeArray$1__GetNativeArraya(array) {
  return array ? array.nativeArray : null;
}
function NativeArray$1__Concat(this_, arrays) {
  return this_.concat.apply(this_, arrays.nativeArray);
}
function NativeArray$1__Concata(this_, array) {
  return this_.concat(array);
}
function NativeArray$1__Concatb(this_, array, array2) {
  return this_.concat(array, array2);
}
function NativeArray$1__Concatc(this_, array, array2, array3) {
  return this_.concat(array, array2, array3);
}
function NativeArray$1__Splice(this_, index, howMany, elements) {
  var newArray, rv;
  newArray = elements.innerArray;
  newArray.unshift(howMany);
  newArray.unshift(index);
  rv = this_.splice.apply(this_, newArray);
  newArray.shift();
  newArray.shift();
  return rv;
}
function NativeArray$1__IndexOf(this_, value, startIndex) {
  startIndex = startIndex < 0 ? 0 : startIndex;
  return this_.indexOf(value, startIndex);
}
function NativeArray$1__InsertAt(this_, index, value) {
  if (index < 0 || index > this_.length)
    throw new Error("Index out of range");
  this_.splice(index, 0, value);
}
function NativeArray$1__InsertRangeAt(this_, index, values) {
  if (index < 0 || index > this_.length)
    throw new Error("Index out of range");
  values.unshift(0);
  values.unshift(index);
  this_.splice.apply(this_, values);
  values.shift();
  values.shift();
}
function NativeArray$1__RemoveAt(this_, index) {
  if (index < 0 || index > this_.length)
    throw new Error("Index out of range");
  this_.splice(index, 1);
}
function NativeArray$1__op_Implicit(n) {
  return !n ? null : n.get_innerArray();
}
function ArrayG(T, _callStatiConstructor) {
  var ArrayG$1_$T$_, T$5b$5d_$T$_, Enumerator_$T$_, IList$1_$T$_, ICollection$1_$T$_, IEnumerable$1_$T$_, __initTracker;
  if (ArrayG["9" + (T.typeId || Type__KeyOf(T))])
    return ArrayG["9" + (T.typeId || Type__KeyOf(T))];
  ArrayG["9" + (T.typeId || Type__KeyOf(T))] = ArrayG$1_$T$_ = function System__ArrayG$1() { };
  ArrayG$1_$T$_.genericParameters = [T];
  ArrayG$1_$T$_.genericClosure = ArrayG;
  ArrayG$1_$T$_.typeId = "f$" + (T.typeId || Type__KeyOf(T)) + "$";
  IList$1_$T$_ = ILista(T, _callStatiConstructor);
  ICollection$1_$T$_ = ICollectiona(T, _callStatiConstructor);
  IEnumerable$1_$T$_ = IEnumerablea(T, _callStatiConstructor);
  ArrayG$1_$T$_.isNumber = function ArrayG$1__IsNumber(value) {
    return typeof value === "number";
  };
  ArrayG$1_$T$_.holdsNumber = function ArrayG$1__HoldsNumber(value) {
    return typeof value.boxedValue === "number";
  };
  ArrayG$1_$T$_.boxedValue = function ArrayG$1__BoxedValue(value) {
    return value.boxedValue;
  };
  ArrayG$1_$T$_.__ctora = function System_ArrayG$1_factory(size) {
    var this_;
    this_ = new ArrayG$1_$T$_();
    this_.__ctora(size);
    return this_;
  };
  ArrayG$1_$T$_.__ctor = function System_ArrayG$1_factorya(nativeArray) {
    var this_;
    this_ = new ArrayG$1_$T$_();
    this_.__ctorb(nativeArray);
    return this_;
  };
  ptyp_ = new ArrayImpl();
  ArrayG$1_$T$_.prototype = ptyp_;
  ptyp_.innerArray = null;
  ptyp_.__ctora = function ArrayG$1____ctor(size) {
    var def, i;
    this.__ctor(); {
      this.innerArray = new Array(size);
      def = Type__GetDefaultValueStatic(T);
      for (i = 0; i < size; i++)
        this.innerArray[i] = def;
    }
  };
  ptyp_.__ctorb = function ArrayG$1____ctora(nativeArray) {
    this.__ctor();
    this.innerArray = nativeArray;
  };
  ptyp_.get_length = function ArrayG$1__get_Length() {
    return this.innerArray.length;
  };
  ptyp_.get_item = function ArrayG$1__get_Item(index) {
    var arr;
    arr = this.innerArray;
    if (index < 0 || index >= arr.length)
      throw new Error("index " + index + " out of range");
    return arr[index];
  };
  ptyp_.set_item = function ArrayG$1__set_Item(index, value) {
    var arr;
    arr = this.innerArray;
    if (index < 0 || index >= arr.length)
      throw new Error("index " + index + " out of range");
    return arr[index] = value;
  };
  ptyp_.system__Collections__Generic__ICollection_$T$___get_IsReadOnly = function ArrayG$1__System__Collections__Generic__ICollection_$T$___get_IsReadOnly() {
    return false;
  };
  ptyp_.system__Collections__Generic__ICollection_$T$___get_Count = function ArrayG$1__System__Collections__Generic__ICollection_$T$___get_Count() {
    return this.innerArray.length;
  };
  ptyp_.get_innerArray = function ArrayG$1__get_InnerArray() {
    return this.innerArray;
  };
  ptyp_.clone = function ArrayG$1__Clone() {
    return ArrayG$1_$T$_.__ctor(this.innerArray.slice(0, this.innerArray.length));
  };
  ptyp_.contains = function ArrayG$1__Contains(item) {
    return this.indexOf(item) >= 0;
  };
  ptyp_.indexOf = function ArrayG$1__IndexOf(item) {
    return this.indexOfa(item, 0);
  };
  ptyp_.indexOfa = function ArrayG$1__IndexOfa(item, startIndex) {
    var array, i, element;
    array = this.innerArray;
    if (startIndex < 0 || startIndex > array.length)
      throw ArgumentOutOfRangeException_factory("startIndex");
    if (item == null) {
      if (T.isStruct)
        return -1;
      for (i = startIndex; i < array.length; i++)
        if (Type__BoxTypeInstance(T, array[i]) == null)
          return i;
      return -1;
    }
    if (!T.isInstanceOfType(item))
      return -1;
    if (T.isStruct)
      return NativeArray$1__IndexOf(array, Type__UnBoxTypeInstance(T, item), startIndex);
    for (i = startIndex; i < array.length; i++) {
      element = Type__BoxTypeInstance(T, array[i]);
      if (Object__ReferenceEquals(element, item) || ValueType.isInstanceOfType(element) && element.V_Equals(item))
        return i;
    }
    return -1;
  };
  ptyp_.reverse = function ArrayG$1__Reverse() {
    this.innerArray.reverse();
  };
  ptyp_.sort = function ArrayG$1__Sort(compareCallback) {
    this.innerArray.sort(compareCallback);
  };
  ptyp_.getValue = function ArrayG$1__GetValue(index) {
    this.checkIndex(index);
    return Type__BoxTypeInstance(T, this.get_item(index));
  };
  ptyp_.setValue = function ArrayG$1__SetValue(index, value) {
    this.checkIndex(index);
    if (value == null)
      this.set_item(index, Type__GetDefaultValueStatic(T));
    else if (T.isInstanceOfType(value))
      this.set_item(index, Type__UnBoxTypeInstance(T, value));
    else if (!T.isEnum && ArrayG$1_$T$_.isNumber(Type__GetDefaultValueStatic(T)) && ValueType.isInstanceOfType(value) && ArrayG$1_$T$_.holdsNumber(value))
      this.set_item(index, ArrayG$1_$T$_.boxedValue(value));
    else
      throw InvalidCastException_factorya();
  };
  ptyp_.checkIndex = function ArrayG$1__CheckIndex(index) {
    if (index < 0 || index >= this.innerArray.length)
      throw IndexOutOfRangeException_factory();
  };
  ptyp_.indexOfb = function ArrayG$1__IndexOfb(item) {
    return NativeArray$1__IndexOf(this.innerArray, item, 0);
  };
  ptyp_.system__Collections__Generic__IList_$T$___Insert = function ArrayG$1__System__Collections__Generic__IList_$T$___Insert(index, item) {
    throw new Error("Not Implemented.");
  };
  ptyp_.system__Collections__Generic__IList_$T$___RemoveAt = function ArrayG$1__System__Collections__Generic__IList_$T$___RemoveAt(index) {
    throw new Error("Not Implemented.");
  };
  ptyp_.system__Collections__Generic__ICollection_$T$___Add = function ArrayG$1__System__Collections__Generic__ICollection_$T$___Add(item) {
    throw new Error("Not Implemented.");
  };
  ptyp_.system__Collections__Generic__ICollection_$T$___Clear = function ArrayG$1__System__Collections__Generic__ICollection_$T$___Clear() {
    throw new Error("Not Implemented.");
  };
  ptyp_.containsa = function ArrayG$1__Containsa(item) {
    return NativeArray$1__IndexOf(this.innerArray, item, 0) != -1;
  };
  ptyp_.copyTo = function ArrayG$1__CopyTo(arr, index) {
    var nativeArray, length, nativeArrDst, i;
    nativeArray = this.innerArray;
    length = nativeArray.length;
    nativeArrDst = NativeArray$1__op_Implicit(arr);
    if (nativeArrDst.length < index + nativeArray.length)
      throw new Error("can't copy, dest array too small.");
    for (i = 0; i < length; i++)
      nativeArrDst[i + index] = nativeArray[i];
  };
  ptyp_.copyToa = function ArrayG$1__CopyToa(array, index) {
    var arr;
    arr = Type__CastType(T$5b$5d_$T$_, array);
    this.copyTo(arr, index);
  };
  ptyp_.system__Collections__Generic__ICollection_$T$___Remove = function ArrayG$1__System__Collections__Generic__ICollection_$T$___Remove(item) {
    return NativeArray$1__IndexOf(this.innerArray, item, 0) != -1;
  };
  ptyp_.getEnumerator = function ArrayG$1__GetEnumerator() {
    return Enumerator_$T$_.__ctor(this);
  };
  ptyp_.system__Collections__Generic__IEnumerable_$T$___GetEnumerator = function ArrayG$1__System__Collections__Generic__IEnumerable_$T$___GetEnumerator() {
    return Enumerator_$T$_.__ctor(this);
  };
  ptyp_.V_get_IsReadOnly_g = ptyp_.system__Collections__Generic__ICollection_$T$___get_IsReadOnly;
  ptyp_.V_get_Count_g = ptyp_.system__Collections__Generic__ICollection_$T$___get_Count;
  ptyp_.V_Insert_h = ptyp_.system__Collections__Generic__IList_$T$___Insert;
  ptyp_.V_RemoveAt_h = ptyp_.system__Collections__Generic__IList_$T$___RemoveAt;
  ptyp_.V_Add_g = ptyp_.system__Collections__Generic__ICollection_$T$___Add;
  ptyp_.V_Clear_g = ptyp_.system__Collections__Generic__ICollection_$T$___Clear;
  ptyp_.V_Remove_g = ptyp_.system__Collections__Generic__ICollection_$T$___Remove;
  ptyp_.V_GetEnumerator_i = ptyp_.system__Collections__Generic__IEnumerable_$T$___GetEnumerator;
  ptyp_.gl = ptyp_.get_length;
  ptyp_.cl = ptyp_.clone;
  ptyp_.cons = ptyp_.contains;
  ptyp_.genum = ptyp_.getEnumerator;
  ptyp_.iof = ptyp_.indexOf;
  ptyp_.iof1 = ptyp_.indexOfa;
  ptyp_.rev = ptyp_.reverse;
  ptyp_.gv = ptyp_.getValue;
  ptyp_.sv = ptyp_.setValue;
  ptyp_.cpt = ptyp_.copyToa;
  ptyp_.V_get_Item_h = ptyp_.get_item;
  ptyp_.V_set_Item_h = ptyp_.set_item;
  ptyp_.V_IndexOf_h = ptyp_.indexOfb;
  ptyp_.V_Contains_g = ptyp_.containsa;
  ptyp_.V_CopyTo_g = ptyp_.copyTo;
  Type__RegisterReferenceType(ArrayG$1_$T$_, "System.ArrayG`1<" + T.fullName + ">", ArrayImpl, [IList$1_$T$_, IList, ICollection, IEnumerable, ICollection$1_$T$_, IEnumerable$1_$T$_]);
  ArrayG$1_$T$_._tri = function() {
    if (__initTracker)
      return;
    __initTracker = true;
    T$5b$5d_$T$_ = ArrayG(T, true);
    Enumerator_$T$_ = Enumerator(T, true);
  };
  if (_callStatiConstructor)
    ArrayG$1_$T$_._tri();
  return ArrayG$1_$T$_;
}