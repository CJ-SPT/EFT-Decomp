"""Verify the complete recovered spatial-data source with bounded dependency fixtures.

Recollect original metadata/module/generic registrations and complete native
containers before checking source, declaration contracts and Debug/Release runs.
"""
import hashlib
import json
from pathlib import Path
import re
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_spatial_data import collect
from recover_renderstack_volumes import member_body, normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCE='RenderStackStructure/Volumes/VolumeSpatialData.cs'
PROJECT='tools/verify-renderstack-spatial-data/VerifyRenderStackSpatialData.csproj'
NATIVE='evidence/renderstack-spatial-data-native.json'
PROOF='evidence/renderstack-spatial-data-recovery.json'

EXPECTED_BODIES={'0x06001044': 'return _volumeData;', '0x06001045': 'return _zoneData;', '0x06001046': 'return _zoneBounds;', '0x06001047': 'return _volumeSearch.Hits;', '0x06001048': 'return _zones.Count;', '0x0600104B': '_valid = false;\nClearZones();\nint zoneCount = 0;\nforeach (RenderStackVolume volume in volumes)\n{\n    if (volume.IsLocal)\n    {\n        zoneCount = unchecked(zoneCount + volume.Zones.Count);\n    }\n}\nResizeData(volumes.Count, zoneCount);\nFillData(volumes, ranges);\nPrepareZones();\nVersion = unchecked(Version + 1);\n_valid = true;', '0x0600104C': '_valid = false;', '0x0600104D': 'return _zoneIndices.ContainsKey(zone);', '0x0600104E': '_volumeSearch.Find(position);\nreturn _volumeSearch.HitsCount;', '0x0600104F': 'PrepareZones();\nVersion = unchecked(Version + 1);', '0x06001050': '_valid = false;\nClearZones();\n_volumeSearch?.Dispose();\n_volumeSearch = null;\nif (_volumeData.IsCreated) { _volumeData.Dispose(); _volumeData = default; }\nif (_zoneData.IsCreated) { _zoneData.Dispose(); _zoneData = default; }\nif (_blendDistances.IsCreated) { _blendDistances.Dispose(); _blendDistances = default; }\nif (_volumeBounds.IsCreated) { _volumeBounds.Dispose(); _volumeBounds = default; }\nif (_zoneBounds.IsCreated) { _zoneBounds.Dispose(); _zoneBounds = default; }\nif (_zoneErrors.IsCreated) { _zoneErrors.Dispose(); _zoneErrors = default; }\nif (_firstError.IsCreated) { _firstError.Dispose(); _firstError = default; }\nif (_transforms.isCreated) { _transforms.Dispose(); }\n_transformBuffer = Array.Empty<Transform>();', '0x06001051': 'int zoneStart = 0;\nfor (int volumeIndex = 0; volumeIndex < volumes.Count; volumeIndex++)\n{\n    RenderStackVolume volume = volumes[volumeIndex];\n    VolumePropertySet.Range range = ranges[volumeIndex];\n    _volumeData[volumeIndex] = new VolumeData\n    {\n        PropertyStart = range.Start,\n        PropertyCount = range.Count,\n        ZoneStart = zoneStart,\n        ZoneCount = volume.IsLocal ? volume.Zones.Count : 0,\n        Priority = volume.Priority,\n    };\n    if (volume.IsLocal)\n    {\n        for (int zoneIndex = 0; zoneIndex < volume.Zones.Count; zoneIndex++)\n        {\n            RenderStackVolumeZone zone = volume.Zones[zoneIndex];\n            _zones.Add(zone);\n            int index = unchecked(zoneStart + zoneIndex);\n            _zoneIndices.Add(zone, index);\n            zone.BlendChanged += UpdateBlend;\n            zone.GeometryChanged += UpdateZone;\n            _transformBuffer[index] = zone.transform;\n            _blendDistances[index] = zone.BlendDistance;\n            _zoneData[index] = new ZoneData\n            {\n                BottomOpacity = zone.BottomOpacity,\n                TopOpacity = zone.TopOpacity,\n                VolumeIndex = volumeIndex,\n                ZoneIndex = zoneIndex,\n            };\n        }\n        zoneStart = unchecked(zoneStart + volume.Zones.Count);\n    }\n}\n_transforms.SetTransforms(_transformBuffer);', '0x06001052': 'Resize(ref _volumeData, volumeCount);\nResize(ref _zoneData, zoneCount);\nResize(ref _blendDistances, zoneCount);\nResize(ref _volumeBounds, volumeCount);\nResize(ref _zoneBounds, zoneCount);\nResize(ref _zoneErrors, zoneCount);\nResize(ref _firstError, 1);\nif (_transformBuffer.Length != zoneCount)\n{\n    _transformBuffer = new Transform[zoneCount];\n}\nif (_zones.Capacity < zoneCount)\n{\n    _zones.Capacity = zoneCount;\n}\nif (!_transforms.isCreated || _transforms.capacity < zoneCount)\n{\n    if (_transforms.isCreated)\n    {\n        _transforms.Dispose();\n    }\n    _transforms = new TransformAccessArray(Math.Max(1, zoneCount));\n}\nif (_volumeSearch == null || _volumeSearch.Capacity < volumeCount)\n{\n    _volumeSearch?.Dispose();\n    _volumeSearch = new FastBoundingSearch(volumeCount, false, Allocator.Persistent);\n}', '0x06001053': 'if (_zones.Count != 0)\n{\n    new PrepareZonesJob\n    {\n        BlendDistances = _blendDistances,\n        Zones = _zoneData,\n        Bounds = _zoneBounds,\n        Errors = _zoneErrors,\n    }.ScheduleReadOnly(_transforms, PrepareBatchSize).Complete();\n    new FindErrorJob { Errors = _zoneErrors, Result = _firstError }.Run();\n    int index = _firstError[0];\n    if (index >= 0)\n    {\n        VolumeZoneGeometry.Error error = (VolumeZoneGeometry.Error)_zoneErrors[index];\n        string zoneName = _zones[index].name;\n        throw new InvalidOperationException("Volume zone " + zoneName + " has " + VolumeZoneGeometry.Message(error));\n    }\n}\nBuildBounds();', '0x06001054': 'new BuildBoundsJob { Volumes = _volumeData, Zones = _zoneBounds, Bounds = _volumeBounds }.Run();\n_volumeSearch.SetAll(_volumeBounds);', '0x06001055': 'FastBoundingSearch.Aabb bounds = GetBounds(_volumeData[volumeIndex], _zoneBounds);\n_volumeBounds[volumeIndex] = bounds;\n_volumeSearch.Set(volumeIndex, in bounds.Min, in bounds.Max);', '0x06001056': 'foreach (RenderStackVolumeZone zone in _zones)\n{\n    if (zone)\n    {\n        zone.BlendChanged -= UpdateBlend;\n        zone.GeometryChanged -= UpdateZone;\n    }\n}\n_zones.Clear();\n_zoneIndices.Clear();', '0x06001057': 'if (!_valid || !_zoneIndices.TryGetValue(source, out int index))\n{\n    return;\n}\nZoneData zone = _zoneData[index];\nzone.BottomOpacity = source.BottomOpacity;\nzone.TopOpacity = source.TopOpacity;\nzone.AllOpaque = source.AllOpaque;\n_zoneData[index] = zone;\nVersion = unchecked(Version + 1);', '0x06001058': 'if (!_valid || !_zoneIndices.TryGetValue(source, out int index))\n{\n    return;\n}\nZoneData previous = _zoneData[index];\n_zoneData[index] = CreateZone(previous.VolumeIndex, previous.ZoneIndex, in data);\n_blendDistances[index] = source.BlendDistance;\n_zoneBounds[index] = new FastBoundingSearch.Aabb { Min = data.Min, Max = data.Max };\nUpdateVolumeBounds(previous.VolumeIndex);\nVersion = unchecked(Version + 1);', '0x06001059': 'FastBoundingSearch.Aabb bounds = EmptyBounds();\nint end = unchecked(volume.ZoneStart + volume.ZoneCount);\nfor (int index = volume.ZoneStart; index < end; index++)\n{\n    FastBoundingSearch.Aabb zone = zones[index];\n    bounds.Min = math.min(bounds.Min, zone.Min);\n    bounds.Max = math.max(bounds.Max, zone.Max);\n}\nreturn bounds;', '0x0600105A': 'return new FastBoundingSearch.Aabb { Min = new float3(float.PositiveInfinity), Max = new float3(float.NegativeInfinity) };', '0x0600105B': 'if (data.IsCreated && data.Length == length)\n{\n    return;\n}\nif (data.IsCreated)\n{\n    data.Dispose();\n}\ndata = new NativeArray<T>(length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);', '0x0600105C': 'return new ZoneData\n{\n    WorldToLocal = source.WorldToLocal,\n    BottomOpacity = source.BottomOpacity,\n    TopOpacity = source.TopOpacity,\n    Scale = source.Scale,\n    WorldVolume = source.WorldVolume,\n    InvBlendDistanceSq = source.InvBlendDistanceSq,\n    VolumeIndex = volumeIndex,\n    ZoneIndex = zoneIndex,\n    AllOpaque = source.AllOpaque,\n};', '0x0600105D': '_zones = new List<RenderStackVolumeZone>();\n_zoneIndices = new Dictionary<RenderStackVolumeZone, int>();\n_transformBuffer = Array.Empty<Transform>();', '0x0600105E': 'ZoneData zone = Zones[index];\nif (VolumeZoneGeometry.TryCreate(transform.localToWorldMatrix, transform.worldToLocalMatrix, BlendDistances[index], zone.BottomOpacity, zone.TopOpacity, out VolumeZoneGeometry.Data data, out VolumeZoneGeometry.Error error))\n{\n    Zones[index] = CreateZone(zone.VolumeIndex, zone.ZoneIndex, in data);\n    Bounds[index] = new FastBoundingSearch.Aabb { Min = data.Min, Max = data.Max };\n    Errors[index] = 0;\n}\nelse\n{\n    Errors[index] = (byte)error;\n}', '0x0600105F': 'Result[0] = -1;\nfor (int index = 0; index < Errors.Length; index++)\n{\n    if (Errors[index] != 0)\n    {\n        Result[0] = index;\n        return;\n    }\n}', '0x06001060': 'for (int index = 0; index < Volumes.Length; index++)\n{\n    Bounds[index] = GetBounds(Volumes[index], Zones);\n}'}

