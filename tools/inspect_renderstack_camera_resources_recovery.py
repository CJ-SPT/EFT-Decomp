"""Verify native-bound camera resources and their utility lifetime closure."""
import copy
import hashlib
import json
from pathlib import Path
import re
import subprocess
import struct
from inspect_buffers_recovery import identity
from inspect_renderstack_camera_resources import collect
from inspect_renderstack_choice_time_recovery import member_body, normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-camera-resources/VerifyRenderStackCameraResources.csproj'
PROOF='evidence/renderstack-camera-resources-recovery.json'
SOURCES={
    'DynamicRenderTarget':'RenderStackStructure/Core/DynamicRenderTarget.cs',
    'CameraTarget':'RenderStackStructure/Core/CameraTarget.cs',
    'CameraConstant':'RenderStackStructure/Core/CameraConstant.cs',
    'CameraConstantBuffer':'RenderStackStructure/Core/CameraConstantBuffer.cs',
    'RenderStackUtils':'RenderStackStructure/Utils/RenderStackUtils.cs',
}
EXPECTED={
0x188D:'return _renderTexture.descriptor;',
0x188E:'return new Vector2Int(_renderTexture.width, _renderTexture.height);',
0x188F:'''
_renderTexture = new RenderTexture(size.x, size.y, 24, format)
{
    name = name,
    enableRandomWrite = true,
    filterMode = FilterMode.Point,
};
_renderTexture.Create();
''',
0x1890:'''
_renderTexture.Release();
_renderTexture.width = size.x;
_renderTexture.height = size.y;
_renderTexture.Create();
''',
0x1891:'return target._renderTexture;',
0x1892:'return new RenderTargetIdentifier(target._renderTexture);',
0x1893:'return target._renderTexture;',
0x1894:'RenderStackUtils.ReleaseAndDestroyRt(ref _renderTexture);',
0x18EE:'''
_camera = camera;
_assigned = camera.targetTexture;
''',
0x18EF:'''
if (!IsManualRender(target))
{
    Assign(target);
}
''',
0x18F0:'''
RenderTexture current = _camera.targetTexture;
return current && !ReferenceEquals(current, _assigned) && ReferenceEquals(target, _assigned);
''',
0x18F1:'''
if (!ReferenceEquals(_camera.targetTexture, target))
{
    _camera.targetTexture = target;
}
_assigned = target;
''',
0x1975:'''
Matrix4x4 matrix = camera.nonJitteredProjectionMatrix * camera.worldToCameraMatrix;
GeometryUtility.CalculateFrustumPlanes(in matrix, planes.AsSpan());
''',
0x1976:'''
Matrix4x4 view = camera.worldToCameraMatrix;
Matrix4x4 projection = GL.GetGPUProjectionMatrix(camera.projectionMatrix, true);
Matrix4x4 nonJittered = GL.GetGPUProjectionMatrix(camera.nonJitteredProjectionMatrix, true) * view;
Vector3 position = camera.transform.position;
CameraConstant result = default;
result.View = view;
result.Projection = projection;
result.ViewProjection = projection * view;
result.NonJitteredViewProjection = nonJittered;
result.PreviousNonJitteredViewProjection = nonJittered;
result.Position = new Vector4(position.x, position.y, position.z, MathF.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad));
result.Params = new Vector4(
    camera.nearClipPlane,
    camera.farClipPlane,
    camera.orthographic ? 1f : 0f,
    camera.orthographic ? 0.5f / Mathf.Max(camera.orthographicSize, 0.0001f) : 0f
);
result.InputSize = Size(inputSize);
result.FrustumPlane0 = Plane(planes[0]);
result.FrustumPlane1 = Plane(planes[1]);
result.FrustumPlane2 = Plane(planes[2]);
result.FrustumPlane3 = Plane(planes[3]);
result.FrustumPlane4 = Plane(planes[4]);
result.FrustumPlane5 = Plane(planes[5]);
result.LodParams = new Vector4(QualitySettings.lodBias, 0f, 0f, 0f);
return result;
''',
0x1977:'''
int width = Mathf.Max(size.x, 1);
int height = Mathf.Max(size.y, 1);
return new Vector4(width, height, 1f / width, 1f / height);
''',
0x1978:'return new Vector4(plane.normal.x, plane.normal.y, plane.normal.z, plane.distance);',
0x1979:'''
_buffer = new ConstantBuffer<CameraConstant>(default, CameraConstant.Name);
_planes = new Plane[6];
_frame = -1;
''',
0x197A:'return _buffer;',
0x197C:'return Position__BackingField;',
0x197D:'Position__BackingField = value;',
0x197E:'''
CameraConstant.CalculateFrustumPlanes(camera, _planes);
CameraConstant data = CameraConstant.Create(camera, inputSize, _planes);
if (HasHistory(inputSize))
{
    data.PreviousNonJitteredViewProjection = _previous;
}
_previous = data.NonJitteredViewProjection;
_inputSize = inputSize;
_frame = Time.frameCount;
Position = data.Position;
_buffer.Data = data;
''',
0x197F:'_buffer.Dispose();',
0x1980:'return _frame >= 0 && unchecked(Time.frameCount - _frame) <= 1 && inputSize == _inputSize;',
0x12A4:'''
if (texture)
{
    texture.Release();
    SafeDestroy(texture);
    texture = null;
}
''',
0x12A5:'''
if (obj)
{
    if (Application.isPlaying)
    {
        UnityEngine.Object.Destroy(obj);
    }
    else
    {
        UnityEngine.Object.DestroyImmediate(obj);
    }
}
''',
0x12A9:'''
MainTexId = Shader.PropertyToID("_MainTex");
UseProj = USE_PROJ.OFFSETED;
''',
}

