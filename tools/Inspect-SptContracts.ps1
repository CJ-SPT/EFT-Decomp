[CmdletBinding()]
param(
    [string]$GameRoot = (Join-Path $PSScriptRoot '../../..'),
    [string]$ProbeResult = (Join-Path $PSScriptRoot '../out/probe/20261208-000318-c4584d8d/result.json'),
    [string]$RuntimeRoot = 'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp'
)

$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$resolvedGameRoot = (Resolve-Path -LiteralPath $GameRoot).Path
$probeResultPath = (Resolve-Path -LiteralPath $ProbeResult).Path
$seedPath = Join-Path $projectRoot 'evidence/reconstruction-seed.json'
$seed = Get-Content -LiteralPath $seedPath -Raw | ConvertFrom-Json
if ((Get-FileHash -LiteralPath (Join-Path $resolvedGameRoot 'GameAssembly.dll') -Algorithm SHA256).Hash.ToLowerInvariant() -ne $seed.artifacts.nativeBinary.sha256) {
    throw 'This inspection is pinned to the reviewed GameAssembly target and its native typesCount; review a changed target first.'
}
$outRoot = Join-Path $projectRoot 'out/spt-contracts'
New-Item -ItemType Directory -Path $outRoot -Force | Out-Null

function Get-Identity([string]$Path) {
    $file = Get-Item -LiteralPath $Path
    [pscustomobject]@{ path = $file.FullName; bytes = $file.Length; sha256 = (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant() }
}

function Get-MethodRecord($Method) {
    $instructions = @()
    if ($Method.HasBody) { $instructions = @($Method.Body.Instructions | ForEach-Object ToString) }
    [pscustomobject]@{
        signature = $Method.FullName
        token = ('0x{0:X8}' -f $Method.MetadataToken.ToUInt32())
        rva = ('0x{0:X}' -f $Method.RVA)
        hasBody = $Method.HasBody
        instructions = $instructions
    }
}

function Get-PInvokeRecord($Method) {
    [pscustomobject]@{
        signature = $Method.FullName
        module = $Method.PInvokeInfo.Module.Name
        entryPoint = $Method.PInvokeInfo.EntryPoint
        attributes = [string]$Method.PInvokeInfo.Attributes
        returnMarshal = if ($Method.MethodReturnType.HasMarshalInfo) { [string]$Method.MethodReturnType.MarshalInfo.NativeType } else { $null }
        parameterMarshal = @($Method.Parameters | ForEach-Object {
            [pscustomobject]@{ name = $_.Name; type = $_.ParameterType.FullName; nativeType = if ($_.HasMarshalInfo) { [string]$_.MarshalInfo.NativeType } else { $null } }
        })
    }
}

function Get-LogMatches([string]$Path, [string]$Pattern) {
    $lines = Get-Content -LiteralPath $Path
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match $Pattern) { [pscustomobject]@{ line = $i + 1; text = $lines[$i] } }
    }
}

