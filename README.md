# EFT Decomp

**Readable managed C# reconstruction of Escape from Tarkov's IL2CPP game code, for understanding and modding.**

[Explore the source](src/) · [Roadmap & coverage](docs/REIMPLEMENTATION_PLAN.md) · [DLL dependencies](docs/DLL_DEPENDENCIES.md) · [Contributing](docs/CONTRIBUTING.md)

## The project

EFT Decomp restores game code into a solution organized around the original assemblies, namespaces and types. Reviewed implementations live beside members that still need recovery, with metadata tokens, native addresses and evidence connecting the C# to the installed client.

Unity, framework and third-party libraries are **DLL references**. The project focuses on the game's managed code surface; it does not produce a playable game or replacement native client.

> **Work in progress.** Many method bodies remain unrecovered. A declaration, an extracted API DLL or a successful build does not establish that the original behavior has been recovered. Current coverage and priorities belong in the [roadmap](docs/REIMPLEMENTATION_PLAN.md).

## Get started

Open **[GameAssembly.sln](GameAssembly.sln)** in your C# IDE to browse the game projects.

The solution contains the 39 game source projects. The default build includes reviewed game projects. The other projects remain available for browsing and recovery. The [project rules](AGENTS.md) cover the source-only workflow.

DLL-dependent builds and full API navigation use locally extracted reference DLLs and matching client artifacts. Set up the layout in the [DLL dependency guide](docs/DLL_DEPENDENCIES.md) before building. Binaries and generated output are excluded from this repository.

## Find your way around

| Location | Purpose |
| --- | --- |
| [`src/`](src/) | One source project per selected original game assembly. |
| [`config/source-scope.json`](config/source-scope.json) | Explicit boundary between game source and external DLL dependencies. |
| [`src/manifest.json`](src/manifest.json) | Source projects, DLL identities and recovery-state inventory. |
| [`tools/`](tools/) | Static inspection and source generation. |
| [`evidence/`](evidence/) | Artifact identities, recovery decisions and historical reports. |
| [`docs/REIMPLEMENTATION_PLAN.md`](docs/REIMPLEMENTATION_PLAN.md) | Coverage, priorities and remaining work. |

For inventory code, start with [Item](src/Assembly-CSharp/EFT/InventoryLogic/Item.cs), [AmmoTemplate](src/Assembly-CSharp/EFT/InventoryLogic/AmmoTemplate.cs), [Weapon](src/Assembly-CSharp/EFT/InventoryLogic/Weapon.cs) and [ItemTemplate](src/Assembly-CSharp/EFT/InventoryLogic/ItemTemplate.cs). Recovered bodies carry `Reimplemented token=` comments.

## Read recovery status

| State | Meaning |
| --- | --- |
| **Reviewed** | The selected source has contract and behavior evidence recorded in the project status and member ledger. |
| **Mixed** | Some members are reviewed; the enclosing assembly still contains unresolved code. |
| **Declaration** | The observed API is available for navigation; its concrete bodies still need recovery. |

Unrecovered concrete bodies throw `NotImplementedException` with an `UNRECOVERED IL2CPP BODY` marker. Abstract, interface and runtime-provided members retain their declaration form.

Each source project's `.source-status.json` records its state. Generated projects also include `.unrecovered-methods.json` and `.type-reference-map.json` indexes for original tokens, native locations and source paths. Explicit `.il` sidecars retain compiler/data declarations that cannot be represented faithfully in C#.

## Recovery workflow

1. Match the original assembly, type and member contract.
2. Recover behavior from the matching client artifacts and record the evidence.
3. Write readable C# in the existing game project and preserve unusual behavior visible in the original.
4. Record the recovered members and update the roadmap.

## Code style

The repository uses the SPT server's EditorConfig and a pinned local CSharpier tool: four spaces, LF line endings, a 140-column limit and Allman braces for code blocks.

See the [contributing guide](docs/CONTRIBUTING.md) for the source workflow.

## Declaration generation

For declaration generation, restore the pinned inspection tool with `dotnet tool restore`, then use `tools/Generate-ReferenceSources.ps1`. The generator respects the source/DLL boundary, protects reviewed files and rejects unexplained edits to generated files.

Original physical source paths and project files have not been recovered. The workspace follows the observed assembly, namespace and type structure; its development target and compiler settings are not claims about the original build.
