"""Verify original property-set declarations, native bodies and actual source."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_property_set import collect
from inspect_renderstack_choice_time_recovery import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
NATIVE='evidence/renderstack-property-set-native.json'
PROOF='evidence/renderstack-property-set-recovery.json'
PROJECT='tools/verify-renderstack-property-set/VerifyRenderStackPropertySet.csproj'
SOURCE='RenderStackStructure/Volumes/VolumePropertySet.cs'
EXPECTED={'0x06001002': 'return _data.AsArray();', '0x06001008': 'return _states.Count;', '0x06001009': 'return _activeStates.Count == 0;', '0x0600100C': '_data = new NativeList<PropertyData>(Allocator.Persistent);\n        Ranges = new Range[volumes.Count];\n        for (int i = 0; i < volumes.Count; i++)\n        {\n            int start = _data.Length;\n            if (volumes[i].IsLocal)\n            {\n                Compile(volumes[i], renderStack, _localErrors, prepareParameters: true);\n            }\n            Ranges[i] = new Range(start, _data.Length - start);\n        }\n        _localPropertyCount = _data.Length;\n        foreach (StateEntry entry in _states)\n        {\n            entry.LocalMask = entry.Mask;\n        }', '0x0600100D': '_data.ResizeUninitialized(_localPropertyCount);\n        _properties.RemoveRange(_localPropertyCount, _properties.Count - _localPropertyCount);\n        foreach (StateEntry entry in _states)\n        {\n            entry.Mask = entry.LocalMask;\n        }\n        errors.Clear();\n        foreach (KeyValuePair<Type, Type> error in _localErrors)\n        {\n            errors.Add(error.Key, error.Value);\n        }\n        int globalStart = _data.Length;\n        if (global)\n        {\n            Compile(global, renderStack, errors);\n        }\n        GlobalRange = new Range(globalStart, _data.Length - globalStart);\n        _players.Clear();\n        for (int i = 0; i < players.Count; i++)\n        {\n            RenderStackPlayerVolume player = players[i];\n            int start = _data.Length;\n            Compile(player, renderStack, errors);\n            _players.Add(new PlayerRange(player, new Range(start, _data.Length - start)));\n        }\n        _activeStates.Clear();\n        FieldCount = 0;\n        foreach (StateEntry entry in _states)\n        {\n            entry.State.Enabled = entry.Mask != 0;\n            if (entry.State.Enabled)\n            {\n                _activeStates.Add(entry.State);\n                uint bits = entry.Mask;\n                while (bits != 0)\n                {\n                    FieldCount++;\n                    bits &= bits - 1;\n                }\n            }\n        }', '0x0600100E': 'foreach (StateEntry entry in _states)\n        {\n            entry.State.Bind(renderStack);\n        }', '0x0600100F': 'bool changed = false;\n        foreach (VolumePropertyState state in _activeStates)\n        {\n            changed |= state.BaselineChanged();\n        }\n        return changed;', '0x06001010': 'foreach (VolumePropertyState state in _activeStates)\n        {\n            state.Reset();\n        }\n        for (int i = blends.Length - 1; i >= 0; i--)\n        {\n            VolumeBlendQuery.BlendData blend = blends[i];\n            _states[blend.StateIndex].State.Blend(_properties[blend.PropertyIndex], blend.SetMask, blend.AddMask, blend.Opacity);\n        }\n        Evaluate();', '0x06001011': 'foreach (VolumePropertyState state in _activeStates)\n        {\n            state.Stage();\n        }\n        foreach (VolumePropertyState state in _activeStates)\n        {\n            state.Evaluate();\n        }', '0x06001012': 'foreach (VolumePropertyState state in _activeStates)\n        {\n            state.Apply();\n        }', '0x06001013': 'foreach (StateEntry entry in _states)\n        {\n            entry.State.Dispose();\n        }\n        _states.Clear();\n        _activeStates.Clear();\n        _stateIndices.Clear();\n        _missingDependencies.Clear();\n        _localErrors.Clear();\n        _propertyTypes.Clear();\n        if (_data.IsCreated)\n        {\n            _data.Dispose();\n        }\n        _data = default;\n        _properties.Clear();\n        _players.Clear();\n        Ranges = Array.Empty<Range>();\n        FieldCount = 0;', '0x06001014': '_propertyTypes.Clear();\n        IReadOnlyList<RenderStackVolumeProperty> properties = volume.Properties;\n        for (int i = 0; i < properties.Count; i++)\n        {\n            RenderStackVolumeProperty property = properties[i];\n            Validate(volume, property, i, _propertyTypes);\n            if (prepareParameters)\n            {\n                property.PrepareParameters();\n            }\n            VolumePropertyMask mask = property.Fields;\n            if (mask.Override != 0)\n            {\n                int stateIndex = GetOrCreateState(property, renderStack, errors);\n                if (stateIndex >= 0)\n                {\n                    _data.Add(\n                        new PropertyData\n                        {\n                            StateIndex = stateIndex,\n                            SetMask = mask.Override & ~mask.Add,\n                            AddMask = mask.Add,\n                            DiscreteMask = mask.Discrete,\n                        }\n                    );\n                    _properties.Add(property);\n                    _states[stateIndex].Mask |= mask.Override;\n                }\n            }\n        }', '0x06001015': 'Type type = property.GetType();\n        if (_stateIndices.TryGetValue(type, out int index))\n        {\n            if (index < 0)\n            {\n                errors[type] = _missingDependencies[type];\n            }\n            return index;\n        }\n        index = _states.Count;\n        try\n        {\n            VolumePropertyState state = property.Bind(renderStack);\n            _states.Add(new StateEntry(state));\n        }\n        catch (RenderStackVolumeProperty.MissingDependencyException error)\n        {\n            index = -1;\n            _missingDependencies.Add(type, error.RequiredType);\n            errors[type] = error.RequiredType;\n        }\n        _stateIndices.Add(type, index);\n        return index;', '0x06001016': 'if (property == null)\n        {\n            throw new InvalidOperationException(string.Format("Volume {0} contains a missing property at index {1}", volume.name, index));\n        }\n        Type type = property.GetType();\n        if (!propertyTypes.Add(type))\n        {\n            throw new InvalidOperationException("Volume " + volume.name + " contains more than one " + type.Name);\n        }', '0x06001017': '_states = new List<StateEntry>();\n        _activeStates = new List<VolumePropertyState>();\n        _stateIndices = new Dictionary<Type, int>();\n        _missingDependencies = new Dictionary<Type, Type>();\n        _localErrors = new Dictionary<Type, Type>();\n        _propertyTypes = new HashSet<Type>();\n        _properties = new List<RenderStackVolumeProperty>();\n        _players = new List<PlayerRange>();\n        Ranges = Array.Empty<Range>();'}


def run(command, log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8')
    if result.returncode:raise ValueError('Verification command failed: '+str(log))
    return result.stdout


def shape(value):
    if isinstance(value,list):return [shape(item) for item in value]
    if isinstance(value,dict):return {key:shape(item) for key,item in value.items() if key not in {'token','annotationToken','body'}}
    return value


def main():
    out=ROOT/'out/renderstack-property-set/final';out.mkdir(parents=True,exist_ok=True)
    source=ROOT/'src/RenderStack'/SOURCE
    dependencies=[ROOT/'src/RenderStack/RenderStackStructure'/name for name in ['Volumes/RenderStackVolumeProperty.cs','Volumes/VolumePropertyState.cs','Core/VolumeValue.cs','Volumes/VolumeParameter.cs','Volumes/VolumeLinearParameter.cs','Volumes/VolumeFloat.cs','Volumes/VolumeChoice.cs','Volumes/VolumeTime.cs','Volumes/VolumePropertyMask.cs','Volumes/RenderStackVolumeOperation.cs']]
    inputs=[source,ROOT/PROJECT,ROOT/'tools/verify-renderstack-property-set/Program.cs',ROOT/'tools/verify-renderstack-property-set/Fixtures.cs',ROOT/'Directory.Build.props',Path(__file__)]+dependencies
    snapshots=[identity(path) for path in inputs]
    native=collect()
    if len(native['methods'])!=15:raise ValueError('Original selected method count differs')
    runs=[]
    for configuration in ['Release','Debug']:
        log=out/(configuration+'.log');text=run(['dotnet','run','--project',PROJECT,'--configuration',configuration,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_PROPERTY_SET_OK checks=(\d+)$',text,re.M)
        if not match:raise ValueError('Actual-source verifier marker absent')
        runs.append({'configuration':configuration,'status':'passed','checks':int(match[1]),'log':identity(log)})
    template=ROOT/'tools/read_global_events_contracts.ps1';reader=template.read_text(encoding='utf-8-sig')
    before='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Volumes.VolumePropertySet' -or $_.FullName -like 'RenderStackStructure.Volumes.VolumePropertySet/*' } | ForEach-Object {"
    if reader.count(before)!=1:raise ValueError('Logical contract template changed')
    reader=reader.replace(before,after)
    before="[ordered]@{name=$_.Name;type=$_.FieldType.FullName;flags="
    after="[ordered]@{token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());annotationToken=($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } });name=$_.Name;type=$_.FieldType.FullName;flags="
    if reader.count(before)!=1:raise ValueError('Field contract template changed')
    helper=out/'read-selected-contracts.ps1';helper.write_text(reader.replace(before,after),encoding='utf-8')
    contracts=out/'selected-contracts.json';assembly=ROOT/'out/managed/VerifyRenderStackPropertySet/Release/net9.0/GameAssembly.RenderStackPropertySet.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(contracts)],out/'contract-reader.log')
    original,recovered=json.loads(contracts.read_text(encoding='utf-8-sig'))
    for record in [original,recovered]:record['types'].sort(key=lambda t:t['name'])
    fields={int(f['token'],16):f for t in original['types'] for f in t['fields']}
    repairs=[]
    for t in recovered['types']:
        for field in t['fields']:
            token=int(field['annotationToken'],16)
            if token not in fields:raise ValueError('Recovered field has no original token association')
            original_name=fields[token]['name']
            if field['name']!=original_name:
                if token not in {0x04000FCF,0x04000FD0,0x04000FD1}:raise ValueError('Unexpected field name representation difference')
                repairs.append({'originalFieldToken':f'0x{token:08X}','originalName':original_name,'sourceName':field['name'],'scope':'Private compiler backing field retains original Token attribute; public property/member contracts are unchanged.'})
                field['name']=original_name
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('Complete logical property-set declaration contract differs: '+str(contracts))
    counts={'types':len(original['types']),'fields':sum(len(t['fields']) for t in original['types']),'methods':sum(len(t['methods']) for t in original['types'])}
    if counts!={'types':5,'fields':24,'methods':25}:raise ValueError('Complete logical closure count differs')
    methods=[];text=source.read_text()
    for m in native['methods']:
        token=m['originalToken'];a,start,end=member_body(text,int(token,16));header=text[a:start]
        lines=text[start+1:end-1].strip().splitlines()
        if [line.strip() for line in lines[:2]]!=['// Reimplemented token='+token+' nativeRVA='+m['nativeRva']+'.','// Evidence: '+PROOF+'.']:
            raise ValueError('Original body provenance differs: '+token)
        body='\n'.join(lines[2:]).strip()
        if normalized(body)!=normalized(EXPECTED[token]):raise ValueError('Reviewed property-set body changed: '+token)
        bound=[{k:b[k] for k in ['va','rva','fileOffset','endExclusive','sha256']} for b in native['nativeBodies'] if token in b['originalTokens']]
        if not bound:raise ValueError('Selected original method lacks native body evidence')
        methods.append({'originalToken':token,'dummyToken':token,'methodIndex':m['methodIndex'],'typeDefinitionIndex':m['typeDefinitionIndex'],'declaringType':m['declaringType'],'sourceFile':SOURCE,'method':m['name'],'signature':header.strip(),'nativeRva':m['nativeRva'],'nativeBodies':bound,'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'status':'managed-verified'})
    if 'UNRECOVERED IL2CPP BODY' in text:raise ValueError('Original property-set closure still has unknown source bodies')
    for t in native['declarations']:
        for f in t['fields']:
            offset=f['nativeOffset']-(16 if t['name'] in {'Range','PlayerRange','PropertyData'} else 0)
            pattern=r'\[Token\(Token\s*=\s*"0x0?'+f"{f['token']:X}"+r'"\)\]\s*\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match=re.search(pattern,text)
            if not match or int(match[1],16)!=offset:raise ValueError('Native original field offset differs: '+f['name'])
    logical_types={int(t['token'],16):t for t in original['types']}
    reviewed_types=[{'declaringType':logical_types[t['token']]['name'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'fieldCount':t['field_count'],'methodCount':t['method_count'],'sourceFile':SOURCE,'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False} for t in native['declarations']]
    for record in snapshots:
        if identity(Path(record['path']))['sha256']!=record['sha256']:raise ValueError('Input changed during verification')
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'Fifteen remaining volume-property-set bodies; all five type declarations and all25methods/24fields independently compared. Other methods retain their separate original proofs.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':identity(ROOT/NATIVE),'proofTool':identity(Path(__file__)),
        'methods':methods,'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(source)['sha256']}],'reviewedTypes':reviewed_types,'counts':counts,
        'contractComparison':{'status':'passed',**counts,'nativeFieldOffsetsChecked':24,'retainedContracts':identity(contracts),'readerTemplate':identity(template),'derivedReader':identity(helper),'privateFieldNameRepresentations':repairs},
        'managedVerification':{'project':PROJECT,'runs':runs,'dependencies':'Actual PropertySet, Property, PropertyState, Value and parameter source executes together. Unity native containers, volume models, core engine and Unity math are explicit managed fixtures, not external implementation recovery.'},
        'verificationInputs':snapshots,'actualSourceDependencies':[identity(path) for path in dependencies],
        'reviewDecisions':['Build allocates data before reading volumes, compiles only local volumes in source order, then snapshots local mask unions and data count. Repeated Build is not made transactional or given extra cleanup.',
            'SetVolumes truncates dynamic data/properties, resets masks, clears and copies errors, compiles a truthy Unity global and all players, then updates active states/field popcount. Each failure retains earlier writes.',
            'Compile validates every property including nonoverrides; selected fields append data before managed properties and union state mask afterward. Parameter preparation is forced only for local Build.',
            'GetOrCreateState caches exact runtime types. Only MissingDependencyException is caught by the original FH4 managed type filter. Missing-dependency insertion precedes caller errors and state-index insertion; unrelated failures propagate.',
            'Blend resets active states, traverses supplied records backwards, evaluates all staging passes before any resolution passes, and retains callback/enumerator failures.',
            'Dispose releases every cached state before clearing sets/containers. It preserves local-property count and global range; failed callbacks skip subsequent cleanup.'],
        'limitations':['Original native/client code is inspected statically, never loaded or executed.',
            'Focused checks run actual selected recovered source using explicit dependency fixtures; full RenderStack/Unity compilation, native container safety/allocation/reallocation and rendering are not established.',
            'NativeList/NativeArray fixtures model shared views and mutations for valid test inputs; they do not establish exact original allocator, invalid-pointer or post-reallocation behavior.',
            'Complete-type coverage depends on the existing leaf/state proofs as well as these15methods; no whole-assembly completion is claimed.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'output':PROOF,'methods':len(methods),'completeTypes':5,'checksPerConfiguration':runs[0]['checks'],'status':'passed'}))


if __name__=='__main__':main()
