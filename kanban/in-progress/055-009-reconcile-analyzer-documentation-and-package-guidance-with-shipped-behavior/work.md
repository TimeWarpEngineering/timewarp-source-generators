# Work — 055-009

## Goal (implementer restatement)

Make the docs, readme, release tracking and release notes say what the shipped analyzers do
today, after 055-001 through 055-008 landed. Change the text, not analyzer behavior.

Acceptance criteria:

- No page says the package generates no source: `OmitsBaseCallAttributeGenerator` emits
  `OmitsBaseCallAttribute` (plus the Roslyn `EmbeddedAttribute`).
- No page says TWA0053/TWA0054 are off by default; both descriptors are `isEnabledByDefault: true`.
- The readme workflow badge targets `workflow.yml`; the readme no longer points at a `samples/`
  folder that does not exist and names real examples instead.
- The TW0001 page drops "only re-analyzes changed files / efficient caching / minimal impact"
  and states the 055-008 measured behavior.
- Docs say which rules have a code fix (TWA0053 remove comment, TWA0055 insert base call) and
  that the rest are diagnostics only.
- `AnalyzerReleases.*.md` and every reference page agree with every descriptor (id, category,
  severity, enabled), the marker output and the available fixes.
- Every documented entry point (suppression method, config key, link) works; one that does not
  is corrected or removed.
- C4 (dogfooding, XML comments), C5 (public type consistency) and D7 (stale files) are each given
  a disposition in Results. No sealing, no new rule turned on without evidence.
- Small verified hygiene only: stale test-console metadata, missing final newlines, a missing
  Purpose region.
- Version gate: 1.0.0-beta.23 is unreleased (latest tag v1.0.0-beta.22), so no bump; the
  beta.23 notes cover every consumer-visible change merged since beta.22. No tag, publish or
  release.
- Results record the verification and the gates (`./bin/dev build`, the tests that cover any
  non-doc change).

## Results

The readme, the developer docs and the 1.0.0-beta.23 release notes now describe what the shipped analyzers do. No analyzer behavior changed. The docs no longer say the package generates no source: they describe the `OmitsBaseCallAttribute` it emits. They no longer say TWA0053/TWA0054 are off by default, and they name the two optional code fixes (TWA0053 removes the comment, TWA0055 inserts the base call). The readme badge now targets `workflow.yml`. The readme's samples pointer now names the reference pages, the analyzer tests and the smoke console. Its dead GitHub Pages and Discussions links now point at the docs folder and Issues. The TW0001 page swaps "only re-analyzes changed files / minimal impact" for the numbers 055-008 measured. Two documented entry points were checked in real builds and found broken; the docs now say so. First, in an `.editorconfig` file the compiler ends a value at the first `;` or `#`, so `excluded_files = Program.cs;Startup.cs` reaches TW0001/TW0007 as `Program.cs` only. The `;`-separated `allowed_prefixes`, `exclude_paths` and `exempt_methods` examples likewise kept only their first entry. The docs now use `,` for those three keys and a `[{A,B}.cs]` section with `severity = none` for several TW0001/TW0007 files. Second, `#pragma warning disable TW0001` never suppresses TW0001, which reports at offset 0. The docs now name `.editorconfig` and `<NoWarn>` and drop the `<AnalyzerSuppression>` metadata, which MSBuild does not read. The beta.23 notes gain the TWA0023 (055-002) and region/date grammar (055-005) changes that had been missing. A few verified hygiene items are fixed: a missing Purpose region, missing final newlines, the bogus `MSBuildLoggerVerbosity` property, and stale Purpose/comment text in the test consoles.

### How to validate

Smoke:

- Open `readme.md`: the workflow badge links `actions/workflows/workflow.yml`; "Getting started" lists the reference, the analyzer tests and the smoke console; the TWA table has a Code fix column.
- Open `documentation/developer/reference/analyzers/file-name-rule-analyzer.md`: Implementation Details states the measured rerun behavior; Suppressing Violations says the pragma does not work and shows `.editorconfig` and `<NoWarn>`.
- `grep -rn "pragma warning disable TW0001" readme.md documentation` hits only lines that say the pragma does not work (no page instructs it). The TW0001 Diagnostic ID callout points at `.editorconfig` / `<NoWarn>`, and the how-to's TWA001 migration bullet maps only `dotnet_diagnostic.TWA001.*` keys and says to delete a TWA001 pragma rather than rewrite it as TW0001.
- In a scratch project that references `source/timewarp-source-generators` as `OutputItemType="Analyzer"` with `dotnet_diagnostic.TW0001.severity = warning`, set `excluded_files = Other.cs;NoPragma.cs` and build.

Expect:

