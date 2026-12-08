"""Inspect selected RenderStack core volume value native bodies without execution."""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts
from inspect_renderstack_volume_value_attributes import collect_current_readonly_attributes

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
    readonly_attributes=collect_current_readonly_attributes(c,image)
    declarations=[]
    methods={}
    for ti in range(image['typeStart'],image['typeStart']+image['typeCount']):
        t=c.tables['typeDefinitions'][ti]
        if t['token'] not in {0x020003D1}:continue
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
    module=c.modules['RenderStack.dll']
    for mi,m in methods.items():
        slot=m['token']&0xffffff
        off=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+(slot-1)*8
        va=pe.q(off)
        if va:
            groups.setdefault(va,[]).append({'methodDefinitionIndex':mi,'method':m['name'],'nativeVA':f'0x{va:X}',
                'nativeRVA':f'0x{va-pe.base:X}','source':'module method pointer','pointerFileOffset':off})
    out=ROOT/'out/renderstack-volume-value/native'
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
                    if target not in groups:pending.append(target)
                    elif target==seed:pending.append(target)
                elif flow not in ('Return','IndirectBranch','Interrupt','Exception') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):
                    pending.append(address+instruction['length'])
            reachable[seed]=seen
        if not missing:break
        if len(ranges)>1024:raise ValueError('native fragment graph exceeds 1024 containers')
        if not any([add_container(target) for target in sorted(missing)]):
            raise ValueError('native graph target is not on a decoded instruction boundary')
    else:raise ValueError('native graph did not close within 32 rounds')
    # Some specialized Unbind/ApplyStaged entries jump to linker-relocated
    # copies of their own SetCurrent body. Retain those instructions in each
    # caller graph, then compare the full target graph with the registered
    # SetCurrent entry for the exact same generic class instantiation.
    def rooted_graph(entry):
        pending=[entry];seen=set()
        while pending:
            address=pending.pop()
            if address in seen:continue
            if address not in all_instructions:raise ValueError('tail graph leaves decoded instruction boundaries')
            seen.add(address);instruction=all_instructions[address];flow=instruction['flow']
            if flow=='ConditionalBranch':pending.append(instruction['nearTarget'])
            if flow=='UnconditionalBranch':pending.append(instruction['nearTarget'])
            elif flow not in ('Return','IndirectBranch','Interrupt','Exception') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):
                pending.append(address+instruction['length'])
        return seen
    # Three relocated copies use reviewed alternative ABI home slots and one
    # extra dead incoming-R8 spill. These exact address-pair rewrites remove
    # only frame setup/teardown and rename their stack spill/save locations;
    # every behavioral instruction, absolute dependency and branch edge stays.
    abi_variants={
        0x18038FC60:{'registeredEntryVA':0x183C76700,
            'drop':{'mov [rsp+18h],r8':1,'sub rsp,28h':1,'add rsp,28h':2},
            'rewrite':{'mov [rsp+40h],rax':('mov [rsp+8],rax',1),
                'movss xmm0,dword ptr [rsp+44h]':('movss xmm0,dword ptr [rsp+0Ch]',1)}},
        0x1803905B0:{'registeredEntryVA':0x183C7E9E0,
            'drop':{'mov [rsp+18h],r8':1},
            'rewrite':{'mov [rsp+8],rbx':('mov [rsp+10h],rbx',1),
                'mov [rsp+10h],rsi':('mov [rsp+18h],rsi',1),
                'movsd qword ptr [rsp+0B0h],xmm3':('movsd qword ptr [rsp+0A0h],xmm3',1),
                'movsd xmm3,qword ptr [rsp+0B0h]':('movsd xmm3,qword ptr [rsp+0A0h]',1),
                'mov rbx,[r11+10h]':('mov rbx,[r11+18h]',1),
                'mov rsi,[r11+18h]':('mov rsi,[r11+20h]',1)}},
        0x180390920:{'registeredEntryVA':0x183C81370,
            'drop':{'mov [rsp+18h],r8':1,'sub rsp,28h':1,'add rsp,28h':2},
            'rewrite':{'mov [rsp+40h],rax':('mov [rsp+8],rax',1),
                'movss xmm0,dword ptr [rsp+40h]':('movss xmm0,dword ptr [rsp+8]',1)}}}
    def graph_signature(addresses,abi=None):
        drops=abi['drop'] if abi else {};rewrites=abi['rewrite'] if abi else {}
        drop_counts={text:0 for text in drops};rewrite_counts={text:0 for text in rewrites}
        removed=set();rewritten={}
        for address in sorted(addresses):
            instruction=all_instructions[address];text=instruction['text']
            if text in drops:
                if instruction['flow']!='Next':raise ValueError('ABI normalization would remove a control transfer')
                drop_counts[text]+=1;removed.add(address)
            if text in rewrites:
                rewrite_counts[text]+=1;rewritten[address]=rewrites[text][0]
        if any(drop_counts[text]!=count for text,count in drops.items()) or any(rewrite_counts[text]!=spec[1] for text,spec in rewrites.items()):
            raise ValueError('reviewed ABI normalization instruction inventory differs')
        ordered=sorted(addresses-removed);labels={address:index for index,address in enumerate(ordered)}
        result=[]
        for address in ordered:
            instruction=all_instructions[address]
            text=rewritten.get(address,instruction['text']);target=instruction.get('nearTarget')
            canonical_target=target
            while canonical_target in removed:
                canonical_target+=all_instructions[canonical_target]['length']
            if canonical_target in labels:
                text=text.replace(f'{target:016X}h','local-instruction-'+str(labels[canonical_target]))
            result.append({'length':instruction['length'],'text':text,'flow':instruction['flow']})
        return result
    set_current={row['classInstIndex']:int(row['nativeVA'],16) for row in mappings if row['method']=='SetCurrent'}
    relocated_tails=[]
    for seed,seen in reachable.items():
        for address in sorted(seen):
            instruction=all_instructions[address]
            if instruction['flow']!='UnconditionalBranch':continue
            target=instruction['nearTarget']
            if abs(target-seed)<0x4000 or target in groups:continue
            caller_rows=groups[seed]
            if any(row['method'] not in {'Unbind','ApplyStaged'} for row in caller_rows):
                raise ValueError('unclassified nonlocal native tail transfer')
            target_nodes=rooted_graph(target);abi=abi_variants.get(target);signature=graph_signature(target_nodes,abi)
            for caller in caller_rows:
                expected_entry=set_current.get(caller.get('classInstIndex'))
                if expected_entry is None:raise ValueError('tail has no exact generic-instantiation SetCurrent binding')
                if abi and abi['registeredEntryVA']!=expected_entry:raise ValueError('reviewed ABI variant counterpart differs')
                expected_nodes=rooted_graph(expected_entry)
                if signature!=graph_signature(expected_nodes):
                    raise ValueError(f'relocated SetCurrent code differs at {target:X} versus {expected_entry:X}')
                relocated_tails.append({'callerEntryVA':f'0x{seed:X}','callerMethodIndex':caller['methodDefinitionIndex'],
                    'callerMethod':caller['method'],'classInstIndex':caller['classInstIndex'],
                    'typeArguments':caller.get('typeArguments',[]),'tailInstructionVA':f'0x{address:X}',
                    'tailTargetVA':f'0x{target:X}','registeredSetCurrentVA':f'0x{expected_entry:X}',
                    'registeredSetCurrentMethodIndex':next(row['methodDefinitionIndex'] for row in mappings if row['method']=='SetCurrent' and row['classInstIndex']==caller['classInstIndex']),
                    'comparedInstructions':len(target_nodes),'normalizedInstructionGraphSha256':hashlib.sha256(json.dumps(signature,sort_keys=True).encode()).hexdigest(),
                    'abiNormalization':abi,
                    'comparison':'Instruction lengths, text, flow and local branch target indices match after the listed exact ABI scaffolding/stack-slot normalization (if any); external calls and absolute data addresses remain literal.'})
    if len({r['tailTargetVA'] for r in relocated_tails})!=21:
        raise ValueError('reviewed relocated SetCurrent target inventory differs')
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
        if token not in {t['token'] for t in declarations}:continue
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
    report={'schemaVersion':1,'scope':'Selected RenderStack core volume-value declarations and generic-native registration; no original code execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),
            identity(header.parent/'il2cpp-class-internals.h'),identity(header.parent/'il2cpp-metadata.h'),identity(helper),
            identity(GAME/'BepInEx/core/Iced.dll')]+[identity(ROOT/'tools'/name) for name in [
                'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','inspect_renderstack_volume_value_attributes.py']],
        'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,'currentReadonlyAttributes':readonly_attributes,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),
        'noNormalReturnHelper':no_return_helper,'metadataUsageSlots':list(usages.values()),'genericContexts':generic_contexts,'selectedDataConstants':constants,
        'relocatedSetCurrentTails':relocated_tails,
        'fragmentValidation':'Every direct branch target and every normally returning fallthrough resolves within each original entry owner. All21 nonlocal SetCurrent tail bodies are included per caller and compared to their registered counterpart for the same generic instantiation;18 match exact normalized local branch graphs and3 have explicit bounded ABI stack scaffolding normalization.',
        'tailCallTargets':sorted({f"0x{i['nearTarget']:X}" for b in bodies for i in b['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in {n['address'] for fragment in bodies if fragment['ownerEntryVA']==b['ownerEntryVA'] for n in fragment['instructions']}}),
        'status':'static native inventory decoded; behavioral source validation is separate in renderstack-volume-value-recovery.json',
        'summary':{'types':len(declarations),'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies)}}
    (ROOT/'evidence/renderstack-volume-value-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(report['summary']))
    return report


if __name__=='__main__':collect()
