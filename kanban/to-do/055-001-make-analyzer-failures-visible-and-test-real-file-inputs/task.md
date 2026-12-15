# Make analyzer failures visible and test real file inputs

## Description

A clean diagnostic assertion must mean the analyzer completed. Establish a reliable harness for the rule changes and keep the smoke console separate from diagnostic assertions.

## Checklist

- [ ] In tests/timewarp-source-generators-analyzer-tests/analyzer-test-driver.cs use one failure check before either ID filter. Surface AD0001 with context. Prove a throwing analyzer fails a negative test and cover the TW0007 path. Check generator failures too.
- [ ] Support distinct case-insensitive global and per-tree maps. Exercise two paths and the tree-before-global fallback, including missing options.
- [ ] Allow explicit generator paths and options. Assert TW0001 on a bad basename, no diagnostic on a valid or explicitly excluded name, and check IDs and spans.
- [ ] Print the full exception in the console runner and retain its nonzero failure exit. Demonstrate that the runner actually dispatches the new cases.
- [ ] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T1, T4. Original checklist: D8.
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-02, RR-harness-03, RR-files-04. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.
