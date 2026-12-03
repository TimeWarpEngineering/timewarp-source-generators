# Bump version to 1.0.0-beta.18

## Description

`dev check-version` on master (2026-12-03) reports that `1.0.0-beta.17` of
`TimeWarp.SourceGenerators` is already on NuGet. Task 048 (PR #58) merged a new analyzer
after that release, so the next release needs a new version.

Change `<Version>` in `source/Directory.Build.props` from `1.0.0-beta.17` to
`1.0.0-beta.18`. Nothing else.

## Requirements

- `source/Directory.Build.props` has `<Version>1.0.0-beta.18</Version>`.
- `tools/dev-cli/source/Directory.Build.props` is not changed. That is the dev CLI's own version.
- Analyzer diagnostics stay in `AnalyzerReleases.Unshipped.md`. Do not move them to Shipped.
- Release notes or a changelog entry that names the version, when the repo keeps one, say `1.0.0-beta.18`.
- `./bin/dev check-version` passes.
- No hand commits on the branch after the bump commit. The release is cut afterwards
  with `dev release` from master; this task does not tag or release.

## Checklist

- [ ] `<Version>` is `1.0.0-beta.18` in `source/Directory.Build.props`
- [ ] `./bin/dev build` passes
- [ ] `./bin/dev check-version` passes
- [ ] `ganda repo audit` passes

## Session

- Created: 2a4600b5-ab2f-416e-8566-7df290e0c8c2 (2026-12-03)

## Notes

- Steven 2026-12-03: "file and launch the bump then release".
