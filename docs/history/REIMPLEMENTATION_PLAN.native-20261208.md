# Client source reimplementation plan

Decision date: December 7, 2026; progress updated December 8, 2026, America/New_York.

The maintained solution now includes the reconstructed `PlayerEnums` library and a separate verification project. All 14 original metadata type definitions, 275 fields, three methods, nine enums/263 literals, and 229 ordered inherited vtable entries match the assessed artifact contracts. Managed and IL2CPP execution each pass 65,678 behavior cases and 890 contract checks. Metadata/runtime/SPT evidence now identifies concrete remaining integration obligations. Milestone 0's existing-client compatibility gate remains open; this first assembly's implementation and assessed structural contracts are complete.

## Objective and acceptance contract

Reconstruct maintainable managed source under `Development/GameAssembly`, then compile it through managed assemblies, IL2CPP-generated C++, and the native Windows toolchain to produce a replacement `GameAssembly.dll` for this installed SPT client.

Final acceptance means the existing player, shipped assets, native plugins, and required SPT/BepInEx integration work with the rebuilt DLL and its compatible metadata. A standalone Unity build proves the compiler workflow only. Matching export names or compiling declarations alone does not establish replacement compatibility. Byte-identical native output is not required; observable behavior and the required binary/data contracts are.

The user selected a replacement DLL for the existing client, rather than a separate client build. They have not imposed byte-identical metadata as a constraint. Use the original metadata as the reference contract and investigate whether it can remain unchanged. If regenerated metadata is necessary, record it as a required companion artifact and validate the pair against the existing player/assets. Never combine an arbitrary rebuilt DLL with unrelated metadata.

## Evidence established so far

| Observation | Evidence and scope |
| --- | --- |
| Current game DLL is Windows AMD64, 129,803,232 bytes, with 246 PE exports | `evidence/rea-native-exports.json`, REA parent evidence `ev_3f60d5ec7f32353bcc636e29c635582124970530cd8e89c39387d18cf84e8ba1`. Export presence is static evidence, not a callable ABI test. |
| Player release is 6000.5.7f1, revision 6e47f624d368 | `UnityPlayer.dll` version resource and corroborating logs; recorded in `evidence/toolchain-observations.json`. |
| Available editor is 6000.5.7f1, revision 017862109af0 | Installed editor and its IL2CPP player version resources. The revision difference requires investigation. |
| Current metadata begins with 0xFAB11BAF / 107 | Eight-byte header and SHA-256 in `evidence/reference-inventory.json`. Installed `libil2cpp/vm/GlobalMetadata.cpp` asserts the same version. Version 107 alone does not establish a custom format. |
| REA 6.10.1 cannot parse metadata version 107 | The reader returned `unsupported-version`; partial source observation `ev_906a0ed8999469f4515279748333491a91064e804eaeefeeac7d68df4f41cd88`. The new local version-aware reader supplies the bounded inventory below. |
| New metadata-107 reader validates 157 images, 33,116 types, and 213,984 methods | `evidence/metadata107.json`. Validates extents, selected serialized strides, ownership, parameter ranges, and decoded TypeIndex bounds against 105,156 native type entries. Unparsed payloads remain hashed ranges; this is bounded structural validation. |
| Current game metadata reorders sections and has a 24-byte gap after the 392-byte header | `stringLiterals.offset` is 26,639,420; installed `GlobalMetadata.cpp` asserts it equals the header size. Installed release configuration compiles `IL2CPP_ASSERT` away. The game has additional loader/transform paths; absence of a native assertion does not establish raw-file compatibility. `evidence/runtime-startup.json`. |
| Native registration candidates provide a token/address link for the recovered method | `evidence/registration-feasibility.json`. `PlayerEnums.dll` token `0x06000003` selects method-pointer slot 2 at RVA `0x49E9C10`, matching the seed. Static registration inspection does not observe startup execution. |
| Native startup decoding connects the registration-containing initializer to filename-bearing loaders | `evidence/runtime-startup.json`: ten bounded functions, seven direct-call edges, decoded instruction-boundary references. Native function names and branch feasibility remain inferred; indirect transformations are unresolved. |
| The generated probe does not reproduce the game's named-export surface | Current DLL: 246 names, including 244 opaque names. Generated probe: 364 names. Only `DllCanUnloadNow` and `DllGetActivationFactory` are shared. Exact original-name strings occur 237 times by distinct name in the installed player. `evidence/engine-compatibility.json`; string presence alone is not an executed lookup. |
| Engine-only cross-version execution stops before compatibility can be assessed | The editor-player control passes both native markers. The same probe with installed player/baselib exits 35. Bounded decoding finds an early BattlEye service gate producing that code before GameAssembly loading; a later read-only query reports the service stopped. The taken branch was not traced. `evidence/engine-startup.json`. |
| SPT prepatch and installed proxies have fixed metadata-token obligations | Prepatch token `0x06000BF2` actually resolves `System.Type.GetHashCode`, despite its `op_Equality` log label. The installed proxy's equality token is `0x06000C01`; the old probe's equality token is `0x0600084E`. `evidence/spt-contracts.json`. |
| Current and `.spt-bak` artifacts differ | Hashes and raw headers in the inventory. Backup metadata lacks standard magic. Backup filenames do not establish unmodified original provenance. |
| Existing dump contains 157 images and 33,116 type markers; Assembly-CSharp spans 17,192 type indices | Streaming text inventory. Dump generation inputs are not fully documented. Native address pairing must be verified as work proceeds. |
| DummyDll contains 157 DLL files and extensionless `__Generated`; interop contains 185 DLLs | Immediate file inventory. Sample dummy bodies are `ret`/`ldnull; ret`; interop bodies invoke Il2CppInterop and native method pointers. Neither provides recovered game logic. |
| Shipped initialization lists 46 callbacks; scripting list has 195 names | Separate JSON declarations in the inventory. These counts describe different artifacts and are not assumed to represent the same coverage. |

