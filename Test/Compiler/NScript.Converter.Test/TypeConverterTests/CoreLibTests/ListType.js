Array.typeId = "b";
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
  conversion = Array__GetConversion(from, to, false);
  if (conversion < 0)
    throw ArrayTypeMismatchException_factory(from.fullName + " to " + to.fullName);
  if (conversion == 1) {
    if (!Array__ConvertElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length, from, to))
      throw InvalidCastException_factory(from.fullName + " to " + to.fullName);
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
  var known, args, i;
  if (type && type.isNullable)
    type = type.genericParameters[0];
  if (!type || type === Array || type === Number || type === Function || type.prototype instanceof Function)
    return null;
  known = Type__typeMapping[type.fullName];
  args = type.genericParameters || [];
  for (i = 0; type.isVariant && i < args.length; i++)
    if (!args[i].isStruct && !args[i].isEnum)
      return null;
  return type.isInterface || known === type || known && type.genericClosure && known.genericClosure === type.genericClosure ? type : null;
}
function Array__Reinterpret(destinationArray, destinationIndex, length, to) {
  var dst, views, view, i;
  dst = destinationArray.innerArray, views = [SByte, Int8Array, Byte, Uint8Array, Int16, Int16Array, UInt16, Uint16Array, Int32, Int32Array, UInt32, Uint32Array, Single, Float32Array], view = views[views.indexOf(to) + 1];
  for (i = destinationIndex; views.indexOf(to) >= 0 && i < destinationIndex + length; i++)
    dst[i] = view.of(dst[i])[0];
}
function Array__GetConversion(from, to, elements) {
  var source, target, isValue, toValue, conversion;
  source = Array__GetCheckedType(from);
  target = Array__GetCheckedType(to);
  if (from === to)
    return 0;
  if (source === null || target === null)
    return 3;
  isValue = source.isStruct || source.isEnum;
  toValue = target.isStruct || target.isEnum;
  if (isValue && toValue) {
    conversion = source === from && target === to ? Array__GetNumberConversion(source, target) : -1;
    return !elements ? conversion : conversion == 0 && Array__GetNumberConversion(target, source) == 0 ? 0 : -1;
  }
  if (elements && (isValue || toValue))
    return -1;
  if (!Object__IsNullOrUndefined(Array__GetElementType(source)) && !Object__IsNullOrUndefined(Array__GetElementType(target)))
    return Array__GetConversion(Array__GetElementType(source), Array__GetElementType(target), true);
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
function Array__IsBaseOf(baseType, type) {
  var interfaces, name;
  if (baseType === Object)
    return true;
  if (baseType.isInterface) {
    Type__InitializeBaseInterfaces(type);
    interfaces = type.baseInterfaces;
    if (interfaces[baseType.fullName])
      return true;
    if (!(type.prototype instanceof ArrayImpl) || !baseType.genericClosure)
      return false;
    for (name in interfaces)
      if (interfaces[name].genericClosure === baseType.genericClosure && Array__GetConversion(type.genericParameters[0], baseType.genericParameters[0], true) === 0)
        return true;
    return false;
  }
  while (type && type !== baseType)
    type = type.baseType;
  return !!type;
}
function Array__ConvertElements(sourceArray, sourceIndex, destinationArray, destinationIndex, length, from, to) {
  var src, dst, target, box, unbox, types, i, value, fits, name;
  src = sourceArray.innerArray, dst = destinationArray.innerArray, target = Array__GetCheckedType(to), box = from.isStruct || from.isEnum, unbox = target.isStruct || target.isEnum, types = Type__typeMapping;
  for (i = 0; i < length; i++) {
    value = src[sourceIndex + i];
    if (value === null || typeof value === "undefined")
      fits = !unbox || target !== to;
    else if (box) {
      fits = true;
      value = Type__BoxTypeInstance(from, value);
    }
    else {
      fits = typeof value !== "function" && (target.isInstanceOfType(value) || value instanceof ArrayImpl && Array__GetConversion(value.constructor, to, false) === 0);
      if (unbox && typeof value === "object")
        value = value.boxedValue;
      fits = fits || target.isEnum && typeof value === "number";
      if (!fits)
        for (name in types)
          fits = fits || types[name].isStruct && value instanceof types[name] && Array__IsBaseOf(target, types[name]);
    }
    if (!fits)
      return false;
    dst[destinationIndex + i] = value;
  }
  return true;
}
Type__RegisterReferenceType(Array, "System.Array", Object, [IList, ICollection, IEnumerable]);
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
function List(T, _callStatiConstructor) {
  var List$1_$T$_, ArrayG$1_$T$_, T$5b$5d_$T$_, ListEnumerator$1_$T$_, IList$1_$T$_, ICollection$1_$T$_, IEnumerable$1_$T$_, __initTracker;
  if (List["9" + (T.typeId || Type__KeyOf(T))])
    return List["9" + (T.typeId || Type__KeyOf(T))];
  List["9" + (T.typeId || Type__KeyOf(T))] = List$1_$T$_ = function System__Collections__Generic__List$1() { };
  List$1_$T$_.genericParameters = [T];
  List$1_$T$_.genericClosure = List;
  List$1_$T$_.typeId = "f$" + (T.typeId || Type__KeyOf(T)) + "$";
  IList$1_$T$_ = ILista(T, _callStatiConstructor);
  ICollection$1_$T$_ = ICollectiona(T, _callStatiConstructor);
  IEnumerable$1_$T$_ = IEnumerablea(T, _callStatiConstructor);
  List$1_$T$_.op_Implicit = function List$1__op_Implicit(n) {
    return n.nativeArray;
  };
  List$1_$T$_.op_Implicita = function List$1__op_Implicita(n) {
    return !n ? null : List$1_$T$_.__ctor(n);
  };
  List$1_$T$_.defaultConstructor = function System_Collections_Generic_List$1_factory() {
    var this_;
    this_ = new List$1_$T$_();
    this_.__ctor();
    return this_;
  };
  List$1_$T$_.__ctora = function System_Collections_Generic_List$1_factorya(capacity) {
    var this_;
    this_ = new List$1_$T$_();
    this_.__ctora(capacity);
    return this_;
  };
  List$1_$T$_.__ctor = function System_Collections_Generic_List$1_factoryb(nativeArray) {
    var this_;
    this_ = new List$1_$T$_();
    this_.__ctorb(nativeArray);
    return this_;
  };
  List$1_$T$_.__ctorb = function System_Collections_Generic_List$1_factoryc(array) {
    var this_;
    this_ = new List$1_$T$_();
    this_.__ctorc(array);
    return this_;
  };
  ptyp_ = List$1_$T$_.prototype;
  ptyp_.nativeArray = null;
  ptyp_.__ctor = function List$1____ctor() {
    this.nativeArray = new Array(0);
  };
  ptyp_.__ctora = function List$1____ctora(capacity) {
    this.nativeArray = new Array(0);
  };
  ptyp_.__ctorb = function List$1____ctorb(nativeArray) {
    this.nativeArray = nativeArray;
  };
  ptyp_.__ctorc = function List$1____ctorc(array) {
    var arrayNativeArray, i; {
      arrayNativeArray = NativeArray$1__GetNativeArray(array);
      if (arrayNativeArray != null)
        this.nativeArray = NativeArray$1__GetNativeArray(array).slice(0, arrayNativeArray.length);
      else {
        this.nativeArray = new Array(arrayNativeArray.length);
        for (i = arrayNativeArray.length - 1; i >= 0; i--)
          this.nativeArray[i] = arrayNativeArray[i];
      }
    }
  };
  ptyp_.get_item = function List$1__get_Item(index) {
    var arr;
    arr = this.nativeArray;
    if (index < 0 || index >= arr.length)
      throw new Error("index " + index + " out of range");
    return arr[index];
  };
  ptyp_.set_item = function List$1__set_Item(index, value) {
    var arr;
    arr = this.nativeArray;
    if (index < 0 || index >= arr.length)
      throw new Error("index " + index + " out of range");
    return arr[index] = value;
  };
  ptyp_.get_innerArray = function List$1__get_InnerArray() {
    return this.nativeArray;
  };
  ptyp_.indexOf = function List$1__IndexOf(item) {
    return NativeArray$1__IndexOf(this.nativeArray, item, 0);
  };
  ptyp_.system__Collections__IList__IndexOf = function List$1__System__Collections__IList__IndexOf(value) {
    if (value == null && T.isInstanceOfType(value))
      return NativeArray$1__IndexOf(this.nativeArray, Type__UnBoxTypeInstance(T, value), 0);
    return -1;
  };
  ptyp_.insert = function List$1__Insert(index, item) {
    NativeArray$1__InsertAt(this.nativeArray, index, item);
  };
  ptyp_.system__Collections__IList__Insert = function List$1__System__Collections__IList__Insert(index, value) {
    this.insert(index, Type__UnBoxTypeInstance(T, value));
  };
  ptyp_.insertRange = function List$1__InsertRange(index, items) {
    NativeArray$1__InsertRangeAt(this.nativeArray, index, NativeArray$1__GetNativeArray(items));
  };
  ptyp_.insertRangea = function List$1__InsertRangea(index, items) {
    NativeArray$1__InsertRangeAt(this.nativeArray, index, items.nativeArray);
  };
  ptyp_.insertRangeb = function List$1__InsertRangeb(index, items) {
    var stmtTemp1, item;
    for (stmtTemp1 = items.V_GetEnumerator_c(); stmtTemp1.V_MoveNext_d(); ) {
      item = Type__UnBoxTypeInstance(T, stmtTemp1.V_get_Current_d());
      NativeArray$1__InsertAt(this.nativeArray, index++, item);
    }
  };
  ptyp_.removeAt = function List$1__RemoveAt(index) {
    NativeArray$1__RemoveAt(this.nativeArray, index);
  };
  ptyp_.removeRangeAt = function List$1__RemoveRangeAt(index, count) {
    while (count-- > 0)
      NativeArray$1__RemoveAt(this.nativeArray, index);
  };
  ptyp_.getRangeAt = function List$1__GetRangeAt(index, count) {
    var rv, idx;
    rv = List$1_$T$_.defaultConstructor();
    for (idx = index; idx < this.get_count(); idx++)
      if (idx < index + count)
        rv.add(this.nativeArray[idx]);
    return rv;
  };
  ptyp_.get_count = function List$1__get_Count() {
    return this.nativeArray.length;
  };
  ptyp_.system__Collections__Generic__ICollection_$T$___get_IsReadOnly = function List$1__System__Collections__Generic__ICollection_$T$___get_IsReadOnly() {
    return false;
  };
  ptyp_.system__Collections__IList__get_IsReadOnly = function List$1__System__Collections__IList__get_IsReadOnly() {
    return false;
  };
  ptyp_.add = function List$1__Add(item) {
    this.nativeArray.push(item);
  };
  ptyp_.system__Collections__IList__Add = function List$1__System__Collections__IList__Add(value) {
    this.add(Type__UnBoxTypeInstance(T, value));
    return this.nativeArray.length - 1;
  };
  ptyp_.addRange = function List$1__AddRange(items) {
    this.nativeArray = NativeArray$1__Concata(this.nativeArray, NativeArray$1__GetNativeArray(items));
  };
  ptyp_.addRangea = function List$1__AddRangea(items) {
    this.nativeArray = NativeArray$1__Concata(this.nativeArray, items.nativeArray);
  };
  ptyp_.addRangeb = function List$1__AddRangeb(items) {
    var stmtTemp1, item;
    for (stmtTemp1 = items.V_GetEnumerator_c(); stmtTemp1.V_MoveNext_d(); ) {
      item = Type__UnBoxTypeInstance(T, stmtTemp1.V_get_Current_d());
      this.nativeArray.push(item);
    }
  };
  ptyp_.clear = function List$1__Clear() {
    this.nativeArray.length = 0;
  };
  ptyp_.contains = function List$1__Contains(item) {
    return NativeArray$1__IndexOf(this.nativeArray, item, 0) >= 0;
  };
  ptyp_.copyTo = function List$1__CopyTo(arr, index) {
    var nativeArray, length, i;
    nativeArray = this.nativeArray;
    length = nativeArray.length;
    for (i = 0; i < length; i++)
      arr.set_item(i + index, nativeArray[i]);
  };
  ptyp_.system__Collections__ICollection__CopyTo = function List$1__System__Collections__ICollection__CopyTo(array, index) {
    var nativeArray, length, i;
    nativeArray = this.nativeArray;
    length = nativeArray.length;
    for (i = 0; i < length; i++)
      array.sv(i + index, Type__BoxTypeInstance(T, nativeArray[i]));
  };
  ptyp_.system__Collections__ICollection__get_IsSynchronized = function List$1__System__Collections__ICollection__get_IsSynchronized() {
    return false;
  };
  ptyp_.system__Collections__ICollection__get_SyncRoot = function List$1__System__Collections__ICollection__get_SyncRoot() {
    return this;
  };
  ptyp_.toArray = function List$1__ToArray() {
    return ArrayG$1_$T$_.__ctor(this.nativeArray.slice(0, this.nativeArray.length));
  };
  ptyp_.remove = function List$1__Remove(item) {
    var index;
    index = NativeArray$1__IndexOf(this.nativeArray, item, 0);
    if (index >= 0)
      NativeArray$1__RemoveAt(this.nativeArray, index);
    return index >= 0;
  };
  ptyp_.system__Collections__IList__Remove = function List$1__System__Collections__IList__Remove(value) {
    if (value == null && T.isInstanceOfType(value))
      this.remove(Type__UnBoxTypeInstance(T, value));
  };
  ptyp_.sort = function List$1__Sort(sortFunction) {
    this.nativeArray.sort(sortFunction);
  };
  ptyp_.getEnumerator = function List$1__GetEnumerator() {
    return ListEnumerator$1_$T$_.__ctor(this);
  };
  ptyp_.system__Collections__IEnumerable__GetEnumerator = function List$1__System__Collections__IEnumerable__GetEnumerator() {
    return this.getEnumerator();
  };
  ptyp_.system__Collections__IList__get_IsFixedSize = function List$1__System__Collections__IList__get_IsFixedSize() {
    return false;
  };
  ptyp_.system__Collections__IList__get_Item = function List$1__System__Collections__IList__get_Item(index) {
    return Type__BoxTypeInstance(T, this.get_item(index));
  };
  ptyp_.system__Collections__IList__set_Item = function List$1__System__Collections__IList__set_Item(index, value) {
    this.set_item(index, Type__UnBoxTypeInstance(T, value));
  };
  ptyp_.system__Collections__IList__Contains = function List$1__System__Collections__IList__Contains(value) {
    return this.V_IndexOf_e(value) >= 0;
  };
  ptyp_.V_IndexOf_e = ptyp_.system__Collections__IList__IndexOf;
  ptyp_.V_Insert_e = ptyp_.system__Collections__IList__Insert;
  ptyp_["V_get_IsReadOnly_" + ICollection$1_$T$_.typeId] = ptyp_.system__Collections__Generic__ICollection_$T$___get_IsReadOnly;
  ptyp_.V_get_IsReadOnly_e = ptyp_.system__Collections__IList__get_IsReadOnly;
  ptyp_.V_Add_e = ptyp_.system__Collections__IList__Add;
  ptyp_.V_CopyTo_g = ptyp_.system__Collections__ICollection__CopyTo;
  ptyp_.V_get_IsSynchronized_g = ptyp_.system__Collections__ICollection__get_IsSynchronized;
  ptyp_.V_get_SyncRoot_g = ptyp_.system__Collections__ICollection__get_SyncRoot;
  ptyp_.V_Remove_e = ptyp_.system__Collections__IList__Remove;
  ptyp_.V_GetEnumerator_c = ptyp_.system__Collections__IEnumerable__GetEnumerator;
  ptyp_.V_get_IsFixedSize_e = ptyp_.system__Collections__IList__get_IsFixedSize;
  ptyp_.V_get_Item_e = ptyp_.system__Collections__IList__get_Item;
  ptyp_.V_set_Item_e = ptyp_.system__Collections__IList__set_Item;
  ptyp_.V_Contains_e = ptyp_.system__Collections__IList__Contains;
  ptyp_["V_get_Item_" + IList$1_$T$_.typeId] = ptyp_.get_item;
  ptyp_["V_set_Item_" + IList$1_$T$_.typeId] = ptyp_.set_item;
  ptyp_["V_IndexOf_" + IList$1_$T$_.typeId] = ptyp_.indexOf;
  ptyp_["V_Insert_" + IList$1_$T$_.typeId] = ptyp_.insert;
  ptyp_["V_RemoveAt_" + IList$1_$T$_.typeId] = ptyp_.removeAt;
  ptyp_.V_Clear_e = ptyp_.clear;
  ptyp_.V_RemoveAt_e = ptyp_.removeAt;
  ptyp_.V_get_Count_g = ptyp_.get_count;
  ptyp_["V_get_Count_" + ICollection$1_$T$_.typeId] = ptyp_.get_count;
  ptyp_["V_Add_" + ICollection$1_$T$_.typeId] = ptyp_.add;
  ptyp_["V_Clear_" + ICollection$1_$T$_.typeId] = ptyp_.clear;
  ptyp_["V_Contains_" + ICollection$1_$T$_.typeId] = ptyp_.contains;
  ptyp_["V_CopyTo_" + ICollection$1_$T$_.typeId] = ptyp_.copyTo;
  ptyp_["V_Remove_" + ICollection$1_$T$_.typeId] = ptyp_.remove;
  ptyp_["V_GetEnumerator_" + IEnumerable$1_$T$_.typeId] = ptyp_.getEnumerator;
  Type__RegisterReferenceType(List$1_$T$_, "System.Collections.Generic.List`1<" + T.fullName + ">", Object, [IList$1_$T$_, IList, ICollection, IEnumerable, ICollection$1_$T$_, IEnumerable$1_$T$_]);
  List$1_$T$_._tri = function() {
    if (__initTracker)
      return;
    __initTracker = true;
    ArrayG$1_$T$_ = ArrayG(T, true);
    T$5b$5d_$T$_ = ArrayG(T, true);
    ListEnumerator$1_$T$_ = ListEnumerator(T, true);
  };
  if (_callStatiConstructor)
    List$1_$T$_._tri();
  return List$1_$T$_;
}