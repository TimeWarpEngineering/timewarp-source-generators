# Round 1 — merged findings
**Date:** 2026-12-15
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: suggestion — Status: open
- File: documentation/developer/reference/analyzers/override-calls-base-analyzer.md:61
- Description: Opportunity. The developer reference still describes the TWA0055 behavior from before this change. Trigger: a reader uses the Code fix section for a `ref readonly` parameter, or the Reported section for `base.SaveAsync().ConfigureAwait(false);` as a statement. Impact: line 61 says the fix keeps `ref readonly` on the argument, which is the edit that fails with CS1525. Lines 20–22 describe which calls count and omit a discarded framework `ConfigureAwait` chain, so that chain still reads as a successful base call. The Opt out section (line 34) does not say the match is the exact simple name `OmitsBaseCallAttribute`. The checklist item that requires Design, release tracking, and reference text to move with the behavior is marked done. The Design regions, `AnalyzerReleases.Unshipped.md`, and the 1.0.0-beta.23 notes in `documentation/releases.md` already match the code. Leave the 1.0.0-beta.19 paragraph as the note for that release.
- Suggestion: Update the Reported, Opt out, and Code fix sections of `documentation/developer/reference/analyzers/override-calls-base-analyzer.md` so they match the analyzer and the code fix. A discarded framework `ConfigureAwait` on `Task` or `ValueTask` does not count. `ref readonly` is forwarded as `in`. The opt-out name is exact and the reason is nonblank. The fix keeps comments, the file's indentation, and its line endings, and it offers no action when the edit would add a compiler error. Recurrence: the task checklist already names reference text. Update this page in the same change as the rule.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- One finding. Nothing to collapse.

## Evidence

No screenshots were listed in the review prompt. The task folder has no `evidence/` directory. No screenshot was opened.
