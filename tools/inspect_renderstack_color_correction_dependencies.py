"""Original SDK/game call contracts for color correction; no runtime execution."""
import hashlib
import json
from pathlib import Path
import struct
import subprocess
from inspect_runtime_startup import decode
from inspect_renderstack_camera_resources_dependencies import close_icall_wrapper_regions
from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
EXTERNAL_API_OWNERS={
'UnityEngine.Object','UnityEngine.Shader','UnityEngine.Material','UnityEngine.Texture','UnityEngine.Texture2D','UnityEngine.Texture3D','UnityEngine.AnimationCurve','UnityEngine.Mathf','UnityEngine.Color','UnityEngine.Vector4','UnityEngine.Debug','UnityEngine.Rendering.CommandBuffer','UnityEngine.Rendering.RenderTargetIdentifier',
'System.Object','System.Single','System.String','System.Action',
'RenderStackStructure.Core.VolumeValue`1','RenderStackStructure.Core.VolumeValue`1/Normalizer','RenderStackStructure.Data.ImageEffectProfile`1','RenderStackStructure.Data.ImageEffectProfileBase','RenderStackStructure.Utils.RenderStackUtils','RenderStackStructure.Core.ImageEffectContext',
}

def metadata_record(contracts,table,index):
    section=contracts.meta['sections'][table];size=section['size']//section['count'];offset=section['offset']+index*size;raw=contracts.metadata[offset:offset+size]
    return {'table':table,'index':index,'metadataFileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()}

def collect_external_apis(pe,contracts,enrich,generics):
    rows=[]
    for ti,owner in enumerate(contracts.tables['typeDefinitions']):
        name=api_type_name(enrich(contracts.describe_type(owner['byvalTypeIndex'])))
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
    """Bind every actual Color method-reference call to original SDK/game APIs."""
    path=Path(path);raw=path.read_bytes();input_id=identity(path)
    if hashlib.sha256(raw).hexdigest()!=input_id['sha256']:raise ValueError('Required API JSON changed during consumption')
    required=json.loads(raw.decode('utf-8-sig'))
    if required['status']!='passed'or required['requiredApisDerivedFromActualGameIL']is not True or required['actualSourceOwnerMethodCount']!=61 or required['actualSourceOwnerCount']!=13:
        raise ValueError('Actual-source required color-correction API inspection is incomplete')
    rows=required['apis'];bindings=[];seen=set()
    if len(rows)!=49:raise ValueError('Exact actual-source SDK/game required API inventory differs')
    if not rows:raise ValueError('Actual-source color-correction API inventory is empty')
    def generic_shape(g):return[{'name':p['name'],'flags':p['flags'],'constraints':[api_type_name(c)for c in p['constraints']]}for p in g]
    for row in rows:
        key=row['image'],int(row['originalToken'],16)
        if key in seen:raise ValueError('Duplicate independent original API token')
        seen.add(key)
        matches=[a for a in native['externalApiContracts']if(a['image'],a['token'])==key]
        if len(matches)!=1:raise ValueError('Independent SDK/game API original image/token binding absent or ambiguous')
        api=matches[0]
        signature=api_type_name(api['returnTypeContract'])+' '+api['owner']+'::'+api['name']+'('+','.join(api_type_name(p['typeContract'])for p in api['parameters'])+')'
        reference_signature=api_type_name(api['returnTypeContract'],True)+' '+api['owner']+'::'+api['name']+'('+','.join(api_type_name(p['typeContract'],True)for p in api['parameters'])+')'
        parameters=[{'name':p['name'],'type':api_type_name(p['typeContract']),'flags':int(p['typeContract']['attrs'],16)}for p in api['parameters']]
        if row['owner']!=api['owner']or row['originalSignature']!=signature or row['requiredSignature']!=reference_signature or row['returnType']!=api_type_name(api['returnTypeContract'])or row['flags']!=api['flags']or row['implementationFlags']!=api['iflags']or row['hasThis']!=not_static(api['flags'])or row['parameters']!=parameters or row['genericParameters']!=generic_shape(api['genericParameters'])or row['declaringTypeGenericParameters']!=generic_shape(api['declaringTypeGenericParameters'])or row['declaringTypeFlags']!=api['declaringTypeFlags'] or not row['requiredSourceCalls']or (api['flags']&7!=6 and (api['image'],api['token'],api['flags']&7)not in{('RenderStack.dll',0x060019D3,3),('RenderStack.dll',0x0600186C,4)}):
            raise ValueError('Original SDK/game API signature/owner/flags/constraints differs: '+row['originalSignature'])
        bindings.append({'image':row['image'],'originalToken':row['originalToken'],'methodIndex':api['methodIndex'],'signature':signature,'sourceCalls':row['requiredSourceCalls'],'nativeEntry':api.get('nativeEntry')})
    if identity(path)['sha256']!=input_id['sha256']:raise ValueError('Required API JSON changed during guard')
    return {'status':'passed','requiredApiCount':len(rows),'requiredApiEvidence':input_id,'bindings':bindings,
        'scope':'Every method reference in actual color-correction IL resolves to an independently inspected original SDK/game API with exact token/image/owner/signature/instance shape/type and method generic constraints. Engine/BCL/native implementations and fixture ABI/behavior equivalence are not claimed.'}


def not_static(flags):
    return not bool(flags&0x10)


def collect_required_apis(assembly_path,output_directory,native=None):
    """Read an already built focused verifier; do not build or execute it."""
    assembly_path=Path(assembly_path).resolve();out=Path(output_directory).resolve();out.mkdir(parents=True,exist_ok=True)
    report_path=ROOT/'evidence/renderstack-color-correction-native.json';native_id=identity(report_path)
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
        if(-not $type.IsVector) {throw 'Multidimensional required color-correction API type needs explicit representation'}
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
$selectedTokens=@(5,6,7,8,9,10,11,12,13,14,15,16,185) | ForEach-Object {('0x{0:X8}' -f (0x02000000 -bor $_))}
$owners=@($source.MainModule.GetTypes() | Where-Object {@($_.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'}).Count -eq 1} | Where-Object {(LogicalToken $_) -in $selectedTokens})
if($owners.Count -ne 13 -or @($owners | ForEach-Object Methods).Count -ne 61 -or @($owners | ForEach-Object {LogicalToken $_} | Select-Object -Unique).Count -ne 13) {throw 'Actual color declaration owner/token/count differs'}
$ownerNames=@($owners | ForEach-Object FullName)
$found=@{}
foreach($method in @($owners | ForEach-Object Methods)) {
    if(-not $method.HasBody) {continue}
    foreach($instruction in $method.Body.Instructions) {
        if($instruction.Operand -isnot [Mono.Cecil.MethodReference]) {continue}
        $reference=Element $instruction.Operand;$owner=$reference.DeclaringType
        if($owner -is [Mono.Cecil.GenericInstanceType]) {$owner=$owner.ElementType}
        if($owner.FullName -in $ownerNames) {continue}
        if($owner.FullName -notin @(__OWNERS__)) {throw ('Unreviewed external color-correction API owner: '+$owner.FullName)}
        $readonlyCurrent=$owner.FullName -eq 'RenderStackStructure.Core.VolumeValue`1' -and $reference.Name -eq 'get_Current'
        $requiredReturn=$reference.ReturnType
        if($readonlyCurrent) {
            if($requiredReturn -isnot [Mono.Cecil.RequiredModifierType] -or $requiredReturn.ModifierType.FullName -ne 'System.Runtime.InteropServices.InAttribute' -or $requiredReturn.ElementType -isnot [Mono.Cecil.ByReferenceType] -or (SignatureType $requiredReturn.ElementType) -ne '!0&') {throw 'Exact readonly Current modifier differs'}
            $requiredReturn=$requiredReturn.ElementType
        }
        $callerToken=if($method.Name -eq '.cctor') {
            $typeToken=LogicalToken $method.DeclaringType
            switch($typeToken) {'0x02000005' {'0x0600000C'} '0x02000009' {'0x0600001F'} '0x0200000D' {'0x0600002F'} default {throw 'Unbound implicit initializer API caller'}}
        } else {LogicalToken $method}
        $site=[ordered]@{callerOriginalToken=$callerToken;callerSignature=$method.FullName;ilOffset=[int]$instruction.Offset;callSignature=$instruction.Operand.FullName}
        $shape=Shape $reference;$key=$owner.FullName+'::'+$reference.Name+'('+$shape+')'
        if($found.ContainsKey($key)) {$found[$key].requiredSourceCalls+=$site;continue}
        if(-not $modules.ContainsKey($owner.FullName)) {throw ('Original required API owner absent: '+$key)}
        $original=@($modules[$owner.FullName].type.Methods | Where-Object {$_.Name -eq $reference.Name -and (Shape $_) -eq $shape -and (SignatureType $_.ReturnType) -eq (SignatureType $requiredReturn)})
        if($original.Count -ne 1) {throw ('Original required API absent/ambiguous: '+$key+' return='+$reference.ReturnType.FullName)}
        $m=$original[0]
        if($readonlyCurrent -and ((LogicalToken $m) -ne '0x060019C9' -or $m.ReturnType -isnot [Mono.Cecil.ByReferenceType] -or (SignatureType $m.ReturnType) -ne '!0&')) {throw 'Original readonly Current token/byref differs'}
        $access=[int]$m.Attributes -band 7
        $specialAccess=($modules[$owner.FullName].image -eq 'RenderStack.dll') -and (((LogicalToken $m) -eq '0x060019D3' -and $access -eq 3) -or ((LogicalToken $m) -eq '0x0600186C' -and $access -eq 4))
        if((-not $m.IsPublic -and -not $specialAccess) -or $m.HasThis -ne $reference.HasThis -or $m.GenericParameters.Count -ne $reference.GenericParameters.Count) {throw ('Required SDK/game API instance/generic arity differs: '+$key)}
        $found[$key]=[ordered]@{requiredSourceCalls=@($site);requiredSignature=((SignatureType $requiredReturn)+' '+$owner.FullName+'::'+$reference.Name+'('+$shape+')');owner=$owner.FullName;image=$modules[$owner.FullName].image;
            originalToken=(LogicalToken $m);originalSignature=$m.FullName;hasThis=$m.HasThis;flags=[int]$m.Attributes;implementationFlags=[int]$m.ImplAttributes;
            declaringTypeFlags=[int]$m.DeclaringType.Attributes;declaringTypeGenericParameters=(Generics $m.DeclaringType);genericParameters=(Generics $m);
            returnType=$m.ReturnType.FullName;parameters=@($m.Parameters | ForEach-Object {[ordered]@{name=$_.Name;type=$_.ParameterType.FullName;flags=[int]$_.Attributes}})}
    }
}
$result=[ordered]@{status='passed';requiredApisDerivedFromActualGameIL=$true;actualSourceOwnerCount=$owners.Count;actualSourceOwnerMethodCount=@($owners | ForEach-Object Methods).Count;
    apis=@($found.GetEnumerator() | Sort-Object Name | ForEach-Object Value);
    genericReferenceRepresentation='Required member references normalize anonymous versus named generic parameters only by exact Type/Method kind and position. Original Cecil/native declaration names and constraints still compare exactly; raw source call signatures remain retained.';
    scope='All external calls in actual color-correction IL match independently inspected original SDK/game API declaration shapes. Source fixture implementations, engine/BCL internals and native/GPU behavior are not equated.'}
$lf=[string][char]10
[IO.File]::WriteAllText([IO.Path]::GetFullPath($OutputPath),($result | ConvertTo-Json -Depth 35).Replace(([string][char]13+$lf),$lf)+$lf,[Text.UTF8Encoding]::new($false))
Write-Output ('RENDER_UTILS_REQUIRED_API_OK methods='+$found.Count)
'''
    script=script.replace('__IMAGES__',','.join("'"+name+"'"for name in images)).replace('__OWNERS__',','.join("'"+name+"'"for name in sorted(EXTERNAL_API_OWNERS)))
    helper=out/'read-required-apis.ps1';helper.write_text(script,encoding='utf-8',newline='\n');helper_id=identity(helper);target=out/'required-apis.json'
    result=subprocess.run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(cecil),'-AssemblyPath',str(assembly_path),'-OriginalDirectory',str(original),'-OutputPath',str(target)],cwd=ROOT,capture_output=True,text=True,timeout=180)
    (out/'required-apis.log').write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Actual color-correction SDK/game API inspection failed:\n'+result.stdout+result.stderr)
    bindings=guard_required_apis(native,target)
    for row in before+[helper_id]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('API inspection input changed: '+row['path'])
    return {**bindings,'nativeEvidence':native_id,'reader':helper_id,'inputs':before}


def collect_texture_constructors(pe,apis,output,iced):
    selected=[a for a in apis if a['methodIndex']in{151288,151290,151375,151376}]
    if len(selected)!=4:raise ValueError('Original Texture2D/3D constructor bridge declarations differ')
    regions=[];readers=[]
    for api in selected:
        entry=int(api['nativeEntry']['va'],16);region=pe.function(entry)
        if not region or region[0]!=entry:raise ValueError('Original texture constructor pdata entry differs')
        begin,end,unwind=region;position=pe.offset(begin,end-begin);raw=pe.data[position:position+end-begin]
        jobs,_,reader=decode(pe,[region],output/f'{entry:X}',iced);readers.append(identity(reader))
        row={'va':f'0x{entry:X}','ownerEntryVA':f'0x{entry:X}','endExclusive':f'0x{end:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':jobs[0]['instructions'],'methods':[], 'originalMethodIndex':api['methodIndex']}
        u=pe.offset(unwind,4);vf,_,count,_=pe.data[u:u+4];length=4+((count+1)//2)*4+(12 if vf>>3&4 else 4 if vf>>3&3 else 0)
        row.update(unwindFileOffset=u,unwindBytesHex=pe.data[u:u+length].hex())
        package={'nativeWrapperRegions':[row]};close_icall_wrapper_regions(pe,package,output/f'closed-{entry:X}',iced)
        regions+=package['nativeWrapperRegions'];readers.append(package['completeWrapperDecoder'])
    return {'apis':selected,'nativeRegions':regions,'decoderInputs':readers,'scope':'Original public Texture2D/3D bool-mipmap constructors and inlined internal allocation constructor boundary, exact native initial regions plus local branch closure. Original engine allocation/graphics code is retained for argument-shape evidence and never executed or promoted.'}

def collect_numeric_boundary(pe,contracts,output,iced):
    from inspect_renderstack_resampling_dependencies import collect_numeric
    result=collect_numeric(pe,contracts,output,iced)
    entry=0x1806B95A8;begin,end,unwind=pe.function(entry)
    if begin!=entry:raise ValueError('Original negative sqrt fallback entry differs')
    jobs,_,reader=decode(pe,[(begin,end,unwind)],output/'negative-sqrt',iced)
    position=pe.offset(begin,end-begin);raw=pe.data[position:position+end-begin]
    body={'va':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':jobs[0]['instructions'],'scope':'Initial exact pdata for negative-width sqrt fallback only; CRT internals remain an external boundary.'}
    u=pe.offset(unwind,4);vf,_,count,_=pe.data[u:u+4];length=4+((count+1)//2)*4+(12 if vf>>3&4 else 4 if vf>>3&3 else 0)
    body.update(unwindFileOffset=u,unwindBytesHex=pe.data[u:u+length].hex())
    result['nativeBodies'].append(body);result['additionalDecoderInputs']=[identity(reader)]
    return result
