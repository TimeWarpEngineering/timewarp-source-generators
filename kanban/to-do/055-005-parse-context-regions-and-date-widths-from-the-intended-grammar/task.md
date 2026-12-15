# Parse context regions and date widths from the intended grammar

## Description

Recognize valid C# region syntax consistently in TWA0004 and TWA0053. Fix the overlong parenthesized date match without changing the established task-number grammar.

## Depends on

- 055-001

## Checklist

- [ ] Read directive names once from structured trivia in the analyzer assembly. Test normal, spaced and tabbed directives, nested contexts, and TWA0053 fixer parity on all supported trivia kinds. Keep Workspaces out of the analyzer.
- [ ] Isolate the headerless Widget.g.cs case from the header-only case for Purpose. Pin the existing behavior of empty Purpose and declaration-spanning regions; record B2/B3 as policy questions, not new restrictions.
- [ ] Use exact 4/2/2 widths for the parenthesized date path, not calendar validation. Assert (20260-122-031) does not match, normal dates and child task IDs still do, and keyword behavior does not regress.
- [ ] Retain the required (256) and (4096) matches. RR-comments-01 was rejected; broad numeric narrowing is not part of this fix.
- [ ] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T10, T12. Original checklist: B1–B4, C3 (correctness baseline).
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-10, RR-comments-03, RR-comments-04, RR-x-14. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.
