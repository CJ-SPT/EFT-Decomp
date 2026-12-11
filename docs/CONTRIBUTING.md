# Working on EFT Decomp

Keep reconstruction work focused on game code. Preserve the original assembly names, namespace/type relationships, signatures, constraints and observable behavior. External dependencies remain DLL references; `config/source-scope.json` records their boundary.

## Recover a member

1. Identify the original image and member in matching metadata, then bind its native entry through module or generic registration.
2. Review control flow, field access, calls and exceptional paths. Preserve unusual behavior when the evidence supports it.
3. Put readable C# in the existing original assembly project. Keep uncertain bodies explicitly marked rather than replacing them with plausible behavior.
4. Record the native evidence and recovery state. Protect recovered files from declaration regeneration.

Follow the [project rules](../AGENTS.md). Do not add or run tests or verification by default. Reports under `evidence/` can reference the retired harnesses used to produce them.

The original physical project/source layout and exact compiler settings are unknown. Keep those representational choices distinct from recovered facts.

## Open the solution in Rider

Open `GameAssembly.sln` to browse the game assemblies and DLL references. If Rider selects Unity's bundled SDK, choose the system `dotnet` executable in **Settings → Build, Execution, Deployment → Toolset and Build**. Save the choice for this solution. Machine paths belong in the local `.DotSettings.user` file.

## C# style

Follow the root `.editorconfig`. Use four spaces, LF line endings, a 140-column print width and Allman braces. Preserve original assembly, namespace and member names when applying editor suggestions.

Formatting is the only automatic step after edits. Use `dotnet csharpier format` with the changed C# or project file paths. The repository pins CSharpier in `dotnet-tools.json`. CI is limited to [CSharpier formatting](../.github/workflows/format.yml). Keep line endings intact and limit formatting changes to the code being edited.

## Recovery records

Update member status and the roadmap as recovery progresses. Distinguish static observations from historical execution results. Keep the README focused on purpose, navigation and usage. Keep game binaries, extracted DLLs, build output and local caches outside commits.
