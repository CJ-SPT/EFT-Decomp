# Decompilation project rules

Focus on recovering readable C# from the original game artifacts. Preserve original names, signatures, tokens and known behavior. Leave unknown bodies explicitly marked.

## Formatting only

- Formatting is the only automatic step after editing. Use the repository's pinned CSharpier formatter on the C# and project files you changed. Follow `.editorconfig` and preserve existing line endings for other files.
- Keep CI limited to CSharpier formatting. Do not create, restore or run tests, verification projects, fixtures or test runners.
- Do not run builds, audits, smoke tests, linting or other verification steps. Do not add additional CI jobs or pre-commit checks.
- Only make an exception when the user explicitly asks for that action. A request to continue decompilation does not grant an exception.
- Static inspection of the original code, metadata and disassembly is part of source recovery. Record the evidence used without claiming new verification.

Older reports and historical project notes describe past work. They do not require rerunning checks or restoring retired projects.
