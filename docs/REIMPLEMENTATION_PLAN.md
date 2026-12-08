# Managed reconstruction roadmap

Scope updated December 8, 2026, America/New_York: reconstruct game code as managed source so humans can understand and mod it. Unity, framework and third-party dependencies are DLL references. Preserve original game assembly/project organization and keep the README focused on stable usage documentation.

## Deliverable and fidelity rules

The deliverable is a browsable managed C# reconstruction of game code, organized in a maintained solution with projects corresponding to original game assemblies and DLL references for external dependencies. Preserve original namespaces, nested types, inheritance, interfaces, field/property/event contracts, enum storage and values, generic constraints, and method signatures. Recovered method bodies should express the observed behavior in readable C#.

Native addresses, metadata tokens, artifact hashes, and evidence identify the source of each recovery. They are reference identifiers and are not promises about compiler output. Physical original source paths and project files are unknown; use one file per authored type and namespace folders without presenting that layout as recovered filesystem provenance.

Unrecovered bodies must remain explicit and searchable. Do not count dummy `ret`/default-return bodies, proxy calls, inferred declarations, or generated placeholders as recovered logic. Interface/abstract/runtime-provided members should retain their appropriate declaration form. Compiler-generated patterns should be represented by compiler output where that preserves the observed contract.

Building a playable game, producing/deploying a replacement native DLL, matching the existing engine ABI, and running the original client are outside this deliverable. Managed builds and focused tests validate source quality and recovered behavior. Static native inspection remains useful evidence for recovering that behavior.

## Current source baseline

