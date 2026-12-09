# Update TimeWarp pins and bump to 1.0.0-beta.22

## Description

`ganda nuget outdated` on 2026-12-09 reports four patch prereleases, all dev-only:

| Package | Pinned | Take |
|---------|--------|------|
| TimeWarp.Build.Tasks | 2.0.1-beta.2 | 2.0.1-beta.3 |
| TimeWarp.Nuru | 4.0.0-beta.19 | 4.0.0-beta.21 |
| TimeWarp.Nuru.DevCli | 4.0.0-beta.19 | 4.0.0-beta.21 |
| TimeWarp.Terminal | 2.0.0-beta.5 | 2.0.0-beta.7 |

Versions live in `Directory.Packages.props`. `TimeWarp.Build.Tasks` is referenced from `Directory.Build.props` with `PrivateAssets="all"` (build-time only, not shipped). `TimeWarp.Nuru`, `TimeWarp.Nuru.DevCli`, and `TimeWarp.Terminal` are referenced from `tools/dev-cli/Directory.Build.props`. The C# 13 spike also references `TimeWarp.Terminal` and picks up the central pin.

`TimeWarp.SourceGenerators` `1.0.0-beta.21` is already on nuget.org (flat container index, 2026-12-09). `<Version>` in `source/Directory.Build.props` is `1.0.0-beta.21`, so this change needs `1.0.0-beta.22` and a release-notes row. Do not publish the package.

`TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` stay at `3.0.0-beta.12`. They were not outdated.

## Requirements

1. Set the four `PackageVersion` entries in `Directory.Packages.props` to the versions in the table. Leave the `PackageReference` lines as they are unless a new package requires a change. Do not add a NuGet feed. Restore from nuget.org.
2. If restore, `./bin/dev build`, or `./bin/dev test` breaks on a renamed or removed API, fix the call site. Do not suppress a diagnostic to get green.
3. Confirm `TimeWarp.Build.Tasks` `2.0.1-beta.3` still has no package dependency on `TimeWarp.SourceGenerators`. If it does, stop and write that in Notes. Task 039 confirmed `2.0.0` had none.
4. Bump `<Version>` in `source/Directory.Build.props` to `1.0.0-beta.22`. Do not bump `tools/dev-cli/source/Directory.Build.props` (`1.0.0-beta.1` is the dev CLI, not this package). If `./bin/dev check-version` shows a published version newer than `1.0.0-beta.21`, set `<Version>` one prerelease past that published version instead.
5. Add a `## 1.0.0-beta.22` section at the top of `documentation/releases.md`, in the shape of the `1.0.0-beta.16` dependency refresh: no analyzer or rule changes, and say `TimeWarp.Build.Tasks` is build-time only.
6. `./bin/dev build` reports 0 warnings and 0 errors. `./bin/dev test` passes. `ganda repo audit` passes. `./bin/dev check-version` exits 0. `ganda nuget outdated` no longer lists these four packages.
7. Do not run `dev release` or publish to NuGet.

## Goal (implementer restatement)

Refresh four dev-only TimeWarp pins in `Directory.Packages.props` (Build.Tasks 2.0.1-beta.3, Nuru and Nuru.DevCli 4.0.0-beta.21, Terminal 2.0.0-beta.7), confirm Build.Tasks still does not depend on TimeWarp.SourceGenerators, bump the package `<Version>` to 1.0.0-beta.22 (beta.21 is published), and add a dependency-refresh release-notes section. Done when the build is 0 warnings / 0 errors, the relevant tests pass, `check-version` exits 0, and nothing is published.

## Checklist

- [x] Four pins match the table and restore from nuget.org
- [x] Build.Tasks 2.0.1-beta.3 does not depend on TimeWarp.SourceGenerators
- [x] `<Version>` is 1.0.0-beta.22 (or one prerelease past a newer published version)
- [x] Release notes describe the dependency refresh
- [x] `./bin/dev build` is 0 warnings, 0 errors
- [x] `./bin/dev test` passes
- [ ] `ganda repo audit` passes (host audit step runs and attests it on the pushed head)
- [x] `./bin/dev check-version` exits 0
- [x] `ganda nuget outdated` no longer lists these four

## Session

