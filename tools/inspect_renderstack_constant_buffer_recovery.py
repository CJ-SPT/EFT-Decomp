"""Static recovery data and helpers for RenderStack constant buffer."""
import hashlib
from pathlib import Path
import subprocess
from inspect_renderstack_choice_time_recovery import member_body
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCE='RenderStackStructure/Core/Collections/ConstantBuffer.cs'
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


if __name__ == "__main__":
    import argparse

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--install", action="store_true", required=True)
    parser.parse_args()
    install()
