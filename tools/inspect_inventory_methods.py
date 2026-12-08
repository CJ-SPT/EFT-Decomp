"""Reproduce a bounded native inventory recovery without loading the target.

Reviewed source proposals are deliberately tied to whole native-body hashes.
Metadata tokens select module slots; field offsets and virtual-slot identities
are checked independently. This is static evidence, not original execution.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import sys

ROOT=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(ROOT/'tools'))
from inspect_registration import fingerprint,validate_output
from inspect_runtime_startup import StartupPE,decode
from inspect_type_contracts import Contracts,constant_value

BINARY_SHA='7a3d51b010301b32a6b92879d86ef1e79b799d41ddaad92eace72a11db7015a3'
METADATA_SHA='13b12f17cb3297142ff8956c3e709125167cbfbe2094fc555ed0b586e65bd5d0'
# token, owner, method, RVA, exact reviewed length/hash, C# statements, explanation.
RECOVERIES=[
 (0x06003C83,'IntVec2','.ctor',0x6C2020,7,'2e79ad6322af6fdf24fd8f55ff45e3ca1bc06cc52ebdf0ed0ce8938dea5122f1',
  'X = x;\nY = y;', 'Two int32 stores at unboxed offsets 0 and 4; no calls or branches.'),
 (0x06011C21,'EFT.InventoryLogic.AmmoTemplate','get_AmmoFactor',0x10960D0,135,'a19e0fb88acf4d4e6612bf5a0e1c31066e3c17674c446c39405fe9b3f05831ad',
  'int accuracy = ammoAccr;\nif (accuracy > 0)\n{\n    return 100f / unchecked(accuracy + 100);\n}\nreturn ((float)unchecked(-accuracy) + 100f) / 100f;',
  'Read ammoAccr once. Positive path adds 100 in int32 before conversion and divides 100f by it. Nonpositive path uses NEG/CMOVS then int32-to-single, adds 100f, divides by 100f. int.MinValue remains negative; Math.Abs(int) would introduce an overflow exception absent from these bytes.'),
 (0x06011C22,'EFT.InventoryLogic.AmmoTemplate','get_ArmorDamagePortion',0x1096160,20,'025c1f79c3c8fdfe0bf4f9f5608a1eb13ae959ccbaf34f00acbff2a683efba40',
  'return ArmorDamage / 100f;', 'Load signed int32 ArmorDamage, convert to single, divide by native single constant 100f.'),
 (0x06011E37,'EFT.InventoryLogic.Item','get_TotalWeight',0x10C4A30,79,'9bc55ff92ac1771f8e97b6cb8c231e7aa7b0770db5485903bd5e0b102b60e3cf',
  'return Weight * (StackObjectsCount > 0 ? StackObjectsCount : 1);', 'Call virtual Weight before reading StackObjectsCount. Multiply the single result by the positive stack count, or by one for zero/negative counts.'),
 (0x06011E38,'EFT.InventoryLogic.Item','get_Weight',0x10C4A80,44,'7b34052e212922f5374f93e192412a2b982e8b182829c5c7e914cee2934895e9',
  'return Template.Weight;', 'One virtual Template call, null failure path, then single load at ItemTemplate +0x28.'),
 (0x06011E41,'EFT.InventoryLogic.Item','get_NotShownInSlot',0x10C4C30,46,'cdefbb92eb499b92524a2de6b13c8ae9aa9594642dca093ca85075f285032c67',
  'return Template.NotShownInSlot;', 'One virtual Template call, null failure path, then byte load at ItemTemplate +0x88.'),
 (0x06011E42,'EFT.InventoryLogic.Item','get_ShownInSlot',0x10C4C60,49,'0fd5e5d72aa55f3e2631b37d25d29fec5b4628030f7b6729b0ac55d2de285c8d',
  'return !Template.NotShownInSlot;', 'One virtual Template call, null failure path, then CMP byte 0 / SETE at ItemTemplate +0x88.'),
 (0x06011E52,'EFT.InventoryLogic.Item','get_DiscardLimit',0x747140,5,'01b97d2da374096b4359dfb781da44ea9eb61ba0541de9f2d557cfad9adef8d3',
  'return DiscardLimit__BackingField;', 'Return the full eight-byte Nullable<int> field at Item +0x10.'),
 (0x06011E57,'EFT.InventoryLogic.Item','CalculateCellSize',0x10C64E0,69,'1860463e394894ee5ba2f51034f261d3b37329148e47cdb459b54b2b953e2084',
  'return new IntVec2(Width, Height);', 'Call virtual Width then virtual Height once each, pack low/high int32 halves into the returned IntVec2.'),
 (0x06011E58,'EFT.InventoryLogic.Item','CalculateRotatedSize',0x10C6530,82,'b5a3359d99feb811f3987b9459c8d6cd893a10d716067e5ba7f2220379a35e66',
  'IntVec2 size = CalculateCellSize();\nreturn rotation == ItemRotation.Horizontal ? size : new IntVec2(size.Y, size.X);',
  'Call virtual CalculateCellSize exactly once. Zero rotation preserves the pair; every nonzero rotation swaps its halves, including values outside the named enum literals.'),
 (0x06011E5C,'EFT.InventoryLogic.Item','get_Width',0x10C67E0,42,'177695629512e5b5b43a8ebc9f1f6c4f2bb19cc588b26ffe9e8efba31ce47f01',
  'return Template.Width;', 'One virtual Template call, null failure path, then signed int32 load at ItemTemplate +0x3C.'),
 (0x06011E5D,'EFT.InventoryLogic.Item','get_Height',0x10C6810,42,'0c0e47bf32627c119de8d4bb365936792026c3a825e8912105864141c762fc95',
  'return Template.Height;', 'One virtual Template call, null failure path, then signed int32 load at ItemTemplate +0x40.'),
 (0x06011E62,'EFT.InventoryLogic.Item','get_Template',0x7227C0,5,'ca3aab76b94acd7081ad378320443ef2f9a4c3551ec59cde6a86c27d7062522a',
  'return Template__BackingField;', 'Return the ItemTemplate reference at Item +0x60.'),
 (0x06011E67,'EFT.InventoryLogic.Item','get_SpawnedInSession',0x714AA0,5,'46659b97ad030186e12fee137bc5d09a6cc17300a4f33225c4c8ecbd03ee9e81',
  'return SpawnedInSession__BackingField;', 'Return the Boolean byte at Item +0x68.'),
 (0x06011E6B,'EFT.InventoryLogic.Item','get_LimitedDiscard',0x10C6AB0,138,'ba58cbc0cf0620e8b3417bff8c4f49eef67df41cecd927b43f48d56ce539a055',
  'return Undiscardable || (!SpawnedInSession && DiscardLimit.HasValue);',
  'Virtual Undiscardable true returns true immediately. Otherwise virtual SpawnedInSession true returns false immediately. Otherwise tail-call virtual DiscardLimit; returned low byte is Nullable<int>.HasValue. The metadata usage names the exact closed HasValue helper.'),
]

FIELD_REQUIREMENTS={
 'IntVec2':{'X':(0x04003187,16,'I4','X'),'Y':(0x04003188,20,'I4','Y')},
 'EFT.InventoryLogic.AmmoTemplate':{'ammoAccr':(0x0400F69E,0x154,'I4','ammoAccr'),'ArmorDamage':(0x0400F6B8,0x1C8,'I4','ArmorDamage')},
 'EFT.InventoryLogic.ItemTemplate':{'Weight':(0x0400F7C4,0x28,'R4','Weight'),'Width':(0x0400F7C9,0x3C,'I4','Width'),'Height':(0x0400F7CA,0x40,'I4','Height'),'NotShownInSlot':(0x0400F7D8,0x88,'BOOLEAN','NotShownInSlot')},
 'EFT.InventoryLogic.Item':{'StackObjectsCount':(0x0400F804,0x24,'I4','StackObjectsCount'),'<DiscardLimit>k__BackingField':(0x0400F800,0x10,'GENERICINST','DiscardLimit__BackingField'),'<Template>k__BackingField':(0x0400F80D,0x60,'CLASS','Template__BackingField'),'<SpawnedInSession>k__BackingField':(0x0400F80E,0x68,'BOOLEAN','SpawnedInSession__BackingField')},
}
SLOTS={5:'get_Weight',11:'get_DiscardLimit',12:'CalculateCellSize',13:'get_Width',14:'get_Height',15:'get_Template',18:'get_SpawnedInSession',22:'get_Undiscardable'}
VIRTUAL_CALLS={0x06011E37:[5],0x06011E38:[15],0x06011E41:[15],0x06011E42:[15],0x06011E57:[13,14],0x06011E58:[12],0x06011E5C:[15],0x06011E5D:[15],0x06011E6B:[22,18,11]}

def full_name(t):return (t['namespace']+'.'if t['namespace']else'')+t['name']

def main():
 p=argparse.ArgumentParser(description=__doc__)
 p.add_argument('--binary',type=Path,default=Path(r'E:\SPT 5.0.x\GameAssembly.dll'))
 p.add_argument('--metadata',type=Path,default=Path(r'E:\SPT 5.0.x\EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat'))
 p.add_argument('--registration',type=Path,default=ROOT/'evidence/registration-feasibility.json')
 p.add_argument('--output',type=Path,default=ROOT/'evidence/inventory-methods-native.json')
 p.add_argument('--details',type=Path,default=ROOT/'out/inventory-methods/native')
 p.add_argument('--iced',type=Path,default=Path(r'E:\SPT 5.0.x\BepInEx\core\Iced.dll'))
 p.add_argument('--runtime-root',type=Path,default=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp'))
 a=p.parse_args();validate_output(a.output,[a.binary,a.metadata,a.registration,__file__])
 pe=StartupPE(a.binary);binary=fingerprint(a.binary);metadata=fingerprint(a.metadata)
 if binary['sha256']!=BINARY_SHA or metadata['sha256']!=METADATA_SHA:raise ValueError('Unreviewed original artifact identity')
 reg=json.loads(a.registration.read_text())
 if reg['binary']['sha256']!=binary['sha256']or reg['metadata']['sha256']!=metadata['sha256']:raise ValueError('Registration provenance differs')
 blob=a.runtime_root/'il2cpp-blob.h';kinds={int(v,16):n for n,v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)',blob.read_text())}
 c=Contracts(pe,a.metadata.read_bytes(),reg,kinds)
 module=c.modules['Assembly-CSharp.dll'];ptr=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)
 types={full_name(t):i for i,t in enumerate(c.tables['typeDefinitions'])}
 methods={m['token']:(i,m)for i,m in enumerate(c.tables['methods'])if c.tables['typeDefinitions'][m['declaringType']]['imageIndex']==0}
 fields=[]
 for owner,wanted in FIELD_REQUIREMENTS.items():
  ti=types[owner];t=c.tables['typeDefinitions'][ti];pointer=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8);off=pe.offset(pointer,t['field_count']*4)
  for name,(token,expected_offset,kind,source_name)in wanted.items():
   found=[(local,c.tables['fields'][t['fieldStart']+local])for local in range(t['field_count'])if c.tables['fields'][t['fieldStart']+local]['name']==name]
   if len(found)!=1:raise ValueError('Ambiguous original field '+owner+'.'+name)
   local,f=found[0];d=c.describe_type(f['typeIndex']);offset=struct.unpack_from('<i',pe.data,off+local*4)[0]
   if (f['token'],offset,d['kind'])!=(token,expected_offset,kind):raise ValueError('Original field contract differs '+name)
   fields.append(dict(declaringType=owner,ownerTypeDefinitionIndex=ti,fieldIndex=t['fieldStart']+local,originalToken=f'0x{token:08X}',originalName=name,sourceName=source_name,type=d,nativeRegisteredOffset=offset,nativeInstanceOffset=offset-16 if owner=='IntVec2'else offset,fieldOffsetEntryFileOffset=off+local*4,fieldOffsetArrayVA=f'0x{pointer:X}'))
 item=c.tables['typeDefinitions'][types['EFT.InventoryLogic.Item']];section=c.meta['sections']['vtableMethods'];slots=[]
 for slot,expected in SLOTS.items():
  off=section['offset']+(item['vtableStart']+slot)*4;raw=struct.unpack_from('<I',c.metadata,off)[0];mi=(raw&0x1ffffffe)>>1;m=c.tables['methods'][mi]
  if raw>>29!=3 or m['name']!=expected or m['declaringType']!=types['EFT.InventoryLogic.Item']or m['slot']!=slot:raise ValueError('Virtual slot differs')
  slots.append(dict(slot=slot,methodIndex=mi,originalToken=f"0x{m['token']:08X}",method=m['name'],encodedIndex=f'0x{raw:08X}',metadataFileOffset=off,observedFunctionPointerDisplacement=0x138+slot*16,observedMethodInfoDisplacement=0x140+slot*16))
 records=[];ranges=[]
 for token,owner,name,rva,length,sha,body,explanation in RECOVERIES:
  mi,m=methods[token];t=c.tables['typeDefinitions'][m['declaringType']];slot=(token&0xffffff)-1;va=pe.q(ptr+slot*8);off=pe.offset(va,length);data=pe.data[off:off+length];unwind=pe.function(va)
  if full_name(t)!=owner or m['name']!=name or va!=pe.base+rva or hashlib.sha256(data).hexdigest()!=sha:raise ValueError('Reviewed whole-body match failed '+hex(token))
  if unwind and unwind[:2]!=(va,va+length):raise ValueError('Bounded body differs from unwind extent')
  ranges.append((va,va+length,unwind[2]if unwind else 0))
  params=[]if not m['parameterCount']else c.tables['parameters'][m['parameterStart']:m['parameterStart']+m['parameterCount']]
  records.append(dict(originalToken=f'0x{token:08X}',declaringType=owner,declaringTypeDefinitionIndex=m['declaringType'],method=name,methodIndex=mi,methodFlags=m['flags'],returnType=c.describe_type(m['returnType']),parameters=[dict(name=q['name'],type=c.describe_type(q['typeIndex']))for q in params],sourceFile='IntVec2.cs'if owner=='IntVec2'else owner.replace('.','/')+'.cs',body=body,interpretation=explanation,native=dict(rva=f'0x{rva:X}',va=f'0x{va:X}',fileOffset=off,length=length,bytesHex=data.hex(),sha256=sha,methodPointerSlot=slot,methodPointerFileOffset=ptr+slot*8,boundary='PE unwind entry exact extent'if unwind else'Entire reviewed leaf from token-selected entry through unconditional RET; independent Iced decode required'),virtualSlots=VIRTUAL_CALLS.get(token,[])))
 # Closed Nullable<int>.HasValue usage is retained at the actual LimitedDiscard callsite.
 usage_va=0x1872C03D8;usage=pe.q(pe.offset(usage_va,8));si=(usage&0x1ffffffe)>>1
 spec=struct.unpack_from('<iii',pe.data,c.reg_fields['methodSpecs']['offset']+si*12);sm=c.tables['methods'][spec[0]];st=c.tables['typeDefinitions'][sm['declaringType']]
 if usage>>29!=6 or sm['name']!='get_HasValue'or full_name(st)!='System.Nullable`1':raise ValueError('Nullable helper usage differs')
 instptr=pe.q(c.reg_fields['genericInsts']['offset']+spec[1]*8);args=c.instances[instptr]['typeIndices']
 if len(args)!=1 or c.describe_type(args[0])['kind']!='I4':raise ValueError('Nullable helper argument differs')
 generic=c.reg_fields['genericMethodTable'];gps=reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers'];helper=[]
 for i in range(generic['count']):
  sp,gp,inv,adj=struct.unpack_from('<iiii',pe.data,generic['offset']+i*16)
  if sp!=si:continue
  hv=pe.q(gps['fileOffset']+gp*8);ho=pe.offset(hv,4);hb=pe.data[ho:ho+4]
  if hb!=bytes.fromhex('0fb601c3'):raise ValueError('Nullable HasValue native body differs')
  ranges.append((hv,hv+4,0));helper.append(dict(genericMappingIndex=i,methodSpecIndex=si,methodDefinitionIndex=spec[0],classInstantiationIndex=spec[1],typeArgument=c.describe_type(args[0]),nativeVA=f'0x{hv:X}',nativeFileOffset=ho,bytesHex=hb.hex(),sha256=hashlib.sha256(hb).hexdigest()))
 if not helper:raise ValueError('No exact closed Nullable helper mapping')
 math_usage_va=0x1872F6F28;math_usage=pe.q(pe.offset(math_usage_va,8));math_type=c.describe_type((math_usage&0x1ffffffe)>>1)
 if math_usage>>29!=1 or (math_type.get('namespace'),math_type.get('name'))!=('System','Math'):raise ValueError('AmmoFactor initialization usage differs')
 rotation=c.tables['typeDefinitions'][types['ItemRotation']];defaults={r['fieldIndex']:r for r in c.tables['fieldDefaultValues']};ds=c.meta['sections']['fieldAndParameterDefaultValueData'];db=c.metadata[ds['offset']:ds['offset']+ds['size']];rotation_literals=[]
 for fi in range(rotation['fieldStart'],rotation['fieldStart']+rotation['field_count']):
  f=c.tables['fields'][fi]
  if fi not in defaults:continue
  d=defaults[fi];value,end=constant_value(db,d['dataIndex'],c.types[d['typeIndex']]['kind'])
  rotation_literals.append(dict(name=f['name'],originalToken=f"0x{f['token']:08X}",value=value,metadataFileOffset=ds['offset']+d['dataIndex'],bytesHex=db[d['dataIndex']:end].hex()))
 if {r['name']:r['value']for r in rotation_literals}!={'Horizontal':0,'Vertical':1}:raise ValueError('Original rotation enum literals differ')
 sizes_ptr=pe.q(c.reg_fields['typeDefinitionsSizes']['offset']+types['IntVec2']*8);sizes_offset=pe.offset(sizes_ptr,16);sizes=struct.unpack_from('<IiII',pe.data,sizes_offset)
 if sizes[:2]!=(24,8):raise ValueError('IntVec2 registered size differs')
 decoded,dp,hp=decode(pe,sorted(set(ranges)),a.details,a.iced)
 by={j['address']:j['instructions']for j in decoded}
 for r in records:
  instructions=by[int(r['native']['va'],16)];addresses={i['address']for i in instructions};end=int(r['native']['va'],16)+r['native']['length']
  if sum(i['length']for i in instructions)!=r['native']['length']:raise ValueError('Decoder body coverage differs')
  for i in instructions:
   if i['flow']=='ConditionalBranch'and i['nearTarget']not in addresses:raise ValueError('Branch leaves reviewed body')
  for slot in r['virtualSlots']:
   displacement=f'{0x138+slot*16:X}h'.lower()
   if not any(i['text'].lower()=='mov rax,[rdx+'+displacement+']'for i in instructions):raise ValueError('Expected virtual function load absent')
   if not any(i['text'].lower()=='mov rdx,[rdx+'+f'{0x140+slot*16:X}h'.lower()+']'for i in instructions):raise ValueError('Expected virtual MethodInfo load absent')
  r['native']['instructions']=[dict(address=f"0x{i['address']:X}",length=i['length'],text=i['text'],flow=i['flow'],**({'target':f"0x{i['nearTarget']:X}"}if 'nearTarget'in i else{}))for i in instructions]
 constant_va=0x186A1FB68;co=pe.offset(constant_va,4);constant=pe.data[co:co+4]
 if constant!=bytes.fromhex('0000c842'):raise ValueError('100f constant differs')
 report=dict(schemaVersion=1,scope='Fifteen bounded main-game inventory bodies, independently paired to original metadata and native code; static reconstruction only.',binary=binary,metadata=metadata,registration=fingerprint(a.registration),tool=fingerprint(Path(__file__)),sourceInputs=[fingerprint(blob),fingerprint(a.runtime_root/'vm/GlobalMetadataFileInternals.h'),fingerprint(ROOT/'tools/inspect_type_contracts.py'),fingerprint(ROOT/'tools/inspect_metadata107.py'),fingerprint(ROOT/'tools/inspect_registration.py'),fingerprint(ROOT/'tools/inspect_runtime_startup.py'),fingerprint(a.iced),fingerprint(hp)],retainedDecoderOutput=fingerprint(dp),methods=records,fields=fields,virtualSlots=slots,virtualLayoutBasis='The observed 0x138+16*slot function / +8 MethodInfo pairs agree with original encoded Item vtable methods and every selected indirect call; not assumed from the installed Unity revision.',intVec2Layout='Registered offsets 16 and 20 include the boxed Il2CppObject header. The unboxed value receiver and original source FieldOffset declarations use 0 and 4; native ctor stores exactly those offsets.',nullableHasValue=dict(usageVA=f'0x{usage_va:X}',usageFileOffset=pe.offset(usage_va,8),encodedUsage=f'0x{usage:X}',methodSpecIndex=si,methodDefinitionIndex=spec[0],originalToken=f"0x{sm['token']:08X}",helperMappings=helper,meaning='Exact closed Nullable<int>.HasValue helper reads byte [RCX] and returns. LimitedDiscard tail-returns the same low byte from DiscardLimit.'),singleConstant100=dict(va=f'0x{constant_va:X}',fileOffset=co,bytesHex=constant.hex(),value=100),limitations=['Original native code and game were not executed. Focused managed checks validate reconstructed source separately.','Metadata setup, GC/native ABI and standard-library class-initialization boilerplate are native-runtime mechanics, not reproduced as explicit game C# statements. In AmmoFactor the nonpositive path resolves System.Math (encoded usage 0x2001CB09 at VA 0x1872F6F28) before the inlined arithmetic; the authored arithmetic preserves its observed wrapping integer behavior.','The declaring classes remain partial; constructors, setters and unrelated methods remain explicitly unrecovered.','Null failure helper identity follows the native null-check pattern; managed source uses its ordinary NullReferenceException semantics. No claim is made about native exception stack layout.','Floating-point parity assumes ordinary round-to-nearest single-precision operations; alternate native MXCSR modes and concurrent field races are not modeled.'])
 report['ammoFactorClassInitializationUsage']=dict(va=f'0x{math_usage_va:X}',fileOffset=pe.offset(math_usage_va,8),encodedUsage=f'0x{math_usage:X}',type=math_type)
 report['itemRotationLiterals']=rotation_literals
 report['intVec2RegisteredSize']=dict(va=f'0x{sizes_ptr:X}',fileOffset=sizes_offset,instanceSize=sizes[0],nativeSize=sizes[1],bytesHex=pe.data[sizes_offset:sizes_offset+16].hex())
 a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
 print('INVENTORY_NATIVE_REVIEW_OK methods='+str(len(records))+' fields='+str(len(fields))+' virtualSlots='+str(len(slots)))

if __name__=='__main__':main()
