[CmdletBinding()]
param(
    [string]$GameRoot = 'E:\SPT 5.0.x',
    [string]$UnityRoot = 'F:\Unity\Editor\6000.5.7f1\Editor\Data\Managed',
    [string]$Output = (Join-Path $PSScriptRoot '../evidence/dependency-dll-availability.json')
)
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$destination = [IO.Path]::GetFullPath($Output)
$allowed = @((Join-Path $projectRoot 'evidence'), (Join-Path $projectRoot 'out'))
if (-not ($allowed | Where-Object { $destination.StartsWith($_ + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase) })) {
    throw 'Output must stay within this project evidence/ or out/.'
}
$graphPath = Join-Path $projectRoot 'evidence/assembly-graph.json'
$graph = Get-Content -LiteralPath $graphPath -Raw | ConvertFrom-Json
$scopePath = Join-Path $projectRoot 'config/source-scope.json'
$scope = Get-Content -LiteralPath $scopePath -Raw | ConvertFrom-Json
$dllNames = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($name in $scope.dllAssemblies) { [void]$dllNames.Add($name) }
$dependencyImages = @($graph.assemblies | Where-Object { $dllNames.Contains($_.name) })
$names = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($assembly in $dependencyImages) { [void]$names.Add($assembly.name + '.dll') }
$roots = [ordered]@{
    originalDummyMetadata = (Join-Path $GameRoot 'IL2CPP Dump/DummyDll')
    interopProxy = (Join-Path $GameRoot 'BepInEx/interop')
    engineManagedBindings = (Join-Path $GameRoot 'BepInEx/unity-libs')
    modHost = (Join-Path $GameRoot 'SPT_Runtime')
    bundledDotNet = (Join-Path $GameRoot 'dotnet')
    installedUnityManaged = $UnityRoot
    dotNetShared = 'C:\Program Files\dotnet\shared'
    localNuGetCache = 'C:\Users\Corey\.nuget\packages'
}
$cecilPath = Join-Path $GameRoot 'SPT_Runtime/Mono.Cecil.dll'
Add-Type -LiteralPath $cecilPath
function Identity([string]$Path) {
    $file = Get-Item -LiteralPath $Path
    [ordered]@{ path = $file.FullName; bytes = $file.Length; sha256 = (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant() }
}
$records = [Collections.Generic.List[object]]::new()
$failures = [Collections.Generic.List[object]]::new()
$seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($entry in $roots.GetEnumerator()) {
    if (-not (Test-Path -LiteralPath $entry.Value -PathType Container)) { continue }
    $files = @(Get-ChildItem -LiteralPath $entry.Value -Filter '*.dll' -Recurse -File)
    $generated = Join-Path $entry.Value '__Generated'
    if ($entry.Key -eq 'originalDummyMetadata' -and (Test-Path -LiteralPath $generated -PathType Leaf)) { $files += Get-Item -LiteralPath $generated }
    foreach ($file in $files) {
        if ((-not $names.Contains($file.Name) -and -not ($file.Name -eq '__Generated' -and $dllNames.Contains('__Generated'))) -or -not $seen.Add($file.FullName)) { continue }
        $assembly = $null
        try {
            $assembly = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($file.FullName)
            $types = [Collections.Generic.List[object]]::new()
            $stack = [Collections.Generic.Stack[Mono.Cecil.TypeDefinition]]::new()
            foreach ($type in $assembly.MainModule.Types) { $stack.Push($type) }
            $methodCount = 0; $bodyCount = 0; $substantialBodies = 0; $sampledBodies = 0
            $preallocate = [Collections.Generic.List[string]]::new()
            while ($stack.Count) {
                $type = $stack.Pop(); $types.Add($type)
                foreach ($nested in $type.NestedTypes) { $stack.Push($nested) }
                foreach ($method in $type.Methods) {
                    $methodCount++
                    if ($method.Name -eq 'Preallocate') { $preallocate.Add($method.FullName) }
                    if (-not $method.HasBody) { continue }
                    $bodyCount++
                    if ($sampledBodies -ge 16) { continue }
                    $sampledBodies++
                    $instructions = $method.Body.Instructions
                    $codes = @($instructions | ForEach-Object { $_.OpCode.Code.ToString() })
                    # This is only a bounded IL-shape observation. A constant
                    # return can be real code; directory provenance classifies
                    # dummy assemblies rather than the shape count alone.
                    if ($codes.Count -gt 2 -or ($codes.Count -eq 2 -and $codes[0] -notin @('Ldnull','Ldc_I4_0','Ldc_I4_1','Nop')) -or ($codes.Count -eq 1 -and $codes[0] -ne 'Ret')) { $substantialBodies++ }
                }
            }
            $references = @($assembly.MainModule.AssemblyReferences | ForEach-Object Name)
            $proxy = @($references | Where-Object { $_ -like 'Il2CppInterop*' }).Count -gt 0
            $category = if ($entry.Key -eq 'originalDummyMetadata') { 'compile-metadata-fallback' }
                elseif ($proxy) { 'il2cpp-interop-proxy' }
                elseif ($bodyCount -eq 0 -and $assembly.MainModule.ExportedTypes.Count -gt 0) { 'type-forwarding-facade' }
                elseif ($entry.Key -eq 'engineManagedBindings') { 'managed-engine-api-and-bindings' }
                else { 'managed-library-candidate-api-not-compared' }
            $records.Add([ordered]@{
                artifact = (Identity $file.FullName); searchRoot = $entry.Key
                assemblyName = $assembly.Name.Name; assemblyIdentity = $assembly.Name.FullName
                version = $assembly.Name.Version.ToString(); references = $references
                category = $category; typesIncludingModule = $types.Count; methods = $methodCount
                managedBodies = $bodyCount; bodiesBeyondSmallReturnShapes = $substantialBodies
                sampledBodyShapeCount = $sampledBodies
                exportedTypeForwarders = $assembly.MainModule.ExportedTypes.Count
                preallocateSignatures = @($preallocate.ToArray())
            })
        }
        catch { $failures.Add([ordered]@{ path = $file.FullName; reason = $_.Exception.Message }) }
        finally { if ($null -ne $assembly) { $assembly.Dispose() } }
    }
}
$images = foreach ($original in $dependencyImages) {
    $matches = @($records | Where-Object { $_.assemblyName -eq $original.name })
    $metadataCandidate = @($matches | Where-Object category -eq 'compile-metadata-fallback' | Select-Object -First 1)
    $alternatives = @($matches | Where-Object { $_.category -in @('managed-engine-api-and-bindings','managed-library-candidate-api-not-compared') -and $_.managedBodies -gt 0 })
    $alternative = @($alternatives | Sort-Object @{Expression={if ($_.version -eq $original.version) {0}else{1}}}, @{Expression={if ($_.searchRoot -eq 'engineManagedBindings') {0}elseif ($_.searchRoot -eq 'installedUnityManaged') {1}else{2}}} | Select-Object -First 1)
    [ordered]@{
        name = $original.name; originalImage = $original.image; originalVersion = $original.version
        candidateCount = $matches.Count
        defaultCompileReference = if ($metadataCandidate.Count) { $metadataCandidate[0].artifact } else { $null }
        defaultReferenceRole = 'original-api compile metadata; bodies are placeholders'
        bodyBearingAlternativeCount = $alternatives.Count
        candidateForSeparateApiCheck = if ($alternative.Count) { [ordered]@{ artifact=$alternative[0].artifact; assemblyIdentity=$alternative[0].assemblyIdentity; searchRoot=$alternative[0].searchRoot; apiVerified=$false } } else { $null }
        interopProxyCandidates = @($matches | Where-Object category -eq 'il2cpp-interop-proxy' | ForEach-Object { $_.artifact.path })
    }
}
$detailsPath = Join-Path $projectRoot 'out/dependency-dll-audit/all-candidates.json'
New-Item -ItemType Directory -Path (Split-Path -Parent $detailsPath) -Force | Out-Null
@{ candidates=@($records.ToArray()); readFailures=@($failures.ToArray()) } | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $detailsPath -Encoding utf8
$result = [ordered]@{
    schemaVersion = 1; scope = 'Available installed DLL reference inputs; no dependency source import or project-reference changes.'
    evidenceKind = 'Read-only filesystem hashes and Mono.Cecil metadata/IL inspection; target assemblies were not executed.'
    inputs = @((Identity $graphPath), (Identity $scopePath), (Identity $cecilPath), (Identity $PSCommandPath))
    searchBoundary = $roots; originalImages = @($images); retainedCandidateDetails = (Identity $detailsPath)
    summary = [ordered]@{ originalImages = $graph.assemblies.Count; configuredGameSourceAssemblies = $scope.sourceAssemblies.Count; configuredDllDependencies = $dependencyImages.Count; dllCandidates = $records.Count; readFailures = $failures.Count }
    limitations = @(
        'Original DummyDll inputs preserve compile-time declarations and may be referenced as metadata fallbacks; their bodies are not recovered implementations.',
        'Il2CppInterop proxy assemblies have translated APIs and native invocation bodies. They are not assumed interchangeable with original managed dependencies.',
        'Matching assembly names/versions do not establish complete API equality; candidate libraries need caller/API checks before selection.',
        'Body-shape counts sample at most16 methods per candidate and do not classify entire implementations. Root provenance identifies DummyDll metadata fallbacks.',
        'The scan includes installed roots listed here only; no package acquisition, source import, original game execution or whole-game build occurred.'
    )
}
$result | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $destination -Encoding utf8
Write-Output ("DEPENDENCY_DLL_AUDIT_OK dependencies={0} candidates={1} readFailures={2}" -f $dependencyImages.Count,$records.Count,$failures.Count)
