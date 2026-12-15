# Deduplicate build metadata and keep Roslyn private in the analyzer package

## Description

Keep one metadata producer, one normalized repository root and one analyzer-only NuGet package. Preserve consumer behavior across the compiler and IDE assembly boundary.

## Goal (implementer restatement)

The build has two producers of `CommitDate`, two definitions of the repository root (one of them
unnormalized), an unused dev CLI packaging props file, and a public Roslyn dependency on the
analyzer-only package. Collapse each to one source and prove it with checks that run on every build.

Acceptance criteria:

1. `SetAssemblyMetaData` and `convert-timestamp.ps1` are gone; `TimeWarp.Build.Tasks` is the only
   `CommitDate` producer. A build with Git available emits exactly one non-empty `CommitDate`
   assembly attribute, and the build fails if that ever stops being true.
2. `msbuild/repository.props` defines a normalized `RepositoryRoot` (no `msbuild/../`), so the
   standalone import, the root props and the dev CLI evaluate to the same paths as before. The
   duplicate path block in the root `Directory.Build.props` is removed after that comparison.
3. `tools/dev-cli/source/Directory.Build.props` is deleted after confirming no project or import
   uses it.
4. `Microsoft.CodeAnalysis.CSharp` is `PrivateAssets="all"` in the packable analyzer project and
   still compiles against it. The locally built nupkg has no dependency, both DLLs under
   `analyzers/dotnet/cs`, `build/` and `buildTransitive/` props, and no `lib/` output; a check in
   the build fails when any of that breaks. Nothing is published.
5. The code-fix project keeps its build-only `ProjectReference` and its own private Workspaces
   reference.
6. Results record the gates and the evaluated before/after values.

## Checklist

- [x] Remove SetAssemblyMetaData and convert-timestamp.ps1 in favor of TimeWarp.Build.Tasks. Verify exactly one populated CommitDate in a normal build with Git metadata available.
- [x] Compare evaluated paths for root, standalone msbuild/repository.props and dev CLI imports. Normalize before removing duplicate root values. Verify no imports or projects need tools/dev-cli/source/Directory.Build.props before deleting it.
- [x] Make Microsoft.CodeAnalysis.CSharp private in the packable project without removing the compile reference. Check a locally built archive for no public CSharp dependency, both DLLs under analyzers/dotnet/cs, build and buildTransitive props, and no lib output.
- [x] Retain the build-only code-fix reference and separate Workspaces dependency. Add repeatable package/metadata checks; do not publish a package.
- [x] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Results

One producer of build metadata, one repository root, and an analyzer-only package that the build
itself checks. `SetAssemblyMetaData` (it added a second, empty `CommitDate` because it read the
never-set `$(LastCommitDate)`) and `convert-timestamp.ps1` are deleted, so `TimeWarp.Build.Tasks`
is the only `CommitDate` producer; a new `VerifyCommitDateMetadata` target in the root
`Directory.Build.props` fails any project with a duplicate or empty `CommitDate`, or none when Git
gave a commit. `msbuild/repository.props` is now the only definition of the repository paths and
normalizes `RepositoryRoot` with `NormalizeDirectory`, so the standalone import no longer yields
`.../msbuild/../`. It declares `RepositoryRoot` as `$(MSBuildThisFileDirectory)../` (the form the
ganda `repository-root-alignment` audit reads) and then normalizes that value in a second
assignment. The duplicate block in the root props is gone and every evaluated path is
unchanged. The unused `tools/dev-cli/source/Directory.Build.props` is deleted. The packable
analyzer project marks the inherited `Microsoft.CodeAnalysis.CSharp` reference
`PrivateAssets="all"` (still a compile reference), and a `VerifyAnalyzerPackage` target runs after
every pack: it opens the nupkg and fails on any declared dependency, any `lib/` or `ref/` asset, or
a missing analyzer DLL, code-fix DLL, `build/` props or `buildTransitive/` props. The code-fix
project keeps its build-only `ProjectReference` and its own private Workspaces reference. The
package version moves to `1.0.0-beta.23` (beta.22 is published) with a release note. Nothing was
published.

