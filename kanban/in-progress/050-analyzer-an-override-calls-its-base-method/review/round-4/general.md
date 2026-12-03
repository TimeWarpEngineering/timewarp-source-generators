# Round 4 — general
**Date:** 2026-12-04
**Scope reviewed:** fix delta cf82ca7 vs 008dd6d (code-fix provider, code-fix tests, reference page, releases, `AnalyzerReleases.Unshipped.md`, task.md)

## Summary

cf82ca7 closes M9. `TryAwaitDiscardedCalls` now takes the semantic model, resolves the override's `OverriddenMethod.OriginalDefinition`, and awaits a discarded `base.X(...)` only when the invocation's bound symbol has the same `OriginalDefinition`. That is the same check `OverrideCallsBaseAnalyzer.CallsBase` uses. The fix also unwraps a parenthesized receiver, as the analyzer's `IsBaseAccess` does. The code-fix test workspace now has core metadata references, so symbols bind. The two rows round 3 asked for are in: an omitted optional `CancellationToken` (expects `await base.SaveAsync();`, nothing inserted) and a same-count `void` overload (expects the real call inserted, overload left as written). Each row also re-runs the analyzer and expects no TWA0055. No new defects found.

## Verification

- Analyzer and fix agree on what a discarded call is. Analyzer `IsBareCall`: the invocation, after parentheses, is the expression of an `ExpressionStatementSyntax`, or the async arrow body. Fix: `ExpressionStatementSyntax.Expression` or `ArrowExpressionClauseSyntax.Expression`, after parentheses, is the invocation. Both skip lambdas and local functions (`DescendInto` / `DescendIntoBody`).
- Symbol match: both compare `called.OriginalDefinition` with `overridden.OriginalDefinition` by `SymbolEqualityComparer.Default`. A same-name overload, including the `void` one that caused CS4008 in M9, is not matched, so no `await` lands on a void call.
- An unbound call (`info.Symbol` null) is not awaited, and the fix inserts the real call. The analyzer does not count that call either, so the result is consistent.
- `_ = base.M();` is not touched by the fix. The analyzer counts a discard assignment, so it does not report that case.
- Design region, XML summary, task Requirements, restatement, `## Notes`, the reference page, release notes, and `AnalyzerReleases.Unshipped.md` all say "bound by symbol" now. The old "(same identifier and parameter count)" clause is gone.
- The shared base in the test gained `SaveAsync(int)` and `void SaveAsync(string)`. The other rows call `base.SaveAsync()` with no arguments, which still binds to the zero-argument method.

## Issues

None.

## Gates

No build, test, audit, hook, or targeted command was run. The recorded `## Results` covers this delta: `./bin/dev build` 0 warnings, the analyzer-tests project run (Passed 97, Failed 0) with the code-fix file named for the new rows, and `ganda repo audit` 42 passed.
