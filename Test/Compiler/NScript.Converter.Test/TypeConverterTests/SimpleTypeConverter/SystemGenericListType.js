function List(T, _callStatiConstructor) {
  var List$1_$T$_, ArrayG$1_$T$_, T$5b$5d_$T$_, ListEnumerator$1_$T$_, IList$1_$T$_, ICollection$1_$T$_, IEnumerable$1_$T$_, __initTracker;
  if (List["9" + (T.typeId || Type__KeyOf(T))])
    return List["9" + (T.typeId || Type__KeyOf(T))];
  List["9" + (T.typeId || Type__KeyOf(T))] = List$1_$T$_ = function System__Collections__Generic__List$1() { };
  List$1_$T$_.genericParameters = [T];
  List$1_$T$_.genericClosure = List;
  List$1_$T$_.typeId = "e$" + (T.typeId || Type__KeyOf(T)) + "$";
  IList$1_$T$_ = IList(T, _callStatiConstructor);
  ICollection$1_$T$_ = ICollection(T, _callStatiConstructor);
  IEnumerable$1_$T$_ = IEnumerable(T, _callStatiConstructor);
  List$1_$T$_.op_Implicit = function List$1__op_Implicit(n) {
    return n.nativeArray;
  };
  List$1_$T$_.op_Implicita = function List$1__op_Implicita(n) {
    return !n ? null : List$1_$T$_.__ctor(n);
  };
  List$1_$T$_.isBox = function List$1__IsBox(value) {
    return value instanceof ValueType;
  };
  List$1_$T$_.isCompatible = function List$1__IsCompatible(value) {
    return T.isInstanceOfType(value) || value == null && !T.isStruct;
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
    var array, index, i;
    array = this.nativeArray;
    index = NativeArray$1__IndexOf(array, item, 0);
    if (index >= 0 || !List$1_$T$_.isBox(item))
      return index;
    for (i = 0; i < array.length; i++)
      if (item.V_Equals(Type__BoxTypeInstance(T, array[i])))
        return i;
    return -1;
  };
  ptyp_.system__Collections__IList__IndexOf = function List$1__System__Collections__IList__IndexOf(value) {
    if (List$1_$T$_.isCompatible(value))
      return this.indexOf(Type__UnBoxTypeInstance(T, value));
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
    for (stmtTemp1 = items.V_GetEnumerator_b(); stmtTemp1.V_MoveNext_c(); ) {
      item = Type__UnBoxTypeInstance(T, stmtTemp1.V_get_Current_c());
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
    this.nativeArray = NativeArray$1__Concat(this.nativeArray, NativeArray$1__GetNativeArray(items));
  };
  ptyp_.addRangea = function List$1__AddRangea(items) {
    this.nativeArray = NativeArray$1__Concat(this.nativeArray, items.nativeArray);
  };
  ptyp_.addRangeb = function List$1__AddRangeb(items) {
    var stmtTemp1, item;
    for (stmtTemp1 = items.V_GetEnumerator_b(); stmtTemp1.V_MoveNext_c(); ) {
      item = Type__UnBoxTypeInstance(T, stmtTemp1.V_get_Current_c());
      this.nativeArray.push(item);
    }
  };
  ptyp_.clear = function List$1__Clear() {
    this.nativeArray.length = 0;
  };
  ptyp_.contains = function List$1__Contains(item) {
    return this.indexOf(item) >= 0;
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
      array.sv(Type__BoxTypeInstance(T, nativeArray[i]), i + index);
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
    index = this.indexOf(item);
    if (index >= 0)
      NativeArray$1__RemoveAt(this.nativeArray, index);
    return index >= 0;
  };
  ptyp_.system__Collections__IList__Remove = function List$1__System__Collections__IList__Remove(value) {
    if (List$1_$T$_.isCompatible(value))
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
    return this.V_IndexOf_d(value) >= 0;
  };
  ptyp_.V_IndexOf_d = ptyp_.system__Collections__IList__IndexOf;
  ptyp_.V_Insert_d = ptyp_.system__Collections__IList__Insert;
  ptyp_.V_get_IsReadOnly_f = ptyp_.system__Collections__Generic__ICollection_$T$___get_IsReadOnly;
  ptyp_.V_get_IsReadOnly_d = ptyp_.system__Collections__IList__get_IsReadOnly;
  ptyp_.V_Add_d = ptyp_.system__Collections__IList__Add;
  ptyp_.V_CopyTo_g = ptyp_.system__Collections__ICollection__CopyTo;
  ptyp_.V_get_IsSynchronized_g = ptyp_.system__Collections__ICollection__get_IsSynchronized;
  ptyp_.V_get_SyncRoot_g = ptyp_.system__Collections__ICollection__get_SyncRoot;
  ptyp_.V_Remove_d = ptyp_.system__Collections__IList__Remove;
  ptyp_.V_GetEnumerator_b = ptyp_.system__Collections__IEnumerable__GetEnumerator;
  ptyp_.V_get_IsFixedSize_d = ptyp_.system__Collections__IList__get_IsFixedSize;
  ptyp_.V_get_Item_d = ptyp_.system__Collections__IList__get_Item;
  ptyp_.V_set_Item_d = ptyp_.system__Collections__IList__set_Item;
  ptyp_.V_Contains_d = ptyp_.system__Collections__IList__Contains;
  ptyp_.V_get_Item_h = ptyp_.get_item;
  ptyp_.V_set_Item_h = ptyp_.set_item;
  ptyp_.V_IndexOf_h = ptyp_.indexOf;
  ptyp_.V_Insert_h = ptyp_.insert;
  ptyp_.V_RemoveAt_h = ptyp_.removeAt;
  ptyp_.V_Clear_d = ptyp_.clear;
  ptyp_.V_RemoveAt_d = ptyp_.removeAt;
  ptyp_.V_get_Count_g = ptyp_.get_count;
  ptyp_.V_get_Count_f = ptyp_.get_count;
  ptyp_.V_Add_f = ptyp_.add;
  ptyp_.V_Clear_f = ptyp_.clear;
  ptyp_.V_Contains_f = ptyp_.contains;
  ptyp_.V_CopyTo_f = ptyp_.copyTo;
  ptyp_.V_Remove_f = ptyp_.remove;
  ptyp_.V_GetEnumerator_i = ptyp_.getEnumerator;
  Type__RegisterReferenceType(List$1_$T$_, "System.Collections.Generic.List`1<" + T.fullName + ">", Object, [IList$1_$T$_, ILista, ICollectiona, IEnumerablea, ICollection$1_$T$_, IEnumerable$1_$T$_]);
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