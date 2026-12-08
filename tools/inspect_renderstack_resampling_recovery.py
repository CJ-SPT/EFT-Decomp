"""Recollect native resampling evidence, compare independent declarations and verify actual source."""
import ast
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity
from inspect_renderstack_resampling import collect,validate_fragments,bind_icall_caches
from inspect_renderstack_resampling_source import BODIES,INITIALIZERS,LEAVES,SOURCES,NATIVE,PROOF
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_rendering_profile_recovery import native_type_name
from recover_renderstack_volumes import member_body,normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
FOLDER=ROOT/'tools/verify-renderstack-resampling'
PROJECT=FOLDER/'VerifyRenderStackResampling.csproj'
FIELD_ALIASES={'0x0400174E':('HighResTarget__BackingField','<HighResTarget>k__BackingField'),
    '0x0400174F':('LowResTarget__BackingField','<LowResTarget>k__BackingField')}


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Managed verification failed: '+str(log)+'\n'+result.stdout+result.stderr)
    if re.search(r'\bwarning [A-Z]+\d+:',result.stdout+result.stderr):raise ValueError('Unexpected managed compilation warning')
    return result.stdout


def shape(value):
    if isinstance(value,list):return[shape(v)for v in value]
    if isinstance(value,dict):return{k:shape(v)for k,v in value.items()if k not in {'token','body'}}
    return value


def check_identities(rows):
    for row in rows:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Verification input changed during proof: '+row['path'])


def read_contracts(out,native):
    template=ROOT/'tools/read_global_events_contracts.ps1';text=template.read_text(encoding='utf-8-sig')
    prefix=r'''function OriginalToken($value) {
    $tokens=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'} | ForEach-Object {
        $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object {$_.Argument.Value}
    })
    if($tokens.Count -eq 0) {return $null}
    if($tokens.Count -ne 1) {throw 'Original TokenAttribute absent or ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($tokens[0],16))
}
'''
    text=text.replace('function Attrs($value) {',prefix+'function Attrs($value) {')
    before='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    names=[t['namespace']+'.'+t['name']for t in native['declarations']]
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @("+','.join("'"+n+"'"for n in names)+") } | ForEach-Object {"
    if text.count(before)!=1:raise ValueError('Independent Cecil selection template changed')
    text=text.replace(before,after)
    replacements=[
        ("name=$t.FullName;token=","name=$t.FullName;originalToken=(OriginalToken $t);token="),
        ('genericParameters=(Generics $t);attributes=(Attrs $t)','packingSize=[int]$t.PackingSize;classSize=[int]$t.ClassSize;genericParameters=(Generics $t);attributes=(Attrs $t)'),
        ('implementationFlags=[int]$_.ImplAttributes;parameters=','implementationFlags=[int]$_.ImplAttributes;overrides=@($_.Overrides | ForEach-Object FullName);returnFlags=[int]$_.MethodReturnType.Attributes;returnAttributes=(Attrs $_.MethodReturnType);parameters='),
        ('signature=$_.FullName;token=','signature=$_.FullName;originalToken=(OriginalToken $_);token='),
    ]
    for category in ['Field','Property','Event']:
        before='[ordered]@{name=$_.Name;type=$_.'+category+'Type.FullName;flags='
        replacements.append((before,'[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.'+category+'Type.FullName;flags='))
    for before,after in replacements:
        if text.count(before)!=1:raise ValueError('Independent Cecil declaration template changed')
        text=text.replace(before,after)
    helper=out/'read-contracts.ps1';helper.write_text(text,encoding='utf-8',newline='\n');path=out/'contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackResampling/Release/net9.0/GameAssembly.RenderStackResampling.Verification.dll'
    consumed={'derivedReader':identity(helper),'verifierAssembly':identity(assembly)}
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'contracts.log')
    check_identities(consumed.values());raw=path.read_bytes();consumed['retainedContracts']=identity(path)
    if hashlib.sha256(raw).hexdigest()!=consumed['retainedContracts']['sha256']:raise ValueError('Consumed declaration JSON identity changed during read')
    original,recovered=json.loads(raw.decode('utf-8-sig'))
    return original,recovered,consumed


