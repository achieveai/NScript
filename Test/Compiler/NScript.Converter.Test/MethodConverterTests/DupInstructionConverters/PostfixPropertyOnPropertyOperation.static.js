function DupInstructionBlocks__PostfixPropertyOnPropertyOperation(referenceClass) {
  var $24t1, stmtTemp1;
  TestReferenceClass__get_Property(referenceClass).intField = ($24t1 = TestReferenceClass__get_Property(referenceClass), (TestReferenceClass__set_IntProperty($24t1, (stmtTemp1 = TestReferenceClass__get_IntProperty($24t1)) + 1), stmtTemp1));
}