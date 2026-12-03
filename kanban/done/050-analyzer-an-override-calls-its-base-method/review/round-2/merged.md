# Round 2 — merged findings
**Date:** 2026-12-04
**Sources:** general
**Scope:** fix delta 57f61a3 vs 410fab7; prior IDs carried from `review/round-1/merged.md`

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 3 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 3 | 1 |

## Resolved prior

- M1 (bug): fixed. No fix is registered for a non-async Task/ValueTask override, and the analyzer does not count a bare Task/ValueTask call. Covered by `NonAsyncTask_Should_OfferNoFix` and four shape rows.
- M2 (bug): fixed. `Identifier.Text`, and the "verbatim identifier" row expects `base.@event(@class);`.
- M3 (suggestion): fixed. The marker is Embedded. A generator-driver test runs without a stub and checks CS0436.
- M4 (nit): fixed. The destructor registration is removed.
- M5 (nit): wontfix, unchanged. The rationale is in round 1 and the Design region.
- M6 (nit): fixed. The locals are camelCase.

## Issues

### M7 — Severity: bug — Status: fixed
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:67
- Description: An async override that already has a bare `base.M();` is now reported (shape row "bare async task call does not count"). The code fix inserts `await base.M(args);` above the existing call, so the fixed method calls the base twice: once awaited, once discarded. No code-fix row covers this shape.
- Suggestion: When the body already has a bare call statement to the overridden method, rewrite it to `await base.M(...)` and insert nothing, or register no fix. Add a code-fix row with exact output or zero actions.
- Source: general
- Disposition notes: The code fix awaits each discarded `base.M(...)` in the body (same identifier and parameter count) and inserts nothing else. Covered for a bare block, a call beside other work, a call inside a branch, and a parenthesized call. The fixed source reports no TWA0055.

### M8 — Severity: nit — Status: fixed
- File: source/timewarp-source-generators/override-calls-base-analyzer.cs:191
- Description: `async Task M() => base.M();` discards the base task, but the arrow-body call counts because `IsBareCall` only checks for an `ExpressionStatementSyntax` parent. CS4014 already warns there.
- Suggestion: Optional. Treat that arrow body as bare when the override is async, and add a shape row. Or record in the Design region that CS4014 covers it. A wontfix with that rationale is acceptable.
- Source: general
- Disposition notes: An async expression body that is only the base call does not count, including a parenthesized call. `=> await base.M()` still counts. The code fix prefixes `await` and leaves the expression body.

## Duplicates / conflicts

- None. One reviewer.

## Spec change check

- The commit edits the task's Requirements and the restatement so that a bare Task/ValueTask call does not count, and so that a non-async Task/ValueTask override gets no fix. The same commit and round-1 M1 give the reason. This is a stated contract change, not a silent weakening. The restatement matches the edited task, so there is no misread.

## Evidence

- No screenshots under `evidence/` were listed for this review. This is an analyzer change with no product page.

## Gates

- No build, test, audit, or hook was run. The recorded `## Results` (build 0 warnings, 97 tests passed, audit 42 passed) covers the delta, and the new test files are listed in `### How to validate`.

## Fix-pass guidance

- M7 must be fixed. M8 can be fixed or marked `wontfix` with the CS4014 rationale on this file.
- After the fix, update the test count in `### How to validate`.