def bind_native(record,native):
    types={t['originalToken']:t for t in record['types']};bindings=[];fields=0
    if len(types)!=6 or len(record['types'])!=6 or len(native['declarations'])!=6:raise ValueError('Selected declaration type inventory differs')
    for t in native['declarations']:
        owner=t['namespace']+'.'+t['name'];a=types.get(f"0x{t['token']:08X}")
        if not a or a['name']!=owner or a['flags']!=t['flags']or a['parent']!=(native_type_name(t['parentTypeContract'])if t['parentTypeContract']else None):raise ValueError('Original type token/owner/flags/base differs')
        if a['interfaces']!=[native_type_name(c)for c in t['interfaceTypeContracts']]or a['genericParameters']or t['genericContainerIndex']!=-1 or t['declaringTypeIndex']!=-1:raise ValueError('Original interfaces/generic/nested contract differs')
        methods={m['originalToken']:m for m in a['methods']};native_signatures={}
        if len(methods)!=len(a['methods'])or len(methods)!=len(t['methods']):raise ValueError('Original method token inventory differs')
        for m in t['methods']:
            token=f"0x{m['token']:08X}";before=methods.get(token)
            signature=native_type_name(m['returnTypeContract'])+' '+owner+'::'+m['name']+'('+','.join(native_type_name(p['typeContract'])for p in m['parameters'])+')'
            if m['declaringType']!=t['typeDefinitionIndex']or m['parameterCount']!=len(m['parameters']):raise ValueError('Native owner/parameter count backlink differs')
            if not before or before['signature']!=signature or before['flags']!=m['flags']or before['implementationFlags']!=m['iflags']or before['returnFlags']!=int(m['returnTypeContract']['attrs'],16):raise ValueError('Original method token/signature/flags differs')
            if before['overrides']or before['genericParameters']or m['genericContainerIndex']!=-1 or m['genericParameters']:raise ValueError('Unexpected method override/generic declaration')
            if len(before['parameters'])!=len(m['parameters']):raise ValueError('Original parameter count differs')
            for p,q in zip(before['parameters'],m['parameters']):
                if p['name']!=q['name']or p['type']!=native_type_name(q['typeContract'])or p['flags']!=int(q['typeContract']['attrs'],16)or p['hasConstant']:raise ValueError('Original parameter name/type/flags/default differs')
            native_signatures[m['token']]=signature
            bindings.append({'originalToken':token,'dummyToken':before['token'],'declaringType':owner,'typeDefinitionIndex':t['typeDefinitionIndex'],'methodIndex':m['methodIndex'],'signature':signature})
        fs={f['originalToken']:f for f in a['fields']}
        if len(fs)!=len(a['fields'])or len(fs)!=len(t['fields']):raise ValueError('Original field token inventory differs')
        for f in t['fields']:
            before=fs.get(f"0x{f['token']:08X}");default=f.get('default')
            if not before or before['name']!=f['name']or before['type']!=native_type_name(f['typeContract'])or before['flags']!=int(f['typeContract']['attrs'],16):raise ValueError('Original field token/name/type/flags differs')
            if before['hasConstant']!=bool(default)or(default and before['constant']!=default['value']):raise ValueError('Original field default presence/value differs')
            fields+=1
        properties={p['originalToken']:p for p in a['properties']}
        if len(properties)!=len(a['properties'])or len(properties)!=len(t['properties'])or a['events']or t['events']:raise ValueError('Original property/event inventory differs')
        for p in t['properties']:
            before=properties.get(f"0x{p['token']:08X}")
            if not before or before['name']!=p['name']or before['type']!=native_type_name(p['typeContract'])or before['flags']!=p['attrs']or before['get']!=native_signatures.get(p['getterToken'])or before['set']!=native_signatures.get(p['setterToken']):raise ValueError('Original property token/name/type/accessor differs')
    if len(bindings)!=41 or fields!=36:raise ValueError('Full declaration method/field inventory differs')
    return bindings


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered);bind_native(original,native)
    for low,(name,values)in INITIALIZERS.items():
        owner=next(t for t in recovered['types']if t['name'].endswith('.'+name))
        ctors=[m for m in owner['methods']if m['signature']=='System.Void '+owner['name']+'::.cctor()']
        if len(ctors)!=1 or ctors[0]['originalToken']is not None or not owner['flags']&0x100000:raise ValueError('Exact implicit BeforeFieldInit initializer differs')
        expected=[]
        for field,expression in values.items():
            literal=re.fullmatch(r'Shader.PropertyToID\("([^"\n]+)"\)',expression)
            if not literal:raise ValueError('Unbound initializer expression')
            expected+=['ldstr "'+literal[1]+'"','call System.Int32 UnityEngine.Shader::PropertyToID(System.String)','stsfld System.Int32 '+owner['name']+'::'+field]
        expected+=['ret'];operations=[re.sub(r'^IL_[0-9a-fA-F]+: ','',line)for line in ctors[0]['body']]
        if operations!=expected:raise ValueError('Exact ordered implicit initializer IL differs')
        ctors[0]['originalToken']=f'0x{0x06000000|low:08X}'
    fxaa=next(t for t in recovered['types']if t['name']=='RenderStackStructure.FXAA.FastApproximateAntialiasing')
    ctor=next(m for m in fxaa['methods']if m['originalToken']=='0x06001841')
    operations=[re.sub(r'^IL_[0-9a-fA-F]+: ','',line)for line in ctor['body']]
    if operations[:6]!=['ldarg.0','ldc.i4 1234','newobj System.Void System.Random::.ctor(System.Int32)','stfld System.Random '+fxaa['name']+'::_random','ldarg.0','call System.Void System.Object::.ctor()']:
        raise ValueError('Original random initializer seed/field/base-call order differs')
    for t in recovered['types']:
        for f in t['fields']:
            if f['originalToken']in FIELD_ALIASES:
                legal,original_name=FIELD_ALIASES[f['originalToken']]
                if t['name']!='RenderStackStructure.SuperSampling.SuperSamplingUpscaler'or f['name']!=legal:raise ValueError('Exact token/owner-bound field alias differs')
                f['name']=original_name
    bind_native(recovered,native)
    for side in [original,recovered]:
        side['types'].sort(key=lambda t:t['originalToken'])
        for t in side['types']:
            for group in ['methods','fields','properties','events']:t[group].sort(key=lambda m:m['originalToken'])
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('Strict independent original/source declaration differs')
    return {'types':6,'methods':41,'fields':36,'implicitInitializers':2,'fieldAliases':FIELD_ALIASES,
        'normalization':'Only two exact token/owner-bound legal backing-field identifiers and two unannotated implicit cctors after exact ordered original property IDs/BeforeFieldInit/IL. Raw pairs remain unchanged; no flags, attributes, defaults, constraints or signatures are omitted.'}


