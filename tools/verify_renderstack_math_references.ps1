param([switch]$VerifyExisting)
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$gameRoot = [IO.Path]::GetFullPath((Join-Path $projectRoot '../..'))
$projectPath = Join-Path $projectRoot 'tools/verify-renderstack-zone-geometry/VerifyRenderStackZoneGeometry.csproj'
$verifierPath = Join-Path $projectRoot 'out/managed/VerifyRenderStackZoneGeometry/Release/net9.0/GameAssembly.RenderStackZoneGeometry.Verification.dll'
$reportPath = Join-Path $projectRoot 'evidence/renderstack-math-reference-contracts.json'
$cecilPath = Join-Path $gameRoot 'SPT_Runtime/Mono.Cecil.dll'
$originalDirectory = Join-Path $gameRoot 'IL2CPP Dump/DummyDll'
$implementationDirectory = 'F:\Unity\Editor\6000.5.7f1\Editor\Data\Managed\UnityEngine'
$names = @('UnityEngine.CoreModule', 'UnityEngine.MathematicsModule')
Add-Type -LiteralPath $cecilPath
function Get-Identity([string]$Path) {
    $file = Get-Item -LiteralPath $Path
    [ordered]@{path=$file.FullName;sha256=(Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant();sizeBytes=$file.Length}
}
function As-Json($Value) { ConvertTo-Json -InputObject $Value -Depth 80 -Compress }
function Check-Same($Left, $Right, [string]$Label) {
    if ((As-Json $Left) -cne (As-Json $Right)) {
        throw "$Label differs: original=$(As-Json $Left); implementation=$(As-Json $Right)"
    }
}
function Scope-Name($Type) {
    while ($Type -is [Mono.Cecil.TypeSpecification]) {$Type=$Type.ElementType}
    if ($Type.Scope -is [Mono.Cecil.AssemblyNameReference]) {return $Type.Scope.Name}
    if ($Type.Scope -is [Mono.Cecil.ModuleDefinition]) {return $Type.Scope.Assembly.Name.Name}
    return ''
}
function Non-BclScope($Type) {
    if (!$Type -or $Type -is [Mono.Cecil.GenericParameter]) {return $null}
    $name=Scope-Name $Type
    if ($name -in @('mscorlib','netstandard','System.Private.CoreLib','System.Runtime','System','System.Core')) {return $null}
    return $name
}
function Add-TypeReference($Type) {
    if (!$Type) {return}
    if ($Type -is [Mono.Cecil.GenericInstanceType]) {
        foreach ($argument in $Type.GenericArguments) {Add-TypeReference $argument}
    }
    if ($Type -is [Mono.Cecil.TypeSpecification]) {Add-TypeReference $Type.ElementType;return}
    $scope=Scope-Name $Type
    if ($scope -in $names) {$requiredTypes[$scope+'|'+$Type.FullName]=$Type}
}
function Generics($Value) {
    return ,@($Value.GenericParameters | ForEach-Object {
        [ordered]@{name=$_.Name;flags=[int]$_.Attributes;constraints=@($_.Constraints | ForEach-Object {$_.ConstraintType.FullName})}
    })
}
function Constant($Field) {
    if (!$Field.HasConstant) {return $null}
    $value=$Field.Constant
    if ($value -is [single]) {return [ordered]@{kind='Single';bytesHex=[Convert]::ToHexString([BitConverter]::GetBytes($value)).ToLowerInvariant()}}
    if ($value -is [double]) {return [ordered]@{kind='Double';bytesHex=[Convert]::ToHexString([BitConverter]::GetBytes($value)).ToLowerInvariant()}}
    return $value
}
function Field-Shape($Field) {
    return [ordered]@{name=$Field.Name;declaringType=$Field.DeclaringType.FullName;type=$Field.FieldType.FullName;typeAssemblyScope=(Non-BclScope $Field.FieldType);
        visibility=[int]($Field.Attributes -band [Mono.Cecil.FieldAttributes]::FieldAccessMask);
        static=$Field.IsStatic;initOnly=$Field.IsInitOnly;literal=$Field.IsLiteral;hasConstant=$Field.HasConstant;constant=(Constant $Field)}
}
function Method-Shape($Method) {
    return [ordered]@{name=$Method.Name;declaringType=$Method.DeclaringType.FullName;returnType=$Method.ReturnType.FullName;returnTypeAssemblyScope=(Non-BclScope $Method.ReturnType);
        visibility=[int]($Method.Attributes -band [Mono.Cecil.MethodAttributes]::MemberAccessMask);
        hasThis=$Method.HasThis;explicitThis=$Method.ExplicitThis;callingConvention=[int]$Method.CallingConvention;
        genericParameters=(Generics $Method);parameters=@($Method.Parameters | ForEach-Object {
            [ordered]@{type=$_.ParameterType.FullName;typeAssemblyScope=(Non-BclScope $_.ParameterType);flags=[int]$_.Attributes;hasConstant=$_.HasConstant;constant=$_.Constant}
        })}
}
function Type-Shape($Type) {
    return [ordered]@{name=$Type.FullName;visibility=[int]($Type.Attributes -band [Mono.Cecil.TypeAttributes]::VisibilityMask);
        valueType=$Type.IsValueType;enum=$Type.IsEnum;interface=$Type.IsInterface;abstract=$Type.IsAbstract;sealed=$Type.IsSealed;
        baseType=$Type.BaseType.FullName;baseTypeAssemblyScope=(Non-BclScope $Type.BaseType);layout=[int]($Type.Attributes -band [Mono.Cecil.TypeAttributes]::LayoutMask);
        packingSize=[int]$Type.PackingSize;classSize=[int]$Type.ClassSize;genericParameters=(Generics $Type)}
}
function Find-Type($Assembly,[string]$FullName) {
    $matches=@($Assembly.MainModule.GetTypes() | Where-Object FullName -CEQ $FullName)
    if ($matches.Count -ne 1) {throw "Required type is absent/ambiguous in $($Assembly.Name.Name): $FullName"}
    return $matches[0]
}
function Aligned([int]$Value,[int]$Alignment) {return [int]([Math]::Ceiling($Value/[double]$Alignment)*$Alignment)}
function Value-Layout($Type,[string]$Side,[Collections.Generic.HashSet[string]]$Visiting) {
    $key=$Side+'|'+$Type.FullName
    if ($layoutCache.ContainsKey($key)) {return $layoutCache[$key]}
    if (!$Type.IsValueType -or $Type.IsEnum -or $Type.HasGenericParameters -or $Type.IsAutoLayout) {
        throw "Required layout is not a closed sequential/explicit numeric struct: $($Type.FullName)"
    }
    if (!$Visiting.Add($key)) {throw 'Recursive value-type layout'}
    $offset=0;$alignment=1;$fields=@()
    $pack=if ($Type.PackingSize -gt 0) {[int]$Type.PackingSize} else {8}
    foreach ($field in $Type.Fields) {
        if ($field.IsStatic) {continue}
        $primitive=@{'System.Boolean'=1;'System.SByte'=1;'System.Byte'=1;'System.Int16'=2;'System.UInt16'=2;'System.Char'=2;
            'System.Int32'=4;'System.UInt32'=4;'System.Single'=4;'System.Int64'=8;'System.UInt64'=8;'System.Double'=8}
        if ($primitive.ContainsKey($field.FieldType.FullName)) {$size=[int]$primitive[$field.FieldType.FullName];$natural=$size}
        else {
            $scope=Scope-Name $field.FieldType
            if ($scope -notin $names) {throw "Unexpected external field in numeric layout: $($field.FullName)"}
            $assembly=if ($Side -eq 'original') {$assemblies[$scope].original} else {$assemblies[$scope].implementation}
            $nested=Value-Layout (Find-Type $assembly $field.FieldType.FullName) $Side $Visiting
            $size=$nested.sizeBytes;$natural=$nested.alignment
        }
        $fieldAlignment=[Math]::Min($pack,$natural);$alignment=[Math]::Max($alignment,$fieldAlignment)
        $at=if ($Type.IsExplicitLayout) {[int]$field.Offset} else {Aligned $offset $fieldAlignment}
        if ($at -lt 0) {throw 'Explicit numeric layout lacks a field offset'}
        $annotations=@($field.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.FieldOffsetAttribute'})
        if ($Side -eq 'original' -and $annotations.Count) {
            if ($annotations.Count -ne 1) {throw 'Ambiguous original field offset annotation'}
            $annotated=@($annotations[0].Fields | Where-Object Name -EQ 'Offset')
            if ($annotated.Count -ne 1 -or [Convert]::ToInt32($annotated[0].Argument.Value,16) -ne $at) {
                throw "Original numeric field annotation disagrees with computed sequential layout: $($field.FullName)"
            }
        }
        $fields+=@([ordered]@{name=$field.Name;type=$field.FieldType.FullName;offset=$at;sizeBytes=$size})
        $offset=[Math]::Max($offset,$at+$size)
    }
    $size=[Math]::Max(1,(Aligned $offset $alignment))
    if ($Type.ClassSize -gt $size) {$size=[int]$Type.ClassSize}
    $result=[ordered]@{sizeBytes=$size;alignment=$alignment;packingSize=$pack;instanceFields=$fields}
    $Visiting.Remove($key) | Out-Null;$layoutCache[$key]=$result
    return $result
}
[xml]$project=Get-Content -LiteralPath $projectPath -Raw
$buildInputPaths=@($projectPath, (Join-Path $projectRoot 'Directory.Build.props'),
    (Join-Path $projectRoot 'tools/verify-renderstack-zone-geometry/Program.cs'),
    (Join-Path $projectRoot 'src/RenderStack/RenderStackStructure/Volumes/VolumeZoneGeometry.cs'))
$buildInputs=@($buildInputPaths | ForEach-Object {Get-Identity $_})
# Derive API use from a fresh compilation, never from a cached DLL paired with
# newer source fingerprints. Compilation does not execute the verifier.
$buildOutput=@(& dotnet build $projectPath --configuration Release --no-incremental --verbosity quiet 2>&1)
if ($LASTEXITCODE -ne 0) {throw "Geometry verifier compilation failed: $($buildOutput -join [Environment]::NewLine)"}
foreach ($inputIdentity in $buildInputs) {Check-Same $inputIdentity (Get-Identity $inputIdentity.path) 'Input changed during verifier compilation'}
$requiredTypes=@{};$requiredMethods=@{};$requiredFields=@{};$assemblies=@{};$layoutCache=@{};$apiMismatches=[Collections.Generic.List[string]]::new()
$verifier=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($verifierPath)
try {
    foreach ($name in $names) {
        $reference=@($project.Project.ItemGroup.Reference | Where-Object Include -EQ $name)
        if ($reference.Count -ne 1) {throw "Unexpected reference count for $name"}
        $implementationHint=[string]$reference[0].HintPath
        $implementation=if ([IO.Path]::IsPathRooted($implementationHint)) {[IO.Path]::GetFullPath($implementationHint)} else {[IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetDirectoryName($projectPath)) $implementationHint))}
        $expected=[IO.Path]::GetFullPath((Join-Path $implementationDirectory ($name+'.dll')))
        if ($implementation -ne $expected) {throw 'Implementation reference path differs from the selected installed Unity revision'}
        $original=Join-Path $originalDirectory ($name+'.dll')
        if (!$reference[0].OriginalHintPath -or !$reference[0].ImplementationReferenceProvenance) {throw 'Implementation references require explicit original/provenance routes'}
        $proofHint=[IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetDirectoryName($projectPath)) ([string]$reference[0].ImplementationReferenceProvenance)))
        if ($proofHint -ne $reportPath) {throw 'Implementation reference proof route differs'}
        if ($reference[0].OriginalHintPath) {
            $hint=[IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetDirectoryName($projectPath)) ([string]$reference[0].OriginalHintPath)))
            if ($hint -ne [IO.Path]::GetFullPath($original)) {throw 'Original client reference path differs'}
        }
        $assemblies[$name]=@{original=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($original);implementation=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($implementation);
            originalPath=$original;implementationPath=$implementation}
        if ($assemblies[$name].original.Name.Name -ne $name -or $assemblies[$name].implementation.Name.Name -ne $name) {throw 'Reference assembly simple name differs'}
    }
    foreach ($type in $verifier.MainModule.GetTypes()) {
        foreach ($field in $type.Fields) {Add-TypeReference $field.FieldType}
        foreach ($method in $type.Methods) {
            Add-TypeReference $method.ReturnType
            foreach ($parameter in $method.Parameters) {Add-TypeReference $parameter.ParameterType}
            if (!$method.HasBody) {continue}
            foreach ($local in $method.Body.Variables) {Add-TypeReference $local.VariableType}
            foreach ($instruction in $method.Body.Instructions) {
                $operand=$instruction.Operand
                if ($operand -is [Mono.Cecil.TypeReference]) {Add-TypeReference $operand}
                elseif ($operand -is [Mono.Cecil.MethodReference]) {
                    if ($operand -is [Mono.Cecil.GenericInstanceMethod]) {foreach ($argument in $operand.GenericArguments) {Add-TypeReference $argument};$operand=$operand.ElementMethod}
                    Add-TypeReference $operand.DeclaringType;Add-TypeReference $operand.ReturnType
                    foreach ($parameter in $operand.Parameters) {Add-TypeReference $parameter.ParameterType}
                    $scope=Scope-Name $operand.DeclaringType
                    if ($scope -in $names) {$requiredMethods[$scope+'|'+$operand.FullName]=$operand}
                }
                elseif ($operand -is [Mono.Cecil.FieldReference]) {
                    Add-TypeReference $operand.DeclaringType;Add-TypeReference $operand.FieldType
                    $scope=Scope-Name $operand.DeclaringType
                    if ($scope -in $names) {$requiredFields[$scope+'|'+$operand.FullName]=$operand}
                }
            }
        }
    }
    foreach ($expected in @('Unity.Mathematics.float3','Unity.Mathematics.float4','Unity.Mathematics.float4x4','UnityEngine.Matrix4x4')) {
        if (@($requiredTypes.Values | Where-Object FullName -CEQ $expected).Count -ne 1) {throw "Required numeric type is missing from verifier IL: $expected"}
    }
    $sourceInputs=@($project.Project.ItemGroup.Compile | ForEach-Object {
        $source=[IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetDirectoryName($projectPath)) ([string]$_.Include)))
        Get-Identity $source
    } | Sort-Object {$_.path})
    $expectedSources=@([IO.Path]::GetFullPath((Join-Path $projectRoot 'src/RenderStack/RenderStackStructure/Volumes/VolumeZoneGeometry.cs')),
        [IO.Path]::GetFullPath((Join-Path $projectRoot 'tools/verify-renderstack-zone-geometry/Program.cs'))) | Sort-Object
    Check-Same @($sourceInputs | ForEach-Object path) @($expectedSources) 'Bound verifier source scope'
    $rows=@()
    foreach ($name in $names) {
        $pair=$assemblies[$name];$types=@();$methods=@();$fields=@()
        foreach ($key in @($requiredTypes.Keys | Sort-Object)) {
            if (!$key.StartsWith($name+'|')) {continue}
            $reference=$requiredTypes[$key];$original=Find-Type $pair.original $reference.FullName;$implementation=Find-Type $pair.implementation $reference.FullName
            $typeShape=Type-Shape $original;Check-Same $typeShape (Type-Shape $implementation) ('Required type '+$reference.FullName)
            $layout=$null
            if ($original.IsValueType) {
                $layout=Value-Layout $original 'original' ([Collections.Generic.HashSet[string]]::new())
                Check-Same $layout (Value-Layout $implementation 'implementation' ([Collections.Generic.HashSet[string]]::new())) ('Required value layout '+$reference.FullName)
                $originalFields=@($original.Fields | Where-Object {!$_.IsStatic} | ForEach-Object {Field-Shape $_})
                $implementationFields=@($implementation.Fields | Where-Object {!$_.IsStatic} | ForEach-Object {Field-Shape $_})
                Check-Same $originalFields $implementationFields ('Required instance field order/contracts '+$reference.FullName)
            }
            $types+=@([ordered]@{name=$reference.FullName;status='matched-selected-type-and-layout';shape=$typeShape;layout=$layout})
        }
        foreach ($key in @($requiredMethods.Keys | Sort-Object)) {
            if (!$key.StartsWith($name+'|')) {continue}
            $reference=$requiredMethods[$key];$left=Find-Type $pair.original $reference.DeclaringType.FullName;$right=Find-Type $pair.implementation $reference.DeclaringType.FullName
            $a=@($left.Methods | Where-Object FullName -CEQ $reference.FullName);$b=@($right.Methods | Where-Object FullName -CEQ $reference.FullName)
            if ($a.Count -ne 1 -or $b.Count -ne 1) {$apiMismatches.Add("Required method signature missing/ambiguous: $($reference.FullName)");continue}
            $shape=Method-Shape $a[0];Check-Same $shape (Method-Shape $b[0]) ('Required method '+$reference.FullName)
            $methods+=@([ordered]@{signature=$reference.FullName;status='matched-selected-method';shape=$shape})
        }
        foreach ($key in @($requiredFields.Keys | Sort-Object)) {
            if (!$key.StartsWith($name+'|')) {continue}
            $reference=$requiredFields[$key];$left=Find-Type $pair.original $reference.DeclaringType.FullName;$right=Find-Type $pair.implementation $reference.DeclaringType.FullName
            $a=@($left.Fields | Where-Object FullName -CEQ $reference.FullName);$b=@($right.Fields | Where-Object FullName -CEQ $reference.FullName)
            if ($a.Count -ne 1 -or $b.Count -ne 1) {throw "Required field signature missing/ambiguous: $($reference.FullName)"}
            $shape=Field-Shape $a[0];Check-Same $shape (Field-Shape $b[0]) ('Required field '+$reference.FullName)
            $fields+=@([ordered]@{signature=$reference.FullName;status='matched-selected-field';shape=$shape})
        }
        if ($types.Count -eq 0 -or $methods.Count -eq 0) {throw "Reference lacks required IL-derived API use: $name"}
        $originalIdentity=Get-Identity $pair.originalPath;$originalIdentity.identity=$pair.original.Name.FullName
        $implementationIdentity=Get-Identity $pair.implementationPath;$implementationIdentity.identity=$pair.implementation.Name.FullName
        $rows+=@([ordered]@{assembly=$name;original=$originalIdentity;implementation=$implementationIdentity;
            requiredTypes=$types;requiredMethods=$methods;requiredFields=$fields})
    }
    if ($apiMismatches.Count) {throw ($apiMismatches -join "`n")}
    foreach ($inputIdentity in $buildInputs) {Check-Same $inputIdentity (Get-Identity $inputIdentity.path) 'Input changed during required API inspection'}
    $report=[ordered]@{schemaVersion=1;status='passed';scope='Verifier-only selected external API and numeric data layout comparison; implementation files remain unmodified.';
        verifierProject=(Get-Identity $projectPath);verifierAssembly=(Get-Identity $verifierPath);verifierSources=$sourceInputs;buildProperties=(Get-Identity (Join-Path $projectRoot 'Directory.Build.props'));tool=(Get-Identity $PSCommandPath);cecil=(Get-Identity $cecilPath);
        requiredApiFromVerifierIL=$true;behaviorEquivalenceVerified=$false;references=$rows;
        buildVerification=[ordered]@{configuration='Release';noIncremental=$true;verifierExecuted=$false;sourceInputs=$buildInputs;verifierAssembly=(Get-Identity $verifierPath)};
        counts=[ordered]@{assemblies=$rows.Count;types=$requiredTypes.Count;methods=$requiredMethods.Count;fields=$requiredFields.Count};
        limitations=@('Only external APIs/types directly referenced by the compiled geometry verifier IL and recursive numeric instance layouts are compared; unused members and complete assembly APIs are not claimed equivalent.',
            'Matching signatures, field order, constants and computed sequential/explicit numeric layout do not establish identical external method behavior or identical original code generation.',
            'The implementation DLLs are independently identified editor artifacts. Original game, Unity native engine and unverified code are not launched by this audit.',
            'BCL assembly scope names are excluded from logical type signatures; referenced Unity assembly names and complete original/implementation file identities are retained.',
            'Computed numeric layouts use managed scalar sizes, declared packing and original dummy FieldOffset annotations when present. Runtime marshalling layouts and platform-dependent object layouts are outside scope.')}
    if ($VerifyExisting) {
        $old=Get-Content -LiteralPath $reportPath -Raw | ConvertFrom-Json -AsHashtable
        Check-Same $old $report 'Existing math reference proof'
    } else {[IO.File]::WriteAllText($reportPath,(ConvertTo-Json -InputObject $report -Depth 80)+"`n")}
    ConvertTo-Json -InputObject ([ordered]@{status='passed';proof=$reportPath;assemblies=$rows.Count;types=$requiredTypes.Count;methods=$requiredMethods.Count;fields=$requiredFields.Count;behaviorEquivalenceVerified=$false}) -Compress
} finally {
    $verifier.Dispose()
    foreach ($pair in $assemblies.Values) {$pair.original.Dispose();$pair.implementation.Dispose()}
}
