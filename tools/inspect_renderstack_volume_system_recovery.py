"""Static recovery data and helpers for RenderStack volume system."""
from pathlib import Path
import subprocess
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCE='RenderStackStructure/Volumes/RenderStackVolumeSystem.cs'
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
