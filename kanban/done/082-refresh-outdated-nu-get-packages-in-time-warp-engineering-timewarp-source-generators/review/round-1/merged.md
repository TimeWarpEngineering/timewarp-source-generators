# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b5b63220f82a557e78eac87afd62b313dc581a5e..8b45ebb38849fc250d4744c4d02691eea8fa0d99
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: Directory.Packages.props:23

Violation. The TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins (lines 23-24) are now $(NuruVersion), which ganda's pin tooling skips. Trigger (produced): any later outdated scan, audit or wave on this repo. PackageVersionGuard.IsComparable in timewarp-ganda rejects any version containing '$', and the outdated scanner and the package-pin-currency check and its --fix all use it. Confirmed with one targeted read-only command, run to check this suspected bug: `ganda nuget outdated --package 'TimeWarp.Nuru*'` printed 'skipped: not a literal version' for both packages, then 'All packages are up to date!'. Impact: the two Nuru pins this task refreshes will no longer be reported or bumped, and the audit passes without judging them. DevOnlyPinCommit also treats a commit that changes a property as shipping, so a hand bump of NuruVersion would count as a release change. Fix: put the literal Version="4.0.0-beta.33" back on both PackageVersion lines and delete the NuruVersion property. Keep the test console free of the Mediator generator without a property-valued pin or a second hand-kept version. For example, read the DevCli version from the evaluated PackageVersion item for the PackageDownload and the ci-mode.cs path, or go back to the PackageReference with GeneratePathProperty and exclude the transitive generator's analyzer assets. Then check that `ganda nuget outdated --package 'TimeWarp.Nuru*'` no longer prints 'skipped', and that the solution builds without TWM008. Recurrence: ganda's package-pin-currency check could fail, not skip, a property-valued TimeWarp.* pin (proposed).

### M2 — Severity: nit — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/test-command.cs:91

Opportunity. The recorded validation does not run the migrated call. WithTarget(RunTarget.Project(...)) is used only by `dev test` without --coverage. The record runs the test console directly with `dotnet run --project`, and the CI workflow sets Coverage = true, which takes the other branch. Trigger (produced): a developer runs `./bin/dev test`. Impact: this path is only known to compile. Reading the timewarp-amuru source shows RunTarget.Project emits `--project <path>`, so I expect it to work. Fix: in the fix pass, run `./bin/dev test` once and record the result under `### How to validate`. Recurrence: that recorded smoke step whenever the non-coverage branch changes.

## Reviewer summary

I reviewed 8b45ebb against the task and its restatement. The version bumps match the task, no Jaribu pins exist here, and the source version went to 1.0.0-beta.25, which the task allows. The restatement matches the task, so there is no misread to record.

Two findings are open:
- M1 (bug): the TWM008 fix in the test console moved both Nuru pins to $(NuruVersion). Ganda only compares literal versions, so it no longer checks or bumps TimeWarp.Nuru and TimeWarp.Nuru.DevCli in this repo. I confirmed this with one targeted read-only command, `ganda nuget outdated --package 'TimeWarp.Nuru*'`. It printed "skipped: not a literal version" for both packages, then "All packages are up to date!".
- M2 (nit): the recorded validation never runs the one CLI line this task changed, and CI uses a different branch of that command.

I did not run the build, tests, audit or hooks. The recorded results show a clean build, 33 passing test-console checks, and an audit with 0 failures and 2 warnings. I added a round 1 review note to work.md. There is no disposition yet because findings are open.

## Reviewer detail

fix pass needed for open findings M1, M2
