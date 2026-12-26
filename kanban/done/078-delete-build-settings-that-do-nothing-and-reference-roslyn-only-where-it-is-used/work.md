## Session

Task 078 implementation in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:31:44Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 98660493-15cf-4b9e-9605-8548146f2ea9, max-turns 80, artifacts verdict.json — 2026-12-26T17:34:19Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:37:18Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:40:01Z
- Conflict: verify found origin/master (8bdf03f19) conflicting in tools/dev-cli/endpoints/test-command.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T17:37:25Z

## Goal (implementer restatement)

Delete build settings that do nothing, and reference Roslyn only where it is used

- The code of an experiment is deleted once its question is answered. The written results stay, and name the commit that held the code.
- **RR-packaging-06:** Every project references Roslyn, though only four use it.
  - Fix: move the line and `Microsoft.CodeAnalysis.Analyzers` to `source/Directory.Build.props`, with `PrivateAssets="all"`, and delete the correction in A. HP needs its own line if it stays (RR-typestem-05). Keep the banned-API analyzer at the root.
- **RR-packaging-10:** Several build settings do nothing or repeat a parent.
  - `CS7035`, `NU1503`, `1503` in `Directory.Build.props:29`
  - `1591` there and `CS1591` in `.editorconfig:276`
  - `GenerateDocumentationFile` in `Directory.Build.props:22`
  - Target framework, language version, nullable and implicit usings in `A csproj:4,14-16`; all but the language version again in T, C, DT, HP and PP
  - `PackageOutputPath`, `PublishRepositoryUrl`, `IncludeSymbols` in `source/Directory.Build.props:24,29,31`
  - `ContentTargetFolders` in `source/Directory.Build.props:19`
  - `csharp_prefer_braces = when-multiline` in `.editorconfig:134`
  - Fix: delete the rows above, and the matching entries in the audit baseline.
- **RR-packaging-11:** Constructed: the CommitDate check fails every build made outside a git checkout.
  - Fix: add `And '$(CommitHash)' != 'unknown'` to the condition.
- **RR-filerules-04:** Root `.editorconfig` configures TW0001 and TW0007 where nothing loads them.
  - **Fix:** delete lines 277 to 281, whether or not A and F load the rules later.
- **RR-delivery-07:** Several tooling settings do nothing.
  - 23 of the 27 ids in `tools/dev-cli/Directory.Build.props:9`
  - `TargetFramework` in `tools/dev-cli/Directory.Build.props:5-6`
  - Six usings in `tools/dev-cli/global-usings.cs:10-15`
  - `DOTNET_ROLL_FORWARD` in `test-command.cs:13,146,149`
  - `.gitignore:289-302,304,309-311`
  - Fix: delete the rows, run `dev self-install` once, and let the baseline shrink. Same kind of cleanup as RR-packaging-10.
- **Decide the audit's `build-code-style` warning first.** It asks for `EnforceCodeStyleInBuild`.
- T, C, DT and D were never built without these suppressions. Finish with `dev build`, `dev test` and one `dev self-install`.
- RR-packaging-11 is constructed. Add its one condition and keep the error for a real commit without a date.
- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Spec corrections

- RR-packaging-11 originally says “Fix: add `And '$(CommitHash)' != 'unknown'` to the condition.” Keep the existing nonempty hash check. TimeWarp.Build.Tasks 2.0.1-beta.5 already leaves the hash empty when Git fails, so a build outside a checkout needs no exception.

## Notes

The style trial failed on existing IDE0007 diagnostics in comment-region-code-fix-provider.cs and release-outcome-tests.cs. Keep enforcement unchanged because editing those files falls outside this card. Both spike projects are gone. Analyzer tests already reference CSharp.Workspaces.

With the 23 CLI suppressions removed, `EnforceCodeStyleInBuild=true dotnet run --file tools/dev-cli/dev.cs -- --help` reported only IDE0007 and IDE2003 in workflow-command.cs. Neither was suppressed. The solution trial used `EnforceCodeStyleInBuild=true ./bin/dev build`.

## Results

Scoped private Roslyn references to the analyzer and code-fix projects while keeping banned API checks repository-wide. Removed duplicate project defaults, unused packaging and editor settings, obsolete ignore paths and 28 suppression entries. TimeWarp.Build.Tasks 2.0.1-beta.5 already resolves RR-packaging-11 by leaving CommitHash empty when Git metadata is unavailable. Coverage uses the tool manifest's roll-forward setting.

### Review

Removed the redundant hash exception identified in round 1 (M1). A nonempty hash still requires exactly one CommitDate.

Disposition after round 2: clean. Two rounds, general reviewer. Final counts: 0 open, 1 fixed (M1, suggestion), 0 wontfix. The round 2 scope was the M1 fix and the merge of 8bdf03f19. Findings are in `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke with `dotnet run --file tools/dev-cli/dev.cs -- self-install`. Expect an installed native CLI. Passed.
- `./bin/dev build` passed for all five projects with zero warnings and errors. The package manifest contains no Roslyn dependency.
- `dotnet msbuild tests/*dev-cli-tests/*.csproj -t:VerifyCommitDateMetadata -p:CommitHash= -getProperty:CommitHash,CommitDate` passed with both values empty, the beta.5 fallback. Repeating with `-p:CommitHash="$(git rev-parse HEAD)"` and no date failed as expected.
- `./bin/dev --capabilities` has no test file parameter. No test source changed, and no standalone test covers TestCommand. CI runs the full consoles and confirms coverage on its runtime.
- `dotnet tool restore` and `env -u DOTNET_ROLL_FORWARD dotnet tool run dotnet-coverage -- collect --nologo --output-format cobertura --output artifacts/078.cobertura.xml -- dotnet tests/*-test-console/bin/Release/net11.0/*-test-console.dll` passed. Expect smoke output and a nonempty Cobertura report. Local runtimes include .NET 10 and 11.
- `ganda repo audit --fix` passed 45 checks with zero failures. Advisory warnings remain for build-code-style and written-paths (the existing _Imports.cs pattern and a historical task 055-009 review link).

#### Conflict resolution against 8bdf03f19

Kept the shared CommandRunner, TestProjects.RelativePaths and local repoRoot from master. Coverage still uses the tool manifest for roll-forward. Retained the newer round 1 corrections in this work log.

- Native self-install and the five-project build above passed again with zero build warnings or errors.
- Smoke for `tests/timewarp-source-generators-dev-cli-tests/test-project-tests.cs` (console-only, no standalone guard) after tool restore ran with `env -u DOTNET_ROLL_FORWARD dotnet tool run dotnet-coverage -- collect --nologo --output-format cobertura --output artifacts/078-cli.cobertura.xml -- dotnet run --project tests/timewarp-source-generators-dev-cli-tests --configuration Release --no-build`. Expect each solution test project exactly once and a nonempty coverage report. All 33 checks passed and the report was nonempty.
- `ganda repo audit --fix` passed 45 checks with zero failures and the same two advisory warnings.
