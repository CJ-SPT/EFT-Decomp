# Working on EFT Decomp

Keep reconstruction work focused on game code. Preserve the original assembly names, namespace/type relationships, signatures, constraints and observable behavior. External dependencies remain DLL references; `config/source-scope.json` records their boundary.

## Recover a member

1. Identify the original image and member in matching metadata, then bind its native entry through module or generic registration.
2. Review control flow, field access, calls and exceptional paths. Preserve unusual behavior when the evidence supports it.
3. Put readable C# in the existing original assembly project. Keep uncertain bodies explicitly marked rather than replacing them with plausible behavior.
4. Verify meaningful cases against the observed contract and native behavior. A verifier can compile actual selected source with clearly identified dependency fixtures; those fixtures do not implement the external library.
5. Record provenance, source/member status and coverage. Protect recovered files from declaration regeneration.

The original physical project/source layout and exact compiler settings are unknown. Keep those representational choices distinct from recovered facts.

## Check a milestone

With the local DLL/artifact layout described in [DLL dependencies](DLL_DEPENDENCIES.md):

```powershell
pwsh .\tools\Test-ManagedSources.ps1
pwsh .\tools\Test-ManagedSources.ps1 -Configuration Debug
python .\tools\check_source_workspace.py
git diff --check
```

Refresh affected native/source proofs and focused guard checks when their inputs change. The workspace audit checks scope, original identities, method states, generated-file ownership and DLL provenance; it does not establish every original behavior.

Source ownership manifests hash exact file bytes. `.gitattributes` preserves those bytes across checkouts. Avoid blanket formatting or line-ending conversion of generated files.

## Commit a milestone

Commit a coherent, verified recovery or workspace improvement, update the roadmap, and push it to the repository. Use an annotated `milestone/<name>` tag for a useful checkpoint. Describe the resulting behavior and relevant validation in the commit message.

The README explains purpose, navigation and usage. Coverage belongs in the roadmap and member ledger; milestone history belongs in Git. Game binaries, extracted DLLs, build output and local caches stay outside commits.
