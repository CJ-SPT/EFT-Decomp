"""Bind ConstantBuffer source to original generic/native and declaration evidence."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_constant_buffer import collect
from inspect_renderstack_choice_time_recovery import member_body, normalized
from inspect_renderstack_constant_buffer_dependencies import sdk_hashset_path

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCE='RenderStackStructure/Core/Collections/ConstantBuffer.cs'
PROJECT='tools/verify-renderstack-constant-buffer/VerifyRenderStackConstantBuffer.csproj'
PROOF='evidence/renderstack-constant-buffer-recovery.json'
EXPECTED={
0x19EB:'return _gpuBuffer != null;',
0x19EC:'return _data[0];',
0x19ED:'''
_data[0] = value;
if (IsValid)
{
    _gpuBuffer.SetData(_data);
}
''',
0x19EE:'''
_materials = new HashSet<Material>();
_computeShaders = new HashSet<ComputeShader>();
_data = new T[1];
''',
0x19EF:'''
name ??= typeof(T).Name;
_stride = UnsafeUtility.SizeOf<T>();
_gpuBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Constant, flags, 1, _stride);
_gpuBuffer.name = name;
_name = name;
_flags = flags;
_nameID = Shader.PropertyToID(name);
Data = data;
''',
0x19F0:'''
return _gpuBuffer.usageFlags == GraphicsBuffer.UsageFlags.LockBufferForWrite ? _gpuBuffer.LockBufferForWrite<T>(0, 1) : default;
''',
0x19F1:'_gpuBuffer.UnlockBufferAfterWrite<T>(1);',
0x19F2:'''
ThrowIfDisposed();
buffer.SetGlobalConstantBuffer(_gpuBuffer, _nameID, 0, _stride);
_usedGlobal = true;
''',
0x19F3:'''
ThrowIfDisposed();
_materials.Add(material);
material.SetConstantBuffer(_nameID, _gpuBuffer, 0, _stride);
''',
0x19F4:'''
ThrowIfDisposed();
_computeShaders.Add(shader);
buffer.SetComputeConstantBufferParam(shader, _nameID, _gpuBuffer, 0, _stride);
''',
0x19F5:'''
ThrowIfDisposed();
_computeShaders.Add(shader);
shader.SetConstantBuffer(_nameID, _gpuBuffer, 0, _stride);
''',
0x19F6:'''
ThrowIfDisposed();
block.SetConstantBuffer(_nameID, _gpuBuffer, 0, _stride);
''',
0x19F7:'''
bool removed = _materials.Remove(material);
if (removed)
{
    material.SetConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _stride);
}
return removed;
''',
0x19F8:'''
if (!_usedGlobal)
{
    return false;
}
buffer.SetGlobalConstantBuffer((GraphicsBuffer)null, _nameID, 0, _stride);
return true;
''',
0x19F9:'''
if (!_computeShaders.Remove(shader))
{
    return false;
}
shader.SetConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _stride);
return true;
''',
0x19FA:'''
block.SetConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _stride);
return true;
''',
0x19FB:'''
_data[0] = default;
foreach (Material material in _materials)
{
    if (material)
    {
        material.SetConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _stride);
    }
}
_materials.Clear();
_computeShaders.Clear();
if (_usedGlobal)
{
    Shader.SetGlobalConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _gpuBuffer.stride);
}
_usedGlobal = false;
''',
0x19FC:'''
if (IsValid)
{
    Clear();
    _gpuBuffer.Dispose();
    _gpuBuffer = null;
}
''',
0x19FD:'''
if (!IsValid)
{
    throw new ObjectDisposedException("ConstantBuffer " + _name);
}
''',
}

def install():
    path=ROOT/'src/RenderStack'/SOURCE;text=path.read_text()
    for low,body in EXPECTED.items():
        token=0x06000000|low;a,start,end=member_body(text,token)
        text=text[:start]+'{\n        // Reimplemented token='+f'0x{token:08X}'+'; native variants in evidence/renderstack-constant-buffer-native.json.\n        // Evidence: '+PROOF+'.\n'+body.strip()+'\n    }'+text[end:]
    text=text.replace('using Unity.Collections;','using Unity.Collections;\nusing Unity.Collections.LowLevel.Unsafe;')
    text=text.replace('public ConstantBuffer(T data, [Optional] string name, [Optional] [MetadataOffset(Offset = "0x1C3766")] GraphicsBuffer.UsageFlags flags)',
        'public ConstantBuffer(T data, string name = null, [MetadataOffset(Offset = "0x1C3766")] GraphicsBuffer.UsageFlags flags = GraphicsBuffer.UsageFlags.None)\n        : this()')
    text=text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.',
        '// RECONSTRUCTED GAME SOURCE. Original generic declarations and native-backed managed bodies.\n// Evidence: evidence/renderstack-constant-buffer-recovery.json.')
    text=text.replace('using System.Runtime.InteropServices;\n','')
    path.write_text(text,encoding='utf-8')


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
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Core.Collections.ConstantBuffer`1' } | ForEach-Object {"
    if reader.count(before)!=1:raise ValueError('Logical contract template changed')
    reader=reader.replace(before,after)
    before="[ordered]@{name=$_.Name;type=$_.FieldType.FullName;flags="
    after="[ordered]@{token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());annotationToken=($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } });name=$_.Name;type=$_.FieldType.FullName;flags="
    if reader.count(before)!=1:raise ValueError('Field contract template changed')
    helper=out/'read-selected-contracts.ps1';helper.write_text(reader.replace(before,after),encoding='utf-8')
    retained=out/'selected-contracts.json';assembly=ROOT/'out/managed/VerifyRenderStackConstantBuffer/Release/net9.0/GameAssembly.RenderStackConstantBuffer.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(retained)],out/'contract-reader.log')
    return json.loads(retained.read_text(encoding='utf-8-sig'))



def compare_contracts(original,recovered,native):
    if len(original['types'])!=1 or len(recovered['types'])!=1:raise ValueError('Complete type selection differs')
    a=original['types'][0];b=recovered['types'][0]
    am={m['signature']:m for m in a['methods']};bm={m['signature']:m for m in b['methods']}
    if set(am)!=set(bm):raise ValueError('Original method signature inventory differs')
    signature='System.Void RenderStackStructure.Core.Collections.ConstantBuffer`1::.ctor(T,System.String,UnityEngine.GraphicsBuffer/UsageFlags)'
    metadata=next(m for m in native['declarations'][0]['methods'] if m['token']==0x060019EF)
    repairs=[]
    for index,name,value in [(1,'name',None),(2,'flags',0)]:
        old=am[signature]['parameters'][index];new=bm[signature]['parameters'][index];parameter=metadata['parameters'][index]
        if old['name']!=name or new['name']!=name or parameter['name']!=name or parameter['default']['value']!=value:
            raise ValueError('Native constructor default identity/value differs')
        if old['flags']!=0x1010 or new['flags']!=0x1010 or old['hasConstant'] or not new['hasConstant'] or new['constant']!=value:
            raise ValueError('Bound original DummyDll default omission/source repair differs')
        if index==1 and parameter['default']['dataIndex']!=-1:raise ValueError('Native name null-default sentinel differs')
        if index==2 and parameter['default']['rawBytes']!='00':raise ValueError('Native flags compressed default differs')
        old['hasConstant']=True;old['constant']=value
        repairs.append({'methodToken':'0x060019EF','parameterToken':f"0x{parameter['token']:08X}",
            'parameter':name,'nativeDefault':parameter['default'],'preservedParameterFlags':'0x1010',
            'reason':'Original DummyDll omits Constant row, while original serialized metadata preserves this exact null/zero default. Only this comparison row is restored from native metadata; source emits the confirmed original default.'})
    originals={f['token']:f['name'] for f in native['declarations'][0]['fields']}
    for f in b['fields']:
        if originals.get(int(f['annotationToken'],16))!=f['name']:raise ValueError('Original field-token/name association differs')
    if shape(a)!=shape(b):raise ValueError('Complete original ConstantBuffer contract differs, including flags/attributes/constraints/defaults')
    return repairs


def permanent_inputs():
    inputs=[ROOT/'src/RenderStack'/SOURCE,ROOT/PROJECT,ROOT/'tools/verify-renderstack-constant-buffer/Program.cs',
        ROOT/'tools/verify-renderstack-constant-buffer/Fixtures.cs',ROOT/'Directory.Build.props',Path(__file__),
        ROOT/'src/RenderStack/RenderStackStructure/Core/Collections/IBindGraphicsBuffer.cs',
        ROOT/'src/RenderStack/RenderStackStructure/Core/Collections/IDataGraphicsBuffer.cs',
        GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        ROOT/'evidence/registration-feasibility.json',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',
        GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',sdk_hashset_path()]
    inputs += [ROOT/'tools'/name for name in ['inspect_renderstack_constant_buffer.py','inspect_renderstack_constant_buffer_eh.py',
        'inspect_renderstack_constant_buffer_dependencies.py','inspect_renderstack_bindings.py','inspect_renderstack_choice_time_recovery.py',
        'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py',
        'inspect_metadata107.py','inspect_registration.py','read_global_events_contracts.ps1','Prepare-AnimationReferences.ps1']]
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h']
    inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll')for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs'/(name+'.dll')for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    return inputs


def guard_raw_ranges(native,bodies):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes();count=0
    ranges=bodies+native['dependencyNativeBodies']+native['internalCallBindings']['nativeWrapperRegions']+native['internalCallBindings']['keys']
    ranges += [row for e in native['exceptionContracts']for row in e['rawRegions']]
    for row in ranges:
        raw=bytes.fromhex(row['bytesHex']);offset=row['fileOffset']
        if binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=row['sha256']:
            raise ValueError('Retained original binary range differs from current input')
        count+=1
    for row in native['registeredConcreteStrides']:
        raw=bytes.fromhex(row['sizeRecordBytesHex']);offset=row['sizeRecordFileOffset']
        if binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=row['sizeRecordSha256']:
            raise ValueError('Original type-size record differs')
        count+=1
    rows=native['selectedDataConstants']+[p['default'] for m in native['declarations'][0]['methods']for p in m['parameters']if 'default'in p and p['default']['dataIndex']>=0]
    for row in rows:
        raw=bytes.fromhex(row.get('bytesHex',row.get('rawBytes')));offset=row['metadataFileOffset']
        if metadata[offset:offset+len(raw)]!=raw:raise ValueError('Original metadata default/constant raw range differs')
        count+=1
    return count


def main():
    out=ROOT/'out/renderstack-constant-buffer/final';out.mkdir(parents=True,exist_ok=True)
    snapshots=[identity(path)for path in permanent_inputs()]
    native=collect()
    generated=native['readerInputs']+[native['retainedNativeAnalysis'],native['retainedCallBindings'],
        native['internalCallBindings']['decoder'],native['sdkHashSetComparison']['reader'],native['sdkHashSetComparison']['retainedIL']]
    generated += [e['decoderHelper']for e in native['exceptionContracts']]
    if native['summary']['methods']!=19 or native['summary']['fields']!=9 or native['summary']['genericMappings']!=152:
        raise ValueError('Reviewed original generic inventory differs')
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text())
    raw_count=guard_raw_ranges(native,bodies)
    runs=[]
    for configuration in ['Release','Debug']:
        log=out/(configuration+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',configuration,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_CONSTANT_BUFFER_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])<242:raise ValueError('Actual-source verifier marker absent')
        runs.append({'configuration':configuration,'status':'passed','checks':int(match[1]),'log':identity(log)})
    original,recovered=contracts(out);repairs=compare_contracts(original,recovered,native)
    negative=[]
    for label,mutate in [
        ('type flags',lambda v:v['types'][0].__setitem__('flags',v['types'][0]['flags']^0x100000)),
        ('type attributes',lambda v:v['types'][0]['attributes'].append('unexpected')),
        ('method flags',lambda v:v['types'][0]['methods'][0].__setitem__('flags',0)),
        ('method attributes',lambda v:v['types'][0]['methods'][0]['attributes'].append('unexpected')),
        ('field flags',lambda v:v['types'][0]['fields'][0].__setitem__('flags',0)),
        ('generic constraints',lambda v:v['types'][0]['genericParameters'][0]['constraints'].clear()),
        ('constructor default',lambda v:next(m for m in v['types'][0]['methods']if '::.ctor(T,'in m['signature'])['parameters'][2].__setitem__('constant',1)),
    ]:
        a,b=contracts(out);mutate(b)
        try:compare_contracts(a,b,native)
        except ValueError:negative.append({'mutation':label,'status':'rejected'})
        else:raise ValueError('Declaration guard accepted mutation: '+label)
    original,recovered=contracts(out);compare_contracts(original,recovered,native)
    declaration=native['declarations'][0];methods=[];source=ROOT/'src/RenderStack'/SOURCE;text=source.read_text()
    for low,expected in sorted(EXPECTED.items()):
        number=0x06000000|low;token=f'0x{number:08X}';m=next(x for x in declaration['methods']if x['token']==number)
        a,start,end=member_body(text,number);header=text[a:start];lines=text[start+1:end-1].strip().splitlines()
        first=f'// Reimplemented token={token}; native variants in evidence/renderstack-constant-buffer-native.json.'
        if [line.strip()for line in lines[:2]]!=[first,'// Evidence: '+PROOF+'.']:raise ValueError('Source original-token provenance differs')
        body='\n'.join(lines[2:]).strip()
        if normalized(body)!=normalized(expected):raise ValueError('Reviewed source changed: '+token)
        if low==0x19EF and not re.search(r':\s*this\(\)\s*$',header):raise ValueError('Original constructor initialization delegation differs')
        bound=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256']}for b in bodies if any(row['methodDefinitionIndex']==m['methodIndex']for row in b['mappings'])]
        if not bound:raise ValueError('Original method lacks native variant evidence')
        methods.append({'originalToken':token,'dummyToken':token,'methodIndex':m['methodIndex'],
            'typeDefinitionIndex':declaration['typeDefinitionIndex'],'declaringType':'RenderStackStructure.Core.Collections.ConstantBuffer`1',
            'sourceFile':SOURCE,'method':m['name'],'signature':header.strip(),'nativeRvas':sorted({b['rva']for b in bound}),
            'nativeBodies':bound,'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=19 or 'UNRECOVERED IL2CPP BODY'in text:raise ValueError('ConstantBuffer closure incomplete')
    for record in snapshots+generated:
        if identity(Path(record['path']))['sha256']!=record['sha256']:raise ValueError('Permanent input or generated reader/range changed during verification')
    if raw_count!=guard_raw_ranges(native,bodies):raise ValueError('Retained original range inventory changed')
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified',
        'scope':'Complete ConstantBuffer<T> type19generic methods/9fields;152original generic mappings,105entries,121reachable fragments,7concrete class instantiations and one universal-sharing placeholder. No native/client/GPU execution.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':identity(ROOT/'evidence/renderstack-constant-buffer-native.json'),
        'proofTool':identity(Path(__file__)),'methods':methods,'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(source)['sha256']}],
        'reviewedTypes':[{'declaringType':'RenderStackStructure.Core.Collections.ConstantBuffer`1',
            'typeDefinitionIndex':declaration['typeDefinitionIndex'],'originalTypeToken':'0x020003D6','sourceFile':SOURCE,
            'fieldCount':9,'methodCount':19,'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}],
        'counts':{'types':1,'methods':19,'fields':9},
        'contractComparison':{'status':'passed','types':1,'methods':19,'fields':9,'flagsAttributesConstraintsDefaultsCompared':True,
            'originalFieldTokensBoundToExactNames':9,'nativeMetadataDefaultRepairs':repairs,'negativeGuardChecks':negative,
            'retainedContracts':identity(out/'selected-contracts.json'),'readerTemplate':identity(ROOT/'tools/read_global_events_contracts.ps1'),
            'derivedReader':identity(out/'read-selected-contracts.ps1'),'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),
            'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
            'verifierAssembly':identity(ROOT/'out/managed/VerifyRenderStackConstantBuffer/Release/net9.0/GameAssembly.RenderStackConstantBuffer.Verification.dll')},
        'managedVerification':{'project':PROJECT,'runs':runs,
            'scope':'Actual ConstantBuffer<T> and original IBindGraphicsBuffer/IDataGraphicsBuffer<T> declarations compile together. Unity GraphicsBuffer/Material/ComputeShader/Shader/CommandBuffer/MaterialPropertyBlock, native arrays and SizeOf are explicit managed recording fixtures; GPU and engine implementations are not executed.'},
        'verificationInputs':snapshots,'generatedInputsRechecked':generated,'currentRawRangesChecked':raw_count,
        'inputConsistency':'All permanent inputs, including original PE/metadata/registration, readers/EH/headers, original DummyDLL/Cecil/Iced, contract template, Prepare and raw/derived annotations, source/project/fixtures and inspected SDK CoreLib are hashed before native collection and rechecked after all managed/contract checks. Retained native/metadata ranges and generated helper outputs are separately rechecked.',
        'reviewDecisions':[
            'IsValid checks only the managed GPU-buffer reference. Data always copies CPU array element0 first, then uploads the array only if that reference exists. Disposed CPU writes remain valid.',
            'Private construction allocates both HashSets then one CPU element. Public construction defaults only a null name to typeof(T).Name, stores original SizeOf<T> stride, allocates Constant target512/count1, sets GPU name, stores name/flags, resolves nameID, then invokes Data setter. No extra failure cleanup is introduced.',
            'Original serialized constructor defaults preserve null name and flags0 despite omitted DummyDLL Constant rows. Source emits those exact defaults while preserving parameter flags0x1010.',
            'Open reads actual graphics-buffer usageFlags and locks one element only for exact LockBufferForWrite equality, otherwise returns default NativeArray. Close unconditionally requests UnlockBufferAfterWrite<T>(1). Neither adds ThrowIfDisposed.',
            'Binding calls ThrowIfDisposed first. Material/compute registrations occur before external API invocation, even for null/duplicate values; global usage marks true only after successful command binding.',
            'Material unbind removes tracking before external null-buffer binding; compute unbind does likewise, and the original registered Unity wrapper rejects its null GraphicsBuffer with ArgumentNullException(buffer). Command unbind gates on usedGlobal without clearing it; block unbind always invokes the external API.',
            'Clear zeros CPU data, enumerates materials and skips Unity-null/destroyed entries, then clears both tracking sets. It does not individually unbind compute shaders or upload zero CPU data. Global clear queries actual GPU stride after sets clear, then resets usedGlobal only after the API succeeds.',
            'Dispose checks reference validity, calls Clear, disposes GPU, then nulls the reference. Clear/dispose failures preserve earlier effects and keep the reference for subsequent attempts.',
            'Eight registered Clear variants retain FH4 wrapper/thread-abort catches, IP states, continuations and cleanup action. Seven opaque ICALL keys are independently associated with original registered Unity wrapper instructions and metadata identities.',
            'Original HashSet mutation/version helpers and installed SDK Remove/Clear IL are retained separately. Host BCL equality/enumeration and external reentrancy/concurrency equivalence are not claimed; no new source fields or runtime-private reflection is introduced.',
            'Generic field-offset navigation placeholders remain unchanged. Seven concrete folded strides bind original value-type size records; the universal-sharing placeholder is explicitly distinct and resolves actual SizeOf<T> through RGCTX.'
        ],
        'limitations':[
            'No original native/client code or GPU operations execute. Recording fixtures establish selected source call/state/exception order, not external engine, GPU, driver, resource-handle, native array safety or allocator behavior.',
            'Fixture exceptions are injected boundary failures; they do not assert additional real engine callback/reentrancy behavior. Concurrent or external mutation of tracking sets, SDK-versus-Mono HashSet enumeration details and collection ordering are not verified as equivalent.',
            'Unity truthiness fixture covers null/destroyed material filtering only; complete native object lifetime and identity semantics remain external.',
            'The generic constraint remains struct, including potentially managed-reference-containing structs. External SizeOf, graphics upload validity and unsupported layouts are not reimplemented.',
            'Complete type coverage is limited to ConstantBuffer<T>; no neighboring collection, rendering pipeline or whole-assembly completion is claimed.'
        ]}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'output':PROOF,'methods':19,'completeTypes':1,'checksPerConfiguration':runs[0]['checks'],'rawRangesChecked':raw_count,'status':'passed'}))


if __name__=='__main__':main()
