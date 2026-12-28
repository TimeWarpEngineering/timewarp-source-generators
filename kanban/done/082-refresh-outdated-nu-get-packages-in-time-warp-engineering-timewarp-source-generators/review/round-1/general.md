# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b5b63220f82a557e78eac87afd62b313dc581a5e..8b45ebb38849fc250d4744c4d02691eea8fa0d99
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: Directory.Packages.props:23

Violation. The TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins (lines 23-24) are now $(NuruVersion), which ganda's pin tooling skips. Trigger (produced): any later outdated scan, audit or wave on this repo. PackageVersionGuard.IsComparable in timewarp-ganda rejects any version containing '$', and the outdated scanner and the package-pin-currency check and its --fix all use it. Confirmed with one targeted read-only command, run to check this suspected bug: `ganda nuget outdated --package 'TimeWarp.Nuru*'` printed 'skipped: not a literal version' for both packages, then 'All packages are up to date!'. Impact: the two Nuru pins this task refreshes will no longer be reported or bumped, and the audit passes without judging them. DevOnlyPinCommit also treats a commit that changes a property as shipping, so a hand bump of NuruVersion would count as a release change. Fix: put the literal Version="4.0.0-beta.33" back on both PackageVersion lines and delete the NuruVersion property. Keep the test console free of the Mediator generator without a property-valued pin or a second hand-kept version. For example, read the DevCli version from the evaluated PackageVersion item for the PackageDownload and the ci-mode.cs path, or go back to the PackageReference with GeneratePathProperty and exclude the transitive generator's analyzer assets. Then check that `ganda nuget outdated --package 'TimeWarp.Nuru*'` no longer prints 'skipped', and that the solution builds without TWM008. Recurrence: ganda's package-pin-currency check could fail, not skip, a property-valued TimeWarp.* pin (proposed).

### M2 — Severity: nit — Status: open

- Location: tools/dev-cli/endpoints/test-command.cs:91

Opportunity. The recorded validation does not run the migrated call. WithTarget(RunTarget.Project(...)) is used only by `dev test` without --coverage. The record runs the test console directly with `dotnet run --project`, and the CI workflow sets Coverage = true, which takes the other branch. Trigger (produced): a developer runs `./bin/dev test`. Impact: this path is only known to compile. Reading the timewarp-amuru source shows RunTarget.Project emits `--project <path>`, so I expect it to work. Fix: in the fix pass, run `./bin/dev test` once and record the result under `### How to validate`. Recurrence: that recorded smoke step whenever the non-coverage branch changes.

## Reviewer notes

Reviewed the product diff (Directory.Packages.props, source/Directory.Build.props, the dev-cli test csproj and test-command.cs), the task, the restatement and the recorded results. I also read the timewarp-ganda code that consumes these pins and the timewarp-amuru source for RunTarget.

These parts hold up:
- The Amuru, Amuru.Tools, Terminal, Nuru and Nuru.DevCli versions match the task, and no Jaribu pins exist in the repo.
- The 1.0.0-beta.25 version bump is the audit change the task allows, and v1.0.0-beta.24 is already tagged.
- RunTarget.Project emits --project, so the migrated call keeps its meaning.
- ci-mode.cs is identical in DevCli beta.31 and beta.33, so the linked test source did not change.
- PackageDownload with NuGetPackageRoot already has a precedent in source/Directory.Build.props.
- origin/master is ahead only by kanban files, so there is no product conflict.

The problem is the shared $(NuruVersion) property. It takes both Nuru pins out of ganda's currency checks and updates (M1). The recorded validation also misses the non-coverage `dev test` path (M2). Conclusion: a fix pass is needed.
