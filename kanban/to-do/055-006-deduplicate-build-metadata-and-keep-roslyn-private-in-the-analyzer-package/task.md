# Deduplicate build metadata and keep Roslyn private in the analyzer package

## Description

Keep one metadata producer, one normalized repository root and one analyzer-only NuGet package. Preserve consumer behavior across the compiler and IDE assembly boundary.

## Checklist

- [ ] Remove SetAssemblyMetaData and convert-timestamp.ps1 in favor of TimeWarp.Build.Tasks. Verify exactly one populated CommitDate in a normal build with Git metadata available.
- [ ] Compare evaluated paths for root, standalone msbuild/repository.props and dev CLI imports. Normalize before removing duplicate root values. Verify no imports or projects need tools/dev-cli/source/Directory.Build.props before deleting it.
- [ ] Make Microsoft.CodeAnalysis.CSharp private in the packable project without removing the compile reference. Check a locally built archive for no public CSharp dependency, both DLLs under analyzers/dotnet/cs, build and buildTransitive props, and no lib output.
- [ ] Retain the build-only code-fix reference and separate Workspaces dependency. Add repeatable package/metadata checks; do not publish a package.
- [ ] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T11, T15, T16. Original checklist: A8, D7 (build assets).
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-pipeline-01, RR-x-08, RR-x-11. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.