def source_for(low):
    if 0x188D<=low<=0x1894:return SOURCES['DynamicRenderTarget']
    if 0x18EE<=low<=0x18F1:return SOURCES['CameraTarget']
    if 0x1975<=low<=0x1978:return SOURCES['CameraConstant']
    if 0x1979<=low<=0x1980:return SOURCES['CameraConstantBuffer']
    return SOURCES['RenderStackUtils']


def install():
    texts={name:(ROOT/'src/RenderStack'/name).read_text()for name in SOURCES.values()}
    for low,body in EXPECTED.items():
        name=source_for(low);text=texts[name];number=0x06000000|low;a,start,end=member_body(text,number)
        if low==0x12A9:
            token_start=text.rfind('    [Token',0,a)
            text=text[:token_start]+'''    // Original generated static initializer: token=0x060012A9, nativeRVA=0x4B79AD0.
    // Field initializers preserve its two assignments and original BeforeFieldInit declaration.
    // Evidence: evidence/renderstack-camera-resources-recovery.json.
'''+text[end:]
            text=text.replace('private static readonly int MainTexId;', 'private static readonly int MainTexId = Shader.PropertyToID("_MainTex");')
            text=text.replace('public static USE_PROJ UseProj;', 'public static USE_PROJ UseProj = USE_PROJ.OFFSETED;')
        else:
            match=re.search(r'RVA = "([^"]+)"',text[a:start])
            if not match:raise ValueError('Selected original RVA absent')
            text=text[:start]+'{\n        // Reimplemented token='+f'0x{number:08X}'+' nativeRVA='+match[1]+'.\n        // Evidence: '+PROOF+'.\n'+body.strip()+'\n    }'+text[end:]
        texts[name]=text
    for name,text in texts.items():
        if name==SOURCES['DynamicRenderTarget']:text=text.replace('using Il2CppDummyDll;','using Il2CppDummyDll;\nusing RenderStackStructure.Utils;')
        if name==SOURCES['RenderStackUtils']:
            text=text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.',
                '// MIXED GAME SOURCE. Reviewed camera-resource lifetime helpers; other members remain unresolved.\n// Evidence: evidence/renderstack-camera-resources-recovery.json.')
        else:
            lines=text.splitlines();lines[0]='// RECONSTRUCTED GAME SOURCE. Original declarations and native-backed camera resource methods.'
            lines[1]='// Evidence: evidence/renderstack-camera-resources-recovery.json.';text='\n'.join(lines)+'\n'
        (ROOT/'src/RenderStack'/name).write_text(text,encoding='utf-8',newline='\n')


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Verification failed: '+str(log)+'\n'+result.stdout+result.stderr)
    return result.stdout


