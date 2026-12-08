# Working on EFT Decomp

Keep reconstruction work focused on game code. Preserve the original assembly names, namespace/type relationships, signatures, constraints and observable behavior. External dependencies remain DLL references; `config/source-scope.json` records their boundary.

## Recover a member

1. Identify the original image and member in matching metadata, then bind its native entry through module or generic registration.
2. Review control flow, field access, calls and exceptional paths. Preserve unusual behavior when the evidence supports it.
3. Put readable C# in the existing original assembly project. Keep uncertain bodies explicitly marked rather than replacing them with plausible behavior.
4. Verify meaningful cases against the observed contract and native behavior. A verifier can compile actual selected source with clearly identified dependency fixtures; those fixtures do not implement the external library.
5. Record provenance, source/member status and coverage. Protect recovered files from declaration regeneration.

The original physical project/source layout and exact compiler settings are unknown. Keep those representational choices distinct from recovered facts.

## Format C#

The root `.editorconfig` is copied byte for byte from [SPT server-csharp](https://github.com/sp-tarkov/server-csharp/blob/fe74b07c6361e2c6d1532dc21ba1c3b981d88d93/.editorconfig). It specifies four spaces, LF line endings, a 140-column print width and Allman braces (`csharp_new_line_before_open_brace = all`). Keep recovered assembly, namespace and member names intact when applying editor suggestions.

CSharpier 1.4.2 is pinned locally in `dotnet-tools.json`, alongside ILSpy. Restore the tools from the repository root, then check or format a specific changed C# file:

```powershell
dotnet tool restore --tool-manifest dotnet-tools.json
dotnet csharpier --version
dotnet csharpier check path/to/changed.cs
dotnet csharpier format path/to/changed.cs
```

`dotnet csharpier check . --include-generated` checks the repository's active C# and XML/project files without changing them. CI installs the formatter version from the same manifest into an isolated tool directory and runs `csharpier check . --include-generated` with read-only repository permissions. `.gitignore` and `.csharpierignore` select the scope, including local-output/native-history exclusions and the identified context-only compiler fragment.

CSharpier reads `.editorconfig`; no separate formatter configuration overrides it. Nonempty type, constructor, method and control-flow blocks use Allman opening braces on their own lines. CSharpier keeps empty bodies and auto-properties compact, and does not add braces to existing unbraced statements. Editor naming and namespace suggestions are separate from formatting.

Keep CSharpier's syntax validation enabled. It can add optional trailing commas as well as changing whitespace. A bulk formatting milestone must verify equivalent C# structure/values and XML data, refresh affected byte-hash ownership and source proofs, and rerun the relevant managed checks. Pass C# paths when only C# formatting is intended. See the official [CLI](https://csharpier.com/docs/CLI) and [configuration](https://csharpier.com/docs/Configuration) documentation.

Future declaration generation formats owned C#/XML staging under `out` before publication and ownership hashing. It retains original token/body markers and leaves the identified incomplete compiler member view untouched; generation fails if formatter validation or the subsequent formatting check fails.

## Check a milestone

With the local DLL/artifact layout described in [DLL dependencies](DLL_DEPENDENCIES.md):

```powershell
pwsh .\tools\Test-ManagedSources.ps1
pwsh .\tools\Test-ManagedSources.ps1 -Configuration Debug
python .\tools\check_source_workspace.py
git diff --check
```

Refresh affected native/source proofs and focused guard checks when their inputs change. The workspace audit checks scope, original identities, method states, generated-file ownership and DLL provenance; it does not establish every original behavior.

When a later RenderStack recovery adds methods to a file containing reviewed leaf accessors, run `python tools/refresh_renderstack_leaf_sources.py` before publishing coverage. It rebinds every existing leaf to the original metadata, module slot, native bytes and source statement, then reruns the actual-source leaf verifier in Debug and Release. The proof retains the initial recovery fingerprints and records the later source revision separately; a failed verifier restores the previous proof.

Source ownership manifests hash exact file bytes. `.gitattributes` preserves those bytes across checkouts. Coordinate bulk formatting and line-ending conversion with the ownership/proof refresh described above.

## Commit a milestone

Commit a coherent, verified recovery or workspace improvement, update the roadmap, and push it to the repository. Describe the resulting behavior and relevant validation in the commit message. Create tags only when the user explicitly requests one.

The README explains purpose, navigation and usage. Coverage belongs in the roadmap and member ledger; milestone history belongs in Git. Game binaries, extracted DLLs, build output and local caches stay outside commits.
