param([string]$CecilPath,[string]$AssemblyPath,[string]$OriginalDirectory,[string]$OutputPath)
$ErrorActionPreference='Stop'
Add-Type -LiteralPath $CecilPath
$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()
$resolver.AddSearchDirectory($OriginalDirectory)
$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($AssemblyPath))
$reader=[Mono.Cecil.ReaderParameters]::new();$reader.AssemblyResolver=$resolver;$reader.InMemory=$true
$source=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($AssemblyPath,$reader)
$modules=@{}
$wanted=@('System.Array','System.Enum','System.Type','System.Object','RenderStackStructure.Data.FeatureProfileBase','RenderStackStructure.Data.ImageEffectProfileBase')
foreach($name in @('mscorlib.dll','RenderStack.dll')) {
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
        if(-not $type.IsVector) {throw 'Multidimensional required profile/quality API type needs explicit representation'}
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
$ownerNames=@('RenderStackStructure.Data.FeatureProfile`1','RenderStackStructure.Data.ImageEffectProfile`1','RenderStackStructure.Data.QualitySettings`2','RenderStackStructure.Data.QualitySettings`2/Container')
$owners=@($source.MainModule.GetTypes() | Where-Object { $_.FullName -in $ownerNames })
if($owners.Count -ne 4 -or @($owners | ForEach-Object {$_.Methods}).Count -ne 16) {throw 'Actual selected type/method count differs'}
$found=@{}
foreach($method in @($owners | ForEach-Object {$_.Methods})) {
    if(-not $method.HasBody) {continue}
    foreach($instruction in $method.Body.Instructions) {
        if($instruction.Operand -isnot [Mono.Cecil.MethodReference]) {continue}
        $reference=Element $instruction.Operand;$owner=$reference.DeclaringType
        if($owner -is [Mono.Cecil.GenericInstanceType]) {$owner=$owner.ElementType}
        if($owner.FullName -in $ownerNames) {continue}
        if($owner.FullName -notin @('System.Array','System.Enum','System.Type','System.Object','RenderStackStructure.Data.FeatureProfileBase','RenderStackStructure.Data.ImageEffectProfileBase')) {throw ('Unreviewed external profile/quality API owner: '+$owner.FullName)}
        $shape=Shape $reference;$key=$owner.FullName+'::'+$reference.Name+'('+$shape+')'
        if($found.ContainsKey($key)) {$found[$key].requiredSourceCalls+=($method.FullName+' => '+$instruction.Operand.FullName);continue}
        if(-not $modules.ContainsKey($owner.FullName)) {throw ('Original required API owner absent: '+$key)}
        $original=@($modules[$owner.FullName].type.Methods | Where-Object {$_.Name -eq $reference.Name -and (Shape $_) -eq $shape -and (SignatureType $_.ReturnType) -eq (SignatureType $reference.ReturnType)})
        if($original.Count -ne 1) {throw ('Original required API absent/ambiguous: '+$key+' return='+$reference.ReturnType.FullName)}
        $m=$original[0]
        if((-not $m.IsPublic -and -not ($m.IsFamily -and $m.IsConstructor -and $owner.FullName -in @('RenderStackStructure.Data.FeatureProfileBase','RenderStackStructure.Data.ImageEffectProfileBase'))) -or $m.HasThis -ne $reference.HasThis -or $m.GenericParameters.Count -ne $reference.GenericParameters.Count) {throw ('Required public API instance/generic arity differs: '+$key)}
        $found[$key]=[ordered]@{requiredSourceCalls=@($method.FullName+' => '+$instruction.Operand.FullName);requiredSignature=((SignatureType $reference.ReturnType)+' '+$owner.FullName+'::'+$reference.Name+'('+$shape+')');owner=$owner.FullName;image=$modules[$owner.FullName].image;
            originalToken=(LogicalToken $m);originalSignature=$m.FullName;hasThis=$m.HasThis;flags=[int]$m.Attributes;implementationFlags=[int]$m.ImplAttributes;
            declaringTypeFlags=[int]$m.DeclaringType.Attributes;declaringTypeGenericParameters=(Generics $m.DeclaringType);genericParameters=(Generics $m);
            returnType=$m.ReturnType.FullName;parameters=@($m.Parameters | ForEach-Object {[ordered]@{name=$_.Name;type=$_.ParameterType.FullName;flags=[int]$_.Attributes}})}
    }
}
$result=@{status='passed';requiredApisDerivedFromActualGameIL=$true;actualSourceOwners=$ownerNames;actualSourceOwnerMethodCount=16;
    apis=@($found.GetEnumerator() | Sort-Object Name | ForEach-Object Value);
    genericReferenceRepresentation='Required member references normalize anonymous versus named generic parameters only by exact Type/Method kind and position. Original Cecil/native declaration names and constraints still compare exactly; raw source call signatures remain retained.';
    scope='All external calls in actual profile/quality IL match independently inspected original public API declaration shapes. Source fixture implementations, engine/BCL internals and native/GPU behavior are not equated.'}
$lf=[string][char]10
[IO.File]::WriteAllText([IO.Path]::GetFullPath($OutputPath),($result | ConvertTo-Json -Depth 35).Replace(([string][char]13+$lf),$lf)+$lf,[Text.UTF8Encoding]::new($false))
Write-Output ('PROFILE_FACTORIES_REQUIRED_API_OK methods='+$found.Count)
