[CmdletBinding()]
param(
    [string]$GameRoot = (Join-Path $PSScriptRoot '../../..')
)

$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$resolvedGameRoot = (Resolve-Path -LiteralPath $GameRoot).Path
$seedPath = Join-Path $projectRoot 'evidence/reconstruction-seed.json'
$seed = Get-Content -LiteralPath $seedPath -Raw | ConvertFrom-Json
$binaryPath = Join-Path $resolvedGameRoot 'GameAssembly.dll'
$binaryHash = (Get-FileHash -LiteralPath $binaryPath -Algorithm SHA256).Hash.ToLowerInvariant()
if ($binaryHash -ne $seed.artifacts.nativeBinary.sha256) {
    throw 'Current GameAssembly.dll differs from the reviewed native target.'
}

$rva = [Convert]::ToUInt32($seed.methodIdentity.rva.Substring(2), 16)
$stream = [IO.File]::OpenRead($binaryPath)
$reader = [IO.BinaryReader]::new($stream)
try {
    if ($reader.ReadUInt16() -ne 0x5A4D) { throw 'Expected DOS MZ header.' }
    $stream.Position = 0x3C
    $peOffset = $reader.ReadUInt32()
    $stream.Position = $peOffset
    if ($reader.ReadUInt32() -ne 0x4550) { throw 'Expected PE signature.' }
    if ($reader.ReadUInt16() -ne 0x8664) { throw 'Expected AMD64 native target.' }
    $sectionCount = $reader.ReadUInt16()
    $stream.Position = $peOffset + 20
    $optionalSize = $reader.ReadUInt16()
    $stream.Position = $peOffset + 24
    if ($reader.ReadUInt16() -ne 0x20B) { throw 'Expected PE32+ optional header.' }
    $sectionTable = $peOffset + 24 + $optionalSize
    $matchedSection = $null
    for ($i = 0; $i -lt $sectionCount; $i++) {
        $stream.Position = $sectionTable + 40 * $i
        $name = [Text.Encoding]::ASCII.GetString($reader.ReadBytes(8)).TrimEnd([char]0)
        $virtualSize = $reader.ReadUInt32()
        $virtualAddress = $reader.ReadUInt32()
        $rawSize = $reader.ReadUInt32()
        $rawPointer = $reader.ReadUInt32()
        if ($rva -ge $virtualAddress -and [uint64]$rva -lt [uint64]$virtualAddress + $rawSize) {
            if ($null -ne $matchedSection) { throw 'RVA maps ambiguously to multiple sections.' }
            $matchedSection = [ordered]@{
                name = $name
                virtualAddress = ('0x{0:X}' -f $virtualAddress)
                virtualSize = $virtualSize
                rawSize = $rawSize
                rawPointer = ('0x{0:X}' -f $rawPointer)
                fileOffset = [uint64]$rawPointer + ($rva - $virtualAddress)
            }
        }
    }
    if ($null -eq $matchedSection) { throw 'Native method RVA has no file-backed section.' }
    if ($matchedSection.fileOffset -ne [Convert]::ToUInt64($seed.methodIdentity.fileOffset.Substring(2), 16)) {
        throw 'Fresh PE mapping differs from the seed file offset.'
    }
    $stream.Position = $matchedSection.fileOffset
    $nativeBytes = $reader.ReadBytes($seed.nativeBody.byteCount)
    $nativeHex = [Convert]::ToHexString($nativeBytes)
    if ($nativeHex -ne $seed.nativeBody.bytesHex) { throw 'Reviewed native instruction bytes changed.' }
}
finally {
    $reader.Dispose()
}

$fixturePath = Join-Path $projectRoot 'probe/Unity/Assets/PlayerEnumsBehavioralProbe.cs'
$fixtureText = Get-Content -LiteralPath $fixturePath -Raw
$fixtureMatch = [regex]::Match($fixtureText, 'OriginalBody\s*=\s*\{(?<bytes>.*?)\}', 'Singleline')
if (-not $fixtureMatch.Success) { throw 'Could not locate native instruction fixture.' }
$fixtureHex = ([regex]::Matches($fixtureMatch.Groups['bytes'].Value, '0x([0-9A-Fa-f]{2})') |
    ForEach-Object { $_.Groups[1].Value }) -join ''
if ($fixtureHex -ne $nativeHex) { throw 'Probe instruction fixture differs from the original native bytes.' }

