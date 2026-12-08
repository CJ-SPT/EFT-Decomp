[CmdletBinding()]
param(
    [string[]]$Assembly = @(),
    [string]$GameRoot = '',
    [string]$ResumeRun = '',
    [switch]$Refresh,
    [ValidateRange(1, 4)][int]$MaxParallel = 2
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
if (-not $GameRoot) { $GameRoot = Split-Path (Split-Path $projectRoot -Parent) -Parent }
$arguments = @((Join-Path $PSScriptRoot 'generate_reference_sources.py'), '--project-root', $projectRoot,
    '--game-root', $GameRoot, '--max-parallel', "$MaxParallel")
foreach ($name in $Assembly) { $arguments += @('--assembly', $name) }
if ($ResumeRun) { $arguments += @('--resume-run', $ResumeRun) }
if ($Refresh) { $arguments += '--refresh' }
& python @arguments
if ($LASTEXITCODE -ne 0) { throw "Declaration reference generation failed with exit code $LASTEXITCODE. See out/reference-sources run logs." }
