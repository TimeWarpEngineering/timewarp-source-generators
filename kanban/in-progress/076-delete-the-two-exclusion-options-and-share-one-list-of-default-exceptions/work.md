## Session

- Implementation by Codex, task 076, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:47:07Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 316bd076-1264-49dc-b702-ea0777f804ba, max-turns 120, artifacts verdict.json — 2026-12-26T18:48:58Z

## Goal (implementer restatement)

Delete the two exclusion options, and share one list of default exceptions.

- RR-filerules-01 — Delete `excluded_files` from TW0001 and TW0007, with `SplitExcludedFiles`, both `GetConfiguredExceptions` methods and the tests that pin it. The smoke console and the guides change to a `severity = none` section. `MatchesFileName` becomes an `EndsWith` check. The 26 consumer sections change in the same package bump and suppression baselines in those three repositories then rise by hand, once.
- RR-filerules-02 — Delete `TWA0038.exclude_paths`, `MatchesAnyGlob`, `GlobToRegex`, `MatchTimeout`, the glob test and the glob half of the helper test, the config scope map and the documentation lines.
- RR-filerules-03 — Keep one shared list of `*.g.cs`, `*.generated.cs`, `*.designer.cs`, `*.razor.cs`, `*AssemblyInfo.cs` and `*.AssemblyAttributes.cs`, with one table test run through both. TW0007 no longer skips `*.razor.cs`. Keep generated suffixes even with `generated_code = false`.
- RR-filerules-05 — Move `Roots`, `ReadRoots`, `ReadDirectory`, `Normalize` and the two project-root keys into `SourcePathMatching`. Keep only the three ownership rules in `SourceFileOwnership` and correct the two descriptions.
- Check each place against the review snapshot, change only what this card names and stop before a release.

## Review

- Round 1: Blocked — open M1, M2

## Notes

The reviewed options were still present. The smoke console now disables TW0001 only for PascalCaseTest.cs and records that one approved suppression. All three root keys move together so reading NuGetPackageRoot requires no reverse dependency. Historical release notes and measurements describe earlier versions.

The 26 sections in three consumer repositories must migrate to scoped severity settings and update their suppression baselines when those repositories bump the package. This walk stops before release and stays in the generator worktree.

## Results

TW0001, TW0007 and TWA0038 now rely on file-specific EditorConfig severity settings for custom exclusions. The naming rules share case-insensitive suffix checks. TW0007 checks Razor code-behind usings while TW0001 still allows component names. SourcePathMatching now reads and normalizes roots, leaving ownership decisions in SourceFileOwnership.

### Review

- Round 1 (effort 2, roster general) reviewed f4bb241. It found no code defects and no misread of the task. Two suggestions are open, so there is no disposition yet.
- M1: the TWA0038 guide's `[tools/dev-cli/vendored/**/*.cs]` section skips files directly inside `vendored/`.
- M2: the 1.0.0-beta.24 release notes do not mention the deleted options or the new TW0007 Razor check.

### How to validate

- Smoke — Run `./bin/dev build` with the console's TW0001 error setting and its PascalCaseTest.cs exception. Passed with zero errors and zero warnings.
- Expect — Only TW0001 exempts Razor code-behind. Both rules still skip generated suffixes with `generated_code = false`. The output-folder and package ownership cases retain their previous results.
- `./bin/dev --capabilities` lists no test files parameter. None of the changed tests has a standalone Jaribu guard. CI runs them as project tests. Locally, `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll` passed all 161 cases.
- `analyzer-config-scope-tests.cs` passed in the analyzer console.
- `comment-region-analyzer-tests.cs` passed in the analyzer console.
- `file-length-analyzer-tests.cs` passed in the analyzer console.
- `file-name-rule-analyzer-tests.cs` passed in the analyzer console.
- `file-scope-rule-tests.cs` passed in the analyzer console, including the shared suffix table.
- `global-usings-rule-analyzer-tests.cs` passed in the analyzer console.
- `package-scope-matrix-tests.cs` passed in the analyzer console.
- `source-path-matching-tests.cs` passed in the analyzer console.
- `PascalCaseTest.cs` compiled in the smoke console during the build.
- `ganda repo audit --fix` passed 45 checks with zero failures. Advisory warnings cover build-code-style and written-paths in the root EditorConfig and a prior review.