| Area | Established state | Evidence |
| --- | --- | --- |
| Maintained workspace | 39 game source projects and 118 external DLL dependencies account for all 157 original images; reviewed game projects and separate checkers form the default managed build | `config/source-scope.json`, `src/manifest.json`, project `.source-status.json` files |
| `PlayerEnums` | Eleven authored types plus two compiler-generated named types and the module; nine enums, 263 literals, two constants, one classification method and two compiler constructors | `evidence/behavioral-slice.json`, `evidence/member-ledger.json` |
| `PoolTools` | Original `ListPool<T>`/`ObjectPool<T>` with FIFO behavior, callback ordering, preallocation, disposal and failure paths; five type definitions/nine methods including compiler patterns | `evidence/pool-tools-contract.json`, `evidence/pool-tools-behavior.json`, `evidence/pool-tools-validation.json` |
| `bsg.system.buffers` | Both original generic `ArrayPoolExtensions.Preallocate` overloads, including rent-before-return ordering and partial failure effects; four type definitions/four methods including compiler patterns | `evidence/buffers-recovery.json` |
| `LoopedQueue` | Fixed-capacity generic queue, reserved-array pooling, wraparound, clearing, indexing and failure/disposal effects; all four types, 18 concrete methods and six fields | `evidence/looped-queue-recovery.json` |
| `AnimationSystem.Types` | Original animation interfaces and value wrappers; eight types, 72 methods (five concrete and 67 abstract), ten fields, 12 properties and four events. Engine hashing remains a DLL call | `evidence/animation-types-recovery.json` |
| Inventory contracts | Original `ItemTemplate.Types` and `ItemComponent.Types` interfaces, generic constraints, template constructor and serialized getter; 14 type definitions/13 method declarations across the two assemblies | `evidence/item-types-recovery.json`, `tools/verify-item-types/` |
| Original contract | All 14 type definitions, 275 fields, three methods and 229 inherited vtable identities matched in the prior artifact comparison | `evidence/type-contracts.json`, `evidence/player-enums-contract-validation.json` |
| Behavioral checks | Managed checker covers classification boundaries/samples, declarations, constants, attributes and constructor behavior | `tools/Test-PlayerEnumsSlice.ps1` |
| Source/DLL inventory | Game source scope: 19,306 types, 115,600 methods and 99,086 fields. External DLL scope: 13,810 types, 98,384 methods and 57,101 fields. External methods are excluded from game recovery work | `config/source-scope.json`, `evidence/assembly-graph.json` |
| Reviewed source coverage | Nine fully reviewed assemblies and 83 complete RenderStack types cover 155 types and 766 fields. Including mixed Main and RenderStack, 10,498 method declarations are reviewed: 10,410 concrete bodies and 88 abstract interface members | `evidence/member-ledger.json` |
| Main inventory and size methods | Original 35 inventory/size bodies plus thirteen additional `IntVec2` methods; integer geometry preserves wrapping, negative square-root cases, boxed equality and hash behavior. `IntVec2` has 14 of its 20 methods reviewed | `evidence/main-simple-methods-promotion.json`, `evidence/inventory-methods-promotion.json`, `evidence/intvec2-promotion.json` |
| Native leaf accessors | 7,822 complete native leaf bodies paired to original module tokens, owned fields, native layouts and existing source; 1,214 unique native instruction streams, 1,932 source files. Isolated actual-source checks include noncanonical Boolean bytes | `evidence/leaf-accessors-recovery.json` |
| `NewAssembly` | All eight types, 31 methods and thirteen fields reviewed, including `TypesDictionary<T>` and DataProvider singleton, type discovery, lifetime/state changes, serialization and partial-failure behavior | `evidence/types-dictionary-recovery.json`, `evidence/data-provider-recovery.json` |
| `GlobalEvents` | All fifteen types, sixty methods (51 concrete/nine abstract) and 22 fields; callback/reentrancy order, pooling, framing, origin handling, JSON dispatch and disposal failure behavior | `evidence/global-events-recovery.json` |
| `RenderStack` | Mixed library: 2,418 reviewed bodies include native leaves, volume/spatial preparation, collections/resources, feature selection, camera phases and image-effect orchestration. 83 types have independent logical declaration-contract checks; 4,178 concrete bodies remain unresolved | `evidence/renderstack-feature-context-recovery.json`, `evidence/renderstack-feature-set-recovery.json`, `evidence/renderstack-camera-renderer-recovery.json`, `evidence/renderstack-image-effects-recovery.json` |
| Source formatting | SPT server EditorConfig, pinned CSharpier 1.4.2, Allman block braces, four spaces, LF and 140 columns; formatting is journaled separately from recovery and checked in CI | `.editorconfig`, `dotnet-tools.json`, `.github/workflows/format.yml`, `docs/CONTRIBUTING.md` |
| Dependency graph | 157 original assemblies and 856 references, dependency closures and SCCs; ownership classification is explicitly heuristic | `evidence/assembly-graph.json` |
| Static recovery tools | Metadata-107 reader, native type/generic graph inspection, native method/address pairing and bounded disassembly | `tools/inspect_metadata107.py`, `tools/inspect_type_contracts.py`, `tools/inspect_runtime_startup.py` |

Historical native execution checks strengthen the provenance of `PlayerEnums`, but additional game or Unity player builds are not required for further source recovery. The [previous native-oriented plan](history/REIMPLEMENTATION_PLAN.native-20261208.md) is retained as superseded investigation context.

## 1. Map the original assemblies and dependencies

- Decode assembly identities and original references, with complete type/member counts and dependency cycles.
- Distinguish game/application code, third-party libraries, and framework/engine dependencies using explicit provenance.
- Retain original assembly names in projects. Use project references for reconstructed dependencies and documented reference inputs for the rest.
- Record remaining coverage by assembly and member; scaffolding is not implementation.

**Gate:** every original image has an identified role, project/reference disposition, declaration coverage, and unresolved-body count. Do not silently omit large or difficult assemblies.

**Established:** the assembly/dependency graph accounts for every original image and reference. The explicit scope selects game source projects and external DLL references. Some game support classifications remain provisional; most game method behavior remains unrecovered.

## 2. Create a navigable declaration mirror

