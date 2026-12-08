"""Independently regenerate static search-storage bindings and verify actual source.

The selected storage and recovered FastBoundingSearch compile together with
explicit external memory/Unity/Burst/job fixtures. No original native execution.
"""
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_search_storage import collect
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
SOURCES = ['RenderStackStructure/Core/Collections/AabbStreams.cs', 'RenderStackStructure/Core/Collections/SearchHits.cs']
PROJECT = 'tools/verify-renderstack-search-storage/VerifyRenderStackSearchStorage.csproj'
NATIVE = 'evidence/renderstack-search-storage-native.json'
PROOF = 'evidence/renderstack-search-storage-recovery.json'

EXPECTED_BODIES = {'0x060019E2': '_allocator = allocator;\n        _streamCount = unchecked(BoundsStreamCount + extraStreams);\n        Stride__BackingField = unchecked(capacity + 15) & ~15;\n        unsafe\n        {\n            _data = (float*)UnsafeUtility.Malloc(unchecked((long)_streamCount * Stride__BackingField * sizeof(float)), Alignment, allocator);\n        }', '0x060019E3': 'return Stride__BackingField;', '0x060019E4': 'return _data + (long)Stride * index;', '0x060019E5': 'unsafe\n        {\n            Stream(MinX)[index] = min.x;\n            Stream(MinY)[index] = min.y;\n            Stream(MinZ)[index] = min.z;\n            Stream(MaxX)[index] = max.x;\n            Stream(MaxY)[index] = max.y;\n            Stream(MaxZ)[index] = max.z;\n        }', '0x060019E6': 'unsafe\n        {\n            for (int stream = 0; stream < _streamCount; stream++)\n            {\n                float* data = Stream(stream);\n                data[dst] = data[src];\n            }\n        }', '0x060019E7': 'for (int stream = MinX; stream <= MinZ; stream++)\n        {\n            Fill(stream, start, end, min);\n        }\n        for (int stream = MaxX; stream <= MaxZ; stream++)\n        {\n            Fill(stream, start, end, max);\n        }', '0x060019E8': 'if (end > start)\n        {\n            unsafe\n            {\n                UnsafeUtility.MemCpyReplicate(Stream(stream) + start, &value, sizeof(float), unchecked(end - start));\n            }\n        }', '0x060019E9': 'unsafe\n        {\n            for (int stream = 0; stream < _streamCount; stream++)\n            {\n                UnsafeUtility.MemCpy(dst.Stream(stream), Stream(stream), (long)count * sizeof(float));\n            }\n        }', '0x060019EA': 'unsafe\n        {\n            if (_data != null)\n            {\n                UnsafeUtility.Free(_data, _allocator);\n                _data = null;\n            }\n        }', '0x06001A8B': 'unsafe\n            {\n                ChunkCounts[chunk] = hits;\n                if (Interlocked.Increment(ref UnsafeUtility.AsRef<int>(FinishedChunks)) == chunkCount)\n                {\n                    int count = ChunkCounts[0];\n                    for (int index = 1; index < chunkCount; index++)\n                    {\n                        int chunkHits = ChunkCounts[index];\n                        if (chunkHits != 0)\n                        {\n                            UnsafeUtility.MemMove(Indices + count, Indices + unchecked(index * ChunkSize), (long)chunkHits * sizeof(int));\n                            count = unchecked(count + chunkHits);\n                        }\n                    }\n                    *Count = count;\n                }\n            }', '0x06001A80': '_chunkSize = chunkSize;\n        _indices = new NativeArray<int>(unchecked(capacity + 8), allocator, NativeArrayOptions.UninitializedMemory);\n        _counters = new NativeArray<int>(2, allocator, NativeArrayOptions.ClearMemory);\n        _chunkCounts = new NativeArray<int>(\n            unchecked(capacity + chunkSize - 1) / chunkSize,\n            allocator,\n            NativeArrayOptions.UninitializedMemory\n        );\n        _lanes = CreateLanes(allocator);', '0x06001A81': 'return _indices;', '0x06001A82': 'return _counters[CountIndex];', '0x06001A83': '_counters[CountIndex] = value;', '0x06001A84': 'return new NativeSlice<int>(_indices, 0, Count);', '0x06001A85': 'unsafe\n        {\n            _counters[FinishedChunksIndex] = 0;\n            int* counters = (int*)_counters.GetUnsafePtr();\n            return new Writer\n            {\n                Indices = (int*)_indices.GetUnsafePtr(),\n                Count = counters + CountIndex,\n                FinishedChunks = counters + FinishedChunksIndex,\n                ChunkCounts = (int*)_chunkCounts.GetUnsafePtr(),\n                Lanes = (ulong*)_lanes.GetUnsafeReadOnlyPtr(),\n                ChunkSize = _chunkSize,\n            };\n        }', '0x06001A86': 'int count = Count;\n        unsafe\n        {\n            UnsafeUtility.MemCpy(dst._indices.GetUnsafePtr(), _indices.GetUnsafeReadOnlyPtr(), (long)count * sizeof(int));\n        }\n        dst.Count = count;', '0x06001A87': 'if (_indices.IsCreated)\n        {\n            _indices.Dispose();\n        }\n        if (_counters.IsCreated)\n        {\n            _counters.Dispose();\n        }\n        if (_chunkCounts.IsCreated)\n        {\n            _chunkCounts.Dispose();\n        }\n        if (_lanes.IsCreated)\n        {\n            _lanes.Dispose();\n        }', '0x06001A89': 'indices[count] = offset;\n        count = unchecked(count + (mask & 1));\n        indices[count] = unchecked(offset + 1);\n        count = unchecked(count + ((mask >> 1) & 1));\n        indices[count] = unchecked(offset + 2);\n        count = unchecked(count + ((mask >> 2) & 1));\n        indices[count] = unchecked(offset + 3);\n        return unchecked(count + ((mask >> 3) & 1));', '0x06001A8A': 'NativeArray<ulong> lanes = new NativeArray<ulong>(256, allocator, NativeArrayOptions.UninitializedMemory);\n        for (int mask = 0; mask < 256; mask++)\n        {\n            ulong packed = 0;\n            int shift = 0;\n            for (int lane = 0; lane < 8; lane++)\n            {\n                if ((mask & (1 << lane)) != 0)\n                {\n                    packed |= (ulong)lane << shift;\n                    shift += 8;\n                }\n            }\n            lanes[mask] = packed;\n        }\n        return lanes;'}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError('verification failed: ' + str(log))
    return result.stdout


