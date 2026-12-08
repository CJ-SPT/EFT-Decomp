"""Inspect RenderStack render utilities and their direct helper closure, offline only."""
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts, constant_value
from inspect_renderstack_constant_buffer_dependencies import collect_icall_wrappers
from inspect_renderstack_camera_resources_dependencies import close_icall_wrapper_regions
from inspect_renderstack_render_utils_eh import collect_cleanup_dependencies

ROOT=Path(__file__).resolve().parent.parent
GAME=ROOT.parent.parent
CANONICAL_ICALLS={
    0x185C82E30:('UnityEngine.Time','get_time'),
    0x185C77850:('UnityEngine.Camera','get_orthographicSize_Injected'),
    0x185C776A8:('UnityEngine.Camera','get_aspect_Injected'),
    0x185C77C30:('UnityEngine.Camera','get_pixelWidth_Injected'),
    0x185C77C60:('UnityEngine.Camera','get_pixelHeight_Injected'),
    0x185C77A48:('UnityEngine.Camera','get_nearClipPlane_Injected'),
    0x185C77AA8:('UnityEngine.Camera','get_farClipPlane_Injected'),
    0x185C80638:('UnityEngine.Matrix4x4','Ortho_Injected'),
    0x185C78640:('UnityEngine.Camera','get_nonJitteredProjectionMatrix_Injected'),
    0x185C787E8:('UnityEngine.Camera','get_projectionMatrix_Injected'),
    0x185C87BC0:('UnityEngine.Rendering.CommandBuffer','SetGlobalTexture_Impl_Injected'),
    0x185C86D78:('UnityEngine.Rendering.CommandBuffer','SetViewport_Injected'),
    0x185C87AD0:('UnityEngine.Rendering.CommandBuffer','ValidateAgainstExecutionFlags_Injected'),
    0x185C87710:('UnityEngine.Rendering.CommandBuffer','ClearRenderTargetSingle_Internal_Injected'),
    0x185C87CE0:('UnityEngine.Rendering.CommandBuffer','SetViewProjectionMatrices_Injected'),
    0x185C773F0:('UnityEngine.Application','get_isPlaying'),
}
EXTERNAL_API_OWNERS={
    'UnityEngine.Time','UnityEngine.Camera','UnityEngine.Matrix4x4','UnityEngine.Vector2','UnityEngine.Vector3','UnityEngine.Color',
    'UnityEngine.Mesh','UnityEngine.Shader','UnityEngine.Object','UnityEngine.Application','UnityEngine.MaterialPropertyBlock','UnityEngine.Material','UnityEngine.RenderTexture',
    'UnityEngine.Rendering.CommandBuffer','UnityEngine.Rendering.RenderTargetIdentifier',
    'Unity.Collections.NativeArray`1','Unity.Collections.NativeList`1','UnityEngine.Jobs.TransformAccessArray',
    'System.Collections.Generic.List`1','System.Nullable`1','System.Runtime.CompilerServices.RuntimeHelpers','System.Object',
}


