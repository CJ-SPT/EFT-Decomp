# DLL dependencies

Game code belongs in source projects. Unity, framework and third-party code is consumed through DLL references. `config/source-scope.json` records that boundary for every original assembly; `src/manifest.json` records the selected projects and dependency artifacts.

For the existing relative reference paths, use this local layout:

```text
<client folder>/
├── IL2CPP Dump/DummyDll/          extracted API reference assemblies
└── Development/GameAssembly/     this repository checkout
```

Static native inspection also uses `GameAssembly.dll` and `EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat` from that client folder. Reference DLLs and client binaries are local inputs; they are excluded from Git.

| Input | Use |
| --- | --- |
| Matching existing managed implementation DLL | Preferred external dependency when its assembly identity and required API have been checked against the client. |
| Original `IL2CPP Dump/DummyDll` artifact | Compile-time API reference for the exact extracted client surface. Its placeholder bodies do not implement runtime behavior. Generated projects use `Reference`/`HintPath` entries pointing to these installed files. |
| SDK framework reference DLLs | Framework APIs for the maintained development target. These are supplied by the .NET SDK rather than framework source projects. |
| Reviewed game project | Recovered game code can use a `ProjectReference` to another reviewed game project, as with the inventory contracts. |

An interop proxy can expose a different managed API and forwarding behavior. A similarly named DLL or a stock upstream package can also differ from the client's fork. Check identity and required contracts before substituting either for an original reference input.

The **DLL references** solution folder links original dependency artifacts for inspection. It contains files, not generated source projects. Public upstream source links may help explain a dependency, while its active project dependency remains a DLL reference.

The isolated RenderStack zone-geometry verifier uses existing Unity 6000.5.7f1 editor CoreModule and MathematicsModule implementations for pure managed math. `pwsh tools/verify_renderstack_math_references.ps1` rebuilds the Release verifier without executing it, checks the required types, members and value layouts against the matching client API DLLs, and records both sets of hashes. The workspace audit rebuilds and replays that comparison for this verifier only and rejects game projects that reach it through project dependencies. It does not authorize substituting those DLLs into game source projects or claim complete engine behavior equivalence. Refresh the proof after changing the verifier or its dependency inputs.

The scope file includes provisional game support libraries whose ownership is not established. Its exceptions explain these choices and vendor forks. Refine those decisions from artifact evidence without renaming an original assembly or silently replacing a client-specific API.
