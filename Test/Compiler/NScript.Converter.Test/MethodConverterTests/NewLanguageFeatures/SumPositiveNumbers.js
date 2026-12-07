function Lang7Features__SumPositiveNumbers(sequence) {
  var sum, stmtTemp1, i, stmtTemp1a, childSequence, stmtTemp1b, item, n;
  sum = 0;
  for (stmtTemp1 = sequence.V_GetEnumerator_b(); stmtTemp1.V_MoveNext_c(); ) {
    i = stmtTemp1.V_get_Current_c();
    switch(stmtTemp1a = i, true) {
      case Type__MatchValue(Int32, stmtTemp1a, 0) === 0:
      case Type__MatchValue(Int32, stmtTemp1a, 10) === 10:
      break;
      case(childSequence = Type__AsType(IEnumerable_$Int32$_, stmtTemp1a)) != null: {
        for (stmtTemp1b = childSequence.V_GetEnumerator_b(); stmtTemp1b.V_MoveNext_c(); ) {
          item = Type__UnBoxTypeInstance(Int32, stmtTemp1b.V_get_Current_c());
          sum += item > 0 ? item : 0;
        }
        break;
      }
      case(n = Type__AsType(Number, stmtTemp1a)) != null && n > 0: {
        sum += n;
        break;
      }
      case stmtTemp1a == null:
      throw ArgumentException_factory("Null found in sequence");
      default:
      throw InvalidProgramException_factory("Unrecognized type");
    }
  }
  return sum;
}
