[CmdletBinding()]
param(
    [string]$UnityEditor,
    [switch]$RunProbe,
    [ValidateRange(60, 3600)]
    [int]$EditorTimeoutSeconds = 900
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$profile = Get-Content -LiteralPath (Join-Path $projectRoot 'config/build-profile.json') -Raw | ConvertFrom-Json
if ([string]::IsNullOrWhiteSpace($UnityEditor)) { $UnityEditor = $profile.unityEditor }
$editorFile = Get-Item -LiteralPath $UnityEditor
if ($editorFile.VersionInfo.ProductVersion -ne $profile.editorProductVersion) {
    throw "Editor identity changed. Review config/build-profile.json before building. Observed: $($editorFile.VersionInfo.ProductVersion)"
}

$unityProject = Join-Path $projectRoot 'probe/Unity'
$runName = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0, 8)
$runDirectory = Join-Path $projectRoot "out/probe/$runName"
$playerDirectory = Join-Path $runDirectory 'player'
New-Item -ItemType Directory -Path $playerDirectory -Force | Out-Null
$editorLog = Join-Path $runDirectory 'Editor.log'
$playerPath = Join-Path $playerDirectory 'PipelineProbe.exe'
$inputPaths = @('config/build-profile.json', 'tools/Build-CompilerProbe.ps1', 'tools/inspect_registration.py',
    'tools/inspect_metadata107.py', 'tools/inspect_type_contracts.py', 'tools/verify_player_enums_contract.py', 'GameAssembly.sln',
    'Directory.Build.props', 'build/GameAssembly.Native.proj') + @(
    @('managed', 'probe/Unity/Assets', 'probe/Unity/Packages', 'probe/Unity/ProjectSettings') |
        ForEach-Object { Get-ChildItem -LiteralPath (Join-Path $projectRoot $_) -Recurse -File } |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' } |
        ForEach-Object { [IO.Path]::GetRelativePath($projectRoot, $_.FullName) }
)
$sourceInputs = $inputPaths | Sort-Object -Unique |
    ForEach-Object {
        $inputPath = Join-Path $projectRoot $_
        $snapshotPath = Join-Path $runDirectory "inputs/$_"
        New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($snapshotPath)) -Force | Out-Null
        Copy-Item -LiteralPath $inputPath -Destination $snapshotPath
        [ordered]@{ path = $_; snapshotPath = $snapshotPath; sha256 = (Get-FileHash -LiteralPath $snapshotPath -Algorithm SHA256).Hash.ToLowerInvariant() }
    }
Write-Output "Building isolated IL2CPP probe: $runDirectory"
Write-Output "Game compatibility is unproven; editor and game player revision hashes differ."

$editorProcess = Start-Process -FilePath $editorFile.FullName -WindowStyle Hidden -PassThru -ArgumentList @(
    '-batchmode', '-nographics', '-quit', '-buildTarget', 'Win64',
    '-projectPath', ('"{0}"' -f $unityProject),
    '-logFile', ('"{0}"' -f $editorLog),
    '-executeMethod', 'ClientReimplementation.Editor.BuildProbe.BuildWindows',
    '-probeOutputPath', ('"{0}"' -f $playerPath)
)
$editorTimer = [Diagnostics.Stopwatch]::StartNew()
while (!$editorProcess.WaitForExit(1000)) {
    if ($editorTimer.Elapsed.TotalSeconds -gt $EditorTimeoutSeconds) {
        Stop-Process -Id $editorProcess.Id -ErrorAction SilentlyContinue
        throw "Compiler probe exceeded $EditorTimeoutSeconds seconds. Inspect $editorLog"
    }
}
$editorProcess.Refresh()
if ($editorProcess.ExitCode -ne 0 -or !(Test-Path -LiteralPath $playerPath) -or
    !(Select-String -LiteralPath $editorLog -SimpleMatch 'PIPELINE_PROBE_BUILD_OK' -Quiet)) {
    if (Test-Path -LiteralPath $editorLog) { Get-Content -LiteralPath $editorLog -Tail 60 | Write-Output }
    throw "Compiler probe failed. Inspect $editorLog"
}

