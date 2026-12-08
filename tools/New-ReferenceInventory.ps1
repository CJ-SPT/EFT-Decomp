[CmdletBinding()]
param(
    [string]$GameRoot = (Join-Path $PSScriptRoot '..\..\..'),
    [string]$OutputPath = (Join-Path $PSScriptRoot '..\evidence\reference-inventory.json')
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# All source artifacts are opened read-only. Only the inventory destination is written.
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$gameRootPath = (Resolve-Path -LiteralPath $GameRoot).ProviderPath
$outputFullPath = [IO.Path]::GetFullPath($OutputPath)
$projectPrefix = $projectRoot.TrimEnd('\', '/') + [IO.Path]::DirectorySeparatorChar
if (-not $outputFullPath.StartsWith($projectPrefix, [StringComparison]::OrdinalIgnoreCase)) {
    throw "OutputPath must be a file below $projectRoot"
}
if ([IO.Path]::GetExtension($outputFullPath) -ne '.json') {
    throw 'OutputPath must have a .json extension.'
}

function Assert-OrdinaryDestination {
    param([string]$Path)
    $candidatePath = $Path
    while ($candidatePath.StartsWith($projectPrefix, [StringComparison]::OrdinalIgnoreCase) -or
           $candidatePath.Equals($projectRoot, [StringComparison]::OrdinalIgnoreCase)) {
        if (Test-Path -LiteralPath $candidatePath) {
            $candidateItem = Get-Item -LiteralPath $candidatePath -Force
            if (($candidateItem.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0) {
                throw "Inventory output cannot traverse a reparse point: $candidatePath"
            }
        }
        $candidatePath = [IO.Path]::GetDirectoryName($candidatePath)
    }
}
Assert-OrdinaryDestination -Path $outputFullPath

function Get-ArtifactRecord {
    param([string]$RelativePath, [bool]$Required)
    $artifactPath = Join-Path $gameRootPath $RelativePath
    if (-not (Test-Path -LiteralPath $artifactPath -PathType Leaf)) {
        if ($Required) { throw "Required reference artifact is missing: $artifactPath" }
        return [ordered]@{ path = $RelativePath.Replace('\', '/'); status = 'missing'; required = $Required }
    }
    $artifactItem = Get-Item -LiteralPath $artifactPath
    $beforeLength = $artifactItem.Length
    $beforeWriteTime = $artifactItem.LastWriteTimeUtc
    $digest = (Get-FileHash -LiteralPath $artifactPath -Algorithm SHA256).Hash.ToLowerInvariant()
    $artifactItem.Refresh()
    if ($artifactItem.Length -ne $beforeLength -or $artifactItem.LastWriteTimeUtc -ne $beforeWriteTime) {
        throw "Reference artifact changed during inventory: $artifactPath"
    }
    return [ordered]@{
        path = $RelativePath.Replace('\', '/')
        status = 'present'
        required = $Required
        length = $beforeLength
        sha256 = $digest
        file_version = $artifactItem.VersionInfo.FileVersion
        product_version = $artifactItem.VersionInfo.ProductVersion
    }
}

function Get-MetadataHeader {
    param([string]$RelativePath)
    $metadataPath = Join-Path $gameRootPath $RelativePath
    if (-not (Test-Path -LiteralPath $metadataPath -PathType Leaf)) {
        return [ordered]@{ path = $RelativePath.Replace('\', '/'); status = 'missing' }
    }
    $metadataStream = [IO.File]::Open($metadataPath, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::Read)
    try {
        $header = [byte[]]::new(8)
        $bytesRead = $metadataStream.Read($header, 0, $header.Length)
        if ($bytesRead -ne 8) { throw "Metadata header is shorter than eight bytes: $metadataPath" }
        $magic = [BitConverter]::ToUInt32($header, 0)
        $secondWord = [BitConverter]::ToUInt32($header, 4)
        $standardMagic = ($magic -eq [Convert]::ToUInt32('FAB11BAF', 16))
        return [ordered]@{
            path = $RelativePath.Replace('\', '/')
            status = 'present'
            magic = ('0x{0:X8}' -f $magic)
            second_word_raw = ('0x{0:X8}' -f $secondWord)
            standard_il2cpp_magic = $standardMagic
            version = if ($standardMagic) { $secondWord } else { $null }
            scope = 'Eight-byte little-endian header only. Version is interpreted only with standard magic; no format support, table validity, artifact pairing, or method behavior is established.'
        }
    }
    finally { $metadataStream.Dispose() }
}

function Get-DumpSummary {
    $dumpPath = Join-Path $gameRootPath 'IL2CPP Dump\dump.cs'
    if (-not (Test-Path -LiteralPath $dumpPath -PathType Leaf)) {
        return [ordered]@{ status = 'missing'; path = 'IL2CPP Dump/dump.cs' }
    }
    $images = [Collections.Generic.List[object]]::new()
    $typeCount = 0
    $largestTypeIndex = -1
    foreach ($line in [IO.File]::ReadLines($dumpPath)) {
        if ($line -match '^// Image (?<index>\d+): (?<name>.+) - (?<start>\d+)$') {
            $images.Add([ordered]@{
                index = [int]$Matches.index
                name = $Matches.name
                type_start_index = [int]$Matches.start
            })
        }
        if ($line -match '// TypeDefIndex: (?<index>\d+)') {
            $typeCount++
            $largestTypeIndex = [Math]::Max($largestTypeIndex, [int]$Matches.index)
        }
    }
    for ($imageIndex = 0; $imageIndex -lt $images.Count; $imageIndex++) {
        $nextStart = if ($imageIndex + 1 -lt $images.Count) {
            $images[$imageIndex + 1].type_start_index
        } else { $largestTypeIndex + 1 }
        $images[$imageIndex]['type_count_from_boundaries'] = $nextStart - $images[$imageIndex].type_start_index
    }
    return [ordered]@{
        status = 'present'
        path = 'IL2CPP Dump/dump.cs'
        image_header_count = $images.Count
        type_definition_marker_count = $typeCount
        largest_type_index = $largestTypeIndex
        images = $images.ToArray()
        scope = 'Text markers and image boundaries in an existing dump; generation identity and method behavior are not proved.'
    }
}

function Get-AssemblyDirectorySummary {
    param([string]$RelativePath)
    $assemblyDirectory = Join-Path $gameRootPath $RelativePath
    if (-not (Test-Path -LiteralPath $assemblyDirectory -PathType Container)) {
        return [ordered]@{ path = $RelativePath.Replace('\', '/'); status = 'missing'; dll_count = $null }
    }
    $assemblyNames = @(Get-ChildItem -LiteralPath $assemblyDirectory -Filter '*.dll' -File | Sort-Object Name | ForEach-Object Name)
    $otherFiles = @(Get-ChildItem -LiteralPath $assemblyDirectory -File | Where-Object Extension -NE '.dll' | Sort-Object Name | ForEach-Object Name)
    return [ordered]@{
        path = $RelativePath.Replace('\', '/')
        status = 'present'
        dll_count = $assemblyNames.Count
        names = $assemblyNames
        other_files = $otherFiles
        scope = 'Immediate files only; DLL extension counts do not establish managed assembly identity.'
    }
}

$specifications = @(
    @('GameAssembly.dll', $true),
    @('GameAssembly.dll.spt-bak', $false),
    @('UnityPlayer.dll', $true),
    @('EscapeFromTarkov.exe', $true),
    @('EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat', $true),
    @('EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat.spt-bak', $false),
    @('IL2CPP Dump\dump.cs', $false),
    @('IL2CPP Dump\script.json', $false),
    @('IL2CPP Dump\il2cpp.h', $false),
    @('EscapeFromTarkov_Data\ScriptingAssemblies.json', $false),
    @('EscapeFromTarkov_Data\RuntimeInitializeOnLoads.json', $false),
    @('EscapeFromTarkov_Data\boot.config', $false),
    @('EscapeFromTarkov_Data\Plugins\x86_64\lib_burst_generated.dll', $false)
)
$artifacts = [Collections.Generic.List[object]]::new()
foreach ($specification in $specifications) {
    $artifacts.Add((Get-ArtifactRecord -RelativePath $specification[0] -Required $specification[1]))
}
$byPath = @{}
foreach ($artifact in $artifacts) { $byPath[$artifact.path] = $artifact }
$comparisons = foreach ($pair in @(
    @('GameAssembly.dll', 'GameAssembly.dll.spt-bak'),
    @('EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat', 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat.spt-bak')
)) {
    $current = $byPath[$pair[0]]
    $backup = $byPath[$pair[1]]
    [ordered]@{
        current = $pair[0]
        backup = $pair[1]
        comparison = if ($backup.status -ne 'present') { 'backup_missing' }
                     elseif ($current.sha256 -eq $backup.sha256) { 'identical_bytes' }
                     else { 'different_bytes' }
        backup_provenance = 'Filename denotes a backup; original/vanilla build provenance is unverified.'
    }
}

$runtimePath = Join-Path $gameRootPath 'EscapeFromTarkov_Data\RuntimeInitializeOnLoads.json'
$runtimeSummary = if (Test-Path -LiteralPath $runtimePath -PathType Leaf) {
    $runtimeData = Get-Content -LiteralPath $runtimePath -Raw | ConvertFrom-Json
    $entries = @($runtimeData.root)
    $groups = @($entries | Group-Object assemblyName | Sort-Object Name | ForEach-Object {
        [ordered]@{ assembly_name = $_.Name; initializer_count = $_.Count }
    })
    [ordered]@{ status = 'present'; initializer_count = $entries.Count; by_assembly = $groups }
} else { [ordered]@{ status = 'missing' } }

$scriptingPath = Join-Path $gameRootPath 'EscapeFromTarkov_Data\ScriptingAssemblies.json'
$scriptingSummary = if (Test-Path -LiteralPath $scriptingPath -PathType Leaf) {
    $scriptingData = Get-Content -LiteralPath $scriptingPath -Raw | ConvertFrom-Json
    [ordered]@{ status = 'present'; assembly_count = @($scriptingData.names).Count; names = @($scriptingData.names) }
} else { [ordered]@{ status = 'missing' } }

$inventory = [ordered]@{
    schema_version = 1
    generated_at_utc = [DateTime]::UtcNow.ToString('o')
    game_root = $gameRootPath
    scope = 'Static local reference inventory. No game execution, installation, binary modification, or pairing/authenticity proof.'
    artifacts = $artifacts.ToArray()
    current_backup_comparisons = @($comparisons)
    metadata_headers = @(
        Get-MetadataHeader 'EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat'
        Get-MetadataHeader 'EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat.spt-bak'
    )
    dump_summary = Get-DumpSummary
    managed_assembly_directories = @(
        Get-AssemblyDirectorySummary 'IL2CPP Dump\DummyDll'
        Get-AssemblyDirectorySummary 'BepInEx\interop'
    )
    scripting_assemblies = $scriptingSummary
    runtime_initializers = $runtimeSummary
}

$outputDirectory = [IO.Path]::GetDirectoryName($outputFullPath)
Assert-OrdinaryDestination -Path $outputFullPath
$null = [IO.Directory]::CreateDirectory($outputDirectory)
$temporaryPath = Join-Path $outputDirectory ('.reference-inventory.' + [Guid]::NewGuid().ToString('N') + '.tmp')
try {
    [IO.File]::WriteAllText($temporaryPath, ($inventory | ConvertTo-Json -Depth 12) + [Environment]::NewLine, [Text.UTF8Encoding]::new($false))
    $null = Get-Content -LiteralPath $temporaryPath -Raw | ConvertFrom-Json
    Assert-OrdinaryDestination -Path $outputFullPath
    Move-Item -LiteralPath $temporaryPath -Destination $outputFullPath -Force
}
finally {
    if (Test-Path -LiteralPath $temporaryPath -PathType Leaf) {
        Remove-Item -LiteralPath $temporaryPath
    }
}
Write-Output "Reference inventory saved: $outputFullPath"
