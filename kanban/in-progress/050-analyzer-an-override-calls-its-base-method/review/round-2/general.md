# Round 2 — general
**Date:** 2026-12-04
**Scope reviewed:** fix delta, commit 57f61a3 (`fix: do not discard a base Task or a verbatim name`) against 410fab7. Prior IDs M1 to M6 re-verified by reading the post-fix diff and the updated `## Results`.

## Summary

The fix pass resolves M1, M2, M3, M4, and M6 as stated, and M5 stays wontfix with a rationale in the Design region. The analyzer now rejects a bare `Task`/`ValueTask` base call, and the code fix offers nothing for a non-async `Task`/`ValueTask` override. The task's Requirements and the restatement were edited in the same commit to say a bare call does not count. That is a stated spec change driven by review finding M1, not a silent weakening. One new interaction comes from the delta. An `async` override that already has a bare `base.M();` is now reported, and the code fix inserts a second `await base.M(args);` above it, so the base runs twice. One nit: an async expression body `=> base.M()` still counts while it discards the task.

No command was run. Both findings come from reading `override-calls-base-code-fix-provider.cs` and `override-calls-base-analyzer.cs`.

## Prior findings

| ID | Status | Verified by |
|----|--------|-------------|
| M1 | fixed | `OffersFix` returns false unless the override is async or returns void (code-fix provider :60-71). `InsertAsync` has the same guard (:96). `NonAsyncTask_Should_OfferNoFix` checks a Task expression body, a ValueTask expression body, and a Task block. The analyzer's `IsBareCall` (:191-200) and four shape rows (bare, parenthesized, async bare, ValueTask bare) cover the analyzer side. The reference page and release notes match. |
| M2 | fixed | `Identifier.Text` at :112 and :127. The "verbatim identifier" row expects `base.@event(@class);`. |
| M3 | fixed | The generator calls `AddEmbeddedAttributeDefinition` and marks the marker `[Microsoft.CodeAnalysis.Embedded]`. `omits-base-call-attribute-generator-tests.cs` runs the generator and then the analyzer with no stub, and counts CS0436 with and without Embedded across `InternalsVisibleTo`. |
| M4 | fixed | The destructor registration and the `MethodKind.Destructor` arm are gone. The Design region says why. |
| M5 | wontfix | Unchanged. The Design region records that single-line-block trivia is not kept. |
| M6 | fixed | `kebabCaseTest` and `pascalCaseTest` in the test console. |

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:67
- Description: This round made a bare `base.M();` stop counting for a `Task`/`ValueTask` base. The shape row "bare async task call does not count" (override-calls-base-analyzer-shapes.cs:138) now reports `public override async Task SaveAsync() { base.SaveAsync(); }`. `OffersFix` returns true for every async override, and `BlockChange` (:130) inserts `await base.SaveAsync();` as the first statement without looking at the existing call. The fixed method is `{ await base.SaveAsync(); base.SaveAsync(); }`. The base runs twice: once awaited, once discarded. The second call also still drops its task. No code-fix row covers this shape.
- Suggestion: When the body already has a bare call statement that binds to the overridden method, either rewrite that statement to `await base.M(...)` and insert nothing, or register no fix for that diagnostic. Add a code-fix row for the async bare-call shape that checks exact output, or one that expects zero actions.
- Status: open

### Issue 2 — Severity: nit
- File: source/timewarp-source-generators/override-calls-base-analyzer.cs:191
- Description: `IsBareCall` only treats an `ExpressionStatementSyntax` parent as bare. In `public override async Task SaveAsync() => base.SaveAsync();`, the arrow body of an async `Task` method is a statement, so the base task is discarded, but the analyzer counts the call. The compiler's CS4014 already warns there, so the gap is small. The reference page says without qualification that an expression-bodied `=> base.M()` counts.
- Suggestion: Optional. Treat an arrow-clause parent as bare when the override is `async` and the base returns `Task`/`ValueTask`, and add a shape row. Or say in the Design region that CS4014 covers that shape.
- Status: open
