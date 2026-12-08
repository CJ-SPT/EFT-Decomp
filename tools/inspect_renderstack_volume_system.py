"""Inspect complete original RenderStack volume-system orchestration without execution."""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts, constant_value
from inspect_renderstack_volume_system_eh import collect_cleanup_dependencies

ROOT=Path(__file__).resolve().parent.parent
GAME=ROOT.parent.parent


def validate_fragments(bodies):
    """Fail closed if a retained method is missing a local code edge."""
    groups = {}
    for body in bodies:
        group = groups.setdefault(body['ownerEntryVA'], {})
        for instruction in body['instructions']:
            address = instruction['address']
            if address in group:
                raise ValueError(f'overlapping native fragment ownership at {address:X}')
            group[address] = instruction
    for owner, instructions in groups.items():
        if int(owner, 16) not in instructions:
            raise ValueError('native owner entry absent from retained fragments')
        for instruction in instructions.values():
            flow = instruction['flow']
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] not in instructions and flow != 'UnconditionalBranch':
                raise ValueError(f'unresolved local native branch at {instruction["address"]:X}')
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch'):
                following = instruction['address'] + instruction['length']
                if following not in instructions:
                    raise ValueError(f'unresolved native fallthrough at {instruction["address"]:X}')


def collect_registrations(pe, contracts, registration, wanted_methods):
    specs = contracts.reg_fields["methodSpecs"]
    mappings = contracts.reg_fields["genericMethodTable"]
    pointers = registration["codeRegistrationCandidates"][0]["fields"]["genericMethodPointers"]
    spec_rows = [struct.unpack_from("<iii", pe.data, specs["offset"]+i*12) for i in range(specs["count"])]
    rows = []
    inst_field = contracts.reg_fields["genericInsts"]
    for i in range(mappings["count"]):
        spec, pointer_index, invoker, adjustor = struct.unpack_from("<iiii", pe.data, mappings["offset"]+i*16)
        if not 0 <= spec < len(spec_rows) or not -1 <= pointer_index < pointers["count"]:
            raise ValueError("generic registration index outside recorded bounds")
        if pointer_index < 0:
            continue
        method, class_inst, method_inst = spec_rows[spec]
        va = pe.q(pointers["fileOffset"]+pointer_index*8)
        if method not in wanted_methods:
            continue
        if not va:
            continue
        m = contracts.tables["methods"][method]
        owner = contracts.tables["typeDefinitions"][m["declaringType"]]
        item = dict(genericMappingIndex=i, methodSpecIndex=spec, methodDefinitionIndex=method,
                    declaringType=owner["name"], method=m["name"],
                    classInstIndex=class_inst, methodInstIndex=method_inst,
                    genericMethodPointerIndex=pointer_index, invokerIndex=invoker, adjustorIndex=adjustor,
                    nativeVA=f"0x{va:X}", nativeRVA=f"0x{va-pe.base:X}", nativeFileOffset=pe.offset(va))
        if class_inst >= 0:
            pointer = pe.q(inst_field["offset"]+class_inst*8)
            instance = contracts.instances[pointer]
            item["typeArguments"] = [contracts.describe_type(t) for t in instance["typeIndices"]]
        if method_inst >= 0:
            pointer = pe.q(inst_field['offset']+method_inst*8)
            instance = contracts.instances[pointer]
            item['methodArguments'] = [contracts.describe_type(t) for t in instance['typeIndices']]
        if method in wanted_methods:
            rows.append(item)
    return rows, []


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
    image=next(i for i in c.meta['images'] if i['name']=='RenderStack.dll')
    declarations=[]
    methods={}
    for ti in range(image['typeStart'],image['typeStart']+image['typeCount']):
        t=c.tables['typeDefinitions'][ti]
        if t['token'] != 0x02000232:continue
        fields=[]
        for fi in range(max(t['fieldStart'],0),t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex'])})
        offset_pointer=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8)
        for local,f in enumerate(fields):
            f['nativeOffset']=struct.unpack_from('<i',pe.data,pe.offset(offset_pointer)+local*4)[0]
        tm=[]
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            if not 0x06000F66 <= m['token'] <= 0x06000F8A:raise ValueError('unexpected volume-system method token')
            item={'methodIndex':mi,**m,'tokenHex':f"0x{m['token']:08X}",
                'returnTypeContract':c.describe_type(m['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],m)]}
            defaults={row['parameterIndex']:row for row in c.tables['parameterDefaultValues']}
            for local,p in enumerate(item['parameters']):
                parameter_index=m['parameterStart']+local;p['parameterIndex']=parameter_index
                if parameter_index in defaults:
                    row=defaults[parameter_index]
                    if row['dataIndex']!=-1:raise ValueError('Unexpected nonnull VolumeSystem parameter default')
                    p['default']={**row,'value':None,'encoding':'kDefaultValueIndexNull'}
            tm.append(item);methods[mi]=item
        declarations.append({'typeDefinitionIndex':ti,**t,'fields':fields,'methods':tm})
    mappings,_=collect_registrations(pe,c,reg,set(methods))
    groups={}
    for m in mappings:
        groups.setdefault(int(m['nativeVA'],16),[]).append(m)
    # Attribute constructors are nongeneric module slots; retain them too.
    module=c.modules['RenderStack.dll']
    for mi,m in methods.items():
        slot=m['token']&0xffffff
        off=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+(slot-1)*8
        va=pe.q(off)
        if va:
            groups.setdefault(va,[]).append({'methodDefinitionIndex':mi,'method':m['name'],'nativeVA':f'0x{va:X}',
                'nativeRVA':f'0x{va-pe.base:X}','source':'module method pointer','pointerFileOffset':off})
    out=ROOT/'out/renderstack-volume-system/native'
    out.mkdir(parents=True,exist_ok=True)
    ranges=[]
    for va in sorted(groups):
        f=pe.function(va)
        if f and f[0]==va:
            ranges.append(f)
        else:
            raw=pe.data[pe.offset(va,256):pe.offset(va,256)+256]
            padding=raw.find(b'\xcc\xcc')
            if padding<0:raise ValueError(f'no bounded leaf padding at {va:X}')
            ranges.append((va,va+padding,0))
    owners={begin:begin for begin,_,_ in ranges}
    seeds=sorted(groups)
    limits={va:min(seeds[i+1] if i+1<len(seeds) else va+0x4000,va+0x4000) for i,va in enumerate(seeds)}
    def prune_leaf(job):
        va=job['address']
        if pe.function(va) and pe.function(va)[0]==va:return
        by_address={i['address']:i for i in job['instructions']}
        pending=[va];seen=set()
        while pending:
            address=pending.pop()
            if address in seen:continue
            if address not in by_address:raise ValueError(f'leaf branch/fallthrough leaves decoded window at {address:X}')
            seen.add(address);instruction=by_address[address];flow=instruction['flow']
            if flow in ('ConditionalBranch','UnconditionalBranch'):
                target=instruction['nearTarget']
                if flow=='ConditionalBranch' or (target in by_address and target not in groups):pending.append(target)
            if flow not in ('Return','IndirectBranch','UnconditionalBranch','Interrupt','Exception'):
                pending.append(address+instruction['length'])
        job['instructions']=[i for i in job['instructions'] if i['address'] in seen]
    for round_index in range(9):
        decoded,path,helper=decode(pe,ranges,out,GAME/'BepInEx/core/Iced.dll')
        extra={}
        for job in decoded:
            prune_leaf(job)
            seed=owners[job['address']]
            targets=[i['nearTarget'] for i in job['instructions'] if i['flow'] in ('ConditionalBranch','UnconditionalBranch')]
            last=job['instructions'][-1]
            if last['flow'] in ('Next','Call','IndirectCall','ConditionalBranch'):
                targets.append(last['address']+last['length'])
            for target in targets:
                if seed<=target<limits[seed]:
                    f=pe.function(target)
                    if f and f[0] not in owners and f[0] not in groups and seed<=f[0]<limits[seed]:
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
            end=max(i['address']+i['length'] for i in instructions)
            if not any(i['flow'] in ('Return','IndirectBranch','UnconditionalBranch') for i in instructions):raise ValueError(f'leaf body has no terminal transfer: {va:X}')
        else:end=f[1]
        offset=pe.offset(va,end-va)
        bodies.append({'va':f'0x{va:X}','rva':f'0x{va-pe.base:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
            'bytesHex':pe.data[offset:offset+end-va].hex(),'sha256':hashlib.sha256(pe.data[offset:offset+end-va]).hexdigest(),
            'ownerEntryVA':f'0x{owners[va]:X}','mappings':groups[owners[va]],'instructions':instructions})
    validate_fragments(bodies)
    external_tails=[]
    for body in bodies:
        local={i['address'] for b in bodies if b['ownerEntryVA']==body['ownerEntryVA'] for i in b['instructions']}
        external_tails += [{'ownerEntryVA':body['ownerEntryVA'], 'siteVA':f"0x{i['address']:X}",'targetVA':f"0x{i['nearTarget']:X}"} for i in body['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in local]
    retained=out/'bodies.json'
    retained.write_text(json.dumps(bodies,indent=2)+'\n',encoding='utf-8')
    # The compiler emits unregistered specialized call wrappers at low RVAs.
    # Retain their exact native bodies alongside the metadata-bound entries.
    wrapper_targets={i['nearTarget'] for b in bodies for i in b['instructions']
        if i['flow'] in ('Call','UnconditionalBranch') and
        (0x180120000 <= i['nearTarget'] < 0x180124000 or 0x180380000 <= i['nearTarget'] < 0x1803B0000)}
    wrapper_ranges=[]
    for va in sorted(wrapper_targets):
        function=pe.function(va)
        if not function or function[0]!=va:
            offset=pe.offset(va,1024);raw=pe.data[offset:offset+1024];padding=raw.find(b'\xcc\xcc')
            if padding<0:raise ValueError(f'specialized wrapper lacks bounded leaf padding: {va:X}')
            function=(va,va+padding,0)
        wrapper_ranges.append(function)
    wrapper_decoded,_,_=decode(pe,wrapper_ranges,out/'wrappers',GAME/'BepInEx/core/Iced.dll')
    dependency_bodies=[]
    for job,function in zip(wrapper_decoded,wrapper_ranges):
        prune_leaf(job)
        va,end,_=function
        if not pe.function(va):end=max(i['address']+i['length'] for i in job['instructions'])
        offset=pe.offset(va,end-va);raw=pe.data[offset:offset+end-va]
        dependency_bodies.append({'va':f'0x{va:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'scope':'Specialized direct-call wrapper, interpreted using caller generic-context slots; not an independently registered method.'})
    primitive_roles={0x1800023E0:'Reference-array indexed store used by inlined List.Add',
        0x180002890:'Raw null-reference guard before Unity name access',
        0x180002970:'Reference List indexed load with bounds/null guards'}
    primitive_ranges=[]
    for va in primitive_roles:
        function=pe.function(va)
        if not function or function[0]!=va:
            offset=pe.offset(va,512);padding=pe.data[offset:offset+512].find(b'\xcc\xcc')
            if padding<0:raise ValueError('Unregistered primitive lacks bounded padding')
            function=(va,va+padding,0)
        primitive_ranges.append(function)
    primitive_decoded,_,_=decode(pe,primitive_ranges,out/'primitives',GAME/'BepInEx/core/Iced.dll')
    for job,function in zip(primitive_decoded,primitive_ranges):
        prune_leaf(job);va,end,_=function
        if not pe.function(va):end=max(i['address']+i['length'] for i in job['instructions'])
        offset=pe.offset(va,end-va);raw=pe.data[offset:offset+end-va]
        dependency_bodies.append({'va':f'0x{va:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'scope':'Unregistered compiler primitive interpreted from complete retained instructions: '+primitive_roles[va]})
    known_tail_targets=set(groups)|wrapper_targets
    exception_contracts=[]
    for entry in (0x184B48370,0x184B48790,0x184B48EC0,0x184B496F0,0x184B49840):
        dependencies,contract=collect_cleanup_dependencies(pe,entry,out/'eh'/f'{entry:X}',GAME/'BepInEx/core/Iced.dll')
        dependency_bodies.extend(b for b in dependencies if int(b['va'],16)!=entry)
        exception_contracts.append(contract)
    unique_dependencies={}
    for b in dependency_bodies:
        if b['va'] in unique_dependencies and b['sha256']!=unique_dependencies[b['va']]['sha256']:
            raise ValueError('shared cleanup entry differs between owners')
        unique_dependencies[b['va']]=b
    dependency_bodies=list(unique_dependencies.values())
    called={i['nearTarget'] for b in bodies+dependency_bodies for i in b['instructions'] if i['flow'] in ('Call','UnconditionalBranch')}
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
    known_tail_targets.update(int(row['va'],16) for row in call_bindings)
    if any(int(t['targetVA'],16) not in known_tail_targets for t in external_tails):
        raise ValueError('external tail transfer lacks module/selected/wrapper binding')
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
    for b in bodies+dependency_bodies:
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
    # Bind runtime generic-context slots to their original metadata declarations.
    module_offset=pe.offset(int(module['va'],16),96)
    range_count=pe.q(module_offset+64);range_offset=pe.offset(pe.q(module_offset+72),range_count*12)
    definition_count=pe.q(module_offset+80);definition_offset=pe.offset(pe.q(module_offset+88),definition_count*16)
    generic_contexts=[]
    for ri in range(range_count):
        token,start,count=struct.unpack_from('<Iii',pe.data,range_offset+ri*12)
        if token not in {t['token'] for t in declarations} | {m['token'] for m in methods.values()}:continue
        entries=[]
        for slot in range(count):
            kind,data_va=struct.unpack_from('<I4xQ',pe.data,definition_offset+(start+slot)*16)
            index=struct.unpack_from('<i',pe.data,pe.offset(data_va,4))[0]
            entry={'slot':slot,'kind':kind,'index':index,'definitionFileOffset':definition_offset+(start+slot)*16}
            if kind in (1,2,4):entry['type']=c.describe_type(index)
            elif kind==3:
                mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+index*12)
                entry['method']=describe_method(mi);entry['classArguments']=arguments(ci);entry['methodArguments']=arguments(mii)
            entries.append(entry)
        generic_contexts.append({'originalToken':f'0x{token:08X}','entries':entries})
    external_api=[];api_ranges=[]
    for ti,t in enumerate(c.tables['typeDefinitions']):
        pairs={('Unity.Profiling','ProfilerMarker','Auto'),('UnityEngine','Transform','get_position'),
            ('UnityEngine','Transform','get_position_Injected'),
            ('UnityEngine','Object','op_Implicit'),('UnityEngine','Object','op_Equality')}
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            if (t['namespace'],t['name'],m['name']) not in pairs:continue
            im=c.meta['images'][t['imageIndex']];mod=c.modules[im['name']]
            slot=(m['token']&0xffffff)-1
            off=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)+slot*8
            va=pe.q(off);function=pe.function(va)
            if not function or function[0]!=va:raise ValueError('External API identity mapping lacks exact pdata entry')
            external_api.append({'methodIndex':mi,'typeDefinitionIndex':ti,'declaringType':t['namespace']+'.'+t['name'],
                'method':m['name'],'image':im['name'],'originalToken':f"0x{m['token']:08X}",
                'nativeVA':f'0x{va:X}','pointerFileOffset':off,
                'scope':'External API initial pdata region retained only to associate inlined native operations/opaque internal-call keys with metadata identity; external implementation is not recovered.'})
            api_ranges.append(function)
    if len(external_api)!=5:raise ValueError('External API identity mapping selection differs')
    api_decoded,_,_=decode(pe,api_ranges,out/'external-api-identities',GAME/'BepInEx/core/Iced.dll')
    for record,job,function in zip(external_api,api_decoded,api_ranges):
        va,end,_=function;offset=pe.offset(va,end-va);raw=pe.data[offset:offset+end-va]
        record.update({'fileOffset':offset,'endExclusive':f'0x{end:X}','bytesHex':raw.hex(),
            'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions']})
    constants=[]
    for va,expected,label in [(0x186A1E960,1e-8,'PositionEpsilonSq comparison operand')]:
        offset=pe.offset(va,4);raw=pe.data[offset:offset+4]
        value=struct.unpack('<f',raw)[0]
        if abs(value-expected)>1e-14:raise ValueError('selected float comparison constant changed')
        constants.append({'va':f'0x{va:X}','fileOffset':offset,'bytesHex':raw.hex(),
            'sha256':hashlib.sha256(raw).hexdigest(),'value':value,'role':label})
    icalls=[]
    for va in (0x185C758A0,0x185C83D10):
        offset=pe.offset(va);end=pe.data.index(0,offset,offset+256);raw=pe.data[offset:end+1]
        icalls.append({'va':f'0x{va:X}','fileOffset':offset,'sizeBytes':len(raw),
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'name':raw[:-1].decode('ascii'),
            'scope':'Original internal-call name only; external implementation is not recovered.'})
    referenced=[]
    for ti,t in enumerate(c.tables['typeDefinitions']):
        if (t['namespace'],t['name']) not in {
            ('RenderStackStructure.Volumes','RenderStackVolume'),('RenderStackStructure.Volumes','RenderStackPlayerVolume'),
            ('RenderStackStructure.Volumes','VolumeSpatialData'),('RenderStackStructure.Volumes','VolumeBlendQuery'),
            ('RenderStackStructure.Volumes','VolumePropertySet'),('RenderStackStructure.Core','RenderStack'),
            ('UnityEngine','Object'),('UnityEngine','Transform'),('Unity.Profiling','ProfilerMarker')}:continue
        fields=[];offset_pointer=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8)
        for local,fi in enumerate(range(max(t['fieldStart'],0),t['fieldStart']+t['field_count'])):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex']),
                'nativeOffset':struct.unpack_from('<i',pe.data,pe.offset(offset_pointer)+local*4)[0]})
        referenced.append({'typeDefinitionIndex':ti,**t,'fields':fields,
            'methods':[{'methodIndex':mi,**c.tables['methods'][mi],
                'returnTypeContract':c.describe_type(c.tables['methods'][mi]['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],c.tables['methods'][mi])]}
                for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count'])]})
    report={'schemaVersion':1,'scope':'Complete RenderStackVolumeSystem declarations, module/generic registration and retained native instruction inventory; no original code execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),
            identity(header.parent/'il2cpp-class-internals.h'),identity(header.parent/'il2cpp-metadata.h'),identity(helper),
            identity(GAME/'BepInEx/core/Iced.dll')]+[identity(ROOT/'tools'/name) for name in [
                'inspect_renderstack_bindings.py','inspect_renderstack_volume_system_eh.py','inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']],
        'externalApiIdentityMappings':external_api,'internalCallNames':icalls,'referencedDeclarations':referenced,
        'exceptionContracts':exception_contracts,'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),
        'externalTailTransfers':external_tails,'externalTailValidation':'Every external tail targets a selected retained entry, specialized direct-call wrapper or independently module-bound original method.','metadataUsageSlots':list(usages.values()),'genericContexts':generic_contexts,'selectedDataConstants':constants,'dependencyNativeBodies':dependency_bodies,
        'fragmentValidation':'All conditional targets and fallthrough instructions resolve within each original entry owner; external unconditional terminal transfers are retained as tail-call candidates.',
        'tailCallTargets':sorted({f"0x{i['nearTarget']:X}" for b in bodies for i in b['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in {n['address'] for fragment in bodies if fragment['ownerEntryVA']==b['ownerEntryVA'] for n in fragment['instructions']}}),
        'status':'static native inventory decoded; behavioral source validation is separate in renderstack-volume-system-recovery.json',
        'summary':{'types':len(declarations),'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies),'specializedCallWrappers':len(wrapper_ranges),'cleanupDependencyBodies':len(dependency_bodies)}}
    (ROOT/'evidence/renderstack-volume-system-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(report['summary']))
    return report


if __name__=='__main__':collect()