def validate_source(texts,native):
    methods={m['token']:m for t in native['declarations']for m in t['methods']}
    explicit={0x06000000|low:name for low,(name,_)in list(BODIES.items())+list(LEAVES.items())}
    if len(explicit)!=39 or set(explicit)|{0x06000000|low for low in INITIALIZERS}!=set(methods):raise ValueError('Explicit/implicit source method inventory differs')
    def entries(token):
        index=methods[token]['methodIndex']
        return {int(b['ownerEntryVA'],16)-0x180000000 for b in native['nativeBodies']if index in b['methodIndices']}
    for token,name in explicit.items():
        attribute,start,_=member_body(texts[name],token);rvas=re.findall(r'\bRVA = "(0x[0-9A-Fa-f]+)"',texts[name][attribute:start])
        if len(rvas)!=1 or int(rvas[0],16)not in entries(token):raise ValueError('Source Address RVA/native module entry association differs')
    for low,(name,body)in BODIES.items():
        _,start,end=member_body(texts[name],0x06000000|low);lines=texts[name][start+1:end-1].strip().splitlines()
        if [line.strip()for line in lines[:2]]!=[f'// Reimplemented token=0x{0x06000000|low:08X}; native variants in {NATIVE}.','// Evidence: '+PROOF+'.']or normalized('\n'.join(lines[2:]))!=normalized(body):raise ValueError('Native-backed source body/provenance differs')
    for low,(name,values)in INITIALIZERS.items():
        token=0x06000000|low;markers=re.findall(r'// Original initializer token=0x'+format(token,'08X')+r' nativeRVA=(0x[0-9A-Fa-f]+); field initializers preserve BeforeFieldInit\.',texts[name])
        if len(markers)!=1 or int(markers[0],16)not in entries(token):raise ValueError('Original implicit initializer token/RVA provenance differs')
        for field,expression in values.items():
            if normalized('private static readonly int '+field+' = '+expression+';')not in normalized(texts[name]):raise ValueError('Original static initializer order/value differs')
    if normalized('private readonly System.Random _random = new System.Random(1234);')not in normalized(texts['FastApproximateAntialiasing']):raise ValueError('Original seeded random initializer differs')
    for low,(name,body)in LEAVES.items():
        _,start,end=member_body(texts[name],0x06000000|low);lines=texts[name][start+1:end-1].strip().splitlines()
        if '// Evidence: evidence/renderstack-leaf-accessors-recovery.json.'not in '\n'.join(lines[:2])or normalized('\n'.join(lines[2:]))!=normalized(body):raise ValueError('Prior reviewed leaf changed')
    for t in native['declarations']:
        text=texts[t['name']];expected={f"0x{f['token']:08X}":FIELD_ALIASES.get(f"0x{f['token']:08X}",(f['name'],f['name']))[0]for f in t['fields']}
        if source_fields(re.sub(r'(?m)^\s*//[^\n]*(?:\n|$)','',text))!=expected:raise ValueError('Source original field token/identifier association differs')
        for f in t['fields']:
            if int(f['typeContract']['attrs'],16)&0x40:continue
            pattern=r'\[Token\(Token = "0x'+format(f['token'],'X')+r'"\)\]\s*\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]'
            m=re.search(pattern,text)
            if not m or int(m[1],16)!=f['nativeOffset']:raise ValueError('Native source field offset differs')
    if any('UNRECOVERED IL2CPP BODY'in text for text in texts.values()):raise ValueError('Selected concrete body remains unknown')


