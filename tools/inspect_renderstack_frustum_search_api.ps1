param([string]$CecilPath,[string]$AssemblyPath,[string]$OriginalDirectory,[string]$OutputPath)
$ErrorActionPreference='Stop'
Add-Type -LiteralPath $CecilPath
$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()
$resolver.AddSearchDirectory($OriginalDirectory)
$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($AssemblyPath))
$reader=[Mono.Cecil.ReaderParameters]::new();$reader.AssemblyResolver=$resolver
$source=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($AssemblyPath,$reader)
$modules=@{}
foreach($name in @('UnityEngine.CoreModule.dll','UnityEngine.MathematicsModule.dll','Unity.Burst.dll')) {
    $assembly=[Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $OriginalDirectory $name),$reader)
    foreach($type in $assembly.MainModule.GetTypes()) {$modules[$type.FullName]=@{type=$type;image=$name}}
}
function LogicalToken($value) {
    $a=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'})
    if($a.Count -ne 1) {throw 'Original API logical token absent/ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32(($a[0].Fields | Where-Object Name -eq 'Token').Argument.Value,16))
}
function Element($method) {
    if($method -is [Mono.Cecil.GenericInstanceMethod]) {return $method.ElementMethod}
    return $method
}
function Shape($method) {
    $m=Element $method
    return @($m.Parameters | ForEach-Object {$_.ParameterType.FullName}) -join ','
}
$wanted=@('Unity.Mathematics.float4','Unity.Mathematics.math','Unity.Burst.Intrinsics.v256','UnityEngine.Plane','Unity.Burst.BurstCompiler','Unity.Burst.FunctionPointer`1','Unity.Collections.LowLevel.Unsafe.UnsafeUtility','Unity.Jobs.IJobExtensions','Unity.Jobs.IJobParallelForExtensions')
$found=@{}
foreach($type in $source.MainModule.GetTypes() | Where-Object {$_.FullName -eq 'RenderStackStructure.Core.Collections.FastFrustumSearch' -or $_.FullName.StartsWith('RenderStackStructure.Core.Collections.FastFrustumSearch/')}) {
    foreach($method in $type.Methods) {
        foreach($instruction in $method.Body.Instructions) {
            if($instruction.Operand -isnot [Mono.Cecil.MethodReference]) {continue}
            $reference=Element $instruction.Operand;$owner=$reference.DeclaringType
            if($owner -is [Mono.Cecil.GenericInstanceType]) {$owner=$owner.ElementType}
            if($owner.FullName -notin $wanted) {continue}
            $shape=Shape $reference
            $key=$owner.FullName+'::'+$reference.Name+'('+ $shape +')'
            if($found.ContainsKey($key)) {continue}
            if(-not $modules.ContainsKey($owner.FullName)) {throw ('Original required API owner absent: '+$key)}
            $original=@($modules[$owner.FullName].type.Methods | Where-Object {$_.Name -eq $reference.Name -and (Shape $_) -eq $shape -and $_.ReturnType.FullName -eq $reference.ReturnType.FullName})
            if($original.Count -ne 1) {throw ('Original required API absent/ambiguous: '+$key+' return='+$reference.ReturnType.FullName)}
            $m=$original[0]
            if($m.HasThis -ne $reference.HasThis -or $m.GenericParameters.Count -ne $reference.GenericParameters.Count) {throw 'Required API instance/generic arity differs'}
            $found[$key]=[ordered]@{requiredSourceCall=$instruction.Operand.FullName;owner=$owner.FullName;image=$modules[$owner.FullName].image;originalToken=(LogicalToken $m);originalSignature=$m.FullName;
                hasThis=$m.HasThis;flags=[int]$m.Attributes;implementationFlags=[int]$m.ImplAttributes;genericParameters=@($m.GenericParameters | ForEach-Object {[ordered]@{name=$_.Name;flags=[int]$_.Attributes;constraints=@($_.Constraints | ForEach-Object {$_.ConstraintType.FullName})}});
                returnType=$m.ReturnType.FullName;parameters=@($m.Parameters | ForEach-Object {[ordered]@{name=$_.Name;type=$_.ParameterType.FullName;flags=[int]$_.Attributes}})}
        }
    }
}
foreach($name in @('Unity.Mathematics.float4','Unity.Burst.Intrinsics.v256','UnityEngine.Plane','Unity.Burst.BurstCompiler')) {if(-not @($found.Values | Where-Object owner -eq $name).Count) {throw 'Required math/Burst/plane API inventory incomplete'}}
$result=@{status='passed';requiredApisDerivedFromActualGameIL=$true;apis=@($found.GetEnumerator() | Sort-Object Name | ForEach-Object Value);
    scope='Required call signatures/instance shape/generic arity exist in independent original client DummyDLLs. Engine implementations, other API surface, implementation flags and behavior are not equated to fixtures.'}
[IO.File]::WriteAllText([IO.Path]::GetFullPath($OutputPath),($result | ConvertTo-Json -Depth 30).Replace("`r`n","`n")+"`n",[Text.UTF8Encoding]::new($false))
Write-Output ('FRUSTUM_REQUIRED_API_OK methods='+$found.Count)