def shape(value):
    if isinstance(value,list):return [shape(v)for v in value]
    if isinstance(value,dict):return {k:shape(v)for k,v in value.items()if k not in {'token','body'}}
    return value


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
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.Core.CameraTarget','RenderStackStructure.Core.DynamicRenderTarget','RenderStackStructure.Core.CameraConstant','RenderStackStructure.Core.CameraConstantBuffer','RenderStackStructure.Utils.RenderStackUtils','RenderStackStructure.Utils.RenderStackUtils/USE_PROJ') } | ForEach-Object {"
    if text.count(before)!=1:raise ValueError('Cecil type template changed')
    text=text.replace(before,after)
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
    assembly=ROOT/'out/managed/VerifyRenderStackCameraResources/Release/net9.0/GameAssembly.RenderStackCameraResources.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'contract-reader.log')
    return json.loads(path.read_text(encoding='utf-8-sig'))


def compare_contracts(original,recovered):
    a={t['name']:t for t in original['types']};b={t['name']:t for t in recovered['types']}
    if set(a)!=set(b)or len(a)!=6:raise ValueError('Camera/helper declaration selection differs')
    representations=[];counts={'types':6,'methods':0,'fields':0}
    for name in sorted(a):
        old=a[name];new=b[name]
        if old['originalToken']!=new['originalToken']:raise ValueError('Original type token/owner identity differs')
        if name=='RenderStackStructure.Utils.RenderStackUtils':
            selected={'0x060012A4','0x060012A5','0x060012A9'}
            old['methods']=[m for m in old['methods']if m['originalToken']in selected]
            initializer=[m for m in new['methods']if m['signature']=='System.Void RenderStackStructure.Utils.RenderStackUtils::.cctor()']
            if len(initializer)!=1 or initializer[0]['originalToken']is not None:raise ValueError('Implicit utility cctor representation differs')
            body=initializer[0]['body']
            operations=[re.sub(r'^IL_[0-9a-fA-F]+: ','',i)for i in body]
            if operations!=['ldstr "_MainTex"','call System.Int32 UnityEngine.Shader::PropertyToID(System.String)',
                'stsfld System.Int32 RenderStackStructure.Utils.RenderStackUtils::MainTexId','ldc.i4.0',
                'stsfld RenderStackStructure.Utils.RenderStackUtils/USE_PROJ RenderStackStructure.Utils.RenderStackUtils::UseProj','ret']:
                raise ValueError('Implicit utility cctor exact IL operation/order/operands differ')
            initializer[0]['originalToken']='0x060012A9'
            new['methods']=[m for m in new['methods']if m['originalToken']in selected]
            representations.append({'originalToken':'0x060012A9','source':'Original generated .cctor represented by guarded static field initializers; exact signature/6ILinstructions and BeforeFieldInit flag retained. Original token/RVA remains a provenance comment.'})
        for field in new['fields']:
            if field['originalToken']=='0x040018ED':
                old_field=next(f for f in old['fields']if f['originalToken']==field['originalToken'])
                if old_field['name']!='<Position>k__BackingField'or field['name']!='Position__BackingField':raise ValueError('Camera backing-field alias differs')
                field['name']=old_field['name'];representations.append({'originalToken':'0x040018ED','sourceName':'Position__BackingField','originalName':old_field['name']})
            if name.endswith('/USE_PROJ')and field['name']=='value__'and field['originalToken']is None:
                counterpart=next(f for f in old['fields']if f['name']=='value__')
                field['originalToken']=counterpart['originalToken']
                representations.append({'originalToken':counterpart['originalToken'],'source':'Compiler-generated enum value__ field is bound by exact owner/name/type/flags, without a fake applied source attribute.'})
        for record in [old,new]:record['methods'].sort(key=lambda m:m['signature'])
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            originals={member['originalToken']:member[key]for member in old[category]}
            if len(originals)!=len(old[category]):raise ValueError('Original declaration token set is ambiguous')
            for member in new[category]:
                if originals.get(member['originalToken'])!=member[key]:raise ValueError('Original member token/owner/signature association differs')
        if shape(old)!=shape(new):raise ValueError('Strict camera/selected utility declaration differs: '+name)
        counts['methods']+=len(old['methods']);counts['fields']+=len(old['fields'])
    if counts!={'types':6,'methods':27,'fields':32}:raise ValueError('Independent complete/selected declaration counts differ')
    return representations,counts


