# Review framework

## Budget (by-diff)

- Lines changed: 113
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

- **Date:** 2026-12-03
- **Host task:** `kanban/in-progress/049-bump-version-to-1-0-0-beta-18/`
- **Diff scope:** branch `task/049-bump-version-to-1-0-0-beta-18` vs `master`
- **Plan / brief:** bump `<Version>` to `1.0.0-beta.18`, and name the release notes entry after it
- **Effort:** 1 (general only)
- **Reviewer roster:** general
- **Session IDs:** review oracle (claude, claude-opus-5-5), session id not exposed

## Ground rules

- Reviewers are read-only on product code. They write only under `review/round-N/`.
- Severity: bug | suggestion | nit. Status starts as open.
- Zero issues is a valid outcome.
- Do not re-run a full build, a full test run, an audit, or the hooks. Use the recorded `## Results`.
- Prior rounds are immutable.
