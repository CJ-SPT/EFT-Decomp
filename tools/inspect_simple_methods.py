"""Recover exact small native leaf bodies from real Assembly-CSharp methods.

Offline only. Tokens select codegen-module slots; instance fields must agree in
owner, native offset and full type. Compiler-owned backing fields are deferred.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_registration import fingerprint, validate_output
from inspect_type_contracts import Contracts
from inspect_runtime_startup import decode


def memory_operand(data, opcode, byte_modrm, wide_modrm):
    n=len(opcode)
    if not data.startswith(opcode):return None
    if data[n]==byte_modrm:
        offset=struct.unpack_from("<b",data,n+1)[0];end=n+2
    elif data[n]==wide_modrm:
        offset=struct.unpack_from("<i",data,n+1)[0];end=n+5
    else:return None
    return (offset,end+1)if data[end]==0xc3 else None


def identify(data):
    if data.startswith(b"\x32\xc0\xc3"):return dict(kind="constant",value=0,storage="BOOLEAN",length=3)
    if data.startswith(b"\xb0\x01\xc3"):return dict(kind="constant",value=1,storage="BOOLEAN",length=3)
    if data.startswith(b"\x33\xc0\xc3"):return dict(kind="constant",value=0,storage="integer-or-reference",length=3)
    if data[0]==0xb8 and data[5]==0xc3:return dict(kind="constant",value=struct.unpack_from("<i",data,1)[0],storage="I4",length=6)
    if data[:2]==b"\x83\x79" and data[3:8]==b"\x00\x0f\x9e\xc0\xc3":
        return dict(kind="signed-zero-predicate",offset=struct.unpack_from("<b",data,2)[0],storage="I4",length=8)
    for opcode,storage in ((b"\x48\x8b","reference"),(b"\x8b","I4"),(b"\x0f\xb6","U1"),
        (b"\x0f\xbe","I1"),(b"\x0f\xb7","U2"),(b"\x0f\xbf","I2"),(b"\xf3\x0f\x10","R4"),(b"\xf2\x0f\x10","R8")):
        found=memory_operand(data,opcode,0x41,0x81)
        if found:return dict(kind="field-getter",offset=found[0],storage=storage,length=found[1])
    for opcode,storage,m8,m32 in ((b"\x89","I4",0x51,0x91),(b"\x88","U1",0x51,0x91),
        (b"\xf3\x0f\x11","R4",0x49,0x89),(b"\xf2\x0f\x11","R8",0x49,0x89)):
        found=memory_operand(data,opcode,m8,m32)
        if found:return dict(kind="field-setter",offset=found[0],storage=storage,length=found[1])
    return None


def type_identity(d):
    return (d["kind"],d.get("byref",False),d.get("typeDefinitionIndex"),
        type_identity(d["definition"])if"definition"in d else None,
        tuple(type_identity(a)for a in d.get("arguments",[])),type_identity(d["element"])if"element"in d else None)


def csharp_field(name):
    return name if name.isidentifier() and name not in {"class","event","base","this","ref","out","in","params","return","object","string","int","bool","float","double","readonly","public","private","internal","protected"} else '@'+name if name.isidentifier() else None


def reference_type(d):
    return d["kind"]in("CLASS","OBJECT","STRING","SZARRAY","ARRAY")or(d["kind"]=="GENERICINST"and d.get("definition",{}).get("kind")=="CLASS")


def storage_matches(storage,d):
    if storage=="reference":return reference_type(d)
    if storage=="I4":return d["kind"]in("I4","U4")
    if storage=="U1":return d["kind"]in("BOOLEAN","U1")
    return d["kind"]==storage


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--binary",type=Path,default=Path(r"E:\SPT 5.0.x\GameAssembly.dll"))
    parser.add_argument("--metadata",type=Path,default=Path(r"E:\SPT 5.0.x\EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat"))
    parser.add_argument("--registration",type=Path,default=Path(__file__).resolve().parent.parent/"evidence/registration-feasibility.json")
    parser.add_argument("--runtime-root",type=Path,default=Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp"))
    parser.add_argument("--output",type=Path,default=Path(__file__).resolve().parent.parent/"evidence/simple-method-candidates.json")
    parser.add_argument("--iced",type=Path,default=Path(r"E:\SPT 5.0.x\BepInEx\core\Iced.dll"))
    args=parser.parse_args();validate_output(args.output,[args.binary,args.metadata,args.registration,__file__])
    from inspect_registration import PE
    pe=PE(args.binary);registration=json.loads(args.registration.read_text());binary=fingerprint(args.binary);metadata=fingerprint(args.metadata)
    if binary["sha256"]!=registration["binary"]["sha256"]or metadata["sha256"]!=registration["metadata"]["sha256"]:raise ValueError("registration input identities disagree")
    source=args.runtime_root/"il2cpp-blob.h";kinds={int(v,16):n for n,v in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)",source.read_text())}
    c=Contracts(pe,args.metadata.read_bytes(),registration,kinds);module=c.modules["Assembly-CSharp.dll"];pointers=pe.offset(int(module["methodPointers"],16),module["methodPointerCount"]*8)
    field_cache={}
    def fields(owner,visited=None):
        if owner in field_cache:return field_cache[owner]
        visited=set()if visited is None else visited
        if owner in visited:raise ValueError("cyclic inheritance")
        visited.add(owner);t=c.tables["typeDefinitions"][owner];result=[];count=t["field_count"]
        if count:
            offset_ptr=pe.q(c.reg_fields["fieldOffsets"]["offset"]+owner*8);offsets=pe.offset(offset_ptr,count*4)
            for local in range(count):
                i=t["fieldStart"]+local;f=c.tables["fields"][i];description=c.describe_type(f["typeIndex"])
                if int(description["attrs"],16)&0x10:continue
                result.append(dict(ownerTypeDefinitionIndex=owner,declaringType=(t["namespace"]+'.'if t["namespace"]else'')+t["name"],
                    fieldIndex=i,token=f"0x{f['token']:08X}",name=f["name"],type=description,
                    nativeOffset=struct.unpack_from("<i",pe.data,offsets+local*4)[0],
                    fieldOffsetEntryFileOffset=offsets+local*4,fieldOffsetArrayVA=f"0x{offset_ptr:X}"))
        if t["parentIndex"]>=0:
            parent=c.definition_index(t["parentIndex"])
            if parent is not None:result+=fields(parent,visited)
        field_cache[owner]=result;return result
    candidates=[];deferred=[];scanned=0
    for owner,t in enumerate(c.tables["typeDefinitions"]):
        if t["imageIndex"]!=0 or t["bitfield"]&1 or t["genericContainerIndex"]>=0 or t["namespace"]!="EFT.InventoryLogic"or any(x in t["name"]for x in('<','>','`')):continue
        for i in range(max(t["methodStart"],0),t["methodStart"]+t["method_count"]):
            m=c.tables["methods"][i]
            if m["flags"]&0x10 or m["genericContainerIndex"]>=0 or m["parameterCount"]>1 or m["name"]in('.ctor','.cctor')or any(ch in m['name']for ch in('<','>')):continue
            scanned+=1;slot=(m["token"]&0xffffff)-1
            if not 0<=slot<module["methodPointerCount"]:raise ValueError("method token outside module")
            va=pe.q(pointers+slot*8)
            if not va:continue
            off=pe.offset(va,32);match=identify(pe.data[off:off+32])
            if not match:continue
            result=c.describe_type(m["returnType"]);params=[]if not m["parameterCount"]else c.tables["parameters"][m["parameterStart"]:m["parameterStart"]+m["parameterCount"]]
            body=None;field=None;constraints=[]
            if match["kind"]=="constant":
                if params:continue
                value=match["value"]
                if result["kind"]=="BOOLEAN":body='{ return '+('true'if value else'false')+'; }'if value in(0,1)else None
                elif match["storage"]!="BOOLEAN"and result["kind"]in('I4','U4'):body='{ return '+str(value if result["kind"]=='I4'else value&0xffffffff)+('u'if result['kind']=='U4'else'')+'; }'
                elif match["storage"]=="integer-or-reference"and reference_type(result):body='{ return null; }'
                if body is None:continue
            else:
                if match["kind"]=="field-setter":
                    if len(params)!=1 or result["kind"]!='VOID':continue
                    desired=c.describe_type(params[0]["typeIndex"])
                    desired_index=params[0]["typeIndex"]
                elif match["kind"]=="signed-zero-predicate":
                    if params or result["kind"]!='BOOLEAN':continue
                    desired=None
                    desired_index=None
                else:
                    if params:continue
                    desired=result
                    desired_index=m['returnType']
                def exact_native_type(index):
                    row=c.types[index];return row['kind'],row['byref'],row['unionValue']
                eligible=[f for f in fields(owner)if f['nativeOffset']==match['offset']and storage_matches(match['storage'],f['type'])and(desired is None and f['type']['kind']=='I4'or desired is not None and exact_native_type(desired_index)==exact_native_type(f['type']['index']))]
                if len(eligible)!=1:continue
                field=eligible[0];name=csharp_field(field['name'])
                if match['kind']=='field-setter'and int(field['type']['attrs'],16)&0x20:continue
                if field['ownerTypeDefinitionIndex']!=owner and int(field['type']['attrs'],16)&7==1:constraints.append('Field is private on a base type; direct C# access requires source/IL representation work.')
                if name is None:constraints.append('Compiler-owned backing-field identifier cannot be written directly in ordinary C#; preserve the corresponding property and unrecovered constructor/setter behavior.')
                else:body='{ '+(name+' = '+params[0]['name']+';'if match['kind']=='field-setter'else'return '+name+(' <= 0'if match['kind']=='signed-zero-predicate'else'')+';')+' }'
            record=dict(image='Assembly-CSharp.dll',declaringType=(t['namespace']+'.'if t['namespace']else'')+t['name'],declaringTypeDefinitionIndex=owner,
                method=m['name'],methodIndex=i,originalToken=f"0x{m['token']:08X}",methodFlags=m['flags'],returnType=result,
                parameters=[{**p,'type':c.describe_type(p['typeIndex'])}for p in params],
                native=dict(rva=f"0x{va-pe.base:X}",va=f"0x{va:X}",fileOffset=off,length=match['length'],bytesHex=pe.data[off:off+match['length']].hex(),
                    sha256=hashlib.sha256(pe.data[off:off+match['length']]).hexdigest(),methodPointerSlot=slot,methodPointerFileOffset=pointers+slot*8,
                    bodyBoundaryBasis='Exact straight-line opcode whitelist begins at the token-selected entry and terminates with unconditional RET; no branch/call or omitted prologue.'),
                pattern=match,field=field,csharpBodyProposal=body,promotionConstraints=constraints,
                status='native-reviewed-body-proposal; source not promoted or behavior-executed')
            (deferred if constraints or body is None else candidates).append(record)
    priorities={'EFT.InventoryLogic.Item':0,'EFT.InventoryLogic.AmmoTemplate':1,'EFT.InventoryLogic.Weapon':2,'EFT.InventoryLogic.Slot':3,'EFT.InventoryLogic.ItemTemplate':4}
    def rank(r):return (priorities.get(r['declaringType'],5),0 if r['field']else 1,r['declaringType'],r['methodIndex'])
    candidates.sort(key=rank);deferred.sort(key=rank);selected=candidates[:20]
    ranges=sorted({(int(r['native']['va'],16),int(r['native']['va'],16)+r['native']['length'],0)for r in selected})
    decoded,details,helper=decode(pe,ranges,Path(__file__).resolve().parent.parent/'out/simple-method-candidates/native',args.iced.resolve())
    instructions={int(j['address']):j['instructions']for j in decoded}
    for r in selected:
        proof=instructions[int(r['native']['va'],16)]
        if proof[-1]['flow']!='Return'or any(i['flow']!='Next'for i in proof[:-1])or sum(i['length']for i in proof)!=r['native']['length']:raise ValueError('Leaf whitelist disagrees with independent Iced decoding')
        r['native']['instructions']=[dict(address=f"0x{i['address']:X}",length=i['length'],text=i['text'],flow=i['flow'])for i in proof]
    report=dict(schemaVersion=1,scope='Actual main-game leaf method body recovery; read-only proposals for later source promotion',binary=binary,metadata=metadata,
        registration=fingerprint(args.registration),sourceInputs=[fingerprint(__file__),fingerprint(Path(__file__).with_name('inspect_type_contracts.py')),fingerprint(Path(__file__).with_name('inspect_registration.py')),fingerprint(Path(__file__).with_name('inspect_metadata107.py')),fingerprint(Path(__file__).with_name('inspect_runtime_startup.py')),fingerprint(source),fingerprint(args.iced),fingerprint(helper)],
        retainedDecoderOutput=fingerprint(details),
        selected=selected,deferredCompilerFieldExamples=deferred[:5],summary=dict(scannedOrdinaryInstanceMethods=scanned,eligibleBodyProposals=len(candidates),selectedBodyProposals=len(selected),deferredFieldBodies=len(deferred)),
        limitations=['Only EFT.InventoryLogic non-generic ordinary instance types were scanned; this is not a whole-game negative search.','Native opcode semantics and metadata/field pairing establish static body proposals, not observations of original execution.','A method body does not implement its declaring type or dependency closure; existing unrecovered APIs and constructors must be preserved when promoting it.','Shared native addresses may serve many methods; each candidate is independently identified by its original metadata token/module slot.','No source files, game files, generated reference project, Unity build, native player, or service state was changed.'])
    args.output.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8');print(json.dumps(report['summary']))
    for r in selected:print(r['declaringType']+'.'+r['method'],r['native']['rva'],r['csharpBodyProposal'])


if __name__=='__main__':main()
