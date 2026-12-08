"""Rebind native generic graphs and verify actual GraphicsList/NativeArrayUtils source.

Every permanent input is hashed before native collection and after all managed
and declaration checks. Original native/GPU code is never loaded or executed.
"""
import hashlib
import json
from pathlib import Path
import re
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_graphics_list import collect
from recover_renderstack_volumes import member_body, normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCES=['RenderStackStructure/Core/Collections/GraphicsList.cs','RenderStackStructure/Core/Collections/NativeArrayUtils.cs']
PROJECT='tools/verify-renderstack-graphics-list/VerifyRenderStackGraphicsList.csproj'
NATIVE='evidence/renderstack-graphics-list-native.json'
PROOF='evidence/renderstack-graphics-list-recovery.json'
EXPECTED={100670048: 'if (initialCapacity < 0)\n        {\n            throw new ArgumentOutOfRangeException("initialCapacity");\n        }\n        _target = target;\n        _capacityStep = 0;\n        int capacity = unchecked(initialCapacity - 1);\n        capacity |= capacity >> 16;\n        capacity |= capacity >> 8;\n        capacity |= capacity >> 4;\n        capacity |= capacity >> 2;\n        capacity |= capacity >> 1;\n        _data = new T[unchecked(capacity + 1)];\n        _gpuCapacity = 0;', 100670049: 'if (initialCapacity < 0)\n        {\n            throw new ArgumentOutOfRangeException("initialCapacity");\n        }\n        if (capacityStep < 0)\n        {\n            throw new ArgumentOutOfRangeException("capacityStep");\n        }\n        _target = target;\n        _capacityStep = capacityStep;\n        if (capacityStep > 0)\n        {\n            _data = new T[RoundCapacity(initialCapacity)];\n        }\n        else\n        {\n            int capacity = unchecked(initialCapacity - 1);\n            capacity |= capacity >> 16;\n            capacity |= capacity >> 8;\n            capacity |= capacity >> 4;\n            capacity |= capacity >> 2;\n            capacity |= capacity >> 1;\n            _data = new T[unchecked(capacity + 1)];\n        }\n        _gpuCapacity = 0;', 100670050: 'return _count;', 100670051: 'return _data.Length;', 100670052: 'return _gpuCapacity;', 100670053: 'return _buffer;', 100670054: 'return _target;', 100670055: 'return _data[index];', 100670056: 'MarkChanged(index);\n            _data[index] = value;', 100670057: 'MarkChanged(index);\n        return ref _data[index];', 100670058: 'MarkChanged(start);\n        MarkChanged(unchecked(start + count - 1));\n        return _data.AsSpan(start, count);', 100670059: 'MarkChanged(0);\n        MarkChanged(unchecked(_count - 1));\n        return _data.AsSpan();', 100670060: 'return _data.AsSpan();', 100670061: 'return _data.AsSpan(start, count);', 100670062: 'EnsureCapacity(unchecked(_count + 1));\n        _data[_count] = item;\n        MarkChanged(_count);\n        _count = unchecked(_count + 1);\n        return true;', 100670063: 'if (index >= _count)\n        {\n            return false;\n        }\n        if (index != unchecked(_count - 1))\n        {\n            _data[index] = _data[unchecked(_count - 1)];\n            MarkChanged(index);\n        }\n        _count = unchecked(_count - 1);\n        return true;', 100670064: 'ResetChangeTracking();\n        _count = 0;', 100670065: 'return UpdateIfNeeded(out _);', 100670066: 'gpuBufferHasChanged = false;\n        if (_count != 0)\n        {\n            if (_buffer == null || _gpuCapacity < _data.Length)\n            {\n                _buffer?.Dispose();\n                _gpuCapacity = _data.Length;\n                _buffer = new GraphicsBuffer(_target, _gpuCapacity, _stride);\n                _changedStart = 0;\n                _changedEnd = unchecked(_count - 1);\n                gpuBufferHasChanged = true;\n            }\n            if (IsChanged(out int start, out int count))\n            {\n                _buffer.SetData(_data, start, start, count);\n                ResetChangeTracking();\n                return true;\n            }\n        }\n        ResetChangeTracking();\n        return false;', 100670067: 'start = -1;\n        count = 0;\n        if (_changedStart >= 0)\n        {\n            start = _changedStart;\n            if (start < _count)\n            {\n                int end = _changedEnd < _count ? _changedEnd : unchecked(_count - 1);\n                count = unchecked(end - start + 1);\n                return count > 0;\n            }\n        }\n        return false;', 100670068: 'if (_disposed)\n        {\n            return;\n        }\n        _disposed = true;\n        _buffer?.Dispose();\n        _buffer = null;\n        _data = Array.Empty<T>();\n        _gpuCapacity = 0;\n        _count = 0;\n        ResetChangeTracking();', 100670069: 'if (_data.Length >= required)\n        {\n            return;\n        }\n        int capacity = _capacityStep > 0 ? RoundCapacity(required) : _data.Length;\n        while (capacity < required)\n        {\n            capacity = unchecked(capacity * 2);\n        }\n        Array.Resize(ref _data, capacity);', 100670070: 'int previous = unchecked(required - 1);\n        int capacity = unchecked(previous - previous % _capacityStep + _capacityStep);\n        return _capacityStep > capacity ? _capacityStep : capacity;', 100670071: 'if (_changedStart == -1)\n        {\n            _changedStart = index;\n        }\n        if (index < _changedStart)\n        {\n            _changedStart = index;\n        }\n        if (index > _changedEnd)\n        {\n            _changedEnd = index;\n        }', 100670072: '_changedStart = -1;\n        _changedEnd = -1;', 100670073: 'if (_disposed)\n        {\n            throw new ObjectDisposedException("GraphicsList");\n        }', 100670074: 'if (index >= count)\n        {\n            throw new ArgumentOutOfRangeException(paramName);\n        }', 100670076: 'int capacity = current > minCapacity ? current : minCapacity;\n        while (capacity < required)\n        {\n            capacity = unchecked(capacity * 2);\n        }\n        return capacity;', 100670077: 'if (array.IsCreated && array.Length >= required)\n        {\n            return;\n        }\n        Resize(ref array, required, array.IsCreated ? array.Length : 0, allocator, options);', 100670078: 'NativeArray<T> replacement = new NativeArray<T>(capacity, allocator, options);\n        if (array.IsCreated)\n        {\n            if (copyCount > 0)\n            {\n                int count = Math.Min(Math.Min(copyCount, array.Length), replacement.Length);\n                NativeArray<T>.Copy(array, replacement, count);\n            }\n            array.Dispose();\n        }\n        array = replacement;', 100670079: 'if (array.IsCreated)\n        {\n            array.Dispose();\n        }\n        array = default;'}


