function Lang7Features__TestSwitchPatternMatching_2() {
  var o, stmtTemp1, obj;
  o = "asdf";
  switch(stmtTemp1 = o, true) {
    case!!(((obj = stmtTemp1) || true) && obj.V_Equals(Type__BoxTypeInstance(Int32, 12))):
    break;
    case(obj = Type__AsType(String, stmtTemp1)) != null && obj.length < 3:
    break;
    case Type__AsType(String, stmtTemp1) != null:
    break;
    default:
    throw InvalidProgramException_factory();
  }
}