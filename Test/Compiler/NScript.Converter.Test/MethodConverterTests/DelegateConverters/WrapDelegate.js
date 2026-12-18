function DelegateBlocks__WrapDelegate(func) {
  var other;
  other = Delegate__FromDelegate(func);
  return other(1);
}