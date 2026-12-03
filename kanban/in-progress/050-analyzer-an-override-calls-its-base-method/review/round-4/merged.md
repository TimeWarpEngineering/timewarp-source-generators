# Round 4 — merged findings
**Date:** 2026-12-04
**Sources:** general
**Scope:** fix delta cf82ca7 vs 008dd6d; prior IDs carried from `review/round-3/merged.md`
**Effort:** 2 (by-diff budget, 303 lines), roster general, turn cap 120

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 5 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 4 | 1 |

## Resolved prior

- M1, M2, M3, M4, M6, M7, M8: fixed (earlier rounds). The delta does not change them. M7's await-in-place path now binds by symbol, which also covers the shapes M7 left to M9.
- M5 (nit): wontfix, unchanged. Rationale is in `review/round-1/merged.md` and the code-fix Design region.
- M9 (bug): fixed. The code fix awaits a discarded `base.X(...)` only when the bound symbol's `OriginalDefinition` equals the overridden method's `OriginalDefinition`. This is the analyzer's `CallsBase` check. New code-fix rows: an omitted optional argument becomes `await base.SaveAsync();` with nothing inserted, and a same-count `void` overload is left as written while `await base.SaveAsync(id);` is inserted. Both rows check that the fixed source reports no TWA0055. Design region, `## Notes`, Requirements, the reference page, releases, and `AnalyzerReleases.Unshipped.md` no longer say "same identifier and parameter count".

## Issues

None new.

## Duplicates / conflicts

- None. One reviewer.

## Spec change check

- cf82ca7 edits Requirements and the restatement to say the match is by symbol. That narrows what the fix rewrites, for the reason round-3 M9 gives. No test assertion was loosened. The test file added two rows and kept the "fixed source reports no TWA0055" check.
- The restatement matches the task. No misread.

## Evidence

- No screenshots under `evidence/` were listed for this review. This is an analyzer change with no product page.

## Gates

- No build, test, audit, hook, or targeted command was run. The recorded `## Results` (build 0 warnings, analyzer tests 97 passed, audit 42 passed) covers the delta.
