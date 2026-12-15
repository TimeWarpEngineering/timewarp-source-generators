# Review framework — task 055-004

**Date:** 2026-12-15
**Host task:** kanban/in-progress/055-004-bound-file-exclusions-and-output-checks-to-their-intended-scope/
**Diff scope:** branch `task/055-004-bound-file-exclusions-and-output-checks-to-their` vs merge-base `e57f9f0` (`master...HEAD`, 6 commits). Product diff is the shared path matcher, TW0001, TW0007, SourceFileOwnership, the new analyzer tests, and the docs and release notes that describe them. Untracked kitchen: `review/`.
**Plan / brief:** Bound TW0001 and TW0007 `excluded_files` to a literal-safe basename matcher, and bound output-folder checks to the path below the deepest known root, keeping each rule's own folder list. Pin package-content scope per rule without adding an ownership gate.
**Effort:** 3
**Reviewer roster:** general
**Session IDs:** reviewer-grok (grok), print-mode review oracle, 2026-12-15. Implementer sessions are on `task.md`.

## Budget (by-diff)

- Lines changed: 1185
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Apply the `tw-review-standards` **Evidence policy** and **Review rubric**
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
