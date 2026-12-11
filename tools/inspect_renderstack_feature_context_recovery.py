"""Static recovery data and helpers for RenderStack feature context."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
from inspect_renderstack_choice_time_recovery import member_body
from inspect_renderstack_camera_resources_recovery import shape, native_type_name
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROOF='evidence/renderstack-feature-context-recovery.json'
SOURCES={'CameraScope':'RenderStackStructure/Core/CameraScope.cs','FeatureContext':'RenderStackStructure/Core/FeatureContext.cs'}
EXPECTED={
0x199E:'''_camera = camera;
_beforeGBuffer = new CommandBuffer { name = "[rs] Camera Shader State (Deferred)" };
_beforeForwardOpaque = new CommandBuffer { name = "[rs] Camera Shader State (Forward)" };
_camera.AddCommandBuffer(CameraEvent.BeforeGBuffer, _beforeGBuffer);
_camera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, _beforeForwardOpaque);
RebuildBuffers();''',
0x199F:'''if (_taaEnabled != taaEnabled || _dlssEnabled != dlssEnabled)
{
    _taaEnabled = taaEnabled;
    _dlssEnabled = dlssEnabled;
    RebuildBuffers();
}''',
0x19A0:'''if (_camera)
{
    _camera.RemoveCommandBuffer(CameraEvent.BeforeGBuffer, _beforeGBuffer);
    _camera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, _beforeForwardOpaque);
}
_beforeGBuffer.Dispose();
_beforeForwardOpaque.Dispose();''',
0x19A1:'''FillBuffer(_beforeGBuffer);
FillBuffer(_beforeForwardOpaque);''',
0x19A2:'''commandBuffer.Clear();
SetKeyword(commandBuffer, TaaKeyword, _taaEnabled);
SetKeyword(commandBuffer, DlssKeyword, _dlssEnabled);''',
0x19A3:'''if (enabled)
{
    commandBuffer.EnableShaderKeyword(keyword);
}
else
{
    commandBuffer.DisableShaderKeyword(keyword);
}''',
0x19AA:'return _presenter.ScreenSize;',
0x19AB:'''CameraData__BackingField = new CameraConstantBuffer();
var cameraHandle = new UnityCameraHandle(cameraInfo.Camera);
_presenter = presenter;
_upscaler = new EmptyUpscaler();
_renderOrderManager = new RenderOrderManager(cameraHandle, orderProfile);
Camera__BackingField = cameraInfo.Camera;
CameraType__BackingField = cameraInfo.CameraType;
CameraName__BackingField = Camera.name;
TargetPool__BackingField = new TargetPool();
TargetFormat__BackingField = Camera.allowHDR ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
ApplySettings(outputSettings);''',
0x19AC:'''_renderOrderManager.Clear();
CameraData.Dispose();''',
0x19AD:'_upscaler = upscaler;',
0x19AE:'''Camera.nearClipPlane = settings.NearPlane;
Camera.farClipPlane = settings.FarPlane;
Camera.clearFlags = settings.ClearFlags;
Camera.fieldOfView = settings.FOV;
Camera.orthographic = settings.IsOrthographic;
Camera.depth = settings.Depth;''',
0x19AF:'TargetPool.Reset();',
0x19B0:'''commandBuffer.name = "[rs] " + commandBuffer.name;
_renderOrderManager.AddCommandBuffer(point, commandBuffer);''',
0x19B1:'_renderOrderManager.RemoveCommandBuffer(point, commandBuffer);',
0x19B2:'''if (!_upscaler.IsEmpty() && _renderOrderManager.GetOrder(_upscaler.InjectionPoint) < _renderOrderManager.GetOrder(injectionPoint))
{
    return _upscaler.HighResTarget;
}
return BuiltinRenderTextureType.CurrentActive;''',
0x19B3:'''if (!_upscaler.IsEmpty() && _renderOrderManager.GetOrder(_upscaler.InjectionPoint) < _renderOrderManager.GetOrder(injectionPoint))
{
    return _upscaler.HighResTarget;
}
return BuiltinRenderTextureType.CameraTarget;''',
0x19B4:'''return _upscaler.IsEmpty() ? ScreenSize : _upscaler.LowResTarget.Size;''',
0x19B5:'''if (!_upscaler.IsEmpty() && _renderOrderManager.GetOrder(_upscaler.InjectionPoint) >= _renderOrderManager.GetOrder(injectionPoint))
{
    return _upscaler.LowResTarget.Size;
}
return ScreenSize;''',
0x19B6:'''source = GetCurrentActive(point);
destination = GetCameraTarget(point);
descriptor = GetActiveTargetDescriptor(point);''',
0x19B7:'''if (!_upscaler.IsEmpty())
{
    return _renderOrderManager.GetOrder(_upscaler.InjectionPoint) < _renderOrderManager.GetOrder(injectionPoint)
        ? _upscaler.HighResTarget.Descriptor
        : GetTargetDescriptor(_upscaler.LowResTarget.Size);
}
return GetTargetDescriptor(ScreenSize.x, ScreenSize.y);''',
0x19B8:'return GetTargetDescriptor(size.x, size.y);',
0x19B9:'''return new RenderTextureDescriptor(width, height, TargetFormat, depthBits)
{
    dimension = TextureDimension.Tex2D,
    volumeDepth = 1,
    shadowSamplingMode = ShadowSamplingMode.None,
    vrUsage = VRTextureUsage.None,
    msaaSamples = 1,
    memoryless = RenderTextureMemoryless.None,
    useMipMap = false,
    autoGenerateMips = false,
    enableRandomWrite = false,
};''',
}


def source_for(low):return SOURCES['CameraScope'if low<=0x19A3 else 'FeatureContext']


def install():
    texts={name:(ROOT/'src/RenderStack'/name).read_text()for name in SOURCES.values()}
    for low,body in EXPECTED.items():
        source=source_for(low);text=texts[source];token=0x06000000|low;a,start,end=member_body(text,token)
        rva=re.search(r'RVA = "([^"]+)"',text[a:start])
        if not rva:raise ValueError('Original source Address absent')
        text=text[:start]+'{\n// Reimplemented token='+f'0x{token:08X}'+' nativeRVA='+rva[1]+'.\n// Evidence: '+PROOF+'.\n'+body.strip()+'\n}'+text[end:]
        texts[source]=text
    for source,text in texts.items():
        if source==SOURCES['FeatureContext']:
            text=text.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.','// REIMPLEMENTED GAME SOURCE. Native-backed feature context; original reviewed leaves retain their evidence.')
        else:
            text=text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.','// REIMPLEMENTED GAME SOURCE. Native-backed camera keyword scope and command-buffer lifetime.')
            text=text.replace('// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.','// Evidence: '+PROOF+'.')
        (ROOT/'src/RenderStack'/source).write_text(text,encoding='utf-8',newline='\n')


def compare_contracts(original,recovered):
    a={t['name']:t for t in original['types']};b={t['name']:t for t in recovered['types']}
    expected={'RenderStackStructure.Core.CameraScope','RenderStackStructure.Core.FeatureContext'}
    if set(a)!=expected or set(b)!=expected:raise ValueError('Complete context/scope declaration inventory differs')
    aliases=[];counts={'types':2,'methods':0,'fields':0}
    names={0x04001903:'TargetPool',0x04001904:'CameraData',0x04001905:'Camera',0x04001906:'CameraType',0x04001907:'CameraName',0x04001908:'TargetFormat'}
    for owner in sorted(expected):
        old=a[owner];new=b[owner]
        if old['originalToken']!=new['originalToken']:raise ValueError('Original type token/owner association differs')
        for field in new['fields']:
            number=int(field['originalToken'],16)
            if number not in names:continue
            source_name=names[number]+'__BackingField';original_name='<'+names[number]+'>k__BackingField'
            before=next(f for f in old['fields']if f['originalToken']==field['originalToken'])
            if owner!='RenderStackStructure.Core.FeatureContext'or before['name']!=original_name or field['name']!=source_name:
                raise ValueError('Exact generated feature backing-field alias differs')
            field['name']=original_name
            aliases.append({'originalToken':field['originalToken'],'declaringType':owner,'originalName':original_name,'sourceName':source_name})
        for record in [old,new]:record['methods'].sort(key=lambda m:m['signature'])
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            originals={member['originalToken']:member[key]for member in old[category]}
            if len(originals)!=len(old[category]):raise ValueError('Original declaration tokens are ambiguous')
            for member in new[category]:
                if originals.get(member['originalToken'])!=member[key]:raise ValueError('Original member token/owner/signature association differs')
        if shape(old)!=shape(new):raise ValueError('Complete original logical type contract differs: '+owner)
        counts['methods']+=len(old['methods']);counts['fields']+=len(old['fields'])
    if counts!={'types':2,'methods':28,'fields':16}or len(aliases)!=6:raise ValueError('Independent declaration/alias inventory differs')
    return aliases,counts


def bind_native_annotations(original,native):
    originals={t['originalToken']:t for t in original['types']};bindings=[];counts={'types':0,'methods':0,'fields':0}
    literal_values={r['originalToken']:r['value']for r in native['dependencies']['keywordLiterals']}
    for d in native['declarations']:
        token=f"0x{d['token']:08X}";owner=d['namespace']+'.'+d['name'];old=originals.get(token)
        if not old or old['name']!=owner or old['flags']!=d['flags']:raise ValueError('Original native/Cecil type token/owner/flags association differs')
        methods={m['originalToken']:m for m in old['methods']};fields={f['originalToken']:f for f in old['fields']}
        for m in d['methods']:
            token=f"0x{m['token']:08X}";before=methods.get(token)
            signature=native_type_name(m['returnTypeContract'])+' '+owner+'::'+m['name']+'('+','.join(native_type_name(p['typeContract'])for p in m['parameters'])+')'
            if not before or before['signature']!=signature or before['flags']!=m['flags']or before['implementationFlags']!=m['iflags']:
                raise ValueError('Original native/Cecil method token/owner/signature/flags association differs')
            for prior,p in zip(before['parameters'],m['parameters']):
                if prior['name']!=p['name']or prior['flags']!=int(p['typeContract']['attrs'],16):raise ValueError('Original native/Cecil parameter identity/flags differ')
                if 'default'in p and(not prior['hasConstant']or prior['constant']!=p['default']['value']):raise ValueError('Original native/Cecil parameter default differs')
            bindings.append({'originalToken':token,'dummyToken':before['token'],'declaringType':owner,
                'methodIndex':m['methodIndex'],'typeDefinitionIndex':d['typeDefinitionIndex'],'signature':signature})
            counts['methods']+=1
        for f in d['fields']:
            token=f"0x{f['token']:08X}";before=fields.get(token)
            if not before or before['name']!=f['name']or before['type']!=native_type_name(f['typeContract'])or before['flags']!=int(f['typeContract']['attrs'],16):
                raise ValueError('Original native/Cecil field token/owner/name/type/flags association differs')
            if token in literal_values and(not before['hasConstant']or before['constant']!=literal_values[token]):raise ValueError('Original native/Cecil keyword literal differs')
            counts['fields']+=1
        counts['types']+=1
    if counts!={'types':2,'methods':28,'fields':16}:raise ValueError('Native/original declaration association inventory differs')
    return bindings


def guard_contracts(original,recovered,native):
    def check(a,b):bind_native_annotations(a,native);return compare_contracts(a,b)
    aliases,counts=check(copy.deepcopy(original),copy.deepcopy(recovered));negative=[]
    def scope(v):return next(t for t in v['types']if t['name']=='RenderStackStructure.Core.CameraScope')
    def feature(v):return next(t for t in v['types']if t['name']=='RenderStackStructure.Core.FeatureContext')
    def swap(items,key):items[0][key],items[1][key]=items[1][key],items[0][key]
    def depth(v):return next(m for m in feature(v)['methods']if m['signature'].endswith('::GetTargetDescriptor(System.Int32,System.Int32,System.Int32)'))['parameters'][2]
    mutations=[
        ('BeforeFieldInit/type flags',lambda v:scope(v).__setitem__('flags',scope(v)['flags']^0x100000)),
        ('type attributes',lambda v:scope(v)['attributes'].append('unexpected')),
        ('type packing',lambda v:scope(v).__setitem__('packingSize',4)),
        ('method flags',lambda v:scope(v)['methods'][0].__setitem__('flags',0)),
        ('method implementation flags',lambda v:scope(v)['methods'][0].__setitem__('implementationFlags',1)),
        ('method attributes',lambda v:scope(v)['methods'][0]['attributes'].append('unexpected')),
        ('return attributes',lambda v:scope(v)['methods'][0]['returnAttributes'].append('unexpected')),
        ('method token association',lambda v:swap(scope(v)['methods'],'originalToken')),
        ('field token association',lambda v:swap(scope(v)['fields'],'originalToken')),
        ('type token association',lambda v:swap(v['types'],'originalToken')),
        ('property token association',lambda v:swap(feature(v)['properties'],'originalToken')),
        ('field flags',lambda v:scope(v)['fields'][0].__setitem__('flags',0)),
        ('field attributes',lambda v:scope(v)['fields'][0]['attributes'].append('unexpected')),
        ('keyword constant',lambda v:scope(v)['fields'][0].__setitem__('constant','OTHER')),
        ('parameter flags',lambda v:depth(v).__setitem__('flags',0)),
        ('parameter default',lambda v:depth(v).__setitem__('constant',0)),
        ('parameter constant omission',lambda v:depth(v).__setitem__('hasConstant',False)),
        ('backing field alias',lambda v:feature(v)['fields'][3].__setitem__('name','different')),
    ]
    for label,mutate in mutations:
        a=copy.deepcopy(original);b=copy.deepcopy(recovered);mutate(b)
        try:check(a,b)
        except ValueError:negative.append({'mutation':label,'status':'rejected'})
        else:raise ValueError('Logical declaration guard accepted mutation: '+label)
    for label,category in [('native original type token','types'),('native original method token','methods'),('native original field token','fields')]:
        a=copy.deepcopy(original);items=a['types']if category=='types'else scope(a)[category];swap(items,'originalToken')
        try:bind_native_annotations(a,native)
        except ValueError:negative.append({'mutation':label,'status':'rejected'})
        else:raise ValueError('Native/original association guard accepted mutation')
    check(copy.deepcopy(original),copy.deepcopy(recovered))
    return aliases,counts,negative


def guard_raw_ranges(native,bodies):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes();count=0
    def check(row,data=binary,offset_key='fileOffset',hex_key='bytesHex',sha_key='sha256'):
        nonlocal count
        raw=bytes.fromhex(row[hex_key]);offset=row[offset_key]
        if data[offset:offset+len(raw)]!=raw or(sha_key in row and hashlib.sha256(raw).hexdigest()!=row[sha_key]):
            raise ValueError('Retained original raw range/hash differs')
        count+=1
    deps=native['dependencies'];icalls=native['internalCallBindings']
    for row in bodies+native['dependencyNativeBodies']+icalls['nativeWrapperRegions']+icalls['keys']+deps['registeredApiRegions']+deps['interfaceDispatchers']:
        check(row)
    for row in deps['selectedUnwindRecords']:
        if not row.get('noRuntimeFunction'):check(row)
    for row in deps['layouts']:check(row['sizeRecord']);check(row['fieldOffsetTable'])
    for row in deps['runtimeUsedEnums']+deps['keywordLiterals']:check(row,metadata,'metadataFileOffset',sha_key='unused')
    for d in native['declarations']:
        row=d['fieldOffsetTableEvidence'];check(row)
        check(row,offset_key='registrationPointerFileOffset',hex_key='registrationPointerBytesHex',sha_key='unused')
        for m in d['methods']:
            for p in m['parameters']:
                if 'default'in p and p['default']['dataIndex']>=0:check(p['default'],metadata,'metadataFileOffset','rawBytes','unused')
    for b in bodies:
        for mapping in b['mappings']:
            if struct.unpack_from('<Q',binary,mapping['pointerFileOffset'])[0]!=int(mapping['nativeVA'],16):raise ValueError('Selected original module method pointer differs')
            count+=1
    calls=json.loads(Path(native['retainedCallBindings']['path']).read_text())
    for row in calls['direct']+calls['generic']:
        if struct.unpack_from('<Q',binary,row['pointerFileOffset'])[0]!=int(row['va'],16):raise ValueError('Original called module/generic method pointer differs')
        count+=1
        if 'methodSpecFileOffset'in row:
            check(row,offset_key='methodSpecFileOffset',hex_key='methodSpecBytesHex',sha_key='unused')
            check(row,offset_key='genericMappingFileOffset',hex_key='genericMappingBytesHex',sha_key='unused')
            method,class_inst,method_inst=struct.unpack('<iii',bytes.fromhex(row['methodSpecBytesHex']))
            spec,pointer,_,_=struct.unpack('<iiii',bytes.fromhex(row['genericMappingBytesHex']))
            if method!=row['methodIndex']or spec!=row['methodSpecIndex']or pointer!=row['genericMethodPointerIndex']:raise ValueError('Original generic mapping/spec method identity differs')
    for row in deps['registeredApiRegions']:
        if struct.unpack_from('<Q',binary,row['pointerFileOffset'])[0]!=int(row['nativeVA'],16):raise ValueError('Original descriptor/engine API pointer differs')
        count+=1
    for key in icalls['keys']:
        if struct.unpack_from('<Q',binary,key['canonicalOriginalApi']['pointerFileOffset'])[0]!=int(key['canonicalWrapperEntryVA'],16):raise ValueError('Original canonical ICALL API pointer differs')
        count+=1
    return count


def bind_source_offsets(native):
    records=[]
    for d in native['declarations']:
        text=(ROOT/'src/RenderStack'/SOURCES[d['name']]).read_text()
        for f in d['fields']:
            token=f['token'];matches=list(re.finditer(r'\[Token\(Token = "0x0*'+f'{token:X}'+r'"\)\]',text,re.I))
            if len(matches)!=1:raise ValueError('Selected original source field annotation absent/ambiguous')
            tail=text[matches[0].end():];next_token=tail.find('[Token(');region=tail[:next_token]if next_token>=0 else tail
            offset=re.search(r'\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset = "(0x[0-9a-fA-F]+)"\)\]',region)
            if int(f['typeContract']['attrs'],16)&0x40:
                literal=next(row for row in native['dependencies']['keywordLiterals']if row['originalToken']==f'0x{token:08X}')
                if offset or 'private const string '+f['name']+' = '+json.dumps(literal['value'])+';'not in region:raise ValueError('Original keyword source literal differs')
                continue
            if not offset or int(offset[1],16)!=f['nativeOffset']:raise ValueError('Source field annotation/original offset registration differs')
            records.append({'originalToken':f'0x{token:08X}','declaringType':d['namespace']+'.'+d['name'],
                'name':f['name'],'nativeRegisteredOffset':f['nativeOffset'],'sourceOffset':int(offset[1],16)})
    if len(records)!=14:raise ValueError('Selected source field-offset inventory differs')
    return records


if __name__ == "__main__":
    import argparse

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--install", action="store_true", required=True)
    parser.parse_args()
    install()