def metadata_record(contracts,table,index):
    section=contracts.meta['sections'][table];stride=section['serializedStride']
    if not 0<=index<section['count']:raise ValueError('Metadata evidence row is out of bounds')
    offset=section['offset']+index*stride;raw=contracts.metadata[offset:offset+stride]
    return {'table':table,'index':index,'metadataFileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()}


def field_rva(pe,contracts,index):
    """Follow metadata usage7 exactly through fieldRef, owner and default row."""
    expected={242:144,245:24}
    if index not in expected:raise ValueError('Unreviewed utility FieldRva usage index')
    ref=contracts.tables['fieldRefs'][index];owner_type=contracts.describe_type(ref['typeIndex'])
    owner=contracts.tables['typeDefinitions'][owner_type['typeDefinitionIndex']]
    if owner_type['image']!='RenderStack.dll'or owner['name']!='<PrivateImplementationDetails>'or not 0<=ref['fieldIndex']<owner['field_count']:
        raise ValueError('FieldRva original private field owner/relative index differs')
    fi=owner['fieldStart']+ref['fieldIndex'];field=contracts.tables['fields'][fi]
    ft=contracts.describe_type(field['typeIndex']);definition=contracts.tables['typeDefinitions'][ft['typeDefinitionIndex']]
    rows=[(i,row)for i,row in enumerate(contracts.tables['fieldDefaultValues'])if row['fieldIndex']==fi]
    if len(rows)!=1:raise ValueError('FieldRva default row absent or ambiguous')
    di,default=rows[0];default_type=contracts.describe_type(default['typeIndex'])
    if ft['kind']!='VALUETYPE'or int(ft['attrs'],16)!=0x133 or default_type['typeDefinitionIndex']!=ft['typeDefinitionIndex']or default_type['attrs']!='0x0000':
        raise ValueError('FieldRva original HasFieldRVA/static/initonly type differs')
    size_pointer_offset=contracts.reg_fields['typeDefinitionsSizes']['offset']+ft['typeDefinitionIndex']*8
    size_pointer=pe.q(size_pointer_offset);size_offset=pe.offset(size_pointer,16);size_raw=pe.data[size_offset:size_offset+16]
    boxed,native_size,static_size,thread_size=struct.unpack('<IIII',size_raw);size=expected[index]
    if boxed!=size+16 or native_size!=size or static_size or thread_size or definition['name']!='__StaticArrayInitTypeSize='+str(size)or definition['field_count']or definition['method_count']:
        raise ValueError('FieldRva declared/native size or empty explicit-layout type differs')
    section=contracts.meta['sections']['fieldAndParameterDefaultValueData']
    if not 0<=default['dataIndex']<=section['size']-size:raise ValueError('FieldRva blob exceeds original metadata data section')
    offset=section['offset']+default['dataIndex'];raw=contracts.metadata[offset:offset+size]
    if field['name'].lower()!=hashlib.sha256(raw).hexdigest():raise ValueError('Original compiler FieldRva content-hash identifier differs')
    return {'fieldRefIndex':index,'fieldRef':ref,'fieldRefRecord':metadata_record(contracts,'fieldRefs',index),
        'declaringType':owner_type,'declaringTypeRecord':metadata_record(contracts,'typeDefinitions',owner_type['typeDefinitionIndex']),
        'fieldIndex':fi,'field':field,'fieldRecord':metadata_record(contracts,'fields',fi),'fieldType':ft,
        'defaultValue':default,'defaultRecord':metadata_record(contracts,'fieldDefaultValues',di),'defaultType':default_type,
        'dataTypeDefinition':definition,'dataTypeRecord':metadata_record(contracts,'typeDefinitions',ft['typeDefinitionIndex']),
        'fieldNativeTypeRecord':contracts.types[field['typeIndex']],'defaultNativeTypeRecord':contracts.types[default['typeIndex']],
        'sizeRecord':{'fileOffset':size_offset,'bytesHex':size_raw.hex(),'sha256':hashlib.sha256(size_raw).hexdigest(),
            'registrationPointerFileOffset':size_pointer_offset,'registrationPointerBytesHex':pe.data[size_pointer_offset:size_pointer_offset+8].hex(),
            'boxedSize':boxed,'unboxedSize':native_size},
        'blob':{'metadataFileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'size':size,'int32Values':list(struct.unpack('<'+'i'*(size//4),raw))},
        'scope':'Original usage7 GetFieldInfoFromIndex(fieldRef.typeIndex + relative field index), GetFieldDefaultValue row and checked static explicit-layout data size. No native execution.'}


def guard_field_rva_blobs(native):
    """Regenerate both retained data routes from current original files."""
    binary=Path(native['binary']['path']);metadata=Path(native['metadata']['path']);registration=Path(native['registration']['path'])
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    runtime=header.parent/'vm/GlobalMetadata.cpp';before=[identity(p)for p in [binary,metadata,registration,header,runtime]]
    for label,position in [('binary',0),('metadata',1),('registration',2)]:
        if before[position]['sha256']!=native[label]['sha256']:raise ValueError('Original FieldRva input identity differs')
    source=runtime.read_text()
    if not re.search(r'case kIl2CppMetadataUsageFieldRva:\s*const Il2CppType\* unused;\s*initialized = \(void\*\)GetFieldDefaultValue\(GetFieldInfoFromIndex\(decodedIndex\), &unused\);',source):
        raise ValueError('SDK usage7 field/default route differs')
    if 'return typeInfo->fields + fieldRef.fieldIndex;'not in source or 'fieldIndex += parentTypeDefinition.fieldStart;'not in source:
        raise ValueError('SDK FieldRva relative field owner/default lookup differs')
    pe=StartupPE(binary);kinds={int(v,16):n for n,v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)',header.read_text())}
    contracts=Contracts(pe,metadata.read_bytes(),json.loads(registration.read_text(encoding='utf-8-sig')),kinds)
    usages=native['fieldRvaBlobs']
    if len(usages)!=2 or {row['index']for row in usages}!={242,245}:raise ValueError('Exact utility FieldRva usage inventory differs')
    retained=native['retainedNativeAnalysis'];raw=Path(retained['path']).read_bytes()
    if hashlib.sha256(raw).hexdigest()!=retained['sha256']:raise ValueError('FieldRva caller fragment identity differs')
    bodies=json.loads(raw.decode('utf-8-sig'));bindings=[];count=0
    for usage in usages:
        index=usage['index'];encoded=(7<<29)|(index<<1)|1;position=pe.offset(int(usage['va'],16),8)
        if usage['kind']!=7 or int(usage['encoded'],16)!=encoded or pe.q(position)!=encoded or usage['fileOffset']!=position or usage['bytesHex']!=pe.data[position:position+8].hex()or usage['sha256']!=hashlib.sha256(pe.data[position:position+8]).hexdigest():
            raise ValueError('Original encoded FieldRva slot/index association differs')
        fresh=field_rva(pe,contracts,index)
        if fresh!=usage['fieldRva']:raise ValueError('Fresh original FieldRva route differs from retained report')
        expected=0x0600129D if index==242 else 0x0600129C;sites=usage['referenceSites']
        if not sites:raise ValueError('FieldRva original caller references absent')
        checked_bodies=set()
        for site in sites:
            candidates=[(body,instruction)for body in bodies if body['ownerEntryVA']==site['ownerEntryVA']for instruction in body['instructions']if instruction['address']==int(site['instructionVA'],16)]
            if len(candidates)!=1:raise ValueError('FieldRva original instruction owner absent/ambiguous')
            body,instruction=candidates[0]
            if instruction['text']!=site['instruction']or instruction.get('memoryAddress')!=int(usage['va'],16)or not any(contracts.tables['methods'][m['methodDefinitionIndex']]['token']==expected for m in body['mappings']):
                raise ValueError('FieldRva source token/native reference instruction association differs')
            if body['va']not in checked_bodies:
                code=bytes.fromhex(body['bytesHex']);offset=pe.offset(int(body['va'],16),len(code))
                if offset!=body['fileOffset']or pe.data[offset:offset+len(code)]!=code or hashlib.sha256(code).hexdigest()!=body['sha256']or int(body['endExclusive'],16)-int(body['va'],16)!=len(code):raise ValueError('FieldRva original caller raw body differs')
                checked_bodies.add(body['va']);count+=1
        # Count exact slot, five metadata records, two native type rows, size +
        # registration pointer, and bounded data bytes; their fresh regenerated
        # structures include all exact offsets, extents and digests.
        count+=11
        bindings.append({'originalMethodToken':f'0x{expected:08X}','usageSlot':usage['va'],'fieldRefIndex':index,
            'originalFieldToken':f"0x{fresh['field']['token']:08X}",'fieldIndex':fresh['fieldIndex'],
            'dataSize':fresh['blob']['size'],'metadataDataOffset':fresh['blob']['metadataFileOffset'],'dataSha256':fresh['blob']['sha256'],
            'int32Values':fresh['blob']['int32Values']})
    for row in before:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('FieldRva original input changed during regeneration')
    return {'status':'passed','checkedDataRanges':count,'regeneratedFieldRvaBlobs':2,'inputs':before,'bindings':bindings,
        'scope':'Independent fresh original PE/metadata fieldRef/owner/field/default/type/size regeneration, bounded data bytes, encoded usage slots and original caller instruction owners. Installed SDK usage7 field/default semantics are checked; no original execution.'}


def collect_external_apis(pe,contracts,enrich,generics):
    rows=[]
    for ti,owner in enumerate(contracts.tables['typeDefinitions']):
        name=(owner['namespace']+'.'if owner['namespace']else '')+owner['name']
        if name not in EXTERNAL_API_OWNERS:continue
        image=contracts.meta['images'][owner['imageIndex']]['name'];module=contracts.modules.get(image)
        for mi in range(max(0,owner['methodStart']),owner['methodStart']+owner['method_count']):
            method=contracts.tables['methods'][mi]
            row={'methodIndex':mi,**method,'originalToken':f"0x{method['token']:08X}",'image':image,'owner':name,
                'declaringTypeFlags':owner['flags'],'declaringTypeGenericParameters':generics(owner['genericContainerIndex']),
                'declaringTypeRecord':metadata_record(contracts,'typeDefinitions',ti),'metadataMethodRecord':metadata_record(contracts,'methods',mi),
                'returnTypeContract':enrich(contracts.describe_type(method['returnType'])),
                'parameters':[{**p,'typeContract':enrich(contracts.describe_type(p['typeIndex']))}for p in method_parameters(contracts.tables['parameters'],method)],
                'genericParameters':generics(method['genericContainerIndex'])}
            slot=(method['token']&0xFFFFFF)-1
            if module and 0<=slot<module['methodPointerCount']:
                position=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+slot*8
                row['nativeEntry']={'va':f'0x{pe.q(position):X}','pointerFileOffset':position,'pointerBytesHex':pe.data[position:position+8].hex()}
            rows.append(row)
    if {row['owner']for row in rows}!=EXTERNAL_API_OWNERS:raise ValueError('Original external utility API owner inventory differs')
    return rows


def collect_matrix_boundaries(pe,contracts,apis,output,iced):
    selected=[row for row in apis if row['owner']=='UnityEngine.Matrix4x4'and row['methodIndex']in{151817,151833,151836}]
    if len(selected)!=3:raise ValueError('Original matrix multiply/identity/initializer API inventory differs')
    addresses={int(row['nativeEntry']['va'],16)for row in selected}|{0x1806E32B0}
    initial=[];decoders=[];closed=[]
    for entry in sorted(addresses):
        region=pe.function(entry)
        if not region or region[0]!=entry:raise ValueError('Original matrix API/shared helper lacks exact entry pdata')
        begin,end,unwind=region;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        jobs,_,helper=decode(pe,[region],output/f'{entry:X}',iced)
        row={'va':f'0x{begin:X}','ownerEntryVA':f'0x{entry:X}','endExclusive':f'0x{end:X}','fileOffset':offset,
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':jobs[0]['instructions'],'unwindVA':f'0x{unwind:X}','methods':[],
            'scope':'Exact original registered Matrix4x4 boundary or unregistered multiply helper called by utility projection; no promotion or original execution.'}
        u=pe.offset(unwind,4);vf,_,codes,_=struct.unpack_from('<BBBB',pe.data,u);flags=vf>>3
        length=4+((codes+1)//2)*4+(12 if flags&4 else 4 if flags&3 else 0)
        row.update(unwindFileOffset=u,unwindBytesHex=pe.data[u:u+length].hex(),unwindFlags=flags)
        initial.append(row);decoders.append(identity(helper))
        package={'nativeWrapperRegions':[row]}
        close_icall_wrapper_regions(pe,package,output/f'closed-{entry:X}',iced)
        closed+=package['nativeWrapperRegions'];decoders.append(package['completeWrapperDecoder'])
    ti=selected[0]['declaringType'];typ=contracts.tables['typeDefinitions'][ti]
    field_pointer_position=contracts.reg_fields['fieldOffsets']['offset']+ti*8;field_pointer=pe.q(field_pointer_position)
    fields=[]
    for local,fi in enumerate(range(typ['fieldStart'],typ['fieldStart']+typ['field_count'])):
        field=contracts.tables['fields'][fi];fields.append({'fieldIndex':fi,**field,'typeContract':contracts.describe_type(field['typeIndex']),
            'nativeOffset':struct.unpack_from('<i',pe.data,pe.offset(field_pointer)+local*4)[0]})
    field_offset=pe.offset(field_pointer);field_raw=pe.data[field_offset:field_offset+len(fields)*4]
    size_position=contracts.reg_fields['typeDefinitionsSizes']['offset']+ti*8;size_offset=pe.offset(pe.q(size_position),16);size_raw=pe.data[size_offset:size_offset+16]
    constants=[];seen=set()
    for body in closed:
        for instruction in body['instructions']:
            address=instruction.get('memoryAddress')
            if not address or address in seen:continue
            size=16 if instruction['mnemonic']in{'Movaps','Movups','Movdqa','Movdqu','Xorps'}else 4 if instruction['mnemonic']in{'Movss','Mulss','Addss','Subss'}else 8
            try:offset=pe.offset(address,size)
            except ValueError:continue
            raw=pe.data[offset:offset+size];seen.add(address)
            constants.append({'va':f'0x{address:X}','fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
                'referenceVA':f"0x{instruction['address']:X}",'instruction':instruction['text'],
                'scope':'Original matrix-boundary RIP operand; numeric literal versus startup metadata/global role remains explicit in original instruction context.'})
    return {'apis':selected,'initialRegions':initial,'nativeRegions':closed,'decoderInputs':decoders,'dataConstants':constants,
        'layout':{'typeDefinitionIndex':ti,'name':'UnityEngine.Matrix4x4','fields':fields,
            'fieldOffsetTable':{'fileOffset':field_offset,'bytesHex':field_raw.hex(),'sha256':hashlib.sha256(field_raw).hexdigest(),
                'registrationPointerFileOffset':field_pointer_position,'registrationPointerBytesHex':pe.data[field_pointer_position:field_pointer_position+8].hex()},
            'sizeRecord':{'fileOffset':size_offset,'bytesHex':size_raw.hex(),'sha256':hashlib.sha256(size_raw).hexdigest(),
                'registrationPointerFileOffset':size_position,'registrationPointerBytesHex':pe.data[size_position:size_position+8].hex()}},
        'scope':'Exact original public Matrix4x4 multiply/identity/initializer wrappers, shared utility multiply helper, local branch closure, constants and layout. Selected managed tests may use an explicit math boundary; full CRT/FPU/runtime/native equivalence is not claimed.'}


def api_type_name(contract,positional=False):
    kind=contract['kind']
    if kind in {'VAR','MVAR'}:name=('!!'if kind=='MVAR'else '!')+str(contract['genericParameterNumber'])if positional else contract['name']
    elif kind=='GENERICINST':name=api_type_name(contract['definition'],positional)+'<'+','.join(api_type_name(v,positional)for v in contract['arguments'])+'>'
    elif kind=='PTR':name=api_type_name(contract['element'],positional)+'*'
    elif kind=='SZARRAY':name=api_type_name(contract['element'],positional)+'[]'
    elif 'declaringType'in contract:name=api_type_name(contract['declaringType'],positional)+'/'+contract['name']
    elif 'name'in contract:name=(contract.get('namespace','')+'.'if contract.get('namespace')else '')+contract['name']
    else:raise ValueError('Unbound external API type contract')
    return name+('&'if contract.get('byref')else '')


def guard_required_apis(native,path):
    """Bind every actual Utils method-reference call to original public APIs."""
    path=Path(path);raw=path.read_bytes();input_id=identity(path)
    if hashlib.sha256(raw).hexdigest()!=input_id['sha256']:raise ValueError('Required API JSON changed during consumption')
    required=json.loads(raw.decode('utf-8-sig'))
    if required['status']!='passed'or required['requiredApisDerivedFromActualGameIL']is not True or required['actualSourceOwner']!='RenderStackStructure.Utils.RenderStackUtils'or required['actualSourceOwnerMethodCount']!=22:
        raise ValueError('Actual-source required utility API inspection is incomplete')
    rows=required['apis'];bindings=[];seen=set()
    if not rows:raise ValueError('Actual-source utility API inventory is empty')
    def generic_shape(g):return[{'name':p['name'],'flags':p['flags'],'constraints':[api_type_name(c)for c in p['constraints']]}for p in g]
    for row in rows:
        key=row['image'],int(row['originalToken'],16)
        if key in seen:raise ValueError('Duplicate independent original API token')
        seen.add(key)
        matches=[a for a in native['externalApiContracts']if(a['image'],a['token'])==key]
        if len(matches)!=1:raise ValueError('Independent public API original image/token binding absent or ambiguous')
        api=matches[0]
        signature=api_type_name(api['returnTypeContract'])+' '+api['owner']+'::'+api['name']+'('+','.join(api_type_name(p['typeContract'])for p in api['parameters'])+')'
        reference_signature=api_type_name(api['returnTypeContract'],True)+' '+api['owner']+'::'+api['name']+'('+','.join(api_type_name(p['typeContract'],True)for p in api['parameters'])+')'
        parameters=[{'name':p['name'],'type':api_type_name(p['typeContract']),'flags':int(p['typeContract']['attrs'],16)}for p in api['parameters']]
        if row['owner']!=api['owner']or row['originalSignature']!=signature or row['requiredSignature']!=reference_signature or row['returnType']!=api_type_name(api['returnTypeContract'])or row['flags']!=api['flags']or row['implementationFlags']!=api['iflags']or row['hasThis']!=not_static(api['flags'])or row['parameters']!=parameters or row['genericParameters']!=generic_shape(api['genericParameters'])or row['declaringTypeGenericParameters']!=generic_shape(api['declaringTypeGenericParameters'])or row['declaringTypeFlags']!=api['declaringTypeFlags']or api['flags']&7!=6 or not row['requiredSourceCalls']:
            raise ValueError('Original public API signature/owner/flags/constraints differs: '+row['originalSignature'])
        bindings.append({'image':row['image'],'originalToken':row['originalToken'],'methodIndex':api['methodIndex'],'signature':signature,'sourceCalls':row['requiredSourceCalls'],'nativeEntry':api.get('nativeEntry')})
    if identity(path)['sha256']!=input_id['sha256']:raise ValueError('Required API JSON changed during guard')
    return {'status':'passed','requiredApiCount':len(rows),'requiredApiEvidence':input_id,'bindings':bindings,
        'scope':'Every method reference in actual utility IL resolves to an independently inspected original public API with exact token/image/owner/signature/instance shape/type and method generic constraints. Engine/BCL/native implementations and fixture ABI/behavior equivalence are not claimed.'}


def not_static(flags):
    return not bool(flags&0x10)


def collect_required_apis(assembly_path,output_directory,native=None):
    """Read an already built focused verifier; do not build or execute it."""
    assembly_path=Path(assembly_path).resolve();out=Path(output_directory).resolve();out.mkdir(parents=True,exist_ok=True)
    report_path=ROOT/'evidence/renderstack-render_utils-native.json';native_id=identity(report_path)
    if native is None:native=json.loads(report_path.read_text())
    cecil=GAME/'SPT_Runtime/Mono.Cecil.dll';original=GAME/'IL2CPP Dump/DummyDll'
    images=sorted({a['image']for a in native['externalApiContracts']})
    before=[identity(p)for p in [Path(__file__),cecil,assembly_path,report_path]+[original/name for name in images]]
    script=r'''param([string]$CecilPath,[string]$AssemblyPath,[string]$OriginalDirectory,[string]$OutputPath)
$ErrorActionPreference='Stop'
Add-Type -LiteralPath $CecilPath
$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()
$resolver.AddSearchDirectory($OriginalDirectory)
$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($AssemblyPath))
$reader=[Mono.Cecil.ReaderParameters]::new();$reader.AssemblyResolver=$resolver;$reader.InMemory=$true
$source=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($AssemblyPath,$reader)
$modules=@{}
$wanted=@(__OWNERS__)
foreach($name in @(__IMAGES__)) {
    $assembly=[Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $OriginalDirectory $name),$reader)
    foreach($type in $assembly.MainModule.GetTypes()) {
        if($type.FullName -notin $wanted) {continue}
        if($modules.ContainsKey($type.FullName)) {throw 'Original API type owner ambiguous across images'}
        $modules[$type.FullName]=@{type=$type;image=$name}
    }
}
function LogicalToken($value) {
    $a=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'})
    if($a.Count -ne 1) {throw 'Original API logical token absent/ambiguous'}
    $f=@($a[0].Fields | Where-Object Name -eq 'Token')
    if($f.Count -ne 1) {throw 'Original API logical token field absent/ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($f[0].Argument.Value,16))
}
function Element($method) {
    if($method -is [Mono.Cecil.GenericInstanceMethod]) {return $method.ElementMethod}
    return $method
}
function SignatureType($type) {
    if($type -is [Mono.Cecil.GenericParameter]) {
        $prefix=if($type.Type -eq [Mono.Cecil.GenericParameterType]::Method) {'!!'} else {'!'}
        return $prefix+[string]$type.Position
    }
    if($type -is [Mono.Cecil.GenericInstanceType]) {return $type.ElementType.FullName+'<'+(@($type.GenericArguments | ForEach-Object {SignatureType $_}) -join ',')+'>'}
    if($type -is [Mono.Cecil.ByReferenceType]) {return (SignatureType $type.ElementType)+'&'}
    if($type -is [Mono.Cecil.PointerType]) {return (SignatureType $type.ElementType)+'*'}
    if($type -is [Mono.Cecil.ArrayType]) {
        if(-not $type.IsVector) {throw 'Multidimensional required utility API type needs explicit representation'}
        return (SignatureType $type.ElementType)+'[]'
    }
    return $type.FullName
}
function Shape($method) {
    $m=Element $method
    return (@($m.Parameters | ForEach-Object {SignatureType $_.ParameterType}) -join ',')
}
function Generics($owner) {
    return ,@($owner.GenericParameters | ForEach-Object {[ordered]@{name=$_.Name;flags=[int]$_.Attributes;constraints=@($_.Constraints | ForEach-Object {$_.ConstraintType.FullName})}})
}
$ownerName='RenderStackStructure.Utils.RenderStackUtils'
$owners=@($source.MainModule.GetTypes() | Where-Object FullName -eq $ownerName)
if($owners.Count -ne 1 -or (LogicalToken $owners[0]) -ne '0x020002C2' -or $owners[0].Methods.Count -ne 22) {throw 'Actual utility declaration owner/token/count differs'}
$found=@{}
foreach($method in $owners[0].Methods) {
    if(-not $method.HasBody) {continue}
    foreach($instruction in $method.Body.Instructions) {
        if($instruction.Operand -isnot [Mono.Cecil.MethodReference]) {continue}
        $reference=Element $instruction.Operand;$owner=$reference.DeclaringType
        if($owner -is [Mono.Cecil.GenericInstanceType]) {$owner=$owner.ElementType}
        if($owner.FullName -eq $ownerName) {continue}
        if($owner.FullName -notin @(__OWNERS__)) {throw ('Unreviewed external utility API owner: '+$owner.FullName)}
        $shape=Shape $reference;$key=$owner.FullName+'::'+$reference.Name+'('+$shape+')'
        if($found.ContainsKey($key)) {$found[$key].requiredSourceCalls+=($method.FullName+' => '+$instruction.Operand.FullName);continue}
        if(-not $modules.ContainsKey($owner.FullName)) {throw ('Original required API owner absent: '+$key)}
        $original=@($modules[$owner.FullName].type.Methods | Where-Object {$_.Name -eq $reference.Name -and (Shape $_) -eq $shape -and (SignatureType $_.ReturnType) -eq (SignatureType $reference.ReturnType)})
        if($original.Count -ne 1) {throw ('Original required API absent/ambiguous: '+$key+' return='+$reference.ReturnType.FullName)}
        $m=$original[0]
        if(-not $m.IsPublic -or $m.HasThis -ne $reference.HasThis -or $m.GenericParameters.Count -ne $reference.GenericParameters.Count) {throw ('Required public API instance/generic arity differs: '+$key)}
        $found[$key]=[ordered]@{requiredSourceCalls=@($method.FullName+' => '+$instruction.Operand.FullName);requiredSignature=((SignatureType $reference.ReturnType)+' '+$owner.FullName+'::'+$reference.Name+'('+$shape+')');owner=$owner.FullName;image=$modules[$owner.FullName].image;
            originalToken=(LogicalToken $m);originalSignature=$m.FullName;hasThis=$m.HasThis;flags=[int]$m.Attributes;implementationFlags=[int]$m.ImplAttributes;
            declaringTypeFlags=[int]$m.DeclaringType.Attributes;declaringTypeGenericParameters=(Generics $m.DeclaringType);genericParameters=(Generics $m);
            returnType=$m.ReturnType.FullName;parameters=@($m.Parameters | ForEach-Object {[ordered]@{name=$_.Name;type=$_.ParameterType.FullName;flags=[int]$_.Attributes}})}
    }
}
$result=@{status='passed';requiredApisDerivedFromActualGameIL=$true;actualSourceOwner=$ownerName;actualSourceOwnerMethodCount=$owners[0].Methods.Count;
    apis=@($found.GetEnumerator() | Sort-Object Name | ForEach-Object Value);
    genericReferenceRepresentation='Required member references normalize anonymous versus named generic parameters only by exact Type/Method kind and position. Original Cecil/native declaration names and constraints still compare exactly; raw source call signatures remain retained.';
    scope='All external calls in actual utility IL match independently inspected original public API declaration shapes. Source fixture implementations, engine/BCL internals and native/GPU behavior are not equated.'}
$lf=[string][char]10
[IO.File]::WriteAllText([IO.Path]::GetFullPath($OutputPath),($result | ConvertTo-Json -Depth 35).Replace(([string][char]13+$lf),$lf)+$lf,[Text.UTF8Encoding]::new($false))
Write-Output ('RENDER_UTILS_REQUIRED_API_OK methods='+$found.Count)
'''
    script=script.replace('__IMAGES__',','.join("'"+name+"'"for name in images)).replace('__OWNERS__',','.join("'"+name+"'"for name in sorted(EXTERNAL_API_OWNERS)))
    helper=out/'read-required-apis.ps1';helper.write_text(script,encoding='utf-8',newline='\n');helper_id=identity(helper);target=out/'required-apis.json'
    result=subprocess.run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(cecil),'-AssemblyPath',str(assembly_path),'-OriginalDirectory',str(original),'-OutputPath',str(target)],cwd=ROOT,capture_output=True,text=True,timeout=180)
    (out/'required-apis.log').write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Actual utility public API inspection failed:\n'+result.stdout+result.stderr)
    bindings=guard_required_apis(native,target)
    for row in before+[helper_id]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('API inspection input changed: '+row['path'])
    return {**bindings,'nativeEvidence':native_id,'reader':helper_id,'inputs':before}


def validate_fragments(bodies, external_entries=()):
    """Fail closed if a retained method is missing a local code edge."""
    groups = {}
    for body in bodies:
        group = groups.setdefault(body['ownerEntryVA'], {})
        for instruction in body['instructions']:
            address = instruction['address']
            if address in group:
                raise ValueError(f'overlapping native fragment ownership at {address:X}')
            group[address] = instruction
    for owner, instructions in groups.items():
        if int(owner, 16) not in instructions:
            raise ValueError('native owner entry absent from retained fragments')
        for instruction in instructions.values():
            flow = instruction['flow']
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] not in instructions and not (flow=='UnconditionalBranch' and instruction['nearTarget'] in external_entries):
                raise ValueError(f'unresolved local native branch at {instruction["address"]:X}')
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):
                following = instruction['address'] + instruction['length']
                if following not in instructions:
                    raise ValueError(f'unresolved native fallthrough at {instruction["address"]:X}')


