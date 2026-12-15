# Make analyzer failures visible and test real file inputs

## Description

A clean diagnostic assertion must mean the analyzer completed. Establish a reliable harness for the rule changes and keep the smoke console separate from diagnostic assertions.

## Checklist

- [x] In tests/timewarp-source-generators-analyzer-tests/analyzer-test-driver.cs use one failure check before either ID filter. Surface AD0001 with context. Prove a throwing analyzer fails a negative test and cover the TW0007 path. Check generator failures too.
- [x] Support distinct case-insensitive global and per-tree maps. Exercise two paths and the tree-before-global fallback, including missing options.
- [x] Allow explicit generator paths and options. Assert TW0001 on a bad basename, no diagnostic on a valid or explicitly excluded name, and check IDs and spans.
- [x] Print the full exception in the console runner and retain its nonzero failure exit. Demonstrate that the runner actually dispatches the new cases.
- [x] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Goal (implementer restatement)

A test that asserts "no diagnostics" must only pass when the analyzer or generator actually ran to the end.
Today the driver filters results down to the rule's own ids, so an analyzer that throws (Roslyn reports AD0001)
looks clean. The harness also cannot express real editorconfig scoping, and TW0001 (the filename generator) has
no assertion at all: the smoke console only shows a build with no false positives.

Acceptance criteria:

1. `analyzer-test-driver.cs` has one failure check that runs before any id filter. Both entry points
   (`GetDiagnosticsAsync` for TW0007 and `AnalyzeAsync`) go through it. An AD0001 fails the test with the analyzer
   name, the file, and the exception text. `RunGenerators` fails when a generator throws. Tests prove a throwing
   analyzer fails a negative assertion on both entry points, and a throwing generator fails `RunGenerators`.
2. The options provider takes a global map and per-path tree maps, both case-insensitive
   (`AnalyzerConfigOptions.KeyComparer`). The old single-map form still means "same map globally and for every
   tree". Tests cover two paths with different tree settings, a tree value winning over a global value, the
   fallback to global when the tree has no value, and no value anywhere.
3. `RunGenerators` takes explicit source paths and options. TW0001 tests assert one TW0001 with id, span and
   message on a PascalCase basename, and none on a valid kebab name, a multi-dot kebab name, or a name listed in
   `excluded_files`.
4. The console runner prints the full exception (`ToString()`), still exits nonzero on any failure, and the new
   cases are registered and seen as PASS lines in a run.
5. Design regions and any reference text that describe the harness match the new behavior; Results record the
   gates. No analyzer behavior changes, so release tracking stays as is.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 657f694f-3ca9-40f6-b7a6-32b32d87af62, max-turns 500, Done — 2026-12-15T05:30:08Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session f951fed8-3688-4eae-91f1-9889cefc8f03, max-turns 500, Done — 2026-12-15T10:05:53Z
- Review oracle: general reviewer (grok 4.7), session 01a2792b-07bd-71b2-9cdc-2cec61c02982, effort 2, max-turns 120, clean — 2026-12-15
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2792b-07bd-71b2-9cdc-2cec61c02982, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-15T10:15:53Z

## Review

- Round 1: Done

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T1, T4. Original checklist: D8.
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-02, RR-harness-03, RR-files-04. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.

## Results

The analyzer test driver now fails loudly when the code under test throws. `AnalyzeTreesAsync` checks the
unfiltered diagnostics for AD0001 before any id filter and throws `AnalyzerFailureException` with the analyzer,
file and exception text. `GetDiagnosticsAsync` (TW0007) now goes through that same path instead of its own copy,
and `RunGenerators` throws when a generator throws. The options provider takes a global map and per-path tree
maps, compared with `AnalyzerConfigOptions.KeyComparer` (case-insensitive). A plain `Dictionary` argument still
means the same map globally and for every tree, so existing tests are unchanged. `RunGenerators` takes explicit
paths and options, and TW0001 now has real assertions: id, file, message, severity and the zero-width span on
PascalCase and snake_case names, and no report on kebab, multi-dot kebab, `excluded_files` or a tree-scoped
exclusion. The console runner prints the full exception. The smoke console's Design region now says it only
proves there are no false positives. No analyzer behavior changed, so `AnalyzerReleases.*.md` and the
reference docs are untouched (no doc names the test harness).

