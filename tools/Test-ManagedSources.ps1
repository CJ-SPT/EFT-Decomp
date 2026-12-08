[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$solution = Join-Path $projectRoot 'GameAssembly.sln'
Push-Location $projectRoot
try {
    & dotnet build $solution --configuration $Configuration --verbosity quiet
    if ($LASTEXITCODE -ne 0) { throw 'Managed solution build failed.' }
    $projects = Select-String -LiteralPath $solution -Pattern 'Project\("[^\"]+"\) = "Verify[^\"]+", "(?<path>tools\\verify-[^\"]+\.csproj)"'
    if ($projects.Count -eq 0) { throw 'No managed verification projects found in the solution.' }
    foreach ($project in $projects) {
        $path = Join-Path $projectRoot $project.Matches[0].Groups['path'].Value
        if ([IO.Path]::GetFileName($path) -eq 'VerifyAnimationTypes.csproj') {
            $original = Join-Path $projectRoot '../../IL2CPP Dump/DummyDll/AnimationSystem.Types.dll'
            $candidate = Join-Path $projectRoot "out/managed/AnimationSystem.Types/$Configuration/netstandard2.1/AnimationSystem.Types.dll"
            $contract = Join-Path $projectRoot 'evidence/animation-types-contract.json'
            $scratch = Join-Path $projectRoot "out/managed-suite/animation/$Configuration/scratch"
            $report = Join-Path $projectRoot "out/managed-suite/animation/$Configuration/verification.json"
            & dotnet run --project $path --configuration $Configuration --no-build -- $original $candidate $contract $scratch $report
        } else {
            & dotnet run --project $path --configuration $Configuration --no-build
        }
        if ($LASTEXITCODE -ne 0) { throw "Managed verification failed: $path" }
    }
} finally {
    Pop-Location
}
