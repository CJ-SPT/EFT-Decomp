"""Verify native-bound RenderStackVolumeSystem source and managed checks."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_volume_system import collect
from inspect_renderstack_choice_time_recovery import member_body, normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCE='RenderStackStructure/Volumes/RenderStackVolumeSystem.cs'
PROJECT='tools/verify-renderstack-volume-system/VerifyRenderStackVolumeSystem.csproj'
PROOF='evidence/renderstack-volume-system-recovery.json'
EXPECTED={
0xF66:'return _volumes;',
0xF69:'''
if (value && !value.IsGlobal)
{
    throw new ArgumentException("value", "GlobalVolume must be a global volume");
}
SetVolume(ref _globalVolume, value);
_globalAssigned = true;
''',
0xF6A:'return _playerVolumes;',
0xF6C:'''
if (_source == value)
{
    return;
}
_source = value;
_resolved = false;
''',
0xF75:'''
_volumes = new List<RenderStackVolume>();
_playerVolumes = new List<RenderStackPlayerVolume>();
_zoneBuffer = new List<RenderStackVolumeZone>();
_errors = new Dictionary<Type, Type>();
_spatial = new VolumeSpatialData();
_query = new VolumeBlendQuery();
_properties = new VolumePropertySet();
_bindingsDirty = true;
_source = source;
_invalidateProperties = InvalidateProperties;
_invalidateValues = InvalidateValues;
''',
0xF76:'''
if (_disposed)
{
    throw new ObjectDisposedException("RenderStackVolumeSystem");
}
if (renderStack == null)
{
    throw new ArgumentNullException("renderStack");
}
if (!ReferenceEquals(renderStack.Volumes, this))
{
    throw new InvalidOperationException("Volume system must belong to its RenderStack");
}
if (_renderStack != null)
{
    throw new InvalidOperationException("Volume system already belongs to a RenderStack");
}
_renderStack = renderStack;
renderStack.CamerasChanged += OnCamerasChanged;
m_Attached?.Invoke(this);
''',
0xF77:'''
if (_disposed)
{
    throw new ObjectDisposedException("RenderStackVolumeSystem");
}
if (volume.IsGlobal && !_globalAssigned && _globalVolume)
{
    throw new InvalidOperationException("Volume system already contains Global Volume '" + _globalVolume.name + "'");
}
_volumes.Add(volume);
if (volume.IsLocal)
{
    volume.ConfigurationChanged += Invalidate;
    volume.ValuesChanged += InvalidateValues;
}
else if (!_globalAssigned)
{
    SetVolume(ref _globalVolume, volume);
}
Invalidate();
''',
0xF78:'''
if (!_volumes.Remove(volume))
{
    return;
}
if (volume.IsLocal)
{
    volume.ConfigurationChanged -= Invalidate;
    volume.ValuesChanged -= InvalidateValues;
}
bool globalRemoved = !_globalAssigned && (object)_globalVolume != null && _globalVolume == volume;
if (globalRemoved)
{
    SetVolume(ref _globalVolume, (RenderStackVolume)null);
}
Invalidate();
if (globalRemoved && !_disposed)
{
    m_GlobalRemoved?.Invoke();
}
''',
0xF79:'''
if (_disposed)
{
    throw new ObjectDisposedException("RenderStackVolumeSystem");
}
if (!volume)
{
    throw new ArgumentNullException("volume");
}
if (_playerVolumes.Contains(volume))
{
    return;
}
_playerVolumes.Add(volume);
Subscribe(volume);
_propertiesDirty = true;
''',
0xF7A:'''
if (_playerVolumes.Remove(volume))
{
    Unsubscribe(volume);
    _propertiesDirty = true;
}
''',
0xF7B:'''
_zoneBuffer.Clear();
foreach (RenderStackVolume volume in _volumes)
{
    _zoneBuffer.AddRange(volume.Zones);
}
foreach (RenderStackVolumeZone zone in _zoneBuffer)
{
    zone.BindTo(zone.FindVolume());
}
_zoneBuffer.Clear();
if (!_structureDirty && _spatial.ZoneCount != 0)
{
    _geometryDirty = true;
    _resolved = false;
}
''',
0xF7C:'''
using (UpdateMarker.Auto())
{
    if ((object)_globalVolume != null && !_globalVolume)
    {
        SetVolume(ref _globalVolume, (RenderStackVolume)null);
    }
    RemoveDestroyedPlayerVolumes();
    if (_structureDirty || _propertiesDirty || _geometryDirty)
    {
        RebuildData();
    }
    if (_properties.IsEmpty)
    {
        return;
    }
    if (_bindingsDirty)
    {
        BindStates();
    }
    bool baselineChanged = _properties.BaselineChanged();
    bool withSource = _source;
    bool withZones = withSource && _spatial.ZoneCount > 0;
    float3 position = withZones ? (float3)_source.position : default;
    bool playersChanged = _query.SetPlayers(_properties.Players);
    bool queryZones = !_resolved || withSource != _resolvedWithSource || _resolvedGeometryVersion != _spatial.Version;
    if (!queryZones && withZones)
    {
        queryZones = math.lengthsq(_resolvedPosition - position) > PositionEpsilonSq;
    }
    if (queryZones || _blendsDirty || playersChanged)
    {
        int hitCount = withZones && queryZones ? _spatial.Find(position) : 0;
        _query.Resolve(_spatial, _properties, position, hitCount, queryZones);
        _properties.Blend(_query.Blends);
        _resolvedPosition = position;
        _resolvedGeometryVersion = _spatial.Version;
        _resolvedWithSource = withSource;
        _resolved = true;
    }
    else if (_valuesDirty)
    {
        _properties.Blend(_query.Blends);
    }
    else if (baselineChanged)
    {
        _properties.Evaluate();
    }
    else
    {
        return;
    }
    _valuesDirty = false;
    _blendsDirty = false;
    _properties.Apply();
}
''',
0xF7D:'''
if (_disposed)
{
    return;
}
_disposed = true;
if (_renderStack != null)
{
    _renderStack.CamerasChanged -= OnCamerasChanged;
}
_spatial.Dispose();
_query.Dispose();
for (int i = _volumes.Count - 1; i >= 0; i--)
{
    RenderStackVolume volume = _volumes[i];
    volume.ConfigurationChanged -= Invalidate;
    volume.ValuesChanged -= InvalidateValues;
    volume.Unregister();
}
_volumes.Clear();
_zoneBuffer.Clear();
SetVolume(ref _globalVolume, (RenderStackVolume)null);
foreach (RenderStackPlayerVolume volume in _playerVolumes)
{
    Unsubscribe(volume);
}
_playerVolumes.Clear();
_source = null;
_properties.Dispose();
_errors.Clear();
_renderStack = null;
m_Disposed?.Invoke();
m_Disposed = null;
m_GlobalRemoved = null;
m_BuildComplete = null;
''',
0xF7E:'''
using (RebuildMarker.Auto())
{
    if (_structureDirty || _propertiesDirty)
    {
        Build();
    }
    else if (_geometryDirty)
    {
        _spatial.Rebuild();
        _resolved = false;
    }
    _geometryDirty = false;
}
''',
0xF7F:'''
bool resetZones = _structureDirty || !_spatial.Volumes.IsCreated;
if (resetZones)
{
    VolumePropertySet previous = _properties;
    _properties = new VolumePropertySet();
    try
    {
        _properties.Build(_volumes, _renderStack);
        SortPlayerVolumes();
        _properties.SetVolumes(_globalVolume, _playerVolumes, _renderStack, _errors);
        _spatial.Build(_volumes, _properties.Ranges);
    }
    finally
    {
        previous.Dispose();
    }
    _resolved = false;
    _bindingsDirty = false;
}
else
{
    SortPlayerVolumes();
    _properties.SetVolumes(_globalVolume, _playerVolumes, _renderStack, _errors);
    if (_geometryDirty)
    {
        _spatial.Rebuild();
        _resolved = false;
    }
}
_query.Prepare(_volumes.Count, _properties.StateCount, _properties.Data.Length, resetZones);
_structureDirty = false;
_propertiesDirty = false;
_blendsDirty = true;
m_BuildComplete?.Invoke(_errors);
''',
0xF80:'''
_properties.Bind(_renderStack);
_bindingsDirty = false;
_resolved = false;
''',
0xF81:'_bindingsDirty = true;',
0xF82:'_valuesDirty = true;',
0xF83:'''
if (_disposed && value)
{
    throw new ObjectDisposedException("RenderStackVolumeSystem");
}
if (((object)field == null && (object)value == null) || (value && field == value))
{
    return;
}
if ((object)field != null)
{
    Unsubscribe(field);
}
field = value;
if (field)
{
    Subscribe(field);
}
_propertiesDirty = true;
''',
0xF84:'''
volume.ConfigurationChanged += _invalidateProperties;
volume.ValuesChanged += _invalidateValues;
''',
0xF85:'''
volume.ConfigurationChanged -= _invalidateProperties;
volume.ValuesChanged -= _invalidateValues;
''',
0xF86:'''
for (int i = _playerVolumes.Count - 1; i >= 0; i--)
{
    RenderStackPlayerVolume volume = _playerVolumes[i];
    if (!volume)
    {
        _playerVolumes.RemoveAt(i);
        Unsubscribe(volume);
        _propertiesDirty = true;
    }
}
''',
0xF87:'''
for (int i = 1; i < _playerVolumes.Count; i++)
{
    RenderStackPlayerVolume volume = _playerVolumes[i];
    int index = i;
    while (index > 0 && _playerVolumes[index - 1].Priority < volume.Priority)
    {
        _playerVolumes[index] = _playerVolumes[index - 1];
        index--;
    }
    _playerVolumes[index] = volume;
}
''',
0xF88:'_propertiesDirty = true;',
0xF89:'''
if (!_structureDirty)
{
    _structureDirty = true;
    _geometryDirty = false;
    _resolved = false;
    _spatial.Invalidate();
}
''',
0xF8A:'''
UpdateMarker = new ProfilerMarker("[rs] Volumes.Update");
RebuildMarker = new ProfilerMarker("[rs] Volumes.Rebuild");
''',
}

for low,field,type_name,combine in [
    (0xF6D,'m_Attached','Action<RenderStackVolumeSystem>','Combine'),
    (0xF6E,'m_Attached','Action<RenderStackVolumeSystem>','Remove'),
    (0xF6F,'m_Disposed','Action','Combine'),(0xF70,'m_Disposed','Action','Remove'),
    (0xF71,'m_GlobalRemoved','Action','Combine'),(0xF72,'m_GlobalRemoved','Action','Remove'),
    (0xF73,'m_BuildComplete','Action<IReadOnlyDictionary<Type, Type>>','Combine'),
    (0xF74,'m_BuildComplete','Action<IReadOnlyDictionary<Type, Type>>','Remove'),
]:
    EXPECTED[low]=f'''
{type_name} current = {field};
{type_name} previous;
do
{{
    previous = current;
    {type_name} updated = ({type_name})Delegate.{combine}(previous, value);
    current = Interlocked.CompareExchange(ref {field}, updated, previous);
}} while (!ReferenceEquals(current, previous));
'''

def run(command, log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8')
    if result.returncode:raise ValueError('Verification command failed: '+str(log))
    return result.stdout


def shape(value):
    if isinstance(value,list):return [shape(item) for item in value]
    if isinstance(value,dict):return {key:shape(item) for key,item in value.items() if key not in {'token','annotationToken','body'}}
    return value



def contracts(out):
    template=ROOT/'tools/read_global_events_contracts.ps1';reader=template.read_text(encoding='utf-8-sig')
    before='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Volumes.RenderStackVolumeSystem' } | ForEach-Object {"
    if reader.count(before)!=1:raise ValueError('Logical contract template changed')
    reader=reader.replace(before,after)
    before="[ordered]@{name=$_.Name;type=$_.FieldType.FullName;flags="
    after="[ordered]@{token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());annotationToken=($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } });name=$_.Name;type=$_.FieldType.FullName;flags="
    if reader.count(before)!=1:raise ValueError('Field contract template changed')
    helper=out/'read-selected-contracts.ps1';helper.write_text(reader.replace(before,after),encoding='utf-8')
    retained=out/'selected-contracts.json';assembly=ROOT/'out/managed/VerifyRenderStackVolumeSystem/Release/net9.0/GameAssembly.RenderStackVolumeSystem.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(retained)],out/'contract-reader.log')
    return json.loads(retained.read_text(encoding='utf-8-sig'))


def compare_contracts(original,recovered,native):
    """Only individually justified declaration representations may differ."""
    if len(original['types'])!=1 or len(recovered['types'])!=1:
        raise ValueError('VolumeSystem complete declaration selection differs')
    a=original['types'][0];b=recovered['types'][0]
    originals={int(f['token'],16):f for f in a['fields']}
    aliases={0x04000F7C:('Attached','m_Attached'),0x04000F7D:('Disposed','m_Disposed'),
        0x04000F7E:('GlobalRemoved','m_GlobalRemoved'),0x04000F7F:('BuildComplete','m_BuildComplete')}
    repairs=[]
    for f in b['fields']:
        token=int(f['annotationToken'],16)
        if token not in originals:raise ValueError('Recovered field original-token association differs')
        old=originals[token]
        if old['name']!=f['name']:
            if aliases.get(token)!=(old['name'],f['name']):raise ValueError('Unexpected field-name representation')
            repairs.append({'originalFieldToken':f'0x{token:08X}','originalName':old['name'],'sourceName':f['name'],
                'scope':'Preexisting private compiler event field spelling; original field Token association retained.'})
            f['name']=old['name']
    am={m['signature']:m for m in a['methods']};bm={m['signature']:m for m in b['methods']}
    if set(am)!=set(bm):raise ValueError('Complete original method signatures differ')
    signature='System.Void RenderStackStructure.Volumes.RenderStackVolumeSystem::.ctor(UnityEngine.Transform)'
    ap=am[signature]['parameters'];bp=bm[signature]['parameters']
    parameter=next(m for m in native['declarations'][0]['methods']if m['token']==0x06000F75)['parameters'][0]
    if parameter['parameterIndex']!=99027 or parameter['name']!='source' or parameter['default']['dataIndex']!=-1 or parameter['default']['value']is not None:
        raise ValueError('Original native null-default parameter binding differs')
    if len(ap)!=1 or len(bp)!=1 or ap[0]['flags']!=0x1010 or bp[0]['flags']!=0x1010 or ap[0]['hasConstant'] or not bp[0]['hasConstant'] or bp[0]['constant']is not None:
        raise ValueError('Native null-default source representation differs')
    ap[0]['hasConstant']=True;ap[0]['constant']=None
    if shape(a)!=shape(b):
        raise ValueError('Complete logical VolumeSystem contract differs, including type/member flags and attributes')
    return repairs,{'methodToken':'0x06000F75','parameterToken':f"0x{parameter['token']:08X}",'parameter':'source',
        'nativeDefault':parameter['default'],'originalFlags':'0x1010','sourceFlags':'0x1010',
        'originalDummyConstantPresent':False,'nativeMetadataDefaultPresent':True,'sourceConstantPresent':True,
        'reason':'Original serialized metadata proves an explicit null default. DummyDll omitted its Constant row; only this exact original comparison row is restored from native metadata, while source emits source=null and preserves flags0x1010.'}


def main():
    out=ROOT/'out/renderstack-volume-system/final';out.mkdir(parents=True,exist_ok=True)
    source=ROOT/'src/RenderStack'/SOURCE
    inputs=[source,ROOT/PROJECT,ROOT/'tools/verify-renderstack-volume-system/Program.cs',
        ROOT/'tools/verify-renderstack-volume-system/Fixtures.cs',ROOT/'Directory.Build.props',
        Path(__file__),ROOT/'tools/inspect_renderstack_choice_time_recovery.py',
        ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',
        GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        ROOT/'evidence/registration-feasibility.json',GAME/'SPT_Runtime/Mono.Cecil.dll',
        GAME/'BepInEx/core/Iced.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    inputs += [ROOT/'tools'/name for name in [
        'inspect_renderstack_volume_system.py','inspect_renderstack_volume_system_eh.py',
        'inspect_renderstack_bindings.py','inspect_buffers_recovery.py',
        'inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py',
        'inspect_metadata107.py','inspect_registration.py']]
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',
        header.parent/'il2cpp-metadata.h']
    inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll') for name in
        ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs'/(name+'.dll') for name in
        ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    snapshots=[identity(p) for p in inputs]
    native=collect()
    native_reader_snapshots=native['readerInputs']
    if native['summary']['methods']!=37 or native['summary']['fields']!=31 or native['summary']['genericMappings']!=1:
        raise ValueError('Complete original inventory differs')
    runs=[]
    for configuration in ['Release','Debug']:
        log=out/(configuration+'.log')
        result=run(['dotnet','run','--project',PROJECT,'--configuration',configuration,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_VOLUME_SYSTEM_OK checks=(\d+)$',result,re.M)
        if not match or int(match[1])<182:raise ValueError('Actual-source managed verifier marker absent')
        runs.append({'configuration':configuration,'status':'passed','checks':int(match[1]),'log':identity(log)})
    original,recovered=contracts(out)
    aliases,optional=compare_contracts(original,recovered,native)
    # The comparison must reject unrelated flag/attribute changes, even if all signatures match.
    guard_checks=[]
    for label,change in [
        ('type flags',lambda v:v['types'][0].__setitem__('flags',v['types'][0]['flags']^0x100000)),
        ('type attributes',lambda v:v['types'][0]['attributes'].append('unexpected')),
        ('method flags',lambda v:v['types'][0]['methods'][0].__setitem__('flags',0)),
        ('method attributes',lambda v:v['types'][0]['methods'][0]['attributes'].append('unexpected')),
        ('field flags',lambda v:v['types'][0]['fields'][0].__setitem__('flags',0)),
        ('constructor default',lambda v:next(m for m in v['types'][0]['methods']if '::.ctor(UnityEngine.Transform)'in m['signature'])['parameters'][0].__setitem__('constant','unexpected')),
    ]:
        a,b=contracts(out)
        change(b)
        try:compare_contracts(a,b,native)
        except ValueError:guard_checks.append({'mutation':label,'status':'rejected'})
        else:raise ValueError('Logical contract guard accepted mutation: '+label)
    # Re-read the untouched output after the negative checks.
    original,recovered=contracts(out)
    compare_contracts(original,recovered,native)
    methods=[];text=source.read_text()
    original_type=native['declarations'][0]
    by_token={m['token']:m for m in original_type['methods']}
    by_method={m['methodIndex']:m for m in original_type['methods']}
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text())
    for low,expected in sorted(EXPECTED.items()):
        number=0x06000000|low;token=f'0x{number:08X}';m=by_token[number]
        if low==0xF8A:
            comment='// Original generated static initializer: token=0x06000F8A, nativeRVA=0x4B4A060.'
            if text.count(comment)!=1 or 'static RenderStackVolumeSystem(' in text:
                raise ValueError('Implicit original .cctor representation differs')
            for name,literal in [('UpdateMarker','[rs] Volumes.Update'),('RebuildMarker','[rs] Volumes.Rebuild')]:
                declaration=f'private static readonly ProfilerMarker {name} = new ProfilerMarker("{literal}");'
                if text.count(declaration)!=1:raise ValueError('Original marker field initializer differs')
            signature='System.Void RenderStackStructure.Volumes.RenderStackVolumeSystem::.cctor()'
            candidates=[x for x in recovered['types'][0]['methods'] if x['signature']==signature]
            if len(candidates)!=1:raise ValueError('Implicit original .cctor identity absent')
            il=candidates[0]['body']
            if len(il)!=7 or sum('::UpdateMarker' in i for i in il)!=1 or sum('::RebuildMarker' in i for i in il)!=1:
                raise ValueError('Implicit static initializer IL changed')
            body=expected.strip();header=signature
            source_representation='Two guarded static field initializers; exact compiler-generated .cctor signature/IL checked. Original Token/RVA navigation remains a comment, not a fake applied attribute.'
        else:
            a,start,end=member_body(text,number);header=text[a:start]
            lines=text[start+1:end-1].strip().splitlines()
            bound=[b for b in bodies if any(row['methodDefinitionIndex']==m['methodIndex'] for row in b['mappings'])]
            entry=next(b for b in bound if b['va']==b['ownerEntryVA'])
            rva=entry['rva']
            first=f'// Reimplemented token={token}; native variants in evidence/renderstack-volume-system-native.json.' if low==0xF83 else f'// Reimplemented token={token} nativeRVA={rva}.'
            if [x.strip() for x in lines[:2]]!=[first,'// Evidence: '+PROOF+'.']:
                raise ValueError('Original method provenance differs: '+token)
            body='\n'.join(lines[2:]).strip();source_representation='Original attributed member body.'
            if normalized(body)!=normalized(expected):raise ValueError('Reviewed actual-source body changed: '+token)
        bound=[{k:b[k] for k in ['va','rva','fileOffset','endExclusive','sha256']} for b in bodies if any(row['methodDefinitionIndex']==m['methodIndex'] for row in b['mappings'])]
        if not bound:raise ValueError('Original method native registration/body missing')
        methods.append({'originalToken':token,'dummyToken':token,'methodIndex':m['methodIndex'],
            'typeDefinitionIndex':original_type['typeDefinitionIndex'],
            'declaringType':'RenderStackStructure.Volumes.RenderStackVolumeSystem','sourceFile':SOURCE,
            'method':m['name'],'signature':header.strip(),'nativeRvas':sorted({b['rva'] for b in bound}),
            'nativeBodies':bound,'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),
            'sourceRepresentation':source_representation,'status':'managed-verified'})
    if len(methods)!=34 or 'UNRECOVERED IL2CPP BODY' in text:raise ValueError('VolumeSystem source closure incomplete')
    offsets=0
    for f in original_type['fields']:
        if f['name']=='PositionEpsilonSq':continue
        pattern=r'\[Token\(Token\s*=\s*"0x0?'+f"{f['token']:X}"+r'"\)\]\s*\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
        match=re.search(pattern,text)
        if not match or int(match[1],16)!=f['nativeOffset']:raise ValueError('Native original field offset differs: '+f['name'])
        offsets+=1
    for record in snapshots:
        if identity(Path(record['path']))['sha256']!=record['sha256']:raise ValueError('Input changed during verification')
    for record in native_reader_snapshots:
        if identity(Path(record['path']))['sha256']!=record['sha256']:raise ValueError('Native reader/generated decoder changed during verification')
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified',
        'scope':'34 remaining RenderStackVolumeSystem bodies, including one generic shared registration and implicit original static initializer. Complete type contract37methods/31fields checked;3 earlier getters retain separate proofs.',
        'binary':native['binary'],'metadata':native['metadata'],
        'nativeEvidence':identity(ROOT/'evidence/renderstack-volume-system-native.json'),'proofTool':identity(Path(__file__)),
        'methods':methods,'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(source)['sha256']}],
        'reviewedTypes':[{'declaringType':'RenderStackStructure.Volumes.RenderStackVolumeSystem',
            'typeDefinitionIndex':original_type['typeDefinitionIndex'],'originalTypeToken':'0x02000232',
            'fieldCount':31,'methodCount':37,'sourceFile':SOURCE,'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}],
        'counts':{'types':1,'methods':37,'fields':31,'newMethodBodies':34},
        'contractComparison':{'status':'passed','types':1,'methods':37,'fields':31,'nativeFieldOffsetsChecked':offsets,
            'retainedContracts':identity(out/'selected-contracts.json'),
            'readerTemplate':identity(ROOT/'tools/read_global_events_contracts.ps1'),
            'derivedReader':identity(out/'read-selected-contracts.ps1'),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
            'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),
            'verifierAssembly':identity(ROOT/'out/managed/VerifyRenderStackVolumeSystem/Release/net9.0/GameAssembly.RenderStackVolumeSystem.Verification.dll'),
            'privateFieldNameRepresentations':aliases,'nativeMetadataDefaultRepair':optional,
            'staticInitialization':'Original and reconstructed complete type retain exact BeforeFieldInit flag. Implicit compiler .cctor is bound by its unique exact original logical signature and exact2marker assignments/7ILinstructions.',
            'flagsAndAttributesCompared':True,'negativeGuardChecks':guard_checks},
        'managedVerification':{'project':PROJECT,'runs':runs,
            'dependencies':'Actual RenderStackVolumeSystem source executes. Volume/Player/Zone, RenderStack core, PropertySet, SpatialData, BlendQuery, Unity Object/Transform/math and ProfilerMarker are explicit recording boundary fixtures. Their separately recovered algorithms and external implementations do not execute in this verifier.'},
        'verificationInputs':snapshots,'nativeReaderInputsAfterCollectRechecked':native_reader_snapshots,
        'inputConsistency':'All permanent source/tool/PE/metadata/registration/header/reference/contract-reader inputs hashed before native collection and rechecked after managed runs and declaration guards. Generated decoder identities from the collector are separately rechecked after all verification.',
        'reviewDecisions':[
            'All original module entries and the one SetVolume<T> shared __Canon registration are retained. All conditional/fallthrough edges are closed; Subscribe/Unsubscribe tails bind original volume event methods through module registration.',
            'Events retain delegate Combine/Remove and reference-identity CAS retry; callback failures propagate without later state writes.',
            'GlobalVolume intentionally preserves reversed-looking ArgumentException arguments: message value; parameter name GlobalVolume must be a global volume. Setter marks explicit assignment only after successful generic helper.',
            'SetVolume allows null/destroyed values after disposal, checks live equality, removes old callbacks using raw reference presence, assigns before subscribing, then marks properties dirty. Failed callbacks retain partial effects.',
            'Add permits ordinary duplicates; automatic global validation occurs before append. Local configuration callbacks invalidate structure; global/player configuration callbacks invalidate properties.',
            'Update profiles the entire operation, clears a destroyed global, removes destroyed players, rebuilds dirty data, skips empty property sets, then binds and checks baseline changes. Resolution cache uses source-presence, geometry-version and strict squared-distance >1e-8; NaN comparisons remain false.',
            'Player/blend changes may resolve using cached zone activity; value-only changes replay blends, baseline-only changes evaluate, otherwise Apply is skipped. Cache commits follow successful Blend; dirty flags clear before Apply.',
            'Build installs a newly constructed PropertySet before full compilation, always disposes the previous set in finally, and retains earlier mutations on failure. The properties-only branch reuses spatial ranges. Prepare and final flag commits precede BuildComplete.',
            'Dispose marks disposed first, detaches camera callbacks, disposes spatial/query, unregisters volumes backwards, clears global and player callbacks, then disposes properties/errors and invokes Disposed before clearing events. Failure prevents retries and later cleanup.',
            'Original FH4 regions retain profiler/property cleanup actions, exact catch RTTI, handler funclets, IP states and continuations. Typed wrapper/native-thread-abort handlers implement C# cleanup propagation, not additional invented recovery catches.',
            'Explicit source .cctor scaffold was converted to static field initializers to preserve original BeforeFieldInit. Its original token/address remain a clear provenance comment; compiler-generated method is independently signature/IL bound.',
            'Original constructor source parameter has explicit metadata null default (parameterIndex99027,dataIndex-1). Source emits source=null and keeps Optional|HasDefault0x1010; only the missing DummyDll Constant comparison row is restored from this exact native default.'
        ],
        'limitations':[
            'Original native/client code is inspected statically and never loaded or executed.',
            'Focused checks exercise actual System orchestration with recording boundaries. Full Unity/RenderStack integration, rendering, jobs, allocators, native object lifetime and external profiler behavior are not established.',
            'Unity object truth/equality fixture models selected live/destroyed/null cases only; it does not establish native object identities, instance-ID reuse or engine lifecycle behavior.',
            'The separate PropertySet/SpatialData/BlendQuery algorithms are identified boundaries here; their prior proofs remain independent, and this verifier does not claim full integrated pipeline equivalence.',
            'Complete type coverage also depends on the3existing accessor proofs. No whole-assembly completion or client execution is claimed.'
        ]}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'output':PROOF,'methods':len(methods),'completeTypes':1,'checksPerConfiguration':runs[0]['checks'],'status':'passed'}))


if __name__=='__main__':main()
