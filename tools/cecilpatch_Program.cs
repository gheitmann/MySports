using System;
using Mono.Cecil;
var asm = AssemblyDefinition.ReadAssembly(args[0]);
foreach (var mod in asm.Modules) {
  if (mod.Resources != null) {}
  // Patch user strings via metadata? Mono.Cecil doesn't expose string heap directly; rewrite ldstr operands.
  foreach (var t in mod.Types) PatchType(t, args[1], args[2]);
}
asm.Write(args[3]);
void PatchType(TypeDefinition t, string oldS, string newS) {
  foreach (var f in t.Fields) if (f.HasConstant && f.Constant is string fs && fs == oldS) f.Constant = newS;
  foreach (var m in t.Methods) if (m.HasBody) PatchMethod(m, oldS, newS);
  foreach (var n in t.NestedTypes) PatchType(n, oldS, newS);
}
void PatchMethod(MethodDefinition m, string oldS, string newS) {
  foreach (var i in m.Body.Instructions) {
    if (i.OpCode.Code == Mono.Cecil.Cil.Code.Ldstr && i.Operand is string s && s == oldS) i.Operand = newS;
  }
}
