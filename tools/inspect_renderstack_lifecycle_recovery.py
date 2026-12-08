"""Rebind lifecycle native declarations, retained EH and actual managed behavior."""
import ast
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_lifecycle import collect, validate_fragments, bind_icall_caches
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_lifecycle import BODIES, SOURCES, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-lifecycle/VerifyRenderStackLifecycle.csproj'
DEPENDENCIES=['RenderStackStructure/Core/EmptyPresenter.cs','RenderStackStructure/Core/IPresenter.cs','RenderStackStructure/Data/CameraInfo.cs','RenderStackStructure/Data/CameraType.cs']
FIELD_ALIASES={'0x040018D6':('Changed','m_Changed')}


def shape(value):
    if isinstance(value,list):return[shape(v)for v in value]
    if isinstance(value,dict):return{k:shape(v)for k,v in value.items()if k not in {'token','body'}}
    return value


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Verification failed: '+str(log)+'\n'+result.stdout+result.stderr)
    return result.stdout

def readers(paths):
    pending=list(paths);found=set()
    while pending:
        p=pending.pop().resolve()
        if p in found:continue
        found.add(p)
        for node in ast.walk(ast.parse(p.read_text(encoding='utf-8-sig'))):
            names=[node.module]if isinstance(node,ast.ImportFrom)else[n.name for n in node.names]if isinstance(node,ast.Import)else[]
            for name in names:
                candidate=ROOT/'tools'/((name or '').split('.')[0]+'.py')
                if candidate.is_file()and candidate.resolve()not in found:pending.append(candidate)
    return sorted(found)

def type_name(contract):
    if contract['kind']=='GENERICINST':name=type_name(contract['definition'])+'<'+','.join(type_name(t)for t in contract['arguments'])+'>'
    elif contract['kind']=='SZARRAY':name=type_name(contract['element'])+'[]'
    elif 'declaringType'in contract:name=type_name(contract['declaringType'])+'/'+contract['name']
    elif 'name'in contract:name=(contract.get('namespace','')+'.'if contract.get('namespace')else '')+contract['name']
    else:raise ValueError('Unbound selected native type '+str(contract))
    return name+('&'if contract.get('byref')else '')

