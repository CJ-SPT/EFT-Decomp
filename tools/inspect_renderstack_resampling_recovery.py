"""Static recovery data and helpers for RenderStack resampling."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_resampling import validate_fragments, bind_icall_caches
from inspect_renderstack_resampling_source import BODIES, INITIALIZERS, LEAVES, NATIVE, PROOF
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_rendering_profile_recovery import native_type_name
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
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
