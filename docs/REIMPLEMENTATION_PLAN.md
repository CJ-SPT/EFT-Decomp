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
| Reviewed source coverage | Nine fully reviewed assemblies and 220 complete RenderStack types cover 292 types and 1,637 fields. Including mixed Main and RenderStack, 11,252 method declarations are reviewed: 11,164 concrete bodies and 88 abstract interface members | `evidence/member-ledger.json` |
| Main inventory and size methods | Original 35 inventory/size bodies plus thirteen additional `IntVec2` methods; integer geometry preserves wrapping, negative square-root cases, boxed equality and hash behavior. `IntVec2` has 14 of its 20 methods reviewed | `evidence/main-simple-methods-promotion.json`, `evidence/inventory-methods-promotion.json`, `evidence/intvec2-promotion.json` |
| Native leaf accessors | 7,822 complete native leaf bodies paired to original module tokens, owned fields, native layouts and existing source; 1,214 unique native instruction streams, 1,932 source files. Isolated actual-source checks include noncanonical Boolean bytes | `evidence/leaf-accessors-recovery.json` |
| `NewAssembly` | All eight types, 31 methods and thirteen fields reviewed, including `TypesDictionary<T>` and DataProvider singleton, type discovery, lifetime/state changes, serialization and partial-failure behavior | `evidence/types-dictionary-recovery.json`, `evidence/data-provider-recovery.json` |
| `GlobalEvents` | All fifteen types, sixty methods (51 concrete/nine abstract) and 22 fields; callback/reentrancy order, pooling, framing, origin handling, JSON dispatch and disposal failure behavior | `evidence/global-events-recovery.json` |
| `RenderStack` | Mixed library: 3,037 reviewed bodies include volumes, resources, orchestration, antialiasing, render utilities, color correction, tone mapping, lens filters, blur, Classic/Fast/Ultimate Bloom, autoexposure, Digital Glitch, optical filters and generic profiles/quality data. 220 types have independent logical declaration checks; 3,559 concrete bodies remain unresolved | `evidence/renderstack-bloom-pair-recovery.json`, `evidence/renderstack-autoexposure-recovery.json`, `evidence/renderstack-digital-glitch-recovery.json`, `evidence/renderstack-optical-filters-recovery.json` |
| `SkillManager` (Main slice) | 135 recovered bodies in `EFT/SkillManager.cs`: the full Buff family (FloatBuff rules, ProbabilityBuff rolls, Gain/Loss/Boolean and obsolete generic `Buff<T>`), the SkillAction family (`SkillAction`, `SkillAction<T>`, `SkillDependency<T>` completion/filtering), interface accessors, bonus/perk setters, event accessors and non-Settings `<>c`/display-class lambdas. The global-settings chain (`Settings`, `SkillAction.Factor`, `SkillDependency<T>` constructor/handler) and three `CreatePhysical` castclass lambdas remain explicit unknowns, as do all slice-2 `SkillManager` bodies (`Create*`, constructors, weapon-buff getters, mastering) | `evidence/skillmanager-recovery.json`, `evidence/skillmanager-native.json`, `tools/verify-skillmanager/` |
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

**Current closures:** `PlayerEnums`, `PoolTools`, `bsg.system.buffers`, `ItemTemplate.Types`, `ItemComponent.Types`, `LoopedQueue`, `AnimationSystem.Types`, `NewAssembly` and `GlobalEvents` have reviewed managed source and separate verifiers. 68 managed verification projects cover these closures, Main slices and selected RenderStack members. The Main native leaf batch passes 42,503 cases/171,660 checks; the next thirteen `IntVec2` methods pass 3,561 cases/14,992 checks. The SkillManager Buff/SkillAction slice adds 135 recovered bodies and 217 focused checks per configuration. DataProvider adds 89 behavioral/62 contract checks; GlobalEvents adds 86 behavioral checks and 105 logical declaration records.

RenderStack now has 3,037 reviewed bodies across 476 types and 445 protected source files, with 220 complete types. This milestone recovers 115 bodies: 17 Classic/Fast Bloom bodies, 13 autoexposure bodies, 32 Digital Glitch bodies and 53 optical-filter bodies. Native command and cleanup order, callback reentry, history/resource publication, numeric edge cases and complete original declaration/API contracts are checked. Two erased bounding intrinsics, the erased SearchHits constructor and three erased frustum intrinsics remain unknown.

The four new focused verifiers add 7,909 checks per configuration. Debug and Release solution builds pass with zero warnings/errors and all 68 verifier projects pass; RenderStack checks total 1,040,000 per configuration. Python runs 149 tests with 1 existing Windows symlink skip and no failures/errors; CSharpier checks 11,578 files. All 1,699 native leaf bindings were replayed, including 18 changed source files. The final audit matches 4,191 current identities across 54 method/integration proofs. All five shared coverage files are byte-identical on replay, and the workspace audit passes.

Independent original declaration checks bind type, method, field, property and event tokens to native owners, complete signatures/accessors, generic constraints and flags. Defaults, attributes and narrow compiler names remain checked; explicit generic host dispatch restores only independently bound missing DummyDll MethodImpl data. Exception regions, cleanup, native generic registrations and engine wrapper/cache identities are retained. Implicit field initializers preserve original BeforeFieldInit with exact ordered IL guards; abstract declarations add no concrete-body coverage. Frustum verification restores exactly three original nested-private TypeDef flags after legal C# compilation; raw original/runtime-delegate signatures retain narrowly documented compiler differences, and the four runtime methods and delegate type receive no completion claim.

Focused verifiers compile actual selected source with explicit recording boundaries where needed. Classic/Fast Bloom, autoexposure, Digital Glitch and the vintage, grayscale, hue-focus, texture-mask and fisheye filters connect recovered effect/profile/settings code with generic profile bases, volume values, target pools and render utilities. Bloom retains captured and live settings plus partial-material failure order; autoexposure preserves pyramid/history reset and late first-run publication; Digital Glitch retains native protected cleanup and first-release failure behavior. The optical filters preserve shared-material lifetime, genuine no-op setters and callback-sensitive command order. Maintained antialiasing and startup/camera/effect integrations retain zero duplicate promotions. Unity rendering, image contexts, native containers, math and Burst compilation remain explicit controlled boundaries. No GPU or original native code executes; full engine/driver/CRT and allocation-failure internals remain outside the proofs.

Main remains mixed: 8,005 reviewed methods across 2,111 partial types, 91,055 explicit unknown bodies and 4,946 preserved declarations. RenderStack remains mixed: 3,559 explicit unknown bodies and 303 preserved declarations. Across game source, 98,456 bodies remain explicitly unknown and 5,892 declarations remain preserved outside reviewed assemblies. Focused closures do not establish completion of their enclosing assemblies.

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
- RenderStack recovery beyond the selected volume, collection/resource and camera/feature/effect orchestration closures: erased frustum/bounding intrinsics, the erased SearchHits constructor, further GPU resource management and effect-specific behavior remain open.
- Invalid/obfuscated C# identifiers, generated members, generic shared bodies and indirect-call targets.
- Dump-generation provenance beyond the sampled/hash-bound native pairing.
- Broader modding examples and improved cross-assembly navigation as behavior is recovered.

No game-code completion estimate is justified from declaration counts alone. Advance and measure coverage within the explicit game source scope by recovered source and reviewed behavior.
