"""Inspect selected RenderStack core graphics-list native bodies without execution."""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts, constant_value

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
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] not in instructions:
                raise ValueError(f'unresolved local native branch at {instruction["address"]:X}')
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):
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
        if method_inst >= 0:
            pointer = pe.q(inst_field['offset']+method_inst*8)
            instance = contracts.instances[pointer]
            item['methodArguments'] = [contracts.describe_type(t) for t in instance['typeIndices']]
        if class_inst >= 0:
            pointer = pe.q(inst_field["offset"]+class_inst*8)
            instance = contracts.instances[pointer]
            item["typeArguments"] = [contracts.describe_type(t) for t in instance["typeIndices"]]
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
        if t['token'] not in {0x020003EC,0x020003ED}:continue
        fields=[]
        for fi in range(max(t['fieldStart'],0),t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex'])})
        offsets=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8)
        for local,f in enumerate(fields):f['nativeOffset']=struct.unpack_from('<i',pe.data,pe.offset(offsets)+local*4)[0]
        tm=[]
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            item={'methodIndex':mi,**m,'tokenHex':f"0x{m['token']:08X}",
                'returnTypeContract':c.describe_type(m['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],m)]}
            tm.append(item);methods[mi]=item
        declarations.append({'typeDefinitionIndex':ti,**t,'fields':fields,'methods':tm})
    parameter_owners={pi:m for m in methods.values()for pi in range(m['parameterStart'],m['parameterStart']+m['parameterCount'])}
    default_section=c.meta['sections']['fieldAndParameterDefaultValueData']
    default_data=c.metadata[default_section['offset']:default_section['offset']+default_section['size']]
    parameter_defaults=[]
    for row in c.tables['parameterDefaultValues']:
        if row['parameterIndex'] not in parameter_owners:continue
        m=parameter_owners[row['parameterIndex']];p=c.tables['parameters'][row['parameterIndex']]
        value,end=constant_value(default_data,row['dataIndex'],c.types[row['typeIndex']]['kind'])
        parameter_defaults.append({**row,'originalMethodToken':f"0x{m['token']:08X}",'parameter':p['name'],
            'originalParameterToken':f"0x{p['token']:08X}",'parameterType':c.describe_type(p['typeIndex']),
            'constantType':c.describe_type(row['typeIndex']),'value':value,
            'metadataFileOffset':default_section['offset']+row['dataIndex'],'rawBytes':default_data[row['dataIndex']:end].hex()})
    external_enums=[]
    field_defaults={row['fieldIndex']:row for row in c.tables['fieldDefaultValues']}
    for ti,t in enumerate(c.tables['typeDefinitions']):
        selected=t['namespace']=='Unity.Collections' and t['name']=='NativeArrayOptions'
        if t['name']=='Target' and t['declaringTypeIndex']>=0:
            parent=c.describe_type(t['declaringTypeIndex'])
            selected=parent.get('namespace')=='UnityEngine' and parent.get('name')=='GraphicsBuffer'
        if not selected:continue
        literals=[]
        for fi in range(t['fieldStart'],t['fieldStart']+t['field_count']):
            if fi not in field_defaults:continue
            row=field_defaults[fi];value,end=constant_value(default_data,row['dataIndex'],c.types[row['typeIndex']]['kind'])
            literals.append({'name':c.tables['fields'][fi]['name'],'value':value,'metadataFileOffset':default_section['offset']+row['dataIndex'],'rawBytes':default_data[row['dataIndex']:end].hex()})
        external_enums.append({'typeDefinitionIndex':ti,'namespace':t['namespace'],'name':t['name'],'literals':literals})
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
    out=ROOT/'out/renderstack-graphics-list/native'
    out.mkdir(parents=True,exist_ok=True)
    # Decode containers once; retain each entry's reachable instruction graph.
    # Compiler-folded cold fragments may be shared by several entry points.
    ranges={}
    def add_container(address):
        f=pe.function(address)
        if f is None:
            offset=pe.offset(address,4096)
            padding=pe.data[offset:offset+4096].find(b'\xcc\xcc')
            if padding<0:raise ValueError(f'no bounded non-unwind code at {address:X}')
            f=(address,address+padding,0)
        if f[0] not in ranges:ranges[f[0]]=f;return True
        return False
    for seed in groups:add_container(seed)
    for round_index in range(32):
        decoded,path,helper=decode(pe,list(ranges.values()),out,GAME/'BepInEx/core/Iced.dll')
        all_instructions={}
        for job in decoded:
            for instruction in job['instructions']:
                prior=all_instructions.setdefault(instruction['address'],instruction)
                if prior!=instruction:raise ValueError('conflicting overlapping native decoding')
        missing=set();reachable={}
        for seed in groups:
            pending=[seed];seen=set()
            while pending:
                address=pending.pop()
                if address in seen:continue
                instruction=all_instructions.get(address)
                if instruction is None:
                    missing.add(address);continue
                seen.add(address);flow=instruction['flow']
                if flow=='ConditionalBranch':pending.append(instruction['nearTarget'])
                if flow=='UnconditionalBranch':
                    target=instruction['nearTarget']
                    pending.append(target)
                elif flow not in ('Return','IndirectBranch','Interrupt','Exception') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):
                    pending.append(address+instruction['length'])
            reachable[seed]=seen
        if not missing:break
        if len(ranges)>1024:raise ValueError('native fragment graph exceeds 1024 containers')
        if not any([add_container(target) for target in sorted(missing)]):
            raise ValueError('native graph target is not on a decoded instruction boundary')
    else:raise ValueError('native graph did not close within 32 rounds')
    bodies=[]
    for seed,seen in reachable.items():
        addresses=sorted(seen);runs=[]
        for address in addresses:
            if not runs or address!=runs[-1][-1]+all_instructions[runs[-1][-1]]['length']:runs.append([])
            runs[-1].append(address)
        for run in runs:
            begin=run[0];end=run[-1]+all_instructions[run[-1]]['length'];offset=pe.offset(begin,end-begin)
            bodies.append({'va':f'0x{begin:X}','rva':f'0x{begin-pe.base:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
                'bytesHex':pe.data[offset:offset+end-begin].hex(),'sha256':hashlib.sha256(pe.data[offset:offset+end-begin]).hexdigest(),
                'ownerEntryVA':f'0x{seed:X}','mappings':groups[seed],'instructions':[all_instructions[a] for a in run]})
    validate_fragments(bodies)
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
    # Bind runtime generic-context slots to their original metadata declarations.
    module_offset=pe.offset(int(module['va'],16),96)
    range_count=pe.q(module_offset+64);range_offset=pe.offset(pe.q(module_offset+72),range_count*12)
    definition_count=pe.q(module_offset+80);definition_offset=pe.offset(pe.q(module_offset+88),definition_count*16)
    generic_contexts=[]
    for ri in range(range_count):
        token,start,count=struct.unpack_from('<Iii',pe.data,range_offset+ri*12)
        if token not in ({t['token'] for t in declarations}|{m['token'] for m in methods.values()}):continue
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
    constants=[]
    no_return_jobs,_,_=decode(pe,[pe.function(0x1805D3C70)],out/'no-return-helper',GAME/'BepInEx/core/Iced.dll')
    helper_instructions=no_return_jobs[0]['instructions']
    if helper_instructions[-1]['flow']!='Interrupt' or any(i['flow'] not in ('Next','Call','Interrupt') for i in helper_instructions):
        raise ValueError('exception helper no-normal-return proof changed')
    begin,end,_=pe.function(0x1805D3C70);offset=pe.offset(begin,end-begin)
    no_return_helper={'va':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':offset,'bytesHex':pe.data[offset:offset+end-begin].hex(),'sha256':hashlib.sha256(pe.data[offset:offset+end-begin]).hexdigest(),'instructions':helper_instructions,'scope':'Straight-line helper has no RET and ends in INT3; it cannot return normally. Exception semantics inferred from managed exception allocations at call sites.'}
    stride_bindings=[]
    for owner in sorted({b['ownerEntryVA']for b in bodies if any(methods[m['methodDefinitionIndex']]['token']==0x06001A7B for m in b['mappings'])}):
        fragments=[b for b in bodies if b['ownerEntryVA']==owner]
        mapping=fragments[0]['mappings']
        concrete=[m for m in mapping if m.get('typeArguments') and m['typeArguments'][0].get('name')!='__Il2CppFullySharedGenericStructType']
        stores=[i for b in fragments for i in b['instructions'] if re.fullmatch(r'mov dword ptr \[rax\],[0-9A-Fa-f]+h?',i['text'])]
        if not concrete:
            stride_bindings.append({'ownerEntryVA':owner,'kind':'fully-shared dynamic UnsafeUtility.SizeOf<T> generic-context slot23','mappings':mapping})
            continue
        if len(stores)!=1:raise ValueError('concrete generic stride initializer has no unique constant store')
        value_text=stores[0]['text'].split(',')[1]
        value=int(value_text[:-1],16) if value_text.endswith('h') else int(value_text)
        arguments=[]
        for m in concrete:
            t=m['typeArguments'][0];ti=t['typeDefinitionIndex']
            pointer=pe.q(c.reg_fields['typeDefinitionsSizes']['offset']+ti*8);offset=pe.offset(pointer,16)
            instance_size,native_size,static_size,thread_size=struct.unpack_from('<IiII',pe.data,offset)
            if instance_size-16!=value:raise ValueError('concrete generic sizeof constant differs from original boxed-value data size')
            arguments.append({'typeContract':t,'sizesFileOffset':offset,'rawBytes':pe.data[offset:offset+16].hex(),
                'boxedInstanceSize':instance_size,'valueDataSize':instance_size-16,'nativeSize':native_size})
        stride_bindings.append({'ownerEntryVA':owner,'kind':'concrete constant checked against original typeDefinitionsSizes',
            'storeVA':f"0x{stores[0]['address']:X}",'stride':value,'arguments':arguments})
    # Retain every unregistered low-RVA direct-call specialization reached by
    # this slice, including array element access/assignment and generic ctor/
    # Resize/Dispose wrappers. These are not promoted as original methods.
    registered = {int(r['va'],16) for r in call_bindings+generic_helpers}
    wrapper_targets = sorted({i['nearTarget'] for b in bodies for i in b['instructions']
        if i['flow']=='Call' and pe.base < i['nearTarget'] < pe.base+0x500000 and i['nearTarget'] not in registered})
    support_ranges = {}
    def add_support(address):
        region=pe.function(address)
        if not region:
            offset=pe.offset(address,4096);padding=pe.data[offset:offset+4096].find(b'\xcc\xcc')
            if padding<0:raise ValueError('unregistered support body lacks bound')
            region=(address,address+padding,0)
        if region[0] not in support_ranges:support_ranges[region[0]]=region;return True
        return False
    for target in wrapper_targets:add_support(target)
    for _ in range(32):
        jobs,_,support_helper=decode(pe,list(support_ranges.values()),out/'support',GAME/'BepInEx/core/Iced.dll')
        code={i['address']:i for b in jobs for i in b['instructions']}
        missing=set();support_seen={}
        for target in wrapper_targets:
            pending=[target];seen=set()
            while pending:
                address=pending.pop()
                if address in seen:continue
                instruction=code.get(address)
                if instruction is None:missing.add(address);continue
                seen.add(address);flow=instruction['flow']
                if flow in ('ConditionalBranch','UnconditionalBranch'):pending.append(instruction['nearTarget'])
                if flow not in ('Return','IndirectBranch','UnconditionalBranch','Interrupt','Exception') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):pending.append(address+instruction['length'])
            support_seen[target]=seen
        if not missing:break
        if not any([add_support(address) for address in missing]):raise ValueError('support graph is not instruction aligned')
    else:raise ValueError('support graph did not close')
    support_bodies=[]
    for owner,seen in support_seen.items():
        runs=[]
        for address in sorted(seen):
            if not runs or address!=runs[-1][-1]+code[runs[-1][-1]]['length']:runs.append([])
            runs[-1].append(address)
        for addresses in runs:
            begin=addresses[0];end=addresses[-1]+code[addresses[-1]]['length'];offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
            support_bodies.append({'ownerEntryVA':f'0x{owner:X}','va':f'0x{begin:X}','endExclusive':f'0x{end:X}',
                'fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
                'instructions':[code[a] for a in addresses],
                'callerEntries':sorted({b['ownerEntryVA'] for b in bodies if any(i.get('nearTarget')==owner and i['flow']=='Call' for i in b['instructions'])}),
                'scope':'Unregistered specialized helper; interpreted by retained complete code and original caller RGCTX. No independent method promotion.'})
    validate_fragments(support_bodies)
    support_path=out/'support-bodies.json';support_path.write_text(json.dumps(support_bodies,indent=2)+'\n',encoding='utf-8')
    external_api=[];external_ranges=[]
    for ti,t in enumerate(c.tables['typeDefinitions']):
        if t['namespace']!='UnityEngine' or t['name']!='GraphicsBuffer':continue
        im=c.meta['images'][t['imageIndex']];mod=c.modules[im['name']]
        po=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)
        for mi in range(t['methodStart'],t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            if m['name'] not in {'.ctor','Dispose','InternalInitialization','SetData','InternalSetData','InitBuffer','DestroyBuffer'}:continue
            slot=(m['token']&0xffffff)-1;va=pe.q(po+slot*8)
            if not va:continue
            external_api.append({'methodIndex':mi,'method':m['name'],'nativeVA':f'0x{va:X}','pointerFileOffset':po+slot*8,
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])}for p in method_parameters(c.tables['parameters'],m)]})
            region=pe.function(va)
            if region and region[0]==va:external_ranges.append(region)
    api_jobs,_,api_helper=decode(pe,sorted(set(external_ranges)),out/'graphics-buffer-api',GAME/'BepInEx/core/Iced.dll')
    api_bodies=[]
    for job in api_jobs:
        begin=job['address'];_,end,_=pe.function(begin);offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        api_bodies.append({'va':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':offset,
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions']})
    opaque_keys=[]
    for body in api_bodies:
        methods_for_body=[m for m in external_api if m['nativeVA']==body['va']]
        for i in body['instructions']:
            address=i.get('memoryAddress')
            if i['mnemonic']!='Lea' or not address:continue
            try:
                offset=pe.offset(address,128);end=pe.data.index(0,offset,offset+128);raw=pe.data[offset:end]
                key=raw.decode('ascii')
            except (ValueError,UnicodeDecodeError):continue
            if len(key)<20 or not re.fullmatch('[A-Za-z0-9_:.]+',key):continue
            opaque_keys.append({'nativeKeyVA':f'0x{address:X}','fileOffset':offset,'bytesHex':raw.hex(),'opaqueKey':key,
                'wrapperVA':body['va'],'metadataMethods':sorted({m['method'] for m in methods_for_body}),
                'scope':'The key is observed in the original metadata-bound GraphicsBuffer API wrapper; no decoded or guessed engine function name is assigned.'})
    report={'schemaVersion':1,'scope':'Selected RenderStack core graphics-list declarations and generic-native registration; no original code execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),
            identity(header.parent/'il2cpp-class-internals.h'),identity(header.parent/'il2cpp-metadata.h'),identity(helper),
            identity(GAME/'BepInEx/core/Iced.dll'),identity(support_helper),identity(api_helper)]+[identity(ROOT/'tools'/name) for name in [
                'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']],
        'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,'parameterDefaults':parameter_defaults,'strideInitializationBindings':stride_bindings,'externalEnumConstants':external_enums,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),
        'retainedSupportAnalysis':identity(support_path),'unregisteredCallWrappers':[f'0x{x:X}'for x in wrapper_targets],
        'graphicsBufferApiDeclarations':external_api,'graphicsBufferApiBodies':api_bodies,'opaqueEngineKeys':opaque_keys,
        'noNormalReturnHelper':no_return_helper,'metadataUsageSlots':list(usages.values()),'genericContexts':generic_contexts,'selectedDataConstants':constants,
        'fragmentValidation':'Every direct branch target and normally returning fallthrough resolves in each registered entry reachable graph. Tail bodies are retained per entry, including shared fragments.',
        'tailCallTargets':sorted({f"0x{i['nearTarget']:X}" for b in bodies for i in b['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in {n['address'] for fragment in bodies if fragment['ownerEntryVA']==b['ownerEntryVA'] for n in fragment['instructions']}}),
        'status':'static native inventory decoded; behavioral source validation is separate in renderstack-graphics-list-recovery.json',
        'summary':{'types':len(declarations),'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies)}}
    (ROOT/'evidence/renderstack-graphics-list-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(report['summary']))
    return report


if __name__=='__main__':collect()