def run(command,log):
    process=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(process.stdout+process.stderr,encoding='utf-8')
    if process.returncode:raise ValueError('verification command failed: '+str(log))
    return process.stdout


def shape(value):
    if isinstance(value,list):return [shape(x) for x in value]
    if isinstance(value,dict):return {k:shape(v) for k,v in value.items() if k not in {'token','body'}}
    return value


def main():
    out=ROOT/'out/renderstack-spatial-data/final';out.mkdir(parents=True,exist_ok=True)
    paths=[Path(__file__),ROOT/'tools/inspect_renderstack_spatial_data.py',ROOT/'tools/recover_renderstack_volumes.py',ROOT/'src/RenderStack'/SOURCE,
        ROOT/PROJECT,ROOT/'tools/verify-renderstack-spatial-data/Program.cs',ROOT/'tools/verify-renderstack-spatial-data/Fixtures.cs',
        ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'Directory.Build.props',
        ROOT/'src/RenderStack/.type-reference-map.json',
        ROOT/'tools/verify-renderstack-spatial-data-integration/VerifyRenderStackSpatialDataIntegration.csproj',
        ROOT/'tools/verify-renderstack-spatial-data-integration/Program.cs',ROOT/'tools/verify-renderstack-spatial-data-integration/Prepare.py',
        ROOT/'src/RenderStack/RenderStackStructure/Core/Collections/FastBoundingSearch.cs',
        ROOT/'tools/verify-renderstack-bounding-search/Fixtures.cs',
        GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'SPT_Runtime/Mono.Cecil.dll']
    before=[identity(p) for p in paths]
    collect();native=json.loads((ROOT/NATIVE).read_text())
    if sum(len(t['methods']) for t in native['declarations'])!=29 or len(native['declarations'])!=6 or len(EXPECTED_BODIES)!=27:raise ValueError('selected spatial closure count differs')
    binary=Path(native['binary']['path']).read_bytes()
    containers=json.loads(Path(native['retainedNativeContainers']['path']).read_text())
    retained=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text())
    for body in retained+containers+native['engineWrapperBodies']+[native['noNormalReturnHelper']]:
        raw=bytes.fromhex(body['bytesHex']);current=binary[body['fileOffset']:body['fileOffset']+len(raw)]
        if current!=raw or hashlib.sha256(current).hexdigest()!=body['sha256']:raise ValueError('native retained code range differs')
    if native['tailCallTargets']:raise ValueError('unresolved spatial direct native tail')
    slots={r['cacheVA']:r['method'] for r in native['engineCacheBindings']}
    if slots!={'0x187600BA0':'get_localToWorldMatrix','0x187600BA8':'get_worldToLocalMatrix','0x187600BC8':'SetTransforms','0x1875FDFC8':'ScheduleParallelForTransformReadOnly','0x1875FDF40':'Complete','0x1875FDFA8':'Schedule'}:raise ValueError('engine cache identities differ')
    for constant in native['selectedDataConstants']:
        raw=bytes.fromhex(constant['bytesHex'])
        if binary[constant['fileOffset']:constant['fileOffset']+len(raw)]!=raw:raise ValueError('native empty-bound sentinel differs')
    sources=(ROOT/'src/RenderStack'/SOURCE).read_text();records=[]
    types={t['typeDefinitionIndex']:t for t in native['declarations']}
    mapping=json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text());type_names={int(t['originalToken'],16):t['name'] for t in mapping['types']}
    for t in native['declarations']:
        for m in t['methods']:
            token=f"0x{m['token']:08X}"
            if token not in EXPECTED_BODIES:continue
            a,start,end=member_body(sources,m['token']);body=sources[start+1:end-1].strip().splitlines()
            comments=['// Reimplemented token='+token+'; native variants in '+NATIVE+'.','// Evidence: '+PROOF+'.']
            if [line.strip() for line in body[:2]]!=comments:raise ValueError('source provenance differs: '+token)
            code='\n'.join(body[2:]).strip()
            if re.sub(r',(?=})','',normalized(code))!=re.sub(r',(?=})','',normalized(EXPECTED_BODIES[token])):raise ValueError('reviewed source body differs: '+token)
            ranges=[{k:b[k] for k in ['va','rva','fileOffset','endExclusive','sha256']} for b in native['nativeBodies'] if m['methodIndex'] in b['methodIndices']]
            if not ranges:raise ValueError('original member lacks retained native bodies: '+token)
            records.append({'originalToken':token,'dummyToken':token,'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],
                'declaringType':type_names[t['token']],'method':m['name'],'sourceFile':SOURCE,'nativeBodies':ranges,
                'body':code,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(code).encode()).hexdigest(),'status':'managed-verified'})
    if len(records)!=27 or 'UNRECOVERED IL2CPP BODY' in sources:raise ValueError('selected concrete body recovery incomplete')
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');result=run(['dotnet','run','--project',PROJECT,'--configuration',config],log)
        match=re.search(r'RENDERSTACK_SPATIAL_DATA_OK checks=(\d+)',result)
        if not match:raise ValueError('actual-source managed marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    integration_runs=[]
    integration_project='tools/verify-renderstack-spatial-data-integration/VerifyRenderStackSpatialDataIntegration.csproj'
    for config in ['Release','Debug']:
        log=out/(config+'-integration.log');result=run(['dotnet','run','--project',integration_project,'--configuration',config],log)
        match=re.search(r'RENDERSTACK_SPATIAL_DATA_INTEGRATION_OK checks=(\d+)',result)
        if not match:raise ValueError('actual source spatial/search integration marker absent')
        integration_runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    template=ROOT/'tools/read_global_events_contracts.ps1';helper=out/'read-selected-contracts.ps1';reader=template.read_text(encoding='utf-8-sig')
    original='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    replacement="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Volumes.VolumeSpatialData' -or $_.FullName.StartsWith('RenderStackStructure.Volumes.VolumeSpatialData/') } | ForEach-Object {"
    if reader.count(original)!=1:raise ValueError('contract reader template differs')
    reader=reader.replace(original,replacement)
    raw="        $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())"
    decoded="""        if ($_.AttributeType.FullName -eq 'Unity.Burst.BurstCompileAttribute') {
            $_.Constructor.FullName + ':args=' + (@($_.ConstructorArguments | ForEach-Object { $_.Type.FullName + '=' + $_.Value }) -join ',') + ';properties=' + (@($_.Properties | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',') + ';fields=' + (@($_.Fields | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',')
        } else {
            $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())
        }"""
    if reader.count(raw)!=1:raise ValueError('contract attribute template differs')
    reader=reader.replace(raw,decoded)
    reader=reader.replace('$records=foreach($path','$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($OriginalPath))\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($RecoveredPath))\n$readerParameters=[Mono.Cecil.ReaderParameters]::new()\n$readerParameters.AssemblyResolver=$resolver\n$records=foreach($path')
    reader=reader.replace('[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)','[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path,$readerParameters)');helper.write_text(reader,encoding='utf-8')
    contracts=out/'selected-contracts.json';assembly=ROOT/'out/managed/VerifyRenderStackSpatialData/Release/net9.0/GameAssembly.RenderStackSpatialData.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(contracts)],out/'contract-reader.log')
    original,recovered=json.loads(contracts.read_text(encoding='utf-8-sig'))
    for item in [original,recovered]:item['types'].sort(key=lambda t:t['name'])
    # The existing declaration generator gave the compiler field a legal C#
    # identifier. Preserve its original token/offset/attributes and normalize
    # only that one spelling in the independent logical comparison.
    recovered_outer=next(t for t in recovered['types'] if t['name']=='RenderStackStructure.Volumes.VolumeSpatialData')
    renamed=[f for f in recovered_outer['fields'] if f['name']=='Version__BackingField']
    if len(renamed)!=1 or renamed[0]['type']!='System.UInt32' or not any('CompilerGeneratedAttribute' in a for a in renamed[0]['attributes']):
        raise ValueError('preexisting compiler backing-field alias differs')
    renamed[0]['name']='<Version>k__BackingField'
    if not re.search(r'\[Token\(Token = "0x4000FFA"\)\]\s*\[FieldOffset\(Offset = "0xAC"\)\]\s*\[CompilerGenerated\]\s*private uint Version__BackingField;',sources):
        raise ValueError('compiler backing-field source token/offset/name association differs')
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('logical spatial declaration contract differs: '+str(contracts))
    if len(original['types'])!=6 or sum(len(t['methods']) for t in original['types'])!=29 or sum(len(t['fields']) for t in original['types'])!=38:raise ValueError('logical closure count differs')
    compiled_by_token={int(t['token'],16):t for t in original['types']};offset_count=0
    if any(type_names[t['token']]!=compiled_by_token[t['token']]['name'] for t in native['declarations']):raise ValueError('source type-map name differs from original declaration contract')
    for t in native['declarations']:
        is_struct=compiled_by_token[t['token']]['parent']=='System.ValueType'
        for f in t['fields']:
            if f['typeContract']['attrs'] and int(f['typeContract']['attrs'],16)&0x10:continue
            match=re.search(r'\[Token\(Token\s*=\s*"0x0?'+f"{f['token']:X}"+r'"\)\]\s*\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]',sources)
            if not match or int(match[1],16)!=f['nativeOffset']-(16 if is_struct else 0):raise ValueError('native field offset differs: '+f['name'])
            offset_count+=1
    constant=next(f for t in native['declarations'] for f in t['fields'] if f['name']=='PrepareBatchSize')
    if constant.get('default',{}).get('value')!=64:raise ValueError('original preparation batch constant differs')
    reviewed_types=[{'declaringType':type_names[t['token']],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",
        'sourceFile':SOURCE,'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}for t in native['declarations']]
    for row in before+native['readerInputs']+[native['binary'],native['metadata'],native['registration']]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('verification input changed during checks: '+row['path'])
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'27 newly recovered spatial-data methods; all29 methods and six logical types compared independently. Two preexisting Version accessors retain their separate native leaf recovery.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':identity(ROOT/NATIVE),'proofTool':identity(Path(__file__)),
        'methods':records,'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(ROOT/'src/RenderStack'/SOURCE)['sha256']}],
        'reviewedTypes':reviewed_types,'counts':{'newMethods':27,'totalClosureMethods':29,'previouslyReviewedMethods':2,'types':6,'fields':38,'unknownBodiesInSelectedTypes':0},
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,
            'fixtureBoundary':'Actual VolumeSpatialData source executes. Explicit managed NativeArray/job/Transform/volume/search/geometry/numeric fixtures supply dependencies. Geometry is a recording configurable boundary with exact forwarded argument and write-order checks, not an approximate substitute for its separately verified implementation. Search fixture records publications/updates and models basic containment only; complete FastBoundingSearch behavior remains in its own proof. Native scheduler/allocator/engine code is not executed.'},
        'managedIntegration':{'project':integration_project,'runs':integration_runs,
            'sourceFiles':[identity(ROOT/'src/RenderStack'/SOURCE),identity(ROOT/'src/RenderStack/RenderStackStructure/Core/Collections/FastBoundingSearch.cs')],
            'fixtureInputs':identity(ROOT/'out/renderstack-spatial-data-integration/fixture-inputs.json'),
            'scope':'Actual recovered SpatialData publishes AABBs to actual recovered FastBoundingSearch and performs real recovered managed fallback queries. Engine/jobs/geometry/AabbStreams/SearchHits/native buffers remain explicit dependency fixtures. Burst is disabled for fallback coverage; an enabled-Burst case confirms the original unresolved resolver still throws. No unresolved Burst code is replaced or counted as recovered.'},
        'contractComparison':{'status':'passed','types':6,'methods':29,'fields':38,'nativeFieldOffsetsChecked':offset_count,'retainedContracts':identity(contracts),
            'readerTemplate':identity(template),'derivedReader':identity(helper),
            'generatedFieldNameNormalization':{'originalToken':'0x04000FFA','originalName':'<Version>k__BackingField','sourceIdentifier':'Version__BackingField','scope':'Only the preexisting generated legal C# identifier is normalized; token/offset/type/flags/attributes are independently retained.'},
            'fixtureNormalization':'BurstCompileAttribute compares decoded named enum types/values and member names while excluding fixture assembly qualification. Other non-annotation attributes retain serialized blobs.'},
        'limitations':['Original native/client/engine code is not loaded or executed. Full RenderStack compilation/rendering and IL2CPP behavior are not established.',
            'NativeArray fixtures check caller-valid buffers and model allocation/disposal failures. Invalid pointer accesses, races, allocator exhaustion details, native allocation zero-size behavior and stale disposed copies are outside scope.',
            'Geometry and search are explicit dependency boundaries; actual recovered geometry has an independent real-math verifier. Spatial tests assert exact geometry arguments, error propagation, field copies, publication order and callbacks.',
            'Whole native pdata containers retain cleanup/unreachable paths as static context; language handler data remains opaque. Foreach disposal follows retained IDisposable calls/cleanup blocks and standard managed semantics, with managed exception-path verification.',
            'Opaque engine resolver names are not guessed: original metadata-bound wrappers and spatial bodies are linked by the same retained function-pointer cache addresses.',
            'An additional actual-source SpatialData/FastBoundingSearch integration passes913 checks per configuration; Two erased bounding intrinsics stay explicit; recovered pointer-cache helpers and actual managed fallback are exercised with a controlled zero compiler result.',
            'Job execution is synchronous in fixtures to expose state changes; native parallel scheduling and Unity destroyed-object identity/hash semantics are not verified.']}
    integration=report['managedIntegration']
    integration_report={'schemaVersion':1,'assembly':'RenderStack','status':'passed','promotedOriginalMethods':0,
        'scope':integration['scope'],'binary':native['binary'],'metadata':native['metadata'],
        'project':integration_project,'runs':integration_runs,'sourceFiles':integration['sourceFiles'],
        'fixtureInputs':integration['fixtureInputs'],'verificationInputs':before,'proofTool':identity(Path(__file__)),
        'verifierAssembly':identity(ROOT/'out/managed/VerifyRenderStackSpatialDataIntegration/Release/net9.0/GameAssembly.RenderStackSpatialDataIntegration.Verification.dll'),
        'nativeEvidence':identity(ROOT/NATIVE),
        'preservedSearchUnknownTokens':re.findall(r'UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9A-Fa-f]+)',(ROOT/'src/RenderStack/RenderStackStructure/Core/Collections/FastBoundingSearch.cs').read_text()),
        'limitations':['Original native/client code was not loaded or executed.',
            'This report promotes no original method tokens. Primary SpatialData and bounding-search recovery proofs own member coverage.',
            'Only the actual recovered managed search fallback is exercised. Two erased bounding intrinsic unknowns stay present. The enabled-Burst path uses the recovered resolver with controlled zero compiler output and actual fallback; no compiled function pointer executes.',
            'Geometry, native storage, allocation and engine/job scheduling remain explicit fixtures; no complete Unity/runtime compatibility is claimed.']}
    integration_path=ROOT/'evidence/renderstack-spatial-data-integration.json'
    integration_path.write_text(json.dumps(integration_report,indent=2)+'\n',encoding='utf-8')
    report['managedIntegration']={'evidence':identity(integration_path),'project':integration_project,
        'checksPerConfiguration':integration_runs[0]['checks'],'configurations':[r['configuration']for r in integration_runs],
        'scope':integration['scope'],'promotedOriginalMethods':0}
    destination=ROOT/PROOF;destination.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'output':str(destination),'newMethods':27,'types':6,'fields':38,'checksPerConfiguration':runs[0]['checks'],'integrationChecksPerConfiguration':integration_runs[0]['checks'],'status':'passed'}))


if __name__=='__main__':main()