def bind_game_apis(report,native):
    expected={0x0600188F,0x06001890,0x06001891,0x06001892,0x06001894}
    if report['status']!='passed'or not report['requiredApisDerivedFromActualGameIL']or len(report['apis'])!=5 or {int(r['originalToken'],16)for r in report['apis']}!=expected:raise ValueError('Required original game API inventory differs')
    by_token={r['token']:r for r in native['gameDependencyApis']};bindings=[]
    if set(by_token)!=set(range(0x0600188D,0x06001895))or len(native['gameDependencyApis'])!=8:raise ValueError('Original DynamicRenderTarget metadata inventory differs')
    for row in report['apis']:
        original=by_token[int(row['originalToken'],16)];owner=original['owner']
        parameters=[{'name':p['name'],'type':native_type_name(p['typeContract']),'flags':int(p['typeContract']['attrs'],16),'hasConstant':False,'constant':None}for p in original['parameters']]
        signature=native_type_name(original['returnTypeContract'])+' '+owner+'::'+original['name']+'('+','.join(p['type']for p in parameters)+')'
        if row['owner']!=owner or row['name']!=original['name']or row['originalSignature']!=signature or row['returnType']!=native_type_name(original['returnTypeContract'])or row['flags']!=original['flags']or row['implementationFlags']!=original['iflags']or row['hasThis']!=(not bool(original['flags']&0x10))or row['parameters']!=parameters or row['genericParameters']or original['genericParameters']:raise ValueError('Original game API native/Cecil signature/flags/defaults differ')
        if not row['requiredSourceCalls']or any(c['callSignature']!=signature for c in row['requiredSourceCalls']):raise ValueError('Actual game callsite does not bind original dependency API')
        bindings.append({'originalToken':row['originalToken'],'methodIndex':original['methodIndex'],'signature':signature,'nativeVA':original['nativeVA'],'sourceCalls':row['requiredSourceCalls']})
    return {'status':'passed','requiredApis':5,'nativeDeclarations':len(by_token),'bindings':bindings}