- `NoPragma.cs` is still reported (the value is cut at `;`). Swap to `NoPragma.cs;Other.cs` and it is excluded. A `[{NoPragma,Legacy}.cs]` section with `severity = none` silences both files, including one in a subfolder.
- `allowed_prefixes = foo, bar` silences `// foo` and `// bar`; `foo;bar` still reports `// bar`.
- A file whose first line is `#pragma warning disable TW0001` is still reported; `<NoWarn>$(NoWarn);TW0001</NoWarn>` in the project silences TW0001.

Gates (tree at the commit below):

- `./bin/dev build`: pass, 0 warnings, 0 errors (`/tmp/055-009-build.log`).
- `./bin/dev test` has no `files` parameter and the test files are not standalone runfiles (no `#if !JARIBU_MULTI` guard), so the built consoles that hold the edited files were run once each from the build output. The full `./bin/dev test` was not run; CI runs it.
  - `tests/timewarp-source-generators-test-console` (edited `.editorconfig`, `PascalCaseTest.cs`, `kebab-case-test.cs`, csproj): `dotnet tests/timewarp-source-generators-test-console/bin/Release/net11.0/timewarp-source-generators-test-console.dll`, exit 0. The build above compiled it with TW0001 and TW0007 at `error`, so it raised no false positive.
  - `tests/timewarp-source-generators-analyzer-tests` (edited `global-usings.cs` comment and csproj comment): `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`, Passed 165, Failed 0.
- `./bin/dev deps check`: not applicable, no package reference changed.
- Fix pass 2 (M1, markdown only): `./bin/dev build`: pass, 0 warnings, 0 errors (`/tmp/055-009-fix2-build.log`). No test file or production code changed, so no test ran.
- Links: every relative link in the 26 non-kanban, non-spike markdown files resolves (44 links, 0 broken). Every external link in the changed files returns 200. GitHub Pages and Discussions returned 404 (Discussions are disabled), so those links were replaced.

Scratch evidence (not kept in the repo): `/tmp/tw0001-pragma-8V2J`, a `net11.0` library with the analyzer as a project reference. The build logs `build.log` and `b4.log` through `b10.log` hold the results above.

### Verification of release tracking and reference pages

- `AnalyzerReleases.Unshipped.md` lists all eight descriptors (TW0001, TW0007, TWA0004, TWA0023, TWA0038, TWA0053, TWA0054, TWA0055) with the descriptor's category and severity, all `isEnabledByDefault: true`. `AnalyzerReleases.Shipped.md` holds only the `## Release 1.0` header, as `conceptual/analyzer-release-tracking.md` describes; `RS2001` is in the analyzer csproj `NoWarn`. No change was needed.
- Each reference page's id, category, default severity and message text match the descriptor exactly (checked string by string).
- Marker output: `OmitsBaseCallAttributeGenerator` adds `OmitsBaseCallAttribute.g.cs` plus `AddEmbeddedAttributeDefinition()`. The reference overview, the source-generators page and the readme now say so; the conceptual overview and `documentation/overview.md` already did.
- Fixes: `FixableDiagnosticIds` are TWA0053 (`CommentRegionCodeFixProvider`) and TWA0055 (`OverrideCallsBaseCodeFixProvider`), both with fix-all. The docs now say every other rule has no fix.

### Version gate

`source/Directory.Build.props` is `1.0.0-beta.23` (task 055-001 set it), and the latest tag is `v1.0.0-beta.22`. beta.23 is unreleased, so there is no bump here. The beta.23 notes now cover every consumer-visible change merged since beta.22: 055-002, 055-003, 055-004, 055-005, 055-006 and this documentation correction. 055-001 and 055-008 changed tests and Design text only, and 055-007 changed CI only. No tag, publish or release was made.

### Dispositions of the original review notes