def permanent_inputs():
    inputs=[ROOT/'src/RenderStack'/name for name in SOURCES.values()]
    inputs += [ROOT/'src/RenderStack/RenderStackStructure/Core/Collections'/name for name in
        ['ConstantBuffer.cs','IBindGraphicsBuffer.cs','IDataGraphicsBuffer.cs']]
    inputs += [ROOT/PROJECT,ROOT/'Directory.Build.props',Path(__file__)]
    inputs += [ROOT/'tools/verify-renderstack-camera-resources'/name for name in ['Program.cs','Fixtures.cs','CameraFixtures.cs','RenderUtilsFixtures.cs']]
    inputs += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        ROOT/'evidence/registration-feasibility.json',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',
        GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    inputs += [ROOT/'tools'/name for name in ['inspect_renderstack_camera_resources.py',
        'inspect_renderstack_camera_resources_dependencies.py','inspect_renderstack_constant_buffer_dependencies.py',
        'inspect_renderstack_bindings.py','inspect_renderstack_choice_time_recovery.py','inspect_buffers_recovery.py',
        'inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py',
        'inspect_registration.py','read_global_events_contracts.ps1','Prepare-AnimationReferences.ps1']]
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    return list(dict.fromkeys(inputs))


def native_type_name(contract):
    kind=contract['kind']
    if kind=='SZARRAY':name=native_type_name(contract['element'])+'[]'
    elif kind=='GENERICINST':name=native_type_name(contract['definition'])+'<'+','.join(native_type_name(t)for t in contract['arguments'])+'>'
    elif 'declaringType'in contract:name=native_type_name(contract['declaringType'])+'/'+contract['name']
    elif 'name'in contract:name=(contract.get('namespace','')+'.'if contract.get('namespace')else '')+contract['name']
    else:raise ValueError('Unbound selected native type contract: '+str(contract))
    return name+('&'if contract.get('byref')else '')


def bind_native_annotations(original,native):
    originals={t['originalToken']:t for t in original['types']};counts={'types':0,'methods':0,'fields':0};bindings=[]
    for declaration in native['declarations']:
        token=f"0x{declaration['token']:08X}";old=originals.get(token)
        owner=declaration['namespace']+'.'+declaration['name']
        if not old or old['name']!=owner or old['flags']!=declaration['flags']:
            raise ValueError('Original Cecil/native type token/owner/flags association differs')
        methods={m['originalToken']:m for m in old['methods']};fields={f['originalToken']:f for f in old['fields']}
        for method in declaration['methods']:
            token=f"0x{method['token']:08X}";m=methods.get(token)
            signature=native_type_name(method['returnTypeContract'])+' '+owner+'::'+method['name']+'('+','.join(native_type_name(p['typeContract'])for p in method['parameters'])+')'
            if not m or m['signature']!=signature or m['flags']!=method['flags']or m['implementationFlags']!=method['iflags']:
                raise ValueError('Original Cecil/native method token/owner/signature/flags association differs: '+token)
            if [p['name']for p in m['parameters']]!=[p['name']for p in method['parameters']]:raise ValueError('Original native parameter names differ')
            bindings.append({'originalToken':token,'dummyToken':m['token'],'declaringType':owner,
                'methodIndex':method['methodIndex'],'typeDefinitionIndex':declaration['typeDefinitionIndex'],'signature':signature})
            counts['methods']+=1
        for field in declaration['fields']:
            token=f"0x{field['token']:08X}";f=fields.get(token)
            if not f or f['name']!=field['name']or f['type']!=native_type_name(field['typeContract'])or f['flags']!=int(field['typeContract']['attrs'],16):
                raise ValueError('Original Cecil/native field token/owner/name/type/flags association differs: '+token)
            counts['fields']+=1
        counts['types']+=1
    if counts!={'types':5,'methods':27,'fields':28}:raise ValueError('Selected original/native declaration association counts differ')
    return counts,bindings