$cecilPath = Join-Path $resolvedGameRoot 'SPT_Runtime/Mono.Cecil.dll'
Add-Type -LiteralPath $cecilPath
$assemblyPaths = [ordered]@{
    prepatch = 'BepInEx/patchers/sptushonka-prepatch.dll'
    interopRuntime = 'BepInEx/core/Il2CppInterop.Runtime.dll'
    bepinexIl2cpp = 'BepInEx/core/BepInEx.Unity.IL2CPP.dll'
    mscorlibProxy = 'BepInEx/interop/Il2Cppmscorlib.dll'
    custom = 'BepInEx/plugins/sptushonka/SPTushonka.Custom.dll'
}
$assemblies = @{}
$assemblyInputs = @()
try {
    foreach ($key in $assemblyPaths.Keys) {
        $path = Join-Path $resolvedGameRoot $assemblyPaths[$key]
        $assembly = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)
        $assemblies[$key] = $assembly
        $assemblyInputs += [pscustomobject]@{ role = $key; artifact = Get-Identity $path; assemblyIdentity = $assembly.Name.FullName; mvid = [string]$assembly.MainModule.Mvid }
    }

    $prepatchTypes = @($assemblies.prepatch.MainModule.GetTypes())
    $prepatchMethods = @($prepatchTypes | ForEach-Object { $_.Methods })
    $prepatchImports = @($prepatchMethods | Where-Object { $_.IsPInvokeImpl -and $_.PInvokeInfo.Module.Name -eq 'GameAssembly' } | ForEach-Object { Get-PInvokeRecord $_ })
    $initialize = ($prepatchTypes | Where-Object Name -eq 'SPTushonkaPrePatcher').Methods | Where-Object Name -eq 'Initialize'
    $findToken = ($prepatchTypes | Where-Object Name -eq 'Il2CppProbe').Methods | Where-Object Name -eq 'FindMethodByToken'
    $requiredTokenInstruction = $initialize.Body.Instructions | Where-Object { $_.OpCode.Name -eq 'ldc.i4' -and $_.Operand -eq 100666354 } | Select-Object -First 1
    if (-not $requiredTokenInstruction) { throw 'Expected prepatch ABI token changed; review the new method before updating this report.' }

    $runtimeTypes = @($assemblies.interopRuntime.MainModule.GetTypes())
    $runtimeMethods = @($runtimeTypes | ForEach-Object { $_.Methods })
    $runtimeImports = @($runtimeMethods | Where-Object { $_.IsPInvokeImpl -and $_.PInvokeInfo.Module.Name -eq 'GameAssembly' } | ForEach-Object { Get-PInvokeRecord $_ })
    $hookDelegates = @($runtimeTypes | Where-Object { $_.FullName -like '*Injection.Hooks*MethodDelegate' } | ForEach-Object {
        $type = $_
        [pscustomobject]@{ type = $type.FullName; signature = ($type.Methods | Where-Object Name -eq 'Invoke').FullName; unmanagedFunctionPointer = @($type.CustomAttributes | Where-Object { $_.AttributeType.Name -eq 'UnmanagedFunctionPointerAttribute' } | ForEach-Object { @($_.ConstructorArguments | ForEach-Object Value) }) }
    })
    $hookRecords = @($runtimeTypes | Where-Object { $_.FullName -like '*Injection.Hooks*' -or $_.Name -eq 'InjectorHelpers' -or $_.Name -eq 'SealedBases' } | ForEach-Object { $_.Methods } | Where-Object HasBody | ForEach-Object { Get-MethodRecord $_ })

    $manager = $assemblies.bepinexIl2cpp.MainModule.Types | Where-Object FullName -eq 'BepInEx.Unity.IL2CPP.Il2CppInteropManager'
    $managerRecords = @($manager.Methods | Where-Object { $_.Name -in @('ComputeHash','CheckIfGenerationRequired','GenerateInteropAssemblies','RunCpp2Il','RunIl2CppInteropGenerator','Initialize') -or $_.Name -like '<ComputeHash>*' } | ForEach-Object { Get-MethodRecord $_ })
    $computeHash = $manager.Methods | Where-Object Name -eq 'ComputeHash'
    $hashCalls = @($computeHash.Body.Instructions | Where-Object { $_.OpCode.Name -in @('call','callvirt') } | ForEach-Object { $_.Operand.FullName })
    if ($hashCalls -match 'GlobalMetadata') { throw 'Interop hash now mentions metadata; revisit the metadata-cache finding.' }

    $proxyType = $assemblies.mscorlibProxy.MainModule.Types | Where-Object FullName -eq 'Il2CppSystem.Type'
    $proxyInitializer = $proxyType.Methods | Where-Object Name -eq '.cctor'
    $proxyInstructions = $proxyInitializer.Body.Instructions
    $proxyBinding = @()
    for ($i = 0; $i -lt $proxyInstructions.Count; $i++) {
        if ($proxyInstructions[$i].OpCode.Name -eq 'stsfld' -and $proxyInstructions[$i].Operand.Name -eq 'NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Type_Type_0') {
            $proxyBinding = @($proxyInstructions[($i - 3)..$i] | ForEach-Object ToString)
            $proxyEqualityToken = [int]$proxyInstructions[$i - 2].Operand
        }
    }
    if ($proxyEqualityToken -ne 100666369) { throw 'Installed proxy equality token changed; review new bindings.' }

    $registry = $assemblies.custom.MainModule.Types | Where-Object Name -eq 'SaveRegistryLocallyPatches'
    $registryRecords = @($registry.Methods | Where-Object { $_.Name -in @('Enable','Hook','Text') } | ForEach-Object { Get-MethodRecord $_ })
    $registryIcalls = @((($registry.Methods | Where-Object Name -eq 'Enable').Body.Instructions | Where-Object { $_.OpCode.Name -eq 'ldstr' -and $_.Operand -like 'UnityEngine.PlayerPrefs::*' } | ForEach-Object Operand) | Select-Object -Unique)
    $registryDelegates = @($registry.NestedTypes | Where-Object { $_.BaseType.FullName -eq 'System.MulticastDelegate' } | ForEach-Object { ($_.Methods | Where-Object Name -eq 'Invoke').FullName })
    $span = $registry.NestedTypes | Where-Object Name -eq 'ManagedSpan'

    $fullManaged = [pscustomobject]@{
        reader = Get-Identity $cecilPath
        assemblies = $assemblyInputs
        prepatch = @($prepatchMethods | Where-Object HasBody | ForEach-Object { Get-MethodRecord $_ })
        runtimePInvokes = $runtimeImports
        runtimeHooks = $hookRecords
        interopManager = $managerRecords
        proxyEqualityBinding = $proxyBinding
        proxyEqualityBody = Get-MethodRecord ($proxyType.Methods | Where-Object Name -eq 'op_Equality')
        registry = $registryRecords
    }
    $managedPath = Join-Path $outRoot 'managed-il.json'
    $fullManaged | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $managedPath -Encoding utf8

    $probe = Get-Content -LiteralPath $probeResultPath -Raw | ConvertFrom-Json
    $probeMetadataPath = ($probe.artifacts | Where-Object path -like '*global-metadata.dat').path
    $nativePath = Join-Path $outRoot 'native.json'
    $nativeOutput = @(& python (Join-Path $PSScriptRoot 'inspect_spt_native.py') $resolvedGameRoot --probe-metadata $probeMetadataPath --output $nativePath 2>&1)
    if ($LASTEXITCODE -ne 0) { throw "Native contract reader failed: $($nativeOutput -join [Environment]::NewLine)" }
    $native = Get-Content -LiteralPath $nativePath -Raw | ConvertFrom-Json
    $gameNative = $native.nativeArtifacts | Where-Object path -eq (Join-Path $resolvedGameRoot 'GameAssembly.dll')
    $probeNative = $native.nativeArtifacts | Where-Object { $_.path -like '*out*probe*GameAssembly.dll' }
    $reaPath = Join-Path $projectRoot 'evidence/rea-native-exports.json'
    $rea = Get-Content -LiteralPath $reaPath -Raw | ConvertFrom-Json
    $reaExports = ($rea.records | Where-Object { $_.normalized_result.artifact.sha256 -eq $gameNative.sha256 }).normalized_result
    if (@($reaExports.exports).Count -ne @($gameNative.namedExports).Count) { throw 'Native PE reader export count differs from retained REA evidence.' }
    $imageBase = [Convert]::ToUInt64($gameNative.imageBase.Substring(2), 16)
    foreach ($entry in $reaExports.exports) {
        $actual = $gameNative.namedExports | Where-Object { $_.name -eq $entry.name -and $_.ordinal -eq $entry.ordinal }
        $expectedRva = [Convert]::ToUInt64($entry.address.Substring(2), 16) - $imageBase
        if (-not $actual -or [Convert]::ToUInt64($actual.rva.Substring(2), 16) -ne $expectedRva -or $actual.forwarder -ne $entry.forwarder) {
            throw "Native PE export differs from retained REA evidence: $($entry.name)"
        }
    }
    $gameStandardExports = @($gameNative.namedExports | Where-Object name -like 'il2cpp_*')
    $requiredNames = @($runtimeImports.entryPoint | Select-Object -Unique)
    $probeMissing = @($requiredNames | Where-Object { $_ -notin $probeNative.namedExports.name })
    $missingApiUsage = @($probeMissing | ForEach-Object {
        $apiName = $_
        $declaration = $runtimeMethods | Where-Object { $_.IsPInvokeImpl -and $_.PInvokeInfo.EntryPoint -eq $apiName }
        $directReferences = @($runtimeMethods | Where-Object HasBody | ForEach-Object {
            $caller = $_
            foreach ($instruction in $caller.Body.Instructions) {
                if ($instruction.Operand -is [Mono.Cecil.MethodReference] -and $instruction.Operand.FullName -eq $declaration.FullName) {
                    [pscustomobject]@{ caller = $caller.FullName; instruction = $instruction.ToString() }
                }
            }
        })
        [pscustomobject]@{ api = $apiName; declaration = $declaration.FullName; directManagedReferencesInInteropRuntime = $directReferences }
    })

    $doorstopPath = Join-Path $resolvedGameRoot 'doorstop_config.ini'
    $configPath = Join-Path $resolvedGameRoot 'BepInEx/config/BepInEx.cfg'
    $bepLogPath = Join-Path $resolvedGameRoot 'BepInEx/LogOutput.log'
    $loaderLogPath = Join-Path $resolvedGameRoot 'tushonka.log'
    $apiHeaderPath = Join-Path $RuntimeRoot 'il2cpp-api-functions.h'
    $requiredPlugins = @((($prepatchTypes | Where-Object Name -eq 'StartupChecks').Methods | Where-Object Name -eq '.cctor').Body.Instructions | Where-Object OpCode -match 'ldstr' | ForEach-Object Operand)
    $pluginInputs = @($requiredPlugins | ForEach-Object { Get-Identity (Join-Path $resolvedGameRoot ('BepInEx/plugins/sptushonka/' + $_)) })
    $callbacksPath = Join-Path $resolvedGameRoot 'EscapeFromTarkov_Data/RuntimeInitializeOnLoads.json'
    $callbacks = (Get-Content -LiteralPath $callbacksPath -Raw | ConvertFrom-Json).root
    $scriptAssembliesPath = Join-Path $resolvedGameRoot 'EscapeFromTarkov_Data/ScriptingAssemblies.json'
    $scriptingAssemblies = Get-Content -LiteralPath $scriptAssembliesPath -Raw | ConvertFrom-Json
    $hashPath = Join-Path $resolvedGameRoot 'BepInEx/interop/assembly-hash.txt'

    $report = [ordered]@{
        schemaVersion = 1
        recordedClientDate = '2026-12-08'
        timeZone = 'America/New_York'
        evidenceKind = 'Ordinary read-only shell/Cecil/Python artifact inspection plus previously recorded logs; not a REA Evidence record.'
        scope = 'Installed prepatch ABI probes, selected Il2CppInterop hooks/cache behavior, PlayerPrefs native callbacks, and startup declarations. No game or target plugin code executed.'
        readers = @((Get-Identity $PSCommandPath), (Get-Identity (Join-Path $PSScriptRoot 'inspect_spt_native.py')), (Get-Identity (Join-Path $PSScriptRoot 'inspect_metadata107.py')), (Get-Identity $cecilPath))
        managedInputs = $assemblyInputs
        targetReference = Get-Identity $seedPath
        nativeRegistrationEvidence = Get-Identity (Join-Path $projectRoot 'evidence/registration-feasibility.json')
        requiredSptPlugins = $pluginInputs
        retainedDetails = [ordered]@{ managedIl = Get-Identity $managedPath; nativeTablesAndTokens = Get-Identity $nativePath; probeResult = Get-Identity $probeResultPath }
        validation = [ordered]@{ targetHashMatchesReviewedSeed = $true; prepatchTokenMatchesReviewedIl = $true; proxyEqualityTokenMatchesReviewedIl = $true; peExportCrosscheck = [ordered]@{ status = 'passed'; entries = @($gameNative.namedExports).Count; reference = Get-Identity $reaPath; fields = @('name','ordinal','RVA','forwarder') }; validationScope = 'Checks reference identities, selected IL contracts and PE table agreement. No native ABI calls or client startup were executed.' }
        boot = [ordered]@{
            doorstopConfig = Get-Identity $doorstopPath
            activeDoorstopSettings = @(Get-LogMatches $doorstopPath '^\s*(enabled|target_assembly|coreclr_path|corlib_dir)\s*=')
            bepinexConfig = Get-Identity $configPath
            activeInteropSettings = @(Get-LogMatches $configPath '^\s*(UpdateInteropAssemblies|UnityBaseLibrariesSource|ScanMethodRefs|PreloadIL2CPPInteropAssemblies|GlobalMetadataPath|IL2CPPInteropAssembliesPath|DetourProviderType)\s*=')
            prepatchStartupChecks = @('Checks GetCommandLineArgs().Length > 1; this is a launch-argument heuristic, not proof the launcher supplied the session.', 'Requires five named SPTushonka plugin files under BepInEx/plugins/sptushonka.', 'Checks mod assembly references against the prepatch SPT version; failure paths report and exit.')
        }
        prepatchAbi = [ordered]@{
            imports = $prepatchImports
            initializeMethod = $initialize.FullName
            requiredImage = 'mscorlib.dll'
            requiredNamespace = 'System'
            requiredClass = 'Type'
            hardCodedTokenDecimal = 100666354
            hardCodedTokenHex = '0x06000BF2'
            tokenInstruction = $requiredTokenInstruction.ToString()
            tokenLookupMethod = Get-MethodRecord $findToken
            failureBehavior = 'Missing System.Type or missing token invokes Environment.Exit(1); a missing mapped GameAssembly only logs an error and returns. A caught probe exception only logs an error.'
            misleadingSuccessLabel = 'The success log calls the returned MethodInfo pointer op_Equality. Current metadata identifies that token as System.Type.GetHashCode, not op_Equality, and no invocation or native method-pointer dereference is performed by this probe.'
            gameMetadata = $native.gameMetadata
            generatedProbeMetadata = $native.probeMetadata
            installedProxyEqualityTokenDecimal = $proxyEqualityToken
            installedProxyEqualityTokenHex = ('0x{0:X8}' -f $proxyEqualityToken)
            installedProxyEqualityBindingIl = $proxyBinding
        }
        exportedApiContract = [ordered]@{
            gameDll = [ordered]@{ path = $gameNative.path; sha256 = $gameNative.sha256; namedExports = $gameNative.namedExports.Count; standardIl2cppExportNames = $gameStandardExports.Count }
            prepatchPInvokeNamesAbsentFromGamePeExports = @($prepatchImports.entryPoint | Where-Object { $_ -notin $gameNative.namedExports.name })
            interopRuntimeGameAssemblyPInvokeCount = $runtimeImports.Count
            interopRuntimeUniqueApiNames = $requiredNames.Count
            selectedRuntimeSignatures = @($runtimeImports | Where-Object { $_.entryPoint -in @('il2cpp_domain_get_assemblies','il2cpp_resolve_icall','il2cpp_add_internal_call','il2cpp_class_get_methods','il2cpp_method_get_token','il2cpp_runtime_invoke','il2cpp_object_unbox') })
            generatedProbeNativeDll = [ordered]@{ path = $probeNative.path; sha256 = $probeNative.sha256; namedExports = $probeNative.namedExports.Count; declaredInteropNamesMissing = $probeMissing; missingApiDirectReferences = $missingApiUsage; missingApiAssessment = 'P/Invoke resolution is lazy. These declarations are a conditional API-coverage gap, not proof of startup failure. The bounded direct-IL reference scan covers Il2CppInterop.Runtime only and can include generated wrapper calls; it does not establish plugin usage or runtime reachability.' }
            interpretation = 'The current game PE cannot answer the standard names directly from its export table. Recorded native-loader interception supplies the working environment. A rebuilt DLL must satisfy the API and loader path used by both existing UnityPlayer and CoreCLR callers.'
            installedRuntimeApiHeader = Get-Identity $apiHeaderPath
            referenceDeclarations = @(Get-LogMatches $apiHeaderPath 'il2cpp_(domain_get_assemblies|class_get_methods|method_get_token|runtime_invoke|resolve_icall)\b')
            assemblyCountWidth = 'Both installed prepatch and Il2CppInterop declare UInt32& for the domain assembly count. The installed runtime header declares size_t*, which is 64-bit for this Win64 target. Preserve this discrepancy as an ABI check; the custom loader may affect the observed call path. No native call was made to test the actual write width.'
        }
        loaderContract = [ordered]@{
            artifacts = @($native.nativeArtifacts | Where-Object { [IO.Path]::GetFileName($_.path) -in @('version.dll','winhttp.dll','UnityPlayer.dll') } | ForEach-Object { [ordered]@{ path = $_.path; sha256 = $_.sha256; bytes = $_.bytes; namedExportCount = $_.namedExports.Count; importedModules = @($_.imports.module); getProcAddressImports = @($_.imports | ForEach-Object { $_.symbols } | Where-Object name -eq 'GetProcAddress') } })
            versionDllCorroboratingStrings = @((($native.nativeArtifacts | Where-Object path -eq (Join-Path $resolvedGameRoot 'version.dll')).selectedAsciiStrings))
            log = Get-Identity $loaderLogPath
            historicalRuntimeObservations = @(Get-LogMatches $loaderLogPath '^(sptushonka:|unityplayer:|api:|doorstop:|coreclr:|metadata:|icall: engine names)')
            knownLoggedFixups = @([ordered]@{ artifact = 'UnityPlayer.dll'; rvas = @('0xE6ECD0','0xE6ECF0'); role = 'The historical loader log says its decipher pass was disabled here.' }, [ordered]@{ artifact = 'GameAssembly.dll'; rvas = @('0x5DD390'); role = 'The historical loader log names this as the internal-call resolver.' })
            nativeControlFlowCoverage = 'Not decompiled. Strings and logs corroborate build-specific checks and initialization hooks, but do not establish all loader address maps, guard preconditions, or safe behavior against a new DLL.'
        }
        interopHooks = [ordered]@{
            delegateSignatures = $hookDelegates
            version107HandlerTypes = @($runtimeTypes.FullName | Where-Object { $_ -match 'Handler_107_0$' })
            recordedLog = Get-Identity $bepLogPath
            historicalAbiAndHookObservations = @(Get-LogMatches $bepLogPath 'abi:|GenericMethod::|MetadataCache::|Class::|Registered mono type|Chainloader initialized|plugins to load|SPTushonka.*patch\(es\) applied')
            candidateRequirement = 'Resolve and validate class/generic/metadata helper function entries against the rebuilt runtime; old RVAs are reference observations. Exercise injected-class allocation, lookup, defaults, generic dispatch, and garbage-collector ownership with the selected native layouts.'
        }
        interopCache = [ordered]@{
            existingHashFile = Get-Identity $hashPath
            storedHashText = (Get-Content -LiteralPath $hashPath -Raw).Trim()
            hashFunction = $computeHash.FullName
            observedHashInputs = @('GameAssembly.dll bytes','Unity base library filenames and bytes','Resolved Unity base libraries source string','Rename-map bytes when present','Il2CppInterop generator and Cpp2IL assembly versions and MVIDs')
            metadataIncludedInComputeHash = $false
            interpretation = 'This installed hash function does not read global-metadata.dat. Its stored digest cannot establish metadata/binary pairing, and a metadata-only change need not force regeneration.'
            generatorBehavior = 'When generation is required, this method deletes existing interop DLLs in its configured output directory before running Cpp2IL and the generator. Any staged regeneration therefore needs a disposable cache and retained baseline copies.'
        }
        playerPrefsCallbacks = [ordered]@{
            sourceAssembly = 'SPTushonka.Custom.dll'
            declaredIcallNames = $registryIcalls
            delegateSignatures = $registryDelegates
            managedSpanFields = @($span.Fields | ForEach-Object { [ordered]@{ name = $_.Name; type = $_.FieldType.FullName } })
            registrationBehavior = 'Enable first resolves GetString_Injected and stores an engine delegate. Hook requires a nonzero existing resolution, registers a managed delegate with il2cpp_add_internal_call, then counts the redirect only if il2cpp_resolve_icall returns that exact delegate pointer.'
            historicalResult = @(Get-LogMatches $bepLogPath 'registry:')
            candidateRequirement = 'Preserve icall names, string/span argument and return conventions, bool marshaling, callback lifetime, and add/resolve override behavior. Validate persistence with isolated staged settings data.'
        }
        startupDeclarations = [ordered]@{
            callbacksArtifact = Get-Identity $callbacksPath
            callbackCount = @($callbacks).Count
            callbacks = $callbacks
            scriptingAssembliesArtifact = Get-Identity $scriptAssembliesPath
            declaredScriptingAssemblyCount = @($scriptingAssemblies.names).Count
            burstArtifact = @($native.nativeArtifacts | Where-Object path -like '*lib_burst_generated.dll' | ForEach-Object { [ordered]@{ path = $_.path; sha256 = $_.sha256; namedExportCount = $_.namedExports.Count } })
            requirement = 'Preserve callback assembly/type/method identities and matching Burst/job reflection registration. These JSON declarations are separate inventories and are not proof the methods execute correctly.'
        }
        findings = @(
            [ordered]@{ id = 'spt-prepatch-token-label'; status = 'observed-static-mismatch'; conclusion = 'The prepatch ABI success label op_Equality names a different current metadata method (GetHashCode); validate the true proxy token and invocation separately.' },
            [ordered]@{ id = 'spt-generated-metadata-token-drift'; status = 'observed-on-isolated-probe'; conclusion = 'The generated probe metadata has neither installed SPT token on System.Type. A replacement build using regenerated metadata needs an explicit integration/token strategy.' },
            [ordered]@{ id = 'spt-api-loader-interposition'; status = 'static-tables-plus-historical-logs'; conclusion = 'Current GameAssembly standard API lookup depends on the native loader environment; exported API-name presence alone is insufficient.' },
            [ordered]@{ id = 'spt-cache-excludes-metadata'; status = 'observed-managed-il'; conclusion = 'Interop cache validity must be checked against explicit DLL+metadata hashes; this installed MD5 input set omits metadata.' },
            [ordered]@{ id = 'spt-native-count-width'; status = 'unvalidated-abi-discrepancy'; conclusion = 'Managed UInt32& assembly-count declarations and reference-runtime size_t* differ in width; confirm the effective loader path and memory-write contract before staging.' }
        )
        stagedValidation = @(
            'Freeze candidate DLL+metadata, UnityPlayer, version.dll, winhttp.dll, BepInEx core, plugin and interop cache hashes in an isolated client copy with separate user data.',
            'Review loader build guards and native API/icall mapping against the candidate; require coherent Doorstop/CoreCLR startup rather than reusing old RVA mappings without proof.',
            'Verify actual MethodInfo name/signature/token/native-entry binding for System.Type.op_Equality, then invoke it on equal and unequal type inputs; test the prepatch gate independently.',
            'Regenerate or explicitly validate interop proxies for the exact candidate pair using a disposable output cache; re-check every plugin dependency and token binding.',
            'Check injected type allocation/lookups/generic methods/default fields/GC, PlayerPrefs managed callbacks, runtime initialization list, Burst registration and native plugin loading.',
            'Only then evaluate menu/profile and offline-raid startup scenarios using retained logs and isolated persistent data.'
        )
        limitations = @('Static managed IL and PE declarations do not prove native function behavior or calling compatibility.', 'Historical logs record a previous launch, not execution during this inspection.', 'The native loader implementation and complete API/function fixup map remain unreviewed.', 'Dummy and interop assemblies provide declarations or proxy behavior; their bodies are not recovered gameplay source.', 'The probe token comparison applies to the isolated probe; a future full-client managed build can have different ordering and stripping.', 'No game launch, target plugin execution, configuration mutation, cache regeneration, or binary deployment was performed.')
    }
    $reportPath = Join-Path $projectRoot 'evidence/spt-contracts.json'
    $report | ConvertTo-Json -Depth 24 | Set-Content -LiteralPath $reportPath -Encoding utf8
    Write-Output "SPT_CONTRACTS_OK prepatchApis=$($prepatchImports.Count) interopApis=$($runtimeImports.Count) callbacks=$(@($callbacks).Count) evidence=$reportPath"
}
finally {
    foreach ($assembly in $assemblies.Values) { $assembly.Dispose() }
}
