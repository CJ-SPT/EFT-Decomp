"""Bind CameraRenderer and direct helpers to original native metadata and actual managed source."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import sys
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity
from inspect_renderstack_camera_renderer import collect, validate_fragments, bind_icall_caches
from inspect_renderstack_camera_renderer_eh import collect_cleanup_dependencies
from inspect_renderstack_camera_resources_recovery import run, shape, native_type_name
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_camera_renderer import BODIES, INITIALIZERS, SOURCES, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-camera-renderer/VerifyRenderStackCameraRenderer.csproj'
OWNER_NAMES=['RenderStackStructure.'+n for n in ['AntialiasingSettings','EmptyAntialiasing','EmptyAntialiasingSettings','EmptyUpscalerSettings','UpscalerSettings']]+['RenderStackStructure.Data.'+n for n in ['CameraInfo','CameraOutputSettings','CameraPurpose','CameraType']]+['RenderStackStructure.Core.'+n for n in ['CameraRenderer','CameraRenderer/<>O','IFeatureRenderer']]
ALIASES={'RenderStackStructure.Core.CameraRenderer/_003C_003EO':'RenderStackStructure.Core.CameraRenderer/<>O','_003C0_003E__NormalizeFov':'<0>__NormalizeFov',**{n+'__BackingField':'<'+n+'>k__BackingField' for n in ['Fov','Presenter','Camera','CameraType']}}
OLD_LEAVES={0x6C:('AntialiasingSettings','return _cameraPurpose;'),0x86:('EmptyUpscalerSettings','return true;'),0x93:('UpscalerSettings','return _cameraPurpose;'),0x184E:('CameraInfo','return Presenter__BackingField;'),0x184F:('CameraInfo','return Camera__BackingField;'),0x1850:('CameraInfo','return CameraType__BackingField;'),**{0x1852+i:('CameraOutputSettings','return '+n+';')for i,n in enumerate(['_nearPlane','_farPlane','_fov','_isOrthographic','_clearFlags','_depth'])},0x1984:('CameraRenderer','return Fov__BackingField;')}


def read_contracts(out):
    template=ROOT/'tools/read_global_events_contracts.ps1';text=template.read_text(encoding='utf-8-sig')
    prefix=r'''function OriginalToken($value) {
    $tokens=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'} | ForEach-Object {
        $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object {$_.Argument.Value}
    })
    if($tokens.Count -eq 0) {return $null}
    if($tokens.Count -ne 1) {throw 'Original TokenAttribute association is absent or ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($tokens[0],16))
}
'''
    text=text.replace('function Attrs($value) {',prefix+'function Attrs($value) {')
    before='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    selection=OWNER_NAMES+[name for name in ALIASES if name.startswith('RenderStackStructure.')and'/'in name]
    if len(selection)!=13 or len(set(selection))!=13:raise ValueError('Exact original/source type selection differs')
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @("+','.join("'"+name+"'" for name in selection)+") } | ForEach-Object {"
    if text.count(before)!=1:raise ValueError('Cecil type template changed')
    text=text.replace(before,after)
    before='genericParameters=(Generics $t);attributes=(Attrs $t)'
    if text.count(before)!=1:raise ValueError('Cecil type layout template changed')
    text=text.replace(before,'packingSize=[int]$t.PackingSize;classSize=[int]$t.ClassSize;'+before)
    before='implementationFlags=[int]$_.ImplAttributes;parameters='
    if text.count(before)!=1:raise ValueError('Cecil return contract template changed')
    text=text.replace(before,'implementationFlags=[int]$_.ImplAttributes;returnAttributes=(Attrs $_.MethodReturnType);returnFlags=[int]$_.MethodReturnType.Attributes;parameters=')
    for kind in ['Property','Event']:
        before='[ordered]@{name=$_.Name;type=$_.'+kind+'Type.FullName;flags='
        after='[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.'+kind+'Type.FullName;flags='
        if text.count(before)!=1:raise ValueError('Cecil property/event identity template changed')
        text=text.replace(before,after)
    before="name=$t.FullName;token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());"
    after="name=$t.FullName;originalToken=(OriginalToken $t);token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());"
    if text.count(before)!=1:raise ValueError('Cecil type identity template changed')
    text=text.replace(before,after)
    before="signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    after="signature=$_.FullName;originalToken=(OriginalToken $_);token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    if text.count(before)!=1:raise ValueError('Cecil method identity template changed')
    text=text.replace(before,after)
    before='[ordered]@{name=$_.Name;type=$_.FieldType.FullName;flags='
    after='[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.FieldType.FullName;flags='
    if text.count(before)!=1:raise ValueError('Cecil field identity template changed')
    text=text.replace(before,after)
    helper=out/'read-selected-contracts.ps1';helper.write_text(text,encoding='utf-8',newline='\n')
    path=out/'selected-contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackCameraRenderer/Release/net9.0/GameAssembly.RenderStackCameraRenderer.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'contract-reader.log')
    return json.loads(path.read_text(encoding='utf-8-sig'))


def owner_name(t):
    if t['name']=='<>O':
        if t['token']!=0x020003CB or t['namespace']or t['declaringTypeIndex']<0:
            raise ValueError('Exact original generated cache owner differs')
        return 'RenderStackStructure.Core.CameraRenderer/<>O'
    if not t['namespace']or t['declaringTypeIndex']>=0:raise ValueError('Unexpected selected nested/unqualified native owner')
    return t['namespace']+'.'+t['name']


def type_name(c):
    kind=c['kind']
    if kind in ('VAR','MVAR'):
        if not c.get('name')or 'genericParameterIndex'not in c or 'genericParameterNumber'not in c:
            raise ValueError('Native generic parameter name/index/number is not bound')
        name=c['name']
    elif kind=='SZARRAY':name=type_name(c['element'])+'[]'
    elif kind=='GENERICINST':name=type_name(c['definition'])+'<'+','.join(type_name(t)for t in c['arguments'])+'>'
    elif 'declaringType'in c:name=type_name(c['declaringType'])+'/'+c['name']
    elif 'name'in c:name=(c.get('namespace','')+'.'if c.get('namespace')else '')+c['name']
    else:raise ValueError('Unbound selected native type contract: '+str(c))
    return name+('&'if c.get('byref')else '')


def bind_native(original,native):
    originals={t['originalToken']:t for t in original['types']};bindings=[]
    if len(originals)!=12 or len(original['types'])!=12 or len(native['declarations'])!=12:
        raise ValueError('Original type token inventory differs')
    field_count=0;abstract_count=0;generic_count=0
    for t in native['declarations']:
        token=f"0x{t['token']:08X}";old=originals.get(token);owner=owner_name(t)
        if not old or old['name']!=owner or old['flags']!=t['flags']:raise ValueError('Native type token/owner/flags differ')
        methods={m['originalToken']:m for m in old['methods']};fields={f['originalToken']:f for f in old['fields']}
        if len(methods)!=len(t['methods'])or len(fields)!=len(t['fields'])or len(methods)!=len(old['methods'])or len(fields)!=len(old['fields']):
            raise ValueError('Native member inventory differs')
        for m in t['methods']:
            token=f"0x{m['token']:08X}";before=methods.get(token)
            signature=type_name(m['returnTypeContract'])+' '+owner+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
            if not before or before['signature']!=signature or before['flags']!=m['flags']or before['implementationFlags']!=m['iflags']:
                raise ValueError('Native method token/signature/flags differ: '+str((token,signature,before)))
            if before['returnFlags']!=int(m['returnTypeContract']['attrs'],16):raise ValueError('Native return parameter flags differ')
            if len(before['parameters'])!=len(m['parameters']):raise ValueError('Native parameter count differs')
            for a,b in zip(before['parameters'],m['parameters']):
                if a['name']!=b['name']or a['flags']!=int(b['typeContract']['attrs'],16):raise ValueError('Native parameter identity/flags differ')
                default=b.get('default')
                if bool(default)!=a['hasConstant']or(default and a['constant']!=default['value']):
                    raise ValueError('Native parameter default presence/value differs')
            generics=m.get('genericParameters',[])
            if len(generics)!=len(before['genericParameters']):raise ValueError('Native method generic parameter inventory differs')
            if m['genericContainerIndex']>=0:
                container=m.get('genericContainer',{})
                if container.get('ownerIndex')!=m['methodIndex']or container.get('is_method')!=1 or container.get('type_argc')!=len(generics):
                    raise ValueError('Native method generic container owner/kind/arity differs')
                for index,(a,b)in enumerate(zip(before['genericParameters'],generics)):
                    if b['num']!=index or b['genericParameterIndex']!=container['genericParameterStart']+index or b['ownerIndex']!=m['genericContainerIndex']:
                        raise ValueError('Native generic parameter owner/index/number differs')
                    if a['name']!=b['name']or a['flags']!=b['flags']or a['constraints']!=[type_name(c)for c in b['constraints']]:
                        raise ValueError('Native generic parameter name/flags/constraints differ')
                generic_by_index={g['genericParameterIndex']:g for g in generics}
                def check_method_variables(contract):
                    if contract['kind']=='MVAR':
                        parameter=generic_by_index.get(contract['genericParameterIndex'])
                        if not parameter or contract.get('name')!=parameter['name']or contract.get('genericParameterNumber')!=parameter['num']:
                            raise ValueError('Native method type-variable container backlink differs')
                    for key in ['element','definition','declaringType']:
                        if key in contract:check_method_variables(contract[key])
                    for argument in contract.get('arguments',[]):check_method_variables(argument)
                check_method_variables(m['returnTypeContract'])
                for parameter in m['parameters']:check_method_variables(parameter['typeContract'])
                generic_count+=1
            elif generics or before['genericParameters']:raise ValueError('Unexpected selected native generic method')
            abstract_count+=bool(m['flags']&0x400)
            bindings.append({'originalToken':token,'dummyToken':before['token'],'declaringType':owner,
                'typeDefinitionIndex':t['typeDefinitionIndex'],'methodIndex':m['methodIndex'],'signature':signature})
        for f in t['fields']:
            before=fields.get(f"0x{f['token']:08X}")
            if not before or before['name']!=f['name']or before['type']!=type_name(f['typeContract'])or before['flags']!=int(f['typeContract']['attrs'],16):raise ValueError('Native field token/type/flags differ')
            field_count+=1
        properties={p['originalToken']:p for p in old['properties']}
        if len(properties)!=len(old['properties'])or len(properties)!=len(t['properties']):raise ValueError('Native property inventory differs')
        by_token={m['token']:m for m in t['methods']}
        for p in t['properties']:
            before=properties.get(f"0x{p['token']:08X}")
            if not before or before['name']!=p['name']or before['type']!=type_name(p['typeContract'])or before['flags']!=p['attrs']:raise ValueError('Native property token/name/type/flags differ')
            for native_key,cecil_key in [('getterToken','get'),('setterToken','set')]:
                expected=next((r['signature']for r in bindings if r['originalToken']==f"0x{p[native_key]:08X}"),None)if p[native_key]else None
                if before[cecil_key]!=expected:raise ValueError('Native property accessor token/signature differs')
    if len(bindings)!=69 or field_count!=23 or abstract_count!=7 or generic_count!=2:
        raise ValueError('Native method/field/abstract/generic inventory differs')
    return bindings


def alias_strings(value):
    if isinstance(value,str):
        if value in ALIASES:return ALIASES[value]
        # Full generated owner names can also occur inside logical signatures/types.
        # Identifier aliases apply only to the entire field-name value, never substrings.
        for before,after in ALIASES.items():
            if not before.startswith('RenderStackStructure.'):continue
            value=re.sub(r'(?<![\w.])'+re.escape(before)+r'(?![\w`])',lambda _:after,value)
        return value
    if isinstance(value,list):return [alias_strings(x)for x in value]
    if isinstance(value,dict):return {k:alias_strings(v)for k,v in value.items()}
    return value


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered)
    bind_native(original,native)
    # Always check the untouched generated initializer before any alias/token normalization.
    roots=[t for t in recovered['types']if t['name']=='RenderStackStructure.Core.CameraRenderer']
    if len(roots)!=1:raise ValueError('Recovered CameraRenderer owner absent/ambiguous')
    root=roots[0]
    ctors=[m for m in root['methods']if m['signature']=='System.Void RenderStackStructure.Core.CameraRenderer::.cctor()']
    if len(ctors)!=1:raise ValueError('Recovered implicit CameraRenderer cctor absent/ambiguous')
    ctor=ctors[0]
    expected=['ldstr "[rs] CameraRenderer.Cull"','newobj System.Void Unity.Profiling.ProfilerMarker::.ctor(System.String)','stsfld Unity.Profiling.ProfilerMarker RenderStackStructure.Core.CameraRenderer::CullMarker','ret']
    operations=[re.sub(r'^IL_[0-9a-fA-F]+: ','',line)for line in ctor['body']]
    if ctor['originalToken'] is not None or operations!=expected:
        raise ValueError('Exact implicit CameraRenderer cctor IL differs')
    ctor['originalToken']='0x0600199D'
    raw_recovered=copy.deepcopy(recovered)
    recovered=alias_strings(recovered)
    a={t['name']:t for t in original['types']};b={t['name']:t for t in recovered['types']}
    if len(a)!=len(original['types'])or len(b)!=len(recovered['types'])or set(a)!=set(OWNER_NAMES)or set(b)!=set(a):
        raise ValueError('Logical type inventory differs')
    field_aliases={0x040018F7:('RenderStackStructure.Core.CameraRenderer','Fov__BackingField','<Fov>k__BackingField'),
        0x040018F8:('RenderStackStructure.Core.CameraRenderer/<>O','_003C0_003E__NormalizeFov','<0>__NormalizeFov'),
        0x0400186A:('RenderStackStructure.Data.CameraInfo','Presenter__BackingField','<Presenter>k__BackingField'),
        0x0400186B:('RenderStackStructure.Data.CameraInfo','Camera__BackingField','<Camera>k__BackingField'),
        0x0400186C:('RenderStackStructure.Data.CameraInfo','CameraType__BackingField','<CameraType>k__BackingField')}
    seen_aliases=set();raw_types={t['originalToken']:t for t in raw_recovered['types']}
    cache=raw_types.get('0x020003CB')
    if not cache or cache['name']!='RenderStackStructure.Core.CameraRenderer/_003C_003EO':
        raise ValueError('Exact generated cache legal type alias differs')
    for raw in raw_types.values():
        for field in raw['fields']:
            number=int(field['originalToken'],16)
            if number not in field_aliases:continue
            owner,source_name,original_name=field_aliases[number]
            if alias_strings(raw['name'])!=owner or field['name']!=source_name:raise ValueError('Exact legal field alias owner/token differs')
            seen_aliases.add(number)
    if seen_aliases!=set(field_aliases):raise ValueError('Exact legal field alias inventory differs')
    method_count=0;field_count=0
    for name in sorted(a):
        old=a[name];new=b[name]
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            original_members={m['originalToken']:m[key]for m in old[category]}
            if len(original_members)!=len(old[category]):raise ValueError('Original member token association is ambiguous')
            if len(new[category])!=len(old[category]):raise ValueError('Recovered member inventory differs')
            if len({m['originalToken']for m in new[category]})!=len(new[category]):raise ValueError('Recovered member token association is ambiguous')
            if any(original_members.get(m['originalToken'])!=m[key]for m in new[category]):raise ValueError('Original member token/owner/signature association differs')
            for side in [old,new]:side[category].sort(key=lambda m:m[key])
        if shape(old)!=shape(new):
            path=ROOT/'out/renderstack-camera-renderer/final/contract-difference.json'
            path.write_text(json.dumps([old,new],indent=2)+'\n',encoding='utf-8',newline='\n')
            raise ValueError('Strict original/source contract differs: '+name)
        method_count+=len(old['methods']);field_count+=len(old['fields'])
    if not root['flags']&0x100000:raise ValueError('Original BeforeFieldInit differs')
    if method_count!=69 or field_count!=23:raise ValueError('Strict complete declaration inventory differs')
    return {'types':12,'methods':69,'fields':23,'implicitInitializerIL':ctor['body'],
        'aliases':ALIASES,'normalization':'Only exact original generated backing-field/cache names are represented by legal C# identifiers. Tokens remain associated per declaration. The single unannotated generated cctor receives its original token only after exact ordered IL and original BeforeFieldInit comparison; no flag or signature masking.'}


def validate_source(texts,native):
    for rid,(name,body)in BODIES.items():
        text=texts[name]
        if rid==0x199D:
            if 'private static readonly ProfilerMarker CullMarker = new("[rs] CameraRenderer.Cull");'not in text or re.search(r'\bstatic\s+CameraRenderer\s*\(',text):raise ValueError('Implicit cctor source differs')
            continue
        _,start,end=member_body(text,0x06000000|rid);lines=text[start+1:end-1].strip().splitlines()
        if not re.fullmatch(r'// Reimplemented token=0x'+f'{0x06000000|rid:08X}'+r' nativeRVA=0x[0-9A-Fa-f]+\.',lines[0].strip())or lines[1].strip()!='// Evidence: '+NATIVE+'.'or normalized('\n'.join(lines[2:]))!=normalized(body):raise ValueError('Reviewed source body differs: '+hex(rid))
    for rid,(name,body)in OLD_LEAVES.items():
        _,start,end=member_body(texts[name],0x06000000|rid);lines=texts[name][start+1:end-1].strip().splitlines()
        if '// Evidence: evidence/renderstack-leaf-accessors-recovery.json.'not in '\n'.join(lines)or normalized('\n'.join(lines[2:]).replace('this.',''))!=normalized(body):raise ValueError('Prior reviewed leaf differs: '+hex(rid))
    for name,initializers in INITIALIZERS.items():
        for field,value in initializers.items():
            if not re.search(r'\b'+re.escape(field)+r'\s*=\s*'+re.escape(value)+r'\s*;',texts[name]):raise ValueError('Instance field default differs')
    if 'private readonly List<IFeatureRenderer> _renderers = new();'not in texts['CameraRenderer']:raise ValueError('Renderer list initializer differs')
    fields={f"0x{f['token']:08X}":f for t in native['declarations']for f in t['fields']}
    actual={token:name for text in texts.values()for token,name in source_fields(re.sub(r'(?m)^[ \t]*//[^\n]*(?:\n|$)','',text)).items()}
    if len(actual)!=23:raise ValueError('Source field token inventory differs')
    for token,f in fields.items():
        if alias_strings(actual.get(token))!=f['name']:raise ValueError('Source field token/name association differs')
        text=next(text for text in texts.values()if re.search(r'\[Token\(Token = "0x'+f"{f['token']:X}"+r'"\)\]',text))
        match=re.search(r'\[Token\(Token = "0x'+f"{f['token']:X}"+r'"\)\]([\s\S]*?)(?=\[Token|$)',text)
        offset=re.search(r'\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]',match[1])
        if not offset or int(offset[1],16)!=f['nativeOffset']:raise ValueError('Original native field offset differs')
    if any('UNRECOVERED IL2CPP BODY'in t for t in texts.values()):raise ValueError('Selected source still unknown')


def check_ranges(native):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes();ranges=0
    for key,data in [('binary',binary),('metadata',metadata)]:
        if hashlib.sha256(data).hexdigest()!=native[key]['sha256']:raise ValueError('Original input identity differs')
    def check(row,data=binary,offset='fileOffset',raw='bytesHex',sha='sha256'):
        nonlocal ranges
        value=bytes.fromhex(row[raw]);position=row[offset]
        if data[position:position+len(value)]!=value or(sha in row and hashlib.sha256(value).hexdigest()!=row[sha]):raise ValueError('Retained original bytes/hash differ')
        ranges+=1
    retained={}
    for name in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']:
        row=native[name]
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Retained analysis hash differs')
        retained[name]=json.loads(Path(row['path']).read_text())
    bodies=retained['retainedNativeAnalysis'];support=retained['retainedSupportAnalysis']
    validate_fragments(bodies,{int(r['targetVA'],16)for r in native['externalTailTransfers']});validate_fragments(support)
    for row in bodies+support+retained['retainedExceptionAnalysis']+native['internalCallBindings']['nativeWrapperRegions']+[native['noNormalReturnHelper']]+native['internalCallBindings']['keys']+native['selectedDataConstants']:check(row)
    for row in native['nativeContainers']:
        if 'unwindBytesHex'in row:check(row,offset='unwindFileOffset',raw='unwindBytesHex',sha='unused')
    for t in native['declarations']:
        row=t['fieldOffsetTableEvidence'];check(row);check(row,offset='registrationPointerFileOffset',raw='registrationPointerBytesHex',sha='unused')
    for row in [x for t in native['engineEnumLiterals']for x in t['values']]:check(row,metadata,'metadataFileOffset','rawBytes','unused')
    for body in bodies:
        for row in body['mappings']:
            if 'pointerFileOffset'in row and struct.unpack_from('<Q',binary,row['pointerFileOffset'])[0]!=int(row['nativeVA'],16):raise ValueError('Original registered method pointer differs')
            if 'methodSpecFileOffset'in row:
                check(row,offset='methodSpecFileOffset',raw='methodSpecBytesHex',sha='unused')
                check(row,offset='genericMappingFileOffset',raw='genericMappingBytesHex',sha='unused')
    for wrapper in native['internalCallBindings']['nativeWrapperRegions']:
        for m in wrapper['methods']:
            if struct.unpack_from('<Q',binary,m['pointerFileOffset'])[0]!=int(wrapper['va'],16):raise ValueError('Original engine wrapper pointer differs')
    for key in native['internalCallBindings']['keys']:
        api=key['canonicalOriginalApi']
        if struct.unpack_from('<Q',binary,api['pointerFileOffset'])[0]!=int(key['canonicalWrapperEntryVA'],16):raise ValueError('Canonical original ICALL API entry differs')
        if key['va']=='0x185C837B0'and(api['declaringType'],api['method'])!=('UnityEngine.Time','get_frameCount'):raise ValueError('Containing-wrapper alias cannot replace exact Time API')
    if bind_icall_caches(bodies,native['internalCallBindings'])!=native['internalCallCacheBindings']:raise ValueError('Exact ICALL cache replay differs')
    for contract in native['exceptionContracts']:
        for row in contract['rawRegions']:check(row)
    if {r['entryVA']for r in native['exceptionContracts']}!={'0x182A8FC30','0x184A84950','0x184A85240','0x184A85860','0x184A85B00','0x184A86720','0x184A86AE0'}:raise ValueError('Selected FH4 entry inventory differs')
    if any(r['handlerVA']!='0x18068CF78'for r in native['exceptionContracts']):raise ValueError('Original FH4 language handler differs')
    if len(native['exceptionContracts'])!=7 or len(native['internalCallBindings']['keys'])!=12 or native['parameterDefaults']:raise ValueError('Native EH/ICALL/default inventory differs')
    return bodies,ranges


def numeric_witnesses(native,bodies):
    token=0x06001858
    method=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
    instructions=[i for b in bodies if any(m['methodDefinitionIndex']==method['methodIndex']for m in b['mappings'])for i in b['instructions']]
    defaults=['mov dword ptr [rcx+10h],3E99999Ah','mov dword ptr [rcx+14h],447A0000h','mov dword ptr [rcx+18h],42B40000h','mov dword ptr [rcx+20h],1']
    witnesses=[]
    for text in defaults+['cvttss2si eax,xmm0']:
        matches=[i for i in instructions if i['text']==text]
        if len(matches)!=1:raise ValueError('Original exact scalar initializer/conversion instruction differs')
        witnesses.append(matches[0])
    if [(r['va'],r['bytesHex'])for r in native['selectedDataConstants']]!=[('0x186A1F308','0000803f'),('0x186A1FC04','00003343')]:raise ValueError('Original FOV bound scalar reads differ')
    return {'originalMethodToken':'0x06001858','instructions':witnesses,'fovBounds':native['selectedDataConstants'],
        'scope':'Native constructor publishes near0.3/far1000/FOV90/Skybox1 before camera reads and truncates depth with CVTTSS2SI. Explicit source bounds preserve invalid-conversion Int32.MinValue on the current CLR.'}


def guards(texts,native,bodies,original,recovered):
    passed=[]
    def rejects(label,action):
        try:action()
        except (ValueError,KeyError,IndexError,TypeError):passed.append({'mutation':label,'status':'rejected'});return
        raise ValueError('Negative guard accepted mutation: '+label)
    def source_mutation(label,owner,before,after):
        changed=dict(texts)
        if before not in changed[owner]:raise ValueError('Negative source witness absent')
        changed[owner]=changed[owner].replace(before,after,1)
        rejects(label,lambda:validate_source(changed,native))
    source_mutation('render phase order','CameraRenderer','_presenter.Render();','_presenter.PostRender();')
    source_mutation('FOV clamp','CameraRenderer','value < 1f','value < 0f')
    source_mutation('implicit static initializer','CameraRenderer','[rs] CameraRenderer.Cull','changed marker')
    source_mutation('instance scalar default','CameraOutputSettings','_nearPlane = 0.3f;','_nearPlane = 1f;')
    source_mutation('instance collection initializer','CameraRenderer','_renderers = new();','_renderers = null;')
    source_mutation('native field offset','CameraRenderer','Offset = "0x50"','Offset = "0x58"')
    source_mutation('field token association','CameraRenderer','Token = "0x40018F7"','Token = "0x40018F6"')
    def root(v):return next(t for t in v['types']if t['name']=='RenderStackStructure.Core.CameraRenderer')
    def cctor(v):return next(m for m in root(v)['methods']if '::.cctor()'in m['signature'])
    def swap(xs,key):xs[0][key],xs[1][key]=xs[1][key],xs[0][key]
    mutations=[
        ('type BeforeFieldInit',lambda v:root(v).__setitem__('flags',root(v)['flags']^0x100000)),
        ('type packing',lambda v:root(v).__setitem__('packingSize',4)),
        ('type attributes',lambda v:root(v)['attributes'].append('unexpected')),
        ('type tokens',lambda v:swap(v['types'],'originalToken')),
        ('method tokens',lambda v:swap(root(v)['methods'],'originalToken')),
        ('method flags',lambda v:root(v)['methods'][0].__setitem__('flags',0)),
        ('method implementation flags',lambda v:root(v)['methods'][0].__setitem__('implementationFlags',1)),
        ('method return attributes',lambda v:root(v)['methods'][0]['returnAttributes'].append('unexpected')),
        ('field tokens',lambda v:swap(root(v)['fields'],'originalToken')),
        ('field flags',lambda v:root(v)['fields'][0].__setitem__('flags',0)),
        ('property tokens',lambda v:swap(root(v)['properties'],'originalToken')),
        ('implicit cctor IL',lambda v:cctor(v)['body'].__setitem__(0,'IL_0000: ldstr "changed"')),
        ('unannotated initializer token',lambda v:cctor(v).__setitem__('originalToken','0x0600199D')),
    ]
    for label,mutate in mutations:
        a=copy.deepcopy(original);b=copy.deepcopy(recovered);mutate(b)
        rejects(label,lambda a=a,b=b:compare_contracts(a,b,native))
    changed=copy.deepcopy(original);swap(root(changed)['methods'],'originalToken')
    rejects('native method annotation association',lambda:bind_native(changed,native))
    changed=copy.deepcopy(native);changed['declarations'][0]['flags']^=1
    rejects('native original type flags',lambda:bind_native(copy.deepcopy(original),changed))
    changed=copy.deepcopy(original);swap(root(changed)['properties'],'originalToken')
    rejects('native original property token association',lambda:bind_native(changed,native))
    changed=copy.deepcopy(native);next(p for t in changed['declarations']for p in t['properties'])['attrs']^=1
    rejects('native original property flags',lambda:bind_native(copy.deepcopy(original),changed))
    changed=copy.deepcopy(native);next(p for t in changed['declarations']for p in t['properties'])['getterToken']=None
    rejects('native original property accessor',lambda:bind_native(copy.deepcopy(original),changed))
    changed=copy.deepcopy(bodies);next(b for b in changed if len(b['instructions'])>1)['instructions'].pop(0)
    rejects('native CFG truncation',lambda:validate_fragments(changed,{int(r['targetVA'],16)for r in native['externalTailTransfers']}))
    changed=copy.deepcopy(native['internalCallBindings'])
    load=int(native['internalCallCacheBindings'][0]['registeredWrapperLookupSites'][0]['cacheLoadVA'],16)
    next(i for w in changed['nativeWrapperRegions']for i in w['instructions']if i['address']==load)['memoryAddress']=0
    rejects('ICALL cache identity',lambda:bind_icall_caches(bodies,changed))
    changed=copy.deepcopy(native);changed['selectedDataConstants'][0]['bytesHex']='00000000'
    rejects('native FOV scalar',lambda:numeric_witnesses(changed,bodies))
    changed=copy.deepcopy(bodies)
    for b in changed:
        for i in b['instructions']:
            if i['text']=='cvttss2si eax,xmm0':i['text']='cvtss2si eax,xmm0'
    rejects('native depth conversion instruction',lambda:numeric_witnesses(native,changed))
    compare_contracts(copy.deepcopy(original),copy.deepcopy(recovered),native)
    return passed


def permanent_inputs():
    project=ROOT/PROJECT;folder=project.parent
    inputs=[Path(__file__),project,ROOT/'Directory.Build.props',ROOT/'src/RenderStack/.type-reference-map.json',ROOT/'evidence/registration-feasibility.json']
    inputs += [(folder/item.attrib['Include']).resolve()for item in ET.parse(project).getroot().iter('Compile')]
    inputs += [p for p in folder.glob('*')if p.is_file()]
    # The fixture derivation templates and imported readers are permanent inputs too.
    inputs += [p for p in (ROOT/'tools/verify-renderstack-feature-context').glob('*.cs')]
    inputs += [ROOT/'tools'/name for name in ['inspect_renderstack_camera_renderer.py','inspect_renderstack_camera_renderer_eh.py','recover_renderstack_camera_renderer.py','inspect_renderstack_camera_resources_recovery.py','inspect_renderstack_camera_resources_dependencies.py','inspect_renderstack_constant_buffer_dependencies.py','inspect_renderstack_leaf_accessors.py','inspect_renderstack_presenters.py','inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','recover_renderstack_volumes.py','inspect_simple_methods.py','read_global_events_contracts.ps1','Prepare-AnimationReferences.ps1']]
    inputs += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    inputs += [Path(module.__file__)for module in list(sys.modules.values())if getattr(module,'__file__',None)and Path(module.__file__).suffix=='.py'and Path(module.__file__).resolve().is_relative_to(ROOT/'tools')]
    return list(dict.fromkeys(p.resolve()for p in inputs))


def main():
    out=ROOT/'out/renderstack-camera-renderer/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()]
    native=collect();native_identity=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]
    generated += [c['decoderHelper']for c in native['exceptionContracts']]+[native['internalCallBindings']['completeWrapperDecoder']]
    if native['summary']!={'types':12,'methods':69,'fields':23,'genericMappings':2,'nativeEntryBodies':50,'nativeFragmentRanges':70}:raise ValueError('Selected native inventory differs')
    bodies,ranges=check_ranges(native);numeric=numeric_witnesses(native,bodies)
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};validate_source(texts,native)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config],log)
        marker=re.search(r'^RENDERSTACK_CAMERA_RENDERER_OK checks=(\d+)$',output,re.M)
        if not marker:raise ValueError('Actual-source behavior marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(marker[1]),'log':identity(log)})
    original,recovered=read_contracts(out)
    contract_inputs=[identity(out/'selected-contracts.json'),identity(out/'read-selected-contracts.ps1'),identity(ROOT/'out/managed/VerifyRenderStackCameraRenderer/Release/net9.0/GameAssembly.RenderStackCameraRenderer.Verification.dll')]
    contract=compare_contracts(copy.deepcopy(original),copy.deepcopy(recovered),native)
    negative=guards(texts,native,bodies,original,recovered)
    bindings=bind_native(original,native);dummy_tokens={r['originalToken']:r['dummyToken']for r in bindings}
    records=[];reviewed=[]
    for t in native['declarations']:
        name=owner_name(t);source=SOURCES['CameraRenderer'if t['name']=='<>O'else t['name']]
        if t['name']not in ('AntialiasingSettings','UpscalerSettings','IFeatureRenderer'):
            reviewed.append({'declaringType':name,'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':source,'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
        for m in t['methods']:
            rid=m['token']&0xffffff
            if rid not in BODIES:continue
            regions=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])]
            if not regions:raise ValueError('Reviewed method lacks original native entry')
            records.append({'originalToken':f"0x{m['token']:08X}",'dummyToken':dummy_tokens[f"0x{m['token']:08X}"],'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],'declaringType':name,'method':m['name'],'sourceFile':source,'nativeRvas':sorted({r['rva']for r in regions}),'nativeBodies':regions,'body':BODIES[rid][1],'sourceBodyNormalizedSha256':hashlib.sha256(normalized(BODIES[rid][1]).encode()).hexdigest(),'status':'managed-verified'})
    if len(records)!=49 or len(reviewed)!=9:raise ValueError('New body/complete type count differs')
    for row in before+generated+contract_inputs+[native_identity]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Proof input changed during verification: '+row['path'])
    check_ranges(native)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'49 new CameraRenderer/direct-helper bodies, nine complete concrete types including one generated cache, thirteen prior leaves and seven unchanged abstract declarations. Actual renderer/context/image-effect/order/pool/camera/volume sources compile together against external recording fixtures.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_identity,'proofTool':identity(Path(__file__)),'methods':records,'reviewedTypes':reviewed,
        'sourceFiles':[{'sourceFile':path,'sha256':identity(ROOT/'src/RenderStack'/path)['sha256']}for path in SOURCES.values()],
        'contractComparison':{**contract,'status':'passed','retainedContracts':identity(out/'selected-contracts.json'),'derivedReader':identity(out/'read-selected-contracts.ps1'),
            'verifierAssembly':identity(ROOT/'out/managed/VerifyRenderStackCameraRenderer/Release/net9.0/GameAssembly.RenderStackCameraRenderer.Verification.dll'),
            'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),'nativeBindings':bindings},
        'mutationGuards':negative,'numericWitnesses':numeric,'counts':{'newMethods':49,'completeClasses':9,'declarationTypes':12,'declarationMethods':69,'fields':23,'retainedReviewedLeaves':13,'abstractDeclarations':7,'nativeEntries':50,'nativeFragments':70,'opaqueIcallKeys':12,'exceptionContracts':7,'checkedRawRanges':ranges,'unknownSelectedBodies':0},
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,'generatedInputs':generated,'fixtureBoundary':'Actual CameraRenderer, FeatureContext, ImageEffects, CameraScope, VolumeValue, render order/pool/resources and constant buffers execute together. Unity camera/object/time/profiling/graphics APIs record calls and support injected failure; no original native/client/engine/GPU execution.'},
        'verificationInputConsistency':'Permanent source/project/fixture derivation/reader/original PE/metadata/header/registration/DummyDll inputs captured before collection and rehashed after checks. Every retained code/key/scalar/unwind/EH/enum/offset range and registered pointer rebound before and after checks.',
        'limitations':['No original client/native/Unity/GPU execution, full RenderStack build or ABI compatibility is claimed.','Original x64 CVTTSS2SI invalid/out-of-range depth conversion is represented explicitly as Int32.MinValue; current CLR ordinary float casts differ.','Seven selected FH4 closures retain original language-handler/maps/funclets and cover enumerator cleanup; external runtime/engine callees remain boundaries.','Unused CullMarker is initialized exactly; no dynamic profiling scope is inferred in Cull. Abstract settings/interface declarations remain partial coverage.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'output':PROOF,'newMethods':49,'completeClasses':9,'checksPerConfiguration':runs[0]['checks'],'mutationGuards':len(negative),'status':'passed'}))


if __name__=='__main__':main()