All ordinary shell observations are labeled as such in their records. The REA export bundle is retained locally. The existing Ghidra database is reference material; preserve its current files and lock state.

## Build architecture

The maintained solution is `GameAssembly.sln`. Preserve one managed project per recovered original assembly, original assembly identities/references, global and named namespaces, type nesting, enum storage, fields, method signatures, and visibility. Use namespace folders and one file per authored type. Reproduce compiler-generated patterns through the compiler when possible. Original project files and physical source-file paths have not been recovered; this is a reconstruction of the observed assembly/type structure.

```text
GameAssembly.sln
Directory.Build.props
managed/
  PlayerEnums/
    PlayerEnums.csproj
    Runtime/
      CollidersHelper.cs
      EBodyPartColliderType.cs
      ... other original global types ...
      EFT/EDamageType.cs
      PlayerEnums.asmdef
      csc.rsp
      link.xml
tools/verify-player-enums/VerifyPlayerEnums.csproj
build/GameAssembly.Native.proj
probe/Unity/
```

`PlayerEnums.csproj` is the real library project; the verifier references it as a separate project and does not merge test code into the recovered assembly. Build the solution with `dotnet build GameAssembly.sln --configuration Release`. SDK compilation targets the chosen .NET Standard 2.1 profile for development; the Unity package/assembly definition compiles the same source through the native pipeline. Original target-framework/project settings remain unknown until established independently.

`dotnet msbuild build/GameAssembly.Native.proj -target:Build` runs the managed-to-IL2CPP native probe and its artifact contract comparison. C# 11 is selected for `PlayerEnums` to reproduce its observed compiler-generated types and module `RefSafetyRules(11)` annotation. This does not claim the original compiler build has been recovered. Keep verification, probe/editor code, and inspection tools outside original assembly projects. Add further original assembly projects as their source/dependencies are recovered; absent projects remain coverage obligations rather than empty implementation claims.

```mermaid
flowchart LR
    S[Reconstructed managed source] --> C[Unity C# compiler]
    C --> M[Managed assemblies]
    M --> L[UnityLinker and AOT preservation]
    L --> I[IL2CPP generated C++]
    I --> N[MSVC and libil2cpp native link]
    N --> O[out candidate GameAssembly.dll]
    O --> G[Compatibility gates]
    R[Existing metadata, player, assets, SPT] --> G
```

