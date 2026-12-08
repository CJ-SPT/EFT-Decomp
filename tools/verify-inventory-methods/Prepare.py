"""Compile current promoted statements, with test scaffolding for dependencies.

Whole-file hashes, original Token/Address attributes and original field tokens
must agree. The native proposal hash is checked before extracting source text.
No dummy return or test implementation substitutes for a selected method body.
"""
import hashlib
import json
from pathlib import Path
import re
import textwrap

ROOT=Path(__file__).resolve().parents[2]
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def attribute(text,token):
 matches=[m for m in re.finditer(r'\[Token\(Token\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]',text)if int(m[1],16)==int(token,16)]
 if len(matches)!=1:raise ValueError('Token absent or ambiguous: '+token)
 return matches[0]
def normalized(body):return '\n'.join(line.strip()for line in body.strip().splitlines()if line.strip())

def main():
 promotion=json.loads((ROOT/'evidence/inventory-methods-promotion.json').read_text());np=ROOT/promotion['nativeEvidence']['path']
 if digest(np)!=promotion['nativeEvidence']['sha256']:raise ValueError('Native review report changed')
 native=json.loads(np.read_text());reviewed={r['originalToken']:r for r in native['methods']}
 for f in promotion['sourceFiles']+promotion.get('contractSourceFiles',[]):
  if digest(ROOT/f['path'])!=f['sha256']:raise ValueError('Current source hash differs: '+f['path'])
 bodies={};statements={}
 for record in promotion['methods']:
  token=record['originalToken'];n=reviewed[token];source=ROOT/'src/Assembly-CSharp'/record['sourceFile'];text=source.read_text();a=attribute(text,token)
  opening=text.index('{',a.end());header=text[a.end():opening];addresses=re.findall(r'\[Address\(RVA\s*=\s*"(0x[0-9A-Fa-f]+)"',header)
  if len(addresses)!=1 or int(addresses[0],16)!=int(n['native']['rva'],16):raise ValueError('Token/Address association differs: '+token)
  if '[Token('in header:raise ValueError('Unexpected next member before selected body')
  depth=1;cursor=opening+1
  while depth:
   if text[cursor]=='{':depth+=1
   elif text[cursor]=='}':depth-=1
   cursor+=1
  body=textwrap.dedent(text[opening+1:cursor-1]).strip();lines=body.splitlines()
  if lines[:2]!=['// Reimplemented token='+token+' nativeRVA='+n['native']['rva']+'.','// Evidence: evidence/inventory-methods-native.json.']:raise ValueError('Provenance comments differ: '+token)
  statement='\n'.join(lines[2:]).strip()
  if normalized(statement)!=normalized(n['body'])or normalized(statement)!=normalized(record['body']):raise ValueError('Current statements differ from native-reviewed proposal: '+token)
  bodies[token]=body;statements[token]=statement
 for f in native['fields']:
  owner=f['declaringType'];file='IntVec2.cs'if owner=='IntVec2'else owner.replace('.','/')+'.cs';text=(ROOT/'src/Assembly-CSharp'/file).read_text();a=attribute(text,f['originalToken']);declaration=text[a.end():].split(';',1)[0]
  offsets=re.findall(r'\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"',declaration)
  if len(offsets)!=1 or int(offsets[0],16)!=f['nativeInstanceOffset']:raise ValueError('Field native offset association differs: '+f['originalToken'])
  if not re.search(r'\b'+re.escape(f['sourceName'])+r'\s*$',declaration):raise ValueError('Field source name differs: '+f['originalToken'])
  expected_type={'I4':'int','R4':'float','BOOLEAN':'bool','CLASS':'ItemTemplate','GENERICINST':'int?'}[f['type']['kind']]
  if not re.search(r'\b'+re.escape(expected_type)+r'\s+'+re.escape(f['sourceName'])+r'\s*$',declaration):raise ValueError('Field source type differs: '+f['originalToken'])
 rotation=(ROOT/'src/Assembly-CSharp/ItemRotation.cs').read_text()
 if not re.search(r'\bHorizontal\s*,\s*\[Token\([^\]]+\)\]\s*Vertical\s*\}',rotation):raise ValueError('Rotation source no longer has the reviewed implicit 0/1 literals')
 if {r['name']:r['value']for r in native['itemRotationLiterals']}!={'Horizontal':0,'Vertical':1}:raise ValueError('Native rotation literals changed')
 def get(token):return bodies[f'0x{token:08X}']
 lines=['// Actual promoted statements extracted from current source. Other shapes are test scaffolding.','using System;','public enum ItemRotation { Horizontal = 0, Vertical = 1 }','public struct IntVec2 { public int X, Y; public IntVec2(int x, int y) {',get(0x06003C83),'} }','public class ItemTemplate { public float Weight; public int Width, Height; public bool NotShownInSlot; }','public class Item {','public int StackObjectsCount; private readonly int? DiscardLimit__BackingField; private readonly ItemTemplate Template__BackingField; private bool SpawnedInSession__BackingField;','public Item(ItemTemplate template = null, int? limit = null, bool spawned = false) { Template__BackingField=template; DiscardLimit__BackingField=limit; SpawnedInSession__BackingField=spawned; }','public virtual bool Undiscardable => false;','public float InspectWeight() => Weight;']
 signatures={0x06011E37:'public virtual float TotalWeight',0x06011E38:'protected virtual float Weight',0x06011E41:'public bool NotShownInSlot',0x06011E42:'public bool ShownInSlot',0x06011E52:'public virtual int? DiscardLimit',0x06011E5C:'public virtual int Width',0x06011E5D:'public virtual int Height',0x06011E62:'public virtual ItemTemplate Template',0x06011E67:'public virtual bool SpawnedInSession',0x06011E6B:'public bool LimitedDiscard'}
 for token,signature in signatures.items():lines +=[signature+' { get {',get(token),'} }']
 for token,signature in [(0x06011E57,'public virtual IntVec2 CalculateCellSize()'),(0x06011E58,'public IntVec2 CalculateRotatedSize(ItemRotation rotation)')]:lines +=[signature+' {',get(token),'}']
 lines +=['}','public class AmmoTemplate { public int ammoAccr, ArmorDamage;','public float AmmoFactor { get {',get(0x06011C21),'} }','public float ArmorDamagePortion { get {',get(0x06011C22),'} }','}']
 directory=ROOT/'out/inventory-methods/verification';directory.mkdir(exist_ok=True,parents=True);(directory/'RecoveredBodies.g.cs').write_text('\n'.join(lines)+'\n')
 (directory/'extracted-bodies.json').write_text(json.dumps({token:dict(sha256=hashlib.sha256(body.encode()).hexdigest(),body=body)for token,body in statements.items()},indent=2)+'\n')
 print('INVENTORY_BODIES_EXTRACTED count='+str(len(bodies)))

if __name__=='__main__':main()
