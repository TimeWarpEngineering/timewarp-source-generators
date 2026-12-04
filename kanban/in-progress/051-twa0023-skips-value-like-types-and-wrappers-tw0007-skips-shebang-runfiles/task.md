# TWA0023 skips value-like types and wrappers; TW0007 skips shebang runfiles

## Goal (implementer restatement)

TWA0023 stops reporting an identifier when the type name does not say what the value is for. The skipped types are `System.Guid`, `System.DateTime`, `System.DateTimeOffset`, `System.DateOnly`, `System.TimeOnly`, `System.TimeSpan`, `System.Text.Json.JsonElement`, and `OneOf` / `OneOfBase` in the `OneOf` namespace at any arity. `Nullable<T>` of those is the same skip, because the analyzer already unwraps `Nullable<T>` before it decides. Properties stay in scope: a property is skipped only when its type is in that set, and a property of any other named type still reports. A typed id such as `TenantId` is not in the set, so a name that does not end with `TenantId` still reports. `CancellationToken`, enums, and other named role types stay as they are.

TW0007 stops reporting `using` directives in a file whose text starts with `#!`. That file is a runfile and cannot see the project's `global-usings.cs`. A file that does not start with `#!`, including one pulled in by `#:include`, still reports. Those included files stay a consumer `excluded_files` concern.

The unshipped release rows, the readme, the rule docs, and the release notes describe both skips. The package version moves to `1.0.0-beta.20` so a release can be cut later. This repo's `.editorconfig` keeps both rules on. TWA0055 does not change.

Acceptance: the listed types and their nullable forms produce no TWA0023; a typed id and a non-exempt property still produce TWA0023; a shebang file produces no TW0007 and a file without a shebang still does; build, the analyzer tests, and `ganda repo audit` pass.

## Description

### Summary

Two beta.19 rules report cases that are not faults. This task changes the analyzers so they skip
those cases.

- **TWA0023 (type-stem naming)** asks an identifier to end with its type's name. For types whose
  name says nothing about the role, such as `Guid` or `DateTimeOffset`, that produces names like
  `tenantIdGuid`. These types are skipped.
- **TW0007 (usings live in the project `global-usings.cs`)** is right for project files. A runfile
  compiles on its own and cannot see a project's `global-usings.cs`. A file that starts with a
  shebang is such a runfile, so its usings must stay in the file next to its `#:package` lines.
  These files are skipped.

### Why

timewarp-architecture took beta.19 and measured the new defaults across the tree:

- TWA0023: 12,295 sites. Of those, `Guid` is 489, `DateTimeOffset` 174, `OneOf` 258,
  `JsonElement` 497.
- TW0007: 3,306 sites. 69 shebang files hold 544 of those usings.

Steven went through the cases one at a time (Steven 2026-12-04):

1. TWA0023 keeps applying to properties, including contract, DTO and entity members. Two words for
   one concept is the fault the rule exists to catch. That is not changed here.
2. TWA0023 skips types whose name says nothing about the role: `System.Guid`, `System.DateTime`,
   `System.DateTimeOffset`, `System.DateOnly`, `System.TimeOnly`, `System.TimeSpan`,
   `System.Text.Json.JsonElement`, and the `OneOf<...>` generic types of the OneOf library, all
   arities. `Nullable<T>` keeps being unwrapped. (Steven's side note, not a requirement: ids should
   move to strongly typed ids over a plain `Guid`, and the rule then applies to them again.)
3. TWA0055 (an override calls its base) is right as built and does not change. Consumers exempt
   throwing or empty bases through `dotnet_diagnostic.TWA0055.exempt_methods`.
4. TW0007 skips a file whose text starts with `#!`. Files pulled into a runfile by an `#:include`
   line have no shebang. The consuming repo names those in `dotnet_diagnostic.TW0007.excluded_files`.

## What

- [ ] In `source/timewarp-source-generators/type-stem-identifier-analyzer.cs`, skip the listed
  types. Match by metadata name, the way `UntypedBoxMetadataNames` already works. Match OneOf by
  namespace `OneOf` and name `OneOf`, any arity. Consider `OneOfBase` too and record the choice in
  Notes.
- [ ] In `source/timewarp-source-generators/global-usings-rule-analyzer.cs`, skip a syntax tree
  whose text starts with `#!` (the first two characters of the file).
- [ ] Tests for each new skipped type and for the shebang skip.
- [ ] One test each showing a neighbouring non-exempt case still reports: a typed id struct for
  TWA0023, a non-shebang file for TW0007. A property of an exempt type is also skipped, and a
  property of a non-exempt type still reports.
- [ ] Update the Purpose and Design regions in both analyzer files.
- [ ] Update `AnalyzerReleases.Unshipped.md`, the readme and docs entries for the two rules, and
  the release notes.
- [ ] This repo's own `.editorconfig` and suppressions stay truthful, and the repo still builds
  with the rules on.
