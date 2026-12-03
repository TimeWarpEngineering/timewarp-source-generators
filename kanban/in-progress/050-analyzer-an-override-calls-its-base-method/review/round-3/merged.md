# Round 3 — merged findings
**Date:** 2026-12-04
**Sources:** general
**Scope:** fix delta 008dd6d vs 57f61a3; prior IDs carried from `review/round-2/merged.md`
**Effort:** 2 (by-diff budget, 338 lines), roster general, turn cap 120

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 4 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 4 | 1 |

## Resolved prior

- M1, M2, M3, M4, M6: fixed (round 2). No change in this delta.
- M5 (nit): wontfix, unchanged. The rationale is in round 1 and the Design region.
- M7 (bug): fixed for the shapes it named. The code fix awaits a discarded `base.M(...)` in place. Rows cover a bare block, a call beside other work, a branch, a parenthesized call, and an expression body, and each row re-runs the analyzer and expects no TWA0055. The omitted-argument gap is M9.
- M8 (nit): fixed. An async expression body that is only the base call does not count. Shape rows cover a plain, an awaited, and a parenthesized arrow body.

## Issues

### M9 — Severity: bug — Status: open
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:181
- Description: The code fix finds the discarded call by method name and argument count. The analyzer binds by symbol. In `public override async Task SaveAsync(CancellationToken ct = default) { base.SaveAsync(); }` the analyzer reports, the fix does not match the zero-argument call, and it inserts `await base.SaveAsync(ct);` above the bare call. The base runs twice and one task is still discarded, which is the M7 defect. `params` and named arguments miss the same way. A same-name overload with the same argument count is matched by mistake. If that overload returns `void`, the fix writes `await` on a void call, which does not compile (CS4008).
- Suggestion: Bind with the semantic model. Await only discarded `base.X(...)` invocations whose symbol's `OriginalDefinition` equals the overridden method's `OriginalDefinition`, the same check `CallsBase` uses. Add code-fix rows for an omitted optional argument (expect `await base.SaveAsync();` and nothing inserted) and for a same-count overload that is not the overridden method (expect the normal insert, overload untouched). Update the Design region, the `## Notes` "(same identifier and parameter count)" clause, and the reference page to match.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- None. One reviewer.

## Spec change check

- 008dd6d edits Requirements and the restatement: an async expression body that is only the base call does not count, and the fix awaits a discarded call. Round-2 M7 and M8 give the reason in the same branch. This is a stated contract change, not a silent weakening. No test assertion was loosened; the code-fix test gained a stronger check (the fixed source must report no TWA0055).
- The restatement matches the edited task. No misread.

## Evidence

- No screenshots under `evidence/` were listed for this review. This is an analyzer change with no product page.

## Gates

- No build, test, audit, or hook was run, and no targeted command. The recorded `## Results` (build 0 warnings, analyzer tests 97 passed, audit 42 passed) covers the delta.

## Fix-pass guidance

- M9 must be fixed. After the fix, add the two code-fix rows above and update `### How to validate`.
