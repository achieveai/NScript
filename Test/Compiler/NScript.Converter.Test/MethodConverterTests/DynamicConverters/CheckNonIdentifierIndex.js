function DynamicTest__CheckNonIdentifierIndex() {
  DynamicTest__GetFoo()["1"] = 1;
  DynamicTest__GetFoo()[""] = 2;
  return Type__CastType(Int32, DynamicTest__GetFoo()["a-b"] + DynamicTest__GetFoo().$ok_1);
}