New cases: `analyzer-failure-tests.cs` (4), `analyzer-config-scope-tests.cs` (4), `file-name-rule-analyzer-tests.cs` (4),
registered in `program.cs`. The throwing analyzer derives from `GlobalUsingsRuleAnalyzer`, so it needs no new
descriptor and no `[DiagnosticAnalyzer]`/`[Generator]` attribute in this net11.0 Workspaces project
(RS1036, RS1038 and RS1041 fire on those). No suppression was added.

Gates:

- `./bin/dev build`: pass, 0 warnings, 0 errors (`/tmp/055-001-build.log`).
- The test files are not standalone runfiles. They are cases in the `timewarp-source-generators-analyzer-tests`
  console, and `./bin/dev test` has no `files` parameter. So the built console was run once:
  `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`
  gave `Passed: 119  Failed: 0  Total: 119`, exit 0.
  - analyzer-failure-tests.cs: 4/4 PASS.
  - analyzer-config-scope-tests.cs: 4/4 PASS.
  - file-name-rule-analyzer-tests.cs: 4/4 PASS.
  - analyzer-test-driver.cs and program.cs (edited): every existing case still passes (107/107). No existing
    case was hiding an AD0001.
- Mutation check: with the `ThrowOnAnalyzerFailure` call commented out, the three throwing-analyzer cases FAIL
  ("returned 0 diagnostic(s)"). The runner printed each full exception with its stack trace and exited 1. The
  driver was restored (byte-identical) and rebuilt.
- Full `./bin/dev test` (both consoles) was not run here; CI runs it on the pull request.
- `./bin/dev deps check`: not applicable, no package reference changed.
- Resume after the 2026-12-15 park ("undeclared write of brief"): the park was the brief digest not yet
  stripping `## Goal (implementer restatement)` (fixed upstream in timewarp-taratibu e4c8a77). The resume pass
  changed no product file. The product tree is the one 304f320 committed, so the gates above still stand and
  were not rerun.

### How to validate

Smoke: `./bin/dev build`, then `./bin/dev test`.
Expect: the analyzer-tests console prints `Passed: 119  Failed: 0  Total: 119`, including PASS lines for
`throwing analyzer fails AnalyzeAsync`, `throwing analyzer fails the TW0007 entry point`,
`throwing analyzer fails the scoped entry point`, `throwing generator fails RunGenerators`, the four scope cases
(`per-tree max_lines applies to its path only` and the rest), and the four `TW0001 ...` cases.
Negative check: comment out `ThrowOnAnalyzerFailure(diagnostics);` in `analyzer-test-driver.cs` and rerun.
Expect three `FAIL throwing analyzer ...` lines with full stack traces and exit code 1.

### Review

Round 1, effort 2, roster general. Counts: bug 0, suggestion 0, nit 0 (all open/fixed/wontfix zero). Disposition: clean. No misread between `## Goal (implementer restatement)` and the original checklist.

- `kanban/in-progress/055-001-make-analyzer-failures-visible-and-test-real-file-inputs/review/review-framework.md`
- `kanban/in-progress/055-001-make-analyzer-failures-visible-and-test-real-file-inputs/review/round-1/general.md`
- `kanban/in-progress/055-001-make-analyzer-failures-visible-and-test-real-file-inputs/review/round-1/merged.md`
- `kanban/in-progress/055-001-make-analyzer-failures-visible-and-test-real-file-inputs/review/disposition.md`

## Parked

2026-12-15 at ci: No CI checks ran on PR #64 into master (waited 10m; saw no workflow run for head 9319f40); a workflow on master triggers pull_request, but no check registered; the usual cause is a paths filter on that pull_request trigger, which is off the CI standard (one workflow.yml, no paths on pull_request, so every pull request reports CI). Fix: run ganda repo audit in that repo (check workflow-file) and land its fix. Refusing merge. Exception only: --allow-no-ci merges unverified.

No failing command output.
