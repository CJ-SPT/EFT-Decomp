"""Inspect RenderStack tone-mapping and curve helper closure, offline only."""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode as decode_iced
from inspect_type_contracts import Contracts, constant_value as scalar_constant_value, compressed_int
from inspect_renderstack_constant_buffer_dependencies import collect_icall_wrappers
from inspect_renderstack_camera_resources_dependencies import close_icall_wrapper_regions
from inspect_renderstack_coordination_eh import collect_cleanup_dependencies
from inspect_renderstack_render_utils import bind_icall_caches

def constant_value(data,offset,kind):
    if kind!=0xE:return scalar_constant_value(data,offset,kind)
    length,start=compressed_int(data,offset)
    if length==-1:return None,start
    if length<0 or start+length>len(data):raise ValueError('Original string constant exceeds metadata data pool')
    return data[start:start+length].decode('utf-8'),start+length


ROOT=Path(__file__).resolve().parent.parent
GAME=ROOT.parent.parent
CANONICAL_ICALLS={
    0x185C87E48:('UnityEngine.Rendering.CommandBuffer','SetGlobalFloat_Injected'),
    0x185C87BC0:('UnityEngine.Rendering.CommandBuffer','SetGlobalTexture_Impl_Injected'),
    0x185C87AD0:('UnityEngine.Rendering.CommandBuffer','ValidateAgainstExecutionFlags_Injected'),
    0x185C7EF20:('UnityEngine.Texture2DArray','get_allSlices'),
    0x185C87F48:('UnityEngine.Rendering.CommandBuffer','Blit_Identifier_Injected'),
    0x185C87F08:('UnityEngine.Rendering.CommandBuffer','SetGlobalVector_Injected'),
    0x185C88020:('UnityEngine.Rendering.CommandBuffer','ReleaseTemporaryRT_Injected'),
    0x185C76920:('UnityEngine.AnimationCurve','get_length_Injected'),
    0x185C77418:('UnityEngine.AnimationCurve','GetKey_Injected'),
    0x185C76950:('UnityEngine.AnimationCurve','Evaluate_Injected'),
}
SWITCH_EVIDENCE=[]
EXTERNAL_DECLARATION_OWNERS={'System.Object','System.Array','System.Single','UnityEngine.AnimationCurve','UnityEngine.Color','UnityEngine.Keyframe',
    'UnityEngine.Material','UnityEngine.Mathf','UnityEngine.Object','UnityEngine.RenderTexture','UnityEngine.Shader','UnityEngine.SystemInfo',
    'UnityEngine.Texture','UnityEngine.Texture2D','UnityEngine.Vector3','UnityEngine.Vector4','UnityEngine.Rendering.CommandBuffer','UnityEngine.Rendering.RenderTargetIdentifier'}