def shape(value):
    if isinstance(value,list):
        return [shape(v) for v in value]
    if isinstance(value,dict):
        return {k:shape(v) for k,v in value.items() if k not in {'token','body'}}
    return value


def compare_contracts(out):
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    helper = out / 'read-selected-contracts.ps1'
    text = template.read_text(encoding='utf-8-sig')
    old = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    new = "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Core.Collections.AabbStreams' -or $_.FullName -eq 'RenderStackStructure.Core.Collections.SearchHits' -or $_.FullName -eq 'RenderStackStructure.Core.Collections.SearchHits/Writer' } | ForEach-Object {"
    if text.count(old)!=1:
        raise ValueError('contract reader selection template changed')
    text = text.replace(old,new)
    helper.write_text(text,encoding='utf-8')
    target = out / 'selected-contracts.json'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),
         '-RecoveredPath',str(ROOT/'out/managed/VerifyRenderStackSearchStorage/Release/net9.0/GameAssembly.RenderStackSearchStorage.Verification.dll'),
         '-OutputPath',str(target)],out/'contract-reader.log')
    original,recovered = json.loads(target.read_text(encoding='utf-8-sig'))
    for side in (original,recovered):
        side['types'].sort(key=lambda t:t['name'])
        for t in side['types']:
            t['methods'].sort(key=lambda m:m['signature'])
    outer = next(t for t in recovered['types'] if t['name'].endswith('.AabbStreams'))
    aliases = [f for f in outer['fields'] if f['name']=='Stride__BackingField']
    if len(aliases)!=1 or aliases[0]['type']!='System.Int32' or not any('CompilerGeneratedAttribute' in a for a in aliases[0]['attributes']):
        raise ValueError('preexisting legal backing field representation changed')
    aliases[0]['name']='<Stride>k__BackingField'
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError('independent logical storage declarations differ: ' + str(target))
    return original['types'], {'status':'passed','types':3,'methods':21,'fields':26,
        'retainedContracts':identity(target),'readerTemplate':identity(template),'derivedReader':identity(helper),
        'scope':'All three storage type declarations: flags, base/interfaces, field/property declarations/constants/attributes, all21 method signatures/access/implementation flags, parameter names/types/flags/defaults/attributes and generic constraints/attributes. Physical compiler tokens and declaration order excluded. Store8 signature is checked while its body remains unknown.',
        'generatedFieldNameNormalization':{'originalToken':'0x04001929','originalName':'<Stride>k__BackingField','sourceIdentifier':'Stride__BackingField','scope':'Only the existing generated legal identifier is normalized; original field flags/type/attributes/token/native offset remain checked.'}}