$artifactPaths = @(
    $playerPath,
    (Join-Path $playerDirectory 'GameAssembly.dll'),
    (Join-Path $playerDirectory 'UnityPlayer.dll'),
    (Join-Path $playerDirectory 'PipelineProbe_Data/il2cpp_data/Metadata/global-metadata.dat'),
    (Join-Path $playerDirectory 'build-settings.txt')
)
$artifacts = @($artifactPaths | ForEach-Object {
    $item = Get-Item -LiteralPath $_
    [ordered]@{ path = $item.FullName; bytes = $item.Length; sha256 = (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash.ToLowerInvariant() }
})

# Bee paths are editor internals. Preserve observed files outside the mutable cache.
$beeRoot = Join-Path $unityProject 'Library/Bee'
$intermediates = @(Get-ChildItem -LiteralPath $beeRoot -Recurse -File |
    Where-Object { $_.Name -in @('Assembly-CSharp.dll', 'Assembly-CSharp.cpp', 'PlayerEnums.dll', 'PlayerEnums.cpp') } |
    ForEach-Object {
        $relativePath = [IO.Path]::GetRelativePath($beeRoot, $_.FullName)
        $snapshotPath = Join-Path $runDirectory "stages/$relativePath"
        New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($snapshotPath)) -Force | Out-Null
        Copy-Item -LiteralPath $_.FullName -Destination $snapshotPath
        [ordered]@{ path = $_.FullName; snapshotPath = $snapshotPath; bytes = $_.Length; sha256 = (Get-FileHash -LiteralPath $snapshotPath -Algorithm SHA256).Hash.ToLowerInvariant() }
    })
foreach ($assemblyName in @('Assembly-CSharp', 'PlayerEnums')) {
    foreach ($extension in @('.dll', '.cpp')) {
        if (!($intermediates | Where-Object { [IO.Path]::GetFileName($_.path) -eq ($assemblyName + $extension) })) {
            throw "Native output exists but $assemblyName$extension intermediate proof was not found. Inspect $editorLog and Library/Bee."
        }
    }
}
$cppProof = @($intermediates | Where-Object { $_.path.EndsWith('Assembly-CSharp.cpp') })
if (!($cppProof | Where-Object { Select-String -LiteralPath $_.snapshotPath -SimpleMatch 'PipelineProbe_Evaluate_' -Quiet })) {
    throw 'Generated C++ does not contain the expected probe method.'
}
$sliceCpp = @($intermediates | Where-Object { $_.path.EndsWith('PlayerEnums.cpp') })
if (!($sliceCpp | Where-Object { Select-String -LiteralPath $_.snapshotPath -SimpleMatch 'CollidersHelper_IsHeadCollider_' -Quiet })) {
    throw 'Generated C++ does not contain the reconstructed PlayerEnums method.'
}
$buildRecords = @(Get-ChildItem -LiteralPath $beeRoot -Recurse -File |
    Where-Object { $_.Name -like 'Player*.dag.json' -or $_.Name -like 'Player*-inputdata.json' -or $_.Extension -eq '.rsp' -or $_.Name -eq 'EditorToUnityLinkerData.json' } |
    ForEach-Object {
        $relativePath = [IO.Path]::GetRelativePath($beeRoot, $_.FullName)
        $snapshotPath = Join-Path $runDirectory "build-records/$relativePath"
        New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($snapshotPath)) -Force | Out-Null
        Copy-Item -LiteralPath $_.FullName -Destination $snapshotPath
        [ordered]@{ path = $_.FullName; snapshotPath = $snapshotPath; sha256 = (Get-FileHash -LiteralPath $snapshotPath -Algorithm SHA256).Hash.ToLowerInvariant() }
    })

