param(
    [Parameter(Mandatory=$true)][string]$CecilPath,
    [Parameter(Mandatory=$true)][string]$OriginalPath,
    [Parameter(Mandatory=$true)][string]$RecoveredPath,
    [Parameter(Mandatory=$true)][string]$OutputPath
)
$ErrorActionPreference='Stop'
function Identity([string]$path) {
    $resolved=[IO.Path]::GetFullPath($path)
    return [ordered]@{path=$resolved;sha256=(Get-FileHash -LiteralPath $resolved -Algorithm SHA256).Hash.ToLowerInvariant();sizeBytes=(Get-Item -LiteralPath $resolved).Length}
}
$inputs=@((Identity $PSCommandPath),(Identity $CecilPath),(Identity $OriginalPath),(Identity $RecoveredPath))
Add-Type -LiteralPath $CecilPath
$reader=[Mono.Cecil.ReaderParameters]::new();$reader.InMemory=$true
$original=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($OriginalPath,$reader)
$recovered=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($RecoveredPath,$reader)
if($original.Name.FullName -ne 'RenderStack, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null') {throw 'Original RenderStack assembly identity differs'}
function LogicalToken($value) {
    $attributes=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'})
    if($attributes.Count -ne 1) {throw 'Original logical declaration token absent or ambiguous'}
    $fields=@($attributes[0].Fields | Where-Object Name -eq 'Token')
    if($fields.Count -ne 1) {throw 'Original logical token field absent or ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($fields[0].Argument.Value,16))
}
function Generics($value) {
    return ,@($value.GenericParameters | ForEach-Object {
        [ordered]@{name=$_.Name;flags=[int]$_.Attributes;constraints=@($_.Constraints | ForEach-Object {$_.ConstraintType.FullName})}
    })
}
function Parameters($value) {
    return ,@($value.Parameters | ForEach-Object {
        [ordered]@{name=$_.Name;type=$_.ParameterType.FullName;flags=[int]$_.Attributes;hasConstant=$_.HasConstant;constant=$(if($_.HasConstant) {$_.Constant} else {$null})}
    })
}
function Shape($method) {
    return @($method.Parameters | ForEach-Object {$_.ParameterType.FullName}) -join ','
}
$wanted=[ordered]@{
    'RenderStackStructure.UpscalerInput'='0x02000021'
    'RenderStackStructure.SuperSampling.SuperSamplingHelper'='0x0200037F'
    'RenderStackStructure.SuperSampling.SuperSamplingSettings'='0x02000380'
    'RenderStackStructure.SuperSampling.SuperSamplingUpscaler'='0x02000381'
    'RenderStackStructure.FXAA.FastApproximateAntialiasing'='0x02000397'
    'RenderStackStructure.FXAA.FastApproximateAntialiasingSettings'='0x02000398'
}
$apiOwner='RenderStackStructure.Core.DynamicRenderTarget'
$targets=@($original.MainModule.GetTypes() | Where-Object FullName -eq $apiOwner)
if($targets.Count -ne 1) {throw 'Original DynamicRenderTarget declaration absent or ambiguous'}
$target=$targets[0]
$allBefore=@($original.MainModule.GetTypes())
$allAfter=@($recovered.MainModule.GetTypes())
$found=@{};$callers=@()
foreach($ownerName in $wanted.Keys) {
    $before=@($allBefore | Where-Object FullName -eq $ownerName)
    $after=@($allAfter | Where-Object FullName -eq $ownerName)
    if($before.Count -ne 1 -or $after.Count -ne 1 -or (LogicalToken $before[0]) -ne $wanted[$ownerName] -or (LogicalToken $after[0]) -ne $wanted[$ownerName]) {throw ('Selected caller owner/token absent or ambiguous: '+$ownerName)}
    foreach($method in $after[0].Methods) {
        if(-not $method.HasBody) {continue}
        foreach($instruction in $method.Body.Instructions) {
            if($instruction.Operand -isnot [Mono.Cecil.MethodReference]) {continue}
            $reference=$instruction.Operand
            if($reference -is [Mono.Cecil.GenericInstanceMethod]) {$reference=$reference.ElementMethod}
            if($reference.DeclaringType.FullName -ne $apiOwner) {continue}
            $callerToken=LogicalToken $method
            $originalCaller=@($before[0].Methods | Where-Object {(LogicalToken $_) -eq $callerToken -and $_.FullName -eq $method.FullName})
            if($originalCaller.Count -ne 1) {throw 'Actual API caller original method identity differs'}
            $shape=Shape $reference
            $matches=@($target.Methods | Where-Object {$_.Name -eq $reference.Name -and (Shape $_) -eq $shape -and $_.ReturnType.FullName -eq $reference.ReturnType.FullName})
            if($matches.Count -ne 1) {throw ('Original DynamicRenderTarget API absent/ambiguous: '+$reference.FullName)}
            $definition=$matches[0]
            if(-not $definition.IsPublic -or $definition.HasThis -ne $reference.HasThis -or $definition.GenericParameters.Count -ne $reference.GenericParameters.Count) {throw 'Original game API public/instance/generic arity differs'}
            $site=[ordered]@{callerOriginalToken=$callerToken;callerLogicalOwner=$ownerName;callerSignature=$method.FullName;ilOffset=('0x{0:X4}' -f $instruction.Offset);opcode=$instruction.OpCode.Name;callSignature=$instruction.Operand.FullName}
            $callers+=$site
            $key=$definition.FullName
            if($found.ContainsKey($key)) {$found[$key].requiredSourceCalls+=@($site);continue}
            $found[$key]=[ordered]@{originalToken=(LogicalToken $definition);originalSignature=$definition.FullName;owner=$apiOwner;name=$definition.Name;
                returnType=$definition.ReturnType.FullName;hasThis=$definition.HasThis;flags=[int]$definition.Attributes;implementationFlags=[int]$definition.ImplAttributes;
                genericParameters=(Generics $definition);parameters=(Parameters $definition);requiredSourceCalls=@($site)}
        }
    }
}
$apis=@($found.GetEnumerator() | Sort-Object Name | ForEach-Object Value)
if($apis.Count -ne 5 -or @($apis | Where-Object name -eq '.ctor').Count -ne 1 -or @($apis | Where-Object name -eq 'ReCreate').Count -ne 1 -or @($apis | Where-Object name -eq 'Release').Count -ne 1 -or @($apis | Where-Object name -eq 'op_Implicit').Count -ne 2) {throw 'Exact DynamicRenderTarget ctor/recreate/release/two-conversion API inventory differs'}
foreach($input in $inputs) {if((Identity $input.path).sha256 -ne $input.sha256) {throw ('API inspection input changed during consumption: '+$input.path)}}
$result=[ordered]@{schemaVersion=1;status='passed';requiredApisDerivedFromActualGameIL=$true;inputs=$inputs;originalAssemblyIdentity=$original.Name.FullName;
    originalApiOwnerToken=(LogicalToken $target);apiOwner=$apiOwner;selectedCallerTypes=$wanted;requiredApiCount=$apis.Count;callSiteCount=$callers.Count;apis=$apis;
    scope='Every actual DynamicRenderTarget MemberRef in all six selected resampling types binds an exact original RenderStack public declaration by owner/signature/instance/generic arity and logical token. Raw original flags/defaults/constraints and caller logical identities/IL offsets are retained. No engine/native/GPU execution or dependency implementation equivalence is claimed.'}
$path=[IO.Path]::GetFullPath($OutputPath)
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path)) | Out-Null
$lf=[string][char]10
[IO.File]::WriteAllText($path,($result | ConvertTo-Json -Depth 35).Replace(([string][char]13+$lf),$lf)+$lf,[Text.UTF8Encoding]::new($false))
Write-Output ('RESAMPLING_GAME_API_OK methods='+$apis.Count+' callSites='+$callers.Count)
