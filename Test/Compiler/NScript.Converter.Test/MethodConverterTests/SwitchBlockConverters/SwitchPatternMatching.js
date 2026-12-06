function SwitchTest__SwitchPatternMatching() {
  var o, stmtTemp1, a;
  o = Type__BoxTypeInstance(Int32, 12);
  switch(stmtTemp1 = o, true) {
    case Type__AsType(String, stmtTemp1) != null:
    return;
    case(a = Type__AsType(Int16Array, stmtTemp1)) != null && a.length > 12:
    return;
  }
}
