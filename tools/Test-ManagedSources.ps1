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
        & dotnet run --project $path --configuration $Configuration --no-build
        if ($LASTEXITCODE -ne 0) { throw "Managed verification failed: $path" }
    }
} finally {
    Pop-Location
}