Use the Unity editor to orchestrate the first builds. Capture the commands and arguments it actually invokes before considering direct IL2CPP/native build automation. Existing `net10.0` BepInEx plugin projects describe the mod host workflow and must not dictate the reconstructed game's framework or references.

`config/build-profile.json` pins the installed editor identity and describes chosen probe settings. `probe/Unity/Assets/Editor/BuildProbe.cs` applies the settings explicitly. Probe choices are .NET Standard API compatibility, minimal stripping, IL2CPP OptimizeSpeed, native Release, Win64, and no development flag. These are experimental choices, not claims about the original game's settings.

Keep source, recovered declarations, and generated output separate:

| Location | Role |
| --- | --- |
| `evidence/` | Compact artifact identities, tool observations, native recovery evidence, coverage records |
| `config/` | Reviewed build profile; unknown original settings remain explicitly unknown |
| `probe/Unity/` | Isolated build project and compiler/execution proof |
| `tools/` | Repeatable inventory and build commands |
| `managed/<original assembly>/` | Reviewed reimplemented source preserving original assembly/type identities; `PlayerEnums` is the first partial assembly |
| `out/` | Generated artifacts and logs, excluded from source control |

Do not import the entire `dump.cs` as source. It contains empty bodies and names that are not valid source-level C#. Do not feed BepInEx proxy assemblies into IL2CPP as the reconstructed implementation. Engine modules should come from the appropriate Unity toolchain; assess other dependencies individually as recoverable source, available original managed code, or outstanding reconstruction obligations.

## Milestones and gates

### 0. Freeze the target and determine metadata/runtime compatibility

`tools/inspect_metadata107.py` now decodes metadata 107 using the installed runtime's serialized structures, including its variable-width indices. `tools/inspect_registration.py` identifies structurally valid native registration candidates. The current target has 105,156 native type entries, so TypeIndex occupies four bytes; most other widths follow metadata section counts. Evidence records identify the input binary, metadata, reader, and runtime sources. Opaque tables and unassigned byte ranges retain their counts/extents/hashes.

The metadata reader validates the current game and the isolated probe, with corruption checks for invalid magic/version, truncated/overlapping sections, inconsistent strides/counts, bad strings, and incorrect ownership. The game layout differs from the probe's section order and from the installed runtime's `stringLiterals.offset == sizeof(header)` assertion. That difference is a concrete compatibility investigation item; it does not establish a runtime failure. See `evidence/metadata107.json`, `evidence/metadata107-probe.json`, and `evidence/registration-feasibility.json`.

`tools/inspect_runtime_startup.py` now retains bounded instruction decoding and a static call path from two opaque export wrappers through the registration-containing initializer to metadata loader wrappers. The standard API identities are inferred from their bodies and differing-revision source. Extra transform/indirect-call paths remain unresolved. Installed nondebug configuration defines `IL2CPP_ASSERT(expr)` as `void(0)`, so the bounded absence of magic/version/header-size comparisons cannot settle the layout question.

Unique static candidates are located at metadata-registration RVA `0x675F070` and code-registration RVA `0x5BFC160`. All 157 codegen-module pointer arrays are file-backed. Bounds checks passed for 299,660 method specs, 237,273 generic method mappings, and 213,984 module invoker indices. Nearby RIP-relative LEA/MOV sequences reference both structures and store their addresses to globals; their execution at startup remains unobserved. Fifteen native registration counts also match independently retained generated C++ initializers from the recovered-slice probe (`evidence/registration-validation.json`). Generic argument contents, adjustor thunks, marshaling records, field-offset contents, and complete native type layouts still need validation.

To repeat the current game structural inspection from this directory:

