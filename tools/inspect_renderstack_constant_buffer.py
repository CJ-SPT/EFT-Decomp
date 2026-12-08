"""Inspect original generic RenderStack constant buffers without execution."""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts, constant_value
from inspect_renderstack_constant_buffer_eh import collect_cleanup_dependencies
from inspect_renderstack_constant_buffer_dependencies import collect_icall_wrappers, inspect_sdk_hashset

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
        if t['token'] != 0x020003D6:continue
        fields=[]
        for fi in range(max(t['fieldStart'],0),t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex'])})
        defaults={row['parameterIndex']:row for row in c.tables['parameterDefaultValues']}
        section=c.meta['sections']['fieldAndParameterDefaultValueData'];pool=c.metadata[section['offset']:section['offset']+section['size']]
        tm=[]
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            if not 0x060019EB <= m['token'] <= 0x060019FD:raise ValueError('unexpected ConstantBuffer method')
            item={'methodIndex':mi,**m,'tokenHex':f"0x{m['token']:08X}",
                'returnTypeContract':c.describe_type(m['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],m)]}
            for local,p in enumerate(item['parameters']):
                index=m['parameterStart']+local;p['parameterIndex']=index
                if index in defaults:
                    row=defaults[index]
                    if row['dataIndex']==-1:p['default']={**row,'value':None,'encoding':'kDefaultValueIndexNull'}
                    else:
                        value,end=constant_value(pool,row['dataIndex'],c.types[row['typeIndex']]['kind'])
                        p['default']={**row,'value':value,'rawBytes':pool[row['dataIndex']:end].hex(),'metadataFileOffset':section['offset']+row['dataIndex']}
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
    out=ROOT/'out/renderstack-constant-buffer/native'
    out.mkdir(parents=True,exist_ok=True)
    external_module_entries=set()
    for im in c.meta['images']:
        mod=c.modules.get(im['name'])
        if not mod or not mod['methodPointerCount']:continue
        off=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)
        external_module_entries.update(pe.q(off+i*8) for i in range(mod['methodPointerCount']))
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
                    if target not in groups and target not in external_module_entries:pending.append(target)
                    elif target==seed:pending.append(target)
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
    external_tails=[]
    for body in bodies:
        local={i['address'] for b in bodies if b['ownerEntryVA']==body['ownerEntryVA'] for i in b['instructions']}
        external_tails += [{'ownerEntryVA':body['ownerEntryVA'], 'siteVA':f"0x{i['address']:X}",'targetVA':f"0x{i['nearTarget']:X}"} for i in body['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in local]
    retained=out/'bodies.json'
    retained.write_text(json.dumps(bodies,indent=2)+'\n',encoding='utf-8')
    # The compiler emits unregistered specialized call wrappers at low RVAs.
    # Retain their exact native bodies alongside the metadata-bound entries.
    def prune_leaf(job):
        va=job['address'];f=pe.function(va)
        by_address={i['address']:i for i in job['instructions']};pending=[va];seen=set()
        while pending:
            address=pending.pop()
            if address in seen:continue
            if address not in by_address:raise ValueError('wrapper leaves bounded instruction range')
            seen.add(address);instruction=by_address[address];flow=instruction['flow']
            if flow=='ConditionalBranch':pending.append(instruction['nearTarget'])
            elif flow=='UnconditionalBranch' and instruction['nearTarget'] in by_address:pending.append(instruction['nearTarget'])
            if flow not in ('Return','IndirectBranch','UnconditionalBranch','Interrupt','Exception') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):pending.append(address+instruction['length'])
        job['instructions']=[i for i in job['instructions'] if i['address'] in seen]
    wrapper_targets={i['nearTarget'] for b in bodies for i in b['instructions']
        if i['flow'] in ('Call','UnconditionalBranch') and
        (0x180120000 <= i['nearTarget'] < 0x180124000 or 0x180380000 <= i['nearTarget'] < 0x1803C0000)}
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
    known_tail_targets=set(groups)|wrapper_targets|external_module_entries
    exception_contracts=[]
    for entry,rows in groups.items():
        if not any(row['method']=='Clear' for row in rows):continue
        dependencies,contract=collect_cleanup_dependencies(pe,entry,out/'eh'/f'{entry:X}',GAME/'BepInEx/core/Iced.dll')
        dependency_bodies.extend(b for b in dependencies if int(b['va'],16)!=entry)
        exception_contracts.append(contract)
    dependency_bodies=list({b['va']:b for b in dependency_bodies}.values())
    primitive_addresses=[0x18000FEF0,0x1805D3C70,0x1831D6220,0x182DFF0E0]
    primitive_ranges=[pe.function(va)for va in primitive_addresses]
    if any(not f or f[0]!=va for f,va in zip(primitive_ranges,primitive_addresses)):
        raise ValueError('Original Clear/throw helper range differs')
    primitive_jobs,_,_=decode(pe,primitive_ranges,out/'runtime-primitives',GAME/'BepInEx/core/Iced.dll')
    for job,function in zip(primitive_jobs,primitive_ranges):
        va,end,_=function;offset=pe.offset(va,end-va);raw=pe.data[offset:offset+end-va]
        if va==0x1805D3C70 and (job['instructions'][-1]['flow']!='Interrupt' or any(i['flow'] not in ('Next','Call','Interrupt') for i in job['instructions'])):
            raise ValueError('No-normal-return throw helper proof changed')
        dependency_bodies.append({'va':f'0x{va:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'scope':('Original Mono HashSet Clear/Remove/enumerator dependency; version mutation/check remains explicit in retained instructions.' if va!=0x1805D3C70 else 'Straight-line exception helper ends in INT3 with no RET; cannot return normally. Reachability prunes its post-call bytes.')})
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
        raise ValueError('external tail lacks selected/wrapper/module binding: '+str([t for t in external_tails if int(t['targetVA'],16) not in known_tail_targets]))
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
    icalls=collect_icall_wrappers(pe,c,bodies+dependency_bodies,out/'unity-icall-wrappers',GAME/'BepInEx/core/Iced.dll')
    sdk_hashset=inspect_sdk_hashset(out/'sdk-hashset',GAME/'SPT_Runtime/Mono.Cecil.dll')
    constants=[]
    for ti,t in enumerate(c.tables['typeDefinitions']):
        if t['name'] not in {'Target','UsageFlags'} or t['declaringTypeIndex']<0:continue
        owner=c.describe_type(t['declaringTypeIndex'])
        if owner.get('namespace')!='UnityEngine' or owner.get('name')!='GraphicsBuffer':continue
        defaults={r['fieldIndex']:r for r in c.tables['fieldDefaultValues']}
        section=c.meta['sections']['fieldAndParameterDefaultValueData'];pool=c.metadata[section['offset']:section['offset']+section['size']]
        for fi in range(t['fieldStart'],t['fieldStart']+t['field_count']):
            field=c.tables['fields'][fi]
            if field['name'] not in {'None','LockBufferForWrite','Constant'}:continue
            row=defaults[fi];value,end=constant_value(pool,row['dataIndex'],c.types[row['typeIndex']]['kind'])
            constants.append({'type':'UnityEngine.GraphicsBuffer/'+t['name'],'field':field['name'],'value':value,
                'fieldIndex':fi,'fieldToken':f"0x{field['token']:08X}",'metadataFileOffset':section['offset']+row['dataIndex'],
                'bytesHex':pool[row['dataIndex']:end].hex()})
    if {(x['type'],x['field'],x['value'])for x in constants}!={
        ('UnityEngine.GraphicsBuffer/UsageFlags','None',0),('UnityEngine.GraphicsBuffer/UsageFlags','LockBufferForWrite',1),
        ('UnityEngine.GraphicsBuffer/Target','Constant',512)}:raise ValueError('Selected Unity enum constants differ')
    strides=[]
    for row in mappings:
        if row['methodDefinitionIndex']!=124464:continue
        argument=row['typeArguments'][0];ti=argument['typeDefinitionIndex']
        pointer=pe.q(c.reg_fields['typeDefinitionsSizes']['offset']+ti*8);offset=pe.offset(pointer,16)
        instance,native,static,thread=struct.unpack_from('<IiII',pe.data,offset)
        constructor_instructions=[i for b in bodies if b['ownerEntryVA']==row['nativeVA'] for i in b['instructions']]
        if argument['name']!='__Il2CppFullySharedGenericStructType':
            expected=instance-16
            matches=[i for i in constructor_instructions if re.fullmatch(r'mov dword ptr \[(?:rdi|rsi)\+34h\],([0-9A-F]+h|[0-9]+)',i['text'])]
            if len(matches)!=1:raise ValueError('Concrete stride store binding differs')
            value=matches[0]['text'].split(',')[-1]
            actual=int(value[:-1],16) if value.endswith('h') else int(value)
            if actual!=expected:raise ValueError('Concrete ctor folded stride differs from original type size')
        strides.append({'classInstIndex':row['classInstIndex'],'entryVA':row['nativeVA'],'typeArgument':argument,
            'instanceSize':instance,'nativeSize':native,'unboxedSize':instance-16,
            'sizeRecordFileOffset':offset,'sizeRecordBytesHex':pe.data[offset:offset+16].hex(),
            'sizeRecordSha256':hashlib.sha256(pe.data[offset:offset+16]).hexdigest(),
            'scope':('Universal generic-sharing metadata placeholder size only; actual stride is resolved through UnsafeUtility.SizeOf<T> RGCTX slot6.' if argument['name']=='__Il2CppFullySharedGenericStructType' else 'Original registered concrete value-type size; generic ctor stores corresponding folded UnsafeUtility.SizeOf<T> value.')})
    report={'schemaVersion':1,'scope':'Complete ConstantBuffer generic declarations and registered native variants; no original code execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),
            identity(header.parent/'il2cpp-class-internals.h'),identity(header.parent/'il2cpp-metadata.h'),identity(helper),
            identity(GAME/'BepInEx/core/Iced.dll')]+[identity(ROOT/'tools'/name) for name in [
                'inspect_renderstack_constant_buffer_dependencies.py','inspect_renderstack_bindings.py','inspect_renderstack_constant_buffer_eh.py','inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']],
        'sdkHashSetComparison':sdk_hashset,'registeredConcreteStrides':strides,'internalCallBindings':icalls,'exceptionContracts':exception_contracts,'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),
        'externalTailTransfers':external_tails,'externalTailValidation':'Every external tail targets another retained selected entry or specialized direct-call wrapper.','metadataUsageSlots':list(usages.values()),'genericContexts':generic_contexts,'selectedDataConstants':constants,'dependencyNativeBodies':dependency_bodies,
        'fragmentValidation':'All conditional targets and fallthrough instructions resolve within each original entry owner; external unconditional terminal transfers are retained as tail-call candidates.',
        'tailCallTargets':sorted({f"0x{i['nearTarget']:X}" for b in bodies for i in b['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in {n['address'] for fragment in bodies if fragment['ownerEntryVA']==b['ownerEntryVA'] for n in fragment['instructions']}}),
        'status':'static native inventory decoded; behavioral source validation is separate in renderstack-constant-buffer-recovery.json',
        'summary':{'types':len(declarations),'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies),'specializedCallWrappers':len(wrapper_ranges),'dependencyBodies':len(dependency_bodies)}}
    (ROOT/'evidence/renderstack-constant-buffer-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(report['summary']))
    return report


if __name__=='__main__':collect()
