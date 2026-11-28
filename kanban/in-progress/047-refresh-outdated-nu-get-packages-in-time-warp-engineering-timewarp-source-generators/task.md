# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Build.Tasks 2.0.1-beta.1 -> 2.0.1-beta.2 (dev-only: PrivateAssets=all on Directory.Build.props)
  TimeWarp.Nuru 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.2 -> 2.0.0-beta.3 (dev-only: tools/dev-cli/Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
Edit Directory.Packages.props in this repo only.

## Goal (implementer restatement)

Move the six outdated TimeWarp central pins in this repo's `Directory.Packages.props` to the versions the wave listed. All six are development dependencies: `TimeWarp.Build.Tasks` is `PrivateAssets=all` on the root `Directory.Build.props`, and the Nuru, Amuru, and Terminal pins are consumed by `tools/dev-cli`. Leave `<Version>` in `source/Directory.Build.props` at `1.0.0-beta.17` so the wave can merge without publishing a release. Do not edit package files in any other repository.

Acceptance criteria:
- `TimeWarp.Build.Tasks` is `2.0.1-beta.2`.
- `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` are `4.0.0-beta.18`.
- `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` are `3.0.0-beta.11`.
- `TimeWarp.Terminal` is `2.0.0-beta.3`.
- `<Version>` in `source/Directory.Build.props` stays `1.0.0-beta.17`.
- The bump is only in this repo's `Directory.Packages.props`.
- `./bin/dev build` and `ganda repo audit` pass.

## Session

- Minted by ganda task wave run 20261128T223459Z-6b848e
- 2026-11-29 implementer: bumped the six dev-only TimeWarp pins in `Directory.Packages.props`. `<Version>` stays `1.0.0-beta.17`.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T22:55:36Z

## Results

Bumped six dev-only TimeWarp pins in `Directory.Packages.props`:
- `TimeWarp.Build.Tasks` 2.0.1-beta.1 → 2.0.1-beta.2 (`PrivateAssets=all` on the root `Directory.Build.props`)
- `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` 4.0.0-beta.17 → 4.0.0-beta.18 (`tools/dev-cli`)
- `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` 3.0.0-beta.10 → 3.0.0-beta.11 (`tools/dev-cli`)
- `TimeWarp.Terminal` 2.0.0-beta.2 → 2.0.0-beta.3 (`tools/dev-cli`)

`<Version>` in `source/Directory.Build.props` is still `1.0.0-beta.17`. The packed nupkg is `TimeWarp.SourceGenerators.1.0.0-beta.17.nupkg`. Rebuilt `./bin/dev` once so the published CLI compiles against the new Nuru, Amuru, and Terminal pins.

Gates:
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — pass (dev CLI published to `./bin`)
- `./bin/dev build` — pass (0 warnings, 0 errors)
- Tests: no test file covers these pins. The change does not edit a type or a test file. The solution's test projects are not standalone runfiles (no `#if !JARIBU_MULTI`); CI runs them. `./bin/dev build` compiled both test projects.
- `ganda repo audit` — pass; 41 passed, 0 failed, 1 warning `vscode-window-icon` (pre-existing, left as is)

### How to validate

Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install && ./bin/dev build`
Expect: self-install publishes the dev CLI against Nuru 4.0.0-beta.18, Amuru 3.0.0-beta.11, and Terminal 2.0.0-beta.3, and the build reports 0 errors while packing TimeWarp.SourceGenerators 1.0.0-beta.17.