def bind_icall_caches(bodies,icalls):
    """Bind selected keys through exact resolver, cache and register-preserving dispatch paths."""
    keys={int(k['va'],16):k for k in icalls['keys']}
    gprs={'RAX','RBX','RCX','RDX','RSI','RDI','R8','R9','R10','R11','R12','R13','R14','R15','RBP'}
    subregs={'EAX':'RAX','AX':'RAX','AL':'RAX','AH':'RAX','EBX':'RBX','BX':'RBX','BL':'RBX','BH':'RBX',
        'ECX':'RCX','CX':'RCX','CL':'RCX','CH':'RCX','EDX':'RDX','DX':'RDX','DL':'RDX','DH':'RDX',
        'ESI':'RSI','SI':'RSI','SIL':'RSI','EDI':'RDI','DI':'RDI','DIL':'RDI','EBP':'RBP','BP':'RBP','BPL':'RBP',
        **{r+suffix:r for r in gprs if r.startswith('R')and r[1:].isdigit()for suffix in ['D','W','L']}}
    def lookups(regions,owned):
        groups={}
        for region in regions:
            owner=region['ownerEntryVA']if owned else region.get('ownerEntryVA',region['va'])
            code=groups.setdefault(owner,{})
            for i in region['instructions']:code[i['address']]=i
        found={}
        for owner,code in groups.items():
            instructions=[code[a]for a in sorted(code)]
            for index,i in enumerate(instructions):
                if i.get('nearTarget')!=0x1805DD390:continue
                previous=instructions[index-1]
                if not owned and previous['mnemonic']=='Lea'and previous.get('op0Register')=='RCX'and previous.get('memoryAddress')not in keys:continue
                if previous['mnemonic']!='Lea'or previous.get('op0Register')!='RCX'or previous.get('memoryAddress')not in keys:
                    raise ValueError('Selected ICALL resolver key differs')
                aliases={'RAX'};cursor=i['address']+i['length'];copies=[]
                test=code.get(cursor)
                for _ in range(4):
                    if not test or test['mnemonic']!='Mov'or test.get('op0Register')not in gprs or test.get('op1Register')not in aliases:break
                    aliases.add(test['op0Register']);copies.append(test['address']);cursor+=test['length'];test=code.get(cursor)
                if not test or test['text']!='test rax,rax':raise ValueError('Resolved pointer null check differs')
                branch=code.get(test['address']+test['length'])
                if not branch or branch['mnemonic']!='Je':raise ValueError('Resolver failure branch differs')
                cursor=branch['address']+branch['length'];jumps=[]
                for _ in range(8):
                    store=code.get(cursor)
                    if store and store['flow']=='UnconditionalBranch':jumps.append(store['address']);cursor=store['nearTarget'];continue
                    break
                if not store or store['mnemonic']!='Mov'or store.get('op0Kind')!='Memory'or store.get('op1Register')!='RAX'or'memoryAddress'not in store:
                    raise ValueError('Resolved pointer cache store differs')
                cache=store['memoryAddress']
                loads=[n for n in instructions[max(0,index-64):index]if n['mnemonic']=='Mov'and n.get('op0Register')in gprs and n.get('op1Kind')=='Memory'and n.get('memoryAddress')==cache]
                if not loads:raise ValueError('Exact selected cache load absent')
                load=loads[-1];cache_reg=load['op0Register'];cursor=load['address']+load['length']
                for _ in range(40):
                    cached_test=code.get(cursor)
                    if cached_test and cached_test['text']=='test '+cache_reg.lower()+','+cache_reg.lower():break
                    destination=subregs.get(cached_test.get('op0Register'),cached_test.get('op0Register'))if cached_test else None
                    if not cached_test or cached_test['flow']!='Next'or destination==cache_reg:raise ValueError('Cache pointer clobbered before its null test')
                    cursor+=cached_test['length']
                bypass=code.get(cached_test['address']+cached_test['length'])if cached_test else None
                if not cached_test or cached_test['text']!='test '+cache_reg.lower()+','+cache_reg.lower()or not bypass or bypass['mnemonic']!='Jne':
                    raise ValueError('Exact cached nonnull branch differs')
                def dispatch(address,registers):
                    seen=set();registers=set(registers)
                    for _ in range(64):
                        if address in seen or address not in code:raise ValueError('Selected dispatch path does not close')
                        seen.add(address);n=code[address]
                        if n['flow']in('IndirectCall','IndirectBranch'):
                            if n.get('op0Register')not in registers:raise ValueError('Dispatch is not the selected function pointer')
                            return n
                        if n['flow']=='UnconditionalBranch':address=n['nearTarget'];continue
                        if n['flow']!='Next':raise ValueError('Nonlinear selected dispatch path')
                        dest=n.get('op0Register');full=subregs.get(dest,dest)
                        if n['mnemonic']=='Mov'and dest in gprs and n.get('op1Register')in registers:registers.add(dest)
                        elif n['mnemonic']not in('Test','Cmp')and full in registers:registers.remove(full)
                        if not registers:raise ValueError('Selected pointer aliases all clobbered')
                        address+=n['length']
                    raise ValueError('Selected dispatch path exceeds bound')
                resolved=dispatch(store['address']+store['length'],aliases);cached=dispatch(bypass['nearTarget'],{cache_reg})
                if(resolved['address'],resolved.get('op0Register'))!=(cached['address'],cached.get('op0Register')):raise ValueError('Cached/resolved dispatch identities differ')
                found.setdefault(previous['memoryAddress'],[]).append({'ownerEntryVA':owner,'lookupVA':f"0x{previous['address']:X}",
                    'resolverCallVA':f"0x{i['address']:X}",'cacheVA':f'0x{cache:X}','cacheLoadVA':f"0x{load['address']:X}",'cacheRegister':cache_reg,
                    'cacheBypassBranchVA':f"0x{bypass['address']:X}",'cacheStorePathJumps':[f'0x{x:X}'for x in jumps],
                    'resolvedPointerCopies':[f'0x{x:X}'for x in copies],'cacheStoreVA':f"0x{store['address']:X}",
                    'dispatchVA':f"0x{resolved['address']:X}",'dispatchRegister':resolved['op0Register']})
        return found
    callers=lookups(bodies,True);wrappers=lookups(icalls['nativeWrapperRegions'],False);result=[]
    for va,key in keys.items():
        if va not in callers or va not in wrappers:raise ValueError('Selected ICALL key lacks caller/canonical-wrapper paths')
        a={r['cacheVA']for r in callers[va]};b={r['cacheVA']for r in wrappers[va]}
        if len(a)!=1 or a!=b:raise ValueError('Caller/wrapper cache identity differs')
        result.append({'lookupStringVA':f'0x{va:X}','matchedCacheVA':next(iter(a)),
            'selectedCallerLookupSites':callers[va],'registeredWrapperLookupSites':wrappers[va],
            'scope':'Exact selected key/resolver, same lazy cache publication, alias-preserving cached/resolved paths to identical indirect dispatch.'})
    return result


