# Review framework — task 055-009

**Date:** 2026-12-16
**Host task:** kanban/in-progress/055-009-reconcile-analyzer-documentation-and-package-guidance-with-shipped-behavior/
**Diff scope:** branch `task/055-009-reconcile-analyzer-documentation-and-package` vs `master` (merge-base `8dbdee14`). 26 files, 404 lines. Product diff is the readme, developer docs, release notes, and small comment, newline, and csproj hygiene. This `review/` tree is untracked.
**Plan / brief:** Reconcile analyzer documentation and package guidance with shipped behavior. Do not change analyzer semantics. The `## Goal (implementer restatement)` matches the task checklist. No misread.
**Effort:** 2
**Reviewer roster:** general
**Session IDs:** review oracle Grok `01a27b9c-3bd1-70a2-809d-73fd20834630` (GANDA_SESSION `887681`). Implementer `9b2de219-6632-4388-8c1d-daa446207476` (work.md).

## Budget (by-diff)

- Lines changed: 404
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Apply the `tw-review-standards` **Evidence policy** and **Review rubric**
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
