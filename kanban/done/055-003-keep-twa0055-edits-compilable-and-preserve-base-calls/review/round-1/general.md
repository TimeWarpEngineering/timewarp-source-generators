# Round 1 — general
**Date:** 2026-12-15
**Scope reviewed:** branch `task/055-003-keep-twa0055-edits-compilable-and-preserve-base` vs merge-base `8014be85`. Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

TWA0055's analyzer, marker, and code fix now share one definition of a discarded base call. A discarded framework `ConfigureAwait` chain reports, and the fix awaits it in place. `ref readonly` is forwarded as `in`. Edits that would add a compiler error are withheld, including fix-all. Comments, indent, and line endings stay. The marker uses `global::`. The opt-out matches the exact simple name, and the `System.Object` walk is gone. The recorded build and the analyzer test assembly cover that behavior. The developer reference page still describes the old contract.

## Issues

### Issue 1 — Severity: suggestion
- File: documentation/developer/reference/analyzers/override-calls-base-analyzer.md:61
- Description: Opportunity. The developer reference still describes the TWA0055 behavior from before this change. Trigger: a reader uses the Code fix section for a `ref readonly` parameter, or the Reported section for `base.SaveAsync().ConfigureAwait(false);` as a statement. Impact: line 61 says the fix keeps `ref readonly` on the argument, which is the edit that fails with CS1525. Lines 20–22 describe which calls count and omit a discarded framework `ConfigureAwait` chain, so that chain still reads as a successful base call. The Opt out section (line 34) does not say the match is the exact simple name `OmitsBaseCallAttribute`. The checklist item that requires Design, release tracking, and reference text to move with the behavior is marked done. The Design regions, `AnalyzerReleases.Unshipped.md`, and the 1.0.0-beta.23 notes in `documentation/releases.md` already match the code. Leave the 1.0.0-beta.19 paragraph as the note for that release.
- Suggestion: Update the Reported, Opt out, and Code fix sections of `documentation/developer/reference/analyzers/override-calls-base-analyzer.md` so they match the analyzer and the code fix. A discarded framework `ConfigureAwait` on `Task` or `ValueTask` does not count. `ref readonly` is forwarded as `in`. The opt-out name is exact and the reason is nonblank. The fix keeps comments, the file's indentation, and its line endings, and it offers no action when the edit would add a compiler error. Recurrence: the task checklist already names reference text. Update this page in the same change as the rule.
- Status: open