$inputRecords = @()
foreach ($entry in @(
    @{ role = 'dump'; path = (Join-Path $resolvedGameRoot 'IL2CPP Dump/dump.cs'); expected = $seed.artifacts.dump.sha256 },
    @{ role = 'script'; path = (Join-Path $resolvedGameRoot 'IL2CPP Dump/script.json'); expected = $seed.artifacts.script.sha256 },
    @{ role = 'dummyAssemblyDeclarationOnly'; path = (Join-Path $resolvedGameRoot 'IL2CPP Dump/DummyDll/PlayerEnums.dll'); expected = $null }
)) {
    $hash = (Get-FileHash -LiteralPath $entry.path -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($entry.expected -and $hash -ne $entry.expected) { throw "Reference artifact changed: $($entry.role)" }
    $inputRecords += [ordered]@{ role = $entry.role; path = $entry.path; sha256 = $hash }
}

$assemblyIdentity = [Reflection.AssemblyName]::GetAssemblyName($inputRecords[2].path).FullName
$sourcePaths = @(
    'Directory.Build.props',
    'src/PlayerEnums/PlayerEnums.csproj',
    'src/PlayerEnums/package.json',
    'src/PlayerEnums/Runtime/PlayerEnums.asmdef',
    'src/PlayerEnums/Runtime/CollidersHelper.cs',
    'src/PlayerEnums/Runtime/EBodyPartColliderType.cs',
    'probe/Unity/Assets/PlayerEnumsBehavioralProbe.cs',
    'probe/Unity/Assets/PlayerEnumsContractProbe.cs',
    'tools/verify-player-enums/VerifyPlayerEnums.csproj',
    'tools/verify-player-enums/Program.cs',
    'tools/Test-PlayerEnumsSlice.ps1'
) + @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'src/PlayerEnums/Runtime') -Recurse -File |
    ForEach-Object { [IO.Path]::GetRelativePath($projectRoot, $_.FullName) })
$sourceFiles = $sourcePaths | Sort-Object -Unique | ForEach-Object {
    $path = Join-Path $projectRoot $_
    [ordered]@{ path = $_; sha256 = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant() }
}

$artifactRoot = Join-Path $projectRoot 'out/managed-verification'
New-Item -ItemType Directory -Path $artifactRoot -Force | Out-Null
$managedOutput = @(& dotnet run --project (Join-Path $projectRoot 'tools/verify-player-enums/VerifyPlayerEnums.csproj') --configuration Release --artifacts-path $artifactRoot 2>&1)
$managedExitCode = $LASTEXITCODE
$managedOutput | Set-Content -LiteralPath (Join-Path $artifactRoot 'managed.log') -Encoding utf8
if ($managedExitCode -ne 0) { throw "Managed behavior verification failed with exit code $managedExitCode." }
$marker = $managedOutput | Where-Object { $_ -match '^PLAYER_ENUMS_MANAGED_OK cases=(\d+)$' } | Select-Object -Last 1
if (-not $marker -or $marker -notmatch 'cases=(\d+)') { throw 'Managed behavior verification success marker missing.' }
$cases = [int]$Matches[1]
if ($cases -ne 65678) { throw "Unexpected verification case count: $cases" }
$contractMarker = $managedOutput | Where-Object { $_ -match '^PLAYER_ENUMS_CONTRACT_MANAGED_OK checks=(\d+)$' } | Select-Object -Last 1
if (-not $contractMarker -or $contractMarker -notmatch 'checks=(\d+)') { throw 'Managed assembly contract marker missing.' }
$contractChecks = [int]$Matches[1]

$result = [ordered]@{
    schemaVersion = 2
    evidenceKind = 'Ordinary shell inspection and reconstructed managed execution; not a REA Evidence record.'
    nativeBinary = [ordered]@{ path = $binaryPath; sha256 = $binaryHash }
    seed = [ordered]@{ path = 'evidence/reconstruction-seed.json'; sha256 = (Get-FileHash -LiteralPath $seedPath -Algorithm SHA256).Hash.ToLowerInvariant() }
    method = [ordered]@{ assembly = 'PlayerEnums.dll'; type = 'CollidersHelper'; signature = 'public static bool IsHeadCollider(this EBodyPartColliderType colliderType)'; rva = $seed.methodIdentity.rva; section = $matchedSection; byteCount = $nativeBytes.Length; bytesHex = $nativeHex; bytesSha256 = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($nativeBytes)).ToLowerInvariant() }
    referenceArtifacts = $inputRecords
    observedDummyAssemblyIdentity = $assemblyIdentity
    sourceFiles = $sourceFiles
    managedVerification = [ordered]@{ exitCode = $managedExitCode; cases = $cases; contractChecks = $contractChecks; marker = [string]$marker; contractMarker = [string]$contractMarker; log = 'out/managed-verification/managed.log'; includesProbeCodeInAssembly = $false }
    executionBoundary = [ordered]@{ originalGameExecuted = $false; originalNativeFunctionCalled = $false; nativeBytesExecutedAsCode = $false; reconstructedManagedCodeExecuted = $true }
    limitations = @('The native fixture is interpreted as instructions, not executed on a CPU.', 'The 65536 pseudo-random cases are sampled, not exhaustive int32 enumeration.', 'The managed verifier references the real PlayerEnums library project. Its .NET host is separate from Unity IL2CPP execution.', 'This run does not establish existing-client DLL/metadata compatibility.')
}
$resultPath = Join-Path $artifactRoot 'result.json'
$result | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $resultPath -Encoding utf8
Write-Output "PLAYER_ENUMS_SLICE_OK cases=$cases evidence=$resultPath"
