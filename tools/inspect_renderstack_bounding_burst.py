"""Inspect RenderStack bounding-search Burst dispatch and its retained control-flow context, offline only."""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts, constant_value
from inspect_renderstack_constant_buffer_dependencies import collect_icall_wrappers
from inspect_renderstack_camera_resources_dependencies import close_icall_wrapper_regions
from inspect_renderstack_camera_renderer_eh import collect_cleanup_dependencies

ROOT=Path(__file__).resolve().parent.parent
GAME=ROOT.parent.parent


def validate_fragments(bodies, external_entries=()):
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
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] not in instructions and not (flow=='UnconditionalBranch' and instruction['nearTarget'] in external_entries):
                raise ValueError(f'unresolved local native branch at {instruction["address"]:X}')
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):
                following = instruction['address'] + instruction['length']
                if following not in instructions:
                    raise ValueError(f'unresolved native fallthrough at {instruction["address"]:X}')


def bind_icall_caches(bodies,icalls):
    """Require identical lazy resolver/cache identity in caller and wrapper."""
    keys={int(k['va'],16):k for k in icalls['keys']}
    def lookups(regions,owned):
        groups={}
        for region in regions:
            owner=region['ownerEntryVA'] if owned else region['va']
            group=groups.setdefault(owner,{})
            for i in region['instructions']:group[i['address']]=i
        found={}
        for owner,code in groups.items():
            instructions=[code[a]for a in sorted(code)]
            for index,i in enumerate(instructions):
                if i.get('nearTarget')!=0x1805DD390:continue
                previous=instructions[index-1]
                if previous['mnemonic']!='Lea' or previous.get('op0Register')!='RCX' or previous.get('memoryAddress')not in keys:
                    raise ValueError('ICALL resolver lacks exact selected lookup key')
                cursor=i['address']+i['length']
                test=code.get(cursor)
                if not test or test['text']!='test rax,rax': raise ValueError('resolver nonnull check differs')
                branch=code.get(cursor+test['length'])
                if not branch or branch['mnemonic']!='Je': raise ValueError('resolver failure branch differs')
                cursor=branch['address']+branch['length']
                jumps=[]
                for _ in range(8):
                    store=code.get(cursor)
                    if store and store['flow']=='UnconditionalBranch':
                        jumps.append(store['address']);cursor=store['nearTarget'];continue
                    break
                if not store or store['mnemonic']!='Mov' or store.get('op0Kind')!='Memory' or store.get('op1Register')!='RAX' or 'memoryAddress' not in store:
                    raise ValueError('resolved function pointer is not published on its exact nonnull path')
                cache=store['memoryAddress']
                loads=[n for n in instructions[max(0,index-40):index]if n['mnemonic']=='Mov'and n.get('op0Register')=='RAX'and n.get('op1Kind')=='Memory'and n.get('memoryAddress')==cache]
                if not loads:raise ValueError('ICALL lazy cache load/store differs')
                load=loads[-1];cursor=load['address']+load['length']
                for _ in range(8):
                    test_cached=code.get(cursor)
                    if test_cached and test_cached['text']=='test rax,rax':break
                    if not test_cached or test_cached['flow']!='Next' or test_cached.get('op0Register')in{'RAX','EAX','AX','AL','AH'}:raise ValueError('cache pointer clobbered before null test')
                    cursor+=test_cached['length']
                jump_cached=code.get(test_cached['address']+test_cached['length']) if test_cached else None
                if not test_cached or test_cached['text']!='test rax,rax' or not jump_cached or jump_cached['mnemonic']!='Jne':raise ValueError('lazy cache nonzero branch differs '+str((owner,previous['text'],load['text'],test_cached,jump_cached)))
                def dispatch_from(address):
                    seen=set()
                    for _ in range(32):
                        if address in seen or address not in code:raise ValueError('ICALL dispatch path does not close')
                        seen.add(address);n=code[address]
                        if n['flow']in('IndirectCall','IndirectBranch')and n.get('op0Register')=='RAX':return n
                        if n['flow']=='UnconditionalBranch':address=n['nearTarget'];continue
                        if n['flow']not in('Next',)or (n.get('op0Register')in{'RAX','EAX','AX','AL','AH'}and n['mnemonic']not in{'Test','Cmp'}):raise ValueError('ICALL pointer is clobbered before dispatch')
                        address+=n['length']
                    raise ValueError('ICALL dispatch path exceeds bound')
                dispatch=dispatch_from(store['address']+store['length'])
                cached_dispatch=dispatch_from(jump_cached['nearTarget'])
                if dispatch['address']!=cached_dispatch['address']:raise ValueError('lazy cache and resolved paths dispatch differently')
                found.setdefault(previous['memoryAddress'],[]).append({'ownerEntryVA':owner,'lookupVA':f"0x{previous['address']:X}",
                    'resolverCallVA':f"0x{i['address']:X}",'cacheVA':f'0x{cache:X}','cacheLoadVA':f"0x{load['address']:X}",'cacheBypassBranchVA':f"0x{jump_cached['address']:X}",'cacheStorePathJumps':[f'0x{x:X}'for x in jumps],
                    'cacheStoreVA':f"0x{store['address']:X}",'dispatchVA':f"0x{dispatch['address']:X}"})
        if set(found)!=set(keys):raise ValueError('ICALL lookup inventory incomplete')
        return found
    callers=lookups(bodies,True);wrappers=lookups(icalls['nativeWrapperRegions'],False)
    records=[]
    for key in keys:
        caller_caches={r['cacheVA']for r in callers[key]};wrapper_caches={r['cacheVA']for r in wrappers[key]}
        if len(caller_caches)!=1 or caller_caches!=wrapper_caches:raise ValueError('caller/wrapper ICALL cache identity differs')
        owners={r['ownerEntryVA']for r in wrappers[key]}
        registered={r['registeredEntryVA']for r in keys[key]['registeredWrapperMatches']}
        if owners!=registered:raise ValueError('resolver wrapper owner lacks original metadata registration')
        records.append({'lookupStringVA':f'0x{key:X}','matchedCacheVA':next(iter(caller_caches)),
            'selectedCallerLookupSites':callers[key],'registeredWrapperLookupSites':wrappers[key],
            'scope':'Exact LEA RCX key then resolver call, same lazy RAX cache load/publication and indirect dispatch in each selected caller and original registered wrapper.'})
    return records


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
                    nativeVA=f"0x{va:X}", nativeRVA=f"0x{va-pe.base:X}", nativeFileOffset=pe.offset(va),
                    pointerFileOffset=pointers['fileOffset']+pointer_index*8,
                    methodSpecFileOffset=specs['offset']+spec*12,
                    methodSpecBytesHex=pe.data[specs['offset']+spec*12:specs['offset']+(spec+1)*12].hex(),
                    genericMappingFileOffset=mappings['offset']+i*16,
                    genericMappingBytesHex=pe.data[mappings['offset']+i*16:mappings['offset']+(i+1)*16].hex())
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
    def enrich(contract):
        if 'genericParameterIndex'in contract:
            parameter=c.tables['genericParameters'][contract['genericParameterIndex']];contract['name']=parameter['name'];contract['genericParameterNumber']=parameter['num']
        for key in ['element','definition','declaringType']:
            if key in contract:enrich(contract[key])
        for child in contract.get('arguments',[]):enrich(child)
        return contract
    def generics(index):
        if index<0:return []
        container=c.tables['genericContainers'][index];section=c.meta['sections']['genericParameterConstraints'];width=c.meta['serializedIndexWidths']['typeIndex'];rows=[]
        for pi in range(container['genericParameterStart'],container['genericParameterStart']+container['type_argc']):
            parameter=c.tables['genericParameters'][pi];constraints=[]
            for j in range(parameter['constraintsStart'],parameter['constraintsStart']+parameter['constraintsCount']):
                position=section['offset']+j*width;ti=int.from_bytes(c.metadata[position:position+width],'little');constraints.append(enrich(c.describe_type(ti)))
            rows.append({'genericParameterIndex':pi,**parameter,'constraints':constraints})
        return rows
    for ti in range(image['typeStart'],image['typeStart']+image['typeCount']):
        t=c.tables['typeDefinitions'][ti]
        if t['token'] not in set(range(0x020003D9,0x020003E2)):continue
        fields=[]
        for fi in range(max(t['fieldStart'],0),t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':enrich(c.describe_type(f['typeIndex']))})
        offsets=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8)
        for local,f in enumerate(fields):f['nativeOffset']=struct.unpack_from('<i',pe.data,pe.offset(offsets)+local*4)[0]
        defaults={row['fieldIndex']:row for row in c.tables['fieldDefaultValues']}
        section=c.meta['sections']['fieldAndParameterDefaultValueData'];data=c.metadata[section['offset']:section['offset']+section['size']]
        for f in fields:
            if f['fieldIndex'] in defaults:
                default=defaults[f['fieldIndex']];value,end=constant_value(data,default['dataIndex'],c.types[default['typeIndex']]['kind'])
                f['default']={**default,'value':value,'rawBytes':data[default['dataIndex']:end].hex(),'metadataFileOffset':section['offset']+default['dataIndex']}

        tm=[]
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            item={'methodIndex':mi,**m,'tokenHex':f"0x{m['token']:08X}",
                'returnTypeContract':enrich(c.describe_type(m['returnType'])),'genericParameters':generics(m['genericContainerIndex']),
                'genericContainer':c.tables['genericContainers'][m['genericContainerIndex']]if m['genericContainerIndex']>=0 else None,
                'parameters':[{**p,'typeContract':enrich(c.describe_type(p['typeIndex']))} for p in method_parameters(c.tables['parameters'],m)]}
            tm.append(item);methods[mi]=item
        properties=[]
        for pi in range(max(0,t['propertyStart']),t['propertyStart']+t['property_count']):
            prop=c.tables['properties'][pi]
            getter=c.tables['methods'][t['methodStart']+prop['get']] if prop['get']>=0 else None
            setter=c.tables['methods'][t['methodStart']+prop['set']] if prop['set']>=0 else None
            result_type=getter['returnType'] if getter else c.tables['parameters'][setter['parameterStart']+setter['parameterCount']-1]['typeIndex']
            properties.append({'propertyIndex':pi,**prop,'typeContract':enrich(c.describe_type(result_type)),
                'getterToken':getter['token'] if getter else None,'setterToken':setter['token'] if setter else None})
        events=[]
        for ei in range(max(0,t['eventStart']),t['eventStart']+t['event_count']):
            event=c.tables['events'][ei]
            events.append({'eventIndex':ei,**event,'typeContract':enrich(c.describe_type(event['typeIndex'])),
                'addToken':c.tables['methods'][t['methodStart']+event['add']]['token']if event['add']>=0 else None,
                'removeToken':c.tables['methods'][t['methodStart']+event['remove']]['token']if event['remove']>=0 else None})
        interface_section=c.meta['sections']['interfaces'];width=c.meta['serializedIndexWidths']['typeIndex']
        interface_types=[enrich(c.describe_type(int.from_bytes(c.metadata[interface_section['offset']+i*width:interface_section['offset']+(i+1)*width],'little')))
            for i in range(max(0,t['interfacesStart']),t['interfacesStart']+t['interfaces_count'])]
        pointer_offset=c.reg_fields['fieldOffsets']['offset']+ti*8
        offset_raw=pe.data[pe.offset(offsets):pe.offset(offsets)+len(fields)*4] if fields else b''
        offset_evidence={'va':f'0x{offsets:X}','fileOffset':pe.offset(offsets) if fields else 0,
            'bytesHex':offset_raw.hex(),'sha256':hashlib.sha256(offset_raw).hexdigest(),
            'registrationPointerFileOffset':pointer_offset,'registrationPointerBytesHex':pe.data[pointer_offset:pointer_offset+8].hex()}
        declarations.append({'typeDefinitionIndex':ti,**t,'fields':fields,'methods':tm,'properties':properties,'events':events,
            'parentContract':enrich(c.describe_type(t['parentIndex']))if t['parentIndex']>=0 else None,'interfaceContracts':interface_types,
            'genericParameters':generics(t['genericContainerIndex']),'genericContainer':c.tables['genericContainers'][t['genericContainerIndex']]if t['genericContainerIndex']>=0 else None,'fieldOffsetTableEvidence':offset_evidence})
        virtual=[];vsection=c.meta['sections']['vtableMethods']
        for slot in range(t['vtable_count']):
            position=vsection['offset']+(t['vtableStart']+slot)*4;encoded=struct.unpack_from('<I',c.metadata,position)[0]
            virtual.append({'slot':slot,'metadataFileOffset':position,'bytesHex':c.metadata[position:position+4].hex(),'encoded':encoded,
                'usageKind':(encoded>>29)&7,'usageIndex':(encoded&0x1fffffff)>>1})
        section=c.meta['sections']['interfaceOffsets'];interfaces=[]
        for ii in range(max(0,t['interfaceOffsetsStart']),t['interfaceOffsetsStart']+t['interface_offsets_count']):
            position=section['offset']+ii*section['serializedStride'];interfaces.append({**c.tables['interfaceOffsets'][ii],
                'metadataFileOffset':position,'bytesHex':c.metadata[position:position+section['serializedStride']].hex()})
        declarations[-1].update(virtualSlots=virtual,interfaceOffsets=interfaces)
    parameter_owners={pi:m for m in methods.values()for pi in range(m['parameterStart'],m['parameterStart']+m['parameterCount'])}
    default_section=c.meta['sections']['fieldAndParameterDefaultValueData']
    default_data=c.metadata[default_section['offset']:default_section['offset']+default_section['size']]
    parameter_defaults=[]
    for row in c.tables['parameterDefaultValues']:
        if row['parameterIndex'] not in parameter_owners:continue
        m=parameter_owners[row['parameterIndex']];p=c.tables['parameters'][row['parameterIndex']]
        if row['dataIndex']==-1:value=None;end=-1
        else:value,end=constant_value(default_data,row['dataIndex'],c.types[row['typeIndex']]['kind'])
        parameter_defaults.append({**row,'originalMethodToken':f"0x{m['token']:08X}",'parameter':p['name'],
            'originalParameterToken':f"0x{p['token']:08X}",'parameterType':c.describe_type(p['typeIndex']),
            'constantType':c.describe_type(row['typeIndex']),'value':value,
            'metadataFileOffset':default_section['offset']+row['dataIndex']if row['dataIndex']>=0 else None,'rawBytes':default_data[row['dataIndex']:end].hex()if row['dataIndex']>=0 else ''})
    mappings,_=collect_registrations(pe,c,reg,set(methods))
    groups={}
    for m in mappings:
        groups.setdefault(int(m['nativeVA'],16),[]).append(m)
    # Bind every concrete selected declaration through its original module slot.
    module=c.modules['RenderStack.dll']
    for mi,m in methods.items():
        slot=m['token']&0xffffff
        off=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+(slot-1)*8
        va=pe.q(off)
        if va:
            groups.setdefault(va,[]).append({'methodDefinitionIndex':mi,'method':m['name'],'nativeVA':f'0x{va:X}',
                'nativeRVA':f'0x{va-pe.base:X}','source':'module method pointer','pointerFileOffset':off})
    external_entries=set()
    for mod in c.modules.values():
        if not mod['methodPointerCount']:continue
        po=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)
        external_entries.update(pe.q(po+i*8)for i in range(mod['methodPointerCount']))
    generic_pointer_field=reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    external_entries.update(pe.q(generic_pointer_field['fileOffset']+i*8)for i in range(generic_pointer_field['count']))
    # IL2CPP-generated klass cctor-status fallback is an external runtime boundary.
    external_entries.add(0x1805E48E0)
    external_entries-=set(groups);external_entries.discard(0)
    out=ROOT/'out/renderstack-bounding-burst/native'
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
                    if target not in external_entries:pending.append(target)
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
    validate_fragments(bodies,external_entries)
    retained=out/'bodies.json'
    retained.write_text(json.dumps(bodies,indent=2)+'\n',encoding='utf-8',newline='\n')
    main_decoding_helper=helper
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
                        'type':t['namespace']+'.'+t['name'],'method':m['name'],'methodIndex':mi,'pointerFileOffset':pointer_offset+slot*8,
                        'parameters':[{**p,'typeContract':enrich(c.describe_type(p['typeIndex']))} for p in method_parameters(c.tables['parameters'],m)]})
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
            'methodSpecIndex':spec,'classArguments':arguments(ci),'methodArguments':arguments(mii),
            'genericMethodPointerIndex':pi,'pointerFileOffset':pointers['fileOffset']+pi*8,
            'methodSpecFileOffset':specs_field['offset']+spec*12,'methodSpecBytesHex':pe.data[specs_field['offset']+spec*12:specs_field['offset']+(spec+1)*12].hex(),
            'genericMappingFileOffset':map_field['offset']+i*16,'genericMappingBytesHex':pe.data[map_field['offset']+i*16:map_field['offset']+(i+1)*16].hex()})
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
    binding_path.write_text(json.dumps({'direct':call_bindings,'generic':generic_helpers,'usages':list(usages.values())},indent=2)+'\n',encoding='utf-8',newline='\n')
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
            entry={'slot':slot,'kind':kind,'index':index,'definitionFileOffset':definition_offset+(start+slot)*16,
                'definitionBytesHex':pe.data[definition_offset+(start+slot)*16:definition_offset+(start+slot+1)*16].hex(),
                'indexFileOffset':pe.offset(data_va,4),'indexBytesHex':pe.data[pe.offset(data_va,4):pe.offset(data_va,4)+4].hex()}
            if kind in (1,2,4):entry['type']=c.describe_type(index)
            elif kind==3:
                mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+index*12)
                entry['method']=describe_method(mi);entry['classArguments']=arguments(ci);entry['methodArguments']=arguments(mii)
            entries.append(entry)
        generic_contexts.append({'originalToken':f'0x{token:08X}','rangeFileOffset':range_offset+ri*12,
            'rangeBytesHex':pe.data[range_offset+ri*12:range_offset+(ri+1)*12].hex(),'entries':entries})
    constants=[]
    seen_data=set()
    for body in bodies:
        for instruction in body['instructions']:
            address=instruction.get('memoryAddress')
            if not address or address in seen_data or instruction['mnemonic'] not in {'Movss','Mulss','Divss','Addss','Subss','Minss','Maxss','Comiss','Ucomiss'}: continue
            offset=pe.offset(address,4);raw=pe.data[offset:offset+4]
            seen_data.add(address)
            constants.append({'label':'Original RIP-relative scalar read; literal/global role reviewed per caller','va':f'0x{address:X}','fileOffset':offset,
                'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'float32Values':list(struct.unpack('<f',raw)),
                'referenceVA':f"0x{instruction['address']:X}",'ownerEntryVA':body['ownerEntryVA'],'instruction':instruction['text']})
    enum_literals=[]
    defaults={row['fieldIndex']:row for row in c.tables['fieldDefaultValues']}
    for t in c.tables['typeDefinitions']:
        if(t['namespace'],t['name'])not in {('Unity.Collections','Allocator'),('Unity.Burst','FloatMode'),('Unity.Burst','FloatPrecision'),('Unity.Burst','OptimizeFor')}:continue
        values=[]
        for fi in range(t['fieldStart'],t['fieldStart']+t['field_count']):
            if fi not in defaults:continue
            f=c.tables['fields'][fi];row=defaults[fi];value,end=constant_value(default_data,row['dataIndex'],c.types[row['typeIndex']]['kind'])
            values.append({'name':f['name'],'fieldIndex':fi,'token':f"0x{f['token']:08X}",'value':value,
                'metadataFileOffset':default_section['offset']+row['dataIndex']if row['dataIndex']>=0 else None,'rawBytes':default_data[row['dataIndex']:end].hex()if row['dataIndex']>=0 else ''})
        enum_literals.append({'name':t['namespace']+'.'+t['name'],'typeDefinitionIndex':c.tables['typeDefinitions'].index(t),'values':values})

    no_return_jobs,_,no_return_decoder=decode(pe,[pe.function(0x1805D3C70)],out/'no-return-helper',GAME/'BepInEx/core/Iced.dll')
    helper_instructions=no_return_jobs[0]['instructions']
    if helper_instructions[-1]['flow']!='Interrupt' or any(i['flow'] not in ('Next','Call','Interrupt') for i in helper_instructions):
        raise ValueError('exception helper no-normal-return proof changed')
    begin,end,_=pe.function(0x1805D3C70);offset=pe.offset(begin,end-begin)
    no_return_helper={'va':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':offset,'bytesHex':pe.data[offset:offset+end-begin].hex(),'sha256':hashlib.sha256(pe.data[offset:offset+end-begin]).hexdigest(),'instructions':helper_instructions,'scope':'Straight-line helper has no RET and ends in INT3; it cannot return normally. Exception semantics inferred from managed exception allocations at call sites.'}
    # Retain unregistered interface-dispatch helper bodies reached by this slice.
    # The specialized IUpscaler getter helper is included explicitly; none of
    # these compiler/runtime helpers is promoted as an original declaration.
    registered = {int(r['va'],16) for r in call_bindings+generic_helpers}
    wrapper_targets = sorted({i['nearTarget'] for b in bodies for i in b['instructions']
        if i['flow']=='Call' and (pe.base < i['nearTarget'] < pe.base+0x500000 or i['nearTarget']==0x180548900) and i['nearTarget'] not in registered})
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
                'scope':'Unregistered interface-dispatch helper; interpreted by retained complete code, original caller interface/type metadata and dispatch slot. No independent method promotion.'})
    validate_fragments(support_bodies)
    support_path=out/'support-bodies.json';support_path.write_text(json.dumps(support_bodies,indent=2)+'\n',encoding='utf-8',newline='\n')
    icalls=collect_icall_wrappers(pe,c,bodies,out/'engine-wrappers',GAME/'BepInEx/core/Iced.dll')
    close_icall_wrapper_regions(pe,icalls,out/'closed-engine-wrappers',GAME/'BepInEx/core/Iced.dll')
    expected_icalls={0x185C75C98:('Unity.Jobs.LowLevel.Unsafe.JobsUtility','Schedule_Injected'),
        0x185C75CE0:('Unity.Jobs.LowLevel.Unsafe.JobsUtility','ScheduleParallelFor_Injected')}
    if {int(k['va'],16)for k in icalls['keys']}!=set(expected_icalls):raise ValueError('Exact scheduling ICALL inventory differs')
    for key in icalls['keys']:
        expected=expected_icalls[int(key['va'],16)]
        candidates={(w['registeredEntryVA'],m['methodIndex']):(w,m)for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if len(candidates)!=1:raise ValueError('Canonical original injected schedule API is absent/ambiguous')
        w,m=next(iter(candidates.values()));key['canonicalOriginalApi']=m;key['canonicalWrapperEntryVA']=w['registeredEntryVA']
    icall_caches=bind_icall_caches(bodies,icalls)
    containers=[]
    for begin,(va,end,unwind)in ranges.items():
        record={'va':f'0x{va:X}','endExclusive':f'0x{end:X}','unwindVA':f'0x{unwind:X}'}
        if unwind:
            off=pe.offset(unwind,4);version_flags,prolog,count,frame=pe.data[off:off+4];flags=version_flags>>3
            tail=4+((count+1)&~1)*2;size=tail+(12 if flags&4 else 4 if flags&3 else 0)
            record.update(unwindFlags=flags,unwindFileOffset=off,unwindBytesHex=pe.data[off:off+size].hex())
            if flags&3:record['languageSpecificHandlerDataDecoded']=False
        containers.append(record)
    exception_contracts=[];exception_bodies=[]
    for container in containers:
        if container.get('unwindFlags',0)&3:
            entry=int(container['va'],16)
            retained_eh,contract=collect_cleanup_dependencies(pe,entry,out/('eh-'+f'{entry:X}'),GAME/'BepInEx/core/Iced.dll')
            exception_contracts.append(contract);exception_bodies.extend(retained_eh)
    eh_path=out/'exception-bodies.json';eh_path.write_text(json.dumps(exception_bodies,indent=2)+'\n',encoding='utf-8',newline='\n')
    runtime_function=pe.function(0x1805E48E0)
    jobs,_,runtime_helper=decode(pe,[runtime_function],out/'class-initialization-runtime-boundary',GAME/'BepInEx/core/Iced.dll')
    begin,end,unwind=runtime_function;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
    u=pe.offset(unwind,4);vf,_,codes,_=struct.unpack_from('<BBBB',pe.data,u);length=4+((codes+1)//2)*4+8
    runtime_boundary={'va':f'0x{begin:X}','fileOffset':offset,'endExclusive':f'0x{end:X}','bytesHex':raw.hex(),
        'sha256':hashlib.sha256(raw).hexdigest(),'instructions':jobs[0]['instructions'],
        'unwindFileOffset':u,'unwindBytesHex':pe.data[u:u+length].hex(),'unwindVersionFlags':vf,
        'decoderHelper':identity(runtime_helper),
        'scope':'External runtime target after emitted klass cctor-status tests; caller class identities remain in original metadata usages. Complete initial pdata/raw unwind retained, runtime EH/initialization behavior not reimplemented or counted.'}
    dependencies={'nativeRegions':[],'initialRegions':[],'decoderInputs':[],'layouts':[],'apis':[]}
    # The outlined fallback distance filter is not a registered original method.
    # CompileFunctionPointer/IsEnabled are original registered external APIs.
    for address,role,close in [(0x184A91990,'Outlined original four-lane bounding SSE fallback called by retained dispatcher context',True),
        (0x182A8D080,'Original registered shared BurstCompiler.CompileFunctionPointer external implementation',True),
        (0x1852A2840,'Original registered BurstCompiler.IsEnabled external implementation',True),
        (0x1806BBB50,'External CRT zero-fill: retain complete initial pdata including indirect jump-table paths; internals not CFG-closed or reimplemented',False)]:
        begin,end,unwind=pe.function(address);offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        region={'va':f'0x{begin:X}','ownerEntryVA':f'0x{address:X}','endExclusive':f'0x{end:X}','fileOffset':offset,
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'methods':[],'role':role,'unwindVA':f'0x{unwind:X}'}
        jobs,_,helper=decode(pe,[(begin,end,unwind)],out/('dependency-'+f'{address:X}'),GAME/'BepInEx/core/Iced.dll');region['instructions']=jobs[0]['instructions']
        if unwind:
            u=pe.offset(unwind,4);vf,_,codes,_=struct.unpack_from('<BBBB',pe.data,u);flags=vf>>3
            size=4+((codes+1)//2)*4+(12 if flags&4 else 4 if flags&3 else 0)
            region.update(unwindFileOffset=u,unwindBytesHex=pe.data[u:u+size].hex(),unwindFlags=flags)
        dependencies['initialRegions'].append(region);dependencies['decoderInputs'].append(identity(helper))
        if close:
            package={'nativeWrapperRegions':[region]};close_icall_wrapper_regions(pe,package,out/('closed-dependency-'+f'{address:X}'),GAME/'BepInEx/core/Iced.dll')
            for row in package['nativeWrapperRegions']:row['role']=role
            dependencies['nativeRegions']+=package['nativeWrapperRegions'];dependencies['decoderInputs'].append(package['completeWrapperDecoder'])
    zeroing=next(r for r in dependencies['initialRegions']if r['va']=='0x1806BBB50');text={i['text']for i in zeroing['instructions']};tables=[]
    if 'lea r10,[180000000h]'not in text:raise ValueError('Zero-fill jump table base differs')
    for displacement,count,index_register in [(0x6A277A0,16,'r8'),(0x6A277E0,9,'r11'),(0x6A27804,9,'r11'),(0x6A27828,9,'r11')]:
        operand=f'mov {"r9d"if index_register=="r8"else "r11d"},[r10+{index_register}*4+{displacement:X}h]'
        if operand not in text:raise ValueError('Zero-fill jump-table operand differs')
        offset=pe.offset(pe.base+displacement,count*4);raw=pe.data[offset:offset+count*4];targets=[pe.base+v for v in struct.unpack('<'+'I'*count,raw)]
        if any(not int(zeroing['va'],16)<=v<int(zeroing['endExclusive'],16)for v in targets):raise ValueError('Zero-fill jump table target outside retained initial region')
        tables.append({'fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'targets':[f'0x{v:X}'for v in targets],'sourceOperand':operand,
            'scope':'Complete original dispatch table retained; external CRT indirect successor CFG and implementation equivalence unclaimed.'})
    dependencies['zeroFillJumpTables']=tables
    api_names={'Unity.Mathematics.float4':{'.ctor','op_Addition','op_Subtraction','op_Multiply','get_Item'},
        'Unity.Burst.Intrinsics.v256':{'.ctor'},'UnityEngine.Plane':{'get_normal','get_distance'},
        'Unity.Burst.BurstCompiler':{'get_IsEnabled','CompileFunctionPointer'},'Unity.Burst.FunctionPointer`1':{'get_Value'},
        'Unity.Mathematics.math':{'min','max'},'Unity.Collections.LowLevel.Unsafe.UnsafeUtility':{'MemCpyReplicate'},
        'Unity.Jobs.IJobExtensions':{'Schedule'},'Unity.Jobs.IJobParallelForExtensions':{'Schedule'}}
    layout_names={'Unity.Mathematics.float3','Unity.Mathematics.float4','Unity.Burst.Intrinsics.v256','UnityEngine.Plane','UnityEngine.Vector3','Unity.Jobs.JobHandle','Unity.Burst.FunctionPointer`1'}
    for ti,t in enumerate(c.tables['typeDefinitions']):
        owner=t['namespace']+'.'+t['name']
        if ti in {d['typeDefinitionIndex']for d in declarations}or owner in layout_names:
            size_pointer=pe.q(c.reg_fields['typeDefinitionsSizes']['offset']+ti*8);offset=pe.offset(size_pointer,16);raw=pe.data[offset:offset+16]
            field_pointer=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8);fs=[]
            for local,fi in enumerate(range(max(0,t['fieldStart']),t['fieldStart']+t['field_count'])):
                f=c.tables['fields'][fi];fs.append({'fieldIndex':fi,**f,'typeContract':enrich(c.describe_type(f['typeIndex'])),
                    'nativeOffset':struct.unpack_from('<i',pe.data,pe.offset(field_pointer)+local*4)[0]})
            field_offset=pe.offset(field_pointer)if fs else 0;field_raw=pe.data[field_offset:field_offset+len(fs)*4]
            dependencies['layouts'].append({'typeDefinitionIndex':ti,'name':owner,'instanceSize':struct.unpack_from('<I',raw)[0],'fields':fs,
                'fieldOffsetTable':{'fileOffset':field_offset,'bytesHex':field_raw.hex(),'sha256':hashlib.sha256(field_raw).hexdigest()},
                'sizeRecord':{'fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()},
                'registrationPointerFileOffset':c.reg_fields['typeDefinitionsSizes']['offset']+ti*8,
                'registrationPointerBytesHex':pe.data[c.reg_fields['typeDefinitionsSizes']['offset']+ti*8:c.reg_fields['typeDefinitionsSizes']['offset']+(ti+1)*8].hex()})
        if owner not in api_names:continue
        for mi in range(t['methodStart'],t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            if m['name']not in api_names[owner]:continue
            dependencies['apis'].append({'methodIndex':mi,**m,'image':c.meta['images'][t['imageIndex']]['name'],'declaringTypeName':owner,'declaringTypeDefinitionIndex':ti,'declaringTypeFlags':t['flags'],'declaringTypeGenericParameters':generics(t['genericContainerIndex']),'returnTypeContract':enrich(c.describe_type(m['returnType'])),
                'parameters':[{**p,'typeContract':enrich(c.describe_type(p['typeIndex']))}for p in method_parameters(c.tables['parameters'],m)],
                'genericParameters':generics(m['genericContainerIndex'])})
    report={'schemaVersion':1,'scope':'RenderStack bounding-search Burst dispatch and complete enclosing declarations with complete registered native CFGs, engine ICALL identities, defaults and unwind context; no execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),
            identity(header.parent/'il2cpp-class-internals.h'),identity(header.parent/'il2cpp-metadata.h'),identity(main_decoding_helper),identity(no_return_decoder),
            identity(GAME/'BepInEx/core/Iced.dll'),identity(support_helper),icalls['decoder']]+[identity(ROOT/'tools'/name) for name in [
                'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','inspect_renderstack_constant_buffer_dependencies.py']],
        'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,'parameterDefaults':parameter_defaults,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),
        'retainedSupportAnalysis':identity(support_path),'unregisteredCallWrappers':[f'0x{x:X}'for x in wrapper_targets],
        'classInitializationRuntimeBoundary':runtime_boundary,'dependencies':dependencies,
        'internalCallBindings':icalls,'internalCallCacheBindings':icall_caches,'nativeContainers':containers,'externalTailTransfers':[{'ownerEntryVA':b['ownerEntryVA'],'siteVA':f"0x{i['address']:X}",'targetVA':f"0x{i['nearTarget']:X}"}for b in bodies for i in b['instructions']if i['flow']=='UnconditionalBranch'and i['nearTarget']in external_entries],
        'noNormalReturnHelper':no_return_helper,'metadataUsageSlots':list(usages.values()),'genericContexts':generic_contexts,'selectedDataConstants':constants,'exceptionContracts':exception_contracts,'retainedExceptionAnalysis':identity(eh_path),'engineEnumLiterals':enum_literals,
        'fragmentValidation':'Every local branch and normal fallthrough resolves per registered entry. Bound external module-entry unconditional tails terminate at the external API boundary; registered target candidates are retained separately.',
        'tailCallTargets':sorted({f"0x{i['nearTarget']:X}" for b in bodies for i in b['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in {n['address'] for fragment in bodies if fragment['ownerEntryVA']==b['ownerEntryVA'] for n in fragment['instructions']}}),
        'status':'static native inventory decoded; behavioral source validation is separate in renderstack-bounding-burst-recovery.json',
        'summary':{'types':len(declarations),'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies)}}
    report['typedBurstBindings']=typed_burst_bindings(report,out/'typed-burst-getters')
    (ROOT/'evidence/renderstack-bounding-burst-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps(report['summary']))
    return report



def typed_burst_bindings(native,output=None):
    pe=StartupPE(Path(native['binary']['path']));registration=json.loads(Path(native['registration']['path']).read_text())
    fields=registration['metadataRegistrationCandidates'][0]['fields'];generic=registration['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    usages={u['va']:u for u in native['metadataUsageSlots']};records=[];bindings=[];getter_entries=set()
    def retain(position,size,role):
        raw=pe.data[position:position+size]
        if position<0 or len(raw)!=size:raise ValueError('Typed Burst range outside original PE')
        records.append({'fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'role':role});return raw
    def registered_type(index,definition):
        pointer=struct.unpack('<Q',retain(fields['types']['fileOffset']+index*8,8,'Original registered Il2CppType pointer'))[0]
        union,flags=struct.unpack_from('<QI',retain(pe.offset(pointer,16),16,'Original typed Il2CppType'))
        if union!=definition or flags>>16&255!=0x12:raise ValueError('Original native typed class/delegate definition differs')
        return pointer
    compiler=next(a for a in native['dependencies']['apis']if a['declaringTypeName']=='Unity.Burst.BurstCompiler'and a['name']=='CompileFunctionPointer')
    value=next(a for a in native['dependencies']['apis']if a['declaringTypeName']=='Unity.Burst.FunctionPointer`1'and a['name']=='get_Value')
    for target_token,delegate_token,dispatch_token,target_va,compiler_va,getter_va,type_va in [
        (0x06001A1C,0x020003DE,0x020003DF,'0x187323B20','0x187323B30','0x187323B18','0x187323B10'),
        (0x06001A1D,0x020003E0,0x020003E1,'0x187323B00','0x187323B08','0x187323AF8','0x187323AF0')]:
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==target_token)
        delegate=next(t for t in native['declarations']if t['token']==delegate_token);dispatcher=next(t for t in native['declarations']if t['token']==dispatch_token)
        target=usages[target_va];owner=usages[type_va]
        if target['kind']!=3 or target['index']!=method['methodIndex']or target['method']['methodIndex']!=method['methodIndex']:raise ValueError('Typed delegate does not target exact original entry')
        if owner['kind']!=1 or owner['type']['typeDefinitionIndex']!=dispatcher['typeDefinitionIndex']:raise ValueError('Exact pointer-cache static owner differs')
        registered_type(owner['index'],dispatcher['typeDefinitionIndex'])
        for role,slot,api,method_generic in [('compiler',compiler_va,compiler,True),('value',getter_va,value,False)]:
            spec=usages[slot]
            if spec['kind']!=6 or spec['method']['methodIndex']!=api['methodIndex']:raise ValueError('Original typed Burst MethodSpec owner differs')
            arguments=spec['methodArguments']if method_generic else spec['classArguments']
            if len(arguments)!=1 or arguments[0]['typeDefinitionIndex']!=delegate['typeDefinitionIndex']or(spec['classArguments']if method_generic else spec['methodArguments']):raise ValueError('Original typed Burst delegate argument differs')
            index=spec['index'];mi,ci,gi=struct.unpack('<iii',retain(fields['methodSpecs']['fileOffset']+index*12,12,'Typed '+role+' MethodSpec'))
            if mi!=api['methodIndex']or(ci!=-1 if method_generic else gi!=-1):raise ValueError('Raw typed Burst MethodSpec differs')
            inst=gi if method_generic else ci
            pointer=struct.unpack('<Q',retain(fields['genericInsts']['fileOffset']+inst*8,8,'Typed instantiation registration'))[0]
            count,argv=struct.unpack('<I4xQ',retain(pe.offset(pointer,16),16,'Typed Il2CppGenericInst'))
            if count!=1:raise ValueError('Typed Burst generic arity differs')
            arg=struct.unpack('<Q',retain(pe.offset(argv,8),8,'Typed delegate type argument pointer'))[0]
            if arg!=registered_type(arguments[0]['index'],delegate['typeDefinitionIndex']):raise ValueError('Typed Burst generic pointer differs')
            maps=[]
            for i in range(fields['genericMethodTable']['count']):
                off=fields['genericMethodTable']['fileOffset']+i*16
                si,pi,inv,adj=struct.unpack_from('<iiii',pe.data,off)
                if si!=index:continue
                retain(off,16,'Typed '+role+' generic mapping')
                if not 0<=pi<generic['count']:raise ValueError('Typed Burst generic code pointer index differs')
                va=struct.unpack('<Q',retain(generic['fileOffset']+pi*8,8,'Typed '+role+' registered code pointer'))[0]
                if method_generic and va!=0x182A8D080:raise ValueError('Typed compiler mapping does not bind shared original implementation')
                if not method_generic:getter_entries.add(va)
                maps.append({'methodSpecIndex':index,'genericMappingIndex':i,'genericMethodPointerIndex':pi,'nativeVA':f'0x{va:X}'})
            bindings.append({'role':role,'targetOriginalToken':f'0x{target_token:08X}','delegateOriginalTypeToken':f'0x{delegate_token:08X}','dispatcherOriginalTypeToken':f'0x{dispatch_token:08X}','apiMethodIndex':api['methodIndex'],'typedMethodSpecIndex':index,'registrations':maps})
    regions=[];readers=[]
    if output is not None and getter_entries:
        ranges=[]
        for address in sorted(getter_entries):
            function=pe.function(address)
            if not function:
                off=pe.offset(address,4096);padding=pe.data[off:off+4096].find(b'\xcc\xcc')
                if padding<0:raise ValueError('Typed getter has no original code bound')
                function=(address,address+padding,0)
            ranges.append(function)
        jobs,_,helper=decode(pe,ranges,output,GAME/'BepInEx/core/Iced.dll');readers.append(identity(helper))
        for function,job in zip(ranges,jobs):
            begin,end,unwind=function;off=pe.offset(begin,end-begin);raw=pe.data[off:off+end-begin]
            if [i['text']for i in job['instructions']]!=['mov rax,[rcx]','ret']:raise ValueError('Original typed FunctionPointer.Value is not the expected exact word getter')
            regions.append({'va':f'0x{begin:X}','fileOffset':off,'endExclusive':f'0x{end:X}','bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions']})
    calls=json.loads(Path(native['retainedCallBindings']['path']).read_text())
    shared=[r for r in calls['generic']if r['methodIndex']==compiler['methodIndex']and int(r['va'],16)==0x182A8D080]
    if not shared:raise ValueError('Original fully shared compiler registration is absent')
    return {'bindings':bindings,'registeredSharedCompilerMappings':shared,'rawRanges':records,'rawRangesChecked':len(records),'valueGetterEntries':[f'0x{v:X}'for v in sorted(getter_entries)],'valueGetterRegions':regions,'readerInputs':readers,
        'scope':'Exact original target MethodInfo, typed compiler/value MethodSpecs, generic-instantiation pointers and registered code mappings. Compiler remains an external boundary; typed MethodInfo is passed to a separately registered shared compiler implementation. Exact typed specs may have no direct code mapping; get_Value is inlined by the observed caller, whose returned pointer word is stored directly. No nonexistent per-delegate implementation is invented.'}


if __name__=='__main__':collect()
