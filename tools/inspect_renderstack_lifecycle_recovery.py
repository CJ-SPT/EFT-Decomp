"""Static recovery data and helpers for RenderStack lifecycle."""
import ast
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_lifecycle import validate_fragments, bind_icall_caches
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_lifecycle import BODIES, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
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
