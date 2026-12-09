# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/053-update-time-warp-pins-and-bump-to-1-0-0-beta-22` (HEAD `f5b2453`) vs merge-base `abfadd8`. Product files: `Directory.Packages.props`, `source/Directory.Build.props`, `documentation/releases.md`.

## Summary

The product diff updates the four named pins, sets `<Version>` to `1.0.0-beta.22`, and adds a `## 1.0.0-beta.22` dependency-refresh section in the shape of `1.0.0-beta.16`. `TimeWarp.Build.Tasks` stays `PrivateAssets="all"`, and the cached `2.0.1-beta.3` nuspec has no package dependencies. The recorded build, check-version, and `ganda nuget outdated` results cover those parts. Requirement 6 also requires `./bin/dev test` and `ganda repo audit`. Neither result is recorded, and both checklist boxes are open. The goal restatement narrows that requirement; the mismatch is in `## Learnings`.

## Record reviewed

Gates were not re-run. `## Results` and `### How to validate` record:

| Gate | Recorded result |
|------|-----------------|
| Dev CLI self-install | `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded on Nuru 4.0.0-beta.21 and Terminal 2.0.0-beta.7 |
| `./bin/dev build` | Build succeeded, 0 Warning(s), 0 Error(s); packed `TimeWarp.SourceGenerators.1.0.0-beta.22.nupkg` |
| `./bin/dev check-version` | Exit 0, source is 1 prerelease increment ahead of v1.0.0-beta.21 |
| `ganda nuget outdated` | "All packages are up to date!" |
| `./bin/dev test` | Not run. The record defers the suite to CI. Checklist box is open |
| `ganda repo audit` | No result. Checklist box is open |

The Build.Tasks dependency claim was re-read from the NuGet cache file `~/.nuget/packages/timewarp.build.tasks/2.0.1-beta.3/timewarp.build.tasks.nuspec`. That file has `<developmentDependency>true</developmentDependency>` and no `<dependencies>` element. No command was run for this check.

## Checks against the task

- **Four pins:** `Directory.Packages.props` sets `TimeWarp.Build.Tasks` to `2.0.1-beta.3`, `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` to `4.0.0-beta.21`, and `TimeWarp.Terminal` to `2.0.0-beta.7`. `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` stay at `3.0.0-beta.12`. No other `PackageVersion` line changed.
- **Package references:** `Directory.Build.props` still references `TimeWarp.Build.Tasks` with `PrivateAssets="all"` and no inline version. `tools/dev-cli/Directory.Build.props` still references Nuru, Nuru.DevCli, Amuru, Amuru.Tools, and Terminal with no inline versions. The C# 13 spike still references `TimeWarp.Terminal` the same way. `nuget.config` still has only nuget.org.
- **Build.Tasks dependency:** the `2.0.1-beta.3` nuspec has no dependency on `TimeWarp.SourceGenerators`. Requirement 3 is met. Nothing was written into Notes, which matches a clean confirmation.
- **Version:** `source/Directory.Build.props` `<Version>` is `1.0.0-beta.22`. `tools/dev-cli/source/Directory.Build.props` stays `1.0.0-beta.1`. The recorded check-version result says the published package is `1.0.0-beta.21`, so the bump is one prerelease past that published version.
- **Release notes:** `documentation/releases.md` opens with `## 1.0.0-beta.22`, then "Dependency refresh (task 053). No analyzer or rule changes.", then the dev-CLI pins and a repository-build bullet that says `TimeWarp.Build.Tasks` is build-time only and not shipped. That matches the `1.0.0-beta.16` shape.
- **Publish:** the diff has no release commit and no publish step. Requirement 7 holds on the diff.
- **Call sites:** the product diff does not change C# files, suppressions, or `PackageReference` lines.
- **Branch vs master:** this branch is one commit behind `master` (`96ec460`, a kanban land of this task with no content change). That commit does not change the product diff.
- **Restatement:** the pin list, the dependency check, the version, and the release-notes section match the task. The done line does not. See `## Learnings` on `task.md`.

## Issues

### Issue 1 — Severity: bug
- File: kanban/in-progress/053-update-time-warp-pins-and-bump-to-1-0-0-beta-22/task.md:27
- Description: Requirement 6 requires `./bin/dev test` to pass and `ganda repo audit` to pass. `## Results` states that no tests were run and defers `./bin/dev test` to CI. `ganda repo audit` has no recorded result. Both checklist boxes (task.md:41 and task.md:42) are open. `### How to validate` lists the test as a future CI expectation ("Expect all suites pass") and does not list an audit command or outcome. The recorded build, check-version, and outdated results do not cover these two gates. No gate was re-run to fill the gap.
- Suggestion: Run `./bin/dev test` and `ganda repo audit` in this worktree. Record each command's pass or fail outcome, with counts, under `## Results` and `### How to validate`, and check the two boxes when they pass. If a renamed or removed API breaks either gate, fix the call site. Leave suppressions out.
- Status: open
