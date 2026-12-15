# Review framework — task 055-005

**Date:** 2026-12-15
**Host task:** kanban/in-progress/055-005-parse-context-regions-and-date-widths-from-the-intended-grammar/
**Diff scope:** branch `task/055-005-parse-context-regions-and-date-widths-from-the` vs `master` (three-dot). Product edits are `ContextRegion`, the Purpose and comment-region analyzers, `CommentDating` widths, the TWA0053 code fix's `FullSpan` classification, analyzer tests, `AnalyzerReleases.Unshipped.md`, and the two analyzer reference pages.
**Plan / brief:** Read `#region` names from structured trivia for TWA0004 and TWA0053, keep Workspaces out of the analyzer, pin B2/B3, and require exact 4/2/2 parenthesized date widths without narrowing task-number lengths or `(256)` / `(4096)`.
**Effort:** 2
**Reviewer roster:** general
**Session IDs:** review oracle grok session `01a27a00-ba2d-7212-bf8a-a0389be4e3e3`

## Budget (by-diff)

- Lines changed: 623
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
