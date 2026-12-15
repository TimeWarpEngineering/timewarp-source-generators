# Round 1 — merged findings
**Date:** 2026-12-15
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: spikes/analyzer-hot-paths/findings.md:152
- Description: Violation. The published TWA0004 rule times are not the raw log. Trigger: findings.md says compliant rule time is nuru 1.8 ms (3.9 µs/tree) and ganda 6.3 ms (3.2 µs/tree). `results-2026-12-15.md:178` records 0.812 ms (1694 ns/call) and 7.515 ms (3826 ns/call). The no-Purpose nuru figure is 141 ms in the summary and 136.692 ms in the log. `task.md` Results repeats 1.8 / 6.3 / 6.8. The same findings file states that architecture `source/` has 976 plain-looking usings of which 599 are shebang runfiles; that split is not in the raw log. Impact: the task's deliverable is the measured record, and a later reader cannot reconcile the decision table with the log. The keep-the-walk decision still holds on the log (compliant rule time stays milliseconds against about 2 s of binding). The traversal table (about a quarter faster with no Purpose, same allocation order) does match the log.
- Suggestion: Recompute the findings.md TWA0004 rule-time rows and the `task.md` Results cell from `results-2026-12-15.md`. Delete the 976/599 sentence or paste the command and its output into the raw log. Recurrence: derive summary cells from the raw table instead of retyping them.
- Source: general
- Disposition notes: Every TWA0004 rule-time cell in findings.md and task.md Results is now the raw `ms/run` and `ns/call` value (0.81 / 7.5 / 7.0 ms compliant; 136.7 / 548.0 / 273.4 ms without Purpose). The 976/599 grep sentence is deleted; the bullet now cites the logged 1577 calls and 104 reports. The other summary tables were rechecked against the log and match. (implement-fix-2, 2026-12-15)

### M2 — Severity: suggestion — Status: fixed
- File: kanban/in-progress/055-008-measure-analyzer-hot-paths-before-changing-registration/task.md:63
- Description: Opportunity. The ganda TW0001 headline uses the minimum and omits the cold-run median. Trigger: `results-2026-12-15.md:46` records a cold-run median of 27.460 ms and a minimum of 9.624 ms. findings.md reports 9.1–9.7 ms and labels it "min/incremental-table cold". `task.md` Results reports 9.1 ms and says every measured cost on real source is under 0.5% of binding. 27.460 / 2274.437 is 1.2%. The incremental-table cold medians are about 10 ms, about 0.45% of binding, which is where the "about 5 µs a tree" rate comes from. Impact: the percentage in Results is true of the minimum and of those later cold medians, and false of the cold-run median the harness uses as its primary statistic. Keeping the generator does not flip at 27 ms.
- Suggestion: In `task.md` Results, show the cold-run median beside the minimum and qualify "under 0.5%". Leave the 055-009 "about 5 µs a file" rate tied to the incremental-table cold medians. Recurrence: when a summary quotes the minimum, quote the median column from the same raw row.
- Source: general
- Disposition notes: findings.md and task.md now quote the ganda TW0001 cold-run median (27.0 ms, 13.7 µs a tree, 1.2% of binding) with the minimum (9.1 ms) beside it. The Results summary says the largest measured cost is 1.2% and that only this median exceeds 0.5%. The "about 5 µs a tree" rate is tied to the incremental-table cold medians (10.1–10.3 ms). (implement-fix-2, 2026-12-15)

### M3 — Severity: bug — Status: fixed
- File: kanban/in-progress/055-008-measure-analyzer-hot-paths-before-changing-registration/task.md:46
- Description: Violation. The original checklist requires a recorded `./bin/dev test` run, and that item is checked. Trigger: `## Results` records `./bin/dev build` and a Release build of the spike, then names the analyzer test files and says CI runs them. It does not record that `./bin/dev test` ran. Impact: the gate the task required is absent from the record. The product edits are comments, so this is a missing record, not a suspected test failure. Gates were not re-run in this review.
- Suggestion: Run `./bin/dev test` and record the command and the outcome under Gates. Do not treat "CI runs it" as that run. Recurrence: the checklist line stays the gate; Results quotes the command and the outcome.
- Source: general
- Disposition notes: `./bin/dev test` ran on the clean claimed worktree at `22e78d1` (independent verification outside the walk): exit 0, generator console succeeded, analyzer tests 165 passed / 0 failed, dev CLI tests 35 passed / 0 failed. Results Gates records the command and that outcome. Later commits change only markdown, so the run covers the committed code. The checklist line keeps its original wording. (implement-fix-2 resume, 2026-12-15)

## Duplicates / conflicts

- One reviewer. Nothing to collapse.

## Evidence

No screenshots were listed for this review. None were viewed.
