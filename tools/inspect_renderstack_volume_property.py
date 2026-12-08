"""Inspect original RenderStack volume property binding/preparation without execution."""
import hashlib
import json
from pathlib import Path
import re
import struct
import shutil
import subprocess

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts

ROOT=Path(__file__).resolve().parent.parent
GAME=ROOT.parent.parent


def collect_any_dependencies(pe, output, iced):
    """Retain Any's complete pdata body and its FH4 cleanup/catch funclets.

    FH4 layout: Microsoft ehdata4_export.h, also described at
    https://devblogs.microsoft.com/cppblog/making-cpp-exception-handling-smaller-x64/
    The bounded parser rejects layouts beyond the observed non-separated case.
    """
    entry=0x182ADD7F0
    function=pe.function(entry)
    if not function or function[0]!=entry:
        raise ValueError('original predicate Any lacks its exact unwind range')
    regions=[]
    def retain(offset,size,role):
        raw=pe.data[offset:offset+size]
        if len(raw)!=size:raise ValueError('truncated original Any EH metadata')
        regions.append({'role':role,'fileOffset':offset,'sizeBytes':size,
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()})
    def uint(cursor):
        first=pe.data[cursor]
        length=1 if first&1==0 else 2 if first&3==1 else 3 if first&7==3 else 4 if first&15==7 else 5
        raw=pe.data[cursor:cursor+length]
        if len(raw)!=length:raise ValueError('truncated FH4 compressed integer')
        value=int.from_bytes(raw,'little')>>length if length<5 else int.from_bytes(raw[1:],'little')
        return value,cursor+length
    u=pe.offset(function[2],4)
    flags,_,codes,_=struct.unpack_from('<BBBB',pe.data,u)
    if flags!=0x19:raise ValueError('original Any unwind flags differ')
    pointer=u+4+((codes+1)//2)*4
    handler_rva,info_rva=struct.unpack_from('<II',pe.data,pointer)
    retain(u,pointer+8-u,'Any unwind codes, handler and FH4 pointer')
    info=pe.offset(pe.base+info_rva,13)
    if pe.data[info]!=0x38:raise ValueError('unsupported original Any FH4 header')
    unwind_map,try_map,ip_map=struct.unpack_from('<iii',pe.data,info+1)
    retain(info,13,'Any FH4 function info')
    cursor=pe.offset(pe.base+unwind_map);start=cursor
    count,cursor=uint(cursor)
    if not 1<=count<=8:raise ValueError('unexpected original Any unwind map size')
    unwind_entries=[];action_targets=set()
    for _ in range(count):
        value,cursor=uint(cursor);kind=value&3
        item={'nextOffset':value>>2,'kind':kind}
        if kind:
            action=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4
            item['actionVA']=f'0x{pe.base+action:X}';action_targets.add(pe.base+action)
        if kind in (1,2):item['objectFrameOffset'],cursor=uint(cursor)
        unwind_entries.append(item)
    retain(start,cursor-start,'Any FH4 unwind actions')
    cursor=pe.offset(pe.base+try_map);start=cursor
    count,cursor=uint(cursor)
    if count!=1:raise ValueError('original Any try count differs')
    low,cursor=uint(cursor);high,cursor=uint(cursor);catch_high,cursor=uint(cursor)
    handlers=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4
    if (low,high,catch_high)!=(1,1,2):raise ValueError('original Any try states differ')
    retain(start,cursor-start,'Any FH4 try block')
    cursor=pe.offset(pe.base+handlers);start=cursor
    count,cursor=uint(cursor)
    if count!=2:raise ValueError('original Any cleanup catch count differs')
    catches=[];catch_targets=set()
    for _ in range(count):
        header=pe.data[cursor];cursor+=1
        if header not in (0x13,0x17):raise ValueError('unsupported Any FH4 handler descriptor')
        adjectives,cursor=uint(cursor)
        type_rva=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4
        catch_object=None
        if header&4:catch_object,cursor=uint(cursor)
        target=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4
        continuation,cursor=uint(cursor)
        if adjectives!=8 or entry+continuation!=0x182ADD952:
            raise ValueError('original Any cleanup continuation differs')
        offset=pe.offset(pe.base+type_rva,16)
        end=pe.data.index(0,offset+16,offset+128)
        name=pe.data[offset+16:end].decode('ascii')
        retain(offset,end+1-offset,'Any native catch RTTI '+name)
        catch_targets.add(pe.base+target)
        catches.append({'header':header,'nativeType':name,'adjectives':adjectives,
            'catchObjectFrameOffset':catch_object,'funcletVA':f'0x{pe.base+target:X}',
            'continuationVA':f'0x{entry+continuation:X}'})
    if {row['nativeType'] for row in catches}!={'.?AUIl2CppNativeThreadAbortException@@','.?AUIl2CppExceptionWrapper@@'}:
        raise ValueError('original Any cleanup native catch types differ')
    retain(start,cursor-start,'Any FH4 catch handler descriptors')
    cursor=pe.offset(pe.base+ip_map);start=cursor
    count,cursor=uint(cursor)
    if not 1<=count<=32:raise ValueError('original Any IP map size differs')
    ip=entry;states=[]
    for _ in range(count):
        delta,cursor=uint(cursor);value,cursor=uint(cursor);ip+=delta
        states.append({'va':f'0x{ip:X}','state':value-1})
    retain(start,cursor-start,'Any FH4 instruction/state map')
    targets={entry}|action_targets|catch_targets
    ranges=[]
    for va in sorted(targets):
        region=pe.function(va)
        if not region or region[0]!=va:raise ValueError('Any cleanup entry lacks exact pdata range')
        ranges.append(region)
    decoded,_,decoder_helper=decode(pe,ranges,output,iced)
    bodies=[]
    for job,region in zip(decoded,ranges):
        begin,end,_=region;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        role='original Enumerable.Any predicate implementation' if begin==entry else 'original Any EH cleanup/catch funclet'
        bodies.append({'va':f'0x{begin:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
            'instructions':job['instructions'],'scope':role})
    validate_fragments([{'ownerEntryVA':b['va'],**b} for b in bodies])
    return bodies,{'entryVA':f'0x{entry:X}','handlerVA':f'0x{pe.base+handler_rva:X}',
        'unwindEntries':unwind_entries,'catchHandlers':catches,'instructionStates':states,'rawRegions':regions,
        'decoderHelper':identity(decoder_helper),
        'formatReference':'https://github.com/light-tech/MSCpp/blob/master/include/msvc/ehdata4_export.h',
        'scope':'Complete predicate Any pdata region, native catches, continuation and unwind cleanup actions; no original execution.'}


def inspect_sdk_any(output):
    """Read installed .NET 9 IL to bound the List/array Any optimization gap."""
    output.mkdir(parents=True,exist_ok=True)
    dotnet=shutil.which('dotnet')
    if not dotnet:raise ValueError('dotnet CLI unavailable for SDK comparison inventory')
    inventory=subprocess.run([dotnet,'--list-runtimes'],capture_output=True,text=True,timeout=30)
    if inventory.returncode:raise ValueError('dotnet runtime inventory failed')
    candidates=[]
    for version,directory in re.findall(r'^Microsoft\.NETCore\.App (9\.\d+\.\d+) \[([^\]]+)\]',inventory.stdout,re.M):
        candidates.append((tuple(map(int,version.split('.'))),version,Path(directory)/version/'System.Linq.dll'))
    if not candidates:raise ValueError('installed .NET 9 LINQ reference unavailable')
    _,version,assembly=max(candidates)
    inventory_path=output/'dotnet-runtimes.txt';inventory_path.write_text(inventory.stdout,encoding='utf-8')
    cecil=GAME/'SPT_Runtime/Mono.Cecil.dll'
    reader=output/'read-sdk-any.ps1'
    reader.write_text(r'''param([string]$CecilPath,[string]$AssemblyPath,[string]$OutputPath)
$ErrorActionPreference='Stop'
Add-Type -LiteralPath $CecilPath
$assembly=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($AssemblyPath)
try {
    if($assembly.Name.Name -ne 'System.Linq' -or $assembly.Name.Version.Major -ne 9) {throw 'Selected LINQ identity differs'}
    $type=$assembly.MainModule.GetType('System.Linq.Enumerable')
    $any=@($type.Methods | Where-Object {$_.Name -eq 'Any' -and $_.Parameters.Count -eq 2 -and $_.GenericParameters.Count -eq 1})
    $span=@($type.Methods | Where-Object {$_.Name -eq 'TryGetSpan' -and $_.Parameters.Count -eq 2 -and $_.GenericParameters.Count -eq 1})
    if($any.Count -ne 1 -or $span.Count -ne 1) {throw 'Predicate Any/TryGetSpan IL contract absent or ambiguous'}
    $calls=@($any[0].Body.Instructions | Where-Object {$_.Operand -is [Mono.Cecil.MethodReference]} | ForEach-Object {$_.Operand.FullName})
    foreach($required in @('::TryGetSpan<','::GetEnumerator(','::MoveNext(','::Dispose(')) {
        if(!@($calls | Where-Object {$_.Contains($required)}).Count) {throw ('SDK Any IL call absent: '+$required)}
    }
    $spanTypes=@($span[0].Body.Instructions | Where-Object {$_.Operand -is [Mono.Cecil.TypeReference]} | ForEach-Object {$_.Operand.FullName})
    $spanCalls=@($span[0].Body.Instructions | Where-Object {$_.Operand -is [Mono.Cecil.MethodReference]} | ForEach-Object {$_.Operand.FullName})
    if(!@($spanTypes | Where-Object {$_.EndsWith('[]')}).Count -or !@($spanTypes | Where-Object {$_.StartsWith('System.Collections.Generic.List`1<')}).Count) {throw 'SDK span path lacks array/List type tests'}
    if(!@($spanCalls | Where-Object {$_.Contains('System.Runtime.InteropServices.CollectionsMarshal::AsSpan<')}).Count) {throw 'SDK List span extraction call absent'}
    $record=[ordered]@{assemblyIdentity=$assembly.Name.FullName;predicateAnySignature=$any[0].FullName;
        predicateAnyInstructions=@($any[0].Body.Instructions | ForEach-Object ToString);
        tryGetSpanSignature=$span[0].FullName;tryGetSpanInstructions=@($span[0].Body.Instructions | ForEach-Object ToString);
        predicateAnyCalls=$calls;spanTypeOperands=$spanTypes;spanCalls=$spanCalls;
        observedArrayAndListSpanPath=$true;fallbackEnumeratorPath=$true;methodBodiesExecuted=$false}
    [IO.File]::WriteAllText($OutputPath,(ConvertTo-Json -InputObject $record -Depth 12)+"`n")
} finally {$assembly.Dispose()}
''',encoding='utf-8')
    path=output/'sdk-any-il.json'
    result=subprocess.run(['pwsh','-NoProfile','-File',str(reader),'-CecilPath',str(cecil),
        '-AssemblyPath',str(assembly),'-OutputPath',str(path)],capture_output=True,text=True,timeout=45)
    if result.returncode:raise ValueError('SDK Any IL reader failed: '+result.stdout+result.stderr)
    report=json.loads(path.read_text(encoding='utf-8-sig'))
    report.update({'assembly':identity(assembly),'selectedInstalledRuntimeVersion':version,
        'selectionScope':'Highest installed .NET 9 patch selected from dotnet --list-runtimes for offline API/IL comparison; no claim that this inspected method executed in a verifier run.',
        'reader':identity(reader),'cecil':identity(cecil),'retainedIL':identity(path),
        'runtimeInventory':identity(inventory_path),'dotnetCLI':identity(Path(dotnet)),
        'limitation':'SDK IL is comparison evidence only. Native List/array enumerator invalidation and callback order require the recovered explicit enumerator traversal, not host Enumerable.Any optimization.'})
    return report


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
        if t['token'] not in {0x0200022C,0x0200022D,0x0200022E,0x0200022F,0x02000230}:continue
        fields=[]
        for fi in range(max(t['fieldStart'],0),t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex'])})
        tm=[]
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            if m['flags']&0x400:continue
            if m['token']==0x06000F59:continue
            item={'methodIndex':mi,**m,'tokenHex':f"0x{m['token']:08X}",
                'returnTypeContract':c.describe_type(m['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],m)]}
            tm.append(item);methods[mi]=item
        declarations.append({'typeDefinitionIndex':ti,**t,'fields':fields,'methods':tm})
    mappings,_=collect_registrations(pe,c,reg,set(methods))
    groups={}
    for m in mappings:
        groups.setdefault(int(m['nativeVA'],16),[]).append(m)
    # Nongeneric module slots bind property preparation and diagnostic methods.
    module=c.modules['RenderStack.dll']
    for mi,m in methods.items():
        slot=m['token']&0xffffff
        off=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+(slot-1)*8
        va=pe.q(off)
        if va:
            groups.setdefault(va,[]).append({'methodDefinitionIndex':mi,'method':m['name'],'nativeVA':f'0x{va:X}',
                'nativeRVA':f'0x{va-pe.base:X}','source':'module method pointer','pointerFileOffset':off})
    out=ROOT/'out/renderstack-volume-property/native'
    out.mkdir(parents=True,exist_ok=True)
    ranges=[]
    for va in sorted(groups):
        f=pe.function(va)
        if f and f[0]==va:
            ranges.append(f)
        else:
            raw=pe.data[pe.offset(va,4096):pe.offset(va,4096)+4096]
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
    wrapper_targets |= {0x18011A220,0x182A8FC30}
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
    any_bodies,any_exception_contract=collect_any_dependencies(pe,out/'any',GAME/'BepInEx/core/Iced.dll')
    dependency_bodies.extend(any_bodies)
    known_tail_targets=set(groups)|wrapper_targets
    if any(int(t['targetVA'],16) not in known_tail_targets for t in external_tails):
        raise ValueError('external tail transfer lacks retained selected method/wrapper binding: '+str([t for t in external_tails if int(t['targetVA'],16) not in known_tail_targets]))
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
    # Bind the called Any body both through its concrete caller usage slot and
    # original generic method registration, without promoting dependency methods.
    any_usage=usages.get(0x187333B80)
    if (not any_usage or any_usage.get('method',{}).get('namespace')!='System.Linq'
            or any_usage.get('method',{}).get('method')!='Any'
            or len(any_usage.get('methodArguments',[]))!=1
            or any_usage['methodArguments'][0].get('name')!='ImageEffectProfileBase'):
        raise ValueError('original profile predicate Any usage binding differs')
    any_index=any_usage['method']['methodIndex'];any_method=c.tables['methods'][any_index]
    any_mappings=[row for row in generic_helpers if row['va']=='0x182ADD7F0' and row['methodIndex']==any_index]
    if not any_mappings or any_method['parameterCount']!=2 or any_usage['method']['image']!='System.Core.dll':
        raise ValueError('original predicate Any native registration differs')
    any_module=c.modules['System.Core.dll'];module_file=pe.offset(int(any_module['va'],16),96)
    count=pe.q(module_file+64);table=pe.offset(pe.q(module_file+72),count*12)
    definitions=pe.offset(pe.q(module_file+88),pe.q(module_file+80)*16)
    any_context=[]
    for index in range(count):
        token,start,slots=struct.unpack_from('<Iii',pe.data,table+index*12)
        if token!=any_method['token']:continue
        if any_context:raise ValueError('duplicate original Any generic context')
        for slot in range(slots):
            kind,data_va=struct.unpack_from('<I4xQ',pe.data,definitions+(start+slot)*16)
            data_index=struct.unpack_from('<i',pe.data,pe.offset(data_va,4))[0]
            item={'slot':slot,'kind':kind,'index':data_index,'definitionFileOffset':definitions+(start+slot)*16}
            if kind in (1,2,4):item['type']=c.describe_type(data_index)
            elif kind==3:
                mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+data_index*12)
                item.update({'method':describe_method(mi),'classArguments':arguments(ci),'methodArguments':arguments(mii)})
            any_context.append(item)
    if not any_context:raise ValueError('original Any generic context missing')
    main_any=next(body for body in any_bodies if body['va']=='0x182ADD7F0')
    instructions={i['address']:i for body in any_bodies for i in body['instructions']}
    dispatch_sites={0x182ADD878:'IEnumerable<T>.GetEnumerator',0x182ADD8B7:'IEnumerator.MoveNext',
        0x182ADD8EF:'IEnumerator<T>.Current',0x182ADD91C:'IDisposable.Dispose before true return',
        0x182ADD94B:'IDisposable.Dispose before false return',0x182ADD969:'IDisposable.Dispose on pending exception',
        0x180005ADE:'IDisposable.Dispose from unwind action'}
    for address in dispatch_sites:
        if instructions[address]['flow']!='Call' or instructions[address]['nearTarget']!=0x1800046B0:
            raise ValueError('original Any enumerator dispatch anchor differs')
    dispatch_contracts=[]
    for slot,type_name,method_name in [(0x1872FE958,'IEnumerator','MoveNext'),(0x1872FE988,'IDisposable','Dispose')]:
        usage=usages.get(slot,{})
        if usage.get('type',{}).get('name')!=type_name:
            raise ValueError('original Any nongeneric enumerator interface usage differs')
        owner=c.tables['typeDefinitions'][usage['type']['typeDefinitionIndex']]
        matches=[(mi,c.tables['methods'][mi]) for mi in range(owner['methodStart'],owner['methodStart']+owner['method_count'])
            if c.tables['methods'][mi]['slot']==0 and c.tables['methods'][mi]['name']==method_name]
        if len(matches)!=1:raise ValueError('original enumerator interface slot zero differs')
        mi,method=matches[0]
        dispatch_contracts.append({'usage':usage,'slot':0,'method':{**describe_method(mi),'originalToken':f"0x{method['token']:08X}"}})
    sdk_any=inspect_sdk_any(out/'sdk-any')
    any_contract={'method':{**describe_method(any_index),'originalToken':f"0x{any_method['token']:08X}",
            'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],any_method)]},
        'callerUsage':any_usage,'registeredNativeMappings':any_mappings,
        'genericContext':{'assembly':'System.Core.dll','originalToken':f"0x{any_method['token']:08X}",'entries':any_context},
        'entryBody':{key:main_any[key] for key in ['va','endExclusive','fileOffset','sha256']},
        'dispatchSites':[{'va':f'0x{address:X}','role':role} for address,role in dispatch_sites.items()],
        'nongenericInterfaceDispatchContracts':dispatch_contracts,
        'exceptionCleanup':any_exception_contract,'sdkComparison':sdk_any,
        'observation':'The original predicate Any validates arguments and always obtains an enumerator, calls MoveNext/Current/predicate, and disposes on true, false and exceptional exits. It has no array/List span fast path.',
        'recoveryDecision':'Use explicit enumeration to preserve original List mutation/version checks and enumerator disposal for profile callbacks. Host LINQ Any is not a behavior-equivalent substitute.',
        'originalNativeExecuted':False,'sdkAnyExecuted':False}
    constants=[]
    report={'schemaVersion':1,'scope':'RenderStack volume property preparation/binding declarations, original module/generic registrations and retained specialized call dependencies; no original code execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),
            identity(header.parent/'il2cpp-class-internals.h'),identity(header.parent/'il2cpp-metadata.h'),identity(helper),
            identity(GAME/'BepInEx/core/Iced.dll')]+[identity(ROOT/'tools'/name) for name in [
                'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']]
            +[any_exception_contract['decoderHelper']]+[sdk_any[key] for key in ['assembly','reader','cecil','retainedIL','runtimeInventory','dotnetCLI']],
        'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),'profilePredicateEnumeration':any_contract,
        'externalTailTransfers':external_tails,'externalTailValidation':'Every external tail targets another retained selected entry or specialized direct-call wrapper.','metadataUsageSlots':list(usages.values()),'genericContexts':generic_contexts,'selectedDataConstants':constants,'dependencyNativeBodies':dependency_bodies,
        'fragmentValidation':'All conditional targets and fallthrough instructions resolve within each original entry owner; external unconditional terminal transfers are retained as tail-call candidates.',
        'tailCallTargets':sorted({f"0x{i['nearTarget']:X}" for b in bodies for i in b['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in {n['address'] for fragment in bodies if fragment['ownerEntryVA']==b['ownerEntryVA'] for n in fragment['instructions']}}),
        'status':'static native inventory decoded; behavioral source validation is separate in renderstack-volume-property-recovery.json',
        'summary':{'types':len(declarations),'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies),
            'specializedCallWrappers':len(wrapper_decoded),'predicateAnyDependencyBodies':len(any_bodies)}}
    (ROOT/'evidence/renderstack-volume-property-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps(report['summary']))
    return report


if __name__=='__main__':collect()
