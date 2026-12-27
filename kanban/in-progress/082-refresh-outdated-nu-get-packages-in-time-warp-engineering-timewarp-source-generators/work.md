## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators.
- Filter: TimeWarp.*
- Outdated:
- TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
- Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.

## Session

- Confirmed the dev CLI references all three packages through central package management.
- The configured NuGet feed lists TimeWarp.Nuru.DevCli 4.0.0-beta.31 as latest with prereleases included. Its build-command.cs:19 supplies a string to WithVerbosity, which now requires TimeWarp.Amuru.Verbosity (CS1503). The local tools/dev-cli/endpoints/test-command.cs:91 calls the removed DotNetRunBuilder.WithProject (CS1061).
- The released-version audit fix changed source/Directory.Build.props to 1.0.0-beta.25. Restored 1.0.0-beta.24 as explicitly required by this dev-only task. The audit rule needs to recognize this dev-only change or the task scope must change.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-27T20:18:22Z

## Results

Updated TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.19 and TimeWarp.Terminal to 2.0.0-beta.11 in Directory.Packages.props. The installed CLI builds the solution, but rebuilding the CLI fails. Completing this refresh requires compatible Amuru APIs or a compatible Nuru.DevCli release and permission to migrate the local test command.

### How to validate

- Smoke — `./bin/dev build` passed with zero warnings and errors. No production or test files changed, so no targeted test files applied.
- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- --capabilities` failed with CS1503 and CS1061.
- `ganda repo audit --fix` failed verify-build during CLI self-install with the same two errors. 45 checks passed and two warnings remained.
- `ganda repo fix CS1503 --dry-run` found no code fix and proposed zero changes.
- `ganda repo fix CS1061 --dry-run` found no code fix and proposed zero changes.
- Expect — the CLI compiles and lists capabilities, the solution builds and audit passes with the source version still at 1.0.0-beta.24.

## Blocked

2026-12-27: Provide compatible Amuru and Nuru.DevCli APIs or authorize the required CLI migration, and resolve the released-version audit requirement for this dev-only refresh.
