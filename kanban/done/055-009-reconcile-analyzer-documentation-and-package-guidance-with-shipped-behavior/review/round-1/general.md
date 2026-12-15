# Round 1 — general
**Date:** 2026-12-16
**Scope reviewed:** branch `task/055-009-reconcile-analyzer-documentation-and-package` vs `master` (merge-base `8dbdee14`), the analyzer descriptors and generators those docs describe, and the kitchen `## Results` record. Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

The change updates the readme, developer docs, and 1.0.0-beta.23 notes so they match the shipped analyzers, and it leaves analyzer behavior alone. Descriptors, marker output, code-fix ids, the measured TW0001 rerun text, and the `.editorconfig` separator notes agree with the source. One current TW0001 page still tells readers to suppress the rule with a pragma the diagnostic location cannot honor, and the how-to page still tells them to migrate an old pragma onto that same id.

## Issues

### Issue 1 — Severity: bug
- File: documentation/developer/reference/analyzers/file-name-rule-analyzer.md:14
- Description: Violation. The TW0001 reference still prescribes a suppression that does not apply. Trigger: a reader follows the Diagnostic ID callout and writes `#pragma warning disable TW0001`, including on line 1. Impact: the rule still reports. `FileNameRuleAnalyzer` builds the diagnostic with `TextSpan.FromBounds(0, 0)` (`source/timewarp-source-generators/file-name-rule-analyzer.cs:114`), which is before any directive. The same page's Suppressing Violations section (`file-name-rule-analyzer.md:149`) and the readme already say the pragma does not work. The how-to keeps the old migration (`documentation/developer/how-to-guides/configure-file-name-analyzer.md:99`): switch `#pragma warning disable TWA001` to TW0001. That produces the pragma this change just documented as dead. The task's entry-point check required a suppression that does not work to be corrected or removed.
- Suggestion: Delete the pragma from the callout and point at `.editorconfig` or `<NoWarn>`, which that page already shows. On the how-to bullet, migrate only `dotnet_diagnostic.TWA001.*` to `dotnet_diagnostic.TW0001.*`, and say a TWA001 pragma is not replaced by a TW0001 pragma. Recurrence: the current TW0001 reference and how-to are the pages that name the id; after the edit they should not instruct `#pragma warning disable TW0001`.
- Status: open
