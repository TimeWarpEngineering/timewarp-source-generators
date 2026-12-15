# Review framework — task 055-006

**Date:** 2026-12-15
**Host task:** kanban/in-progress/055-006-deduplicate-build-metadata-and-keep-roslyn-private-in-the-analyzer-package/
**Diff scope:** branch `task/055-006-deduplicate-build-metadata-and-keep-roslyn-private` vs `master` (merge-base `3e9b19b`). Product diff 175 lines (88 insertions, 87 deletions) across `Directory.Build.props`, `convert-timestamp.ps1` (deleted), `documentation/releases.md`, `msbuild/repository.props`, `source/Directory.Build.props`, `source/timewarp-source-generators/timewarp-source-generators.csproj`, `tools/dev-cli/endpoints/build-command.cs`, and `tools/dev-cli/source/Directory.Build.props` (deleted).
**Plan / brief:** One `CommitDate` producer (`TimeWarp.Build.Tasks`), one normalized `RepositoryRoot`, and an analyzer-only package whose nupkg the build checks. Parent review recommendations T11, T15, T16.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle grok, general, 2026-12-15 (headless session, no vendor session id). Round 2: same roster, 2026-12-15 (headless session, no vendor session id).

## Budget (by-diff)

- Lines changed: 96
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Apply the `tw-review-standards` **Evidence policy** and **Review rubric**
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`

## Round 2 scope

Delta since round 1 (`7e3be1e`..`HEAD`): `task.md` only. Fix pass 2 records `./bin/dev test` for M1. No product files changed. The budget line above is the host by-diff sizing for this node (96). The git delta measured here is the Results and Session edit, not a second product diff.
