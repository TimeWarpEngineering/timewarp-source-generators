# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:63
- Description: The remove-comment fix deletes only the comment trivia. A full-line comment leaves a whitespace-only line. A trailing comment leaves a trailing space. A `///` block above an indented member doubles the member's indentation, because the doc trivia holds its own newline and the indentation on both sides joins up. Fix-all across a solution, the workflow the task names, spreads this over every file. The code-fix tests check only that the comment text is gone, never the exact output.
- Suggestion: Also remove the indentation before a full-line comment and the `EndOfLine` after it (for a doc comment, only the indentation before it), and the whitespace before a trailing comment. Add exact-output tests for a full-line `//`, a trailing `//`, a `/* */` line, a `///` block above an indented member, and one document fix-all mixing them.
- Source: general
- Disposition notes:

### M2 — Severity: nit — Status: open
- File: source/timewarp-source-generators/timewarp-source-generators.csproj:36
- Description: The pack target hard-codes the code-fix DLL path as `bin\$(Configuration)\$(TargetFramework)` of the sibling project. It breaks when the output layout or one project's TFM changes.
- Suggestion: Get the path through `MSBuild` `GetTargetPath` on the `ProjectReference` and pack that item.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- None. One reviewer.

## Verified, no finding

- `comment-dating.cs` is a line-for-line port of ganda 752 `source-comments-dating.cs` (branch `task/752-audit-check-source-comments-live-only-in-the`).
- The goal restatement matches the task. No misread.
- The code-fix DLL is in the existing package artifact at `analyzers/dotnet/cs`, and the nuspec has no Workspaces dependency (checked with `unzip -l`/`unzip -p` on `artifacts/packages/TimeWarp.SourceGenerators.1.0.0-beta.17.nupkg`, read-only).
- The recorded `## Results` cover build, the analyzer test project (84 passed), and audit. Both ids are in `AnalyzerReleases.Unshipped.md`.
- The dev CLI pin bump in `Directory.Packages.props` is explained under `## Session` (package-pin-currency at attest).

## Evidence

- No screenshots were listed for this review.
