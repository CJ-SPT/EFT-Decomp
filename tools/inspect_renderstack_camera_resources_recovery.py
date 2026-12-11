"""Static recovery data and helpers for RenderStack camera resources."""
import copy
import hashlib
from pathlib import Path
import re
import subprocess
import struct
from inspect_renderstack_choice_time_recovery import member_body
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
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


if __name__ == "__main__":
    import argparse

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--install", action="store_true", required=True)
    parser.parse_args()
    install()
