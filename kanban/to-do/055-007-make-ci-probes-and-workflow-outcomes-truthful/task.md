# Make CI probes and workflow outcomes truthful

## Description

A failed publishing probe, invalid mode or skipped operation must not be presented as a successful action. Preserve normal release fallback and PR classification.

## Checklist

- [ ] In .github/workflows/workflow.yml fail a bad manual probe and print success only after success. Exercise both cases separately from release fallback. Use simulated outcomes, no real release or publishing.
- [ ] Reject invalid explicit workflow modes with a nonzero result. Test PR, merge, release and event-derived defaults. Distinguish inconclusive package lookup and idempotent duplicate pushes from confirmed new publication.
- [ ] Keep release credentials out of command arguments and logs; use the existing environment-based handoff. Test control flow only with inert fixtures.
- [ ] Check callers before removing the no-op verify-samples route and obsolete build-nugets.ps1 path. Update affected endpoint help and stale test-command Design text. Demonstrate the negative paths with repeatable checks.
- [ ] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T7, T14. Original checklist: D3–D6, D7 (legacy pack script).
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-06, RR-pipeline-04, RR-x-07, RR-pipeline-03. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.
