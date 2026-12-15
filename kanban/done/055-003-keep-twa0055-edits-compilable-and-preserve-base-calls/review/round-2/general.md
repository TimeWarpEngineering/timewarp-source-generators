# Round 2 — general
**Date:** 2026-12-15
**Scope reviewed:** Fix delta since round 1. Product file: `documentation/developer/reference/analyzers/override-calls-base-analyzer.md` (commit `6eb379a`). Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

Round 1 M1 asked the developer reference to match the analyzer and the code fix. The Reported, Opt out, and Code fix sections now do. A discarded framework `ConfigureAwait` on `Task` or `ValueTask` does not count, the opt-out is the exact simple name with a nonblank reason, and `ref readonly` is forwarded as `in`. The page also records comment, indent, and line-ending fidelity, and that no action is offered when the edit would add a compiler error. Those sentences match `OverrideCallsBaseShape`, `HasReasonedOptOut`, and `OverrideCallsBaseCodeFixProvider`. The recorded results cover this Markdown-only fix and say the earlier build and the 123 passing analyzer tests still describe the compiled tree. No new defect.

## Issues

### Issue 1 — Severity: suggestion
- File: documentation/developer/reference/analyzers/override-calls-base-analyzer.md:22
- Description: Round 1 M1, re-checked. The Reported section (line 22), the Opt out section (line 45), and the Code fix section (lines 61–65) now match the code. A discarded framework `ConfigureAwait` does not count. The opt-out name is `OmitsBaseCallAttribute` and a null, empty, or whitespace reason still reports. `ref readonly` is forwarded as `in`. Comments, indentation, and line endings are kept, and the fix offers no action when the edit would add a compiler error.
- Suggestion: None. The page is the fix.
- Status: fixed
