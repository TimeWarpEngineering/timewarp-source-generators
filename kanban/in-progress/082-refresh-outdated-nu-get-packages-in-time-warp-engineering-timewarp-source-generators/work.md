## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators.
- Filter: TimeWarp.*
- Outdated:
- TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.20 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.20 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.31 -> 4.0.0-beta.33 (built for the new Amuru)
- TimeWarp.Jaribu packages, when pinned here: -> 1.0.0-beta.29
- Every outdated pin is dev-only. Bump them. The wave merges this task and does not release this repo. Change <Version> in source/Directory.Build.props only as the released-version check of `ganda repo audit --fix` writes it.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo, plus the calls in this repo's own dev CLI that the new Amuru breaks (for example `WithFile` on `DotNetRunBuilder` is gone).
- The Nuru pins, the version and the dev CLI edits were allowed on 2026-12-28, after Nuru 4.0.0-beta.33 was released.

## Session

- Confirmed the dev CLI references all three packages through central package management.
- The configured NuGet feed lists TimeWarp.Nuru.DevCli 4.0.0-beta.31 as latest with prereleases included. Its build-command.cs:19 supplies a string to WithVerbosity, which now requires TimeWarp.Amuru.Verbosity (CS1503). The local tools/dev-cli/endpoints/test-command.cs:91 calls the removed DotNetRunBuilder.WithProject (CS1061).
- The released-version audit fix changed source/Directory.Build.props to 1.0.0-beta.25. Restored 1.0.0-beta.24 as explicitly required by this dev-only task. The audit rule needs to recognize this dev-only change or the task scope must change.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-27T20:18:22Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-28T05:34:24Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session c31fa4ca-78f8-47a0-9e20-ef5fdd6b2eb8, max-turns 80, artifacts verdict.json — 2026-12-28T05:36:28Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-28T05:39:32Z

## Previous attempt

Updated TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.19 and TimeWarp.Terminal to 2.0.0-beta.11 in Directory.Packages.props. The installed CLI builds the solution, but rebuilding the CLI fails. Completing this refresh requires compatible Amuru APIs or a compatible Nuru.DevCli release and permission to migrate the local test command.

### Previous checks

- Smoke — `./bin/dev build` passed with zero warnings and errors. No production or test files changed, so no targeted test files applied.
- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- --capabilities` failed with CS1503 and CS1061.
- `ganda repo audit --fix` failed verify-build during CLI self-install with the same two errors. 45 checks passed and two warnings remained.
- `ganda repo fix CS1503 --dry-run` found no code fix and proposed zero changes.
- `ganda repo fix CS1061 --dry-run` found no code fix and proposed zero changes.
- Expect — the CLI compiles and lists capabilities, the solution builds and audit passes with the source version still at 1.0.0-beta.24.

## Session notes for the revised task

- The revised brief authorizes the local Amuru migration and the released-version audit fix. No Jaribu pins were present.
- The first build exposed TWM008 in the dev CLI test console. Its excluded DevCli reference brought in the Mediator generator without IMediator. The console only needs ci-mode.cs, so the initial fix used PackageDownload with a shared NuruVersion property.
- No test source changed. No test references TestCommand directly. The dev CLI tests are console tests without standalone JARIBU_MULTI guards. CI runs the full suite.

## Round 1 fixes

- M1. Restored literal Nuru pins so Ganda can check and update both. The test project selects the central DevCli item and uses its version for the exact download and linked source.
- M2. The installed CLI has no project filter and the walk reserves the full suite for CI. A temporary runfile used the unchanged test handler with only the dev CLI console in its project list. The harness was removed after the smoke test.

## Results

Updated Amuru and Amuru.Tools to 3.0.0-beta.20, Terminal to 2.0.0-beta.11, and Nuru and Nuru.DevCli to 4.0.0-beta.33. The CLI now uses RunTarget.Project to run project files. Both Nuru pins remain visible to Ganda. The dev CLI test console uses the central DevCli version and links the shared CI mode detector without loading unrelated generators. The audit advanced the source version to 1.0.0-beta.25. No release was made.

### How to validate

- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- self-install` installed the CLI successfully.
- `./bin/dev build` initially failed with TWM008. After the package download fix it passed with zero warnings and errors.
- `ganda repo fix TWM008 --dry-run` found no package code fix and proposed zero changes following bump commit 96321c4.
- `./bin/dev --capabilities` confirmed that test has no files parameter.
- `dotnet run --project tests/timewarp-source-generators-dev-cli-tests --configuration Release --no-build` passed all 33 checks.
- `ganda repo audit --fix` passed on both the initial and fix passes with 45 checks with zero failures and two warnings (build-code-style and written-paths).
- M1 smoke — `ganda nuget outdated --package 'TimeWarp.Nuru*'` checked both beta.33 versions and reported both current. MSBuild evaluated the download and linked source at beta.33.
- Fix pass — `./bin/dev build` passed with zero warnings and errors, including no TWM008.
- M2 smoke — in a temporary directory under artifacts, use the dev CLI runfile and its build files, endpoints and CI sources with only the dev CLI tests entry in the temporary ci/test-projects.cs. `dotnet run --file "$d/dev.cs" -- test` exercised `WithTarget(RunTarget.Project(...))` without coverage and passed all 33 checks. Expect the Release console to run and print “Tests completed successfully!”.
- Expect — the CLI installs, the solution builds without TWM008, and the test console passes all checks including CI mode detection and test project discovery.

### Review

- Round 1, effort 1, reviewer general, on 8b45ebb: 2 open findings (M1 bug, M2 nit). A fix pass was requested. Record is under `review/round-1/`.
- Round 2, effort 1, reviewer general, on 033ae99: M1 and M2 fixed, no new findings. Record is under `review/round-2/`.
- Final counts: bug 0 open, 1 fixed; nit 0 open, 1 fixed; no wontfix.
- Disposition: clean.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
