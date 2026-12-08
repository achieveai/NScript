function GenericRegressions__TestGenericInterfacePropertyCall(T, t) {
  var tmp_, i;
  tmp_ = t.V_GetEnumerator_b();
  try {
    while (tmp_.V_MoveNext_d()) {
      i = tmp_.V_get_Current_e();
      return i;
    }
  } finally {
    if (!!tmp_)
      tmp_.V_Dispose_c();
  }
  return Type__GetDefaultValueStatic(T);
}