def collect_registrations(pe, contracts, registration, wanted_methods):
    specs = contracts.reg_fields["methodSpecs"]
    mappings = contracts.reg_fields["genericMethodTable"]
    pointers = registration["codeRegistrationCandidates"][0]["fields"]["genericMethodPointers"]
    spec_rows = [struct.unpack_from("<iii", pe.data, specs["offset"]+i*12) for i in range(specs["count"])]
    rows = []
    inst_field = contracts.reg_fields["genericInsts"]
    for i in range(mappings["count"]):
        spec, pointer_index, invoker, adjustor = struct.unpack_from("<iiii", pe.data, mappings["offset"]+i*16)
        if not 0 <= spec < len(spec_rows) or not -1 <= pointer_index < pointers["count"]:
            raise ValueError("generic registration index outside recorded bounds")
        if pointer_index < 0:
            continue
        method, class_inst, method_inst = spec_rows[spec]
        va = pe.q(pointers["fileOffset"]+pointer_index*8)
        if method not in wanted_methods:
            continue
        if not va:
            continue
        m = contracts.tables["methods"][method]
        owner = contracts.tables["typeDefinitions"][m["declaringType"]]
        item = dict(genericMappingIndex=i, methodSpecIndex=spec, methodDefinitionIndex=method,
                    declaringType=owner["name"], method=m["name"],
                    classInstIndex=class_inst, methodInstIndex=method_inst,
                    genericMethodPointerIndex=pointer_index, invokerIndex=invoker, adjustorIndex=adjustor,
                    nativeVA=f"0x{va:X}", nativeRVA=f"0x{va-pe.base:X}", nativeFileOffset=pe.offset(va),
                    pointerFileOffset=pointers['fileOffset']+pointer_index*8,
                    methodSpecFileOffset=specs['offset']+spec*12,
                    methodSpecBytesHex=pe.data[specs['offset']+spec*12:specs['offset']+(spec+1)*12].hex(),
                    genericMappingFileOffset=mappings['offset']+i*16,
                    genericMappingBytesHex=pe.data[mappings['offset']+i*16:mappings['offset']+(i+1)*16].hex())
        if method_inst >= 0:
            pointer = pe.q(inst_field['offset']+method_inst*8)
            instance = contracts.instances[pointer]
            item['methodArguments'] = [contracts.describe_type(t) for t in instance['typeIndices']]
        if class_inst >= 0:
            pointer = pe.q(inst_field["offset"]+class_inst*8)
            instance = contracts.instances[pointer]
            item["typeArguments"] = [contracts.describe_type(t) for t in instance["typeIndices"]]
        if method in wanted_methods:
            rows.append(item)
    return rows, []


