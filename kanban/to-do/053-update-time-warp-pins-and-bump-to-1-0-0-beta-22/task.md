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

## Checklist

- [ ] Four pins match the table and restore from nuget.org
- [ ] Build.Tasks 2.0.1-beta.3 does not depend on TimeWarp.SourceGenerators
- [ ] `<Version>` is 1.0.0-beta.22 (or one prerelease past a newer published version)
- [ ] Release notes describe the dependency refresh
- [ ] `./bin/dev build` is 0 warnings, 0 errors
- [ ] `./bin/dev test` passes
- [ ] `ganda repo audit` passes
- [ ] `./bin/dev check-version` exits 0
- [ ] `ganda nuget outdated` no longer lists these four

## Session

- Created: 01a258ab-dae7-7ac2-bdae-accbe70bbaf8 (2026-12-09)

## Notes

Requested by Steven 2026-12-09 from `ganda nuget outdated` (4 outdated, all patch). Previous pin bumps: task 038 (`TimeWarp.Build.Tasks` 1.0.0 to 1.0.2), task 039 (1.0.2 to 2.0.0, and the version bump to `1.0.0-beta.15` because `beta.14` was already published), task 042 (the `1.0.0-beta.16` dependency refresh).
