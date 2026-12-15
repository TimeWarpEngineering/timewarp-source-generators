# Review framework — task 055-002

**Date:** 2026-12-15
**Host task:** kanban/in-progress/055-002-correct-twa0023-parameter-coverage-before-automated-renames/
**Diff scope (round 1):** branch `task/055-002-correct-twa0023-parameter-coverage-before` vs `master`. Product files: `source/timewarp-source-generators/type-stem-identifier-analyzer.cs`, `source/timewarp-source-generators/type-stem-skip-set.cs`, `source/timewarp-source-generators/AnalyzerReleases.Unshipped.md`, `documentation/developer/reference/analyzers/type-stem-identifier-analyzer.md`, and the TWA0023 analyzer tests (`type-stem-identifier-parameter-analyzer-tests.cs`, `type-stem-identifier-declaration-analyzer-tests.cs`, `type-stem-identifier-test-fixture.cs`, `program.cs`).
**Plan / brief:** TWA0023 reports each owned declaration once. Explicit extension receivers are skipped. Lambda, anonymous-method, and local-function parameters are checked. Partial pairs report once. The opt-out is the exact simple name `TypeStemIdentifierAttribute` with a nonblank reason. Design, the reference page, and the unshipped note match the tested behavior.
**Effort (round 1):** 3 (general only)
**Reviewer roster:** general
**Session IDs:** round 1 review oracle, grok (no vendor session id was exposed on that write). Implementer sessions are on `task.md`. Round 2 session is below.

## Budget (by-diff)

- Lines changed: 220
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

## Round 2

**Date:** 2026-12-15
**Diff scope:** the fix since round 1, commit `ddb3b25` (kitchen land `545089b` touches `task.md` only). Product files: `source/timewarp-source-generators/type-stem-identifier-analyzer.cs`, `source/timewarp-source-generators/AnalyzerReleases.Unshipped.md`, `documentation/developer/reference/analyzers/type-stem-identifier-analyzer.md`, `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-parameter-analyzer-tests.cs`.
**Plan / brief:** Re-verify M1 and M2. Partial constructors report on the defining parameter, including when the implementation is generated. The CS8826 sentence is gone.
**Effort:** 2 (general only), from the Budget block above
**Reviewer roster:** general
**Session IDs:** review-2 oracle, grok, this session (no vendor session id was exposed)

## Round 3

**Date:** 2026-12-15
**Diff scope:** the delta since round 2, after `57aa738`. First-parent: `eeeecd3` (park note), `c89d479` (resume note), `ffe3008` (merge origin/master at `99fe2c1`), `a02fb0b` (kanban land). Product files touched by the merge that this task owns: `source/timewarp-source-generators/AnalyzerReleases.Unshipped.md` and `tests/timewarp-source-generators-analyzer-tests/program.cs`. The analyzer, skip set, reference page, and TWA0023 fixtures are unchanged.
**Plan / brief:** Re-verify M1 and M2 on that delta. The merge must keep this task’s TWA0023 unshipped note and both TWA0023 test registrations, and take the sibling release-note and registration lines from master.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review-3 oracle, grok, this session (no vendor session id was exposed). Turn cap 80.
