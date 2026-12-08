"""Rebind TAA/jitter native evidence and actual source with strict declarations."""
import ast
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_taa import collect,validate_fragments,bind_icall_caches,CANONICAL_ICALLS
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_taa import BODIES,SOURCES,INITIALIZERS,SETTINGS,NATIVE,PROOF
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-taa/VerifyRenderStackTaa.csproj'
DEPENDENCIES=['RenderStackStructure/IAntialiasing.cs','RenderStackStructure/AntialiasingSettings.cs','RenderStackStructure/Utils/TargetPool.cs']
FIELD_ALIASES={'0x04001835':('<Jitter>k__BackingField','Jitter__BackingField'),'0x04001836':('<JitterPixelSpace>k__BackingField','JitterPixelSpace__BackingField')}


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
    if($tokens.Count -eq 0) {return $null}
    if($tokens.Count -ne 1) {throw 'Original TokenAttribute absent or ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($tokens[0],16))
}
'''
    script=script.replace('function Attrs($value) {',prefix+'function Attrs($value) {')
    old='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    new="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.TAA.JitterMath','RenderStackStructure.TAA.TemporalAntialiasing','RenderStackStructure.TAA.TemporalAntialiasing/Pass','RenderStackStructure.TAA.TemporalAntialiasingSettings') } | ForEach-Object {"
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
    assembly=ROOT/'out/managed/VerifyRenderStackTaa/Release/net9.0/GameAssembly.RenderStackTaa.Verification.dll'
    assembly_id=identity(assembly);helper_id=identity(helper)
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(target)],out/'contracts.log')
    target_id=identity(target);original,recovered=json.loads(target.read_text(encoding='utf-8-sig'));counts=compare_contracts(original,recovered,native)
    for row in [assembly_id,helper_id,target_id]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Cecil inspection input/output changed: '+row['path'])
    return original,recovered,{'status':'passed',**counts,'retainedContracts':target_id,'derivedReader':helper_id,'readerTemplate':identity(template),
        'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'verifierAssembly':assembly_id,'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        'exactFieldIdentifierAliases':FIELD_ALIASES,'scope':'Complete original native/Cecil/source logical identities, names/signatures, type/member/parameter/return flags, attributes/defaults, properties/interfaces and field layouts. Only two original backing-field legal aliases, the implicit cctor token and compiler enum value field are narrowly normalized after independent native/IL guards.'}


def initializer_guards(record):
    owner=next(t for t in record['types']if t['originalToken']=='0x02000394')
    method=next(m for m in owner['methods']if'::.cctor()'in m['signature'])
    if method['originalToken']is not None:raise ValueError('Implicit initializer unexpectedly has a source TokenAttribute')
    code=[re.sub(r'^IL_[0-9a-fA-F]+: ','',s)for s in method['body']]
    expected=[]
    for name,expression in INITIALIZERS.items():
        literal=re.search(r'"([^"]+)"',expression)[1]
        expected += ['ldstr "'+literal+'"','call System.Int32 UnityEngine.Shader::PropertyToID(System.String)','stsfld System.Int32 RenderStackStructure.TAA.TemporalAntialiasing::'+name]
    if code!=expected+['ret']:raise ValueError('Exact implicit initializer operation/operand/order differs')
    method['originalToken']='0x06001836'
    enum=next(t for t in record['types']if t['originalToken']=='0x02000395')
    value=next(f for f in enum['fields']if f['name']=='value__')
    if value['originalToken']is not None or value['flags']!=0x606 or value['type']!='System.Int32':raise ValueError('Compiler enum value field representation differs')
    value['originalToken']='0x0400184B'
    settings=next(t for t in record['types']if t['originalToken']=='0x02000396')
    ctor=next(m for m in settings['methods']if m['originalToken']=='0x0600183F')
    code=[re.sub(r'^IL_[0-9a-fA-F]+: ','',s)for s in ctor['body']]
    if len(code)!=15:raise ValueError('Settings initializer operation count differs')
    for index,(name,literal)in enumerate(SETTINGS.items()):
        load,number,store=code[index*3:index*3+3]
        if load!='ldarg.0'or not number.startswith('ldc.r4 ')or struct.pack('<f',float(number[7:]))!=struct.pack('<f',float(literal[:-1]))or store!='stfld System.Single RenderStackStructure.TAA.TemporalAntialiasingSettings::'+name:raise ValueError('Settings field default before base differs')
    if code[-3:]!=['ldarg.0','call System.Void RenderStackStructure.AntialiasingSettings::.ctor()','ret']:raise ValueError('Settings defaults/base constructor order differs')


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered);initializer_guards(recovered)
    if original['identity']!='RenderStack, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null':raise ValueError('Original assembly identity differs')
    by_token={f"0x{t['token']:08X}":t for t in native['declarations']}
    def signature(t,m):return type_name(m['returnTypeContract'])+' '+t['logicalTypeName']+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
    for record in [original,recovered]:
        if len(record['types'])!=4 or len({t['originalToken']for t in record['types']})!=4:raise ValueError('Type token inventory differs')
        for t in record['types']:
            n=by_token[t['originalToken']]
            enum=bool(n['bitfield']&2)
            if enum and(n['token']!=0x02000395 or type_name(n['parentTypeContract'])!='System.Int32'or n['fields'][0]['name']!='value__'or type_name(n['fields'][0]['typeContract'])!='System.Int32'):raise ValueError('Original enum underlying-type/runtime-parent rule differs')
            parent='System.Enum'if enum else type_name(n['parentTypeContract'])
            if t['name']!=n['logicalTypeName']or t['flags']!=n['flags']or t['parent']!=parent or t['interfaces']!=[type_name(v)for v in n['interfaceTypeContracts']]or t['genericParameters']or n['genericContainerIndex']!=-1:raise ValueError('Native type identity/parent/interface/flags differ')
            methods={f"0x{m['token']:08X}":m for m in n['methods']}
            if len(t['methods'])!=len(methods)or len({m['originalToken']for m in t['methods']})!=len(methods):raise ValueError('Method token inventory differs')
            for m in t['methods']:
                row=methods[m['originalToken']]
                if row['declaringType']!=n['typeDefinitionIndex']or row['genericContainerIndex']!=-1 or row['genericParameters']or row['genericContainer']is not None:raise ValueError('Native method owner/generic container differs')
                if m['signature']!=signature(n,row)or m['flags']!=row['flags']or m['implementationFlags']!=row['iflags']or m['genericParameters']or m['overrides']or m['returnFlags']!=0 or m['returnAttributes']:raise ValueError('Native method token/owner/signature/flags differs')
                if len(m['parameters'])!=len(row['parameters']):raise ValueError('Parameter count differs')
                for p,np in zip(m['parameters'],row['parameters']):
                    if p['name']!=np['name']or p['type']!=type_name(np['typeContract'])or p['flags']!=int(np['typeContract']['attrs'],16)or p['hasConstant']:raise ValueError('Native parameter flags/default/signature differs')
            fields={f"0x{f['token']:08X}":f for f in n['fields']}
            if len(t['fields'])!=len(fields)or len({f['originalToken']for f in t['fields']})!=len(fields):raise ValueError('Field token inventory differs')
            for f in t['fields']:
                token=f['originalToken'];row=fields[token];name=FIELD_ALIASES[token][record is recovered]if token in FIELD_ALIASES else row['name']
                if f['name']!=name or f['type']!=type_name(row['typeContract'])or f['flags']!=int(row['typeContract']['attrs'],16)or f['hasConstant']!=('default'in row)or f['constant']!=row.get('default',{}).get('value'):raise ValueError('Native field identity/flags/default differs')
                f['name']=row['name']
            properties={f"0x{p['token']:08X}":p for p in n['properties']};seen=set()
            for p in t['properties']:
                token=p['originalToken']
                if token in seen:raise ValueError('Duplicate property token')
                seen.add(token);row=properties[token]
                if p['name']!=row['name']or p['type']!=type_name(row['typeContract'])or p['flags']!=row['attrs']:raise ValueError('Native property identity/type differs')
                for role,key in [('get','getterToken'),('set','setterToken')]:
                    target=next((m for m in n['methods']if m['token']==row[key]),None)
                    if p[role]!=(signature(n,target)if target else None):raise ValueError('Native property accessor differs')
            if seen!=set(properties)or t['events']or n['events']:raise ValueError('Property/event inventory differs')
        record['types'].sort(key=lambda t:t['originalToken'])
        for t in record['types']:
            for key in ['methods','fields','properties','events']:t[key].sort(key=lambda r:r['originalToken'])
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('Strict original/source declarations differ')
    return {'types':4,'methods':31,'fields':36,'properties':10,'events':0}


def validate_source(native,texts):
    for rid,(name,expected)in BODIES.items():
        if rid==0x1836:continue
        token=0x06000000|rid;text=texts[name];a,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[a:start]);m=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        entries={int(b['ownerEntryVA'],16)-0x180000000 for b in native['nativeBodies']if m['methodIndex']in b['methodIndices']}
        if not rva or int(rva[1],16)not in entries:raise ValueError('Source RVA/native body association differs')
        if [l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']or normalized('\n'.join(lines[2:]))!=normalized(expected):raise ValueError('Reviewed source body/provenance differs')
    leaf_names=['_jitterSpread','_sharpness','_stationaryBlending','_motionBlending','_shader','_injectionPoint','_copyShader']
    for token,field in zip(range(0x06001837,0x0600183E),leaf_names):
        text=texts['TemporalAntialiasingSettings'];a,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines();rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[a:start])[1]
        if [l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X} nativeRVA={rva}.','// Evidence: evidence/renderstack-leaf-accessors-recovery.json.']or normalized('\n'.join(lines[2:]))!=normalized('return this.'+field+';'):raise ValueError('Prior settings leaf changed')
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        if int(rva,16)not in{int(b['ownerEntryVA'],16)-0x180000000 for b in native['nativeBodies']if method['methodIndex']in b['methodIndices']}:raise ValueError('Prior leaf source RVA/native entry differs')
    for name,text in texts.items():
        owner=next(t for t in native['declarations']if t['name']==name)
        fields={f"0x{f['token']:08X}":FIELD_ALIASES.get(f"0x{f['token']:08X}",(f['name'],f['name']))[1]for f in owner['fields']}
        if source_fields(text)!=fields:raise ValueError('Source field token/name differs')
        for f in owner['fields']:
            if 'default'in f:continue
            part=re.search(r'\[Token\(Token = "0x'+format(f['token'],'X')+r'"\)\]([\s\S]*?)(?=\[Token\(|$)',text)
            offset=re.search(r'FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)',part[1])if part else None
            if not offset or int(offset[1],16)!=f['nativeOffset']:raise ValueError('Native field offset/source annotation differs')
        if 'UNRECOVERED IL2CPP BODY'in text:raise ValueError('Selected concrete source remains unresolved')
    text=texts['TemporalAntialiasing']
    for name,expression in INITIALIZERS.items():
        if text.count('private static readonly int '+name+' = '+expression+';')!=1:raise ValueError('Shader initializer source differs')
    if text.count('// Original initializer token=0x06001836 nativeRVA=0x4A74AB0; field initializers preserve BeforeFieldInit.')!=1 or 'static TemporalAntialiasing()'in text:raise ValueError('Implicit initializer source representation differs')
    if 'private readonly RenderTargetIdentifier[] _renderResults = new RenderTargetIdentifier[2];'not in text or 'private bool _doResetHistory = true;'not in text:raise ValueError('Instance initializer source differs')
    for name,value in SETTINGS.items():
        if 'private float '+name+' = '+value+';'not in texts['TemporalAntialiasingSettings']:raise ValueError('Settings default source differs')
    for token,name in [(0x400184C,'SolverDilate'),(0x400184D,'SolverNoDilate')]:
        if not re.search(r'\[Token\(Token = "0x'+format(token,'X')+r'"\)\]\s*'+name+r'\s*,',text):raise ValueError('Pass enum source token/name differs')


def range_guard(native):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(binary).hexdigest()!=native['binary']['sha256']or hashlib.sha256(metadata).hexdigest()!=native['metadata']['sha256']:raise ValueError('Original PE/metadata identity differs')
    for key in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']:
        if identity(Path(native[key]['path']))['sha256']!=native[key]['sha256']:raise ValueError('Retained analysis identity differs')
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text());support=json.loads(Path(native['retainedSupportAnalysis']['path']).read_text());eh=json.loads(Path(native['retainedExceptionAnalysis']['path']).read_text())
    validate_fragments(bodies,{int(r['targetVA'],16)for r in native['externalTailTransfers']});validate_fragments(support)
    count=0
    def check(row,data,offset='fileOffset',raw='bytesHex'):
        nonlocal count
        value=bytes.fromhex(row[raw]);position=row[offset]
        if data[position:position+len(value)]!=value or('sha256'in row and hashlib.sha256(value).hexdigest()!=row['sha256']):raise ValueError('Original raw byte range/hash differs')
        count+=1
    for row in bodies+support+eh+[native['noNormalReturnHelper']]+native['internalCallBindings']['nativeWrapperRegions']+native['mathDependencies']['nativeBodies']:
        if len(bytes.fromhex(row['bytesHex']))!=int(row['endExclusive'],16)-int(row['va'],16):raise ValueError('Native byte range bound differs')
        check(row,binary)
    for row in native['selectedDataConstants']+native['internalCallBindings']['keys']+native['mathDependencies']['roundingConstants']:check(row,binary)
    for row in native['mathDependencies']['originalApis']:check(row,binary,'pointerFileOffset','pointerBytesHex')
    for t in native['declarations']:
        row=t['fieldOffsetTableEvidence'];check(row,binary)
        check({'fileOffset':row['registrationPointerFileOffset'],'bytesHex':row['registrationPointerBytesHex']},binary)
        for f in t['fields']:
            if'default'in f:check(f['default'],metadata,'metadataFileOffset','rawBytes')
    for group in native['engineEnumLiterals']:
        for row in group['values']:check(row,metadata,'metadataFileOffset','rawBytes')
    for row in native['metadataUsageSlots']:
        if'metadataFileOffset'in row:check(row,metadata,'metadataFileOffset','bytesHex')
    pointers={}
    for b in bodies:
        for m in b['mappings']:
            if'pointerFileOffset'in m:pointers[m['pointerFileOffset']]=int(m['nativeVA'],16)
    for key in native['internalCallBindings']['keys']:
        for wrapper in key['registeredWrapperMatches']:
            for m in wrapper['methods']:pointers[m['pointerFileOffset']]=int(wrapper['registeredEntryVA'],16)
    for offset,value in pointers.items():
        if struct.unpack_from('<Q',binary,offset)[0]!=value:raise ValueError('Original module pointer differs')
        count+=1
    return bodies,support,count


def native_contracts(native,bodies):
    if native['summary']!={'types':4,'methods':31,'fields':36,'genericMappings':0,'nativeEntryBodies':31,'nativeFragmentRanges':33}or native['exceptionContracts']or native['parameterDefaults']:raise ValueError('Exact TAA native/EH/default inventory differs')
    keys=native['internalCallBindings']['keys']
    if {int(k['va'],16)for k in keys}!=set(CANONICAL_ICALLS):raise ValueError('Native ICALL inventory differs')
    sites=bind_icall_caches(bodies,native['internalCallBindings'])
    if sites!=native['internalCallCacheBindings']:raise ValueError('Exact cache/alias/resolver/dispatch association differs')
    for key in keys:
        expected=CANONICAL_ICALLS[int(key['va'],16)];api=key['canonicalOriginalApi'];wrapper=key['canonicalWrapperEntryVA']
        if(api['declaringType'],api['method'])!=expected:raise ValueError('Canonical original ICALL API differs')
        row=next(s for s in sites if s['lookupStringVA']==key['va'])
        if not any(s['ownerEntryVA']==wrapper for s in row['registeredWrapperLookupSites']):raise ValueError('Canonical API lacks exact cache/resolver path')
    cctor=next(b for b in bodies if b['ownerEntryVA']=='0x184A74AB0')
    usages={int(u['va'],16):u for u in native['metadataUsageSlots']};seen=[];code=cctor['instructions']
    for index,i in enumerate(code):
        if i.get('nearTarget')!=0x1854BF930:continue
        literal=next((usages[j['memoryAddress']]['literal']for j in reversed(code[:index])if j.get('memoryAddress')in usages and'literal'in usages[j['memoryAddress']]),None)
        store=next((j for j in code[index+1:index+6]if re.fullmatch(r'mov \[rdx(?:\+[0-9A-F]+h?)?\],eax',j['text'])),None)
        if not store:raise ValueError('Native shader ID publication differs')
        offset=re.search(r'\+([0-9A-F]+)h?',store['text']);seen.append((literal,int(offset[1],16)if offset else 0))
    if seen!=[(re.search(r'"([^"]+)"',expression)[1],index*4)for index,expression in enumerate(INITIALIZERS.values())]:raise ValueError('Native shader initializer literal/field/order differs')
    return {'status':'passed','canonicalIcallKeys':len(keys),'cacheResolverSites':sum(len(s['selectedCallerLookupSites'])for s in sites),'nativeInitializers':seen,
        'scope':'Every selected opaque key binds one exact named original engine declaration and its original registered wrapper/cache/resolver/alias-preserving dispatch. Six shader initializers retain exact original literal, offset and call/write order. Selected native containers have no language-handler EH.'}


def negatives(original,recovered,native,texts,bodies):
    passed=[]
    def rejects(label,fn):
        try:fn()
        except(ValueError,KeyError,IndexError,StopIteration):passed.append(label);return
        raise ValueError('Negative guard accepted '+label)
    def owner(r,token):return next(t for t in r['types']if t['originalToken']==token)
    def method(r,token):return next(m for t in r['types']for m in t['methods']if m['originalToken']==token)
    for label,change in [
        ('BeforeFieldInit',lambda r:owner(r,'0x02000394').__setitem__('flags',1)),
        ('method token association',lambda r:method(r,'0x06001832').__setitem__('originalToken','0x06001833')),
        ('field token association',lambda r:owner(r,'0x02000393')['fields'][0].__setitem__('originalToken','0x04001832')),
        ('backing field alias',lambda r:owner(r,'0x02000393')['fields'][-1].__setitem__('name','OtherBackingField')),
        ('type parent',lambda r:owner(r,'0x02000396').__setitem__('parent','System.Object')),
        ('interface identity',lambda r:owner(r,'0x02000394').__setitem__('interfaces',[])),
        ('out parameter flag',lambda r:method(r,'0x06001833')['parameters'][0].__setitem__('flags',0)),
        ('constant value',lambda r:next(f for f in owner(r,'0x02000394')['fields']if f['name']=='MotionAmplification').__setitem__('constant',5999)),
        ('implicit cctor extra operation',lambda r:next(m for m in owner(r,'0x02000394')['methods']if'::.cctor()'in m['signature'])['body'].insert(0,'IL_0000: nop')),
        ('implicit cctor fake TokenAttribute',lambda r:next(m for m in owner(r,'0x02000394')['methods']if'::.cctor()'in m['signature']).__setitem__('originalToken','0x06001836')),
        ('settings defaults/base order',lambda r:method(r,'0x0600183F')['body'].reverse()),
        ('enum underlying type',lambda r:owner(r,'0x02000395')['fields'][0].__setitem__('type','System.Byte')),
        ('property token association',lambda r:owner(r,'0x02000393')['properties'][0].__setitem__('originalToken','0x170008E9')),
        ('return flags',lambda r:method(r,'0x06001827').__setitem__('returnFlags',1)),
    ]:
        changed=copy.deepcopy(recovered);change(changed);rejects(label,lambda:compare_contracts(original,changed,native))
    for label,name,before,after in [
        ('source RVA','JitterMath','RVA = "0x4A71CB0"','RVA = "0x4A71C60"'),
        ('source field offset','JitterMath','Offset = "0x14"','Offset = "0x10"'),
        ('sample reset predicate','JitterMath','_sampleIndex >= SampleCount','_sampleIndex > SampleCount'),
        ('history publication order','TemporalAntialiasing','_historyTextures[id] = replacement;','_historyTextures[id] = history;'),
        ('stored context split','TemporalAntialiasing','_context.GetCurrentActive','context.GetCurrentActive'),
        ('shader initializer literal','TemporalAntialiasing','Shader.PropertyToID("_MoveSpeed")','Shader.PropertyToID("_WrongSpeed")'),
        ('settings default','TemporalAntialiasingSettings','_jitterSpread = 0.75f','_jitterSpread = 0.5f'),
    ]:
        changed=dict(texts);changed[name]=changed[name].replace(before,after);rejects(label,lambda:validate_source(native,changed))
    changed=copy.deepcopy(native);changed['internalCallBindings']['keys'][0]['canonicalOriginalApi']['method']='alias';rejects('canonical ICALL identity',lambda:native_contracts(changed,bodies))
    changed=copy.deepcopy(native);changed['internalCallCacheBindings'][0]['matchedCacheVA']='0x0';rejects('ICALL matched cache identity',lambda:native_contracts(changed,bodies))
    changed=copy.deepcopy(bodies);changed[0]['instructions'].pop(0);rejects('missing CFG entry',lambda:validate_fragments(changed,{int(r['targetVA'],16)for r in native['externalTailTransfers']}))
    changed=copy.deepcopy(native);raw=bytearray.fromhex(changed['selectedDataConstants'][0]['bytesHex']);raw[0]^=1;changed['selectedDataConstants'][0]['bytesHex']=raw.hex();rejects('raw constant drift',lambda:range_guard(changed))
    return {'status':'passed','guards':passed,'scope':'Independent fresh in-memory copies; original source/native/proof files are never mutated by negative controls.'}


def main():
    out=ROOT/'out/renderstack-taa/final';out.mkdir(exist_ok=True,parents=True)
    inputs=readers([Path(__file__),ROOT/'tools/inspect_renderstack_taa.py',ROOT/'tools/recover_renderstack_taa.py'])
    inputs+=[ROOT/PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',
        ROOT/'evidence/registration-feasibility.json',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs+=[header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h',header.parent/'vm-utils/BlobReader.cpp',header.parent/'utils/MemoryRead.cpp']
    inputs+=[ROOT/'src/RenderStack'/path for path in list(SOURCES.values())+DEPENDENCIES]
    inputs+=[p for p in (ROOT/'tools/verify-renderstack-taa').glob('*')if p.is_file()]
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs+=[ROOT/'out/animation-reference-inputs/reference-provenance.json'];inputs=list(dict.fromkeys(p.resolve()for p in inputs));before=[identity(p)for p in inputs]
    native=collect();native_id=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+[native['internalCallBindings']['completeWrapperDecoder']]
    bodies,support,raw_count=range_guard(native);native_checks=native_contracts(native,bodies)
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};validate_source(native,texts)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config],log);match=re.search(r'^RENDERSTACK_TAA_OK checks=(\d+)$',output,re.M)
        if not match:raise ValueError('Actual-source TAA behavioral marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    original,recovered,contract=contracts(out,native);guards=negatives(original,recovered,native,texts,bodies)
    methods=[]
    for rid,(name,body)in BODIES.items():
        token=0x06000000|rid;t=next(t for t in native['declarations']if any(m['token']==token for m in t['methods']));m=next(m for m in t['methods']if m['token']==token)
        ranges=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(mapping['methodDefinitionIndex']==m['methodIndex']for mapping in b['mappings'])]
        if not ranges:raise ValueError('Native body/module binding absent')
        methods.append({'originalToken':f'0x{token:08X}','dummyToken':f'0x{token:08X}','methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],
            'declaringType':t['logicalTypeName'],'method':m['name'],'sourceFile':SOURCES[name],'nativeRvas':sorted({r['rva']for r in ranges}),'nativeBodies':ranges,
            'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=24:raise ValueError('New TAA body inventory differs')
    reviewed=[{'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",
        'sourceFile':SOURCES['TemporalAntialiasing'if t['name']=='Pass'else t['name']],'fieldCount':t['field_count'],'methodCount':t['method_count'],
        'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}for t in native['declarations']]
    for row in before+generated+[native_id,contract['retainedContracts'],contract['derivedReader'],contract['verifierAssembly']]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('TAA proof input changed during checks: '+row['path'])
    range_guard(native)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'24 new TAA/jitter/settings bodies. Three complete classes and original Pass enum; seven prior settings leaf bodies preserved and independently rebound without duplicate promotion.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':identity(Path(__file__)),'methods':methods,'reviewedTypes':reviewed,
        'sourceFiles':[{'sourceFile':path,'sha256':identity(ROOT/'src/RenderStack'/path)['sha256']}for path in SOURCES.values()],
        'counts':{'newMethods':24,'completeTypes':4,'completeClasses':3,'declarationTypes':4,'declarationMethods':31,'fields':36,'retainedPriorLeaves':7,
            'properties':10,'nativeEntries':31,'nativeFragments':33,'canonicalIcallKeys':26,'languageHandlerEhContexts':0,'unknownSelectedBodies':0},
        'contractComparison':contract,'nativeContracts':native_checks,'mutationGuards':guards,'currentRawRangesChecked':raw_count,'generatedInputs':generated,
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,
            'fixtureBoundary':'Actual JitterMath, TemporalAntialiasing, TemporalAntialiasingSettings, AntialiasingSettings, IAntialiasing and TargetPool compile and execute together. Unity camera/material/command/temporary texture/Shader/SystemInfo/Application, Matrix4x4.Ortho, Vector3 magnitude, Mathf.RoundToInt and FeatureContext are explicit dependency fixtures. RenderStackUtils helper calls are recording boundaries; its implementation is not replaced or promoted. No original native/engine/client/GPU execution.'},
        'verificationInputConsistency':'All permanent reader-closure scripts, source/project/fixtures/props, original PE/metadata/registration/DummyDLL/Cecil/Iced/header/annotation and reference-preparation inputs are hashed before collection and rechecked after Debug/Release, independent strict contracts, initializer IL and fresh-copy negative controls. Fresh retained/decoder identities and all selected code/key/numeric/default/enum/offset/module/math byte ranges are rebound before and after managed checks.',
        'representations':{'backingFieldAliases':FIELD_ALIASES,'implicitInitializerToken':'0x06001836','compilerEnumValueFieldToken':'0x0400184B',
            'enumRuntimeParent':'Metadata107 enum parent stores System.Int32 underlying type; installed GlobalMetadata.cpp runtime parent override supplies System.Enum. Both the underlying value__ field and exact source/original Enum hierarchy are checked.'},
        'limitations':['No original client/native/engine/GPU execution, complete rendering, external implementation or ABI compatibility claim.',
            'Unity APIs, FeatureContext and RenderStackUtils are explicit call/argument/failure fixtures. Tests execute actual TAA state, history, jitter and TargetPool algorithms; external allocation, graphics, tags, callbacks, timing and shader operations remain boundaries.',
            'Matrix4x4.Ortho and Vector3 magnitude are engine math boundaries; fixtures record Ortho operands and return a controlled matrix, and supply selected matching vector magnitude values. Mathf.RoundToInt fixture follows retained float-to-double, midpoint-even and CVTTSD2SI invalid-result contract. Original CRT/FPU mode/rounding/NaN payload behavior is not claimed equivalent.',
            'The independent rational Halton oracle checks binary-exact base2 values and bounded float rounding error for base3; actual source retains the observed single-precision recurrence and scalar order. Original native functions are never executed.',
            'Selected native containers have no language-handler EH. Ordinary managed exceptions expose the observed partial-effect order; arbitrary engine reentry/concurrency and native runtime exception machinery remain external.',
            'Only two listed original compiler backing names use legal source aliases. The cctor is represented by six ordered field initializers to retain BeforeFieldInit; its exact Release IL is guarded. Pass.value__ is the exact compiler enum field, with its original token restored only after matching owner/name/type/flags.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'output':PROOF,'newMethods':24,'completeTypes':4,'checksPerConfiguration':runs[0]['checks'],'mutationGuards':len(guards['guards']),'rawRanges':raw_count,'status':'passed'}))


if __name__=='__main__':main()
