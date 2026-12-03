# Bump version to 1.0.0-beta.18

## Description

`dev check-version` on master (2026-12-03) reports that `1.0.0-beta.17` of
`TimeWarp.SourceGenerators` is already on NuGet. Task 048 (PR #58) merged a new analyzer
after that release, so the next release needs a new version.

Change `<Version>` in `source/Directory.Build.props` from `1.0.0-beta.17` to
`1.0.0-beta.18`. Nothing else.

## Goal (implementer restatement)

`1.0.0-beta.17` of TimeWarp.SourceGenerators is already on NuGet. Task 048 merged TWA0053 and TWA0054 after that publish, and those notes still sit under `## Unreleased`, so the next package cannot ship until the version moves.

Set `<Version>` in `source/Directory.Build.props` to `1.0.0-beta.18`. Leave `tools/dev-cli/source/Directory.Build.props` alone. Leave every analyzer row in `AnalyzerReleases.Unshipped.md`. Rename the `## Unreleased` heading in `documentation/releases.md` to `## 1.0.0-beta.18` and keep that entry's text. Do not tag or run `dev release`.

Done when `./bin/dev check-version` says the version is safe to release, the build and `ganda repo audit` pass, and the bump commit is the last commit on this branch.

## Requirements

- `source/Directory.Build.props` has `<Version>1.0.0-beta.18</Version>`.
- `tools/dev-cli/source/Directory.Build.props` is not changed. That is the dev CLI's own version.
- Analyzer diagnostics stay in `AnalyzerReleases.Unshipped.md`. Do not move them to Shipped.
- Release notes or a changelog entry that names the version, when the repo keeps one, say `1.0.0-beta.18`.
- `./bin/dev check-version` passes.
- No hand commits on the branch after the bump commit. The release is cut afterwards
  with `dev release` from master; this task does not tag or release.

## Checklist

- [x] `<Version>` is `1.0.0-beta.18` in `source/Directory.Build.props`
- [x] `./bin/dev build` passes
- [x] `./bin/dev check-version` passes
- [x] `ganda repo audit` passes

## Session

- Created: 2a4600b5-ab2f-416e-8566-7df290e0c8c2 (2026-12-03)
- 2026-12-03 implement: bumped the package version and renamed the `## Unreleased` heading in `documentation/releases.md` to `## 1.0.0-beta.18`. The entry text is unchanged. `tools/dev-cli/source/Directory.Build.props` and `AnalyzerReleases.Unshipped.md` were not edited. Audit reported one pre-existing `vscode-window-icon` warning and 0 failures.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T03:20:58Z
- Review oracle: claude (model claude-opus-5-5), effort 1, roster general, turn cap 80, round 1, disposition clean — 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 7dbd9150-059f-49a9-a7e1-415188e35be7, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-03T03:22:04Z

## Review

- Round 1: Done

## Notes

- Steven 2026-12-03: "file and launch the bump then release".

## Results

- `source/Directory.Build.props`: `<Version>` 1.0.0-beta.17 → 1.0.0-beta.18.
- `documentation/releases.md`: the task 048 TWA0053 and TWA0054 notes now sit under `## 1.0.0-beta.18`. The body is the former `## Unreleased` text, unchanged. `## 1.0.0-beta.17` still describes the TWA0038 ownership fix.
- `tools/dev-cli/source/Directory.Build.props` stays at `1.0.0-beta.1`. `AnalyzerReleases.Unshipped.md` was not moved to Shipped.
- No test file covers the package version. CI runs the suite. `./bin/dev check-version` is the version gate.

### Gates

| Gate | Command | Result |
|------|---------|--------|
| Build | `./bin/dev build` | Pass: 0 warnings, 0 errors; packs `TimeWarp.SourceGenerators.1.0.0-beta.18.nupkg` |
| Version | `./bin/dev check-version` | Pass: source is 1 prerelease increment ahead of v1.0.0-beta.17, "safe to release" |
| Test | none | No test file names `Directory.Build.props`, `1.0.0-beta.18`, or `check-version`. CI runs the suite. |
| Audit | `ganda repo audit` | Pass: 41 passed, 0 failed, 1 pre-existing warning (`vscode-window-icon`) |

### How to validate

Smoke:

```bash
./bin/dev check-version
grep -n '<Version>' source/Directory.Build.props
grep -n '^## 1.0.0-beta.1[78]' documentation/releases.md
git diff -- tools/dev-cli/source/Directory.Build.props source/timewarp-source-generators/AnalyzerReleases.Unshipped.md
```

Expect: `check-version` says the source version is `1.0.0-beta.18`, one prerelease increment ahead of `v1.0.0-beta.17`, and safe to release. `<Version>1.0.0-beta.18</Version>`. `releases.md` headings appear in order beta.18, beta.17, and the beta.18 body is the TWA0053 and TWA0054 text. The dev CLI props file and `AnalyzerReleases.Unshipped.md` have an empty diff.

### Review

- Rounds: 1. Effort 1, roster `general`.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. The restatement matches the task and nothing was misread.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