def contracts(out,native):
    template=ROOT/'tools/read_global_events_contracts.ps1';script=template.read_text(encoding='utf-8-sig')
    prefix=r'''function OriginalToken($value) {
    $tokens=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'} | ForEach-Object {
        $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object {$_.Argument.Value}
    })
    if($tokens.Count -ne 1) {throw 'Original TokenAttribute absent or ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($tokens[0],16))
}
'''
    script=script.replace('function Attrs($value) {',prefix+'function Attrs($value) {')
    old='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    new="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.Core.RenderStackInstance','RenderStackStructure.Core.RenderStackBehavior','RenderStackStructure.Core.RenderStackSetup') } | ForEach-Object {"
    if script.count(old)!=1:raise ValueError('Contract selection template changed')
    script=script.replace(old,new)
    for old,new in [
        ("name=$t.FullName;token=", "name=$t.FullName;originalToken=(OriginalToken $t);token="),
        ("parent=$t.BaseType.FullName;interfaces=", "packingSize=[int]$t.PackingSize;classSize=[int]$t.ClassSize;parent=$t.BaseType.FullName;interfaces="),
        ("implementationFlags=[int]$_.ImplAttributes;parameters=", "implementationFlags=[int]$_.ImplAttributes;overrides=@($_.Overrides | ForEach-Object FullName);returnFlags=[int]$_.MethodReturnType.Attributes;returnAttributes=(Attrs $_.MethodReturnType);parameters="),
        ("signature=$_.FullName;token=", "signature=$_.FullName;originalToken=(OriginalToken $_);token="),
        ("[ordered]@{name=$_.Name;type=$_.FieldType.FullName;flags=", "[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.FieldType.FullName;flags="),
        ("[ordered]@{name=$_.Name;type=$_.PropertyType.FullName;flags=", "[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.PropertyType.FullName;flags="),
        ("[ordered]@{name=$_.Name;type=$_.EventType.FullName;flags=", "[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.EventType.FullName;flags=")]:
        if script.count(old)!=1:raise ValueError('Contract annotation template changed')
        script=script.replace(old,new)
    helper=out/'read-contracts.ps1';helper.write_text(script,encoding='utf-8',newline='\n');target=out/'contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackLifecycle/Release/net9.0/GameAssembly.RenderStackLifecycle.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(target)],out/'contracts.log')
    original,recovered=json.loads(target.read_text(encoding='utf-8-sig'));counts=compare_contracts(original,recovered,native)
    return original,recovered,{'status':'passed',**counts,'retainedContracts':identity(target),'derivedReader':identity(helper),'readerTemplate':identity(template),
        'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'verifierAssembly':identity(assembly),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        'exactFieldIdentifierAliases':FIELD_ALIASES,
        'scope':'Exact original type/method/field/property/event tokens bind native metadata owners, signatures, flags, generic constraints and field offsets. Only original compiler-generated Changed backing field0x040018D6 uses retained legal source name m_Changed to avoid collision with its event; its token, owner, type, flags, offset and CompilerGenerated blob stay exact. No parameter flag repairs or declaration weakening. All other nonnavigation attributes retain exact constructor/blob values. Physical compiler tokens and body IL are excluded from declaration equality.'}


def range_guard(native):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(binary).hexdigest()!=native['binary']['sha256']or hashlib.sha256(metadata).hexdigest()!=native['metadata']['sha256']:raise ValueError('Original binary/metadata identity differs')
    for name in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings']:
        row=native[name]
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Retained native file identity differs')
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text());support=json.loads(Path(native['retainedSupportAnalysis']['path']).read_text())
    validate_fragments(bodies,{int(r['targetVA'],16)for r in native['externalTailTransfers']});validate_fragments(support)
    raw_count=0
    for row in bodies+support+native['ehNativeBodies']+native['noNormalReturnHelpers']+native['internalCallBindings']['nativeWrapperRegions']+native['dependencies']['nativeBodies']:
        raw=bytes.fromhex(row['bytesHex']);offset=row['fileOffset']
        if len(raw)!=int(row['endExclusive'],16)-int(row['va'],16)or binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=row['sha256']:raise ValueError('Native body byte range/hash differs')
        raw_count+=1
    for mapping in native['genericRegistrations']:
        for offset_key,hex_key in [('genericMappingFileOffset','genericMappingBytesHex'),('methodSpecFileOffset','methodSpecBytesHex'),('genericPointerFileOffset','genericPointerBytesHex')]:
            raw=bytes.fromhex(mapping[hex_key]);offset=mapping[offset_key]
            if binary[offset:offset+len(raw)]!=raw:raise ValueError('Original generic registration/spec/pointer range differs')
            raw_count+=1
    for eh in native['ehRecords']:
        for row in eh['rawRegions']:
            raw=bytes.fromhex(row['bytesHex']);offset=row['fileOffset']
            if binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=row['sha256']:raise ValueError('FH4 raw metadata range differs')
            raw_count+=1
    for declaration in native['declarations']:
        table=declaration['fieldOffsetTableEvidence'];raw=bytes.fromhex(table['registrationPointerBytesHex']);offset=table['registrationPointerFileOffset']
        if binary[offset:offset+8]!=raw:raise ValueError('Original field table registration differs')
        if'fileOffset'in table:
            raw=bytes.fromhex(table['bytesHex']);offset=table['fileOffset']
            if binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=table['sha256']:raise ValueError('Original field-offset bytes differ')
        for fragment in bodies:
            for mapping in fragment['mappings']:
                if'pointerFileOffset'in mapping and struct.unpack_from('<Q',binary,mapping['pointerFileOffset'])[0]!=int(mapping['nativeVA'],16):raise ValueError('Original method module pointer differs')
    for row in native['dependencies']['originalApis']:
        if struct.unpack_from('<Q',binary,row['pointerFileOffset'])[0]!=int(row['nativeVA'],16):raise ValueError('Original external wrapper module slot differs')
        raw_count+=1
    for row in native['metadataUsageSlots']+native['engineEnumLiterals']:
        if'metadataFileOffset'in row:
            raw=bytes.fromhex(row['bytesHex']);offset=row['metadataFileOffset']
            if metadata[offset:offset+len(raw)]!=raw:raise ValueError('Original literal/enum metadata range differs')
            raw_count+=1
        for offset_key,hex_key in [('usageFileOffset','usageBytesHex'),('methodSpecFileOffset','methodSpecBytesHex')]:
            if offset_key in row:
                raw=bytes.fromhex(row[hex_key]);offset=row[offset_key]
                if binary[offset:offset+len(raw)]!=raw:raise ValueError('Original metadata usage/spec range differs')
                raw_count+=1
    for context in native['genericContexts']:
        for row,keys in [(context,[('rangeFileOffset','rangeBytesHex')])]+[(entry,[('definitionFileOffset','definitionBytesHex'),('dataFileOffset','dataBytesHex')])for entry in context['entries']]:
            for offset_key,hex_key in keys:
                raw=bytes.fromhex(row[hex_key]);offset=row[offset_key]
                if binary[offset:offset+len(raw)]!=raw:raise ValueError('Original generic runtime-context range differs')
                raw_count+=1
    for row in native['internalCallBindings']['keys']:
        raw=bytes.fromhex(row['bytesHex']);offset=row['fileOffset']
        if binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=row['sha256']:raise ValueError('Original opaque ICALL key differs')
        raw_count+=1
    for row in native['dependencies']['runtimeDefaultObject']['literalRanges']:
        raw=bytes.fromhex(row['bytesHex']);offset=row['fileOffset']
        if binary[offset:offset+len(raw)]!=raw or raw!=row['value'].encode()+b'\0':raise ValueError('Original runtime default System.Object literal range differs')
        raw_count+=1
    return bodies,support,raw_count


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered)
    native_types={f"0x{t['token']:08X}":t for t in native['declarations']}
    if original['identity']!='RenderStack, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'or native['assemblyIdentity']['name']!='RenderStack':raise ValueError('Original assembly identity differs')
    if native['parameterDefaults']:raise ValueError('Unexpected lifecycle original default row')
    def signature(owner,m):return type_name(m['returnTypeContract'])+' '+owner['logicalTypeName']+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
    for record in (original,recovered):
        if len(record['types'])!=3:raise ValueError('Selected type inventory differs')
        seen_types=set()
        for t in record['types']:
            token=t['originalToken']
            if token not in native_types or token in seen_types:raise ValueError('Original type token inventory differs')
            seen_types.add(token);owner=native_types[token]
            if t['name']!=owner['logicalTypeName']or t['flags']!=owner['flags']or t['parent']!=type_name(owner['parentTypeContract']):raise ValueError('Native type token/name/parent/flags differs')
            expected={f"0x{m['token']:08X}":m for m in owner['methods']};seen=set()
            for m in t['methods']:
                token=m['originalToken']
                if token not in expected or token in seen:raise ValueError('Native method token inventory differs')
                seen.add(token);row=expected[token]
                if m['signature']!=signature(owner,row)or m['flags']!=row['flags']or m['implementationFlags']!=row['iflags']or m['overrides']:raise ValueError('Native method token/owner/signature/flags differs: '+token)
                if m['returnFlags']!=0 or m['returnAttributes']:raise ValueError('Unexpected lifecycle return attributes')
                if len(m['parameters'])!=len(row['parameters']):raise ValueError('Native parameter count differs')
                for p,np in zip(m['parameters'],row['parameters']):
                    if p['name']!=np['name']or p['type']!=type_name(np['typeContract'])or p['flags']!=int(np['typeContract']['attrs'],16)or p['hasConstant']:raise ValueError('Native parameter name/type/flags/default differs')
                if len(m['genericParameters'])!=len(row['genericParameters']):raise ValueError('Native generic count differs')
                for gp,ngp in zip(m['genericParameters'],row['genericParameters']):
                    if gp['name']!=ngp['name']or gp['flags']!=ngp['flags']or gp['constraints']!=[type_name(c)for c in ngp['constraints']]:raise ValueError('Native generic flags/constraints differs')
            if seen!=set(expected):raise ValueError('Native method inventory incomplete')
            expected={f"0x{f['token']:08X}":f for f in owner['fields']};seen=set()
            for f in t['fields']:
                token=f['originalToken']
                if token not in expected or token in seen:raise ValueError('Native field token inventory differs')
                seen.add(token);row=expected[token]
                expected_name=FIELD_ALIASES[token][record is recovered]if token in FIELD_ALIASES else row['name']
                if f['name']!=expected_name or f['type']!=type_name(row['typeContract'])or f['flags']!=int(row['typeContract']['attrs'],16)or f['hasConstant']:raise ValueError('Native field token/name/type/flags differs')
                if token in FIELD_ALIASES:f['name']=FIELD_ALIASES[token][1]
            if seen!=set(expected):raise ValueError('Native field inventory incomplete')
            for group,accessors in [('properties',['get','set']),('events',['add','remove','raise'])]:
                expected={f"0x{p['token']:08X}":p for p in owner[group]};seen=set()
                for p in t[group]:
                    token=p['originalToken']
                    if token not in expected or token in seen:raise ValueError('Native '+group+' token inventory differs')
                    seen.add(token);row=expected[token]
                    if p['name']!=row['name']or p['flags']!=row.get('attrs',0):raise ValueError('Native '+group+' owner/name/flags differs')
                    for accessor in accessors:
                        index=row[accessor];expected_signature=signature(owner,owner['methods'][index])if index>=0 else None
                        if p[accessor]!=expected_signature:raise ValueError('Native '+group+' accessor binding differs')
                    expected_type=type_name(owner['methods'][row['get']]['returnTypeContract'])if group=='properties'else type_name(row['typeContract'])
                    if p['type']!=expected_type:raise ValueError('Native '+group+' type differs')
                if seen!=set(expected):raise ValueError('Native '+group+' inventory incomplete')
        record['types'].sort(key=lambda t:t['originalToken'])
        for t in record['types']:
            for key in ['methods','fields','properties','events']:t[key].sort(key=lambda m:m['originalToken'])
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('Strict original/source declaration equality differs')
    return {'types':3,'methods':36,'fields':6,'properties':4,'events':1}


