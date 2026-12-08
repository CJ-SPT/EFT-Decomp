param([Parameter(Mandatory=$true)][string]$ManifestPath)
$ErrorActionPreference = 'Stop'
$manifest = Get-Content -LiteralPath $ManifestPath -Raw | ConvertFrom-Json
Add-Type -LiteralPath $manifest.cecil.path
$permitted = @('System.Private.CoreLib','mscorlib','System','System.Core','System.Runtime')
$results = foreach ($row in $manifest.references) {
    $resolver = [Mono.Cecil.DefaultAssemblyResolver]::new()
    $resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($row.source.path))
    $resolver.AddSearchDirectory([IO.Path]::GetDirectoryName([object].Assembly.Location))
    $parameters = [Mono.Cecil.ReaderParameters]::new()
    $parameters.AssemblyResolver = $resolver
    $source = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($row.source.path,$parameters)
    $derived = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($row.derived.path,$parameters)
    $memory = [IO.MemoryStream]::new()
    try {
        if ($source.Name.FullName -ne $derived.Name.FullName) { throw 'Derived assembly identity changed.' }
        $changed = @(
            foreach ($reference in $source.MainModule.AssemblyReferences) {
                if ($reference.Name -in $permitted) {
                    $reference.FullName
                    $reference.Name = 'netstandard'
                    $reference.Version = [Version]::new(2,1,0,0)
                    $reference.PublicKeyToken = [Convert]::FromHexString('cc7b13ffcd2ddd51')
                    $reference.Culture = ''
                }
            }
        )
        if (($changed | ConvertTo-Json -Compress) -ne (@($row.retargetedBclScopes) | ConvertTo-Json -Compress)) {
            throw 'Declared BCL scope changes differ from original reference table.'
        }
        $source.Write($memory)
        $sha = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($memory.ToArray())).ToLowerInvariant()
        if ($sha -ne $row.derived.sha256) { throw 'Derived bytes are not the exact permitted BCL-only rewrite.' }
        $types = @($source.MainModule.GetTypes())
        [ordered]@{
            assembly = $source.Name.Name
            identity = $source.Name.FullName
            status = 'matched-exact-scope-only-rewrite'
            expectedDerivedSha256 = $sha
            unchangedTypeCount = $types.Count
            unchangedMethodCount = @($types | ForEach-Object { $_.Methods }).Count
            unchangedFieldCount = @($types | ForEach-Object { $_.Fields }).Count
            scopeChanges = $changed
        }
    } finally {
        $memory.Dispose(); $source.Dispose(); $derived.Dispose(); $resolver.Dispose()
    }
}
ConvertTo-Json -InputObject @($results) -Depth 8 -Compress
