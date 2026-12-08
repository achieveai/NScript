function GenericRegressions__GenericStructBoxing(dict) {
  var tmp_, kvPair;
  tmp_ = dict.V_GetEnumerator_b();
  try {
    while (tmp_.V_MoveNext_d()) {
      kvPair = tmp_.V_get_Current_e();
      Console__WriteLine(KeyValuePair_$String_x_Int32$_.get_key(kvPair) + " -> " + Type__BoxTypeInstance(Int32, KeyValuePair_$String_x_Int32$_.get_value(kvPair)));
    }
  } finally {
    if (!!tmp_)
      tmp_.V_Dispose_c();
  }
}