def validate_source(native,texts):
    for rid,(name,expected)in BODIES.items():
        token=0x06000000|rid;text=texts[name];a,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[a:start])
        entries={int(b['ownerEntryVA'],16)-0x180000000 for b in native['nativeBodies']if method['methodIndex']in b['methodIndices']}
        if method['genericContainerIndex']<0:
            if not rva or int(rva[1],16)not in entries:raise ValueError('Original source Address/native entry differs')
        elif rva:raise ValueError('Invented generic Address annotation')
        if [l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']or normalized('\n'.join(lines[2:]))!=normalized(expected):raise ValueError('Reviewed source/provenance differs: '+hex(token))
    text=texts['RenderStackSetup'];_,start,end=member_body(text,0x06001971);lines=text[start+1:end-1].strip().splitlines()
    if [l.strip()for l in lines[:2]]!=['// Reimplemented token=0x06001971 nativeRVA=0x710A10.','// Evidence: evidence/renderstack-leaf-accessors-recovery.json.']or normalized('\n'.join(lines[2:]))!=normalized('return this._profile;'):raise ValueError('Retained setup leaf changed')
    for name,text in texts.items():
        owner=next(t for t in native['declarations']if t['name']==name)
        expected={f"0x{f['token']:08X}":FIELD_ALIASES.get(f"0x{f['token']:08X}",(f['name'],f['name']))[1]for f in owner['fields']}
        if source_fields(text)!=expected:raise ValueError('Source field token/name binding differs')
        for f in owner['fields']:
            match=re.search(r'\[Token\(Token = "0x'+format(f['token'],'X')+r'"\)\]([\s\S]*?)(?=\[Token\(|$)',text)
            offset=re.search(r'FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)',match[1])if match else None
            if not offset or int(offset[1],16)!=f['nativeOffset']:raise ValueError('Source field offset differs from native registration')
        if 'UNRECOVERED IL2CPP BODY'in text:raise ValueError('Concrete source body unresolved')


def native_contracts(native,bodies):
    if native['summary']!={'types':3,'methods':36,'fields':6,'ehMethods':3,'genericMappings':4,'nativeEntryBodies':33,'nativeFragmentRanges':58}:raise ValueError('Native lifecycle inventory differs')
    usages={r['va']:r for r in native['metadataUsageSlots']}
    for va,namespace,name in [('0x1872FEB68','System','Exception'),('0x1872F7BF8','UnityEngine','Object')]:
        contract=usages[va]['type']
        if(contract['namespace'],contract['name'])!=(namespace,name):raise ValueError('Original EH/liveness type binding differs')
    runtime_object=native['dependencies']['runtimeDefaultObject']
    if(runtime_object['namespace'],runtime_object['name'],runtime_object['defaultSlotVA'])!=('System','Object','0x1875E0230'):raise ValueError('Original catch-all runtime object class identity differs')
    runtime_header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-class-internals.h').read_text()
    runtime_source=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\vm\Runtime.cpp').read_text()
    if not re.search(r'typedef struct Il2CppDefaults\s*\{\s*Il2CppImage \*corlib;\s*Il2CppImage \*corlib_gen;\s*Il2CppClass \*object_class;',runtime_header)or 'DEFAULTS_INIT(object_class, "System", "Object");'not in runtime_source:raise ValueError('Installed runtime default-class structural interpretation differs')
    find=usages['0x1872C4348']
    if find['method']['methodIndex']!=152786 or [(a.get('namespace'),a.get('name'))for a in find['methodArguments']]!=[('RenderStackStructure.Volumes','RenderStackVolume')]:raise ValueError('Scene generic argument owner differs')
    expected_generics={'0x06001948':('GetImageEffect',124270),'0x06001949':('GetFeature',124268),'0x06001962':('GetFeature',124268),'0x06001965':('GetImageEffect',124270)}
    if {r['originalToken']for r in native['genericContexts']}!=set(expected_generics):raise ValueError('Generic runtime-context inventory differs')
    for context in native['genericContexts']:
        entries=context['entries'];name,index=expected_generics[context['originalToken']]
        if [e['kind']for e in entries]!=[2,3]or entries[1]['method']['methodIndex']!=index or entries[1]['method']['method']!=name or entries[1]['method']['type']!='RenderStack':raise ValueError('Generic forwarding runtime-context association differs')
    eh={r['entryVA']:r for r in native['ehRecords']}
    if set(eh)!={'0x184A81FB0','0x184A82310','0x184A82B30'}:raise ValueError('Lifecycle EH owner inventory differs')
    expected_states={
        '0x184A81FB0':[('0x184A81FD9',-1),('0x184A82142',0),('0x184A82181',-1),('0x184A82244',0),('0x184A82255',-1)],
        '0x184A82310':[('0x184A82324',-1),('0x184A823E8',2),('0x184A823F7',-1),('0x184A82405',1),('0x184A82428',-1)],
        '0x184A82B30':[('0x184A82B44',-1),('0x184A82B78',0),('0x184A82B84',-1)]}
    for entry,states in expected_states.items():
        if [(s['va'],s['state'])for s in eh[entry]['instructionStates']]!=states:raise ValueError('Lifecycle cleanup/catch IP-state boundaries differ')
    if eh['0x184A82310']['unwindEntries'][0]!={'nextOffset':1,'kind':1,'actionVA':'0x180548820','objectFrameOffset':56}:raise ValueError('Dispose captured-instance cleanup action differs')
    catches={r['va']:r for r in native['ehNativeBodies']}
    for entry,key in [('0x185A9EB30',0x1875E0230),('0x185A4D1B0',0x1872FEB68),('0x185A5E110',0x1872FEB68)]:
        instructions=catches[entry]['instructions']
        if not any(i.get('memoryAddress')==key for i in instructions)or not any(i.get('nearTarget')==0x1805D7F90 for i in instructions):raise ValueError('Original managed catch filter/type association differs')
    all_bodies=bodies+[{'ownerEntryVA':b['va'],**b}for b in native['ehNativeBodies']]+native['dependencies']['nativeBodies']
    caches=bind_icall_caches(all_bodies,native['internalCallBindings'])
    if caches!=native['internalCallCacheBindings']or len(caches)!=1:raise ValueError('Exact original ICALL cache/resolver association differs')
    key=native['internalCallBindings']['keys'][0]
    if key['va']!='0x185C82500'or not any(m['declaringType']=='UnityEngine.Object'and m['method']=='FindObjectsByType'and len(m['parameters'])==3 for match in key['registeredWrapperMatches']for m in match['methods']):raise ValueError('Opaque scene ICALL lacks its original canonical API')
    return {'status':'passed','genericForwards':4,'fh4Owners':3,'opaqueSceneIcallKeys':1,'cacheResolverSites':sum(len(r['selectedCallerLookupSites'])for r in caches),
        'scope':'Exact original scene enumeration generic/enum operands, four forwarded RGCTX targets, managed exception filter types, cleanup IP-state boundaries and captured-instance unwind action; canonical scene API and matching original wrapper/cache/resolver association.'}


def negatives(original,recovered,native,texts,bodies):
    passed=[]
    def rejects(label,fn):
        try:fn()
        except(ValueError,KeyError,IndexError):passed.append(label);return
        raise ValueError('Negative guard accepted '+label)
    def method(record,token):return next(m for t in record['types']for m in t['methods']if m['originalToken']==token)
    def owner(record,name):return next(t for t in record['types']if t['name'].endswith('.'+name))
    changes=[
        ('type BeforeFieldInit flag',lambda r:owner(r,'RenderStackInstance').__setitem__('flags',owner(r,'RenderStackInstance')['flags']^0x100000)),
        ('override method flags',lambda r:method(r,'0x0600194E').__setitem__('flags',method(r,'0x0600194E')['flags']^0x40)),
        ('method logical token association',lambda r:method(r,'0x06001957').__setitem__('originalToken','0x06001958')),
        ('generic reference constraint',lambda r:method(r,'0x06001962')['genericParameters'][0].__setitem__('flags',0)),
        ('generic interface constraint',lambda r:method(r,'0x06001962')['genericParameters'][0].__setitem__('constraints',[])),
        ('parameter name',lambda r:method(r,'0x06001957')['parameters'][0].__setitem__('name','other')),
        ('parameter optional/default flags',lambda r:method(r,'0x06001957')['parameters'][0].__setitem__('flags',0x1010)),
        ('field logical token association',lambda r:owner(r,'RenderStackInstance')['fields'][0].__setitem__('originalToken','0x040018D6')),
        ('backing field exact alias',lambda r:owner(r,'RenderStackInstance')['fields'][1].__setitem__('name','Changed')),
        ('property token association',lambda r:owner(r,'RenderStackInstance')['properties'][0].__setitem__('originalToken','0x17000933')),
        ('event token association',lambda r:owner(r,'RenderStackInstance')['events'][0].__setitem__('originalToken','0x14000020')),
        ('return attributes',lambda r:method(r,'0x06001957').__setitem__('returnFlags',1)),
    ]
    for label,change in changes:
        changed=copy.deepcopy(recovered);change(changed);rejects(label,lambda:compare_contracts(original,changed,native))
    for label,name,before,after in [
        ('source native RVA','RenderStackInstance','RVA = "0x4A81FB0"','RVA = "0x4A82310"'),
        ('source native field offset','RenderStackBehavior','Offset = "0x28"','Offset = "0x20"'),
        ('state publication order','RenderStackInstance','_instance = renderStack;','_instance = null;'),
        ('captured disposal target','RenderStackInstance','current.Dispose();','_instance.Dispose();'),
        ('scene sort operand','RenderStackInstance','FindObjectsSortMode.InstanceID','FindObjectsSortMode.None'),
        ('raw event CAS identity','RenderStackInstance','!ReferenceEquals(current, previous)','current != previous'),
    ]:
        changed=dict(texts);changed[name]=changed[name].replace(before,after);rejects(label,lambda:validate_source(native,changed))
    changed=dict(texts);changed['RenderStackBehavior']=changed['RenderStackBehavior'].replace('0x40018D2','FIELD_SWAP').replace('0x40018D3','0x40018D2').replace('FIELD_SWAP','0x40018D3');rejects('source field token swap',lambda:validate_source(native,changed))
    changed=copy.deepcopy(native);changed['ehRecords'][0]['instructionStates'][1]['state']=-1;rejects('initialization EH boundary',lambda:native_contracts(changed,bodies))
    changed=copy.deepcopy(native);changed['genericContexts'][0]['entries'][1]['method']['methodIndex']=0;rejects('generic runtime-context owner',lambda:native_contracts(changed,bodies))
    changed=copy.deepcopy(native);changed['internalCallCacheBindings'][0]['matchedCacheVA']='0x0';rejects('ICALL matched cache identity',lambda:native_contracts(changed,bodies))
    changed=copy.deepcopy(bodies);next(b for b in changed if len(b['instructions'])>1)['instructions'].pop(0)
    rejects('missing reachable CFG instruction',lambda:validate_fragments(changed,{int(r['targetVA'],16)for r in native['externalTailTransfers']}))
    changed=copy.deepcopy(native);changed['ehNativeBodies'][0]['bytesHex']='00'+changed['ehNativeBodies'][0]['bytesHex'][2:];rejects('raw native range byte drift',lambda:range_guard(changed))
    return {'status':'passed','guards':passed,'scope':'Independent fresh in-memory copies; no source, native file or retained file mutation.'}


def main():
    out=ROOT/'out/renderstack-lifecycle/final';out.mkdir(parents=True,exist_ok=True)
    inputs=readers([Path(__file__),ROOT/'tools/inspect_renderstack_lifecycle.py',ROOT/'tools/recover_renderstack_lifecycle.py'])
    inputs+=[ROOT/PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',
        ROOT/'evidence/registration-feasibility.json',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs+=[header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'vm/Runtime.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h']
    inputs+=[ROOT/'src/RenderStack'/name for name in list(SOURCES.values())+DEPENDENCIES]
    inputs+=[p for p in (ROOT/'tools/verify-renderstack-lifecycle').glob('*')if p.is_file()]
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs+=[ROOT/'out/animation-reference-inputs/reference-provenance.json'];inputs=list(dict.fromkeys(p.resolve()for p in inputs));before=[identity(p)for p in inputs]
    native=collect();native_id=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native['retainedNativeAnalysis'],native['retainedSupportAnalysis'],native['retainedCallBindings']]
    generated+=[r['decoderHelper']for r in native['ehRecords']]+[r['decoder']for r in native['noNormalReturnHelpers']]
    bodies,support,raw_count=range_guard(native);native_checks=native_contracts(native,bodies)
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};validate_source(native,texts)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config],log);match=re.search(r'^RENDERSTACK_LIFECYCLE_OK checks=(\d+)$',output,re.M)
        if not match:raise ValueError('Actual-source lifecycle marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    original,recovered,contract=contracts(out,native);guards=negatives(original,recovered,native,texts,bodies)
    methods=[]
    for rid,(name,body)in BODIES.items():
        token=0x06000000|rid;declaration=next(t for t in native['declarations']if any(m['token']==token for m in t['methods']));m=next(m for m in declaration['methods']if m['token']==token)
        ranges=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(mapping['methodDefinitionIndex']==m['methodIndex']for mapping in b['mappings'])]
        if not ranges:raise ValueError('Native module/generic body binding absent')
        methods.append({'originalToken':f'0x{token:08X}','dummyToken':f'0x{token:08X}','methodIndex':m['methodIndex'],'typeDefinitionIndex':declaration['typeDefinitionIndex'],
            'declaringType':declaration['logicalTypeName'],'method':m['name'],'sourceFile':SOURCES[name],'nativeRvas':sorted({r['rva']for r in ranges}),'nativeBodies':ranges,
            'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=33:raise ValueError('Recovery body count differs')
    reviewed=[{'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCES[t['name']],
        'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}for t in native['declarations']if t['token']in {0x020003C3,0x020003C4}]
    for row in before+generated+[native_id,contract['retainedContracts'],contract['derivedReader'],contract['verifierAssembly']]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Input changed during lifecycle verification: '+row['path'])
    range_guard(native)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified',
        'scope':'33 new instance/behavior/setup lifecycle bodies. Two complete concrete types; Setup prior Profile leaf and two abstract declarations preserved independently. No abstract/interface body promotion.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':identity(Path(__file__)),
        'methods':methods,'sourceFiles':[{'sourceFile':name,'sha256':identity(ROOT/'src/RenderStack'/name)['sha256']}for name in SOURCES.values()],
        'reviewedTypes':reviewed,'counts':{'newMethods':33,'completeTypes':2,'declarationTypes':3,'declarationMethods':36,'fields':6,'properties':4,'events':1,
            'genericRegistrations':4,'nativeEntries':33,'nativeFragments':58,'fh4Methods':3,'unknownSelectedConcreteBodies':0},
        'contractComparison':contract,'nativeContracts':native_checks,'mutationGuards':guards,'currentRawRangesChecked':raw_count,'generatedInputs':generated,
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,
            'fixtureBoundary':'Actual Instance, Behavior, Setup, EmptyPresenter, CameraInfo, CameraType and IPresenter sources execute. Root RenderStack/CameraRenderer and feature/effect identities, volume Register/Update, Unity scene enumeration, object liveness/base types and Debug.LogException are explicit recording/failure boundaries. No original native, engine, client or GPU code executes.'},
        'verificationInputConsistency':'All permanent Python reader closure, sources/fixtures/project/props, original PE/metadata/registration/DummyDLL/Cecil/Iced/headers, annotation and contract/reference preparation inputs are hashed before collection and rechecked after Debug/Release, independent declarations and negative controls. Fresh decoder/retained analysis and original native/FH4/field/module/generic/usage/literal/enum/ICALL byte ranges are rebound before and after checks.',
        'limitations':['No original native/client/GPU/engine execution or whole-runtime compatibility claim.',
            'Root stack rendering, camera lookup/settings internals, volume algorithms and Unity scene discovery/logging/liveness remain explicit recording fixture boundaries; independent focused proofs recover other slices. This verifier establishes the lifecycle caller ordering, argument identities, publication and selected failure effects.',
            'Managed exception catch/rethrow/finally follows original FH4 normal managed paths. IL2CPP native-thread-abort and foreign native exception machinery remain runtime boundaries; stack-holder and cleanup primitives are retained without executing them.',
            'Actual host .NET delegate/Interlocked operations test observed reference-identity compare/exchange loops; arbitrary native/runtime scheduling and allocation failures are not equated.',
            'The original compiler-generated event field Changed uses the prior legal source alias m_Changed, bound narrowly by token0x040018D6; every other declaration identifier, flag, default and attribute remains exact.',
            'Setup remains abstract and its two abstract methods are retained. Whole-type claims cover Instance and Behavior only; its old Profile leaf is not duplicated among new promotions.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'output':PROOF,'newMethods':33,'completeTypes':2,'checksPerConfiguration':runs[0]['checks'],'mutationGuards':len(guards['guards']),'rawRanges':raw_count,'status':'passed'}))


if __name__=='__main__':main()