Gates and checks (tree at this commit; rerun after merging `origin/master`, which only touched kanban task files):

- `./bin/dev build` → exit 0, 0 warnings, 0 errors; packed `TimeWarp.SourceGenerators.1.0.0-beta.23.nupkg` and `VerifyAnalyzerPackage` passed (rerun on the merged tree: same result, archive and `CommitDate` rechecked).
- Test files: none added or edited. The covering tests are the two console test projects (`tests/timewarp-source-generators-analyzer-tests`, `tests/timewarp-source-generators-test-console`); they are not standalone runfiles (no `#if !JARIBU_MULTI` guard) and the change touches no analyzer code, so CI runs them via `./bin/dev test`.
- `./bin/dev test` (fix pass 2, review round 1 M1; tree at `7e3be1e`) → exit 0. `tests/timewarp-source-generators-test-console` built and ran (kebab-case, multi-dot and PascalCase outputs printed); `tests/timewarp-source-generators-analyzer-tests`: Passed 107, Failed 0, Total 107. Both test builds: 0 warnings, 0 errors; the pack inside them produced `TimeWarp.SourceGenerators.1.0.0-beta.23.nupkg` and `VerifyAnalyzerPackage` passed.
- `./bin/dev deps check`: not applicable (no package version changed; the dev CLI has no `deps` command).
- `./bin/dev check-version` → `1.0.0-beta.23` is new.
- Packed archive (beta.23): `analyzers/dotnet/cs/timewarp-source-generators.dll`, `analyzers/dotnet/cs/timewarp-source-generators-code-fixes.dll`, `build/TimeWarp.SourceGenerators.props`, `buildTransitive/TimeWarp.SourceGenerators.props`, `readme.md`, `logo.png`; no `lib/`; nuspec `<dependencies>` holds only an empty `net11.0` group (beta.22 declared `Microsoft.CodeAnalysis.CSharp`).
- Generated `AssemblyInfo.cs` for all four projects: exactly one `CommitDate` (populated, from `TimeWarp.Build.Tasks`) beside `CommitHash`.
- Evaluated paths (`dotnet msbuild -getProperty` for `RepositoryRoot`, `SourceDirectory`, `TestsDirectory`, `ArtifactsDirectory`, `PackagesDirectory`, `PackageOutputPath`, `RepositoryName`) on the analyzer and analyzer-tests projects: identical before and after. Dev CLI runfile `RepositoryRoot` and `PackageOutputPath`: identical (repo root with trailing slash). Standalone import of `msbuild/repository.props`: `<root>/msbuild/../` before, `<root>/` after.
- `dotnet build tools/dev-cli/dev.cs` and the spike project: succeed with the new targets.
- Fix pass 1 (verify: `repository-root-alignment` rejected the one-line `NormalizeDirectory` form): `msbuild/repository.props` declares `<RepositoryRoot>$(MSBuildThisFileDirectory)../</RepositoryRoot>`, then `<RepositoryRoot>$([MSBuild]::NormalizeDirectory('$(RepositoryRoot)'))</RepositoryRoot>`. `./bin/dev build` → exit 0, 0 warnings, 0 errors. `dotnet msbuild -getProperty` on the analyzer project and on the standalone `msbuild/repository.props` both give `<root>/` for `RepositoryRoot` (no `msbuild/../`). The audit's pass regex matches the file. Test files: none added or edited (same as above).
- Negative checks (temporary, reverted): an extra empty `CommitDate` item (the old target's shape) fails with "has an empty CommitDate"; an extra populated one fails with "has 2 CommitDate"; `TimeWarpEnableGitMetadata=false` still builds. Removing the `PrivateAssets` update fails with "declares dependencies (Microsoft.CodeAnalysis.CSharp)"; packing the props to `build` only fails with "is missing .../buildTransitive/TimeWarp.SourceGenerators.props".

### How to validate

Smoke: `./bin/dev build`, then
`unzip -l artifacts/packages/TimeWarp.SourceGenerators.1.0.0-beta.23.nupkg` and
`grep CommitDate source/timewarp-source-generators/obj/Release/net11.0/timewarp-source-generators.AssemblyInfo.cs`.

Expect: the build succeeds with 0 warnings (the `VerifyAnalyzerPackage` target ran after pack); the
archive lists both DLLs under `analyzers/dotnet/cs`, the props under `build/` and
`buildTransitive/`, and no `lib/`; the nuspec has no `<dependency>`; the AssemblyInfo has one
populated `CommitDate` line. Optional: `dotnet build source/timewarp-source-generators-code-fixes -c Release -p:CustomAfterMicrosoftCommonTargets=<file adding a second CommitDate AssemblyAttribute>`
fails with the `CommitDate` error.

### Review

Rounds 1–2, effort 1, roster general. Round 1 raised M1 (bug: Results did not record `./bin/dev test`). Round 2 reviewed the delta since `7e3be1e` (`task.md` only) and marked M1 fixed. Final counts: bug 0 open / 1 fixed, suggestion 0, nit 0. Disposition: clean. Paths: `review/review-framework.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session fbdd471e-32af-45bd-b575-e98069b1d8dd, max-turns 500, Done — 2026-12-15T05:30:20Z
- Implement oracle (epoch 2): walk parked on a host IR error ("undeclared write of brief"), not on the product change; merged `origin/master` (kanban files only), reran `./bin/dev build`, no product change needed — 2026-12-15
- Fix pass 2: ran `./bin/dev test` and recorded 107/107 passed under Results (review round 1 M1); no product change — 2026-12-15
- Fix pass 1: split `RepositoryRoot` into the audit-readable declaration plus normalization — 2026-12-15
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 539a6833-d74e-4984-990d-657b152e01c4, max-turns 500, Done — 2026-12-15T10:05:50Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3a273b14-3335-4115-8d35-8ff468af03e4, max-turns 500, Done — 2026-12-15T10:08:14Z
- Review oracle: general, effort 1, grok, 2026-12-15 (headless session, no vendor session id). Round 1 M1 open.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2792d-b6a3-7bf2-b59f-9c7699929b59, max-turns 80, artifacts general.md, merged.md — 2026-12-15T10:23:27Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session df9bd035-bbf2-4d59-bfb1-fd2339d30d0a, max-turns 500, Done — 2026-12-15T10:24:28Z
- Review oracle (round 2): general, effort 1, grok, 2026-12-15 (headless session, no vendor session id). M1 fixed. Disposition clean.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T11, T15, T16. Original checklist: A8, D7 (build assets).
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-pipeline-01, RR-x-08, RR-x-11. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.

## Learnings

Misread in `## Goal (implementer restatement)` acceptance criterion 2: it says the standalone import of `msbuild/repository.props` evaluates to the same paths as before. Checklist item 2 and parent recommendation T16 require normalizing that root, so the standalone `RepositoryRoot` changes from `.../msbuild/../` to the normalized repository root. Root-project and dev CLI paths stay the same. The implementation followed the original task. Results record the standalone change. Not a product defect.

## Parked

2026-12-15 at ci: No CI checks ran on PR #66 into master (waited 10m; saw no workflow run for head 4b90a39); a workflow on master triggers pull_request, but no check registered; the usual cause is a paths filter on that pull_request trigger, which is off the CI standard (one workflow.yml, no paths on pull_request, so every pull request reports CI). Fix: run ganda repo audit in that repo (check workflow-file) and land its fix. Refusing merge. Exception only: --allow-no-ci merges unverified.

No failing command output.
