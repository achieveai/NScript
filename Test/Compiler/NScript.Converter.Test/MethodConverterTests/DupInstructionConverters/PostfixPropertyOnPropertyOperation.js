function DupInstructionBlocks__PostfixPropertyOnPropertyOperation(referenceClass) {
  var $24t1, stmtTemp1;
  referenceClass.get_property().intField = ($24t1 = referenceClass.get_property(), ($24t1.set_intProperty((stmtTemp1 = $24t1.get_intProperty()) + 1), stmtTemp1));
}