```powershell
$runtimeRoot = 'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp'
$metadataPath = '..\..\EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat'
python .\tools\inspect_registration.py '..\..\GameAssembly.dll' --metadata $metadataPath --runtime-root $runtimeRoot --output .\evidence\registration-feasibility.json
if ($LASTEXITCODE -ne 0) { throw 'Registration inspection failed.' }
$registration = Get-Content .\evidence\registration-feasibility.json -Raw | ConvertFrom-Json
if (@($registration.metadataRegistrationCandidates).Count -ne 1 -or @($registration.codeRegistrationCandidates).Count -ne 1) { throw 'Registration candidates are not unique.' }
if ($registration.indexValidation.status -ne 'passed') { throw 'Registration index validation failed.' }
$nativeTypesCount = $registration.metadataRegistrationCandidates[0].fields.types.count
python .\tools\inspect_metadata107.py $metadataPath --runtime-root $runtimeRoot --types-count $nativeTypesCount --types-count-source .\evidence\registration-feasibility.json --output .\evidence\metadata107.json
if ($LASTEXITCODE -ne 0) { throw 'Metadata inspection failed.' }
```

Both readers operate offline. Their outputs are confined to this project's `evidence/` and `out/` directories. Refreshing a report changes its hash; update any dependent evidence references when retaining a new result.

The build strategy to test is:

| Path | Requirements | Current assessment |
| --- | --- | --- |
| Retain original metadata | Reproduce every referenced registration index and token mapping, type/member layout, generic/marshaling table, and expected runtime behavior. Ordinary recompilation does not promise those mappings. | Open research path. The recovered method has token `0x06000003` in the original and `0x06000001` in the partial probe assembly, demonstrating a concrete remapping obligation. No index-preserving build has been demonstrated. |
| Generate matching metadata with the DLL | Treat IL2CPP's native DLL and metadata as a required build pair. Preserve shipped serialization/type identities, native/engine bindings, reflection/AOT coverage, and SPT contracts; validate the pair with the existing player and assets. | Candidate strategy requiring a verified native API map and retargeted integration. A pre-scripting startup gate prevents the engine-only experiment from assessing the generated pair; static named-export differences remain a separate adaptation obligation. |

Next, trace the actual metadata loader and registration installation at startup, explain the reordered sections/header gap, validate the remaining generic/invoker/marshaling data and type layouts, and compare the two runtime revisions at the interfaces those tables use. Then inspect serialized script identities and SPT prepatch assumptions before constructing a staged client candidate. Preserve the installed game and use an isolated client/data copy for integration.

The engine-only exit 35 is consistent with a pre-scripting service gate, so that run cannot judge DLL/metadata compatibility. No services were changed. Future staged testing must account for the installed loader's startup context and prove that it reaches scripting initialization. A semantically verified API/export map is still required; ordinal ordering or matching counts cannot supply it. Standard-name interception, guard thunks, decipher suppression, and build-specific player offsets must be accounted for when a generated native runtime is introduced. Any required loader/prepatch changes belong to the staged candidate's companion artifacts, with hashes and validation, before installation is considered.

**Gate:** a written, testable strategy for the binary/metadata pair and existing runtime/data contracts, with companion-file requirements stated explicitly. Assembly names and matching source signatures alone are insufficient. This gate can remain open while utility reconstruction and the isolated compiler probe progress; broad client reconstruction should follow the feasibility result.

### 1. Prove and retain the compiler workflow

Run `tools/Build-CompilerProbe.ps1 -RunProbe`. Require all of the following: managed assembly output, generated C++ containing the probe method, native GameAssembly and metadata, successful native player exit, and the IL2CPP success marker. Retain editor/build logs and the observed Bee intermediate paths. Record the actual selected MSVC/SDK and linker arguments from the build, rather than assuming the newest installed compiler was used.

**Gate:** demonstrable managed -> IL2CPP -> native execution with recorded artifacts. This does not pass game compatibility gates.

**Initial result: passed.** `evidence/compiler-probe.json` records the successful native run, preserved managed/stripped assemblies and generated C++, output hashes, and compiler build graph/response files. The selected native toolchain was VS2026 MSVC 14.52.37025 with SDK 10.0.22621.0. The probe returned `PIPELINE_PROBE_OK value=42 backend=IL2CPP` and exit code 0. These versions describe this probe build, not the original game's build.

### 2. Recover one complete behavioral slice