- **C4 dogfooding.** Unchanged. Only the smoke console loads the analyzers (`OutputItemType="Analyzer"`, with its own `root = true` `.editorconfig`), and the product projects do not. `[ganda.audit]` already records why the published package is not referenced. Turning the rules on for this repo is a separate decision; this task does not make it. Of the files C4 named, `file-name-rule-analyzer.cs` already had a Purpose region. `source/timewarp-source-generators/global-usings.cs` gets one here, so every tracked source, test and tool `.cs` file now has one.
- **XML comments.** TWA0053 reports `///` comments, and `allowed_prefixes` applies only to `//` (`HasAllowedPrefix` checks `SingleLineCommentTrivia`). This repo documents its public API with `///`. The readme now says a repo that keeps `///` sets TWA0053 to `none` for those files. No rule was enabled here.
- **C5 public type consistency.** Not sealed. `FileNameRuleAnalyzer`, `GlobalUsingsRuleAnalyzer`, `FileLengthAnalyzer` and `PurposeRegionAnalyzer` remain unsealed. `analyzer-failure-tests.cs` derives `ThrowingAnalyzer` from `GlobalUsingsRuleAnalyzer`, and sealing a public type is a breaking API change with no reported need. `FileNameRuleAnalyzer` and `GlobalUsingsRuleAnalyzer` still have no `<summary>`. That is left alone because `CS1591` is off repo-wide and the docs do not depend on it.
- **D7 stale files.** `build-nugets.ps1` was deleted by 67c5174 (055-007) and `tools/dev-cli/source/Directory.Build.props` by a7a54c7 (055-006). `test-command.cs` Design no longer says "TW0007 analyzer-tests console". `file-name-rule-analyzer.cs` already ends in a newline. Fixed here: the readme badge, `MSBuildLoggerVerbosity` (not an MSBuild property) in the test-console csproj, the final newlines of `source/timewarp-source-generators/global-usings.cs` and `tools/dev-cli/global-usings.cs`, and the stale Purpose/comment text in the test consoles and the code-fix `global-usings.cs`. CRLF files keep CRLF.

### Review round 1

Effort 2, roster general. The restatement matches the task; no misread. One open bug: M1, the TW0001 reference callout and the file-name how-to still prescribe `#pragma warning disable TW0001`. Counts: bug 1 open, suggestion 0, nit 0. Disposition is not written; the fix pass is still open. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`.

### Fix pass 2 (review round 1)

- **M1 fixed.** `documentation/developer/reference/analyzers/file-name-rule-analyzer.md:14`: the Diagnostic ID callout no longer prescribes `#pragma warning disable TW0001`; it names `dotnet_diagnostic.TW0001.*` in `.editorconfig` or `<NoWarn>$(NoWarn);TW0001</NoWarn>` and links Suppressing Violations, which says a pragma does not work. `documentation/developer/how-to-guides/configure-file-name-analyzer.md:99`: the migration bullet now maps only `dotnet_diagnostic.TWA001.*` to `dotnet_diagnostic.TW0001.*`, and a new bullet says a `#pragma warning disable TWA001` is deleted, not replaced by a TW0001 pragma, and points at `.editorconfig` / `<NoWarn>`. No other non-kanban page instructs the TW0001 pragma.

### Review round 2

Effort 1, roster general. Re-reviewed the fix delta since round 1 (`4b28f42`), not the whole branch. The `## Goal (implementer restatement)` still matches the task checklist; no misread. M1 is fixed: the callout and the how-to no longer prescribe `#pragma warning disable TW0001`, and `FileNameRuleAnalyzer` still reports at offset 0. No new findings. Final counts: bug 0 open / 1 fixed, suggestion 0, nit 0. Disposition: clean. Paths: `review/review-framework.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`. Build, test, and audit were not re-run; the fix-pass record (markdown only, `./bin/dev build` pass) covers this delta.

## Refactor proposal

TW0001 and TW0007 `excluded_files` cannot list more than one entry from an `.editorconfig` file: the compiler cuts the value at the first `;`, and 055-004 made a comma a literal part of a name. A follow-up task should accept `,` as the separator, as `exclude_paths`, `allowed_prefixes` and `exempt_methods` already do, and add a test that parses a real `.editorconfig` with `AnalyzerConfig.Parse`. The current tests feed option dictionaries straight to the analyzer and skip the parser, which is why this went unnoticed. That changes analyzer behavior, so it is out of scope here. The repo's root `.editorconfig` TW0001 `excluded_files` line has the same truncation. No project here loads TW0001 under that file (the smoke console has its own `root = true`), so it has no effect and is left as is.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9b2de219-6632-4388-8c1d-daa446207476, max-turns 500, Done — 2026-12-15T21:28:27Z
- Review oracle: general (grok), session 01a27b9c-3bd1-70a2-809d-73fd20834630, GANDA_SESSION 887681, effort 2, turn cap 120. Round 1, M1 open. 2026-12-16
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a27b9c-3bd1-70a2-809d-73fd20834630, max-turns 120, artifacts general.md, merged.md — 2026-12-15T21:37:00Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session d72c9a87-8dc3-4be4-9d7c-9ceceefa6adb, max-turns 500, Done — 2026-12-15T21:37:48Z
- Review oracle: review-2 by reviewer-grok (grok, vendor xai, model grok-4.7), session 01a27ba4-5c0a-7501-be03-b90b3c30d125, GANDA_SESSION 887681, effort 1, turn cap 80. Round 2, M1 fixed, disposition clean. 2026-12-16

## Review

- Round 1: Blocked — open M1
- Round 2: Done
