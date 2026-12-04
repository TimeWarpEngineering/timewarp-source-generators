# Review framework

## Budget (by-diff)

- Lines changed: 375
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-12-04
**Host task:** kanban/in-progress/052-twa0023-skips-implicit-interface-implementations-and-event-callback/
**Diff scope:** branch `task/052-twa0023-skips-implicit-interface-implementations` (HEAD a52de1f) vs merge base c51504c on master; 10 files, +289 / −86
**Plan / brief:** TWA0023 skips implicit interface implementations (a public property, and the parameters of a public method) and `Microsoft.AspNetCore.Components.EventCallback` / `EventCallback<T>`; neighbour cases still report; docs, release row, version 1.0.0-beta.21
**Effort:** 2 (by-diff budget), roster axes: general
**Reviewer roster:** general
**Session IDs:** review oracle grok (grok-4.7), session 56483e0d-9981-436e-83b8-d64562e68fa0, headless print mode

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
