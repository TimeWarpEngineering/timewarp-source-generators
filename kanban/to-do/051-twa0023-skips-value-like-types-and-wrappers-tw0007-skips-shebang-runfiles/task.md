# TWA0023 skips value-like types and wrappers; TW0007 skips shebang runfiles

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

- [ ] TWA0023 skips the listed types (metadata-name match, OneOf any arity)
- [ ] TW0007 skips shebang files
- [ ] Tests for each new skip
- [ ] Tests that a neighbouring non-exempt case still reports
- [ ] Purpose and Design regions updated
- [ ] `AnalyzerReleases.Unshipped.md`, readme, docs and release notes updated
- [ ] Own `.editorconfig` and suppressions truthful
- [ ] Version bumped
- [ ] Build, tests and audit pass

## Notes

timewarp-architecture task 566 waits on the release that contains this task. Its measurements are in
that task's Notes.

## Session

- Created: b4084b5f-e70f-48de-a646-6fb19da165f7 (2026-12-04)
