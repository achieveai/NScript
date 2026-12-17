function DelegateBlocks__CompareEvent(db, handler) {
  if (!db.evt)
    return false;
  return Delegate__op_Equality(db.evt, handler) || !!db.evt && Delegate__op_Inequality(db.evt, handler);
}