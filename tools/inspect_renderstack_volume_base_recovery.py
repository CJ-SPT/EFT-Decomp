"""Verify original RenderStackVolume methods, contracts and actual source."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import textwrap
from inspect_buffers_recovery import identity
from inspect_renderstack_volume_base import collect
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
NATIVE='evidence/renderstack-volume-base-native.json'
PROOF='evidence/renderstack-volume-base-recovery.json'
PROJECT='tools/verify-renderstack-volume-base/VerifyRenderStackVolumeBase.csproj'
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


def main():
    out=ROOT/'out/renderstack-volume-base/final';out.mkdir(parents=True,exist_ok=True)
    source=ROOT/'src/RenderStack'/SOURCE
    dependencies=[ROOT/'src/RenderStack/RenderStackStructure'/name for name in ['Volumes/RenderStackVolumeProperty.cs','Volumes/VolumePropertyState.cs','Core/VolumeValue.cs','Volumes/VolumeParameter.cs','Volumes/VolumeLinearParameter.cs','Volumes/VolumeFloat.cs','Volumes/VolumeChoice.cs','Volumes/VolumeTime.cs','Volumes/VolumePropertyMask.cs','Volumes/RenderStackVolumeOperation.cs']]
    template=ROOT/'tools/read_global_events_contracts.ps1'
    snapshots=[identity(p) for p in [source,ROOT/PROJECT,ROOT/'tools/verify-renderstack-volume-base/Program.cs',ROOT/'tools/verify-renderstack-volume-base/Fixtures.cs',ROOT/'Directory.Build.props',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'tools/recover_renderstack_volumes.py',Path(__file__),template]+dependencies]
    zone_path=ROOT/'src/RenderStack/RenderStackStructure/Volumes/RenderStackVolumeZone.cs'
    companion_path=ROOT/'evidence/renderstack-volume-components-recovery.json'
    snapshots += [identity(zone_path),identity(companion_path)]
    companion=json.loads(companion_path.read_text())
    wrapper=next(m for m in companion['methods'] if m['originalToken']=='0x06000F95')
    if companion['status']!='managed-verified' or normalized(wrapper['body'])!=normalized('BindTo(FindVolume(excluded));'):raise ValueError('Original public zone wrapper equivalence differs')
    zone_text=zone_path.read_text();_,zs,ze=member_body(zone_text,0x06000F95)
    zone_body='\n'.join(textwrap.dedent(zone_text[zs+1:ze-1]).strip().splitlines()[2:]).strip()
    if normalized(zone_body)!=normalized(wrapper['body']):raise ValueError('Zone wrapper source changed after companion verification')
    native_paths=[ROOT/'tools'/name for name in ['inspect_renderstack_volume_base.py','inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']]
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp')
    native_paths += [header/name for name in ['il2cpp-blob.h','vm/GlobalMetadata.cpp','il2cpp-class-internals.h','il2cpp-metadata.h']]
    native_paths += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',ROOT/'evidence/registration-feasibility.json',GAME/'BepInEx/core/Iced.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',ROOT/'out/animation-reference-inputs/Il2CppDummyDll.dll']
    snapshots += [identity(p) for p in native_paths]
    native=collect();assert native['summary']['methods']==29
    runs=[]
    for configuration in ['Release','Debug']:
        log=out/(configuration+'.log');result=run(['dotnet','run','--project',PROJECT,'--configuration',configuration,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_VOLUME_BASE_OK checks=(\d+)$',result,re.M)
        if not match:raise ValueError('Actual source marker missing')
        runs.append({'configuration':configuration,'status':'passed','checks':int(match[1]),'log':identity(log)})
    reader=template.read_text(encoding='utf-8-sig')
    before='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Volumes.RenderStackVolume' } | ForEach-Object {"
    if reader.count(before)!=1:raise ValueError('Contract selector template changed')
    helper=out/'read-selected-contracts.ps1';helper.write_text(reader.replace(before,after),encoding='utf-8')
    contracts=out/'selected-contracts.json';assembly=ROOT/'out/managed/VerifyRenderStackVolumeBase/Release/net9.0/GameAssembly.RenderStackVolumeBase.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(contracts)],out/'contract-reader.log')
    original,recovered=json.loads(contracts.read_text(encoding='utf-8-sig'))
    optional_representation=[]
    for method in original['types'][0]['methods']:
        if method['token']!='0x06000F39':continue
        target=next(m for m in recovered['types'][0]['methods'] if m['signature']==method['signature'])
        old,new=method['parameters'][0],target['parameters'][0]
        default=next(m for t in native['declarations'] for m in t['methods'] if m['token']==0x06000F39)['parameters'][0]['default']
        if default['parameterIndex']!=98984 or default['dataIndex']!=-1 or default['value'] is not None:raise ValueError('Original explicit-null optional default differs')
        if old['flags']!=4112 or new['flags']!=4112 or old['hasConstant'] or not new['hasConstant'] or old['constant'] is not None or new['constant'] is not None:raise ValueError('Original/source null-default representation differs')
        optional_representation.append({'originalMethodToken':'0x06000F39','parameter':'excluded','originalMetadataDefault':default,'originalDummyHasConstant':False,'sourceHasConstant':True,'scope':'Original metadata explicitly records null via kDefaultValueIndexNull. Only the missing DummyDll Constant row is restored for comparison; Optional/HasDefault flags and all names/types/attributes are strict.'})
        old['hasConstant']=True
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('Complete logical volume declaration differs: '+str(contracts))
    counts={'types':len(original['types']),'fields':sum(len(t['fields']) for t in original['types']),'methods':sum(len(t['methods']) for t in original['types'])}
    if counts!={'types':1,'fields':8,'methods':32}:raise ValueError('Complete volume declaration count differs')
    text=source.read_text(encoding='utf-8-sig')
    initializers=['private List<RenderStackVolumeProperty> _properties = new List<RenderStackVolumeProperty>();','private readonly List<RenderStackVolumeZone> _zones = new List<RenderStackVolumeZone>();']
    if any(normalized(line) not in normalized(text) for line in initializers):raise ValueError('Native field initializer order/allocations differ')
    if text.index(initializers[0])>=text.index(initializers[1]):raise ValueError('Owned list allocation order differs')
    mapping={int(m['originalToken'],16):m for m in json.loads((ROOT/'src/RenderStack/.unrecovered-methods.json').read_text())['methods']}
    methods=[]
    for owner in native['declarations']:
        for m in owner['methods']:
            token=m['tokenHex'];a,start,end=member_body(text,m['token']);lines=textwrap.dedent(text[start+1:end-1]).strip().splitlines()
            if lines[:2]!=['// Reimplemented token='+token+'; native variants in '+NATIVE+'.','// Evidence: '+PROOF+'.']:raise ValueError('Original body provenance differs: '+token)
            body='\n'.join(lines[2:]).strip()
            if normalized(body)!=normalized(EXPECTED[token]):raise ValueError('Reviewed volume body differs: '+token)
            bound=[b for b in native['nativeBodies'] if m['methodIndex'] in b['methodIndices']]
            if not bound:raise ValueError('Selected original method lacks native binding')
            methods.append({'originalToken':token,'dummyToken':mapping[m['token']]['dummyToken'],'methodIndex':m['methodIndex'],'typeDefinitionIndex':owner['typeDefinitionIndex'],'declaringType':mapping[m['token']]['declaringType'],'sourceFile':SOURCE,'method':m['name'],'nativeBodies':bound,'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'status':'managed-verified'})
    if 'UNRECOVERED IL2CPP BODY' in text:raise ValueError('Volume still contains unknown source bodies')
    for f in native['declarations'][0]['fields']:
        pattern=r'\[Token\(Token\s*=\s*"0x0?'+f"{f['token']:X}"+r'"\)\]\s*\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
        match=re.search(pattern,text)
        if not match or int(match[1],16)!=f['nativeOffset']:raise ValueError('Native field offset differs: '+f['name'])
    for record in snapshots+native['readerInputs']+[native['binary'],native['metadata'],native['registration']]:
        if identity(Path(record['path']))['sha256']!=record['sha256']:raise ValueError('Verification input changed: '+record['path'])
    owner=native['declarations'][0]
    reviewed_types=[{'declaringType':original['types'][0]['name'],'typeDefinitionIndex':owner['typeDefinitionIndex'],'originalTypeToken':f"0x{owner['token']:08X}",'fieldCount':8,'methodCount':32,'sourceFile':SOURCE,'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}]
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'Twenty-nine remaining RenderStackVolume bodies and complete32method/8field declaration contract; three old leaf getters retain separate native proofs.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':identity(ROOT/NATIVE),'proofTool':identity(Path(__file__)),
        'methods':methods,'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(source)['sha256']}],'reviewedTypes':reviewed_types,'counts':counts,
        'contractComparison':{'status':'passed',**counts,'nativeFieldOffsetsChecked':8,'retainedContracts':identity(contracts),'readerTemplate':identity(template),'derivedReader':identity(helper),'privateEventFieldNameRepresentations':RENAMES,'optionalParameterDefaultRepairs':optional_representation},
        'managedVerification':{'project':PROJECT,'runs':runs,'boundaryFixtures':'Actual Volume, Property, Parameter/Value/State source executes together. Explicit Unity component/object/discovery, registry/system and zone boundaries expose callback and failure order without running original code.'},
        'inlinedZoneWrapper':{'proof':identity(companion_path),'source':identity(zone_path),'originalToken':'0x06000F95','body':wrapper['body'],'nativeBodies':wrapper['nativeBodies'],'scope':'Public Zone.Bind preserves the FindVolume-then-BindTo sequence inlined in native base BindZones. Original private access contracts remain intact; component integration verifies the combined source.'},'verificationInputs':snapshots,'actualSourceDependencies':[identity(p) for p in dependencies],
        'reviewDecisions':['Atomic event accessors compare delegate references, preserve duplicates and remove the last matching subsequence; notification failures propagate after preceding mutations.',
            'Lookup is lazy, exact runtime type keyed, skips null properties, retains first duplicate and is not invalidated by property notifications. Generic TryGet uses isinst, not a throwing cast.',
            'Interpolation checks Unity truthiness of start/end first, clamps ordered values while preserving NaN and signed zero, validates both required-type sets, then iterates nonnull destinations with nonshortcircuit changes. Configuration notification precedes the unconditional value notification.',
            'Registration short-circuits IsLocal before IsGlobal, reads active state before same-system comparison, unregisters inactive volumes, and assigns a new system only after Add succeeds. Failed Remove retains the previous registration; failed new Add leaves detached state.',
            'Enable binds child zones before registry registration and static notification. Disable unregisters then notifies. Destroy binds with self excluded then clears zones and does not add unobserved unregistration.',
            'The base BindZones calls the original public Zone.Bind wrapper, whose separately verified body is BindTo(FindVolume(excluded)); native base code has that wrapper inlined. Private Zone helpers remain private.',
            'Property and zone lists initialize in that order before the external base constructor; the tracked original constructor body remains empty after those field initializers.'],
        'limitations':['Original native client code is inspected as bytes, never loaded or executed. Complete RenderStack and Unity rendering are not established.',
            'External component discovery, Unity object lifecycle/truthiness and registration/zone side effects are controllable boundary fixtures, not recovered engine implementations.',
            'Concurrent event subscription is exercised in managed checks; original AOT synchronization, GC barriers, native engine races and allocation exhaustion are not executed.',
            'Complete type coverage also depends on the separately verified three leaf getters; original physical source layout/compiler settings are not claimed.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'status':'passed','methods':len(methods),'completeTypes':1,'checksPerConfiguration':runs[0]['checks']}))


if __name__=='__main__':main()
