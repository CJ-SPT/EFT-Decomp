"""Read GlobalEvents metadata and bounded native generic bodies without execution."""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import collect_registrations, method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts

ROOT=Path(__file__).resolve().parent.parent
GAME=ROOT.parent.parent


def collect():
    binary=GAME/'GameAssembly.dll'
    metadata=GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat'
    registration=ROOT/'evidence/registration-feasibility.json'
    reg=json.loads(registration.read_text(encoding='utf-8-sig'))
    pe=StartupPE(binary)
    if hashlib.sha256(pe.data).hexdigest()!=reg['binary']['sha256'] or identity(metadata)['sha256']!=reg['metadata']['sha256']:
        raise ValueError('Original inputs differ from frozen registration')
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    kinds={int(v,16):n for n,v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)',header.read_text())}
    c=Contracts(pe,metadata.read_bytes(),reg,kinds)
    image=next(i for i in c.meta['images'] if i['name']=='GlobalEvents.dll')
    declarations=[]
    methods={}
    for ti in range(image['typeStart'],image['typeStart']+image['typeCount']):
        t=c.tables['typeDefinitions'][ti]
        fields=[]
        for fi in range(max(t['fieldStart'],0),t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex'])})
        tm=[]
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            item={'methodIndex':mi,**m,'tokenHex':f"0x{m['token']:08X}",
                'returnTypeContract':c.describe_type(m['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],m)]}
            tm.append(item);methods[mi]=item
        declarations.append({'typeDefinitionIndex':ti,**t,'fields':fields,'methods':tm})
    mappings,_=collect_registrations(pe,c,reg,set(methods))
    groups={}
    for m in mappings:
        groups.setdefault(int(m['nativeVA'],16),[]).append(m)
    # Attribute constructors are nongeneric module slots; retain them too.
    module=c.modules['GlobalEvents.dll']
    for mi,m in methods.items():
        slot=m['token']&0xffffff
        off=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+(slot-1)*8
        va=pe.q(off)
        if va:
            groups.setdefault(va,[]).append({'methodDefinitionIndex':mi,'method':m['name'],'nativeVA':f'0x{va:X}',
                'nativeRVA':f'0x{va-pe.base:X}','source':'module method pointer','pointerFileOffset':off})
    out=ROOT/'out/global-events/native'
    out.mkdir(parents=True,exist_ok=True)
    ranges=[]
    for va in sorted(groups):
        f=pe.function(va)
        if f and f[0]==va:
            ranges.append(f)
        else:
            raw=pe.data[pe.offset(va,64):pe.offset(va,64)+64]
            candidates=[i+1 for i,b in enumerate(raw) if b==0xc3]
            candidates += [i+3 for i in range(len(raw)-2) if raw[i:i+3]==b'\xc2\x00\x00']
            if not candidates:raise ValueError(f'no bounded leaf RET candidate at {va:X}')
            # Decoding must independently confirm the final byte candidate is
            # an actual RET instruction rather than a byte inside an operand.
            ranges.append((va,va+min(candidates),0))
    owners={begin:begin for begin,_,_ in ranges}
    seeds=sorted(groups)
    limits={va:min(seeds[i+1] if i+1<len(seeds) else va+0x4000,va+0x4000) for i,va in enumerate(seeds)}
    for round_index in range(9):
        decoded,path,helper=decode(pe,ranges,out,GAME/'BepInEx/core/Iced.dll')
        extra={}
        for job in decoded:
            seed=owners[job['address']]
            targets=[i['nearTarget'] for i in job['instructions'] if i['flow'] in ('ConditionalBranch','UnconditionalBranch')]
            last=job['instructions'][-1]
            if last['flow'] in ('Next','Call','IndirectCall','ConditionalBranch'):
                targets.append(last['address']+last['length'])
            for target in targets:
                if seed<=target<limits[seed]:
                    f=pe.function(target)
                    if f and f[0] not in owners and seed<=f[0]<limits[seed]:
                        extra[f[0]]=(f,seed)
        if not extra:break
        for begin,(function,seed) in extra.items():
            ranges.append(function);owners[begin]=seed
    else:raise ValueError('bounded local native fragment traversal exceeded nine rounds')
    bodies=[]
    for job in decoded:
        va=job['address'];instructions=job['instructions']
        f=pe.function(va)
        if not f or f[0]!=va:
            end=next((i['address']+i['length'] for i in instructions if i['flow']=='Return'),None)
            if end is None:raise ValueError(f'leaf body has no return: {va:X}')
            instructions=[i for i in instructions if i['address']<end]
        else:end=f[1]
        offset=pe.offset(va,end-va)
        bodies.append({'va':f'0x{va:X}','rva':f'0x{va-pe.base:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
            'bytesHex':pe.data[offset:offset+end-va].hex(),'sha256':hashlib.sha256(pe.data[offset:offset+end-va]).hexdigest(),
            'ownerEntryVA':f'0x{owners[va]:X}','mappings':groups[owners[va]],'instructions':instructions})
    retained=out/'bodies.json'
    retained.write_text(json.dumps(bodies,indent=2)+'\n',encoding='utf-8')
    called={i['nearTarget'] for b in bodies for i in b['instructions'] if i['flow'] in ('Call','UnconditionalBranch')}
    call_bindings=[]
    for image_row in c.meta['images']:
        mod=c.modules.get(image_row['name'])
        if not mod or not mod['methodPointerCount']:continue
        pointer_offset=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)
        for ti in range(image_row['typeStart'],image_row['typeStart']+image_row['typeCount']):
            t=c.tables['typeDefinitions'][ti]
            for mi in range(max(0,t['methodStart']),t['methodStart']+t['method_count']):
                m=c.tables['methods'][mi]
                slot=(m['token']&0xffffff)-1
                if not 0<=slot<mod['methodPointerCount']:continue
                va=pe.q(pointer_offset+slot*8)
                if va in called:
                    call_bindings.append({'va':f'0x{va:X}','rva':f'0x{va-pe.base:X}','image':image_row['name'],
                        'type':t['namespace']+'.'+t['name'],'method':m['name'],'methodIndex':mi,
                        'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],m)]})
    specs_field=c.reg_fields['methodSpecs'];map_field=c.reg_fields['genericMethodTable']
    pointers=reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    def arguments(index):
        if index<0:return []
        instance=c.instances[pe.q(c.reg_fields['genericInsts']['offset']+index*8)]
        return [c.describe_type(i) for i in instance['typeIndices']]
    def describe_method(mi):
        m=c.tables['methods'][mi];owner=c.tables['typeDefinitions'][m['declaringType']]
        return {'methodIndex':mi,'type':owner['name'],'namespace':owner['namespace'],'method':m['name'],
            'image':c.meta['images'][owner['imageIndex']]['name']}
    generic_helpers=[]
    for i in range(map_field['count']):
        spec,pi,invoker,adjustor=struct.unpack_from('<iiii',pe.data,map_field['offset']+i*16)
        if pi<0:continue
        va=pe.q(pointers['fileOffset']+pi*8)
        if va not in called:continue
        mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+spec*12)
        generic_helpers.append({'va':f'0x{va:X}','rva':f'0x{va-pe.base:X}',**describe_method(mi),
            'methodSpecIndex':spec,'classArguments':arguments(ci),'methodArguments':arguments(mii)})
    usages={}
    for b in bodies:
        for instruction in b['instructions']:
            for match in re.finditer(r'\[([0-9A-Fa-f]{9})h\]',instruction['text']):
                va=int(match.group(1),16)
                try:encoded=pe.q(pe.offset(va))
                except ValueError:continue
                kind=(encoded>>29)&7;index=(encoded&0x1fffffff)>>1
                if encoded>>32 or not encoded&1 or kind not in range(1,7):continue
                row={'va':f'0x{va:X}','encoded':f'0x{encoded:X}','kind':kind,'index':index}
                try:
                    if kind in (1,2):row['type']=c.describe_type(index)
                    elif kind==3:row['method']=describe_method(index)
                    elif kind==5:
                        table=c.meta['sections']['stringLiterals'];data=c.meta['sections']['stringLiteralData']
                        a,z=struct.unpack_from('<II',c.metadata,table['offset']+index*4)
                        if not 0<=a<=z<=data['size']:continue
                        row['literal']=c.metadata[data['offset']+a:data['offset']+z].decode('utf-8')
                    elif kind==6:
                        mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+index*12)
                        row['method']=describe_method(mi);row['classArguments']=arguments(ci);row['methodArguments']=arguments(mii)
                    else:row['fieldRef']=c.tables['fieldRefs'][index]
                except (IndexError,KeyError,UnicodeDecodeError,struct.error):continue
                usages[va]=row
    binding_path=out/'call-bindings.json'
    binding_path.write_text(json.dumps({'direct':call_bindings,'generic':generic_helpers,'usages':list(usages.values())},indent=2)+'\n',encoding='utf-8')
    compact_calls={}
    for row in call_bindings+generic_helpers:
        bucket=compact_calls.setdefault(row['va'],{'va':row['va'],'rva':row['rva'],'candidates':{}})
        item=bucket['candidates'].setdefault(row['methodIndex'],{k:row[k] for k in ['methodIndex','type','method','image']})
        item['mappingCount']=item.get('mappingCount',0)+1
    for row in compact_calls.values():row['candidates']=list(row['candidates'].values())
    slots=[]
    for ns,name,wanted_slots in [('System','Type',[13,20,33,69,100]),('System','String',[2]),('BitPacking','IBitWriterStream',[13,23]),('BitPacking','IBitReaderStream',[13,23])]:
        owner=next(t for t in c.tables['typeDefinitions'] if t['namespace']==ns and t['name']==name)
        for slot in wanted_slots:
            if owner['vtable_count'] and ns!='BitPacking':
                off=c.meta['sections']['vtableMethods']['offset']+(owner['vtableStart']+slot)*4
                encoded=struct.unpack_from('<I',c.metadata,off)[0];mi=(encoded&0x1ffffffe)>>1
                if encoded>>29==3:m=c.tables['methods'][mi]
                else:
                    current=owner
                    while True:
                        matches=[(current['methodStart']+i,m) for i,m in enumerate(c.tables['methods'][current['methodStart']:current['methodStart']+current['method_count']]) if m['slot']==slot]
                        if len(matches)==1:mi,m=matches[0];break
                        if matches or current['parentIndex']<0:raise ValueError('virtual declaration slot is ambiguous/missing')
                        current=c.tables['typeDefinitions'][c.describe_type(current['parentIndex'])['typeDefinitionIndex']]
            else:
                candidates=[(owner['methodStart']+i,m) for i,m in enumerate(c.tables['methods'][owner['methodStart']:owner['methodStart']+owner['method_count']]) if m['slot']==slot]
                if len(candidates)!=1:raise ValueError('interface slot mapping ambiguous')
                mi,m=candidates[0];off=None;encoded=None
            slots.append({'owner':ns+'.'+name,'slot':slot,'pointerDisplacement':0x138+slot*16,
                'methodIndex':mi,'method':m['name'],'originalToken':f"0x{m['token']:08X}",
                'parameters':[{**p,'type':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],m)],
                'metadataFileOffset':off,'encodedIndex':encoded})
    report={'schemaVersion':1,'scope':'Static GlobalEvents original declarations and generic-native registration; no original code execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),identity(helper),
            identity(GAME/'BepInEx/core/Iced.dll')]+[identity(ROOT/'tools'/name) for name in [
                'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']],
        'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),
        'selectedVirtualSlotContracts':slots,
        'metadataUsageSlots':list(usages.values()),
        'status':'static native inventory decoded; behavioral source validation is separate in global-events-recovery.json',
        'summary':{'types':image['typeCount'],'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies)}}
    (ROOT/'evidence/global-events-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(report['summary']))
    for b in bodies:
        print(b['rva'],','.join(sorted({m['method'] for m in b['mappings']})),len(b['instructions']), 'instructions')


if __name__=='__main__':collect()
