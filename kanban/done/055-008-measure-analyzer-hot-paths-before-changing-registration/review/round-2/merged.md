# Round 2 — merged findings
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
- File: spikes/analyzer-hot-paths/findings.md:160
- Description: Re-verified against `results-2026-12-15.md` lines 178–183. Compliant `ms/run` is 0.812 / 7.515 / 6.958, published as 0.81 / 7.5 / 7.0. No-Purpose is 136.692 / 547.976 / 273.357, published as 136.7 / 548.0 / 273.4. The parentheticals are the `ns/call` column (1694, 3826, 4654, 285369, 279010, 182848). Architecture reports 36 diagnostics, matching the log. The 976/599 sentence is gone; the bullet cites 1577 calls and 104 reports (`results-2026-12-15.md:91`). `task.md` Results uses 0.81 / 7.5 / 7.0. The keep-the-walk decision is unchanged.
- Suggestion: None. The round-1 fix holds.
- Source: general
- Disposition notes: Confirmed in round 2 by reading the raw table. No gate re-run.

### M2 — Severity: suggestion — Status: fixed
- File: kanban/in-progress/055-008-measure-analyzer-hot-paths-before-changing-registration/task.md:83
- Description: Re-verified. Ganda TW0001 cold-run median 27.460 ms minus no-op 0.505 ms is 26.955 ms, published as 27.0 ms (13.7 µs a tree, 1.2% of 2274.437 ms). The minimum beside it is 9.624 − 0.491 = 9.1 ms (0.4%). `findings.md` also quotes the raw 27.460 and 9.624. The "under 0.5%" claim is now limited to the minimum and the other medians. The "about 5 µs a tree" rate stays on the incremental-table cold medians (10.089–10.297 ms for edit, append, and no change; remove-first is stated separately as 10.8 ms). Task 055-009 still says about 5 µs a file, which matches that incremental cold cost.
- Suggestion: None. The round-1 fix holds.
- Source: general
- Disposition notes: Confirmed in round 2. The remove-first incremental cold median is 10.759 ms and is reported as 10.8 ms in the change table, so the prose range 10.1–10.3 ms is the other three cold medians. 10.759 ms is still about 5 µs a tree and 0.47% of binding.

### M3 — Severity: bug — Status: fixed
- File: kanban/in-progress/055-008-measure-analyzer-hot-paths-before-changing-registration/task.md:142
- Description: Re-verified the record only. Gates quotes `./bin/dev test`, exit 0, generator console succeeded, analyzer tests 165 passed / 0 failed, dev CLI tests 35 passed / 0 failed, on the clean tree at `22e78d1870cf9a0221cb495b17f73f8fb1057743`. `git diff 22e78d1..HEAD` changes only this `task.md` and `review/round-1/merged.md`. The product commit `12bf040` and the findings correction `44b8c09` are ancestors of that commit. This review did not run the suite.
- Suggestion: None. The round-1 fix holds.
- Source: general
- Disposition notes: Confirmed in round 2. The recorded outcome covers the committed code because later commits are markdown in this kitchen.

## Duplicates / conflicts

- One reviewer. Nothing to collapse. No new findings on the fix delta.

## Evidence

No screenshots were listed for this review. None were viewed.
