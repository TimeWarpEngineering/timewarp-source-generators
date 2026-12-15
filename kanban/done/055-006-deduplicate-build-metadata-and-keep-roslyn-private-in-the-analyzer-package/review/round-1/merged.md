# Round 1 — merged findings
**Date:** 2026-12-15
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: kanban/in-progress/055-006-deduplicate-build-metadata-and-keep-roslyn-private-in-the-analyzer-package/task.md:63
- Description: Violation. Checklist item 5 (task.md:37) requires Results to record `./bin/dev test`. Trigger: the Results bullet names the two console test projects and says CI runs them, and records no pass/fail. Impact: the acceptance record does not show the regression suite passed on this tree. The recorded `./bin/dev build`, nupkg inspection, and negative metadata checks do not replace that run. This review did not run the suite.
- Suggestion: Run `./bin/dev test` from the repo root and record the pass/fail counts under Results. If a test fails, fix the cause. Do not skip, loosen, or edit a test to make the run green.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- One reviewer. Nothing to collapse.

## Evidence

No screenshots were listed under `evidence/`. None viewed.

Inspected build output already on disk (not a new build): `artifacts/packages/TimeWarp.SourceGenerators.1.0.0-beta.23.nupkg` (both analyzer DLLs, both props files, no `lib/`, nuspec dependency group empty) and `source/timewarp-source-generators/obj/Release/net11.0/timewarp-source-generators.AssemblyInfo.cs` (one populated `CommitDate`).

Targeted command, suspected bug that `VerifyCommitDateMetadata` (`BeforeTargets="CoreGenerateAssemblyInfo"`) runs before `TimeWarpSetGitMetadata` adds `CommitDate`: `dotnet msbuild /tmp/commitdate-order/order.proj -t:Build -v:n`, a replica of the SDK `GenerateAssemblyInfo` edges plus those two targets. Order was `TimeWarpSetGitMetadata`, then `GetAssemblyAttributes`, then `VerifyCommitDateMetadata` with count 1 and `CommitHash` set. Not a finding. A direct `-t:CoreGenerateAssemblyInfo` on the analyzer project was up to date and did not print that order.
