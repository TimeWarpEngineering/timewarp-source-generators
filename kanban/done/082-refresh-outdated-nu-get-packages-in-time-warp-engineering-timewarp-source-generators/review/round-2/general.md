# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 8b45ebb38849fc250d4744c4d02691eea8fa0d99..033ae99aa32f12f8eec95edcc1934e37e36f14f4
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: Directory.Packages.props:22

Violation, now fixed. The TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins used $(NuruVersion), which ganda's pin tooling skips, so later scans and waves would not report or bump them. Commit 33a083b restores literal 4.0.0-beta.33 on both pins, deletes the property, and has the test project read the version from the central PackageVersion item. Checked with two targeted read-only commands: `ganda nuget outdated --package 'TimeWarp.Nuru*'` reports both pins up to date and skips neither, and `dotnet msbuild -getItem:PackageDownload -getItem:Compile` on the test project resolves the download to [4.0.0-beta.33] and ci-mode.cs to the same version. The recorded build has no TWM008.

### M2 — Severity: nit — Status: fixed

- Location: tools/dev-cli/endpoints/test-command.cs:91

Opportunity, now fixed. The recorded validation did not run the migrated WithTarget(RunTarget.Project(...)) call, which only `test` without --coverage uses. work.md now records a smoke run of the unchanged handler, from a temporary runfile limited to the dev CLI test console. It took the non-coverage branch and passed all 33 checks. The run covers one console, not the full `./bin/dev test` that round 1 asked for, but it exercises the changed call.

## Reviewer notes

Reviewed the fix delta 8b45ebb..033ae99: Directory.Packages.props, the dev CLI test project file, and the updated Results and How to validate record. Also re-read test-command.cs for M2. The literal pins are visible to ganda again. The test project has one version source, the central PackageVersion item, so a later pin bump carries through to the package download and the linked ci-mode.cs without a second edit. Evaluation confirmed both resolve to beta.33. The recorded smoke run covers the migrated non-coverage call. The restatement still matches the task. No new findings; both earlier findings are fixed.
