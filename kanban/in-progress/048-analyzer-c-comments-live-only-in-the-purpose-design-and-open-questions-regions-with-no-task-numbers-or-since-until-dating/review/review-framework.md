# Review framework

## Budget (by-diff)

- Lines changed: 160
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Framework — task 048

**Date:** 2026-12-03
**Host task:** kanban/in-progress/048-analyzer-c-comments-live-only-in-the-purpose-design-and-open-questions-regions-with-no-task-numbers-or-since-until-dating/
**Diff scope:** branch `task/048-analyzer-c-comments-live-only-in-the-purpose` vs `master` (commits 12903a2..9f6b3be)
**Plan / brief:** task.md `## Description` and `## Goal (implementer restatement)`: TWA0053 (comment outside Purpose/Design/Open Questions), TWA0054 (dating inside them), both off by default, remove-comment code fix with fix-all.
**Round 4 scope:** fix delta `7b31064..50de3ce` (M4), effort 1, general, run inline by the review oracle
**Effort:** 3, roster axes general (one general reviewer, run inline by the review oracle)
**Reviewer roster:** general
**Session IDs:** review oracle, Claude Code (claude-opus-5-5), session not exposed

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