The first slice is `PlayerEnums.dll`, `CollidersHelper.IsHeadCollider(EBodyPartColliderType)`; see `evidence/reconstruction-seed.json`. The dump points to RVA `0x49E9C10`, file offset `0x49E8610`, and VA `0x1849E9C10`. A bounded static inspection of the current DLL supports that mapping and yields a small integer classification routine.

`managed/PlayerEnums` now contains a local Unity package with the original assembly name, global type names, all 27 exact enum values, and the extension-method signature. Its method returns true for `0` and `12..18`. `probe/Unity/Assets/PlayerEnumsBehavioralProbe.cs` checks every declared value, the missing value `2`, interval edges, integer boundaries, a dense local range, and 65,536 deterministic int32 samples against an interpreter of the observed 22 native bytes. The interpreter models the actual unsigned comparison and branches; original game code was not executed.

**Gate:** one method with source provenance, native bytes, explicit behavior, meaningful checks, and IL2CPP execution evidence. Track assembly coverage as partial.

**Result: passed and expanded to the assembly.** Managed execution and the isolated IL2CPP player each passed 65,678 predicate cases and 890 reflection/constructor/declaration checks. The latest build retained managed and stripped `PlayerEnums.dll`, generated `PlayerEnums.cpp`, the native binary/metadata pair, source snapshots, and logs at `out/probe/20261208-003042-5dbcba40/`. See `evidence/behavioral-slice.json`, `evidence/player-enums-contract-validation.json`, and `evidence/member-ledger.json`. These checks validate reconstructed behavior against the static instruction model; they do not observe the original game's method execution or establish replacement compatibility.

The expanded source has nine enums with all 263 literals and exact Int16/Byte/Int32 storage, both Single constants, the original extension method, and compiler-generated attribute patterns. C# 11 emits the two original attribute types and the module annotation, including the original unnamed constructor parameter. Native prefix evidence supports their no-op/store constructors, and runtime checks construct them with boundary values. The linker processor explicitly supplies the package's preservation rules and retains `System.Attribute.get_TypeId`, `Match`, and `IsDefaultAttribute` to reproduce the inherited seven-slot layout without retaining four extra COM-interface slots.

The independent native/metadata comparer reports zero mismatches across all 14 types, 275 fields, three methods, exact scalar defaults, flags/signatures/parameter names, native sizes/field offsets, nine custom-attribute owners, and 229 ordered inherited vtable method identities. It checks original artifact hashes and deliberately reports differences rather than dropping unimplemented members. SDK solution builds pass in Debug and Release. Module-attribute inspection is performed on generated artifacts because this IL2CPP runtime does not implement `Assembly.GetManifestModuleInternal`.

Additional verification on December 8: 45 reader/comparer/CFG tests pass; one symlink-creation test is skipped because the host lacks that Windows privilege. Corruption tests cover actual native type/generic pointers, compressed constants, metadata ranges, and same-count but incorrect/reordered vtable slots. To repeat the checks:

```powershell
python .\tools\test_metadata107.py .\out\probe\20261208-003042-5dbcba40\player\PipelineProbe_Data\il2cpp_data\Metadata\global-metadata.dat
python -m unittest discover -s tools -p test_inspect_registration.py -v
python -m unittest discover -s tools -p test_inspect_runtime_startup.py -v
python .\tools\test_type_contracts.py --game-root '..\..'
python .\tools\test_player_enums_contract.py
```

### 3. Build contracts and dependency coverage

Inventory assembly identities/references, nested types, inheritance/interfaces, generic constraints, method signatures, explicit layouts, enum values, attributes, P/Invoke declarations, and reflection-visible members. Separate compiler-generated patterns from handwritten recovery. Preserve serialization contracts for shipped scripts: assembly/type names, field names/types, inheritance, `SerializeField`/`SerializeReference`, and relevant serialized type information in assets.

Maintain a member ledger keyed by original image, type, method signature/token, and target SHA-256. Each entry records native RVA where known, evidence, behavior status, and verification. Suggested statuses: declaration-only, native-reviewed, implemented, managed-verified, IL2cpp-verified, client-verified. Native RVAs and metadata indices are reference facts and are not expected to remain identical after an ordinary rebuild.

