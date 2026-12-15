# Review framework — task 055-008

**Date:** 2026-12-15
**Host task:** kanban/in-progress/055-008-measure-analyzer-hot-paths-before-changing-registration/
**Diff scope:** branch `task/055-008-measure-analyzer-hot-paths-before-changing` vs `master` (three-dot). Commits `ecfa7fe`, `12bf040`, `d5dd6fa`. 21 files, +1605 / −28. Product edits are Design comments on four analyzers plus a note on task 055-009. The measurement harness is `spikes/analyzer-hot-paths/`.
**Plan / brief:** Measure TW0001, TW0007, TWA0023, and the TWA0004 Purpose walk on real TimeWarp source and synthetic worst cases before changing registration. A measured no-change outcome is valid.
**Effort:** 3 for round 1 (by-diff, 1633 lines). Round 2 is effort 1 on the fix delta. Roster is general only.
**Reviewer roster:** general
**Session IDs:** implementer session 8f621d50-8f4c-4242-8669-60fe0617f2c0. Round 1 review session 01a27a6b-81ce-7132-bcfa-6da1fddac713. Round 2 review session id was not exposed to this run.

## Budget (by-diff)

Round 1 budget was 1633 lines, effort 3, turn cap 200. This list is the round 2 budget.

- Lines changed: 186
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Round 2

**Date:** 2026-12-15
**Diff scope:** `97696e7..HEAD` (findings.md summary cells and this task's task.md). Product C# is unchanged. Re-verified M1, M2, and M3 against `spikes/analyzer-hot-paths/results-2026-12-15.md` and the Gates record. Did not re-run build, test, or audit.
**Effort:** 1 (general).
**Session:** not exposed to this run.

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Apply the `tw-review-standards` **Evidence policy** and **Review rubric**
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
