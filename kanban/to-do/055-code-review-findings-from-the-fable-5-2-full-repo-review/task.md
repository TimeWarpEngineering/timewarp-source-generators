# Code review findings from the Fable 5.2 full-repo review

## Description

A full read of the repository at master `97045fc` by Claude Fable 5.2: the analyzer project,
the code-fix project, both test projects, the dev CLI, the build props, and the CI workflow.
This task holds the findings. Each finding marked **confirmed** was reproduced by running the
built analyzers and code fixes against a snippet. The rest are from reading the code.

Fix the findings in the checklist. A finding may be closed as "by design" with one sentence
in `## Results` when the current behavior is what we want; in that case fix the Design region
or the reference doc so it says so.

## Findings

### A. Wrong results

**A1. TWA0055 code fix writes `ref readonly` on an argument, which does not compile (confirmed).**
`source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:132-144`.
For `override void M(ref readonly int x, in int y, out int z)` the fix inserts
`base.M(ref readonly x, in y, out z);`, which is CS1525. `ref readonly` is a parameter
modifier only. The argument is `in x` (or `ref x`). The Design region says "ref readonly
stay on the arguments", and no test covers it.

**A2. TWA0023 reports the `this` parameter of an extension method (confirmed).**
`type-stem-identifier-analyzer.cs:221`. `IParameterSymbol.IsThis` is true only for the hidden
instance `this`. It is false for `static void Use(this HttpClient c)`, so `c` is reported.
The Design region and the reference doc both list "extension this" as out. A C# 14
`extension(HttpClient c) { }` receiver is reported too. No test covers either.

**A3. TWA0023 does not check lambda or local-function parameters (confirmed).**
`type-stem-identifier-analyzer.cs:104`. `RegisterSymbolAction(SymbolKind.Parameter)` does not
fire for parameters of lambdas and local functions. `(HttpClient c) => 1` and
`int L(HttpClient d) => 1` produce nothing. The Design region ("parameters (methods, ctors,
primary ctors, lambdas)", "Catch and lambda parameters are in") and the reference doc say
they are checked. Either add a `SyntaxKind.Parameter` node action for those two owners, or
correct the docs.

**A4. TWA0023 reports a partial method's parameter twice (confirmed).**
`partial void M(HttpClient c); partial void M(HttpClient c) {}` gives two diagnostics, one per
part. Skip the implementation part (`method.PartialDefinitionPart is not null`).

**A5. A user glob with a regex metacharacter crashes TW0007 and TW0001 (confirmed for TW0007).**
`global-usings-rule-analyzer.cs:163-167` and `file-name-rule-analyzer.cs:154-160` build a regex
with `Replace(".", "\\.").Replace("*", ".*")` and escape nothing else.
`dotnet_diagnostic.TW0007.excluded_files = legacy(*.cs` gives AD0001 with
`RegexParseException`. In TW0001 the same code runs inside a generator, so it becomes a
generator failure. `SourceFileOwnership.GlobToRegex` already escapes correctly; use it.

**A6. TWA0004, TW0007, and TWA0023 report files the consuming repo does not own (confirmed).**
A tree at `~/.nuget/packages/foo/1.0.0/contentFiles/cs/any/x.cs` gets TWA0004, TW0007, and
TWA0023. TWA0038 and TWA0053 call `SourceFileOwnership.IsOwned` and stay quiet. This is the
same defect task 040 fixed for TWA0038. TWA0055 and TW0001 have the same gap by reading.

**A7. TWA0055 counts `base.M().ConfigureAwait(false);` as a consumed call (confirmed).**
`override-calls-base-analyzer.cs:197-207`. `IsBareCall` looks only at the invocation's parent
statement. With `.ConfigureAwait(false)` on the end the parent is a member access, so the
discarded task passes as a base call. Walk up through member access and invocation to the
statement before deciding.

**A8. `Directory.Build.props` emits an empty `CommitDate` assembly attribute (confirmed).**
`Directory.Build.props:57-73`. The target writes `$(LastCommitDate)`, but the Exec output goes
to `CommitDate`. The built `AssemblyInfo.cs` has
`AssemblyMetadataAttribute("CommitDate", "")` and a second, correct one from
TimeWarp.Build.Tasks. The target also runs `git` and `pwsh` for every project on every build.
Delete the target and `convert-timestamp.ps1`; the package already does this job.

### B. Rule gaps and noise

**B1. TWA0054 reports ordinary numbers as dates (confirmed).** Inside a Design region,
`until 500 ms`, `from 100 to 200`, `Before 1024 bytes`, `(256)`, `HTTP (404)`,
`RFC from 7231`, and `as of 100` are each reported. The Design region accepts `(256)` as
known. The phrases are shared with ganda source-comments, so a change belongs there first;
record the decision here. One narrowing: after a keyword, a bare number followed by a
letter-word (`ms`, `bytes`, `to`) is not an id.

**B2. A `#region Design` around a whole type turns TWA0053 off for that type (confirmed).**
`comment-region-analyzer.cs:133-141`. Any enclosing context region counts, so wrapping a class
in `#region Design` allows every comment in it. Count a comment as inside only when the
region holds no tokens.

