"""Static recovery data and helpers for RenderStack volume base."""
from pathlib import Path
import subprocess
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
NATIVE='evidence/renderstack-volume-base-native.json'
PROOF='evidence/renderstack-volume-base-recovery.json'
SOURCE='RenderStackStructure/Volumes/RenderStackVolume.cs'
EXPECTED={'0x06000F1E': 'return _properties;',
 '0x06000F20': 'return !IsGlobal;',
 '0x06000F22': 'if (_priority != value)\n{\n    _priority = value;\n    m_ConfigurationChanged?.Invoke();\n}',
 '0x06000F23': 'return _zones;',
 '0x06000F25': 'Action current = m_EnabledChanged;\n'
               'Action previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action updated = (Action)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m_EnabledChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06000F26': 'Action current = m_EnabledChanged;\n'
               'Action previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action updated = (Action)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m_EnabledChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06000F27': 'Action current = m_ConfigurationChanged;\n'
               'Action previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action updated = (Action)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m_ConfigurationChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06000F28': 'Action current = m_ConfigurationChanged;\n'
               'Action previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action updated = (Action)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m_ConfigurationChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06000F29': 'Action current = m_ValuesChanged;\n'
               'Action previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action updated = (Action)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m_ValuesChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06000F2A': 'Action current = m_ValuesChanged;\n'
               'Action previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action updated = (Action)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m_ValuesChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06000F2B': 'property = Get(typeof(T)) as T;\nreturn property != null;',
 '0x06000F2C': 'if (!start)\n'
               '{\n'
               '    throw new ArgumentNullException(nameof(start));\n'
               '}\n'
               'if (!end)\n'
               '{\n'
               '    throw new ArgumentNullException(nameof(end));\n'
               '}\n'
               't = Mathf.Clamp01(t);\n'
               'RequirePropertiesOf(start);\n'
               'RequirePropertiesOf(end);\n'
               'bool changed = false;\n'
               'foreach (RenderStackVolumeProperty property in _properties)\n'
               '{\n'
               '    if (property != null)\n'
               '    {\n'
               '        Type type = property.GetType();\n'
               '        changed |= property.Lerp(start.Get(type), end.Get(type), t);\n'
               '    }\n'
               '}\n'
               'if (changed)\n'
               '{\n'
               '    m_ConfigurationChanged?.Invoke();\n'
               '}\n'
               'm_ValuesChanged?.Invoke();',
 '0x06000F2D': 'm_ValuesChanged?.Invoke();',
 '0x06000F2E': 'm_ConfigurationChanged?.Invoke();',
 '0x06000F2F': '_zones.Add(zone);\nm_ConfigurationChanged?.Invoke();',
 '0x06000F30': '_zones.Remove(zone);\nm_ConfigurationChanged?.Invoke();',
 '0x06000F31': 'Register(RenderStackInstance.VolumeSystem);',
 '0x06000F32': 'if (!IsLocal && !IsGlobal)\n'
               '{\n'
               '    return;\n'
               '}\n'
               'if (!isActiveAndEnabled)\n'
               '{\n'
               '    Unregister();\n'
               '    return;\n'
               '}\n'
               'if (_registeredSystem != volumeSystem)\n'
               '{\n'
               '    Unregister();\n'
               '    if (volumeSystem != null)\n'
               '    {\n'
               '        volumeSystem.Add(this);\n'
               '        _registeredSystem = volumeSystem;\n'
               '    }\n'
               '}',
 '0x06000F33': 'if (_registeredSystem != null)\n'
               '{\n'
               '    _registeredSystem.Remove(this);\n'
               '    _registeredSystem = null;\n'
               '}',
 '0x06000F34': 'return FindObjectsByType<RenderStackVolume>(FindObjectsInactive.Exclude, '
               'FindObjectsSortMode.InstanceID);',
 '0x06000F35': 'if (IsLocal || IsGlobal)\n{\n    BindZones(null);\n    Register();\n    m_EnabledChanged?.Invoke();\n}',
 '0x06000F36': 'if (IsLocal || IsGlobal)\n{\n    Unregister();\n    m_EnabledChanged?.Invoke();\n}',
 '0x06000F37': 'm_ValuesChanged?.Invoke();',
 '0x06000F38': 'BindZones(this);\n_zones.Clear();',
 '0x06000F39': 'foreach (RenderStackVolumeZone zone in GetComponentsInChildren<RenderStackVolumeZone>())\n'
               '{\n'
               '    zone.Bind(excluded);\n'
               '}',
 '0x06000F3A': 'if (_lookup == null)\n{\n    _lookup = CreateLookup();\n}\nreturn _lookup.GetValueOrDefault(type);',
 '0x06000F3B': 'Dictionary<Type, RenderStackVolumeProperty> lookup = new Dictionary<Type, '
               'RenderStackVolumeProperty>(_properties.Count);\n'
               'foreach (RenderStackVolumeProperty property in _properties)\n'
               '{\n'
               '    if (property != null)\n'
               '    {\n'
               '        lookup.TryAdd(property.GetType(), property);\n'
               '    }\n'
               '}\n'
               'return lookup;',
 '0x06000F3C': 'foreach (RenderStackVolumeProperty property in source._properties)\n'
               '{\n'
               '    if (property != null && Get(property.GetType()) == null)\n'
               '    {\n'
               '        throw new InvalidOperationException(\n'
               '            "[rs] Volume \'" + name + "\' has no " + property.GetType().Name + " required by \'" + '
               'source.name + "\'"\n'
               '        );\n'
               '    }\n'
               '}',
 '0x06000F3D': ''}


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8')
    if result.returncode:raise ValueError('Verification command failed: '+str(log))
    return result.stdout
RENAMES={'m_EnabledChanged':'EnabledChanged','m_ConfigurationChanged':'ConfigurationChanged','m_ValuesChanged':'ValuesChanged'}


def shape(value):
    if isinstance(value,str):
        for before,after in RENAMES.items():value=value.replace(before,after)
        return value
    if isinstance(value,list):return [shape(v) for v in value]
    if isinstance(value,dict):return {k:shape(v) for k,v in value.items() if k not in {'body','token','annotationToken'}}
    return value