def guard_raw_ranges(native,bodies):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes();count=0
    def check(row,data=binary,offset_key='fileOffset',hex_key='bytesHex',sha_key='sha256'):
        nonlocal count
        raw=bytes.fromhex(row[hex_key]);offset=row[offset_key]
        if data[offset:offset+len(raw)]!=raw or(sha_key in row and hashlib.sha256(raw).hexdigest()!=row[sha_key]):
            raise ValueError('Retained original byte range/hash differs from current input')
        count+=1
    deps=native['cameraDependencies'];icalls=native['internalCallBindings']
    for row in bodies+native['dependencyNativeBodies']+icalls['nativeWrapperRegions']+icalls['keys']+\
        deps['registeredApiRegions']+deps['arithmeticNativeBodies']+deps['arithmeticContainingRegions']+deps['arithmeticJumpTables']+deps['arithmeticDataRanges']+deps['selectedScalarConstants']:
        check(row)
    for declaration in native['declarations']:
        row=declaration['fieldOffsetTableEvidence'];check(row)
        check(row,offset_key='registrationPointerFileOffset',hex_key='registrationPointerBytesHex',sha_key='unused')
    for row in deps['referencedEngineLayouts']:check(row['sizeRecord'])
    for row in deps['runtimeUsedFixtureEnums']:check(row,metadata,'metadataFileOffset',sha_key='unused')
    for body in bodies:
        for mapping in body['mappings']:
            if 'pointerFileOffset'in mapping:
                if struct.unpack_from('<Q',binary,mapping['pointerFileOffset'])[0]!=int(mapping['nativeVA'],16):
                    raise ValueError('Original registered selected method pointer differs')
                count+=1
    for row in deps['registeredApiRegions']:
        if struct.unpack_from('<Q',binary,row['pointerFileOffset'])[0]!=int(row['nativeVA'],16):raise ValueError('Original external API pointer differs')
        count+=1
    for key in icalls['keys']:
        api=key['canonicalOriginalApi']
        if struct.unpack_from('<Q',binary,api['pointerFileOffset'])[0]!=int(key['canonicalWrapperEntryVA'],16):raise ValueError('Original exact ICALL API registration differs')
        count+=1
    return count


def bind_source_offsets(native):
    result=[]
    for declaration in native['declarations']:
        source=SOURCES[declaration['name']];text=(ROOT/'src/RenderStack'/source).read_text()
        for field in declaration['fields']:
            token=field['token'];matches=list(re.finditer(r'\[Token\(Token = "0x0*'+f'{token:X}'+r'"\)\]',text,re.I))
            if len(matches)!=1:raise ValueError('Selected source field token absent or ambiguous')
            tail=text[matches[0].end():];next_token=tail.find('[Token(');region=tail[:next_token]if next_token>=0 else tail
            offset=re.search(r'\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]',region)
            if field['typeContract']['attrs']=='0x8056':
                if field['name']!='Name'or offset or 'public const string Name = "RsCameraCB";'not in region:raise ValueError('Original camera literal declaration differs')
                continue
            adjustment=16 if declaration['name']=='CameraConstant'else 0
            expected=field['nativeOffset']-adjustment
            if not offset or int(offset[1],16)!=expected:raise ValueError('Source field-offset annotation/native registration differs')
            result.append({'originalToken':f'0x{token:08X}','declaringType':declaration['namespace']+'.'+declaration['name'],
                'name':field['name'],'nativeRegisteredOffset':field['nativeOffset'],'sourceOffset':expected,'boxingHeaderAdjustment':adjustment})
    if len(result)!=27:raise ValueError('Original selected field-offset count differs')
    return result