def collect():
    binary=GAME/'GameAssembly.dll'
    metadata=GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat'
    registration=ROOT/'evidence/registration-feasibility.json'
    reg=json.loads(registration.read_text(encoding='utf-8-sig'))
    pe=StartupPE(binary)
    if hashlib.sha256(pe.data).hexdigest()!=reg['binary']['sha256'] or identity(metadata)['sha256']!=reg['metadata']['sha256']:
        raise ValueError('Original inputs differ from frozen registration')
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    kinds={int(v,16):n for n,v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)',header.read_text())}
    c=Contracts(pe,metadata.read_bytes(),reg,kinds)
    image=next(i for i in c.meta['images'] if i['name']=='RenderStack.dll')
    declarations=[]
    methods={}
    def enrich(contract):
        if 'genericParameterIndex'in contract:
            parameter=c.tables['genericParameters'][contract['genericParameterIndex']];contract['name']=parameter['name'];contract['genericParameterNumber']=parameter['num']
        for key in ['element','definition','declaringType']:
            if key in contract:enrich(contract[key])
        for child in contract.get('arguments',[]):enrich(child)
        return contract
    def generics(index):
        if index<0:return []
        container=c.tables['genericContainers'][index];section=c.meta['sections']['genericParameterConstraints'];width=c.meta['serializedIndexWidths']['typeIndex'];rows=[]
        for pi in range(container['genericParameterStart'],container['genericParameterStart']+container['type_argc']):
            parameter=c.tables['genericParameters'][pi];constraints=[]
            for j in range(parameter['constraintsStart'],parameter['constraintsStart']+parameter['constraintsCount']):
                position=section['offset']+j*width;ti=int.from_bytes(c.metadata[position:position+width],'little');constraints.append(enrich(c.describe_type(ti)))
            rows.append({'genericParameterIndex':pi,**parameter,'constraints':constraints})
        return rows
    for ti in range(image['typeStart'],image['typeStart']+image['typeCount']):
        t=c.tables['typeDefinitions'][ti]
        if t['token'] not in {0x020002C2,0x020002C3}:continue
        fields=[]
        for fi in range(max(t['fieldStart'],0),t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex'])})
        offsets=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8)
        for local,f in enumerate(fields):f['nativeOffset']=struct.unpack_from('<i',pe.data,pe.offset(offsets)+local*4)[0]
        defaults={row['fieldIndex']:row for row in c.tables['fieldDefaultValues']}
        section=c.meta['sections']['fieldAndParameterDefaultValueData'];data=c.metadata[section['offset']:section['offset']+section['size']]
        for f in fields:
            if f['fieldIndex'] in defaults:
                default=defaults[f['fieldIndex']];value,end=constant_value(data,default['dataIndex'],c.types[default['typeIndex']]['kind'])
                f['default']={**default,'value':value,'rawBytes':data[default['dataIndex']:end].hex(),'metadataFileOffset':section['offset']+default['dataIndex']}

        tm=[]
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            item={'methodIndex':mi,**m,'tokenHex':f"0x{m['token']:08X}",
                'returnTypeContract':enrich(c.describe_type(m['returnType'])),'genericParameters':generics(m['genericContainerIndex']),
                'genericContainer':c.tables['genericContainers'][m['genericContainerIndex']]if m['genericContainerIndex']>=0 else None,
                'parameters':[{**p,'typeContract':enrich(c.describe_type(p['typeIndex']))} for p in method_parameters(c.tables['parameters'],m)]}
            tm.append(item);methods[mi]=item
        properties=[]
        for pi in range(max(0,t['propertyStart']),t['propertyStart']+t['property_count']):
            prop=c.tables['properties'][pi]
            getter=c.tables['methods'][t['methodStart']+prop['get']] if prop['get']>=0 else None
            setter=c.tables['methods'][t['methodStart']+prop['set']] if prop['set']>=0 else None
            result_type=getter['returnType'] if getter else c.tables['parameters'][setter['parameterStart']+setter['parameterCount']-1]['typeIndex']
            properties.append({'propertyIndex':pi,**prop,'typeContract':c.describe_type(result_type),
                'getterToken':getter['token'] if getter else None,'setterToken':setter['token'] if setter else None})
        events=[]
        for ei in range(max(0,t['eventStart']),t['eventStart']+t['event_count']):
            event=c.tables['events'][ei];section=c.meta['sections']['events'];stride=section['size']//section['count']
            offset=section['offset']+ei*stride;raw=c.metadata[offset:offset+stride]
            accessors={role+'Token':c.tables['methods'][t['methodStart']+event[key]]['token']if event[key]>=0 else None
                for role,key in [('adder','add'),('remover','remove'),('raiser','raise')]}
            events.append({'eventIndex':ei,**event,'typeContract':c.describe_type(event['typeIndex']),**accessors,
                'metadataFileOffset':offset,'rawBytes':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
                'eventFlagsStoredInMetadata':False})
        interface_section=c.meta['sections']['interfaces'];width=c.meta['serializedIndexWidths']['typeIndex']
        interface_types=[c.describe_type(int.from_bytes(c.metadata[interface_section['offset']+i*width:interface_section['offset']+(i+1)*width],'little'))
            for i in range(max(0,t['interfacesStart']),t['interfacesStart']+t['interfaces_count'])]
        pointer_offset=c.reg_fields['fieldOffsets']['offset']+ti*8
        offset_raw=pe.data[pe.offset(offsets):pe.offset(offsets)+len(fields)*4] if fields else b''
        offset_evidence={'va':f'0x{offsets:X}','fileOffset':pe.offset(offsets) if fields else 0,
            'bytesHex':offset_raw.hex(),'sha256':hashlib.sha256(offset_raw).hexdigest(),
            'registrationPointerFileOffset':pointer_offset,'registrationPointerBytesHex':pe.data[pointer_offset:pointer_offset+8].hex()}
        declarations.append({'typeDefinitionIndex':ti,**t,'fields':fields,'methods':tm,'properties':properties,'events':events,
            'parentTypeContract':c.describe_type(t['parentIndex'])if t['parentIndex']>=0 else None,
            'declaringTypeContract':c.describe_type(t['declaringTypeIndex'])if t['declaringTypeIndex']>=0 else None,
            'interfaceTypeContracts':interface_types,'fieldOffsetTableEvidence':offset_evidence})
    parameter_owners={pi:m for m in methods.values()for pi in range(m['parameterStart'],m['parameterStart']+m['parameterCount'])}
    default_section=c.meta['sections']['fieldAndParameterDefaultValueData']
    default_data=c.metadata[default_section['offset']:default_section['offset']+default_section['size']]
    parameter_defaults=[]
    for row in c.tables['parameterDefaultValues']:
        if row['parameterIndex'] not in parameter_owners:continue
        m=parameter_owners[row['parameterIndex']];p=c.tables['parameters'][row['parameterIndex']]
        if row['dataIndex']<0:
            value,end=None,row['dataIndex']
        else:
            value,end=constant_value(default_data,row['dataIndex'],c.types[row['typeIndex']]['kind'])
        parameter_defaults.append({**row,'originalMethodToken':f"0x{m['token']:08X}",'parameter':p['name'],
            'originalParameterToken':f"0x{p['token']:08X}",'parameterType':c.describe_type(p['typeIndex']),
            'constantType':c.describe_type(row['typeIndex']),'value':value,
            'metadataFileOffset':None if row['dataIndex']<0 else default_section['offset']+row['dataIndex'],
            'rawBytes':'' if row['dataIndex']<0 else default_data[row['dataIndex']:end].hex(),
            'defaultDataStorage':'metadata null sentinel; no data bytes' if row['dataIndex']<0 else 'fieldAndParameterDefaultValueData'})
    mappings,_=collect_registrations(pe,c,reg,set(methods))
    groups={}
    for m in mappings:
        groups.setdefault(int(m['nativeVA'],16),[]).append(m)
    # Bind every concrete selected declaration through its original module slot.
    module=c.modules['RenderStack.dll']
    for mi,m in methods.items():
        slot=m['token']&0xffffff
        off=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+(slot-1)*8
        va=pe.q(off)
        if va:
            groups.setdefault(va,[]).append({'methodDefinitionIndex':mi,'method':m['name'],'nativeVA':f'0x{va:X}',
                'nativeRVA':f'0x{va-pe.base:X}','source':'module method pointer','pointerFileOffset':off})
    external_entries=set()
    for mod in c.modules.values():
        if not mod['methodPointerCount']:continue
        po=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)
        external_entries.update(pe.q(po+i*8)for i in range(mod['methodPointerCount']))
    generic_pointers=reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    external_entries.update(pe.q(generic_pointers['fileOffset']+i*8)for i in range(generic_pointers['count']))
    external_entries-=set(groups);external_entries.discard(0)
    out=ROOT/'out/renderstack-render_utils/native'
    out.mkdir(parents=True,exist_ok=True)
    # Decode containers once; retain each entry's reachable instruction graph.
    # Compiler-folded cold fragments may be shared by several entry points.
    ranges={}
    def add_container(address):
        f=pe.function(address)
        if f is None:
            offset=pe.offset(address,4096)
            padding=pe.data[offset:offset+4096].find(b'\xcc\xcc')
            if padding<0:raise ValueError(f'no bounded non-unwind code at {address:X}')
            f=(address,address+padding,0)
        if f[0] not in ranges:ranges[f[0]]=f;return True
        return False
    for seed in groups:add_container(seed)
    for round_index in range(32):
        decoded,path,helper=decode(pe,list(ranges.values()),out,GAME/'BepInEx/core/Iced.dll')
        all_instructions={}
        for job in decoded:
            for instruction in job['instructions']:
                prior=all_instructions.setdefault(instruction['address'],instruction)
                if prior!=instruction:raise ValueError('conflicting overlapping native decoding')
        missing=set();reachable={}
        for seed in groups:
            pending=[seed];seen=set()
            while pending:
                address=pending.pop()
                if address in seen:continue
                instruction=all_instructions.get(address)
                if instruction is None:
                    missing.add(address);continue
                seen.add(address);flow=instruction['flow']
                if flow=='ConditionalBranch':pending.append(instruction['nearTarget'])
                if flow=='UnconditionalBranch':
                    target=instruction['nearTarget']
                    if target not in external_entries:pending.append(target)
                elif flow not in ('Return','IndirectBranch','Interrupt','Exception') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):
                    pending.append(address+instruction['length'])
            reachable[seed]=seen
        if not missing:break
        if len(ranges)>1024:raise ValueError('native fragment graph exceeds 1024 containers')
        if not any([add_container(target) for target in sorted(missing)]):
            raise ValueError('native graph target is not on a decoded instruction boundary')
    else:raise ValueError('native graph did not close within 32 rounds')
    bodies=[]
    for seed,seen in reachable.items():
        addresses=sorted(seen);runs=[]
        for address in addresses:
            if not runs or address!=runs[-1][-1]+all_instructions[runs[-1][-1]]['length']:runs.append([])
            runs[-1].append(address)
        for run in runs:
            begin=run[0];end=run[-1]+all_instructions[run[-1]]['length'];offset=pe.offset(begin,end-begin)
            bodies.append({'va':f'0x{begin:X}','rva':f'0x{begin-pe.base:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
                'bytesHex':pe.data[offset:offset+end-begin].hex(),'sha256':hashlib.sha256(pe.data[offset:offset+end-begin]).hexdigest(),
                'ownerEntryVA':f'0x{seed:X}','mappings':groups[seed],'instructions':[all_instructions[a] for a in run]})
    validate_fragments(bodies,external_entries)
    main_decoder=identity(helper)
    retained=out/'bodies.json'
    retained.write_text(json.dumps(bodies,indent=2)+'\n',encoding='utf-8',newline='\n')
    called={i['nearTarget'] for b in bodies for i in b['instructions'] if i['flow'] in ('Call','UnconditionalBranch')}
    call_bindings=[]
    for image_row in c.meta['images']:
        mod=c.modules.get(image_row['name'])
        if not mod or not mod['methodPointerCount']:continue
        pointer_offset=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)
        for ti in range(image_row['typeStart'],image_row['typeStart']+image_row['typeCount']):
            t=c.tables['typeDefinitions'][ti]
            for mi in range(max(0,t['methodStart']),t['methodStart']+t['method_count']):
                m=c.tables['methods'][mi]
                slot=(m['token']&0xffffff)-1
                if not 0<=slot<mod['methodPointerCount']:continue
                va=pe.q(pointer_offset+slot*8)
                if va in called:
                    call_bindings.append({'va':f'0x{va:X}','rva':f'0x{va-pe.base:X}','image':image_row['name'],
                        'type':t['namespace']+'.'+t['name'],'method':m['name'],'methodIndex':mi,
                        'originalToken':f"0x{m['token']:08X}",'pointerFileOffset':pointer_offset+slot*8,
                        'parameters':[{**p,'typeContract':enrich(c.describe_type(p['typeIndex']))} for p in method_parameters(c.tables['parameters'],m)]})
    specs_field=c.reg_fields['methodSpecs'];map_field=c.reg_fields['genericMethodTable']
    pointers=reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    def arguments(index):
        if index<0:return []
        instance=c.instances[pe.q(c.reg_fields['genericInsts']['offset']+index*8)]
        return [c.describe_type(i) for i in instance['typeIndices']]
    def describe_method(mi):
        m=c.tables['methods'][mi];owner=c.tables['typeDefinitions'][m['declaringType']]
        return {'methodIndex':mi,'type':owner['name'],'namespace':owner['namespace'],'method':m['name'],
            'image':c.meta['images'][owner['imageIndex']]['name']}
    generic_helpers=[]
    for i in range(map_field['count']):
        spec,pi,invoker,adjustor=struct.unpack_from('<iiii',pe.data,map_field['offset']+i*16)
        if pi<0:continue
        va=pe.q(pointers['fileOffset']+pi*8)
        if va not in called:continue
        mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+spec*12)
        generic_helpers.append({'va':f'0x{va:X}','rva':f'0x{va-pe.base:X}',**describe_method(mi),
            'methodSpecIndex':spec,'classArguments':arguments(ci),'methodArguments':arguments(mii),
            'pointerFileOffset':pointers['fileOffset']+pi*8,
            'methodSpecFileOffset':specs_field['offset']+spec*12,'methodSpecBytesHex':pe.data[specs_field['offset']+spec*12:specs_field['offset']+(spec+1)*12].hex(),
            'genericMappingFileOffset':map_field['offset']+i*16,'genericMappingBytesHex':pe.data[map_field['offset']+i*16:map_field['offset']+(i+1)*16].hex()})
    usages={}
    for b in bodies:
        for instruction in b['instructions']:
            for match in re.finditer(r'\[([0-9A-Fa-f]{9})h\]',instruction['text']):
                va=int(match.group(1),16)
                try:encoded=pe.q(pe.offset(va))
                except ValueError:continue
                kind=(encoded>>29)&7;index=(encoded&0x1fffffff)>>1
                if encoded>>32 or not encoded&1 or kind not in range(1,8):continue
                usage_offset=pe.offset(va,8);usage_raw=pe.data[usage_offset:usage_offset+8]
                row={'va':f'0x{va:X}','encoded':f'0x{encoded:X}','kind':kind,'index':index,
                    'fileOffset':usage_offset,'bytesHex':usage_raw.hex(),'sha256':hashlib.sha256(usage_raw).hexdigest()}
                try:
                    if kind in (1,2):row['type']=c.describe_type(index)
                    elif kind==3:row['method']=describe_method(index)
                    elif kind==5:
                        table=c.meta['sections']['stringLiterals'];data=c.meta['sections']['stringLiteralData']
                        a,z=struct.unpack_from('<II',c.metadata,table['offset']+index*4)
                        if not 0<=a<=z<=data['size']:continue
                        row['literal']=c.metadata[data['offset']+a:data['offset']+z].decode('utf-8')
                    elif kind==6:
                        mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+index*12)
                        row['method']=describe_method(mi);row['classArguments']=arguments(ci);row['methodArguments']=arguments(mii)
                    elif kind==7:row['fieldRva']=field_rva(pe,c,index)
                    else:row['fieldRef']=c.tables['fieldRefs'][index]
                except (IndexError,KeyError,UnicodeDecodeError,struct.error):continue
                row['referenceSites']=usages.get(va,{}).get('referenceSites',[])+[{'ownerEntryVA':b['ownerEntryVA'],'instructionVA':f"0x{instruction['address']:X}",'instruction':instruction['text']}]
                usages[va]=row
    if {r['index']for r in usages.values()if r['kind']==7}!={242,245}:raise ValueError('Exact utility mesh FieldRva data inventory differs')
    binding_path=out/'call-bindings.json'
    binding_path.write_text(json.dumps({'direct':call_bindings,'generic':generic_helpers,'usages':list(usages.values())},indent=2)+'\n',encoding='utf-8',newline='\n')
    compact_calls={}
    for row in call_bindings+generic_helpers:
        bucket=compact_calls.setdefault(row['va'],{'va':row['va'],'rva':row['rva'],'candidates':{}})
        item=bucket['candidates'].setdefault(row['methodIndex'],{k:row[k] for k in ['methodIndex','type','method','image']})
        item['mappingCount']=item.get('mappingCount',0)+1
    for row in compact_calls.values():row['candidates']=list(row['candidates'].values())
    # Bind runtime generic-context slots to their original metadata declarations.
    module_offset=pe.offset(int(module['va'],16),96)
    range_count=pe.q(module_offset+64);range_offset=pe.offset(pe.q(module_offset+72),range_count*12)
    definition_count=pe.q(module_offset+80);definition_offset=pe.offset(pe.q(module_offset+88),definition_count*16)
    generic_contexts=[]
    for ri in range(range_count):
        token,start,count=struct.unpack_from('<Iii',pe.data,range_offset+ri*12)
        if token not in ({t['token'] for t in declarations}|{m['token'] for m in methods.values()}):continue
        entries=[]
        for slot in range(count):
            kind,data_va=struct.unpack_from('<I4xQ',pe.data,definition_offset+(start+slot)*16)
            index=struct.unpack_from('<i',pe.data,pe.offset(data_va,4))[0]
            entry_offset=definition_offset+(start+slot)*16;entry_raw=pe.data[entry_offset:entry_offset+16]
            entry={'slot':slot,'kind':kind,'index':index,'definitionFileOffset':entry_offset,'definitionBytesHex':entry_raw.hex(),'sha256':hashlib.sha256(entry_raw).hexdigest()}
            if kind in (1,2,4):entry['type']=c.describe_type(index)
            elif kind==3:
                mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+index*12)
                entry['method']=describe_method(mi);entry['classArguments']=arguments(ci);entry['methodArguments']=arguments(mii)
            entries.append(entry)
        generic_contexts.append({'originalToken':f'0x{token:08X}','rangeFileOffset':range_offset+ri*12,
            'rangeBytesHex':pe.data[range_offset+ri*12:range_offset+(ri+1)*12].hex(),
            'moduleRangePointerFileOffset':module_offset+72,'moduleRangePointerBytesHex':pe.data[module_offset+72:module_offset+80].hex(),
            'moduleDefinitionPointerFileOffset':module_offset+88,'moduleDefinitionPointerBytesHex':pe.data[module_offset+88:module_offset+96].hex(),'entries':entries})
    constants=[]
    seen_data=set()
    for body in bodies:
        for instruction in body['instructions']:
            address=instruction.get('memoryAddress')
            if not address or address in seen_data or instruction['mnemonic'] not in {'Movss','Mulss','Divss','Addss','Subss','Minss','Maxss','Comiss','Ucomiss'}: continue
            offset=pe.offset(address,4);raw=pe.data[offset:offset+4]
            seen_data.add(address)
            constants.append({'label':'Original RIP-relative scalar read; literal/global role reviewed per caller','va':f'0x{address:X}','fileOffset':offset,
                'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'float32Values':list(struct.unpack('<f',raw)),
                'referenceVA':f"0x{instruction['address']:X}",'ownerEntryVA':body['ownerEntryVA'],'instruction':instruction['text']})
    enum_literals=[]
    defaults={row['fieldIndex']:row for row in c.tables['fieldDefaultValues']}
    for t in c.tables['typeDefinitions']:
        if t['name'] not in {'RenderBufferLoadAction','RenderBufferStoreAction','RenderTextureSubElement','MeshTopology','MeshUpdateFlags','HideFlags','CommandBufferExecutionFlags','RTClearFlags','BuiltinRenderTextureType'} or not t['namespace'].startswith('UnityEngine'): continue
        values=[]
        for fi in range(t['fieldStart'],t['fieldStart']+t['field_count']):
            if fi not in defaults:continue
            f=c.tables['fields'][fi];row=defaults[fi];value,end=constant_value(default_data,row['dataIndex'],c.types[row['typeIndex']]['kind'])
            values.append({'name':f['name'],'fieldIndex':fi,'token':f"0x{f['token']:08X}",'value':value,
                'metadataFileOffset':default_section['offset']+row['dataIndex'],'rawBytes':default_data[row['dataIndex']:end].hex()})
        enum_literals.append({'name':t['namespace']+'.'+t['name'],'typeDefinitionIndex':c.tables['typeDefinitions'].index(t),'values':values})

    no_return_jobs,_,no_return_decoder=decode(pe,[pe.function(0x1805D3C70)],out/'no-return-helper',GAME/'BepInEx/core/Iced.dll')
    helper_instructions=no_return_jobs[0]['instructions']
    if helper_instructions[-1]['flow']!='Interrupt' or any(i['flow'] not in ('Next','Call','Interrupt') for i in helper_instructions):
        raise ValueError('exception helper no-normal-return proof changed')
    begin,end,_=pe.function(0x1805D3C70);offset=pe.offset(begin,end-begin)
    no_return_helper={'va':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':offset,'bytesHex':pe.data[offset:offset+end-begin].hex(),'sha256':hashlib.sha256(pe.data[offset:offset+end-begin]).hexdigest(),'instructions':helper_instructions,'scope':'Straight-line helper has no RET and ends in INT3; it cannot return normally. Exception semantics inferred from managed exception allocations at call sites.'}
    # Retain unregistered interface-dispatch helper bodies reached by this slice.
    # The specialized IUpscaler getter helper is included explicitly; none of
    # these compiler/runtime helpers is promoted as an original declaration.
    registered = {int(r['va'],16) for r in call_bindings+generic_helpers}
    wrapper_targets = sorted({i['nearTarget'] for b in bodies for i in b['instructions']
        if i['flow']=='Call' and (pe.base < i['nearTarget'] < pe.base+0x500000 or i['nearTarget']==0x180548900) and i['nearTarget'] not in registered})
    support_ranges = {}
    def add_support(address):
        region=pe.function(address)
        if not region:
            offset=pe.offset(address,4096);padding=pe.data[offset:offset+4096].find(b'\xcc\xcc')
            if padding<0:raise ValueError('unregistered support body lacks bound')
            region=(address,address+padding,0)
        if region[0] not in support_ranges:support_ranges[region[0]]=region;return True
        return False
    for target in wrapper_targets:add_support(target)
    for _ in range(32):
        jobs,_,support_helper=decode(pe,list(support_ranges.values()),out/'support',GAME/'BepInEx/core/Iced.dll')
        code={i['address']:i for b in jobs for i in b['instructions']}
        missing=set();support_seen={}
        for target in wrapper_targets:
            pending=[target];seen=set()
            while pending:
                address=pending.pop()
                if address in seen:continue
                instruction=code.get(address)
                if instruction is None:missing.add(address);continue
                seen.add(address);flow=instruction['flow']
                if flow in ('ConditionalBranch','UnconditionalBranch'):pending.append(instruction['nearTarget'])
                if flow not in ('Return','IndirectBranch','UnconditionalBranch','Interrupt','Exception') and not (flow=='Call' and instruction['nearTarget']==0x1805D3C70):pending.append(address+instruction['length'])
            support_seen[target]=seen
        if not missing:break
        if not any([add_support(address) for address in missing]):raise ValueError('support graph is not instruction aligned')
    else:raise ValueError('support graph did not close')
    support_bodies=[]
    for owner,seen in support_seen.items():
        runs=[]
        for address in sorted(seen):
            if not runs or address!=runs[-1][-1]+code[runs[-1][-1]]['length']:runs.append([])
            runs[-1].append(address)
        for addresses in runs:
            begin=addresses[0];end=addresses[-1]+code[addresses[-1]]['length'];offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
            support_bodies.append({'ownerEntryVA':f'0x{owner:X}','va':f'0x{begin:X}','endExclusive':f'0x{end:X}',
                'fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
                'instructions':[code[a] for a in addresses],
                'callerEntries':sorted({b['ownerEntryVA'] for b in bodies if any(i.get('nearTarget')==owner and i['flow']=='Call' for i in b['instructions'])}),
                'scope':'Unregistered interface-dispatch helper; interpreted by retained complete code, original caller interface/type metadata and dispatch slot. No independent method promotion.'})
    validate_fragments(support_bodies)
    support_path=out/'support-bodies.json';support_path.write_text(json.dumps(support_bodies,indent=2)+'\n',encoding='utf-8',newline='\n')
    icalls=collect_icall_wrappers(pe,c,bodies,out/'engine-wrappers',GAME/'BepInEx/core/Iced.dll')
    close_icall_wrapper_regions(pe,icalls,out/'closed-engine-wrappers',GAME/'BepInEx/core/Iced.dll')
    if {int(key['va'],16)for key in icalls['keys']}!=set(CANONICAL_ICALLS):raise ValueError('Exact utility engine ICALL key inventory differs')
    for key in icalls['keys']:
        expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex']):(w,m)for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if len(matches)!=1:raise ValueError('Canonical utility engine wrapper absent/ambiguous')
        wrapper,method=next(iter(matches.values()));key['canonicalOriginalApi']=method;key['canonicalWrapperEntryVA']=wrapper['registeredEntryVA']
        key['candidateScope']='Only this exact original registered API declaration binds the opaque engine key; other containing-region candidates remain explicit.'
    icall_caches=bind_icall_caches(bodies,icalls)
    for key in icalls['keys']:
        cache=next(r for r in icall_caches if r['lookupStringVA']==key['va'])
        if key['canonicalWrapperEntryVA']not in{r['ownerEntryVA']for r in cache['registeredWrapperLookupSites']}:raise ValueError('Canonical utility wrapper lacks exact resolver/cache/dispatch closure')
    containers=[]
    for begin,(va,end,unwind)in ranges.items():
        record={'va':f'0x{va:X}','endExclusive':f'0x{end:X}','unwindVA':f'0x{unwind:X}'}
        if unwind:
            off=pe.offset(unwind,4);version_flags,prolog,count,frame=pe.data[off:off+4];flags=version_flags>>3
            tail=4+((count+1)&~1)*2;size=tail+(12 if flags&4 else 4 if flags&3 else 0)
            record.update(unwindFlags=flags,unwindFileOffset=off,unwindBytesHex=pe.data[off:off+size].hex())
            if flags&3:record['languageSpecificHandlerDataDecoded']=False
        containers.append(record)
    exception_contracts=[];exception_bodies=[]
    for container in containers:
        if container.get('unwindFlags',0)&3:
            entry=int(container['va'],16)
            retained_eh,contract=collect_cleanup_dependencies(pe,entry,out/('eh-'+f'{entry:X}'),GAME/'BepInEx/core/Iced.dll')
            exception_contracts.append(contract);exception_bodies.extend(retained_eh)
    eh_path=out/'exception-bodies.json';eh_path.write_text(json.dumps(exception_bodies,indent=2)+'\n',encoding='utf-8',newline='\n')
    external_apis=collect_external_apis(pe,c,enrich,generics)
    matrix_boundaries=collect_matrix_boundaries(pe,c,external_apis,out/'matrix-boundaries',GAME/'BepInEx/core/Iced.dll')
    report={'schemaVersion':1,'scope':'RenderStack render_utils and direct-helper declarations with complete registered native CFGs, engine ICALL identities, defaults and unwind context; no execution.',
        'binary':identity(binary),'metadata':identity(metadata),'registration':identity(registration),
        'readerInputs':[identity(Path(__file__)),identity(header),identity(header.parent/'vm/GlobalMetadata.cpp'),
            identity(header.parent/'il2cpp-class-internals.h'),identity(header.parent/'il2cpp-metadata.h'),main_decoder,
            identity(GAME/'BepInEx/core/Iced.dll'),identity(support_helper),identity(no_return_decoder),icalls['decoder'],icalls['completeWrapperDecoder']]+[identity(ROOT/'tools'/name) for name in [
                'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py',
                'inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','inspect_renderstack_constant_buffer_dependencies.py',
                'inspect_renderstack_camera_resources_dependencies.py','inspect_renderstack_render_utils_eh.py']]+matrix_boundaries['decoderInputs'],
        'assemblyImage':image,'assemblyIdentity':c.assembly_identity(image),'declarations':declarations,'parameterDefaults':parameter_defaults,'externalApiContracts':external_apis,'matrixBoundaries':matrix_boundaries,
        'nativeBodies':[{k:v for k,v in b.items() if k not in {'bytesHex','instructions','mappings'}}|{
            'methodIndices':sorted({m['methodDefinitionIndex'] for m in b['mappings']}),'mappingCount':len(b['mappings'])} for b in bodies],
        'retainedNativeAnalysis':identity(retained),
        'managedCallCandidates':list(compact_calls.values()),
        'retainedCallBindings':identity(binding_path),
        'retainedSupportAnalysis':identity(support_path),'unregisteredCallWrappers':[f'0x{x:X}'for x in wrapper_targets],
        'internalCallBindings':icalls,'internalCallCacheBindings':icall_caches,'nativeContainers':containers,'externalTailTransfers':[{'ownerEntryVA':b['ownerEntryVA'],'siteVA':f"0x{i['address']:X}",'targetVA':f"0x{i['nearTarget']:X}"}for b in bodies for i in b['instructions']if i['flow']=='UnconditionalBranch'and i['nearTarget']in external_entries],
        'noNormalReturnHelper':no_return_helper,'metadataUsageSlots':list(usages.values()),'fieldRvaBlobs':[r for r in usages.values()if r['kind']==7],
        'genericContexts':generic_contexts,'selectedDataConstants':constants,'exceptionContracts':exception_contracts,'retainedExceptionAnalysis':identity(eh_path),'engineEnumLiterals':enum_literals,
        'fragmentValidation':'Every local branch and normal fallthrough resolves per registered entry. Bound external module-entry unconditional tails terminate at the external API boundary; registered target candidates are retained separately.',
        'tailCallTargets':sorted({f"0x{i['nearTarget']:X}" for b in bodies for i in b['instructions'] if i['flow']=='UnconditionalBranch' and i['nearTarget'] not in {n['address'] for fragment in bodies if fragment['ownerEntryVA']==b['ownerEntryVA'] for n in fragment['instructions']}}),
        'status':'static native inventory decoded; behavioral source validation is separate in renderstack-render_utils-recovery.json',
        'summary':{'types':len(declarations),'methods':len(methods),'fields':sum(len(t['fields']) for t in declarations),
            'genericMappings':len(mappings),'nativeEntryBodies':len(groups),'nativeFragmentRanges':len(bodies)}}
    (ROOT/'evidence/renderstack-render_utils-native.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps(report['summary']))
    return report


if __name__=='__main__':collect()
