"""Reproduce thirteen bounded IntVec2 native body reconstructions, offline.

The original token selects its codegen-module slot. Whole reviewed byte hashes,
field/boxed layout and helper usage are verified before emitting C# proposals.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_registration import fingerprint,validate_output
from inspect_runtime_startup import StartupPE,decode
from inspect_type_contracts import Contracts

ROOT=Path(__file__).resolve().parents[1]
BINARY_SHA='7a3d51b010301b32a6b92879d86ef1e79b799d41ddaad92eace72a11db7015a3'
METADATA_SHA='13b12f17cb3297142ff8956c3e709125167cbfbe2094fc555ed0b586e65bd5d0'
# Method token, original name, RVA, exact body length/hash, readable C#, semantics.
RECOVERIES=[
 (0x06003C75,'Distance',0x1CCB380,163,'93d45b92cbdf00ad9e544616c0e4e1a0c51fb6e762eeb8693a5a1e4f0d79666b',
  'int x = unchecked(a.X - b.X);\nint y = unchecked(a.Y - b.Y);\nreturn (float)Math.Sqrt(unchecked(x * x + y * y));',
  'Subtract each signed int32 component, square and add in wrapping int32, then convert that signed result to double, take sqrt, narrow to single. Negative wrapped sums enter the CRT sqrt path; they do not become widened positive distances.'),
 (0x06003C76,'op_Addition',0x1CCB430,27,'30c5284de71e51f884e46326cd3055176e6f15ac4f0d1201759438f71377803c',
  'return new IntVec2(unchecked(a.X + b.X), unchecked(a.Y + b.Y));','Componentwise wrapping int32 addition; return low/high halves as X/Y.'),
 (0x06003C77,'op_Subtraction',0x1CCB450,28,'acbd947b7d460d3687b3a8eaa6743a29b7093febdc54d52b6adcbfea2597eefe',
  'return new IntVec2(unchecked(a.X - b.X), unchecked(a.Y - b.Y));','Componentwise wrapping int32 subtraction.'),
 (0x06003C78,'op_UnaryNegation',0x1CCB470,24,'1b8c64a021b3255b1c15dfa6adef3f5cc4ac4151a81be9b64431d6c3280e86c4',
  'return new IntVec2(unchecked(-a.X), unchecked(-a.Y));','Componentwise NEG; int.MinValue remains int.MinValue.'),
 (0x06003C7A,'op_Multiply',0x1CCB4C0,26,'f6c5e772cf4d39d4d9968c49a6f1fabc352ee16dbb725f31ba56cfbf8251bf07',
  'return new IntVec2(unchecked(a.X * d), unchecked(a.Y * d));','IMUL truncates each component/scalar product to its low32 bits.'),
 (0x06003C7C,'op_Multiply',0x1CCB510,26,'007c79c8137bc9e43459de65e00f1a2963ec5101d6eb0625c56f25eb9e5c5ae7',
  'return new IntVec2(unchecked(d * a.X), unchecked(d * a.Y));','Same wrapping multiplication with reversed public operand order; independently token-bound native body.'),
 (0x06003C7D,'op_Multiply',0x1CCB530,30,'dda815007c8121042da48d1f0e8be1b232066c0a54c83f94d9e2bd07831dd070',
  'return new IntVec2(unchecked(a.X * b.X), unchecked(a.Y * b.Y));','Two independent signed component products, retaining their low32 bits.'),
 (0x06003C7F,'op_Division',0x1CCB580,33,'e19dc043b533300e3b8bb319caa57f148c19f1d6b69222954e88ea49841ce844',
  'return new IntVec2(a.X / d, a.Y / d);','CDQ/IDIV for X first, then Y; truncate signed quotients toward zero. Zero denominator and int.MinValue/-1 are native divide-fault conditions. Managed exception classes are verified only for the reconstructed C#.'),
 (0x06003C80,'op_Equality',0xC34850,21,'99bbdfd9414a9b20c97d650bbe2a7cd3391dd0c3c120e81346c05887cec30fef',
  'return lhs.X == rhs.X && lhs.Y == rhs.Y;','Branch on X mismatch; compare Y only when X matches.'),
 (0x06003C81,'op_Inequality',0x1CCB5B0,21,'3f752ea0a715eb6ed206a771f721699b5bafbe6ca6f744b8e062f30a3b76f807',
  'return lhs.X != rhs.X || lhs.Y != rhs.Y;','Return true on X mismatch; otherwise return Y inequality.'),
 (0x06003C82,'get_Length',0x1CCB5D0,140,'5afff71ce087f6b047633cb1d77f584c0ef85ae8053499ca62cc4b01411fb28d',
  'return (float)Math.Sqrt(unchecked(X * X + Y * Y));','Read X/Y from the unboxed receiver, IMUL both and ADD in int32 before signed double conversion and sqrt. Overflow is intentionally retained.'),
 (0x06003C84,'Equals',0x1CCB660,139,'287a84121d55b3e3afd67de8c0bac463764df8dd3c58d6243d60eee06ccaaf94',
  'return other is IntVec2 value && X == value.X && Y == value.Y;','Null/wrong boxed class returns false. Exact IntVec2 class is checked before unboxing and component comparisons; X mismatch returns false without comparing Y.'),
 (0x06003C85,'GetHashCode',0x1CCB6F0,9,'753466ff61fc2cdf914de8db728c8c61a32581f46825e89ad7a53585497f3caf',
  'return X ^ (Y << 2);','Load Y, shift its low32 bits left by2, XOR with X, return int32.'),
]

def main():
 p=argparse.ArgumentParser(description=__doc__)
 p.add_argument('--binary',type=Path,default=Path(r'E:\SPT 5.0.x\GameAssembly.dll'))
 p.add_argument('--metadata',type=Path,default=Path(r'E:\SPT 5.0.x\EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat'))
 p.add_argument('--registration',type=Path,default=ROOT/'evidence/registration-feasibility.json')
 p.add_argument('--runtime-root',type=Path,default=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp'))
 p.add_argument('--iced',type=Path,default=Path(r'E:\SPT 5.0.x\BepInEx\core\Iced.dll'))
 p.add_argument('--output',type=Path,default=ROOT/'evidence/intvec2-native.json')
 a=p.parse_args();validate_output(a.output,[a.binary,a.metadata,a.registration,__file__]);pe=StartupPE(a.binary);binary=fingerprint(a.binary);metadata=fingerprint(a.metadata)
 if binary['sha256']!=BINARY_SHA or metadata['sha256']!=METADATA_SHA:raise ValueError('Unreviewed artifact identity')
 reg=json.loads(a.registration.read_text())
 if binary['sha256']!=reg['binary']['sha256']or metadata['sha256']!=reg['metadata']['sha256']:raise ValueError('Registration provenance differs')
 blob=a.runtime_root/'il2cpp-blob.h';kinds={int(v,16):n for n,v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)',blob.read_text())};c=Contracts(pe,a.metadata.read_bytes(),reg,kinds)
 found=[(i,t)for i,t in enumerate(c.tables['typeDefinitions'])if t['name']=='IntVec2'and not t['namespace']and t['imageIndex']==0]
 if len(found)!=1:raise ValueError('Original type identity differs')
 ti,t=found[0];methods={m['token']:(i,m)for i,m in enumerate(c.tables['methods'])if m['declaringType']==ti};module=c.modules['Assembly-CSharp.dll'];ptr=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)
 fields=[];fptr=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8);fo=pe.offset(fptr,8)
 for local,(name,token,expected)in enumerate([('X',0x04003187,16),('Y',0x04003188,20)]):
  f=c.tables['fields'][t['fieldStart']+local];off=struct.unpack_from('<i',pe.data,fo+local*4)[0];d=c.describe_type(f['typeIndex'])
  if(f['name'],f['token'],off,d['kind'])!=(name,token,expected,'I4'):raise ValueError('Original IntVec2 field differs')
  fields.append(dict(name=name,originalToken=f'0x{token:08X}',type=d,registeredBoxedOffset=off,unboxedOffset=off-16,fieldOffsetEntryFileOffset=fo+local*4))
 sizeptr=pe.q(c.reg_fields['typeDefinitionsSizes']['offset']+ti*8);so=pe.offset(sizeptr,16);sizes=struct.unpack_from('<IiII',pe.data,so)
 if sizes[:2]!=(24,8)or not t['bitfield']&1:raise ValueError('Original value-type layout differs')
 records=[];ranges=[]
 for token,name,rva,length,sha,body,meaning in RECOVERIES:
  mi,m=methods[token];slot=(token&0xffffff)-1;va=pe.q(ptr+slot*8);off=pe.offset(va,length);raw=pe.data[off:off+length];unwind=pe.function(va)
  if m['name']!=name or va-pe.base!=rva or hashlib.sha256(raw).hexdigest()!=sha:raise ValueError('Reviewed body differs '+hex(token))
  if unwind and unwind[:2]!=(va,va+length):raise ValueError('Body extent differs from PE unwind entry')
  ranges.append((va,va+length,unwind[2]if unwind else 0));params=[]if not m['parameterCount']else c.tables['parameters'][m['parameterStart']:m['parameterStart']+m['parameterCount']]
  records.append(dict(originalToken=f'0x{token:08X}',dummyToken=f'0x{token:08X}',methodIndex=mi,declaringType='IntVec2',declaringTypeDefinitionIndex=ti,method=name,methodFlags=m['flags'],returnType=c.describe_type(m['returnType']),parameters=[dict(name=x['name'],type=c.describe_type(x['typeIndex']))for x in params],sourceFile='IntVec2.cs',body=body,interpretation=meaning,native=dict(rva=f'0x{rva:X}',va=f'0x{va:X}',fileOffset=off,length=length,bytesHex=raw.hex(),sha256=sha,methodPointerSlot=slot,methodPointerFileOffset=ptr+slot*8,boundary='Exact PE unwind function extent'if unwind else'Exact reviewed leaf extent through the last reachable RET; every conditional target remains in the body; no calls')))
 usages=[]
 for va,expected in [(0x1872F6F28,('System','Math')),(0x187295410,('','IntVec2'))]:
  raw=pe.q(pe.offset(va,8));idx=(raw&0x1ffffffe)>>1;d=c.describe_type(idx)
  if raw>>29!=1 or(d.get('namespace'),d.get('name'))!=expected:raise ValueError('Native class usage differs')
  usages.append(dict(va=f'0x{va:X}',fileOffset=pe.offset(va,8),rawEncodedUsage=f'0x{raw:X}',type=d))
 # Name the math operation through its original mscorlib module slot, then
 # establish the same hardware sqrt / negative-tail destination as IntVec2.
 sqrt_methods=[(i,m)for i,m in enumerate(c.tables['methods'])if m['name']=='Sqrt'and(c.tables['typeDefinitions'][m['declaringType']]['namespace'],c.tables['typeDefinitions'][m['declaringType']]['name'])==('System','Math')]
 if len(sqrt_methods)!=1:raise ValueError('Canonical original Math.Sqrt is ambiguous')
 smi,sm=sqrt_methods[0];ms=c.modules['mscorlib.dll'];sp=pe.offset(int(ms['methodPointers'],16),ms['methodPointerCount']*8)+((sm['token']&0xffffff)-1)*8;sva=pe.q(sp);sfo=pe.offset(sva,19);sb=pe.data[sfo:sfo+19]
 if sb[:14]!=bytes.fromhex('0f57c9660f2ec87705f20f51c0c3')or sb[14]!=0xe9:raise ValueError('Canonical sqrt wrapper differs')
 helper=sva+19+struct.unpack_from('<i',sb,15)[0]
 if helper!=0x1806A62EC:raise ValueError('Negative sqrt branch differs from IntVec2')
 hf=pe.function(helper);ho=pe.offset(helper,hf[1]-helper)
 if hf[0]!=helper or pe.string(0x185AC47DC)!='sqrt':raise ValueError('Retained sqrt helper identity differs')
 sqrt=dict(canonicalMethodIndex=smi,canonicalOriginalToken=f"0x{sm['token']:08X}",canonicalMethodPointerFileOffset=sp,canonicalVA=f'0x{sva:X}',canonicalFileOffset=sfo,canonicalBytesHex=sb.hex(),canonicalSha256=hashlib.sha256(sb).hexdigest(),negativeHelperVA=f'0x{helper:X}',negativeHelperFileOffset=ho,negativeHelperLength=hf[1]-helper,negativeHelperSha256=hashlib.sha256(pe.data[ho:ho+hf[1]-helper]).hexdigest(),errorNameLiteralVA='0x185AC47DC',errorNameLiteral='sqrt')
 sqrt.update(canonicalImage='mscorlib.dll',canonicalDeclaringType='System.Math',canonicalMethod='Sqrt',canonicalReturnType=c.describe_type(sm['returnType']),canonicalParameters=[dict(name=x['name'],type=c.describe_type(x['typeIndex']))for x in c.tables['parameters'][sm['parameterStart']:sm['parameterStart']+sm['parameterCount']]])
 ranges.extend([(sva,sva+19,0),hf])
 decoded,dp,hp=decode(pe,sorted(set(ranges)),ROOT/'out/intvec2-methods/native',a.iced);by={j['address']:j['instructions']for j in decoded}
 for r in records:
  ins=by[int(r['native']['va'],16)];addresses={i['address']for i in ins}
  if sum(i['length']for i in ins)!=r['native']['length']:raise ValueError('Decoded extent differs')
  if r['native']['boundary'].startswith('Exact reviewed leaf')and any(i['flow']in('Call','IndirectCall','IndirectBranch')for i in ins):raise ValueError('Reviewed leaf unexpectedly calls or tail-jumps')
  for i in ins:
   if i['flow']=='ConditionalBranch'and i['nearTarget']not in addresses:raise ValueError('Conditional branch leaves reviewed body')
  r['native']['instructions']=[dict(address=f"0x{i['address']:X}",length=i['length'],text=i['text'],flow=i['flow'],**({'target':f"0x{i['nearTarget']:X}"}if 'nearTarget'in i else{}))for i in ins]
 sqrt['canonicalInstructions']=[dict(address=f"0x{i['address']:X}",text=i['text'])for i in by[sva]]
 report=dict(schemaVersion=1,scope='Thirteen additional original main-game IntVec2 bodies; static native-to-managed reconstruction.',binary=binary,metadata=metadata,registration=fingerprint(a.registration),tool=fingerprint(Path(__file__)),type=dict(typeDefinitionIndex=ti,name='IntVec2',originalToken=f"0x{t['token']:08X}",bitfield=t['bitfield'],nativeSize=sizes[1],boxedInstanceSize=sizes[0],sizeEntryFileOffset=so,fields=fields),methods=records,nativeClassUsages=usages,negativeSqrtHelper=sqrt,decoderOutput=fingerprint(dp),sourceInputs=[fingerprint(blob),fingerprint(a.iced),fingerprint(hp),fingerprint(ROOT/'tools/inspect_registration.py'),fingerprint(ROOT/'tools/inspect_metadata107.py'),fingerprint(ROOT/'tools/inspect_type_contracts.py'),fingerprint(ROOT/'tools/inspect_runtime_startup.py')],deferred=[dict(originalToken='0x06003C79',reason='Float product narrowing: out-of-range/NaN CVTTSS2SI behavior differs across managed runtime versions.'),dict(originalToken='0x06003C7B',reason='Same float narrowing boundary.'),dict(originalToken='0x06003C7E',reason='Float division/narrowing boundary, including zero and NaN.'),dict(originalToken='0x06003C86',reason='Formatting and current-culture helper chain not included in this batch.'),dict(originalToken='0x06003C87',reason='Formatted integer/string helper chain not included in this batch.'),dict(originalToken='0x06003C88',reason='Unity Vector2 conversion not required for this integer/geometry batch.')],limitations=['No original game/native method was executed; original execution behavior is inferred from bounded instructions.','Ordinary round-to-nearest floating point and masked FP exceptions are assumed; alternate native MXCSR settings are outside this source contract.','System.Math/IntVec2 metadata initialization and IL2CPP boxed-type machinery are represented by normal managed C# type/math behavior, not emitted as explicit runtime scaffolding.','Native IDIV faults for denominator zero and int.MinValue/-1 are observed statically. Exact original Windows/IL2CPP exception translation is unobserved; tests report the reconstructed managed exception classes only.','The original IntVec2 constructor is separately reviewed in evidence/inventory-methods-native.json; six other original methods remain explicitly unrecovered.'])
 a.output.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8');print('INTVEC2_NATIVE_REVIEW_OK methods=13 fields=2 sqrt=original-mscorlib-module-bound')

if __name__=='__main__':main()
