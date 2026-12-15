# Measure analyzer hot paths before changing registration

## Description

Separate repeated work visible in source from costs that matter on real TimeWarp inputs. A measured no-change outcome is valid.

## Depends on

- 055-002
- 055-004
- 055-005

## Checklist

- [ ] Record reproducible baseline inputs, invocation counts, incremental step reuse, allocations and timings for a one-tree edit, import-heavy trees with and without exclusions, and interface-heavy multi-parameter methods. Compare Purpose directive traversal if warranted.
- [ ] Only hoist repeated work when the measurements justify it. Do not assume all TW0001 outputs rerun. Compare an analyzer alternative only with evidence; retain current registration if it is not an improvement.
- [ ] Check parity of diagnostics, locations, configured severity, suppressions, generated trees and exemptions. Remove any obsolete suppression only if its underlying reason disappears.
- [ ] Record before/after data and decisions in Results, including any unchanged paths. Avoid speculative performance claims.
- [ ] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T17. Original checklist: C1–C3.
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-09, RR-stem-04. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.
