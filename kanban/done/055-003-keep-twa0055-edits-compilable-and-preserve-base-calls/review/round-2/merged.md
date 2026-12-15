# Round 2 — merged findings
**Date:** 2026-12-15
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: suggestion — Status: fixed
- File: documentation/developer/reference/analyzers/override-calls-base-analyzer.md:22
- Description: Opportunity, closed on the fix delta. The developer reference now matches the analyzer and the code fix. Trigger: a reader uses the Reported, Opt out, or Code fix section. The Reported section says a discarded framework `ConfigureAwait` on `Task` or `ValueTask` does not count, matched by symbol, and that assignment, a discard assignment, and an argument use count. The Opt out section says the match is the exact simple name `OmitsBaseCallAttribute` and that a null, empty, or whitespace reason still reports. The Code fix section says `ref readonly` is forwarded as `in`, a discarded `ConfigureAwait` chain is awaited in place, comments, indentation, and line endings are kept, and no action is offered when the edit would add a compiler error. Those sentences match `OverrideCallsBaseShape.DiscardedExpression`, `OverrideCallsBaseAnalyzer.HasReasonedOptOut`, and `OverrideCallsBaseCodeFixProvider`.
- Suggestion: None. The page is the fix.
- Source: general
- Disposition notes: Fixed in commit `6eb379a`. Re-checked against the shape, the analyzer, and the code fix. No new finding.

## Duplicates / conflicts

- M1 is the round 1 finding, carried forward and closed. No new findings to collapse.

## Evidence

No screenshots were listed in the review prompt. The task folder has no `evidence/` directory. No screenshot was opened. The reference page was read as the product page under review: the title `OverrideCallsBaseAnalyzer (TWA0055)` matches the rule, and the new Reported, Opt out, and Code fix copy matches the code.