- Generate projects and per-type source files only for the selected game assemblies, preserving namespace/type relationships and native identifiers.
- Account for all 157 original image identities as game source or external DLL references. The synthetic `Il2CppDummyDll` metadata helper is a reference dependency, not an additional original game assembly.
- Treat dummy assemblies as declarations only. Replace concrete placeholder bodies with explicit unrecovered-body markers before presenting generated source.
- Preserve interfaces, delegates, abstract/extern members, generic parameters, attributes and constant values in the managed representation.
- Record reviewed and unrecovered members within the same original assembly project. Protect reviewed files during regeneration and retain per-member status; do not create duplicate source trees by recovery status.
- Report any identifier sanitization, unsupported metadata or declaration omissions. Preserve the original name/token in a lookup index.

**Gate:** mod authors can navigate the original API surface in the solution, locate a member's native evidence, and tell whether its body has been recovered. Generated projects are not counted as fully reconstructed assemblies.

**Established:** the main assembly's generated source accounts for all 104,006 methods, including 99,060 concrete bodies initially marked unresolved and 4,946 declaration-only members. Its primary C# representation has no repeated unresolved-body markers. Explicit compiler/data sidecars preserve 32 types that cannot be rendered faithfully as C#. External generated source projects are removed from the active workspace and their APIs are supplied through DLL references.

## 3. Recover readable managed implementations

- Recover complete dependency closures and useful modding entry points, with native control flow, state changes, exceptional paths, and callback order made explicit.
- Prioritize shared infrastructure used by the main client, then inventory/items, settings, networking/serialization, player behavior and other mod-relevant systems.
- Preserve unusual observed behavior rather than substituting a convenient new implementation.
- Keep native disassembly/pseudocode and source design decisions distinguishable. Unproven interpretations stay visible in the member ledger.

**Current closures:** `PlayerEnums`, `PoolTools`, `bsg.system.buffers`, `ItemTemplate.Types`, `ItemComponent.Types`, `LoopedQueue`, `AnimationSystem.Types`, `NewAssembly` and `GlobalEvents` have reviewed managed source and separate verifiers. 46 managed verification projects cover these closures, Main slices and selected RenderStack members. The Main native leaf batch passes 42,503 cases/171,660 checks; the next thirteen `IntVec2` methods pass 3,561 cases/14,992 checks. DataProvider adds 89 behavioral/62 contract checks; GlobalEvents adds 86 behavioral checks and 105 logical declaration records.

RenderStack now has 2,418 reviewed bodies across 427 types and 392 protected source files, with 83 complete types. This orchestration milestone adds 112 bodies: 49 camera-renderer/support methods, 22 feature-context/keyword-scope methods, 21 feature-set/iterator/support methods and 20 image-effect/context/profiler/default-callback methods. Actual sources connect camera render phases, feature selection and lazy renderer creation, upscaler-relative target selection, effect ping-pong buffers, notifications and ordered disposal. Callback failures preserve prior state and resource changes; only RenderResult.Skip suppresses an effect target swap. The prior presenter depth conversion now preserves CVTTSS2SI behavior for NaN/range cases, adding 26 checks without new coverage. Seven intrinsic/Burst search helpers stay explicitly unresolved.

The four new focused verifiers and one integration verifier add 2,607 checks per configuration. Debug and Release solution builds pass with zero warnings/errors and all 46 verifier projects pass; RenderStack checks total 958,215 per configuration. The Python suite runs 149 tests with 1 existing Windows symlink skip and no failures/errors; CSharpier checks 11,502 files. All 1,699 prior native leaf bindings were replayed against the 10 expanded source files. The final audit matches 1,566 current input identities across 32 method/integration proofs. Publication from 30 proofs leaves all five shared coverage files byte-identical on replay, and the workspace audit passes.

Independent original declaration checks bind type, method, field and property tokens to native owners, complete signatures/accessors and flags. Parameter/return attributes, defaults and narrow compiler names remain checked. Iterator state, enumerator cleanup, exception continuation and native wrapper/cache identities are retained; implicit field initializers preserve original BeforeFieldInit with exact ordered IL guards. The four abstract IImageEffect declarations remain in contract comparisons and add no concrete-body coverage.

