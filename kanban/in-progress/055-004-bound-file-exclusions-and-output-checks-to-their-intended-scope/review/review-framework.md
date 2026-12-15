# Review framework — task 055-004

**Date:** 2026-12-15
**Host task:** kanban/in-progress/055-004-bound-file-exclusions-and-output-checks-to-their-intended-scope/
**Diff scope:** Round 2 reviews the fix delta since round 1, commit `91c7b5d`: `documentation/releases.md` and `source/timewarp-source-generators/file-name-rule-analyzer.cs`. No later product commit. Product paths in the working tree are clean. Round 1 scope, kept for the trail: branch `task/055-004-bound-file-exclusions-and-output-checks-to-their` vs merge-base `e57f9f0`.
**Plan / brief:** Re-verify round 1 M1 (per-rule folder lists in the beta.23 release note) and M2 (final newline on `file-name-rule-analyzer.cs`). The task still bounds TW0001 and TW0007 `excluded_files` to a literal-safe basename matcher and bounds output-folder checks below the deepest known root, each rule keeping its own folder list.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review round 2, reviewer-grok (grok), print-mode review oracle, 2026-12-15. Round 1 reviewer session and implementer sessions are on `task.md`.

## Budget (by-diff)

- Lines changed: 105
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

Round 1 budget, kept for the trail: 1185 lines changed, effort 3, roster general, turn cap 200.

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Apply the `tw-review-standards` **Evidence policy** and **Review rubric**
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
