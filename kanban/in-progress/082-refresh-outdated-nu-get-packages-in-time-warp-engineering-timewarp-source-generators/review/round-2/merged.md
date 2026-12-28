# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 8b45ebb38849fc250d4744c4d02691eea8fa0d99..033ae99aa32f12f8eec95edcc1934e37e36f14f4
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: Directory.Packages.props:22

Violation, now fixed. The TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins used $(NuruVersion), which ganda's pin tooling skips, so later scans and waves would not report or bump them. Commit 33a083b restores literal 4.0.0-beta.33 on both pins, deletes the property, and has the test project read the version from the central PackageVersion item. Checked with two targeted read-only commands: `ganda nuget outdated --package 'TimeWarp.Nuru*'` reports both pins up to date and skips neither, and `dotnet msbuild -getItem:PackageDownload -getItem:Compile` on the test project resolves the download to [4.0.0-beta.33] and ci-mode.cs to the same version. The recorded build has no TWM008.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: tools/dev-cli/endpoints/test-command.cs:91

Opportunity, now fixed. The recorded validation did not run the migrated WithTarget(RunTarget.Project(...)) call, which only `test` without --coverage uses. work.md now records a smoke run of the unchanged handler, from a temporary runfile limited to the dev CLI test console. It took the non-coverage branch and passed all 33 checks. The run covers one console, not the full `./bin/dev test` that round 1 asked for, but it exercises the changed call.

## Reviewer summary

I reviewed the round 1 fix delta (8b45ebb..033ae99, product commit 33a083b). Both earlier findings are fixed and I found nothing new, so the disposition is clean.

- M1: both Nuru pins are literal 4.0.0-beta.33 again and the NuruVersion property is gone. The dev CLI test project now takes the DevCli version from the central PackageVersion item. I ran two targeted read-only commands to check this fix. `ganda nuget outdated --package 'TimeWarp.Nuru*'` now checks both pins and skips neither. An MSBuild evaluation of the test project (`dotnet msbuild -getItem`) shows the download at [4.0.0-beta.33] and ci-mode.cs linked from that version.
- M2: work.md now records a smoke run of `test` without coverage through the migrated RunTarget.Project call. It covered only the dev CLI test console, and all 33 checks passed. The full three-console `./bin/dev test` was not run locally; CI covers the full suite.

I did not run the build, tests, audit or hooks. The recorded fix-pass results show a build with zero warnings and errors, no TWM008, and an audit with zero failures and two warnings. The restatement matches the task, so there is no misread to record. I added the round 2 result and disposition to work.md and left it unstaged for the host. The branch is 6 commits behind master by the local refs, and I did not review those commits.