def main():
    out = ROOT/'out/renderstack-search-storage/final'
    out.mkdir(parents=True,exist_ok=True)
    inputs = [Path(__file__),ROOT/'tools/inspect_renderstack_search_storage.py',ROOT/'tools/recover_renderstack_volumes.py',
        ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'Directory.Build.props',
        ROOT/'src/RenderStack/.type-reference-map.json',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',
        ROOT/'src/RenderStack/RenderStackStructure/Core/Collections/FastBoundingSearch.cs']
    inputs += [ROOT/'tools'/name for name in ['inspect_buffers_recovery.py','inspect_pool_tools_behavior.py',
        'inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']]
    inputs += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        ROOT/'evidence/registration-feasibility.json',GAME/'BepInEx/core/Iced.dll',
        Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')]
    inputs += [ROOT/'src/RenderStack'/name for name in SOURCES]
    inputs += list((ROOT/'tools/verify-renderstack-search-storage').glob('*'))
    inputs = [p for p in inputs if p.is_file()]
    before = [identity(p) for p in inputs]
    native = collect()
    native_snapshot = identity(ROOT/NATIVE)
    current_inputs = native['readerInputs'] + [native['binary'],native['metadata'],native['registration']]
    binary = Path(native['binary']['path']).read_bytes()
    for body in native['nativeBodies'] + native['memoryWrapperBodies']:
        begin = body['fileOffset']
        raw = bytes.fromhex(body['bytesHex'])
        if int(body['endExclusive'],16)-int(body['va'],16)!=len(raw) or binary[begin:begin+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=body['sha256']:
            raise ValueError('retained native file range/hash differs from current binary')
    if len(native['methods'])!=21 or len(native['declarations'])!=3 or len(EXPECTED_BODIES)!=20:
        raise ValueError('selected original storage inventory differs')
    texts = {name:(ROOT/'src/RenderStack'/name).read_text() for name in SOURCES}
    methods = []
    for m in native['methods']:
        if m['originalToken'] not in EXPECTED_BODIES:
            continue
        source = SOURCES[0] if m['declaringType'].endswith('.AabbStreams') else SOURCES[1]
        text = texts[source]
        attribute_end,start,end = member_body(text,m['token'])
        header = text[attribute_end:start]
        if not re.search(r'RVA\s*=\s*"'+re.escape(m['nativeRva'])+'"',header):
            raise ValueError('native/source method address association differs')
        lines = text[start+1:end-1].strip().splitlines()
        comments = ['// Reimplemented token='+m['originalToken']+' nativeRVA='+m['nativeRva']+'.','// Evidence: '+NATIVE+'.']
        if [line.strip() for line in lines[:2]]!=comments:
            raise ValueError('source provenance comments differ')
        code = '\n'.join(lines[2:]).strip()
        if normalized(code)!=normalized(EXPECTED_BODIES[m['originalToken']]):
            raise ValueError('reviewed source body differs: '+m['originalToken'])
        ranges = [{key:b[key] for key in ['va','rva','endExclusive','fileOffset','sha256']} for b in native['nativeBodies'] if m['originalToken'] in b['originalTokens']]
        if not ranges:
            raise ValueError('selected source lacks original native bytes')
        methods.append({'originalToken':m['originalToken'],'dummyToken':m['originalToken'],'methodIndex':m['methodIndex'],
            'typeDefinitionIndex':m['typeDefinitionIndex'],'declaringType':m['declaringType'],'method':m['name'],
            'sourceFile':source,'nativeRva':m['nativeRva'],'nativeRvas':sorted(set(b['rva'] for b in ranges)),
            'nativeBodies':ranges,'body':code,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(code).encode()).hexdigest(),'status':'managed-verified'})
    unknown = re.findall(r'UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9A-Fa-f]+)','\n'.join(texts.values()))
    if unknown!=['0x06001A88']:
        raise ValueError('erased-intrinsic unresolved marker inventory differs')
    search_unknown = re.findall(r'UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9A-Fa-f]+)',
        (ROOT/'src/RenderStack/RenderStackStructure/Core/Collections/FastBoundingSearch.cs').read_text())
    if set(search_unknown)!={'0x06001A1E','0x06001A23','0x06001A2A','0x06001A2B','0x06001A31','0x06001A32'} or len(search_unknown)!=6:
        raise ValueError('actual search integration replaced an unresolved intrinsic/dispatch helper')
    unknown_native = [b for b in native['nativeBodies'] if '0x06001A88' in b['originalTokens']]
    if len(unknown_native)!=1 or [i['text'] for i in unknown_native[0]['instructions']]!=['mov eax,edx','ret']:
        raise ValueError('retained Store8 native erasure observation differs')
    runs = []
    for configuration in ['Release','Debug']:
        log = out/(configuration+'.log')
        output = run(['dotnet','run','--project',PROJECT,'--configuration',configuration],log)
        match = re.search(r'^RENDERSTACK_SEARCH_STORAGE_MANAGED_OK checks=(\d+) integrationChecks=(\d+)$',output,re.M)
        if not match:
            raise ValueError('actual source verification marker absent')
        runs.append({'configuration':configuration,'status':'passed','checks':int(match[1]),'actualSearchIntegrationChecks':int(match[2]),'log':identity(log)})
    types,contract = compare_contracts(out)
    if len(types)!=3 or sum(len(t['methods']) for t in types)!=21 or sum(len(t['fields']) for t in types)!=26:
        raise ValueError('independent storage contract counts differ')
    sources = '\n'.join(texts.values())
    offsets = []
    for t in native['declarations']:
        for f in t['fields']:
            if int(f['typeContract']['attrs'],16)&0x10:
                continue
            match = re.search(r'\[Token\(Token\s*=\s*"0x0?'+f"{f['token']:X}"+r'"\)\]\s*\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]',sources)
            if not match or int(match[1],16)!=f['nativeOffset']-16:
                raise ValueError('native/source field offset differs: '+f['name'])
            offsets.append({'originalToken':f"0x{f['token']:08X}",'field':f['name'],'nativeBoxedOffset':f['nativeOffset'],'sourceValueOffset':int(match[1],16)})
    if len(offsets)!=15:
        raise ValueError('native storage offset check count differs')
    contract['nativeFieldOffsetsChecked'] = offsets
    contract['fixtureLayoutBoundary'] = 'Original boxed-value field offsets are adjusted by16 to value-data offsets. Actual compiled selected storage offsets/sizes are checked at runtime against explicit16-byte NativeArray fixtures; this does not prove original Unity ABI compatibility.'
    type_map = {int(t['originalToken'],16):t for t in json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text())['types']}
    reviewed_types = []
    for t in native['declarations']:
        if t['token']==0x020003EE:
            continue
        token = f"0x{t['token']:08X}"
        mapped = type_map[t['token']]
        source = SOURCES[0] if t['token']==0x020003D5 else SOURCES[1]
        if mapped['name']!=t['declaringType'] or mapped['primarySourcePath']!=source:
            raise ValueError('original logical storage type map differs')
        reviewed_types.append({'originalTypeToken':token,'declaringType':t['declaringType'],'typeDefinitionIndex':t['typeDefinitionIndex'],
            'sourceFile':source,'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
    for row in before+current_inputs+[native_snapshot]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:
            raise ValueError('verification input changed during checks: '+row['path'])
    report = {'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified',
        'scope':'20 newly recovered AabbStreams/SearchHits storage methods; complete AabbStreams and SearchHits.Writer logical contracts. Store8 remains explicitly unknown.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_snapshot,'proofTool':identity(Path(__file__)),
        'methods':methods,'sourceFiles':[{'sourceFile':name,'sha256':identity(ROOT/'src/RenderStack'/name)['sha256']}for name in SOURCES],
        'reviewedTypes':reviewed_types,'counts':{'newMethods':20,'typesWithReviewedBodies':3,'completeTypes':2,'allSelectedFields':26,'unknownSelectedBodies':1},
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,
            'fixtureBoundary':'Actual AabbStreams, SearchHits and FastBoundingSearch source execute together. NativeArray/slice/UnsafeUtility allocation and memory operations, numeric vectors, Burst state/declarations and deferred job scheduling are explicit managed fixtures. Native allocations are represented by aligned host buffers with recorded arguments and injectable failures. Store8 and all six original FastBoundingSearch intrinsic/Burst resolver markers remain unresolved; enabled Burst asserts the original resolver failure. Native code is not loaded or executed.'},
        'contractComparison':contract, 'preservedSearchUnknownTokens':search_unknown,
        'nativeBindingDetails':{'contextualGenericCalls':native['contextualGenericCalls'],'memoryCacheBindings':native['memoryCacheBindings'],
            'note':'Fully shared NativeArray Dispose is identified by exact caller MethodInfo metadata-context loads; indirect Free/MemCpy callbacks are bound through the same caches in original metadata-bound engine wrappers. Opaque resolver names are not guessed.'},
        'limitations':['Original game/native/engine code, compiled Burst and native job scheduling are not executed; full RenderStack compilation/rendering is not established.',
            'Store8 native code only returns the incoming count. This erasure cannot establish its original intrinsic expression, so the source remains explicitly unresolved.',
            'Fixtures exercise caller pointer arithmetic and memory ordering only for allocated host buffers. Invalid pointer accesses, stale copied owners, original allocator errors/zero-size behavior and engine safety checks remain outside scope.',
            'NativeArray and NativeSlice fixtures intentionally forward unvalidated lengths/counts to expose the recovered caller contract. They do not establish external library bounds or exception semantics.',
            'Concurrent managed chunk completions exercise the actual Interlocked increment; original Unity/Burst memory ordering, threading and scheduler behavior remain unverified.',
            'The actual recovered managed FastBoundingSearch fallback executes with real recovered storage. Six unresolved intrinsic/dispatch helpers remain unchanged; no Burst replacement is injected or promoted.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'output':str(ROOT/PROOF),'newMethods':len(methods),'completeTypes':len(reviewed_types),'checksPerConfiguration':runs[0]['checks'],'integrationChecksPerConfiguration':runs[0]['actualSearchIntegrationChecks'],'status':'passed'}))


if __name__=='__main__':
    main()