def decode(pe,ranges,out,iced):
    """Separate the proven inline RVA switch table from executable instructions."""
    adjusted=[];selected=False
    for begin,end,unwind in ranges:
        if begin==0x184A12050:
            if end!=0x184A1260C:raise ValueError('Original photographic switch pdata extent differs')
            selected=True;end=0x184A125F0
        adjusted.append((begin,end,unwind))
    jobs,path,helper=decode_iced(pe,adjusted,out,iced)
    if selected:
        job=next(j for j in jobs if j['address']==0x184A12050)if any('address'in j for j in jobs)else next(j for j in jobs if j['instructions'][0]['address']==0x184A12050)
        code={i['address']:i for i in job['instructions']}
        expected={0x184A1207D:'cmp eax,6',0x184A12080:'ja near ptr 0000000184A1250Fh',0x184A12086:'lea rcx,[180000000h]',0x184A1208D:'mov r8d,[rcx+rax*4+4A125F0h]',0x184A12095:'add r8,rcx',0x184A12098:'jmp r8'}
        if any(code[a]['text']!=text for a,text in expected.items()):raise ValueError('Original guarded seven-mode switch dispatch differs')
        position=pe.offset(0x184A125F0,28);raw=pe.data[position:position+28];targets=[pe.base+v for v in struct.unpack('<7I',raw)]
        if any(t not in code for t in targets):raise ValueError('Original photographic switch target is not an instruction boundary')
        code[0x184A12098]['switchTargets']=targets
        row={'originalMethodToken':'0x0600025D','va':'0x184A125F0','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'targets':[f'0x{t:X}'for t in targets],
            'dispatchVA':'0x184A12098','indexBound':6,'defaultTargetVA':'0x184A1250F','ownerEntryVA':'0x184A12050','originalContainerEndExclusive':'0x184A1260C','codeEndExclusive':'0x184A125F0'}
        if SWITCH_EVIDENCE and SWITCH_EVIDENCE[0]!=row:raise ValueError('Original inline switch evidence changed between decode rounds')
        if not SWITCH_EVIDENCE:SWITCH_EVIDENCE.append(row)
    return jobs,path,helper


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
        if t['token'] not in {0x02000032,0x02000048,0x02000049,0x0200004A,0x0200004B,0x0200004C,0x0200005E,0x0200005F,0x02000060,0x02000061}:continue
        fields=[]
        for fi in range(max(t['fieldStart'],0),t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex'])})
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
            properties.append({'propertyIndex':pi,**prop,'typeContract':c.describe_type(result_type),
                'getterToken':getter['token'] if getter else None,'setterToken':setter['token'] if setter else None})
        events=[]
        for ei in range(max(0,t['eventStart']),t['eventStart']+t['event_count']):
            event=c.tables['events'][ei];section=c.meta['sections']['events'];stride=section['size']//section['count']
            offset=section['offset']+ei*stride;raw=c.metadata[offset:offset+stride]
            accessors={role+'Token':c.tables['methods'][t['methodStart']+event[key]]['token']if event[key]>=0 else None
                for role,key in [('adder','add'),('remover','remove'),('raiser','raise')]}
            events.append({'eventIndex':ei,**event,'typeContract':c.describe_type(event['typeIndex']),**accessors,
                'metadataFileOffset':offset,'rawBytes':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
                'eventFlagsStoredInMetadata':False})
        interface_section=c.meta['sections']['interfaces'];width=c.meta['serializedIndexWidths']['typeIndex']
        interface_types=[c.describe_type(int.from_bytes(c.metadata[interface_section['offset']+i*width:interface_section['offset']+(i+1)*width],'little'))
            for i in range(max(0,t['interfacesStart']),t['interfacesStart']+t['interfaces_count'])]
        pointer_offset=c.reg_fields['fieldOffsets']['offset']+ti*8
        offset_raw=pe.data[pe.offset(offsets):pe.offset(offsets)+len(fields)*4] if fields else b''
        offset_evidence={'va':f'0x{offsets:X}','fileOffset':pe.offset(offsets) if fields else 0,
            'bytesHex':offset_raw.hex(),'sha256':hashlib.sha256(offset_raw).hexdigest(),
            'registrationPointerFileOffset':pointer_offset,'registrationPointerBytesHex':pe.data[pointer_offset:pointer_offset+8].hex()}
        def full_name(contract):
            return(full_name(contract['declaringType'])+'/'if'declaringType'in contract else(contract.get('namespace','')+'.'if contract.get('namespace')else''))+contract['name']
        logical=full_name(c.describe_type(t['byvalTypeIndex']))
        declarations.append({'typeDefinitionIndex':ti,**t,'logicalTypeName':logical,'fields':fields,'methods':tm,'properties':properties,'events':events,
            'parentTypeContract':c.describe_type(t['parentIndex'])if t['parentIndex']>=0 else None,
            'declaringTypeContract':c.describe_type(t['declaringTypeIndex'])if t['declaringTypeIndex']>=0 else None,
            'interfaceTypeContracts':interface_types,'fieldOffsetTableEvidence':offset_evidence})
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
    generic_pointers=reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    external_entries.update(pe.q(generic_pointers['fileOffset']+i*8)for i in range(generic_pointers['count']))
    external_entries-=set(groups);external_entries.discard(0)
    out=ROOT/'out/renderstack-tone-mapping/native'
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
                if 'switchTargets'in instruction:pending.extend(instruction['switchTargets'])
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
                        'originalToken':f"0x{m['token']:08X}",'pointerFileOffset':pointer_offset+slot*8,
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
            'pointerFileOffset':pointers['fileOffset']+pi*8,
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
                        row['literal']=c.metadata[data['offset']+a:data['offset']+z].decode('utf-8');row['metadataFileOffset']=data['offset']+a;row['bytesHex']=c.metadata[data['offset']+a:data['offset']+z].hex()
                    elif kind==6:
                        mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+index*12)
                        row['method']=describe_method(mi);row['classArguments']=arguments(ci);row['methodArguments']=arguments(mii)
                    else:row['fieldRef']=c.tables['fieldRefs'][index]
                except (IndexError,KeyError,UnicodeDecodeError,struct.error):continue
                usages[va]=row
    binding_path=out/'call-bindings.json'
    binding_path.write_text(json.dumps({'direct':call_bindings,'generic':generic_helpers,'usages':list(usages.values())},indent=2)+'\n',encoding='utf-8',newline='\n')
    def metadata_record(table,index):
        section=c.meta['sections'][table];size=section['size']//section['count'];position=section['offset']+index*size;raw=c.metadata[position:position+size]
        return {'table':table,'index':index,'metadataFileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()}
    api_indices={row['methodIndex']for row in call_bindings+generic_helpers}
    external_apis=[]
    game_owners={'VolumeValue`1','ImageEffectProfile`1','ImageEffectProfileBase','ImageEffectContext','TargetPool','RenderStackUtils'}
    for api_ti,typ in enumerate(c.tables['typeDefinitions']):
        api_owner=full_name(c.describe_type(typ['byvalTypeIndex']))
        extra=api_owner in EXTERNAL_DECLARATION_OWNERS or(typ['namespace']in {'RenderStackStructure.Core','RenderStackStructure.Data','RenderStackStructure.Utils'}and typ['name']in game_owners)or api_owner=='RenderStackStructure.Core.VolumeValue`1/Normalizer'
        for mi in range(typ['methodStart'],typ['methodStart']+typ['method_count']):
            m=c.tables['methods'][mi];owner=api_owner;api_module=c.modules[c.meta['images'][typ['imageIndex']]['name']]
            if mi not in api_indices and not extra and not(owner=='UnityEngine.Texture2D'and m['name']=='.ctor')and not(owner=='System.Array'and m['name']=='Empty')and not(owner=='System.Single'and m['name']=='Equals'):continue
            position=pe.offset(int(api_module['methodPointers'],16))+((m['token']&0xffffff)-1)*8;va=pe.q(position)
            external_apis.append({'methodIndex':mi,**m,'originalToken':f"0x{m['token']:08X}",'owner':owner,'image':c.meta['images'][typ['imageIndex']]['name'],'ownerTypeToken':f"0x{typ['token']:08X}",
                'declaringTypeFlags':typ['flags'],'declaringTypeGenericParameters':generics(typ['genericContainerIndex']),
                'declaringTypeRecord':metadata_record('typeDefinitions',api_ti),'metadataMethodRecord':metadata_record('methods',mi),
                'returnTypeContract':enrich(c.describe_type(m['returnType'])),'genericParameters':generics(m['genericContainerIndex']),
                'parameters':[{**p,'parameterIndex':m['parameterStart']+pi,'typeContract':enrich(c.describe_type(p['typeIndex']))}for pi,p in enumerate(method_parameters(c.tables['parameters'],m))],
                'pointerFileOffset':position,'pointerBytesHex':pe.data[position:position+8].hex(),'nativeVA':f'0x{va:X}',
                'nativeEntry':{'va':f'0x{va:X}','pointerFileOffset':position,'pointerBytesHex':pe.data[position:position+8].hex()}})
    compact_calls={}
    api_parameter_indices={p['parameterIndex']for api in external_apis for p in api['parameters']}
    api_parameter_defaults=[{**row,'metadataRow':metadata_record('parameterDefaultValues',index)}for index,row in enumerate(c.tables['parameterDefaultValues'])if row['parameterIndex']in api_parameter_indices]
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
    seen_data=set()
    for body in bodies:
        for instruction in body['instructions']:
            address=instruction.get('memoryAddress')
            if not address or address in seen_data or instruction['mnemonic'] not in {'Movss','Mulss','Divss','Addss','Subss','Minss','Maxss','Comiss','Ucomiss','Movsd','Mulsd','Divsd','Addsd','Subsd','Movups','Movaps','Movdqa','Xorps','Andps','Andpd'}: continue
            width=4 if instruction['mnemonic'].endswith('ss')or instruction['mnemonic']=='Comiss'or instruction['mnemonic']=='Ucomiss'else 8 if instruction['mnemonic'].endswith('sd')else 16
            offset=pe.offset(address,width);raw=pe.data[offset:offset+width]
            seen_data.add(address)
            constants.append({'label':'Original RIP-relative numeric/vector read; literal/global role reviewed per caller','va':f'0x{address:X}','fileOffset':offset,
                'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'float32Values':list(struct.unpack('<'+'f'*(len(raw)//4),raw)),
                'referenceVA':f"0x{instruction['address']:X}",'ownerEntryVA':body['ownerEntryVA'],'instruction':instruction['text']})
    enum_literals=[]
    defaults={row['fieldIndex']:row for row in c.tables['fieldDefaultValues']}
    for t in c.tables['typeDefinitions']:
        if t['name'] not in {'DepthTextureMode','CameraEvent','RenderTextureFormat','FilterMode','TextureWrapMode','TextureFormat','HideFlags','MeshTopology','RenderBufferLoadAction','RenderBufferStoreAction','RenderTextureReadWrite','RenderTextureSubElement'} or not t['namespace'].startswith('UnityEngine'): continue
        values=[]
        for fi in range(t['fieldStart'],t['fieldStart']+t['field_count']):
            if fi not in defaults:continue
            f=c.tables['fields'][fi];row=defaults[fi];value,end=constant_value(default_data,row['dataIndex'],c.types[row['typeIndex']]['kind'])
            values.append({'name':f['name'],'fieldIndex':fi,'token':f"0x{f['token']:08X}",'value':value,
                'metadataFileOffset':default_section['offset']+row['dataIndex'],'rawBytes':default_data[row['dataIndex']:end].hex()})
        enum_literals.append({'name':t['namespace']+'.'+t['name'],'typeDefinitionIndex':c.tables['typeDefinitions'].index(t),'values':values})

    no_return_jobs,_,_=decode(pe,[pe.function(0x1805D3C70)],out/'no-return-helper',GAME/'BepInEx/core/Iced.dll')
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
    (out/'preflight-icalls.json').write_text(json.dumps(icalls,indent=2)+'\n',encoding='utf-8',newline='\n')
    (out/'preflight-declarations.json').write_text(json.dumps(declarations,indent=2)+'\n',encoding='utf-8',newline='\n')
    if {int(k['va'],16)for k in icalls['keys']}!=set(CANONICAL_ICALLS):raise ValueError('Exact tone-mapping ICALL inventory requires reviewed key bindings')
    for key in icalls['keys']:
        expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex']):(w,m)for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if len(matches)!=1:raise ValueError('Exact tone-mapping canonical ICALL declaration absent or ambiguous')
        wrapper,method=next(iter(matches.values()));key['canonicalOriginalApi']=method;key['canonicalWrapperEntryVA']=wrapper['registeredEntryVA']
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
    from inspect_renderstack_tone_mapping_math import collect_math,collect_texture_bridge
    math_boundaries=collect_math(pe,c,out/'math-boundaries',GAME/'BepInEx/core/Iced.dll')
    texture_bridge=collect_texture_bridge(pe,external_apis,out/'texture-bridge',GAME/'BepInEx/core/Iced.dll')
    report={'schemaVersion':1,'scope':'RenderStack tone-mapping/curve declarations with complete registered native CFGs, engine ICALL identities, defaults and unwind context; no execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),
            identity(header.parent/'il2cpp-class-internals.h'),identity(header.parent/'il2cpp-metadata.h'),identity(helper),
            identity(GAME/'BepInEx/core/Iced.dll'),identity(support_helper),icalls['decoder'],identity(header.parent/'vm-utils/BlobReader.cpp'),identity(header.parent/'utils/MemoryRead.cpp')]+[identity(ROOT/'tools'/name) for name in [
                'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','inspect_renderstack_constant_buffer_dependencies.py']],
        'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,'parameterDefaults':parameter_defaults,'inlineSwitchTables':SWITCH_EVIDENCE,'externalApiContracts':external_apis,'externalApiParameterDefaultRows':api_parameter_defaults,'mathBoundaries':math_boundaries,'textureConstructorBridge':texture_bridge,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),
        'retainedSupportAnalysis':identity(support_path),'unregisteredCallWrappers':[f'0x{x:X}'for x in wrapper_targets],
        'internalCallBindings':icalls,'internalCallCacheBindings':icall_caches,'nativeContainers':containers,'externalTailTransfers':[{'ownerEntryVA':b['ownerEntryVA'],'siteVA':f"0x{i['address']:X}",'targetVA':f"0x{i['nearTarget']:X}"}for b in bodies for i in b['instructions']if i['flow']=='UnconditionalBranch'and i['nearTarget']in external_entries],
        'noNormalReturnHelper':no_return_helper,'metadataUsageSlots':list(usages.values()),'genericContexts':generic_contexts,'selectedDataConstants':constants,'exceptionContracts':exception_contracts,'retainedExceptionAnalysis':identity(eh_path),'engineEnumLiterals':enum_literals,
        'fragmentValidation':'Every local branch and normal fallthrough resolves per registered entry. Bound external module-entry unconditional tails terminate at the external API boundary; registered target candidates are retained separately.',
        'tailCallTargets':sorted({f"0x{i['nearTarget']:X}" for b in bodies for i in b['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in {n['address'] for fragment in bodies if fragment['ownerEntryVA']==b['ownerEntryVA'] for n in fragment['instructions']}}),
        'status':'static native inventory decoded; behavioral source validation is separate in renderstack-tone-mapping-recovery.json',
        'summary':{'types':len(declarations),'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies)}}
    (ROOT/'evidence/renderstack-tone-mapping-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps(report['summary']))
    return report


if __name__=='__main__':collect()