- Created: 01a258ab-dae7-7ac2-bdae-accbe70bbaf8 (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 63f91b72-21bd-484a-bcf5-080065115393, max-turns 500, Done — 2026-12-09T02:57:54Z
- Reviewer: grok session `01a258bc-73d6-7623-9aef-1ad1530081e2` (2026-12-09). Effort 1, roster general, turn cap 80. Round 1. Open finding M1. Disposition not written.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a258bc-73d6-7623-9aef-1ad1530081e2, max-turns 80, artifacts general.md, merged.md — 2026-12-09T03:02:23Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 19a6974b-8dcb-4474-aed9-43c9324ee78f, max-turns 500, Done — 2026-12-09T03:03:53Z
- Reviewer round 2: grok-4.7, headless print mode, walk `20261209t030353994z` (2026-12-09). Effort 1, roster general, turn cap 80. M1 fixed. Disposition clean.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Requested by Steven 2026-12-09 from `ganda nuget outdated` (4 outdated, all patch). Previous pin bumps: task 038 (`TimeWarp.Build.Tasks` 1.0.0 to 1.0.2), task 039 (1.0.2 to 2.0.0, and the version bump to `1.0.0-beta.15` because `beta.14` was already published), task 042 (the `1.0.0-beta.16` dependency refresh).

## Results

Dependency refresh, no analyzer or rule changes. `Directory.Packages.props` now pins `TimeWarp.Build.Tasks` 2.0.1-beta.3, `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` 4.0.0-beta.21, and `TimeWarp.Terminal` 2.0.0-beta.7, all restored from nuget.org with no call-site changes. The `TimeWarp.Build.Tasks` 2.0.1-beta.3 nuspec has no `<dependencies>` element, so it still does not depend on `TimeWarp.SourceGenerators` (it is build-time only, `PrivateAssets="all"`). The package `<Version>` in `source/Directory.Build.props` moves to `1.0.0-beta.22` (nuget.org's latest is `1.0.0-beta.21`), and `documentation/releases.md` gains a `1.0.0-beta.22` dependency-refresh section. Nothing was published.

### How to validate

Gates run in this pass:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev CLI rebuilt on Nuru 4.0.0-beta.21 / Terminal 2.0.0-beta.7): succeeded
- `./bin/dev build`: Build succeeded, 0 Warning(s), 0 Error(s); packed `TimeWarp.SourceGenerators.1.0.0-beta.22.nupkg`
- `./bin/dev check-version`: exit 0, "Source is 1 prerelease increment ahead of v1.0.0-beta.21"
- `ganda nuget outdated`: "All packages are up to date!"
- `./bin/dev test` (fix pass for review round 1 M1): exit 0. This repo's dev CLI takes no file argument and its suite is two Release console projects, so this is the only way to run the tests that cover the pin change.
  - `tests/timewarp-source-generators-test-console/timewarp-source-generators-test-console.csproj`: built and ran, exit 0
  - `tests/timewarp-source-generators-analyzer-tests/timewarp-source-generators-analyzer-tests.csproj`: Passed 107, Failed 0, Total 107
- `ganda repo audit`: not run in the implementer pass. The walk's host audit step audits and attests the pushed head after this pass and sends any failure back.
- `./bin/dev deps check`: not available in this repo's dev CLI.

Smoke:

1. `./bin/dev build` — Expect 0 warnings, 0 errors, and `artifacts/packages/TimeWarp.SourceGenerators.1.0.0-beta.22.nupkg`.
2. `./bin/dev check-version` — Expect exit 0 with source one prerelease ahead of 1.0.0-beta.21.
3. `ganda nuget outdated` — Expect no entry for the four TimeWarp packages.
4. `./bin/dev test` — Expect test-console exits 0 and analyzer tests report Passed 107, Failed 0.
5. `ganda repo audit` — Expect exit 0 (the host audit step runs it on the pushed head).

### Review

Round 1, effort 1, roster general (grok session `01a258bc-73d6-7623-9aef-1ad1530081e2`, 2026-12-09), raised M1 (bug): requirement 6's `./bin/dev test` and `ganda repo audit` had no recorded pass.

Round 2, effort 1, roster general (grok-4.7, headless, walk `20261209t030353994z`, 2026-12-09), re-reviewed the delta since `f5b2453`. M1 is fixed. Final counts: bug 0 open / 1 fixed / 0 wontfix, suggestion 0, nit 0. Disposition: clean. No wontfix and no escalation.

The test half is the fix-pass log: `./bin/dev test` exit 0, analyzer tests Passed 107, Failed 0, Total 107. `ganda repo audit` is the host audit node's gate. The record names that step and leaves the checklist box open until the host attests. This review did not re-run build, test, or audit.

Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Learnings

Misread: `## Goal (implementer restatement)` says the work is done when the build is 0 warnings and 0 errors, the relevant tests pass, `check-version` exits 0, and nothing is published. Requirement 6 also requires `./bin/dev test` to pass, `ganda repo audit` to pass, and `ganda nuget outdated` to stop listing the four packages. The restatement drops audit and the outdated check from the done line and narrows the test gate to "the relevant tests". The first implement pass then recorded no test run and no audit. The pin list, the Build.Tasks dependency check, the `1.0.0-beta.22` bump, and the dependency-refresh release notes in that restatement match the task. `ganda nuget outdated` was still run and recorded. The fix pass for M1 recorded `./bin/dev test` (exit 0, analyzer tests 107 passed, 0 failed). Audit remains the host audit node's gate, named in the record. The restatement's done line is unchanged.