Prioritize dependency closures: small pure utilities and data contracts, then serialization/configuration, asset loading and bootstrap, backend session/UI, and finally world/player/gameplay systems. Avoid starting with `TarkovApplication`: its serialized UI, camera, assets, backend, hideout and raid dependencies make it a large integration slice.

**Gate:** selected subsystems have complete dependency coverage and honest unresolved-member counts. Compilation success never substitutes for implementation coverage.

### 4. Validate native, asset, and SPT compatibility

Compare exported APIs and signatures, runtime layouts, generated registration structures, AOT generic coverage, callback calling conventions, P/Invoke contracts, Burst job/reflection registration, and native plugin requirements. Include the existing `lib_burst_generated.dll` relationship. Validate serialization and startup callbacks against existing assets.

Inventory SPT prepatch ABI assumptions for this game build, BepInEx interop regeneration, injected classes, Harmony/native hooks and plugins. The current runtime logs record an SPT prepatch ABI initialization. A replacement must account for this integration. Interop cache hashes alone do not prove binary/metadata pairing.

`tools/Inspect-SptContracts.ps1` records seven prepatch APIs, 192 Il2CppInterop P/Invoke declarations, six injection-hook delegate signatures, native PlayerPrefs callback contracts, five required SPT plugin identities, and the shipped startup declarations in `evidence/spt-contracts.json`. This is a bounded integration inventory; it does not establish that every plugin/hook is covered. The prepatch's logged equality label is inaccurate, and its returned pointer is a `MethodInfo` item rather than a demonstrated native method entry.

The inspected BepInEx interop cache hash includes the DLL and other generation inputs but omits the metadata file. Staged validation must force/regenerate interop when the candidate metadata changes and verify the generated proxies against that same pair. A matching existing cache hash is insufficient. Fixed method tokens, assembly-count declaration widths, native structure versions, class injection, and callback ABI must each be checked against the candidate.

**Gate:** candidate DLL and selected matching metadata pass structural compatibility checks and staged client startup checks. Use an isolated client/data copy for integration; preserve current installed binaries and backups.

### 5. Expand verified client behavior

Advance in observable slices: bootstrap -> menu/profile load -> inventory interactions -> offline raid startup -> movement/combat/loot -> raid completion and persistence. Record reference scenarios, inputs, state transitions, outputs, failure behavior and performance budgets. Test the SPT/BepInEx configuration required by the user after each relevant slice.

**Final gate:** the replacement DLL meets the agreed client scenario coverage with the required runtime/data contracts. List every required companion artifact and verify deployment as a coherent build set in the staged client.

## Outstanding decisions and unknowns

- Whether original metadata can remain unchanged, or matching regenerated metadata is needed, and what each path requires for existing assets and SPT integration.
- Exact engine revision differences and availability of the original toolchain branch.
- Original project, package versions, scenes, compiler defines, API profile, stripping configuration, linker preservation rules, codegen settings, MSVC/SDK and native flags.
- Complete dump-generation provenance, original managed inputs, custom native modifications, reflection use and AOT generic instantiations.
- Desired functional parity and performance acceptance scenarios after the feasibility and first-source milestones.

No completion estimate for the whole client is justified from the current declaration inventory. Use completed behavioral/dependency slices to estimate subsequent work.

## Compiler references

Unity documents C# -> managed stripping -> C++ translation -> native compilation in its [IL2CPP introduction](https://docs.unity.com/en-us/engine/6000.5/manual/scripting/compilation-and-code-reload/script-compilation/backends/il2cpp/il2cpp-introduction). Its [Windows requirements](https://docs.unity.com/en-us/engine/6000.5/manual/platform-specific/windows/requirements-and-compatibility) describe the C++/SDK prerequisites. [Windows build output](https://docs.unity.com/en-us/engine/6000.5/manual/platform-specific/windows/standalone-binaries) and [IL2CPP restrictions](https://docs.unity.com/en-us/engine/6000.5/manual/scripting/compilation-and-code-reload/script-compilation/backends/il2cpp/restrictions) inform the pipeline and AOT gates. Local artifacts remain authoritative for this installed build's identities and behavior.