def run(command,log):
    process=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(process.stdout+process.stderr,encoding='utf-8')
    if process.returncode:raise ValueError('verification command failed: '+str(log))
    return process.stdout


def shape(value):
    if isinstance(value,list):return [shape(x) for x in value]
    if isinstance(value,dict):return {k:shape(v) for k,v in value.items() if k not in {'body','token'}}
    return value


def contracts(out,native):
    template=ROOT/'tools/read_global_events_contracts.ps1'
    script=template.read_text(encoding='utf-8-sig')
    old='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    new="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Core.Collections.GraphicsList`1' -or $_.FullName -eq 'RenderStackStructure.Core.Collections.NativeArrayUtils' } | ForEach-Object {"
    if script.count(old)!=1:raise ValueError('contract reader selection template changed')
    helper=out/'read-selected-contracts.ps1';helper.write_text(script.replace(old,new),encoding='utf-8')
    target=out/'selected-contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackGraphicsList/Release/net9.0/GameAssembly.RenderStackGraphicsList.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(target)],out/'contract-reader.log')
    original,recovered=json.loads(target.read_text(encoding='utf-8-sig'))
    for side in (original,recovered):
        side['types'].sort(key=lambda t:t['name'])
        for t in side['types']:t['methods'].sort(key=lambda m:m['signature'])
    repairs=[]
    defaults={(row['originalMethodToken'],row['parameter']):row for row in native['parameterDefaults']}
    expected_defaults={('0x06001A60','initialCapacity'):128,('0x06001A60','target'):16,('0x06001A7C','minCapacity'):16,
        ('0x06001A7D','options'):0,('0x06001A7E','options'):0}
    if {key:row['value']for key,row in defaults.items()}!=expected_defaults:raise ValueError('original metadata parameter defaults differ')
    missing_constants={('0x06001A60','target'),('0x06001A7D','options'),('0x06001A7E','options')}
    for a,b in zip(original['types'],recovered['types']):
        bm={m['signature']:m for m in b['methods']}
        for method in a['methods']:
            token=f"0x{int(method['token'],16):08X}"
            for parameter in method['parameters']:
                key=(token,parameter['name'])
                if key not in defaults:continue
                row=defaults[key];other=next(p for p in bm[method['signature']]['parameters'] if p['name']==parameter['name'])
                if parameter['flags']!=0x1010 or other['flags']!=0x1010 or not other['hasConstant'] or other['constant']!=row['value']:
                    raise ValueError('compiled source default differs from original metadata')
                if key in missing_constants:
                    if parameter['hasConstant']:raise ValueError('expected DummyDll missing Constant representation changed')
                    repairs.append({'methodToken':token,'methodSignature':method['signature'],'parameter':parameter['name'],
                        'dummyConstantPresent':False,'originalMetadataDefault':row,'sourceConstant':other['constant'],
                        'scope':'Repair only this exact missing DummyDll Constant using the independently decoded original metadata parameterDefaultValues row; Optional|HasDefault flags remain unchanged.'})
                    parameter['hasConstant']=True;parameter['constant']=row['value']
                elif not parameter['hasConstant'] or parameter['constant']!=row['value']:
                    raise ValueError('existing DummyDll constant differs from original metadata')
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('strict original/source logical declarations differ: '+str(target))
    if len(repairs)!=3:raise ValueError('exact missing DummyDll parameter Constant inventory differs')
    return original,recovered,{'status':'passed','types':2,'methods':32,'fields':11,'retainedContracts':identity(target),
        'readerTemplate':identity(template),'derivedReader':identity(helper),'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),
        'verifierAssembly':identity(assembly),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        'scope':'Complete types: exact type/member flags, base/interfaces, generic declarations/constraints, field/property constants/types/attributes, method signatures/implementation flags/parameter names/types/flags/defaults/attributes. Only physical compiler tokens/body IL and declaration order excluded.',
        'dummyMissingParameterConstants':repairs,
        'normalization':'Only the three listed missing DummyDll Constant rows are supplied from exact original metadata default rows. All original Optional|HasDefault flags remain exact. No field/signature/typeflag/attribute normalization.',
        'staticInitialization':'Original native metadata and independently compared Cecil type flags retain BeforeFieldInit. An implicit compiler cctor assigns UnsafeUtility.SizeOf<T>() to the readonly stride field; exact3ILinstructions and generic target signature are checked.'}


def check_ranges(native):
    pe=Path(native['binary']['path']).read_bytes()
    retained_paths=[native['retainedNativeAnalysis'],native['retainedSupportAnalysis'],native['retainedCallBindings']]
    for item in retained_paths:
        if identity(Path(item['path']))['sha256']!=item['sha256']:raise ValueError('retained native report identity differs')
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text())
    support=json.loads(Path(native['retainedSupportAnalysis']['path']).read_text())
    for b in bodies+support+native['graphicsBufferApiBodies']+[native['noNormalReturnHelper']]:
        raw=bytes.fromhex(b['bytesHex']);offset=b['fileOffset']
        if int(b['endExclusive'],16)-int(b['va'],16)!=len(raw) or pe[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=b['sha256']:
            raise ValueError('retained raw body range/hash differs from current original binary')
    return bodies,support


def main():
    out=ROOT/'out/renderstack-graphics-list/final';out.mkdir(parents=True,exist_ok=True)
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs=[Path(__file__),ROOT/PROJECT,ROOT/'Directory.Build.props',ROOT/'src/RenderStack/.type-reference-map.json',
        ROOT/'evidence/registration-feasibility.json',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',header,
        header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h']
    inputs += [ROOT/'tools'/n for n in ['inspect_renderstack_graphics_list.py','inspect_buffers_recovery.py','inspect_pool_tools_behavior.py',
        'inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','recover_renderstack_volumes.py',
        'read_global_events_contracts.ps1','Prepare-AnimationReferences.ps1']]
    inputs += [ROOT/'src/RenderStack'/name for name in SOURCES]
    inputs += [p for p in (ROOT/'tools/verify-renderstack-graphics-list').glob('*') if p.is_file()]
    inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll')for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs'/(name+'.dll')for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    before=[identity(p)for p in inputs]
    native=collect();native_snapshot=identity(ROOT/NATIVE)
    retained_before=[identity(Path(native[k]['path']))for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings']]
    bodies,support=check_ranges(native)
    if native['summary']!={'types':2,'methods':32,'fields':11,'genericMappings':447,'nativeEntryBodies':166,'nativeFragmentRanges':170}:
        raise ValueError('selected native method/registration inventory differs')
    texts={name:(ROOT/'src/RenderStack'/name).read_text()for name in SOURCES}
    records=[]
    for t in native['declarations']:
        source=SOURCES[0] if t['token']==0x020003EC else SOURCES[1]
        text=texts[source]
        for m in t['methods']:
            token=f"0x{m['token']:08X}"
            if m['token']==0x06001A7B:
                if text.count('private static readonly int _stride = UnsafeUtility.SizeOf<T>();')!=1 or 'static GraphicsList(' in text:
                    raise ValueError('implicit generic static initializer representation differs')
                body='_stride = UnsafeUtility.SizeOf<T>();';representation='Implicit static field initializer; BeforeFieldInit and exact generated cctor IL independently checked.'
            else:
                a,start,end=member_body(text,m['token'])
                lines=text[start+1:end-1].strip().splitlines()
                comments=[f'// Reimplemented token={token}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']
                if [line.strip() for line in lines[:2]]!=comments:raise ValueError('source provenance comments differ: '+token)
                body='\n'.join(lines[2:]).strip()
                if normalized(body)!=normalized(EXPECTED[m['token']]):raise ValueError('reviewed actual source body differs: '+token)
                representation='Original attributed method body.'
            ranges=[{k:b[k] for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])]
            if not ranges:raise ValueError('original native generic/module binding absent: '+token)
            records.append({'originalToken':token,'dummyToken':token,'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],
                'declaringType':('RenderStackStructure.Core.Collections.GraphicsList`1'if t['token']==0x020003EC else 'RenderStackStructure.Core.Collections.NativeArrayUtils'),
                'method':m['name'],'sourceFile':source,'nativeRvas':sorted({b['rva']for b in ranges}),'nativeBodies':ranges,'body':body,
                'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'sourceRepresentation':representation,'status':'managed-verified'})
    if len(records)!=32 or any('UNRECOVERED IL2CPP BODY' in text for text in texts.values()):raise ValueError('selected recovery inventory incomplete')
    runs=[]
    for configuration in ['Release','Debug']:
        log=out/(configuration+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',configuration],log)
        match=re.search(r'^RENDERSTACK_GRAPHICS_LIST_OK checks=(\d+)$',output,re.M)
        if not match:raise ValueError('actual-source behavioral marker absent')
        runs.append({'configuration':configuration,'status':'passed','checks':int(match[1]),'log':identity(log)})
    original,recovered,contract=contracts(out,native)
    if len(original['types'])!=2 or sum(len(t['methods'])for t in original['types'])!=32 or sum(len(t['fields'])for t in original['types'])!=11:
        raise ValueError('independent logical declaration counts differ')
    cctor=next(m for t in recovered['types'] for m in t['methods'] if '::.cctor()' in m['signature'])
    if len(cctor['body'])!=3 or not ('UnsafeUtility::SizeOf<T>()' in cctor['body'][0] and '::_stride' in cctor['body'][1] and cctor['body'][2].endswith('ret')):
        raise ValueError('implicit stride initializer IL differs')
    if not native['declarations'][0]['flags']&0x100000:raise ValueError('original generic BeforeFieldInit metadata changed')
    for needle in ['MarkChanged(start);','MarkChanged(unchecked(start + count - 1));','return _data.AsSpan();']:
        if needle not in texts[SOURCES[0]]:raise ValueError('aliasing source contract changed')
    # Read-only algebraic witnesses for deliberately unexecuted native cycles.
    loops=[]
    for owner,add,compare in [('0x183167E80','add ebx,ebx','cmp ebx,r9d'),('0x184A8E950','add ebx,ebx','cmp ebx,edi')]:
        code=[i for b in bodies if b['ownerEntryVA']==owner for i in b['instructions']]
        hits=[i for i in code if i['text']==add]
        if len(hits)!=1:raise ValueError('native doubling loop witness differs')
        at=hits[0]['address'];following={i['address']:i for i in code};comparison=following[at+hits[0]['length']];branch=following[comparison['address']+comparison['length']]
        if comparison['text']!=compare or branch['mnemonic']!='Jl' or branch['nearTarget']!=at:raise ValueError('native doubling loop edges differ')
        loops.append({'ownerEntryVA':owner,'loopVA':f'0x{at:X}','instructions':[hits[0]['text'],comparison['text'],branch['text']],
            'notExecuted':'Zero initial growth candidate with positive requirement remains zero forever. Overflow into negative values can also fail to terminate. No guard is invented in managed source.'})
    type_map={int(t['originalToken'],16):t for t in json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text())['types']}
    reviewed_types=[]
    for t in native['declarations']:
        mapped=type_map[t['token']];source=SOURCES[0]if t['token']==0x020003EC else SOURCES[1]
        if mapped['primarySourcePath']!=source:raise ValueError('source type map ownership differs')
        reviewed_types.append({'declaringType':mapped['name'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",
            'sourceFile':source,'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
    for row in before+native['readerInputs']+[native_snapshot]+retained_before:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('verification input changed during checks: '+row['path'])
    check_ranges(native)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'All32 GraphicsList/NativeArrayUtils methods; two complete logical type contracts with447 generic registrations and166 original entry graphs.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_snapshot,'proofTool':identity(Path(__file__)),
        'methods':records,'sourceFiles':[{'sourceFile':name,'sha256':identity(ROOT/'src/RenderStack'/name)['sha256']}for name in SOURCES],
        'reviewedTypes':reviewed_types,'contractComparison':contract,'counts':{'methods':32,'types':2,'fields':11,'unknownSelectedBodies':0,'genericMappings':447,'nativeEntries':166},
        'nativeNonterminationWitnesses':loops,'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,
            'fixtureBoundary':'Actual GraphicsList<T> and NativeArrayUtils source execute together in one project; typed buffers/NativeArrays and sizeof are explicit external Unity fixtures. GraphicsBuffer records allocation/upload/disposal and injectable failures. NativeArray records exact length/copy/dispose order using host arrays. No original native or GPU code executes.'},
        'verificationInputConsistency':'All permanent source/tool/PE/metadata/registration/header/original/prepared-reference/contract/Cecil/Iced inputs captured before collect and rehashed after all checks; freshly regenerated decoder/retained-analysis identities are checked separately. Every retained original body is rebound to current binary file ranges before and after managed verification.',
        'limitations':['No original native/client/GPU/engine execution. Complete RenderStack rendering or Unity ABI/runtime compatibility is not established.',
            'Original generic definition field-offset table entries are allzero placeholders. Observed native instance accesses use target0x10,capacityStep0x14,data0x18,buffer0x20,gpuCapacity0x28,count0x2C,changedStart0x30,changedEnd0x34,disposed0x38; original zero annotations are preserved and not claimed as native runtime layout proof.',
            'Zero-capacity/default-step growth and pathological overflowing doubling loops can fail to terminate. Static closed-loop witnesses are retained; those cases are deliberately not run or replaced by new guards.',
            'The inspected native image omits conditional DEBUG call sites. Declared ThrowIfDisposed/DebugCheckIndex helper bodies and Conditional attributes are recovered/tested independently; unobserved calls are not invented.',
            'Fixtures observe only caller-visible GPU/NativeArray argument and failure order. GPU validation, blittability, allocator safety, upload timing, device loss and external exception details remain dependencies.',
            'Managed generic tests cover int/16/48/64/76/128-byte values and a struct containing an object reference. All original concrete/fullyshared native variants are retained for static review; tests do not execute those originals.',
            'Unregistered helper bodies are tied to retained caller RGCTX and exact code, not invented original method identities. Opaque engine lookup keys remain literal and are tied to metadata-bound GraphicsBuffer wrappers.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'output':PROOF,'newMethods':32,'completeTypes':2,'checksPerConfiguration':runs[0]['checks'],'status':'passed'}))


if __name__=='__main__':main()
