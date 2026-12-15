# Round 1 — general
**Date:** 2026-12-15
**Scope reviewed:** branch `task/055-006-deduplicate-build-metadata-and-keep-roslyn-private` vs `master`, and the code those edits reach (`TimeWarp.Build.Tasks` 2.0.1-beta.3 props, SDK `CoreGenerateAssemblyInfo` edges, the code-fix project, the packed beta.23 nupkg, and generated `AssemblyInfo.cs`). Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

The change deletes the second, empty `CommitDate` producer and `convert-timestamp.ps1`, makes `msbuild/repository.props` the only repository-path definition and normalizes `RepositoryRoot` after the audit-readable declaration, deletes the unused dev CLI packaging props, and marks `Microsoft.CodeAnalysis.CSharp` `PrivateAssets="all"` on the packable analyzer project. `VerifyCommitDateMetadata` and `VerifyAnalyzerPackage` fail the build when that metadata or the analyzer-only layout regresses. The packed `TimeWarp.SourceGenerators.1.0.0-beta.23.nupkg` has both DLLs under `analyzers/dotnet/cs`, props under `build/` and `buildTransitive/`, no `lib/`, and an empty `net11.0` dependency group. Generated assembly info has one populated `CommitDate`. The code-fix project is unchanged: build-only `ProjectReference` and a private Workspaces reference.

A targeted order check (not a repo build) showed `VerifyCommitDateMetadata` runs after `TimeWarpSetGitMetadata` has added the attribute. The recorded `./bin/dev test` outcome is missing.

## Issues

### Issue 1 — Severity: bug
- File: kanban/in-progress/055-006-deduplicate-build-metadata-and-keep-roslyn-private-in-the-analyzer-package/task.md:63
- Description: Violation. Checklist item 5 (task.md:37) requires Results to record `./bin/dev test`. Trigger: the Results bullet names the two console test projects and says CI runs them, and records no pass/fail. Impact: the acceptance record does not show the regression suite passed on this tree. The recorded `./bin/dev build`, nupkg inspection, and negative metadata checks do not replace that run. This review did not run the suite.
- Suggestion: Run `./bin/dev test` from the repo root and record the pass/fail counts under Results. If a test fails, fix the cause. Do not skip, loosen, or edit a test to make the run green.
- Status: open
