"""Recover and verify FeatureContext/CameraScope from original registered native evidence."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity
from inspect_renderstack_feature_context import collect
from inspect_renderstack_choice_time_recovery import member_body, normalized
from inspect_renderstack_camera_resources_recovery import run, shape, native_type_name
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-feature-context/VerifyRenderStackFeatureContext.csproj'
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
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.Core.FeatureContext','RenderStackStructure.Core.CameraScope') } | ForEach-Object {"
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
    assembly=ROOT/'out/managed/VerifyRenderStackFeatureContext/Release/net9.0/GameAssembly.RenderStackFeatureContext.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'contract-reader.log')
    return json.loads(path.read_text(encoding='utf-8-sig'))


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


def permanent_inputs():
    inputs=[ROOT/PROJECT,ROOT/'Directory.Build.props',Path(__file__)]
    inputs += [(ROOT/PROJECT).parent/item.attrib['Include']for item in ET.parse(ROOT/PROJECT).getroot().iter('Compile')]
    inputs += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        ROOT/'evidence/registration-feasibility.json',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',
        GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    inputs += [ROOT/'tools'/name for name in ['inspect_renderstack_feature_context.py','inspect_renderstack_feature_context_dependencies.py',
        'inspect_renderstack_camera_resources_recovery.py','inspect_renderstack_camera_resources.py','inspect_renderstack_camera_resources_dependencies.py',
        'inspect_renderstack_constant_buffer_dependencies.py','inspect_renderstack_bindings.py','inspect_renderstack_choice_time_recovery.py',
        'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py',
        'inspect_registration.py','read_global_events_contracts.ps1','Prepare-AnimationReferences.ps1']]
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h',
        header.parent/'vm-utils/BlobReader.cpp',header.parent/'vm-utils/BlobReader.h',header.parent/'utils/MemoryRead.cpp',header.parent/'utils/MemoryRead.h']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    # These earlier independent proofs explain the unchanged actual-source dependencies.
    # The mutable shared leaf proof is deliberately not an input: it is refreshed after this source revision.
    for name in ['camera-resources','constant-buffer','render-order','utility-next','presenters']:
        inputs += [ROOT/'evidence'/('renderstack-'+name+'-native.json'),ROOT/'evidence'/('renderstack-'+name+'-recovery.json')]
    return list(dict.fromkeys(p.resolve()for p in inputs))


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


def main():
    out=ROOT/'out/renderstack-feature-context/final';out.mkdir(parents=True,exist_ok=True)
    snapshots=[identity(p)for p in permanent_inputs()]
    native=collect();deps=native['dependencies'];icalls=native['internalCallBindings']
    generated=native['readerInputs']+[native['retainedNativeAnalysis'],native['retainedCallBindings'],icalls['decoder'],icalls['completeWrapperDecoder']]+deps['decoderInputs']
    generated.append(identity(ROOT/'evidence/renderstack-feature-context-native.json'))
    expected={'types':2,'methods':28,'fields':16,'genericMappings':0,'nativeEntryBodies':28,'nativeFragmentRanges':31,'specializedCallWrappers':2,'dependencyBodies':3}
    if native['summary']!=expected:raise ValueError('Original registered native inventory differs')
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text());raw_count=guard_raw_ranges(native,bodies)
    offsets=bind_source_offsets(native);runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_FEATURE_CONTEXT_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])!=222:raise ValueError('Actual-source verifier marker/count differs')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    original,recovered=read_contracts(out);aliases,counts,negative=guard_contracts(original,recovered,native)
    bindings=bind_native_annotations(original,native);methods=[]
    for low,expected in sorted(EXPECTED.items()):
        number=0x06000000|low;token=f'0x{number:08X}';source=source_for(low);text=(ROOT/'src/RenderStack'/source).read_text()
        d=next(d for d in native['declarations']if any(m['token']==number for m in d['methods']));m=next(m for m in d['methods']if m['token']==number)
        binding=next(b for b in bindings if b['originalToken']==token);a,start,end=member_body(text,number);header=text[a:start]
        lines=text[start+1:end-1].strip().splitlines();rva=re.search(r'RVA = "([^"]+)"',header)
        if not rva or [line.strip()for line in lines[:2]]!=[f'// Reimplemented token={token} nativeRVA={rva[1]}.','// Evidence: '+PROOF+'.']:
            raise ValueError('Original source method provenance differs: '+token)
        body='\n'.join(lines[2:]).strip()
        if normalized(body)!=normalized(expected):raise ValueError('Reviewed actual source body differs: '+token)
        bound=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(row['methodDefinitionIndex']==m['methodIndex']for row in b['mappings'])]
        if not bound or int(rva[1],16)not in {int(b['ownerEntryVA'],16)-0x180000000 for b in bound}:raise ValueError('Original source RVA/module/native body binding differs')
        methods.append({**binding,'sourceFile':source,'method':m['name'],'signature':header.strip(),
            'nativeRvas':sorted({f"0x{int(b['ownerEntryVA'],16)-0x180000000:X}"for b in bound}),'nativeBodies':bound,
            'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=22:raise ValueError('New context/scope method inventory differs')
    for source in SOURCES.values():
        if 'UNRECOVERED IL2CPP BODY'in (ROOT/'src/RenderStack'/source).read_text():raise ValueError('Complete source type still contains an unknown body')
    for record in snapshots+generated:
        if identity(Path(record['path']))['sha256']!=record['sha256']:raise ValueError('Permanent input or generated reader/artifact changed during proof: '+record['path'])
    if guard_raw_ranges(native,bodies)!=raw_count:raise ValueError('Retained raw inventory changed')
    reviewed=[{'declaringType':d['namespace']+'.'+d['name'],'typeDefinitionIndex':d['typeDefinitionIndex'],
        'originalTypeToken':f"0x{d['token']:08X}",'sourceFile':SOURCES[d['name']],'fieldCount':len(d['fields']),
        'methodCount':len(d['methods']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}for d in native['declarations']]
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified',
        'scope':'Complete FeatureContext and CameraScope declarations (28 original methods/16 fields),22 newly recovered bodies and six previously reviewed leaf getters. No original native/client/GPU execution.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':identity(ROOT/'evidence/renderstack-feature-context-native.json'),
        'proofTool':identity(Path(__file__)),'methods':methods,
        'sourceFiles':[{'sourceFile':source,'sha256':identity(ROOT/'src/RenderStack'/source)['sha256']}for source in SOURCES.values()],
        'reviewedTypes':reviewed,'counts':{'newMethods':22,'originalMethods':28,'types':2,'fields':16,'priorLeaves':6},
        'contractComparison':{'status':'passed',**counts,'flagsAttributesConstraintsDefaultsCompared':True,
            'returnAttributesAndTypeLayoutCompared':True,'tokenOwnerSignatureAssociationsCompared':True,
            'nativeOriginalMethodBindings':bindings,'exactBackingFieldAliases':aliases,'sourceFieldOffsetBindings':offsets,
            'nativeLiteralDefaults':deps['keywordLiterals'],'nativeParameterDefaults':[p for d in native['declarations']for m in d['methods']for p in m['parameters']if 'default'in p],
            'negativeGuardChecks':negative,'retainedContracts':identity(out/'selected-contracts.json'),
            'readerTemplate':identity(ROOT/'tools/read_global_events_contracts.ps1'),'derivedReader':identity(out/'read-selected-contracts.ps1'),
            'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
            'verifierAssembly':identity(ROOT/'out/managed/VerifyRenderStackFeatureContext/Release/net9.0/GameAssembly.RenderStackFeatureContext.Verification.dll')},
        'managedVerification':{'project':PROJECT,'runs':runs,
            'scope':'Actual context/scope, CameraInfo/OutputSettings/Type, RenderOrderManager/OrderedBufferCollection/UnityCameraHandle/profile/events/points, TargetPool, EmptyUpscaler/interfaces and camera resources/ConstantBuffer/interfaces compile together. Recording fixtures replace Unity object, descriptor, command-buffer, GPU, math and native-array boundaries.',
            'scopedWarningSuppression':{'code':'CS0169','projectOnly':True,'originalFieldToken':'0x04001269',
                'field':'RenderStackStructure.Utils.RenderStackUtils.s_FullscreenTriangle','reason':'Unchanged original field belongs to the still-unrecovered separate utility getter; actual utility lifetime helpers remain linked.'}},
        'verificationInputs':snapshots,'generatedInputsRechecked':generated,'currentRawRangesChecked':raw_count,
        'inputConsistency':'Permanent source/project/fixture and reader/PE/metadata/registration/DummyDLL/Cecil/Iced/template/SDK/Prepare/raw+derived annotation inputs are fingerprinted before collection and rechecked after both configurations and independent contracts. Every retained native/data/default range, selected/called method pointer and called generic mapping/spec row is separately checked against current original bytes. Earlier dependency proofs are immutable inputs; the mutable shared leaf proof is refreshed separately to avoid a source-proof ownership cycle.',
        'reviewDecisions':[
            'CameraScope stores the camera, constructs/names deferred then forward buffers, attaches both at original events4 and10, then fills each. No constructor failure cleanup is added.',
            'SetTemporalKeywords commits both flags before rebuilding; unchanged pairs skip all work. Fill clears then applies TAA before DLSS, with each flag read at its own operation. A failed rebuild retains committed flags, partial commands and same-state retry suppression.',
            'Scope Dispose tests Unity camera liveness, removes deferred then forward commands if live, then disposes deferred and forward buffers. Each failure aborts later work; destroyed/null camera still allows both buffer disposals.',
            'FeatureContext allocates CameraData before touching CameraInfo, constructs a camera handle, publishes presenter/default EmptyUpscaler/order manager, copies camera/type/name, allocates TargetPool, resolves HDR format0/2, then applies output settings. No additional cleanup/validation is introduced.',
            'ApplySettings writes near, far, clear flags, FOV, orthographic and depth in that order, retaining earlier setter effects on failure. SetUpscaler only assigns; it does not notify/dispose presenter or prior upscaler. PrepareRender only resets the actual TargetPool cursor.',
            'Target decisions call IsEmpty first, then compare upscaler InjectionPoint order before requested point order. High-res targets apply only strictly after the upscaler point; otherwise built-in CurrentActive1/CameraTarget2 are returned. Output size uses low-res before or at the upscaler point; input size uses low-res whenever nonempty.',
            'Managed IsEmpty/InjectionPoint callbacks may replace the upscaler; later operations reread the current field. Independent source tests cover these observable callback paths.',
            'Descriptor selection returns high-res descriptor directly after upscaling, constructs a standard descriptor from low-res size before/equal, and reads presenter ScreenSize twice for separate width/height when empty. No dimension clamp is added.',
            'Constructed descriptors preserve original depth default24, Tex2D2, volumeDepth1, ShadowSamplingMode.None2, VRNone0, msaa1, memoryless0, disabled mipmap/autogeneration/random-write. Original descriptor layouts, setter bodies/bit flags and serialized enum constants are retained independently.',
            'GetTargetsInfo writes source, then destination, then descriptor; an exception preserves earlier out assignments. AddCommandBuffer prefixes the name before map lookup/registration, including repeated prefixing and failures; Remove forwards without renaming.',
            'Context Dispose clears the actual render-order manager before CameraData disposal and does not own presenter/upscaler disposal. Native selected unwind records carry no EH/UHandler/chained flags; seven call-free stack-free leaves have no RUNTIME_FUNCTION record.',
            'Six exact generated backing-field source identifiers are associated with original field tokens and original names. All other declarations/flags/attributes/defaults remain strict; no blanket normalization is applied.'
        ],
        'limitations':[
            'No native/client/Unity engine or GPU code executes. Fixture failures establish selected source call/state/exception order and partial publication, not actual engine reentrancy, resource handles, allocation, driver or GPU effects.',
            'Descriptor construction, graphics-format/depth-format conversion, object liveness, command-buffer APIs and native-array/math behavior remain explicit external boundaries. Passing dimensions/flags to a fixture does not assert real engine acceptance or bit-exact engine conversion.',
            'Original interface dispatcher bytes/slots and canonical ICALL cache/resolver associations are retained; host-versus-IL2CPP runtime dispatch and exception implementation equivalence is not claimed.',
            'Linked prior camera resources retain their documented external MathF/CRT/engine limits; this proof adds no cross-runtime bitwise math equivalence claim.',
            'Host dictionary/list/LINQ behavior in unchanged recovered render-order and TargetPool dependencies inherits those earlier proofs and their external BCL/concurrency limits. Only the two selected types become complete; no whole-assembly claim is made.'
        ]}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'output':PROOF,'methods':22,'completeTypes':2,'checksPerConfiguration':222,'rawRangesChecked':raw_count,'negativeGuards':len(negative),'status':'passed'}))


if __name__=='__main__':
    import sys
    if '--install'in sys.argv:install()
    else:main()
