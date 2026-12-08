param([string]$CecilPath,[string]$OriginalPath,[string]$RecoveredPath,[string]$OutputPath)
$ErrorActionPreference='Stop'
Add-Type -LiteralPath $CecilPath
function Attrs($value) {
    return ,@($value.CustomAttributes | Where-Object { $_.AttributeType.Namespace -ne 'Il2CppDummyDll' } | ForEach-Object {
        $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())
    } | Sort-Object)
}
function Generics($value) {
    return ,@($value.GenericParameters | ForEach-Object {
        [ordered]@{name=$_.Name;flags=[int]$_.Attributes;constraints=@($_.Constraints | ForEach-Object {$_.ConstraintType.FullName});attributes=(Attrs $_)}
    })
}
function Params($value) {
    return ,@($value.Parameters | ForEach-Object {
        [ordered]@{name=$_.Name;type=$_.ParameterType.FullName;flags=[int]$_.Attributes;hasConstant=$_.HasConstant;constant=$_.Constant;attributes=(Attrs $_)}
    })
}
$records=foreach($path in @($OriginalPath,$RecoveredPath)) {
    $assembly=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)
    try {
        [ordered]@{
            path=$path;identity=$assembly.Name.FullName;attributes=(Attrs $assembly);references=@($assembly.MainModule.AssemblyReferences | ForEach-Object FullName)
            types=@($assembly.MainModule.GetTypes() | ForEach-Object {
                $t=$_
                [ordered]@{
                    name=$t.FullName;token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());flags=[int]$t.Attributes
                    parent=$t.BaseType.FullName;interfaces=@($t.Interfaces | ForEach-Object {$_.InterfaceType.FullName})
                    genericParameters=(Generics $t);attributes=(Attrs $t)
                    fields=@($t.Fields | ForEach-Object {
                        [ordered]@{name=$_.Name;type=$_.FieldType.FullName;flags=[int]$_.Attributes;hasConstant=$_.HasConstant;constant=$_.Constant;attributes=(Attrs $_)}
                    })
                    properties=@($t.Properties | ForEach-Object {
                        [ordered]@{name=$_.Name;type=$_.PropertyType.FullName;flags=[int]$_.Attributes;get=$_.GetMethod.FullName;set=$_.SetMethod.FullName;parameters=(Params $_);attributes=(Attrs $_)}
                    })
                    events=@($t.Events | ForEach-Object {
                        [ordered]@{name=$_.Name;type=$_.EventType.FullName;flags=[int]$_.Attributes;add=$_.AddMethod.FullName;remove=$_.RemoveMethod.FullName;raise=$_.InvokeMethod.FullName;attributes=(Attrs $_)}
                    })
                    methods=@($t.Methods | ForEach-Object {
                        [ordered]@{signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());flags=[int]$_.Attributes;implementationFlags=[int]$_.ImplAttributes;parameters=(Params $_);genericParameters=(Generics $_);attributes=(Attrs $_);body=@($_.Body.Instructions | ForEach-Object ToString)}
                    })
                }
            })
        }
    } finally {$assembly.Dispose()}
}
ConvertTo-Json -InputObject @($records) -Depth 30 | Set-Content -LiteralPath $OutputPath -Encoding utf8
