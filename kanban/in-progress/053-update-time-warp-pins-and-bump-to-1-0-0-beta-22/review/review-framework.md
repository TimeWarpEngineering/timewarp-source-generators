# Review framework

## Budget (by-diff)

- Lines changed: 129
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-12-09
**Host task:** kanban/in-progress/053-update-time-warp-pins-and-bump-to-1-0-0-beta-22/
**Diff scope (round 1):** branch `task/053-update-time-warp-pins-and-bump-to-1-0-0-beta-22` (HEAD `f5b2453`) vs merge-base `abfadd8`. Product files: `Directory.Packages.props`, `source/Directory.Build.props`, `documentation/releases.md`. Kitchen: `task.md`. 4 files, +46 / −12.
**Diff scope (round 2):** delta since round 1, `f5b2453`..`2eefb7d`. Kitchen only: `task.md` (test-gate record, checklist, session, learnings). No product file changed. Host by-diff budget for this node is 129 lines (the branch kitchen plus the product diff).
**Plan / brief:** Four dev-only TimeWarp pins, confirm `TimeWarp.Build.Tasks` 2.0.1-beta.3 has no dependency on `TimeWarp.SourceGenerators`, bump the package to `1.0.0-beta.22`, and add a dependency-refresh release-notes section. Do not publish. Round 2 re-checks open M1 on that record.
**Effort:** 1 (by-diff budget), roster axes: general
**Reviewer roster:** general
**Session IDs:** round 1 review oracle grok (grok-4.7), session `01a258bc-73d6-7623-9aef-1ad1530081e2`, headless print mode, max-turns 80. Implementer session `63f91b72-21bd-484a-bcf5-080065115393`. Fix pass session `19a6974b-8dcb-4474-aed9-43c9324ee78f`. Round 2 review oracle grok-4.7, headless print mode, walk `20261209t030353994z`, max-turns 80.

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
