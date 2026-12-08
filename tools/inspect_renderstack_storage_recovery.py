"""Verify original Storage<T>/ReadOnly bodies, declarations and actual source."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import textwrap
from inspect_buffers_recovery import identity
from inspect_renderstack_storage import collect
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
NATIVE='evidence/renderstack-storage-native.json'
PROOF='evidence/renderstack-storage-recovery.json'
PROJECT='tools/verify-renderstack-storage/VerifyRenderStackStorage.csproj'
SOURCE='RenderStackStructure/Core/Collections/Storage.cs'
EXPECTED={'0x06001A8C': 'Action<T> current = m__onAdd;\n'
               'Action<T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<T> updated = (Action<T>)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onAdd, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A8D': 'Action<T> current = m__onAdd;\n'
               'Action<T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<T> updated = (Action<T>)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onAdd, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A8E': 'Action<int, T> current = m__onRemove;\n'
               'Action<int, T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<int, T> updated = (Action<int, T>)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onRemove, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A8F': 'Action<int, T> current = m__onRemove;\n'
               'Action<int, T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<int, T> updated = (Action<int, T>)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onRemove, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A90': 'Action<int, T> current = m__onChanged;\n'
               'Action<int, T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<int, T> updated = (Action<int, T>)Delegate.Combine(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A91': 'Action<int, T> current = m__onChanged;\n'
               'Action<int, T> previous;\n'
               'do\n'
               '{\n'
               '    previous = current;\n'
               '    Action<int, T> updated = (Action<int, T>)Delegate.Remove(previous, value);\n'
               '    current = Interlocked.CompareExchange(ref m__onChanged, updated, previous);\n'
               '}\n'
               'while (!ReferenceEquals(current, previous));',
 '0x06001A92': 'return _items.Count;',
 '0x06001A93': 'if (_indices.ContainsKey(item))\n'
               '{\n'
               '    return false;\n'
               '}\n'
               'int index = _items.Count;\n'
               '_items.Add(item);\n'
               '_indices.Add(item, index);\n'
               'm__onAdd?.Invoke(item);\n'
               'return true;',
 '0x06001A94': 'if (!_indices.TryGetValue(item, out int index))\n'
               '{\n'
               '    return false;\n'
               '}\n'
               'int last = _items.Count - 1;\n'
               'if (last < 0)\n'
               '{\n'
               '    return false;\n'
               '}\n'
               'if (index != last)\n'
               '{\n'
               '    T moved = _items[last];\n'
               '    _items[index] = moved;\n'
               '    _indices[moved] = index;\n'
               '}\n'
               '_items.RemoveAt(last);\n'
               '_indices.Remove(item);\n'
               'm__onRemove?.Invoke(index, item);\n'
               'return true;',
 '0x06001A95': 'int count = _items.Count;\n'
               'for (int index = count - 1; index >= 0; index--)\n'
               '{\n'
               '    if (match(_items[index]))\n'
               '    {\n'
               '        Remove(_items[index]);\n'
               '    }\n'
               '}\n'
               'return count - _items.Count;',
 '0x06001A96': 'if (!_indices.TryGetValue(item, out int index))\n'
               '{\n'
               '    return false;\n'
               '}\n'
               'm__onChanged?.Invoke(index, item);\n'
               'return true;',
 '0x06001A97': '_items.Clear();\n_indices.Clear();\nm__onChanged = null;\nm__onAdd = null;\nm__onRemove = null;',
 '0x06001A98': 'return _indices.TryGetValue(item, out index);',
 '0x06001A99': 'return new ReadOnly(this);',
 '0x06001A9A': '_items = new List<T>();\n_indices = new Dictionary<T, int>();',
 '0x06001A9B': '_storage = storage;',
 '0x06001A9C': '_storage._onAdd += value;',
 '0x06001A9D': '_storage._onAdd -= value;',
 '0x06001A9E': '_storage._onRemove += value;',
 '0x06001A9F': '_storage._onRemove -= value;',
 '0x06001AA0': '_storage._onChanged += value;',
 '0x06001AA1': '_storage._onChanged -= value;',
 '0x06001AA2': 'return _storage._indices;',
 '0x06001AA3': 'return _storage._items;',
 '0x06001AA4': 'return _storage.Count;',
 '0x06001AA5': 'return _storage.TryGetIndex(item, out index);'}


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8')
    if result.returncode:raise ValueError('Verification command failed: '+str(log))
    return result.stdout


RENAMES={'m__onAdd':'_onAdd','m__onRemove':'_onRemove','m__onChanged':'_onChanged'}


def shape(value):
    if isinstance(value,str):
        for before,after in RENAMES.items():value=value.replace(before,after)
        return value
    if isinstance(value,list):return [shape(v) for v in value]
    if isinstance(value,dict):return {k:shape(v) for k,v in value.items() if k not in {'body','token','annotationToken'}}
    return value


def main():
    out=ROOT/'out/renderstack-storage/final';out.mkdir(parents=True,exist_ok=True)
    source=ROOT/'src/RenderStack'/SOURCE;template=ROOT/'tools/read_global_events_contracts.ps1'
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp')
    inputs=[source,ROOT/PROJECT,ROOT/'tools/verify-renderstack-storage/Program.cs',ROOT/'Directory.Build.props',Path(__file__),template,ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'out/animation-reference-inputs/Il2CppDummyDll.dll',ROOT/'out/animation-reference-inputs/reference-provenance.json',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'IL2CPP Dump/DummyDll/Il2CppDummyDll.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',ROOT/'evidence/registration-feasibility.json']
    inputs += [ROOT/'tools'/name for name in ['inspect_renderstack_storage.py','inspect_renderstack_leaf_accessors.py','inspect_simple_methods.py','inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','recover_renderstack_volumes.py']]
    inputs += [header/name for name in ['il2cpp-blob.h','vm/GlobalMetadata.cpp','il2cpp-class-internals.h','il2cpp-metadata.h']]
    inputs += [ROOT/'src/RenderStack/.type-reference-map.json']
    inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll') for name in ['UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs'/(name+'.dll') for name in ['UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    snapshots=[identity(p) for p in inputs]
    native=collect();assert native['summary']['methods']==26
    native_snapshot=identity(ROOT/NATIVE)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');text=run(['dotnet','run','--project',PROJECT,'-c',config,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_STORAGE_OK checks=(\d+)$',text,re.M)
        if not match:raise ValueError('Actual source verifier marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    reader=template.read_text(encoding='utf-8-sig')
    before='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Core.Collections.Storage`1' -or $_.FullName.StartsWith('RenderStackStructure.Core.Collections.Storage`1/') } | ForEach-Object {"
    if reader.count(before)!=1:raise ValueError('Contract reader template changed')
    reader=reader.replace(before,after)
    before="signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    after="signature=$_.FullName;annotationToken=($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } });token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    if reader.count(before)!=1:raise ValueError('Method annotation reader template changed')
    helper=out/'read-selected-contracts.ps1';helper.write_text(reader.replace(before,after),encoding='utf-8')
    contracts=out/'selected-contracts.json';assembly=ROOT/'out/managed/VerifyRenderStackStorage/Release/net9.0/GameAssembly.RenderStackStorage.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(contracts)],out/'contract-reader.log')
    original,recovered=json.loads(contracts.read_text(encoding='utf-8-sig'))
    for record in [original,recovered]:
        record['types'].sort(key=lambda t:t['name'])
        for t in record['types']:t['methods'].sort(key=lambda m:m['signature'])
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('Independent complete Storage declaration differs: '+str(contracts))
    counts={'types':len(original['types']),'methods':sum(len(t['methods']) for t in original['types']),'fields':sum(len(t['fields']) for t in original['types'])}
    if counts!={'types':2,'methods':26,'fields':6}:raise ValueError('Complete storage declaration counts differ')
    original_methods={int(m['annotationToken'],16):(m,t['name']) for t in original['types'] for m in t['methods']}
    native_tokens={m['token'] for t in native['declarations'] for m in t['methods']}
    if set(original_methods)!=native_tokens:raise ValueError('Original DummyDll annotations/native method identities differ')
    text=source.read_text(encoding='utf-8-sig')
    methods=[]
    for owner in native['declarations']:
        for m in owner['methods']:
            token=m['tokenHex'];a,start,end=member_body(text,m['token']);lines=textwrap.dedent(text[start+1:end-1]).strip().splitlines()
            if lines[:2]!=['// Reimplemented token='+token+'; native variants in '+NATIVE+'.','// Evidence: '+PROOF+'.']:raise ValueError('Original method source provenance differs: '+token)
            body='\n'.join(lines[2:]).strip()
            if normalized(body)!=normalized(EXPECTED[token]):raise ValueError('Reviewed storage body differs: '+token)
            bound=[b for b in native['nativeBodies'] if m['methodIndex'] in b['methodIndices']]
            if not bound:raise ValueError('Original storage method has no native body')
            methods.append({'originalToken':token,'dummyToken':original_methods[m['token']][0]['token'],'methodIndex':m['methodIndex'],'typeDefinitionIndex':owner['typeDefinitionIndex'],'declaringType':original_methods[m['token']][1],'sourceFile':SOURCE,'method':m['name'],'nativeBodies':bound,'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'status':'managed-verified'})
    field_names=source_fields(text);field_bindings=[]
    for owner in native['declarations']:
        for field in owner['fields']:
            token=f"0x{field['token']:08X}"
            expected=next((name for name,original_name in RENAMES.items() if original_name==field['name']),field['name'])
            if field_names.get(token)!=expected:raise ValueError('Original storage field token/identifier differs: '+token)
            field_bindings.append({'originalFieldToken':token,'originalName':field['name'],'sourceIdentifier':expected,'typeContract':field['typeContract']})
    if len(field_bindings)!=6:raise ValueError('Original field identity inventory differs')
    if 'UNRECOVERED IL2CPP BODY' in text:raise ValueError('Selected storage closure still has unknown bodies')
    type_map={int(t['originalToken'],16):t for t in json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text())['types']}
    reviewed_types=[]
    for t in native['declarations']:
        mapped=type_map[t['token']]
        if mapped['primarySourcePath']!=SOURCE:raise ValueError('Original storage type source association differs')
        reviewed_types.append({'declaringType':mapped['name'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'fieldCount':t['field_count'],'methodCount':t['method_count'],'sourceFile':SOURCE,'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
    for row in snapshots+native['readerInputs']+[native_snapshot]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Verification input changed: '+row['path'])
    retained=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text())
    binary_data=(GAME/'GameAssembly.dll').read_bytes()
    for body in retained+native['dependencyNativeBodies']:
        offset=body['fileOffset'];end=int(body['endExclusive'],16)-int(body['va'],16)
        if hashlib.sha256(binary_data[offset:offset+end]).hexdigest()!=body['sha256'] or binary_data[offset:offset+end].hex()!=body['bytesHex']:raise ValueError('Retained original native bytes changed')
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'All26 original Storage<T>/ReadOnly definitions, counted once despite shared generic native registrations. No external implementation or whole RenderStack completion claim.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_snapshot,'proofTool':identity(Path(__file__)),
        'methods':methods,'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(source)['sha256']}],'reviewedTypes':reviewed_types,'counts':counts,
        'contractComparison':{'status':'passed',**counts,'retainedContracts':identity(contracts),'readerTemplate':identity(template),'derivedReader':identity(helper),'fieldTokenBindings':field_bindings,'privateEventBackingFieldAliases':RENAMES,'dummyTokenBinding':'Physical DummyDll method tokens are paired with its original TokenAttribute values and native definitions; mutable coverage output is not a proof input.','normalization':'Only physical compiler tokens/method declaration order and the three explicit event backing-field aliases are normalized. Flags, attributes, generic constraints, parameters, types, properties, events and field order are strict.'},
        'managedVerification':{'project':PROJECT,'runs':runs,'scope':'Actual recovered generic source executes with the installed managed BCL and original annotation reference. There are no engine, storage or behavioral substitute fixtures.'},
        'verificationInputs':snapshots,'nativeReaderInputsRechecked':native['readerInputs'],'retainedNativeBytesRechecked':len(retained)+len(native['dependencyNativeBodies']),
        'reviewDecisions':['Add uses default dictionary equality to reject duplicates before appending, then adds the mapping and notifies. A hash/comparer failure during the second operation retains the appended list entry.',
            'Remove swaps the last item into the removed index, updates that mapping, removes the last list entry, deletes the requested mapping and notifies with the requested item. It does not notify Changed for the moved item; callback/comparer failures retain preceding writes.',
            'RemoveAll captures the initial count, iterates backwards, reads the list item again after a true predicate and returns initial minus final count. Reentrant growth can produce a negative result; no eager null-predicate check is added.',
            'Changed reports exact caller item and stored index. Clear clears list then dictionary and removes Changed/Add/Remove listeners without callbacks.',
            'ReadOnly is a live view over the original mutable collections and forwards subscriptions/lookups to its owner. Default views fail on owner dereference, including null event-handler operations.',
            'Private atomic event accessors compare delegate references and retain duplicate/multicast removal behavior. The public readonly view wrappers inline those accessors in the original native body.',
            'Generic FieldOffset annotations in the extracted declarations remain representation facts, not concrete instantiated-layout claims. Native body field displacements and generic-context slots are retained separately.'],
        'limitations':['Original game/native code was inspected as bytes and never loaded or executed.',
            'Managed tests execute the caller source against the installed BCL. Full equivalence of original collection implementations, comparer reentrancy internals, external enumerator version behavior, allocation exhaustion and AOT/GC synchronization are not claimed.',
            'Targeted comparer/predicate/callback failures and managed subscription races are checked, but arbitrary concurrent mutation of the list/dictionary is not made safe or transactional.',
            'Read-only interface views retain their original concrete collection identity; casting them permits callers to corrupt invariants, and the reconstruction intentionally does not repair such corruption.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'status':'passed','methods':len(methods),'completeTypes':2,'checksPerConfiguration':runs[0]['checks']}))


if __name__=='__main__':main()