**B3. An empty `#region Purpose` satisfies TWA0004 (confirmed).** `#region Purpose` followed
directly by `#endregion` is clean. The rule's message asks for at least one `//` line.

**B4. `# region Purpose` (space after `#`) is not seen as a Purpose region (confirmed).**
Both `RegionName` helpers search for the literal `#region`. The helper is duplicated in
`purpose-region-analyzer.cs:71` and `comment-region-analyzer.cs:153`. Keep one, and read the
name from the directive's syntax, not its text.

**B5. The opt-out attributes match by name suffix (confirmed).**
`type-stem-identifier-analyzer.cs:286` and `override-calls-base-analyzer.cs:116` accept any
attribute whose name ends with `TypeStemIdentifierAttribute` / `OmitsBaseCallAttribute`, so
`[NotATypeStemIdentifier("x")]` opts out. Drop the `EndsWith` branch.

**B6. TW0007 `excluded_files` splits on `;` only (confirmed).** `exclude_paths`,
`allowed_prefixes`, and `exempt_methods` split on `;` and `,`.
`excluded_files = foo.cs,widget.cs` silently matches nothing. TW0001 has the same split.

**B7. Three different "build output" tests.** `SourceFileOwnership.IsBuildOutput` matches
`obj/` and `goldens/`, case-sensitive, relative paths included. TW0001 and TW0007 match
`/obj/`, `/bin/`, `/artifacts/generated/`, case-insensitive, and miss a relative `obj/x.cs`
(confirmed). `IsBuildOutputOrGeneratedPath` and `IsFileExcepted` are copied verbatim between
`file-name-rule-analyzer.cs` and `global-usings-rule-analyzer.cs`. Move all of it into
`SourceFileOwnership`; that also closes A5 and A6.

**B8. `[Microsoft.CodeAnalysis.Embedded]` in the generated attribute is not `global::`-qualified.**
`omits-base-call-attribute-generator.cs:26`. The source sits in namespace
`TimeWarp.SourceGenerators`, so a consumer namespace `TimeWarp.Microsoft` or
`TimeWarp.SourceGenerators.Microsoft` breaks the generated file. Use `global::` on all three
type names.

### C. Structure and performance

**C1. TW0001 is an incremental generator, not an analyzer.** `file-name-rule-analyzer.cs:3-61`.
The pipeline is `CompilationProvider.Combine(AnalyzerConfigOptionsProvider).SelectMany(trees)`.
The compilation changes on every edit, and `(SyntaxTree, provider)` tuples do not compare
equal across runs, so every tree is re-checked on every keystroke and nothing is cached. It
also needs the `RS2001` suppression, cannot use `GeneratedCodeAnalysisFlags`, and reports at
span 0 so a `#pragma` cannot reach it. A `DiagnosticAnalyzer` with `RegisterSyntaxTreeAction`
(the shape of TWA0038) fixes all four. The default exception list also carries names that can
never match a `.cs` tree (`Directory.Build.props`, `AnalyzerReleases.Shipped.md`, and others).

**C2. TW0007 does per-using work that is per-tree.** For every `using` directive it reads the
tree text, reads two options, allocates the exception array, and runs ten or more
`Regex.IsMatch` calls with freshly built patterns. Decide per tree once: register a
syntax-tree action and walk the compilation-unit and namespace usings from there.

**C3. TWA0004 walks every node to find a directive.**
`purpose-region-analyzer.cs:52-55` uses `DescendantNodes(descendIntoTrivia: true)`. Use
`root.GetFirstDirective()` and `GetNextDirective()`.

**C4. This repo's own sources do not follow its rules.** `file-name-rule-analyzer.cs` and
`source/timewarp-source-generators/global-usings.cs` have no Purpose region, and
`file-name-rule-analyzer.cs`, `dev.cs`, and `test-command.cs` have comments outside the
regions. `[ganda.audit]` documents why the published package is not referenced. An
`OutputItemType="Analyzer"` project reference, as the test console already uses, would
apply the rules without the package. TWA0053 as written reports every `///` comment, and
this repo's public API is documented with `///` throughout, so the repo needs a decision on
doc comments before it can turn TWA0053 on for itself.

**C5. Public analyzer types are inconsistent.** `GlobalUsingsRuleAnalyzer`,
`FileNameRuleAnalyzer`, `FileLengthAnalyzer`, and `PurposeRegionAnalyzer` are not `sealed`;
the first two have no XML docs.

### D. Code-fix and tooling details

**D1. TWA0055 fix indents with spaces in a tab-indented file (confirmed).**
`LineIndent` counts spaces only, so the inserted `base.M();` lands at two spaces under a
tab-indented brace. Copy the indent text of the brace line.

**D2. TWA0055 fix drops comments when it rewrites a single-line block (confirmed).**
`{ int q = 1; /* keep */ }` loses the comment. The Design region records this. Listed so the
decision is visible; no change needed unless we want it.