def guard_declarations(original,recovered,native):
    def check(a,b):
        bind_native_annotations(a,native)
        return compare_contracts(a,b)
    representations,counts=check(copy.deepcopy(original),copy.deepcopy(recovered));negative=[]
    def select(value,name):return next(t for t in value['types']if t['name']==name)
    camera='RenderStackStructure.Core.CameraTarget';utils='RenderStackStructure.Utils.RenderStackUtils'
    def swap(items,key):items[0][key],items[1][key]=items[1][key],items[0][key]
    def initializer(v):return next(m for m in select(v,utils)['methods']if '::.cctor()'in m['signature'])
    mutants=[
        ('type flags',lambda v:select(v,camera).__setitem__('flags',select(v,camera)['flags']^0x100000)),
        ('type attributes',lambda v:select(v,camera)['attributes'].append('unexpected')),
        ('method flags',lambda v:select(v,camera)['methods'][0].__setitem__('flags',0)),
        ('method attributes',lambda v:select(v,camera)['methods'][0]['attributes'].append('unexpected')),
        ('field flags',lambda v:select(v,camera)['fields'][0].__setitem__('flags',0)),
        ('field attributes',lambda v:select(v,camera)['fields'][0]['attributes'].append('unexpected')),
        ('method token association',lambda v:swap(select(v,camera)['methods'],'originalToken')),
        ('field token association',lambda v:swap(select(v,camera)['fields'],'originalToken')),
        ('type token association',lambda v:swap(v['types'],'originalToken')),
        ('property token association',lambda v:swap(select(v,'RenderStackStructure.Core.CameraConstantBuffer')['properties'],'originalToken')),
        ('implicit initializer integer',lambda v:initializer(v)['body'].__setitem__(3,'IL_000f: ldc.i4.1')),
        ('implicit initializer order',lambda v:swap(initializer(v)['body'],None)),
        ('enum constant',lambda v:select(v,utils+'/USE_PROJ')['fields'][1].__setitem__('constant',7)),
        ('parameter signature',lambda v:select(v,camera)['methods'][0]['parameters'][0].__setitem__('type','System.Object')),
    ]
    for label,mutate in mutants:
        a=copy.deepcopy(original);b=copy.deepcopy(recovered)
        if label=='implicit initializer order':
            body=initializer(b)['body'];body[0],body[3]=body[3],body[0]
        else:mutate(b)
        try:check(a,b)
        except ValueError:negative.append({'mutation':label,'status':'rejected'})
        else:raise ValueError('Declaration guard accepted mutation: '+label)
    for label,key in [('native original type association','types'),('native original method association','methods'),('native original field association','fields')]:
        a=copy.deepcopy(original)
        if key=='types':swap(a['types'],'originalToken')
        else:swap(select(a,camera)[key],'originalToken')
        try:bind_native_annotations(a,native)
        except ValueError:negative.append({'mutation':label,'status':'rejected'})
        else:raise ValueError('Native association guard accepted swapped original token')
    check(copy.deepcopy(original),copy.deepcopy(recovered))
    return representations,counts,negative


