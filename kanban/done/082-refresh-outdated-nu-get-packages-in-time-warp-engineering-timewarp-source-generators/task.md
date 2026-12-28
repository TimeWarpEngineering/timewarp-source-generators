# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.20 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.20 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.31 -> 4.0.0-beta.33 (built for the new Amuru)
  TimeWarp.Jaribu packages, when pinned here: -> 1.0.0-beta.29
Every outdated pin is dev-only. Bump them. The wave merges this task and does not release this repo. Change <Version> in source/Directory.Build.props only as the released-version check of `ganda repo audit --fix` writes it.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo, plus the calls in this repo's own dev CLI that the new Amuru breaks (for example `WithFile` on `DotNetRunBuilder` is gone).
The Nuru pins, the version and the dev CLI edits were allowed on 2026-12-28, after Nuru 4.0.0-beta.33 was released.

## Session

- Minted by ganda task wave run 20261227T201055Z-924303
- Wave plan: dev-only, no release
