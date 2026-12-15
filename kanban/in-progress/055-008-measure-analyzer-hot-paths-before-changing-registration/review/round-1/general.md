# Round 1 — general
**Date:** 2026-12-15
**Scope reviewed:** branch `task/055-008-measure-analyzer-hot-paths-before-changing` vs `master`, against the original checklist and `## Goal (implementer restatement)`. Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

The harness measures the paths the task named. TW0001 incremental counts match `GetOptions` (an edit reruns one tree; removing the first tree reruns every remaining tree). TW0007, TWA0023, and the TWA0004 traversal comparison support keeping the current registrations: real-source hoist savings stay under about 1 ms beside multi-second binding. The product diff is Design comments plus a 055-009 pointer. Two records are wrong or missing: the published TWA0004 rule times contradict `results-2026-12-15.md`, and `## Results` never records `./bin/dev test`.

## Issues

### Issue 1 — Severity: bug
- File: spikes/analyzer-hot-paths/findings.md:152
- Description: Violation. The published TWA0004 rule times are not the raw log. Trigger: findings.md says compliant rule time is nuru 1.8 ms (3.9 µs/tree) and ganda 6.3 ms (3.2 µs/tree). `results-2026-12-15.md:178` records 0.812 ms (1694 ns/call) and 7.515 ms (3826 ns/call). The no-Purpose nuru figure is 141 ms in the summary and 136.692 ms in the log. `task.md` Results repeats 1.8 / 6.3 / 6.8. The same findings file states that architecture `source/` has 976 plain-looking usings of which 599 are shebang runfiles; that split is not in the raw log. Impact: the task's deliverable is the measured record, and a later reader cannot reconcile the decision table with the log. The keep-the-walk decision still holds on the log (compliant rule time stays milliseconds against about 2 s of binding). The traversal table (about a quarter faster with no Purpose, same allocation order) does match the log.
- Suggestion: Recompute the findings.md TWA0004 rule-time rows and the `task.md` Results cell from `results-2026-12-15.md`. Delete the 976/599 sentence or paste the command and its output into the raw log. Recurrence: derive summary cells from the raw table instead of retyping them.
- Status: open

### Issue 2 — Severity: suggestion
- File: kanban/in-progress/055-008-measure-analyzer-hot-paths-before-changing-registration/task.md:63
- Description: Opportunity. The ganda TW0001 headline uses the minimum and omits the cold-run median. Trigger: `results-2026-12-15.md:46` records a cold-run median of 27.460 ms and a minimum of 9.624 ms. findings.md reports 9.1–9.7 ms and labels it "min/incremental-table cold". `task.md` Results reports 9.1 ms and says every measured cost on real source is under 0.5% of binding. 27.460 / 2274.437 is 1.2%. The incremental-table cold medians are about 10 ms, about 0.45% of binding, which is where the "about 5 µs a tree" rate comes from. Impact: the percentage in Results is true of the minimum and of those later cold medians, and false of the cold-run median the harness uses as its primary statistic. Keeping the generator does not flip at 27 ms.
- Suggestion: In `task.md` Results, show the cold-run median beside the minimum and qualify "under 0.5%". Leave the 055-009 "about 5 µs a file" rate tied to the incremental-table cold medians. Recurrence: when a summary quotes the minimum, quote the median column from the same raw row.
- Status: open

### Issue 3 — Severity: bug
- File: kanban/in-progress/055-008-measure-analyzer-hot-paths-before-changing-registration/task.md:46
- Description: Violation. The original checklist requires a recorded `./bin/dev test` run, and that item is checked. Trigger: `## Results` records `./bin/dev build` and a Release build of the spike, then names the analyzer test files and says CI runs them. It does not record that `./bin/dev test` ran. Impact: the gate the task required is absent from the record. The product edits are comments, so this is a missing record, not a suspected test failure. Gates were not re-run in this review.
- Suggestion: Run `./bin/dev test` and record the command and the outcome under Gates. Do not treat "CI runs it" as that run. Recurrence: the checklist line stays the gate; Results quotes the command and the outcome.
- Status: open
