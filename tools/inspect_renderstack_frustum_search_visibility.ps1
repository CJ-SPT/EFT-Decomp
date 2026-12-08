param(
    [Parameter(Mandatory=$true)][string]$AssemblyPath,
    [Parameter(Mandatory=$true)][string]$ReportPath
)
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$game=[IO.Path]::GetFullPath((Join-Path $root '../..'))
$cecil=Join-Path $game 'SPT_Runtime/Mono.Cecil.dll'
$original=Join-Path $game 'IL2CPP Dump/DummyDll/RenderStack.dll'
$path=[IO.Path]::GetFullPath($AssemblyPath)
if(-not $path.StartsWith((Join-Path $root 'out/managed/VerifyRenderStackFrustumSearch/').Replace('/',[IO.Path]::DirectorySeparatorChar),[StringComparison]::OrdinalIgnoreCase)) { throw 'Only the selected verifier assembly may be modified' }
Add-Type -Path $cecil
function Identity([string]$p) { @{path=[IO.Path]::GetFullPath($p);sha256=(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash.ToLowerInvariant();sizeBytes=(Get-Item -LiteralPath $p).Length} }
function Token($value) {
    $attrs=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'})
    if($attrs.Count -ne 1) { throw 'Original logical type token absent or ambiguous' }
    $fields=@($attrs[0].Fields | Where-Object Name -eq 'Token')
    if($fields.Count -ne 1) { throw 'Original logical token field absent or ambiguous' }
    return ('0x{0:X8}' -f [Convert]::ToUInt32($fields[0].Argument.Value,16))
}
function Shape($assembly) {
    return (@($assembly.MainModule.GetTypes() | ForEach-Object {
        $t=$_
        [ordered]@{name=$t.FullName;token=$t.MetadataToken.ToUInt32();flags=[int]$t.Attributes;parent=$t.BaseType.FullName;
            attrs=@($t.CustomAttributes | ForEach-Object {[Convert]::ToBase64String($_.GetBlob())});
            fields=@($t.Fields | ForEach-Object {[ordered]@{name=$_.FullName;token=$_.MetadataToken.ToUInt32();flags=[int]$_.Attributes;attrs=@($_.CustomAttributes | ForEach-Object {[Convert]::ToBase64String($_.GetBlob())})}});
            properties=@($t.Properties | ForEach-Object {$_.FullName});events=@($t.Events | ForEach-Object {$_.FullName});
            methods=@($t.Methods | ForEach-Object {[ordered]@{name=$_.FullName;token=$_.MetadataToken.ToUInt32();flags=[int]$_.Attributes;iflags=[int]$_.ImplAttributes;
                attrs=@($_.CustomAttributes | ForEach-Object {[Convert]::ToBase64String($_.GetBlob())});body=@(if($_.HasBody) {$_.Body.Instructions | ForEach-Object {$_.ToString()}})}})}
    }) | ConvertTo-Json -Depth 30 -Compress)
}
function TypeDefFlagsOffsets([byte[]]$data) {
    $pe=[BitConverter]::ToInt32($data,0x3C)
    $sections=[BitConverter]::ToUInt16($data,$pe+6)
    $optionalSize=[BitConverter]::ToUInt16($data,$pe+20)
    $optional=$pe+24
    $sectionStart=$optional+$optionalSize
    function Rva([uint32]$address) {
        for($i=0;$i -lt $sections;$i++) {
            $s=$sectionStart+$i*40
            $va=[BitConverter]::ToUInt32($data,$s+12);$size=[BitConverter]::ToUInt32($data,$s+16)
            if($address -ge $va -and $address -lt $va+$size) { return [int]([BitConverter]::ToUInt32($data,$s+20)+$address-$va) }
        }
        throw 'Managed metadata RVA is outside a raw PE section'
    }
    $directory=if([BitConverter]::ToUInt16($data,$optional) -eq 0x20B) {$optional+112} else {$optional+96}
    $cli=Rva ([BitConverter]::ToUInt32($data,$directory+14*8))
    $metadata=Rva ([BitConverter]::ToUInt32($data,$cli+8))
    if([BitConverter]::ToUInt32($data,$metadata) -ne 0x424A5342) {throw 'CLI metadata signature differs'}
    $cursor=$metadata+16+[BitConverter]::ToUInt32($data,$metadata+12)
    $streams=[BitConverter]::ToUInt16($data,$cursor+2);$cursor+=4;$tables=-1
    for($i=0;$i -lt $streams;$i++) {
        $offset=[BitConverter]::ToUInt32($data,$cursor);$nameStart=$cursor+8;$end=$nameStart
        while($data[$end] -ne 0) {$end++}
        $name=[Text.Encoding]::ASCII.GetString($data,$nameStart,$end-$nameStart)
        if($name -eq '#~' -or $name -eq '#-') {if($tables -ne -1) {throw 'Ambiguous CLI tables stream'};$tables=$metadata+$offset}
        $cursor=($end+4)-band -4
    }
    if($tables -lt 0) {throw 'CLI tables stream absent'}
    $heap=$data[$tables+6];$valid=[BitConverter]::ToUInt64($data,$tables+8);$rows=[uint32[]]::new(64);$cursor=$tables+24
    for($i=0;$i -lt 64;$i++) {if($valid -band ([uint64]1 -shl $i)) {$rows[$i]=[BitConverter]::ToUInt32($data,$cursor);$cursor+=4}}
    $string=if($heap -band 1) {4} else {2};$guid=if($heap -band 2) {4} else {2}
    $resolution=if(($rows[0],$rows[26],$rows[35],$rows[1] | Measure-Object -Maximum).Maximum -ge 16384) {4} else {2}
    $type=if(($rows[2],$rows[1],$rows[27] | Measure-Object -Maximum).Maximum -ge 16384) {4} else {2}
    $field=if($rows[4] -ge 65536) {4} else {2};$method=if($rows[6] -ge 65536) {4} else {2}
    $start=$cursor+$rows[0]*(2+$string+3*$guid)+$rows[1]*($resolution+2*$string)
    $stride=4+2*$string+$type+$field+$method
    $result=@{}
    for($rid=1;$rid -le $rows[2];$rid++) {$result[$rid]=[int]($start+($rid-1)*$stride)}
    return $result
}
$reader=[Mono.Cecil.ReaderParameters]::new();$reader.InMemory=$true
$old=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($original,$reader)
$assembly=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path,$reader)
$expected=@{'FrustumPlane'='0x020003E3';'Frustum'='0x020003E4';'DistanceLimit'='0x020003E5'}
$records=@();$sourceFlags=1048845;$originalFlags=1048843
foreach($name in $expected.Keys | Sort-Object) {
    $owner='RenderStackStructure.Core.Collections.FastFrustumSearch/'+$name
    $before=@($old.MainModule.GetTypes() | Where-Object FullName -eq $owner)
    $after=@($assembly.MainModule.GetTypes() | Where-Object FullName -eq $owner)
    if($before.Count -ne 1 -or $after.Count -ne 1 -or (Token $before[0]) -ne $expected[$name] -or (Token $after[0]) -ne $expected[$name]) { throw 'Exact original type token/owner differs' }
    if([int]$before[0].Attributes -ne $originalFlags -or [int]$after[0].Attributes -notin @($sourceFlags,$originalFlags)) { throw 'Only the exact NestedAssembly versus NestedPrivate representation is permitted' }
    $records+=@{name=$owner;originalToken=$expected[$name];originalFlags=$originalFlags;legalSourceFlags=$sourceFlags;restoredFlags=$originalFlags}
}
$private=@($records | Where-Object { [int]($assembly.MainModule.GetTypes() | Where-Object FullName -eq $_.name).Attributes -eq $originalFlags }).Count
if($private -eq 3) {
    if(-not (Test-Path -LiteralPath $ReportPath)) { throw 'Restored verifier lacks its prior transformation evidence; rebuild it' }
    $prior=Get-Content -LiteralPath $ReportPath -Raw | ConvertFrom-Json
    if($prior.after.sha256 -ne (Identity $path).sha256 -or $prior.tool.sha256 -ne (Identity $PSCommandPath).sha256 -or $prior.original.sha256 -ne (Identity $original).sha256) { throw 'Restored verifier provenance is stale; rebuild it' }
    if(-not (Test-Path -LiteralPath $prior.before.path) -or (Identity $prior.before.path).sha256 -ne $prior.before.sha256) {throw 'Preserved prepatch verifier snapshot is absent/stale; rebuild it'}
    Write-Output 'FRUSTUM_VISIBILITY_OK types=3 already-restored';exit 0
}
if($private -ne 0) { throw 'Partial prior visibility restoration is not allowed' }
$reportDirectory=[IO.Path]::GetDirectoryName([IO.Path]::GetFullPath($ReportPath))
[IO.Directory]::CreateDirectory($reportDirectory) | Out-Null
$snapshotName=([IO.Path]::GetFileNameWithoutExtension($ReportPath) -replace '-visibility$','')+'-before-visibility.dll'
$snapshot=Join-Path $reportDirectory $snapshotName
[IO.File]::WriteAllBytes($snapshot,[IO.File]::ReadAllBytes($path))
$identityBefore=Identity $snapshot
$bytes=[IO.File]::ReadAllBytes($path);$offsets=TypeDefFlagsOffsets $bytes
foreach($r in $records) {
    $type=$assembly.MainModule.GetTypes() | Where-Object FullName -eq $r.name
    $offset=$offsets[[int]$type.MetadataToken.RID]
    if([BitConverter]::ToUInt32($bytes,$offset) -ne $sourceFlags) {throw 'Cecil type RID and independently parsed CLI TypeDef.Flags bytes differ'}
    $r.fileOffset=$offset;$r.beforeBytesHex=[Convert]::ToHexString($bytes[$offset..($offset+3)]).ToLowerInvariant()
    [BitConverter]::GetBytes([uint32]$originalFlags).CopyTo($bytes,$offset)
    $r.afterBytesHex=[Convert]::ToHexString($bytes[$offset..($offset+3)]).ToLowerInvariant()
    $type.Attributes=[Mono.Cecil.TypeAttributes]$originalFlags
}
$expectedShape=Shape $assembly
$temporary=$path+'.visibility.tmp'
[IO.File]::WriteAllBytes($temporary,$bytes)
$verified=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($temporary,$reader)
if((Shape $verified) -ne $expectedShape) {
    [IO.File]::WriteAllText($temporary+'.before.json',$expectedShape)
    [IO.File]::WriteAllText($temporary+'.after.json',(Shape $verified))
    throw 'Visibility restoration changed another metadata token/owner/flag/attribute/body'
}
[IO.File]::WriteAllBytes($path,[IO.File]::ReadAllBytes($temporary));[IO.File]::Delete($temporary)
$report=@{schemaVersion=1;status='passed';scope='Verifier only: exactly3 IL-generated private argument structs require internal legal C# representation, then only their3 complete TypeAttributes values are restored to original NestedPrivate. No real dependency DLL is modified.';
    tool=(Identity $PSCommandPath);original=(Identity $original);cecil=(Identity $cecil);before=$identityBefore;originalInputPath=$path;after=(Identity $path);types=$records;allOtherMetadataAndBodiesCompared=$true}
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName([IO.Path]::GetFullPath($ReportPath))) | Out-Null
[IO.File]::WriteAllText([IO.Path]::GetFullPath($ReportPath),($report | ConvertTo-Json -Depth 20).Replace("`r`n","`n")+"`n",[Text.UTF8Encoding]::new($false))
Write-Output 'FRUSTUM_VISIBILITY_OK types=3 restored'
