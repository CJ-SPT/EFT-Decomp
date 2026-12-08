param([string]$CecilPath,[string]$AssemblyPath,[string]$OriginalDirectory,[string]$OutputPath)
$ErrorActionPreference='Stop'
Add-Type -LiteralPath $CecilPath
$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()
$resolver.AddSearchDirectory($OriginalDirectory)
$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($AssemblyPath))
$reader=[Mono.Cecil.ReaderParameters]::new();$reader.AssemblyResolver=$resolver;$reader.InMemory=$true
$source=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($AssemblyPath,$reader)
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
        if(-not $type.IsVector) {throw 'Multidimensional required color-grading API type needs explicit representation'}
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
$selectedTokens=@(177,178,179,180,181,182,183,184) | ForEach-Object {('0x{0:X8}' -f (0x02000000 -bor $_))}
$owners=@($source.MainModule.GetTypes() | Where-Object {@($_.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'}).Count -eq 1} | Where-Object {(LogicalToken $_) -in $selectedTokens})
if($owners.Count -ne 8 -or @($owners | ForEach-Object Methods).Count -ne 51 -or @($owners | ForEach-Object {LogicalToken $_} | Select-Object -Unique).Count -ne 8) {throw 'Actual color declaration owner/token/count differs'}
$ownerNames=@($owners | ForEach-Object FullName)
$wanted=@($owners | ForEach-Object {$_.Methods | ForEach-Object {$_.Body.Instructions | Where-Object {$_.Operand -is [Mono.Cecil.MethodReference] -or $_.Operand -is [Mono.Cecil.FieldReference]} | ForEach-Object {
    $m=if($_.Operand -is [Mono.Cecil.MethodReference]) {Element $_.Operand} else {$_.Operand};$t=$m.DeclaringType
    if($t -is [Mono.Cecil.GenericInstanceType]) {$t=$t.ElementType}
    if($t.FullName -notin $ownerNames) {$t.FullName}
}}} | Sort-Object -Unique)
$modules=@{}
foreach($name in @('RenderStack.dll','UnityEngine.CoreModule.dll','mscorlib.dll')) {
    $assembly=[Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $OriginalDirectory $name),$reader)
    foreach($type in $assembly.MainModule.GetTypes()) {
        if($type.FullName -notin $wanted) {continue}
        if($modules.ContainsKey($type.FullName)) {throw 'Required original API owner is ambiguous across images'}
        $modules[$type.FullName]=@{type=$type;image=$name}
    }
}
$found=@{}
foreach($method in @($owners | ForEach-Object Methods)) {
    if(-not $method.HasBody) {continue}
    foreach($instruction in $method.Body.Instructions) {
        if($instruction.Operand -isnot [Mono.Cecil.MethodReference]) {continue}
        $reference=Element $instruction.Operand;$owner=$reference.DeclaringType
        if($owner -is [Mono.Cecil.GenericInstanceType]) {$owner=$owner.ElementType}
        if($owner.FullName -in $ownerNames) {continue}
        if($owner.FullName -notin $wanted) {throw ('Required source API owner was not discovered: '+$owner.FullName)}
        $readonlyCurrent=$owner.FullName -eq 'RenderStackStructure.Core.VolumeValue`1' -and $reference.Name -eq 'get_Current'
        $requiredReturn=$reference.ReturnType
        if($readonlyCurrent) {
            if($requiredReturn -isnot [Mono.Cecil.RequiredModifierType] -or $requiredReturn.ModifierType.FullName -ne 'System.Runtime.InteropServices.InAttribute' -or $requiredReturn.ElementType -isnot [Mono.Cecil.ByReferenceType] -or (SignatureType $requiredReturn.ElementType) -ne '!0&') {throw 'Exact readonly Current modifier differs'}
            $requiredReturn=$requiredReturn.ElementType
        }
        $callerToken=if($method.Name -eq '.cctor') {
            $typeToken=LogicalToken $method.DeclaringType
            switch($typeToken) {'0x020000B1' {'0x060004E9'} default {throw 'Unbound implicit initializer API caller'}}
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
        $specialAccess=($modules[$owner.FullName].image -eq 'RenderStack.dll') -and (((LogicalToken $m) -eq '0x060019D3' -and $access -eq 3) -or ((LogicalToken $m) -eq '0x0600186C' -and $access -eq 4) -or ((LogicalToken $m) -eq '0x060012AC' -and $access -eq 3))
        if($owner.FullName -eq 'UnityEngine.PropertyAttribute' -and (LogicalToken $m) -eq '0x06000D07' -and $m.IsFamily) {$specialAccess=$true}
        if((-not $m.IsPublic -and -not $specialAccess) -or $m.HasThis -ne $reference.HasThis -or $m.GenericParameters.Count -ne $reference.GenericParameters.Count) {throw ('Required SDK/game API instance/generic arity differs: '+$key)}
        $found[$key]=[ordered]@{requiredSourceCalls=@($site);requiredSignature=((SignatureType $requiredReturn)+' '+$owner.FullName+'::'+$reference.Name+'('+$shape+')');owner=$owner.FullName;image=$modules[$owner.FullName].image;
            originalToken=(LogicalToken $m);originalSignature=$m.FullName;hasThis=$m.HasThis;flags=[int]$m.Attributes;implementationFlags=[int]$m.ImplAttributes;
            declaringTypeFlags=[int]$m.DeclaringType.Attributes;declaringTypeGenericParameters=(Generics $m.DeclaringType);genericParameters=(Generics $m);
            returnType=$m.ReturnType.FullName;parameters=@($m.Parameters | ForEach-Object {[ordered]@{name=$_.Name;type=$_.ParameterType.FullName;flags=[int]$_.Attributes;hasConstant=$_.HasConstant;constant=$_.Constant}})}
    }
}
$foundFields=@{}
foreach($method in @($owners | ForEach-Object Methods)) {
    if(-not $method.HasBody) {continue}
    $callerToken=if($method.Name -eq '.cctor') {'0x060004E9'} else {LogicalToken $method}
    foreach($instruction in $method.Body.Instructions) {
        if($instruction.Operand -isnot [Mono.Cecil.FieldReference]) {continue}
        $reference=$instruction.Operand;$owner=$reference.DeclaringType
        if($owner -is [Mono.Cecil.GenericInstanceType]) {$owner=$owner.ElementType}
        if($owner.FullName -in $ownerNames) {continue}
        $key=$owner.FullName+'::'+$reference.Name
        $site=[ordered]@{callerOriginalToken=$callerToken;callerSignature=$method.FullName;ilOffset=[int]$instruction.Offset;opcode=$instruction.OpCode.Name;fieldSignature=$reference.FullName}
        if($foundFields.ContainsKey($key)) {$foundFields[$key].requiredSourceCalls+=$site;continue}
        if(-not $modules.ContainsKey($owner.FullName)) {throw ('Original SDK field owner absent: '+$key)}
        $fields=@($modules[$owner.FullName].type.Fields | Where-Object {$_.Name -eq $reference.Name -and $_.FieldType.FullName -eq $reference.FieldType.FullName})
        if($fields.Count -ne 1 -or -not $fields[0].IsPublic) {throw ('Original public SDK field absent/ambiguous: '+$key)}
        $f=$fields[0]
        $foundFields[$key]=[ordered]@{image=$modules[$owner.FullName].image;owner=$owner.FullName;originalToken=(LogicalToken $f);originalSignature=$f.FullName;flags=[int]$f.Attributes;type=$f.FieldType.FullName;hasConstant=$f.HasConstant;constant=$f.Constant;requiredSourceCalls=@($site)}
    }
}
$result=[ordered]@{status='passed';requiredApisDerivedFromActualGameIL=$true;actualSourceOwnerCount=$owners.Count;actualSourceOwnerMethodCount=@($owners | ForEach-Object Methods).Count;
    apis=@($found.GetEnumerator() | Sort-Object Name | ForEach-Object Value);
    fields=@($foundFields.GetEnumerator() | Sort-Object Name | ForEach-Object Value);
    genericReferenceRepresentation='Required member references normalize anonymous versus named generic parameters only by exact Type/Method kind and position. Original Cecil/native declaration names and constraints still compare exactly; raw source call signatures remain retained.';
    scope='All external calls in actual color-grading IL match independently inspected original SDK/game API declaration shapes. Source fixture implementations, engine/BCL internals and native/GPU behavior are not equated.'}
$lf=[string][char]10
[IO.File]::WriteAllText([IO.Path]::GetFullPath($OutputPath),($result | ConvertTo-Json -Depth 35).Replace(([string][char]13+$lf),$lf)+$lf,[Text.UTF8Encoding]::new($false))
Write-Output ('COLOR_GRADING_REQUIRED_API_OK methods='+$found.Count)
