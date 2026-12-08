[CmdletBinding()]
param(
    [string]$SourceResult = (Join-Path $PSScriptRoot '../out/probe/20261208-000318-c4584d8d/result.json'),
    [string]$GameRoot = (Join-Path $PSScriptRoot '../../..'),
    [ValidateRange(5, 60)]
    [int]$TimeoutSeconds = 30
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$gameRootPath = (Resolve-Path -LiteralPath $GameRoot).ProviderPath
$sourceResultPath = (Resolve-Path -LiteralPath $SourceResult).ProviderPath
$sourceResultData = Get-Content -LiteralPath $sourceResultPath -Raw | ConvertFrom-Json
if ($sourceResultData.nativeExecution -ne 'passed' -or $sourceResultData.behavioralSlice.status -ne 'passed') {
    throw 'Source must be a previously passed isolated compiler and behavioral probe.'
}
$sourcePlayer = Join-Path ([IO.Path]::GetDirectoryName($sourceResultPath)) 'player'
$expectedSourcePrefix = (Join-Path $projectRoot 'out/probe') + [IO.Path]::DirectorySeparatorChar
if (!$sourcePlayer.StartsWith($expectedSourcePrefix, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Source player must be within this project out/probe directory.'
}
foreach ($artifact in $sourceResultData.artifacts) {
    if ((Get-FileHash -LiteralPath $artifact.path -Algorithm SHA256).Hash.ToLowerInvariant() -ne $artifact.sha256) {
        throw "Source build artifact changed: $($artifact.path)"
    }
}
$baseline = Get-Content -LiteralPath (Join-Path $projectRoot 'evidence/reference-inventory.json') -Raw | ConvertFrom-Json
$baselinePlayer = $baseline.artifacts | Where-Object path -eq 'UnityPlayer.dll'
$gamePlayer = Join-Path $gameRootPath 'UnityPlayer.dll'
if ((Get-FileHash -LiteralPath $gamePlayer -Algorithm SHA256).Hash.ToLowerInvariant() -ne $baselinePlayer.sha256) {
    throw 'Installed UnityPlayer differs from the frozen reference.'
}

function Get-FileRecord([string]$Path) {
    $item = Get-Item -LiteralPath $Path
    [ordered]@{ path = $item.FullName; bytes = $item.Length; sha256 = (Get-FileHash -LiteralPath $item.FullName -Algorithm SHA256).Hash.ToLowerInvariant() }
}

$runName = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0, 8)
$runRoot = Join-Path $projectRoot "out/installed-player-probe/$runName"
New-Item -ItemType Directory -Path $runRoot | Out-Null
$cases = @()
foreach ($caseName in @('editor-player-control', 'installed-player')) {
    $caseRoot = Join-Path $runRoot $caseName
    $playerRoot = Join-Path $caseRoot 'player'
    New-Item -ItemType Directory -Path $playerRoot | Out-Null
    # Only generated probe assets are copied. The game's Data directory and
    # native mod loader are never copied or executed by this experiment.
    $sourceEntries = @(Get-ChildItem -LiteralPath $sourcePlayer -Force |
        Where-Object { $_.Name -notlike '*BackUpThisFolder*' -and $_.Name -ne 'UnityCrashHandler64.exe' })
    foreach ($entry in $sourceEntries) {
        Copy-Item -LiteralPath $entry.FullName -Destination $playerRoot -Recurse
    }
    if ($caseName -eq 'installed-player') {
        foreach ($name in @('UnityPlayer.dll', 'baselib.dll')) {
            Copy-Item -LiteralPath (Join-Path $gameRootPath $name) -Destination (Join-Path $playerRoot $name) -Force
        }
    }
    $playerPath = Join-Path $playerRoot 'PipelineProbe.exe'
    $logPath = Join-Path $caseRoot 'Player.log'
    $stdoutPath = Join-Path $caseRoot 'stdout.log'
    $stderrPath = Join-Path $caseRoot 'stderr.log'
    $inputFiles = @('PipelineProbe.exe', 'UnityPlayer.dll', 'baselib.dll', 'GameAssembly.dll',
        'PipelineProbe_Data/il2cpp_data/Metadata/global-metadata.dat') |
        ForEach-Object { Get-FileRecord (Join-Path $playerRoot $_) }
    Write-Output "Running $caseName in $caseRoot"
    $timer = [Diagnostics.Stopwatch]::StartNew()
    $process = Start-Process -FilePath $playerPath -WorkingDirectory $playerRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdoutPath -RedirectStandardError $stderrPath -ArgumentList @(
        '-batchmode', '-nographics', '-silent-crashes', '-logFile', ('"{0}"' -f $logPath)
    )
    $timedOut = !$process.WaitForExit($TimeoutSeconds * 1000)
    if ($timedOut) {
        Stop-Process -Id $process.Id -ErrorAction SilentlyContinue
        if (!$process.WaitForExit(5000)) { throw "Owned probe process did not terminate: $($process.Id)" }
    }
    $process.Refresh()
    $timer.Stop()
    $pipelineMarker = (Test-Path -LiteralPath $logPath) -and (Select-String -LiteralPath $logPath -SimpleMatch 'PIPELINE_PROBE_OK value=42 backend=IL2CPP' -Quiet)
    $sliceMarker = (Test-Path -LiteralPath $logPath) -and (Select-String -LiteralPath $logPath -SimpleMatch 'PLAYER_ENUMS_PROBE_OK cases=65678 assembly=PlayerEnums' -Quiet)
    $passed = !$timedOut -and $process.ExitCode -eq 0 -and $pipelineMarker -and $sliceMarker
    $record = [ordered]@{
        name = $caseName; status = if ($passed) { 'passed' } elseif ($timedOut) { 'timed-out' } else { 'failed' }
        processId = $process.Id; exitCode = $process.ExitCode
        exitCodeHex = ('0x{0:X8}' -f [BitConverter]::ToUInt32([BitConverter]::GetBytes([int]$process.ExitCode), 0))
        elapsedSeconds = [Math]::Round($timer.Elapsed.TotalSeconds, 3)
        pipelineMarker = [bool]$pipelineMarker; behavioralSliceMarker = [bool]$sliceMarker
        inputs = @($inputFiles); log = if (Test-Path -LiteralPath $logPath) { Get-FileRecord $logPath } else { $null }
        stdout = Get-FileRecord $stdoutPath; stderr = Get-FileRecord $stderrPath
        logTail = if (Test-Path -LiteralPath $logPath) { @(Get-Content -LiteralPath $logPath -Tail 20) } else { @() }
        processTerminated = $process.HasExited
    }
    $cases += $record
    Write-Output "$caseName status=$($record.status) exit=$($record.exitCodeHex)"
    if ($caseName -eq 'editor-player-control' -and !$passed) { break }
}
$result = [ordered]@{
    schemaVersion = 1; evidenceKind = 'Ordinary PowerShell execution of isolated reconstructed probe; not REA Evidence.'
    hypothesis = 'The existing installed Unity player can run the generated probe DLL/metadata pair without a loader adapter.'
    expectedSuccess = 'Exit code 0 plus pipeline and 65678-case behavioral success markers.'
    stoppingCondition = "Owned process exits or exceeds $TimeoutSeconds seconds; timeout is followed by termination."
    sourceResult = Get-FileRecord $sourceResultPath; runner = Get-FileRecord $PSCommandPath
    cases = $cases
    originalGameAssetsCopied = $false; originalGameExecutableLaunched = $false; nativeModLoaderCopied = $false
    limitations = @('This is an engine-only probe. It does not run original game assets, backend or SPT/BepInEx.',
        'A failure does not by itself identify whether export naming, native ABI, data versions or loader transformations caused it.',
        'Success would establish only this small probe running with the selected existing engine; full client compatibility remains open.')
}
$resultPath = Join-Path $runRoot 'result.json'
$result | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $resultPath -Encoding utf8
Write-Output "Installed-player experiment recorded: $resultPath"
if ($cases[0].status -ne 'passed') { throw 'Control probe failed; installed-player comparison is inconclusive.' }
if ($cases.Count -ne 2 -or $cases[1].status -ne 'passed') {
    Write-Warning 'The installed player did not pass this isolated compatibility probe. The result is retained.'
    exit 2
}
