# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators.
Filter: (all)
Outdated:
  Microsoft.CodeAnalysis.Analyzers 5.12.0 -> 5.13.0 (dev-only: PrivateAssets=all on Directory.Build.props)
  Microsoft.CodeAnalysis.CSharp 5.12.0 -> 5.13.0 (library: Directory.Build.props has no PrivateAssets=all)
  Microsoft.CodeAnalysis.CSharp.Workspaces 5.12.0 -> 5.13.0 (dev-only: PrivateAssets=all on source/timewarp-source-generators-code-fixes/timewarp-source-generators-code-fixes.csproj)
  TimeWarp.Nuru 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.9 -> 2.0.0-beta.10 (dev-only: tools/dev-cli/Directory.Build.props)
Bump the dev-only pins in this same task, so one release carries them.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

Version: set <Version> in source/Directory.Build.props from 1.0.0-beta.24 to 1.0.0-beta.25 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- Minted by ganda task wave run 20261222T090300Z-9eb0b2
- Wave plan: release 1.0.0-beta.25

## Resume note

2026-12-22

```text
Resume with latest master including task 061 / PR #77 and the SDK-aware Roslyn ceiling. The ceiling filters candidate upgrades; it does not downgrade already-pinned 5.13 packages. Restore the incompatible Microsoft.CodeAnalysis pins to 5.12.0 for selected SDK 11.0.101 (Roslyn 5.12), preserve other valid updates, and rerun ceiling-aware Ganda audit, nuget outdated, and wave dry-run to replace stale task assumptions. If only dev-only pins remain, do not force a beta.25 release or release-only version bump. Honor audit --fix and validate build/tests with CS9057 resolved. No release or broader wave resume.
```
