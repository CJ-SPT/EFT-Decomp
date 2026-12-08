param(
    [string]$InputDirectory,
    [string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if (!$InputDirectory) { $InputDirectory = Join-Path $projectRoot '../../IL2CPP Dump/DummyDll' }
if (!$OutputDirectory) { $OutputDirectory = Join-Path $projectRoot 'out/animation-reference-inputs' }
$InputDirectory = [IO.Path]::GetFullPath($InputDirectory)
$OutputDirectory = [IO.Path]::GetFullPath($OutputDirectory)
if ($InputDirectory.Equals($OutputDirectory, [StringComparison]::OrdinalIgnoreCase)) { throw 'Reference sources cannot be overwritten.' }
$outRoot = [IO.Path]::GetFullPath((Join-Path $projectRoot 'out'))
if (!$OutputDirectory.StartsWith($outRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Derived metadata references must stay under project out/.'
}
$current = $OutputDirectory
while ($current.Length -ge $projectRoot.Length) {
    if ((Test-Path -LiteralPath $current) -and ((Get-Item -LiteralPath $current -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Refusing output through a reparse point: $current"
    }
    if ($current -eq $projectRoot) { break }
    $current = [IO.Path]::GetDirectoryName($current)
}
$cecil = [IO.Path]::GetFullPath((Join-Path $projectRoot '../../SPT_Runtime/Mono.Cecil.dll'))
$inputs = @('UnityEngine.AnimationModule', 'UnityEngine.CoreModule', 'Il2CppDummyDll')
$manifestPath = Join-Path $OutputDirectory 'reference-provenance.json'
function Get-Identity([string]$Path) {
    $file = Get-Item -LiteralPath $Path
    [ordered]@{ path = $file.FullName; sha256 = (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant(); sizeBytes = $file.Length }
}
$sourceIdentities = @($inputs | ForEach-Object { Get-Identity (Join-Path $InputDirectory ($_ + '.dll')) })
$scriptIdentity = Get-Identity $PSCommandPath
$cecilIdentity = Get-Identity $cecil
if (Test-Path -LiteralPath $manifestPath) {
    $old = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json -AsHashtable
    $unchanged = $old.preparer.sha256 -eq $scriptIdentity.sha256 -and $old.cecil.sha256 -eq $cecilIdentity.sha256
    if ($old.references.Count -ne $inputs.Count) { throw 'Derived reference ownership manifest has an unexpected row count.' }
    for ($i = 0; $i -lt $inputs.Count; $i++) {
        $dest = Join-Path $OutputDirectory ($inputs[$i] + '.dll')
        if ($old.references[$i].derived.path -ne $dest -or $old.references[$i].source.path -ne $sourceIdentities[$i].path) { throw 'Derived reference ownership paths differ.' }
        if (!(Test-Path -LiteralPath $dest)) { $unchanged = $false; continue }
        if ((Get-Item -LiteralPath $dest -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Refusing a derived-file reparse point: $dest" }
        $actual = Get-Identity $dest
        if ($old.references[$i].derived.sha256 -ne $actual.sha256) { throw "Derived reference was modified outside preparer: $dest" }
        if ($old.references[$i].source.sha256 -ne $sourceIdentities[$i].sha256) { $unchanged = $false }
    }
    if ($unchanged) { Write-Output 'ANIMATION_REFERENCES_CURRENT DLLs=3'; exit 0 }
} elseif (Test-Path -LiteralPath $OutputDirectory) {
    foreach ($name in $inputs) {
        if (Test-Path -LiteralPath (Join-Path $OutputDirectory ($name + '.dll'))) { throw 'Refusing to replace unowned reference input.' }
    }
}
[IO.Directory]::CreateDirectory($OutputDirectory) | Out-Null
Add-Type -Path $cecil
$rows = foreach ($i in 0..($inputs.Count - 1)) {
    $source = $sourceIdentities[$i].path
    $destination = Join-Path $OutputDirectory ($inputs[$i] + '.dll')
    $resolver = [Mono.Cecil.DefaultAssemblyResolver]::new()
    $resolver.AddSearchDirectory($InputDirectory)
    $resolver.AddSearchDirectory([IO.Path]::GetDirectoryName([object].Assembly.Location))
    $parameters = [Mono.Cecil.ReaderParameters]::new()
    $parameters.AssemblyResolver = $resolver
    $assembly = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($source, $parameters)
    try {
        $changed = foreach ($reference in $assembly.MainModule.AssemblyReferences) {
            if ($reference.Name -in @('System.Private.CoreLib', 'mscorlib', 'System', 'System.Core', 'System.Runtime')) {
                $reference.FullName
                $reference.Name = 'netstandard'
                $reference.Version = [Version]::new(2, 1, 0, 0)
                $reference.PublicKeyToken = [Convert]::FromHexString('cc7b13ffcd2ddd51')
                $reference.Culture = ''
            }
        }
        $assembly.Write($destination)
    } finally { $assembly.Dispose(); $resolver.Dispose() }
    [ordered]@{ source = $sourceIdentities[$i]; derived = Get-Identity $destination; retargetedBclScopes = @($changed)
        referenceKind = 'derived metadata-only API compile input; DummyDll bodies are not implementations' }
}
$manifest = [ordered]@{ schemaVersion = 1; preparer = $scriptIdentity; cecil = $cecilIdentity; references = @($rows) }
[IO.File]::WriteAllText($manifestPath, (ConvertTo-Json -InputObject $manifest -Depth 10) + [Environment]::NewLine)
Write-Output 'ANIMATION_REFERENCES_PREPARED DLLs=3'
