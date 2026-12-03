# Round 3 — general
**Date:** 2026-12-04
**Scope reviewed:** fix delta 008dd6d vs 57f61a3 (code-fix provider, analyzer, shape and code-fix tests, reference page, release notes, `AnalyzerReleases.Unshipped.md`, task.md)

## Summary

The fix pass closes M7 and M8 for the shapes the tests cover. The analyzer treats an async expression body that is only `base.M()` as discarded. The code fix now awaits a discarded `base.M(...)` in place instead of inserting a second call, and each code-fix row re-runs the analyzer to check that TWA0055 is cleared. One gap remains. The code fix finds the discarded call by method name and argument count, not by the bound symbol. A bare call that leaves out an optional argument is not matched, so the fix still inserts a second call, which is the M7 defect.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:181
- Description: `IsDiscardedBaseCall` requires `invocation.ArgumentList.Arguments.Count == method.ParameterList.Parameters.Count`. The analyzer binds the call by symbol, so it reports a bare call that omits an optional argument. The code fix does not match that call, falls through to the insert path, and leaves the bare call in place. Example, a common async shape:

  ```csharp
  public class BaseWidget { public virtual Task SaveAsync(CancellationToken ct = default) => Task.CompletedTask; }
  public class Widget : BaseWidget
  {
    public override async Task SaveAsync(CancellationToken ct = default)
    {
      base.SaveAsync();
    }
  }
  ```

  The fix produces `await base.SaveAsync(ct);` followed by the original `base.SaveAsync();`, so the base runs twice and one task is still discarded. The test's "clears TWA0055" check passes, because the inserted awaited call counts. A `params` argument list or named arguments cause the same miss. The opposite case also fails: a same-name overload with the same argument count is matched. If that overload returns `void`, the fix writes `await base.Save("x");`, which does not compile (CS4008).
- Suggestion: Match by symbol, the way the analyzer does. Get the semantic model with `document.GetSemanticModelAsync`, resolve the overridden method (`semanticModel.GetDeclaredSymbol(method)?.OverriddenMethod`), and await only the discarded `base.X(...)` invocations whose `GetSymbolInfo(...).Symbol.OriginalDefinition` equals that method's `OriginalDefinition`. Add code-fix rows for an omitted optional argument (expect `await base.SaveAsync();` and no inserted call) and for a same-count overload that is not the overridden method (expect the normal insert and no `await` on the overload). Update the Design region, the Notes line "(same identifier and parameter count)", and the reference page if the matching rule changes.
- Status: open

## Verified from round 2

- M7: fixed for the tested shapes (block, call beside other work, branch, parenthesized, expression body). The omitted-argument shape above is a gap in the same fix, filed as a new id.
- M8: fixed. `IsBareCall` treats an `ArrowExpressionClauseSyntax` parent as discarded only when the override is async. The shape rows cover a plain, an awaited, and a parenthesized arrow body. The code fix prefixes `await` and keeps the expression body.

## Gates

No build, test, audit, or hook was run, and no targeted command was needed: the miss follows from reading line 181 against the analyzer's symbol binding. The recorded `## Results` (build 0 warnings, analyzer tests 97 passed, audit 42 passed) covers this delta, and it says the test console was not re-run on this pass. That console has no edits in the delta, so the build record covers it.