- [ ] Bump the version so a release can be cut. Cutting the release waits for Steven's explicit
  ask (release rule).

## Out of scope

- TWA0055 does not change.
- TWA0023 keeps applying to properties.
- No exemption list for typed ids. They are named by their type, so the rule applies.

## Acceptance

- `Guid`, `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly`, `TimeSpan`, `JsonElement` and
  `OneOf<...>` (any arity) identifiers no longer report TWA0023. `Nullable<T>` of these is skipped
  too.
- A typed id struct and other non-exempt types still report TWA0023.
- A shebang file reports no TW0007. A file without a shebang still reports.
- Build, tests and `ganda repo audit` pass.

## Checklist

- [x] TWA0023 skips the listed types (metadata-name match, OneOf any arity)
- [x] TW0007 skips shebang files
- [x] Tests for each new skip
- [x] Tests that a neighbouring non-exempt case still reports
- [x] Purpose and Design regions updated
- [x] `AnalyzerReleases.Unshipped.md`, readme, docs and release notes updated
- [x] Own `.editorconfig` and suppressions truthful
- [x] Version bumped
- [x] Build, tests and audit pass

## Review

- Round 1: Done

## Notes

timewarp-architecture task 566 waits on the release that contains this task. Its measurements are in
that task's Notes.

`OneOfBase` is skipped the same way as `OneOf`: namespace `OneOf` (a child of the global
namespace), type name `OneOfBase`, any arity. Its name does not say what the value is for. A
subclass of `OneOfBase` is a named type, and TWA0023 still applies to that subclass. A type
named `OneOf` in any other namespace still reports.

The root `.editorconfig` still leaves TW0007 and TWA0023 on (filename key only; no
`severity = none`). No suppression was added or removed. Nothing in this repo was suppressing
the cases this task skips.

## Results

TWA0023 no longer reports `Guid`, `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly`, `TimeSpan`, `JsonElement`, or `OneOf` / `OneOfBase` (namespace `OneOf`, any arity), including `Nullable<T>` of those and properties of those types. A typed id such as `TenantId` and a property of any other named type still report. TW0007 skips a file whose text starts with `#!` and still reports a file that does not. The package version is `1.0.0-beta.20`.

### How to validate

Smoke: `./bin/dev build`, then the analyzer test console (these tests are not standalone runfiles), then `./bin/dev check-version`.

Expect: build has 0 warnings and 0 errors and packs `TimeWarp.SourceGenerators.1.0.0-beta.20.nupkg`. The console reports 104 passed and 0 failed, including value-like types and OneOf skipped, a `TenantId` property still warned, a non-exempt `HttpClient` property still warned, a shebang file silent, and a file without a shebang still warned. `check-version` says source `1.0.0-beta.20` is one prerelease increment ahead of NuGet `1.0.0-beta.19` and safe to release.

Gates:

- `./bin/dev build` — pass, 0 warnings, 0 errors. Packed `artifacts/packages/TimeWarp.SourceGenerators.1.0.0-beta.20.nupkg`.
- `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-exemptions-analyzer-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). CI runs the suite. Covered by the analyzer-tests console below: pass (value-like types, typed id, non-exempt property, foreign OneOf, OneOfBase subclass).
- `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-test-fixture.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). CI runs the suite. Covered by the same console: pass.
- `tests/timewarp-source-generators-analyzer-tests/global-usings-rule-analyzer-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). CI runs the suite. Covered by the same console: pass (shebang silent, file without a shebang reports).
- `tests/timewarp-source-generators-analyzer-tests/program.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). It is the console entry point. CI runs the suite.
- `dotnet run --project tests/timewarp-source-generators-analyzer-tests/timewarp-source-generators-analyzer-tests.csproj --configuration Release --no-build` — pass, 104 passed, 0 failed.
- `ganda repo audit` — pass, 41 passed, 0 failed, 1 warning (`vscode-window-icon`, already present).
- `./bin/dev check-version` — pass. Source `1.0.0-beta.20` is one prerelease increment ahead of NuGet `1.0.0-beta.19`. Safe to release.

### Review disposition

- Rounds: 1. Effort 2, roster: general (claude-opus-5-5 review oracle).
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. The goal restatement matches the task, and no misread was found.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Session

- Created: b4084b5f-e70f-48de-a646-6fb19da165f7 (2026-12-04)
- Implementation: 2026-12-04. TWA0023 skips the value-like set and OneOf/OneOfBase. TW0007 skips shebang files. Version 1.0.0-beta.20.
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 45a36b10-7037-4183-9cc6-0338b6696aef, max-turns 500, Done — 2026-12-04T11:28:28Z
- Review oracle: claude (model claude-opus-5-5), effort 2, roster general, turn cap 120, round 1, disposition clean — 2026-12-04
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9b9a5ff3-21a9-4c96-90bc-6aaf7b6b6a90, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-04T11:29:54Z