def game_api_contracts(out,native):
    script=ROOT/'tools/inspect_renderstack_resampling_game_apis.ps1';assembly=ROOT/'out/managed/VerifyRenderStackResampling/Release/net9.0/GameAssembly.RenderStackResampling.Verification.dll'
    consumed=[identity(script),identity(assembly)];path=out/'game-apis.json'
    run(['pwsh','-NoProfile','-File',str(script),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'game-apis.log')
    raw=path.read_bytes();record=identity(path)
    if hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('Consumed original game API JSON changed at parse')
    consumed.append(record);report=json.loads(raw.decode('utf-8-sig'));binding=bind_game_apis(report,native);check_identities(consumed)
    return report,binding,consumed


def check_native(native):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes();count=0
    if hashlib.sha256(binary).hexdigest()!=native['binary']['sha256']or hashlib.sha256(metadata).hexdigest()!=native['metadata']['sha256']:raise ValueError('Original PE/metadata identity differs')
    def check(row,data=binary,offset='fileOffset',key='bytesHex',sha='sha256'):
        nonlocal count
        raw=bytes.fromhex(row[key]);position=row[offset]
        if data[position:position+len(raw)]!=raw or(sha in row and hashlib.sha256(raw).hexdigest()!=row[sha]):raise ValueError('Original retained raw range/hash differs')
        if offset=='fileOffset'and'endExclusive'in row and int(row['endExclusive'],16)-int(row['va'],16)!=len(raw):raise ValueError('Original raw range extent differs')
        count+=1
    retained={}
    for key in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']:
        row=native[key]
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Retained native analysis file changed')
        retained[key]=json.loads(Path(row['path']).read_text())
    bodies=retained['retainedNativeAnalysis'];support=retained['retainedSupportAnalysis'];icalls=native['internalCallBindings']
    validate_fragments(bodies,{int(r['targetVA'],16)for r in native['externalTailTransfers']});validate_fragments(support)
    for row in bodies+support+[native['noNormalReturnHelper']]+icalls['nativeWrapperRegions']+icalls['keys']+native['selectedDataConstants']+native['numericBoundary']['nativeBodies']:check(row)
    for row in native['nativeContainers']+native['numericBoundary']['nativeBodies']:
        if'unwindBytesHex'in row:check(row,offset='unwindFileOffset',key='unwindBytesHex',sha='unused')
    for t in native['declarations']:
        row=t['fieldOffsetTableEvidence'];check(row);check(row,offset='registrationPointerFileOffset',key='registrationPointerBytesHex',sha='unused')
        offsets=struct.unpack('<'+'i'*len(t['fields']),bytes.fromhex(row['bytesHex']))
        if list(offsets)!=[f['nativeOffset']for f in t['fields']]:raise ValueError('Native field registration offset association differs')
        for f in t['fields']:
            if'default'in f:check(f['default'],metadata,offset='metadataFileOffset',key='rawBytes',sha='unused')
    for enum in native['engineEnumLiterals']:
        for value in enum['values']:check(value,metadata,offset='metadataFileOffset',key='rawBytes',sha='unused')
    for usage in native['metadataUsageSlots']:check(usage)
    for row in native['gameDependencyApis']:check(row['metadataRow'],metadata,offset='metadataFileOffset',key='rawBytes')
    for row in [m for b in bodies for m in b['mappings']]+retained['retainedCallBindings']['direct']+retained['retainedCallBindings']['generic']+native['numericBoundary']['originalApis']+native['gameDependencyApis']:
        target=row.get('nativeVA',row.get('va'));offset=row['pointerFileOffset']
        if struct.unpack_from('<Q',binary,offset)[0]!=int(target,16):raise ValueError('Original module method pointer association differs')
        count+=1
    if bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']or len(icalls['keys'])!=8:raise ValueError('Original ICALL lazy key/cache/resolver association differs')
    expected_apis={
        '0x185C862D0':('UnityEngine.Rendering.CommandBuffer','InitBuffer'),
        '0x185C87108':('UnityEngine.Rendering.CommandBuffer','Clear_Injected'),
        '0x185C87BC0':('UnityEngine.Rendering.CommandBuffer','SetGlobalTexture_Impl_Injected'),
        '0x185C7AF78':('UnityEngine.MaterialPropertyBlock','CreateImpl'),
        '0x185C7AE08':('UnityEngine.MaterialPropertyBlock','SetFloatImpl_Injected'),
        '0x185C87FD0':('UnityEngine.Rendering.CommandBuffer','GetTemporaryRTWithDescriptor_Injected'),
        '0x185C7AC50':('UnityEngine.MaterialPropertyBlock','SetVectorImpl_Injected'),
        '0x185C88020':('UnityEngine.Rendering.CommandBuffer','ReleaseTemporaryRT_Injected')}
    if {key['va']for key in icalls['keys']}!=set(expected_apis):raise ValueError('Original opaque engine key inventory differs')
    for key in icalls['keys']:
        api=key['canonicalOriginalApi']
        matches={(w['registeredEntryVA'],m['methodIndex'])for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected_apis[key['va']]}
        if (api['declaringType'],api['method'])!=expected_apis[key['va']]or matches!={(key['canonicalWrapperEntryVA'],api['methodIndex'])}:
            raise ValueError('Original opaque ICALL exact registered API association differs')
        if struct.unpack_from('<Q',binary,api['pointerFileOffset'])[0]!=int(key['canonicalWrapperEntryVA'],16):
            raise ValueError('Original canonical ICALL API module pointer differs')
        count+=1
    if native['summary']!={'types':6,'methods':41,'fields':36,'genericMappings':0,'nativeEntryBodies':38,'nativeFragmentRanges':45}or native['parameterDefaults']or native['exceptionContracts']or retained['retainedExceptionAnalysis']or native['genericContexts']:raise ValueError('Selected native declaration/CFG/EH/default/generic inventory differs')
    expected={('System.Math','Floor',106300,'0x1847B7E30'),('UnityEngine.Mathf','FloorToInt',152017,'0x1854F3470'),('UnityEngine.Mathf','Sqrt',151997,'0x1854F2F20')}
    if{(r['declaringType'],r['method'],r['methodIndex'],r['nativeVA'])for r in native['numericBoundary']['originalApis']}!=expected:raise ValueError('Original numeric API wrapper closure differs')
    numeric={r['va']:r for r in native['numericBoundary']['nativeBodies']}
    for entry in ['0x1806E3C60','0x1854F3470']:
        ops=numeric[entry]['instructions']
        if [i['text']for i in ops if i['mnemonic']in ['Cvtss2sd','Cvttsd2si']]!=['cvtss2sd xmm6,xmm6','cvttsd2si eax,xmm0']or not any(i.get('nearTarget')==0x1806B5498 for i in ops):raise ValueError('Original float32 widen/Floor/CVTT conversion closure differs')
    if numeric['0x1847B7E30']['instructions'][0].get('nearTarget')!=0x1806B5498:raise ValueError('Original Math.Floor thunk differs')
    virtual={(r['declaringType'],r['name']):r for r in native['virtualApiContracts']}
    for owner,name,slot in [('System.Random','NextDouble',8),('UnityEngine.Texture','get_width',5),('UnityEngine.Texture','get_height',7)]:
        r=virtual.get((owner,name))
        if not r or r['slot']!=slot or r['parameters']:raise ValueError('Original RNG/texture virtual dispatch slot differs')
    enums={r['name']:{v['name']:v['value']for v in r['values']}for r in native['engineEnumLiterals']}
    if enums['RenderStackStructure.SuperSampling.ESuperSamplingMode']!={'DownX05':0,'DownX075':1,'SuperX2':2,'SuperX4':3}:raise ValueError('Original sampling mode constants differ')
    for owner,field,value in [('UnityEngine.DepthTextureMode','Depth',1),('UnityEngine.DepthTextureMode','MotionVectors',4),('UnityEngine.FilterMode','Bilinear',1),('UnityEngine.MeshTopology','Triangles',0),('UnityEngine.Rendering.CameraEvent','AfterForwardOpaque',11),('UnityEngine.Rendering.CameraEvent','AfterForwardAlpha',17),('UnityEngine.Rendering.BuiltinRenderTextureType','CameraTarget',2)]:
        if enums[owner][field]!=value:raise ValueError('Original boundary enum value differs')
    return bodies,count


def negative_guards(original,recovered,native,texts,consumed,game_apis):
    passed=[]
    def reject(label,fn):
        try:fn()
        except(ValueError,KeyError,IndexError):passed.append({'name':label,'status':'rejected'});return
        raise ValueError('Negative guard accepted: '+label)
    def method(record,token):return next(m for t in record['types']for m in t['methods']if m['originalToken']==token)
    def mutate(label,side,fn):
        a,b,n=copy.deepcopy(original),copy.deepcopy(recovered),copy.deepcopy(native);fn({'original':a,'source':b,'native':n}[side]);reject(label,lambda:compare_contracts(a,b,n))
    mutate('original method token','original',lambda r:method(r,'0x06001844').update(originalToken='0x06001843'))
    mutate('source method token','source',lambda r:method(r,'0x06001844').update(originalToken='0x06001843'))
    mutate('type flags','source',lambda r:r['types'][0].update(flags=r['types'][0]['flags']^0x100000))
    mutate('method flags','source',lambda r:method(r,'0x06001844').update(flags=0))
    mutate('method implementation flags','source',lambda r:method(r,'0x06001844').update(implementationFlags=1))
    mutate('return attributes','source',lambda r:method(r,'0x06001844').update(returnAttributes=['invented']))
    mutate('parameter default','source',lambda r:method(r,'0x06001778')['parameters'][0].update(hasConstant=True))
    mutate('native parameter flags','native',lambda n:next(m for t in n['declarations']for m in t['methods']if m['token']==0x06001778)['parameters'][0]['typeContract'].update(attrs='0x0010'))
    mutate('native return type','native',lambda n:next(m for t in n['declarations']for m in t['methods']if m['token']==0x06001778)['returnTypeContract'].update(name='Vector3Int'))
    mutate('source field token','source',lambda r:next(t for t in r['types']if t['name'].endswith('.FastApproximateAntialiasing'))['fields'][0].update(originalToken='0x04001856'))
    mutate('original field token','original',lambda r:next(t for t in r['types']if t['name'].endswith('.FastApproximateAntialiasing'))['fields'][0].update(originalToken='0x04001856'))
    mutate('source property accessor','source',lambda r:next(t for t in r['types']if t['name'].endswith('.FastApproximateAntialiasing'))['properties'][0].update(get='invented'))
    mutate('literal string constant','source',lambda r:next(f for t in r['types']for f in t['fields']if f['originalToken']=='0x0400185B').update(constant='other'))
    ctor=next(m for t in recovered['types']if t['name'].endswith('.FastApproximateAntialiasing')for m in t['methods']if'::.cctor()'in m['signature'])
    for label,change in [('implicit cctor extra instruction',lambda r:r['body'].append('IL_FFFF: nop')),('implicit cctor synthetic token',lambda r:r.update(originalToken='0x06001846'))]:
        changed=copy.deepcopy(recovered);row=next(m for t in changed['types']if t['name'].endswith('.FastApproximateAntialiasing')for m in t['methods']if'::.cctor()'in m['signature']);change(row);reject(label,lambda:compare_contracts(original,changed,native))
    for name,before,after in [('SuperSamplingHelper','Mathf.FloorToInt','Mathf.RoundToInt'),('FastApproximateAntialiasing','new System.Random(1234)','new System.Random(0)'),('SuperSamplingUpscaler','_previousSize = size;','_previousSize = default;'),('FastApproximateAntialiasing','unchecked(_noiseTextureIndex + 1)','0')]:
        changed=dict(texts);changed[name]=changed[name].replace(before,after);reject('source '+before,lambda:validate_source(changed,native))
    for token,name,label in [(0x06001844,'FastApproximateAntialiasing','new body source RVA'),(0x06001847,'FastApproximateAntialiasingSettings','prior leaf source RVA')]:
        changed=dict(texts);attribute,start,_=member_body(changed[name],token);part=re.sub(r'\bRVA = "0x[0-9A-Fa-f]+"','RVA = "0x0"',changed[name][attribute:start],count=1)
        changed[name]=changed[name][:attribute]+part+changed[name][start:];reject(label,lambda:validate_source(changed,native))
    for low,(name,_)in INITIALIZERS.items():
        changed=dict(texts);changed[name]=re.sub(r'(// Original initializer token=0x'+format(0x06000000|low,'08X')+r' nativeRVA=)0x[0-9A-Fa-f]+',r'\g<1>0x0',changed[name]);reject('implicit initializer RVA '+format(low,'X'),lambda:validate_source(changed,native))
    changed=copy.deepcopy(consumed['verifierAssembly']);changed['sha256']='0'*64;reject('consumed declaration identity drift',lambda:check_identities([changed]))
    changed=copy.deepcopy(game_apis);next(r for r in changed['apis']if r['name']=='Release')['originalSignature']='System.Void RenderStackStructure.Core.DynamicRenderTarget::Dispose()';reject('invented original game cleanup API',lambda:bind_game_apis(changed,native))
    changed=copy.deepcopy(game_apis);next(r for r in changed['apis']if r['name']=='Release')['requiredSourceCalls'][0]['callSignature']='System.Void RenderStackStructure.Core.DynamicRenderTarget::Dispose()';reject('invented actual game cleanup callsite',lambda:bind_game_apis(changed,native))
    changed=copy.deepcopy(native);next(r for r in changed['gameDependencyApis']if r['name']=='Release')['flags']=0;reject('native dependency API flags',lambda:bind_game_apis(game_apis,changed))
    changed=copy.deepcopy(native);changed['numericBoundary']['originalApis'][0]['method']='Round';reject('wrong numeric API identity',lambda:check_native(changed))
    changed=copy.deepcopy(native);changed['internalCallCacheBindings'][0]['matchedCacheVA']='0x0';reject('ICALL cache identity',lambda:check_native(changed))
    changed=copy.deepcopy(native);changed['internalCallBindings']['keys'][0]['canonicalOriginalApi']['method']='invented';reject('ICALL canonical API declaration',lambda:check_native(changed))
    changed=copy.deepcopy(native);changed['internalCallBindings']['keys'][0]['canonicalWrapperEntryVA']='0x0';reject('ICALL canonical registered wrapper',lambda:check_native(changed))
    changed=copy.deepcopy(native);changed['internalCallBindings']['keys'][0]['canonicalOriginalApi']['pointerFileOffset']=0;reject('ICALL canonical module pointer',lambda:check_native(changed))
    changed=copy.deepcopy(native);changed['numericBoundary']['nativeBodies'][0]['bytesHex']='00'+changed['numericBoundary']['nativeBodies'][0]['bytesHex'][2:];reject('numeric raw bytes',lambda:check_native(changed))
    return passed


def inputs():
    pending=[Path(__file__),ROOT/'tools/inspect_renderstack_resampling.py',ROOT/'tools/inspect_renderstack_resampling_source.py'];readers=set()
    while pending:
        p=pending.pop().resolve()
        if p in readers:continue
        readers.add(p)
        for node in ast.walk(ast.parse(p.read_text(encoding='utf-8-sig'))):
            names=[node.module]if isinstance(node,ast.ImportFrom)else[n.name for n in node.names]if isinstance(node,ast.Import)else[]
            for name in names:
                target=ROOT/'tools'/((name or'').split('.')[0]+'.py')
                if target.is_file()and target.resolve()not in readers:pending.append(target)
    files=list(readers)+[PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/inspect_renderstack_resampling_game_apis.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'evidence/registration-feasibility.json',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    files += [(FOLDER/r.attrib['Include']).resolve()for r in ET.parse(PROJECT).getroot().iter('Compile')]
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp')
    files += [header/p for p in ['il2cpp-blob.h','il2cpp-class-internals.h','il2cpp-metadata.h','vm/GlobalMetadata.cpp','vm-utils/BlobReader.cpp']]
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        files += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    files += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    return list(dict.fromkeys(p.resolve()for p in files))


def main():
    out=ROOT/'out/renderstack-resampling/final';out.mkdir(parents=True,exist_ok=True);before=[identity(p)for p in inputs()]
    native=collect();native_id=identity(ROOT/NATIVE);generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+[native['numericBoundary']['decoder']]
    bodies,ranges=check_native(native);texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};validate_source(texts,native)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',str(PROJECT),'-c',config],log);match=re.search(r'^RENDERSTACK_RESAMPLING_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])<210:raise ValueError('Focused actual-source behavior marker/count absent')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    original,recovered,consumed=read_contracts(out,native);contract=compare_contracts(original,recovered,native);bindings=bind_native(original,native)
    game_apis,game_bindings,game_inputs=game_api_contracts(out,native);generated+=game_inputs
    snapshot=copy.deepcopy([original,recovered]);guards=negative_guards(original,recovered,native,texts,consumed,game_apis);compare_contracts(original,recovered,native)
    if snapshot!=[original,recovered]:raise ValueError('Contract comparison mutated raw original/recovered input')
    methods=[];new=set(BODIES)|set(INITIALIZERS)
    for token in sorted(0x06000000|low for low in new):
        binding=next(r for r in bindings if r['originalToken']==f'0x{token:08X}');declaration=next(t for t in native['declarations']if t['typeDefinitionIndex']==binding['typeDefinitionIndex']);mi=binding['methodIndex']
        rows=[b for b in bodies if any(r['methodDefinitionIndex']==mi for r in b['mappings'])]
        methods.append({**binding,'sourceFile':SOURCES[declaration['name']],'nativeRvas':sorted({f'0x{int(r["ownerEntryVA"],16)-0x180000000:X}'for r in rows}),'nativeBodies':[{**{k:b[k]for k in ['va','endExclusive','fileOffset','sha256','ownerEntryVA']},'rva':f'0x{int(b["ownerEntryVA"],16)-0x180000000:X}'}for b in rows],'status':'managed-verified'})
    if len(methods)!=30:raise ValueError('New-only promotion count differs')
    reviewed=[{'declaringType':t['namespace']+'.'+t['name'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCES[t['name']],'methodCount':len(t['methods']),'fieldCount':len(t['fields']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}for t in native['declarations']]
    check_identities(before+generated+[native_id]+list(consumed.values()))
    _,after_ranges=check_native(native)
    if ranges!=after_ranges:raise ValueError('Native raw-range recheck inventory changed')
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'30 new resampling bodies across six complete logical types;41 declarations include11 unchanged prior reviewed leaves. Original enum and external numeric/engine wrappers remain explicit dependencies; no native/Unity/GPU/client execution.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':identity(Path(__file__)),'methods':methods,'reviewedTypes':reviewed,
        'sourceFiles':[{'sourceFile':path,'sha256':identity(ROOT/'src/RenderStack'/path)['sha256']}for path in SOURCES.values()],
        'counts':{'newMethods':30,'retainedReviewedLeaves':11,'completeTypes':6,'declarationTypes':6,'declarationMethods':41,'fields':36,'literalFields':5,'nativeEntries':38,'nativeFragments':45,'checkedRawRanges':ranges},
        'contractComparison':{'status':'passed',**contract,'nativeOriginalBindings':bindings,**consumed,'readerTemplate':identity(ROOT/'tools/read_global_events_contracts.ps1'),'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll')},
        'managedVerification':{'project':str(PROJECT.relative_to(ROOT)),'runs':runs},'originalGameDependencyApis':game_bindings,'fidelityCorrection':'Supersampling target cleanup calls original DynamicRenderTarget.Release (inlined ReleaseAndDestroyRt native1787), replacing an unsupported Dispose spelling previously accepted by a recording fixture. Actual-source integration exposed the API gap; strict original native/Cecil/actual-callsite binding now rejects invented dependency members. No promotion delta.',
        'mutationGuards':{'status':'passed','guards':guards},'verificationInputs':before,'generatedInputsRechecked':generated,
        'inputConsistency':'All permanent PE/metadata/registration/runtime-header/BlobReader/readers/EH/ICALL helpers/annotation/Prepare/DummyDLL/Cecil/Iced/project/fixture/actual-source inputs are snapshotted before native collection and rechecked after managed declarations and negative guards. All retained raw code/field tables/module slots/defaults/literals/numeric wrapper ranges rebind before and after.',
        'limitations':['No original native, engine, client or GPU code executes, and shader algorithms or rendered pixel equivalence are not recovered.',
            'Context, TargetPool, DynamicRenderTarget, Utils and engine APIs are explicit recording boundaries in this focused verifier. Caller command/resource/publication order and selected controlled failures are established; native allocators, Unity serialization/lifetime, BCL Random internal implementation and arbitrary external scheduling remain unclaimed.',
            'Float32 multiply, positive mode sqrt constants, original FloorToInt API/shared Floor/CVTT conversion and managed boundary range cases are retained/tested. This is not a complete CRT/SSE/MXCSR/math or engine numeric equivalence proof.',
            'Two implicit static initializers preserve original BeforeFieldInit and exact ordered Shader.PropertyToID calls. Physical source layout/compiler output is not reconstructed by logical declaration equality.',
            'ESuperSamplingMode is an unchanged actual-source enum dependency with original literal guards; it receives no whole-type promotion. Prior11leaf promotions remain owned only by their original proof.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':30,'types':6,'fields':36,'checksPerConfiguration':runs[0]['checks'],'guards':len(guards),'rawRanges':ranges,'output':PROOF}))


if __name__=='__main__':main()
