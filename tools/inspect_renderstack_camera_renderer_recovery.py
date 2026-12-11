"""Static recovery data and helpers for RenderStack camera renderer."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
from inspect_buffers_recovery import identity
from inspect_renderstack_camera_renderer import validate_fragments, bind_icall_caches
from inspect_renderstack_camera_resources_recovery import shape
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_camera_renderer import BODIES, INITIALIZERS, NATIVE
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
OWNER_NAMES=['RenderStackStructure.'+n for n in ['AntialiasingSettings','EmptyAntialiasing','EmptyAntialiasingSettings','EmptyUpscalerSettings','UpscalerSettings']]+['RenderStackStructure.Data.'+n for n in ['CameraInfo','CameraOutputSettings','CameraPurpose','CameraType']]+['RenderStackStructure.Core.'+n for n in ['CameraRenderer','CameraRenderer/<>O','IFeatureRenderer']]
ALIASES={'RenderStackStructure.Core.CameraRenderer/_003C_003EO':'RenderStackStructure.Core.CameraRenderer/<>O','_003C0_003E__NormalizeFov':'<0>__NormalizeFov',**{n+'__BackingField':'<'+n+'>k__BackingField' for n in ['Fov','Presenter','Camera','CameraType']}}
OLD_LEAVES={0x6C:('AntialiasingSettings','return _cameraPurpose;'),0x86:('EmptyUpscalerSettings','return true;'),0x93:('UpscalerSettings','return _cameraPurpose;'),0x184E:('CameraInfo','return Presenter__BackingField;'),0x184F:('CameraInfo','return Camera__BackingField;'),0x1850:('CameraInfo','return CameraType__BackingField;'),**{0x1852+i:('CameraOutputSettings','return '+n+';')for i,n in enumerate(['_nearPlane','_farPlane','_fov','_isOrthographic','_clearFlags','_depth'])},0x1984:('CameraRenderer','return Fov__BackingField;')}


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