def main():
    out=ROOT/'out/renderstack-camera-resources/final';out.mkdir(parents=True,exist_ok=True)
    snapshots=[identity(p)for p in permanent_inputs()]
    native=collect();deps=native['cameraDependencies'];icalls=native['internalCallBindings']
    generated=native['readerInputs']+[native['retainedNativeAnalysis'],native['retainedCallBindings'],icalls['decoder'],icalls['completeWrapperDecoder']]+deps['decoderInputs']
    generated.append(identity(ROOT/'evidence/renderstack-camera-resources-native.json'))
    if native['summary']!={'types':5,'methods':27,'fields':28,'genericMappings':0,'nativeEntryBodies':27,'nativeFragmentRanges':27,'specializedCallWrappers':1,'dependencyBodies':2}:
        raise ValueError('Selected native camera/helper inventory differs')
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text());raw_count=guard_raw_ranges(native,bodies)
    field_offsets=bind_source_offsets(native);runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_CAMERA_RESOURCES_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])!=627:raise ValueError('Actual-source camera verifier marker/count differs')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    original,recovered=read_contracts(out);representations,counts,negative=guard_declarations(original,recovered,native)
    native_counts,bindings=bind_native_annotations(original,native)
    methods=[]
    for low,expected in sorted(EXPECTED.items()):
        number=0x06000000|low;token=f'0x{number:08X}';source=source_for(low);text=(ROOT/'src/RenderStack'/source).read_text()
        declaration=next(d for d in native['declarations']if any(m['token']==number for m in d['methods']))
        m=next(m for m in declaration['methods']if m['token']==number);binding=next(b for b in bindings if b['originalToken']==token)
        if low==0x12A9:
            if 'private static readonly int MainTexId = Shader.PropertyToID("_MainTex");'not in text or 'public static USE_PROJ UseProj = USE_PROJ.OFFSETED;'not in text or 'Original generated static initializer: token=0x060012A9, nativeRVA=0x4B79AD0.'not in text:
                raise ValueError('Implicit original initializer source/provenance differs')
            body=expected.strip();header=binding['signature'];representation='Guarded source field initializers; exact original implicit .cctor signature, flags and ordered six IL operations independently checked.'
        else:
            a,start,end=member_body(text,number);header=text[a:start];lines=text[start+1:end-1].strip().splitlines()
            rva=re.search(r'RVA = "([^"]+)"',header)
            if not rva or [line.strip()for line in lines[:2]]!=[f'// Reimplemented token={token} nativeRVA={rva[1]}.','// Evidence: '+PROOF+'.']:
                raise ValueError('Selected original method source provenance differs: '+token)
            body='\n'.join(lines[2:]).strip();representation='Original annotated source method'
            if normalized(body)!=normalized(expected):raise ValueError('Reviewed camera source body differs: '+token)
        bound=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256']}for b in bodies if any(row['methodDefinitionIndex']==m['methodIndex']for row in b['mappings'])]
        if not bound:raise ValueError('Selected method lacks registered native body')
        if low!=0x12A9 and int(rva[1],16)not in {int(b['rva'],16)for b in bound}:
            raise ValueError('Source original Address RVA does not match its original registered native method')
        methods.append({**binding,'sourceFile':source,'method':m['name'],'signature':header.strip(),
            'nativeRvas':sorted({b['rva']for b in bound}),'nativeBodies':bound,'body':body,
            'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'sourceRepresentation':representation,'status':'managed-verified'})
    if len(methods)!=26:raise ValueError('Newly recovered method inventory differs')
    for name in SOURCES:
        if name!='RenderStackUtils'and 'UNRECOVERED IL2CPP BODY'in (ROOT/'src/RenderStack'/SOURCES[name]).read_text():raise ValueError('Complete camera type remains unresolved')
    for record in snapshots+generated:
        if identity(Path(record['path']))['sha256']!=record['sha256']:raise ValueError('Permanent input or generated native reader/artifact changed during proof: '+record['path'])
    if guard_raw_ranges(native,bodies)!=raw_count:raise ValueError('Original byte-range inventory changed')
    reviewed=[]
    for d in native['declarations']:
        if d['name']=='RenderStackUtils':continue
        reviewed.append({'declaringType':d['namespace']+'.'+d['name'],'typeDefinitionIndex':d['typeDefinitionIndex'],
            'originalTypeToken':f"0x{d['token']:08X}",'sourceFile':SOURCES[d['name']],'fieldCount':len(d['fields']),
            'methodCount':len(d['methods']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified',
        'scope':'Four complete camera resource types (24 original methods, one already reviewed leaf) and three selected RenderStackUtils lifetime/initialization methods;26 newly recovered bodies. Utils remains partial. No native/client/GPU execution.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':identity(ROOT/'evidence/renderstack-camera-resources-native.json'),
        'proofTool':identity(Path(__file__)),'methods':methods,
        'sourceFiles':[{'sourceFile':source,'sha256':identity(ROOT/'src/RenderStack'/source)['sha256']}for source in SOURCES.values()],
        'reviewedTypes':reviewed,'counts':{'newMethods':26,'selectedOriginalMethods':27,'completeCameraTypes':4,'cameraFields':25,'selectedUtilityFields':3},
        'contractComparison':{'status':'passed',**counts,'completeTypes':4,'selectedUtilityMethods':3,
            'flagsAttributesConstraintsDefaultsCompared':True,'tokenOwnerSignatureAssociationsCompared':True,
            'nativeOriginalAssociations':native_counts,'originalMethodBindings':bindings,'sourceRepresentations':representations,
            'fieldOffsetBindings':field_offsets,'negativeGuardChecks':negative,'retainedContracts':identity(out/'selected-contracts.json'),
            'readerTemplate':identity(ROOT/'tools/read_global_events_contracts.ps1'),'derivedReader':identity(out/'read-selected-contracts.ps1'),
            'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
            'verifierAssembly':identity(ROOT/'out/managed/VerifyRenderStackCameraResources/Release/net9.0/GameAssembly.RenderStackCameraResources.Verification.dll')},
        'managedVerification':{'project':PROJECT,'runs':runs,
            'scope':'Actual four camera types, selected utility helpers and previously recovered ConstantBuffer<T>/interfaces compile together. Explicit recording fixtures replace GPU/engine/object/math/native-array boundaries. Original GPU and engine implementations are not executed.',
            'scopedWarningSuppression':{'code':'CS0169','projectOnly':True,'originalFieldToken':'0x04001269',
                'field':'RenderStackStructure.Utils.RenderStackUtils.s_FullscreenTriangle','reason':'Original unused backing field retained; its separate utility getter0x06001295 remains unrecovered. No source field/API change or fake use is introduced.'}},
        'verificationInputs':snapshots,'generatedInputsRechecked':generated,'currentRawRangesChecked':raw_count,
        'inputConsistency':'All permanent inputs are hashed before native collection and rechecked after both configurations and independent Cecil checks. Closure includes PE/metadata/registration, collector/readers/headers, original DummyDLL/Cecil/Iced, contract template, Prepare script, raw/derived annotations, source/project/fixtures. Native ranges, scalar/table operands, field offset/size records, selected enum defaults and method-pointer slots are rechecked against current original bytes.',
        'reviewDecisions':[
            'CameraTarget preserves Unity liveness of the current target and raw reference identity for assigned/requested targets. Assignment publication follows the setter; a throwing setter retains previous assignment.',
            'Dynamic target construction allocates depth24, sets name/randomWrite/Point before field publication, then Create; the boolean result is ignored. ReCreate always releases, assigns width then height, and calls Create. No extra failure cleanup is added.',
            'ReleaseAndDestroyRt tests liveness, calls Release, rereads the ref argument for SafeDestroy, then clears it. A destroyed/null initial reference is retained; any exception preserves all earlier partial effects. SafeDestroy selects deferred/immediate destruction by Application.isPlaying.',
            'Utility implicit .cctor keeps BeforeFieldInit using static field initializers. Exact original signature/token comment and the ordered six emitted IL operations bind MainTexId PropertyToID(_MainTex), then UseProj0. No blanket flag or attribute normalization is used.',
            'Camera constants preserve matrix operand/camera getter order, repeated orthographic getter reads, signed input dimension clamp, half/minimum/degree scalar bytes, plane component copies and late lodBias read. Frustum planes use the original Span<Plane> external overload after matrix/camera reads.',
            'CameraConstant fields bind native registration offsets with the16-byte value-type boxing header removed. Actual managed fixture verification checks480-byte size and member positions; registered external vector/matrix/plane size/layout records are independently retained.',
            'ConstantBuffer allocation precedes planes allocation and frame=-1 initialization. Update stages frustum/data/history, commits previous/input size, reads frameCount, commits Position, then writes actual ConstantBuffer CPU/GPU data. GPU failures preserve prior history/position/CPU effects.',
            'HasHistory short-circuits negative stored frame, uses unchecked signed current-minus-stored delta<=1 without a lower bound, then compares input size. Rollback and wrapping behavior are retained.',
            'All14 selected opaque ICALL keys bind exact canonical original registered APIs, matching caller/wrapper cache slots, resolver, null-failure branch, store and indirect invocation. Broader wrapper regions may contain unrelated inlined APIs.',
            'Matrix product, zero-fill and single-precision tangent native helper regions and referenced operands are retained. Full containing arithmetic pdata bytes coexist with directly reachable fragments; indirect CRT dispatch remains an explicit external boundary.'
        ],
        'limitations':[
            'No original native/client, Unity engine or GPU code executes. Fixture failures establish selected call/state/exception order, not real engine reentrancy, driver, resource handles, safety or allocator behavior.',
            'Host MathF.Tan represents the observed single-precision tangent operation; bitwise CRT/FP-mode/NaN-payload/CPU-dispatch equivalence is not claimed. External matrix/GL/GeometryUtility/math semantics remain fixture boundaries.',
            'Full initial byte-fill pdata and referenced table bytes are retained, but indirect jump-table successor closure and complete CRT internals are not recovered. Default-zero struct source is supported by native zeroing calls and all field writes.',
            'Unity truthiness fixtures cover selected null/destroyed lifetime paths and raw reference identities only; complete native object lifetime semantics are external.',
            'Unused neighboring Utils declarations require signature-only fixture types. Only ReleaseAndDestroyRt, SafeDestroy and original implicit initializer are promoted; other Utils methods remain explicitly unresolved.',
            'BeforeFieldInit metadata and emitted initializer operations are preserved; CoreCLR-versus-AOT initializer scheduling is not asserted equivalent. Complete type coverage is limited to the four camera types.'
        ]}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'output':PROOF,'methods':26,'completeTypes':4,'checksPerConfiguration':627,'rawRangesChecked':raw_count,'status':'passed'}))


if __name__=='__main__':
    import sys
    if '--contracts'in sys.argv:
        out=ROOT/'out/renderstack-camera-resources/final';out.mkdir(parents=True,exist_ok=True)
        a,b=read_contracts(out);print(compare_contracts(a,b))
    else:main()