**D3. `verify-samples` prints success and checks nothing.**
`tools/dev-cli/endpoints/verify-samples-command.cs`. Remove the command or make it fail with
"not implemented".

**D4. `workflow --mode` treats an unknown value as `pr`.** `workflow-command.cs:100-105`.
`--mode relase` runs a PR build and exits 0. Refuse an unknown mode.

**D5. A NuGet search failure reads as "not published".** `workflow-command.cs:212-216`. A null
search result passes the check. `--skip-duplicate` then makes the push exit 0, and the command
prints "Published" for a version that was already there.

**D6. The release job passes the API key on the command line.** `workflow.yml:85`,
`--api-key $apiKey`. Read it from the environment in `WorkflowCommand`.

**D7. Stale files.** `build-nugets.ps1` packs to `bin/Packages` and predates
`GeneratePackageOnBuild`. The readme badge points at `release-build.yml`; the workflow is
`workflow.yml`. `tools/dev-cli/source/Directory.Build.props` carries package metadata for a
project that does not exist. `MSBuildLoggerVerbosity` in the test console csproj is not an
MSBuild property. `test-command.cs` Design still says "the TW0007 analyzer-tests console".
`file-name-rule-analyzer.cs` and both `global-usings.cs` files lack a final newline.

**D8. The test runner prints only `exception.Message` on failure.** `program.cs:53`. A
`NullReferenceException` inside a test gives no stack. Print `exception.ToString()`.

### Reviewed and found sound

- `CommentDating` scanning: bounds, keyword matching, and the `from … until …` join.
- `SourceFileOwnership.Normalize`, `GlobToRegex`, and the degrade rules when a key is absent.
- TWA0055 symbol matching through generic bases and intermediate overrides, the
  `System.Object` exclusion, and the `exempt_methods` key.
- The TWA0053 code fix's whitespace handling, as far as the existing tests exercise it.
- Packaging: the code-fix DLL beside the analyzer, the `build`/`buildTransitive` props, and
  the net11.0 target decision.
- CI: path filters, the PR classifier, and the trusted-publishing fallback.

## Checklist

- [ ] A1 `ref readonly` argument in the TWA0055 fix, with a test that compiles the fixed text
- [ ] A2 extension `this` and extension-block receiver skipped, with tests
- [ ] A3 lambda and local-function parameters checked, or docs corrected, with tests
- [ ] A4 partial method parameter reported once, with a test
- [ ] A5 glob metacharacters escaped in TW0001 and TW0007, with a test
- [ ] A6 ownership test applied to TWA0004, TW0007, TWA0023, TWA0055, TW0001, with tests
- [ ] A7 `base.M().ConfigureAwait(false);` still reported, with a test
- [ ] A8 `SetAssemblyMetaData` target and `convert-timestamp.ps1` removed
- [ ] B1 decision recorded on TWA0054 number false positives
- [ ] B2 a Design region around declarations does not exempt their comments
- [ ] B3 empty Purpose region reported
- [ ] B4 `# region` spelled with a space is recognized; one shared `RegionName`
- [ ] B5 opt-out attributes matched by exact name
- [ ] B6 `excluded_files` accepts `,` as well as `;`
- [ ] B7 one build-output and one glob implementation in `SourceFileOwnership`
- [ ] B8 `global::` in the generated attribute source
- [ ] C1 TW0001 becomes a `DiagnosticAnalyzer`; `RS2001` suppression removed
- [ ] C2 TW0007 decides per tree
- [ ] C3 TWA0004 uses the directive chain
- [ ] C4 decision recorded on dogfooding and on `///` under TWA0053
- [ ] C5 analyzer types sealed and documented
- [ ] D1 tab indent in the TWA0055 fix
- [ ] D3 to D8 tooling items
- [ ] `AnalyzerReleases` and the reference docs match the new behavior
- [ ] Version bumped

## Session

- Repository review: gpt-6.3-astra / 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15), [checkpoints](repo-review/state.md).

- Created: e409d22a-69d0-4096-9439-eb12aa239aa0 (2026-12-14)
- Review: Claude Fable 5.2, session e409d22a-69d0-4096-9439-eb12aa239aa0 (2026-12-15)

## Notes

- [Comprehensive review of 8c07230](repo-review/state.md) · [finding index](repo-review/findings.md); review only, separate from the implementation checklist.

How the confirmed findings were reproduced: a scratch console referenced both source projects
and `Microsoft.CodeAnalysis.CSharp.Workspaces` 5.12.0, compiled one snippet per finding with
`CompilationWithAnalyzers`, and printed the diagnostics. For the code fixes it applied the
first registered action in an `AdhocWorkspace` and compiled the result. The scratch project
was not kept. Each checklist item that says "with a test" should add the snippet named in the
finding to the analyzer-tests console.

A6 and B7 change which files get diagnostics, and C1 changes TW0001 from generator to
analyzer. Neither changes an id or an editorconfig key. The package is a beta.

Not run: `dev test` and `ganda repo audit`. The review did not change product code.