Focused verifiers compile actual selected source with explicit recording boundaries where needed. Image-effect integration executes 29 unchanged actual sources spanning contexts, render ordering, TargetPool, camera resources, ConstantBuffer and Utils lifetime calls; it adds no duplicate method promotions. Camera-renderer checks exercise observed phase/failure order and controlled AA/upscaler/feature callbacks. No GPU or original native code executes. Original matrix/tangent/zeroing helper bytes, tables, constants and layouts are retained; host math/CRT implementation equivalence remains unestablished. Existing managed Unity math reference checks establish required APIs/layouts rather than full external behavior. Engine scheduling/device behavior, arbitrary concurrent mutation, native thread-abort routing and host-versus-original collection internals remain outside the proofs.

Main remains mixed: 7,870 reviewed methods across 2,081 partial types, 91,190 explicit unknown bodies and 4,946 preserved declarations. RenderStack remains mixed: 4,178 explicit unknown bodies and 303 preserved declarations. Across game source, 99,210 bodies remain explicitly unknown and 5,892 declarations remain preserved outside reviewed assemblies. Leaf batches and focused closures do not establish completion of their enclosing assemblies.

**Verified edge cases:** full LoopedQueue insertion logs and throws rather than growing; its list constructor preserves the observed unwrapped tail. Inventory weight evaluates virtual weight before reading stack count; every nonzero rotation swaps dimensions. Ammo accuracy arithmetic keeps unchecked integer wrapping. Type-keyed insertion uses the generic argument's declared type while element removal uses its runtime type.

**Dependency priority:** reference available dependency DLLs. Check original identity and required API before replacing an extracted API-only reference with a managed implementation DLL. Public source can aid investigation, but external implementations do not become reconstruction projects. Game-specific changes embedded in a vendor fork require the original fork's API reference rather than an assumed stock-package replacement.

**Gate:** reviewed C# bodies, original declarations/dependencies, focused behavioral checks, and honest unresolved-member counts for each selected closure.

## 4. Make the workspace useful for mod authors

- Provide source navigation across original assemblies and namespaces, searchable native RVAs/tokens, and a member-status index.
- Retain native layout/serialization information when it helps authors understand fields, contracts, and hooks.
- Keep mod-host APIs and interop proxies identifiable as integration references rather than reconstructed gameplay code.
- Add concise usage examples tied to recovered code when they clarify a modding task.

**Gate:** a reader can find an original type/member, understand its known managed behavior and relationships, and trace its provenance without interpreting a build log.

## 5. Verify and maintain coverage

- Build reviewed managed projects in Debug and Release and run meaningful tests for recovered behavior.
- Check declaration counts, project references, native/body mappings, generic signatures, enums and constants against the reference artifacts.
- Preserve compiler-generated contracts and record known representational differences.
- Update the roadmap/member ledger when source coverage changes. Put run details and verification evidence in `evidence/` or `out/`, not the README.
- Commit and push verified milestones to [EFT-Decomp](https://github.com/CJ-SPT/EFT-Decomp). Create tags only at the user's explicit request. Keep original binaries, extracted DLLs and generated output local.

**Completion gate:** the managed reconstruction covers the requested original code surface with readable source, original structural identities, traceable body status, and verified recovered logic. Required source work is incomplete while its declarations or bodies remain absent/unreviewed. A green build alone is not proof of code recovery.

## Open recovery work

- Refine original dependency ownership/source-availability classification and declaration fidelity beyond identity/count checks.
- Recovery of the large main assembly and other game-specific logic beyond the current closures.
- RenderStack recovery beyond the selected volume, collection/resource and camera/feature/effect orchestration closures: seven intrinsic/Burst helpers, remaining render-stack coordination, further GPU resource management and effect-specific behavior remain open.
- Invalid/obfuscated C# identifiers, generated members, generic shared bodies and indirect-call targets.
- Dump-generation provenance beyond the sampled/hash-bound native pairing.
- Broader modding examples and improved cross-assembly navigation as behavior is recovered.

No game-code completion estimate is justified from declaration counts alone. Advance and measure coverage within the explicit game source scope by recovered source and reviewed behavior.
