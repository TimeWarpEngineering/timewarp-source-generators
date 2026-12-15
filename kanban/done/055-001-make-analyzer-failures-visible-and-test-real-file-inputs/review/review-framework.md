# Review framework — task 055-001

**Date:** 2026-12-15
**Host task:** kanban/in-progress/055-001-make-analyzer-failures-visible-and-test-real-file-inputs/
**Diff scope:** branch `task/055-001-make-analyzer-failures-visible-and-test-real-file` vs `master` (three-dot). Product edits are the analyzer test driver, three new case files, both console `program.cs` files, and the audit version bump in `source/Directory.Build.props`.
**Plan / brief:** Make a clean diagnostic assertion mean the analyzer or generator finished. One AD0001 check before either id filter, distinct case-insensitive global and per-tree options, TW0001 assertions on real paths, and a console runner that prints the full exception and still exits nonzero.
**Effort:** 2
**Reviewer roster:** general
**Session IDs:** review oracle grok session `01a2792b-07bd-71b2-9cdc-2cec61c02982`

## Budget (by-diff)

- Lines changed: 755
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