$execution = 'not-run'
$behavioralSlice = [ordered]@{ status = 'not-run'; assembly = 'PlayerEnums'; checkedCases = $null; marker = $null }
$assemblyContracts = [ordered]@{ status = 'not-run'; assembly = 'PlayerEnums'; checkedContracts = $null; marker = $null }
if ($RunProbe) {
    $playerLog = Join-Path $runDirectory 'Player.log'
    $playerProcess = Start-Process -FilePath $playerPath -WindowStyle Hidden -PassThru -ArgumentList @(
        '-batchmode', '-nographics', '-logFile', ('"{0}"' -f $playerLog)
    )
    if (!$playerProcess.WaitForExit(60000)) {
        Stop-Process -Id $playerProcess.Id -ErrorAction SilentlyContinue
        throw "Isolated probe exceeded 60 seconds. Inspect $playerLog"
    }
    $playerProcess.Refresh()
    if ($playerProcess.ExitCode -ne 0 -or !(Select-String -LiteralPath $playerLog -SimpleMatch 'PIPELINE_PROBE_OK value=42 backend=IL2CPP' -Quiet)) {
        throw "Isolated native execution failed. Inspect $playerLog"
    }
    $sliceMarker = Select-String -LiteralPath $playerLog -Pattern '^PLAYER_ENUMS_PROBE_OK cases=(\d+) assembly=PlayerEnums$' | Select-Object -First 1
    if ($null -eq $sliceMarker) { throw "Behavioral slice success marker missing. Inspect $playerLog" }
    $behavioralSlice.status = 'passed'
    $behavioralSlice.checkedCases = [int]$sliceMarker.Matches[0].Groups[1].Value
    $behavioralSlice.marker = $sliceMarker.Line
    $contractMarker = Select-String -LiteralPath $playerLog -Pattern '^PLAYER_ENUMS_CONTRACT_OK checks=(\d+) enums=9 literals=263 namedTypes=13 moduleRefSafety=artifact$' | Select-Object -First 1
    if ($null -eq $contractMarker) { throw "Full PlayerEnums contract success marker missing. Inspect $playerLog" }
    $assemblyContracts.status = 'passed'
    $assemblyContracts.checkedContracts = [int]$contractMarker.Matches[0].Groups[1].Value
    $assemblyContracts.marker = $contractMarker.Line
    $execution = 'passed'
}
$registrationPath = Join-Path $runDirectory 'registration.json'
$contractPath = Join-Path $runDirectory 'contract-validation.json'
$metadataPath = Join-Path $playerDirectory 'PipelineProbe_Data/il2cpp_data/Metadata/global-metadata.dat'
$runtimeRoot = Join-Path ([IO.Path]::GetDirectoryName($editorFile.FullName)) 'Data/il2cpp/libil2cpp'
& python (Join-Path $projectRoot 'tools/inspect_registration.py') (Join-Path $playerDirectory 'GameAssembly.dll') --metadata $metadataPath --runtime-root $runtimeRoot --output $registrationPath
if ($LASTEXITCODE -ne 0) { throw "Native registration inspection failed. Inspect $registrationPath" }
& python (Join-Path $projectRoot 'tools/verify_player_enums_contract.py') --binary (Join-Path $playerDirectory 'GameAssembly.dll') --metadata $metadataPath --registration $registrationPath --reference (Join-Path $projectRoot 'evidence/type-contracts.json') --runtime-root $runtimeRoot --output $contractPath
if ($LASTEXITCODE -ne 0) { throw "Rebuilt PlayerEnums differs from the original contract. Inspect $contractPath" }
$logs = @(@($editorLog, (Join-Path $runDirectory 'Player.log')) |
    Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } |
    ForEach-Object { [ordered]@{ path = $_; sha256 = (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash.ToLowerInvariant() } })

$result = [ordered]@{
    schemaVersion = 2
    purpose = $profile.purpose
    editor = $editorFile.FullName
    editorProductVersion = $editorFile.VersionInfo.ProductVersion
    gameCompatibility = 'unproven'
    nativeExecution = $execution
    behavioralSlice = $behavioralSlice
    assemblyContracts = $assemblyContracts
    nativeContractValidation = [ordered]@{ status = 'passed'; path = $contractPath; sha256 = (Get-FileHash -LiteralPath $contractPath -Algorithm SHA256).Hash.ToLowerInvariant() }
    editorLog = $editorLog
    sourceInputs = @($sourceInputs)
    artifacts = $artifacts
    intermediates = $intermediates
    buildRecords = $buildRecords
    logs = $logs
}
$result | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $runDirectory 'result.json') -Encoding utf8
Write-Output "Compiler probe succeeded. Native execution: $execution. Evidence: $(Join-Path $runDirectory 'result.json')"
