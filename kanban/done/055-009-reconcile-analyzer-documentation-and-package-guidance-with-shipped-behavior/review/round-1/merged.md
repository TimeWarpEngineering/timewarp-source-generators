# Round 1 — merged findings
**Date:** 2026-12-16
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: documentation/developer/reference/analyzers/file-name-rule-analyzer.md:14
- Description: Violation. The TW0001 reference still prescribes a suppression that does not apply. Trigger: a reader follows the Diagnostic ID callout and writes `#pragma warning disable TW0001`, including on line 1. Impact: the rule still reports. `FileNameRuleAnalyzer` builds the diagnostic with `TextSpan.FromBounds(0, 0)` (`source/timewarp-source-generators/file-name-rule-analyzer.cs:114`), which is before any directive. The same page's Suppressing Violations section (`file-name-rule-analyzer.md:149`) and the readme already say the pragma does not work. The how-to keeps the old migration (`documentation/developer/how-to-guides/configure-file-name-analyzer.md:99`): switch `#pragma warning disable TWA001` to TW0001. That produces the pragma this change just documented as dead. The task's entry-point check required a suppression that does not work to be corrected or removed.
- Suggestion: Delete the pragma from the callout and point at `.editorconfig` or `<NoWarn>`, which that page already shows. On the how-to bullet, migrate only `dotnet_diagnostic.TWA001.*` to `dotnet_diagnostic.TW0001.*`, and say a TWA001 pragma is not replaced by a TW0001 pragma. Recurrence: the current TW0001 reference and how-to are the pages that name the id; after the edit they should not instruct `#pragma warning disable TW0001`.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- One reviewer. Nothing to collapse.

## Evidence

The review prompt listed no screenshots under `evidence/`. None were opened. The pages were judged from the markdown and from the analyzer source those pages describe.
