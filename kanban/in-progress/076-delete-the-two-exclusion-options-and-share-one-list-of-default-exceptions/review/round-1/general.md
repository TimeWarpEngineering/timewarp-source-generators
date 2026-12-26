# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 828b8c9a9bcfb49fd68dfddc833fd18eb8d34cd0..f4bb241bf7fde6f534f7f019ad64d9d231867a79
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/reference/analyzers/file-length-analyzer.md:34

Opportunity (documentation drift). The guide says "To skip a folder, add a section" and shows `[tools/dev-cli/vendored/**/*.cs]`, but that section does not match files directly inside `vendored/`. Trigger (produced): a consumer copies the example and has `tools/dev-cli/vendored/a.cs`. Impact: TWA0038 still reports that file, while the deleted `exclude_paths = tools/dev-cli/vendored/**` example skipped it. Targeted command: `dotnet run check.cs` in a temp folder, calling Roslyn's AnalyzerConfigSet on both globs, to check this one suspected mismatch. `vendored/**/*.cs` matched `vendored/x/a.cs` and `vendored/x/y/a.cs` but not `vendored/a.cs`; `vendored/**.cs` matched all three. Fix: use `[tools/dev-cli/vendored/**.cs]`, the form the TW0001 and TWA0053 guides already use. Recurrence: optional; a test could parse the documented section with AnalyzerConfigSet, as ParseEditorConfigOption in the test driver does for options.

### M2 — Severity: suggestion — Status: open

- Location: documentation/releases.md:5

Opportunity (documentation drift). The 1.0.0-beta.24 section does not mention this breaking change. That version is not historical: source/Directory.Build.props:32 is at beta.24, there is no v1.0.0-beta.24 tag, and tasks 065, 070, 073 and 074 each added their notes there. Trigger (produced): a repository bumps to beta.24 with `dotnet_diagnostic.TW0007.excluded_files` still set. Impact: the key is ignored without any message, and TW0007 starts reporting the files it covered. TW0007 also starts reporting usings in `*.razor.cs` files. On this machine's master checkouts the key is in timewarp-ganda (17 sections), timewarp-architecture (6), timewarp-jaribu (3) and timewarp-dev-tools-app (6); the last is a fourth repository that work.md does not count. Fix: add a beta.24 paragraph for task 076 saying that `excluded_files` (TW0001, TW0007) and `exclude_paths` (TWA0038) are deleted and now ignored, that a file-specific section with `severity = none` replaces them and raises the suppression baseline, and that TW0007 now checks `*.razor.cs`. Also add timewarp-dev-tools-app to the migration note in work.md. Recurrence: none proposed; whether a change needs a release note is a judgment call.

## Reviewer notes

I read the whole diff, the resulting SourcePathMatching and SourceFileOwnership files, the test driver, the guides, the release notes and the recorded results.

Correctness: the six shared suffixes keep the effective behavior of the old lists. EndsWith with OrdinalIgnoreCase covers the case variants, and the removed entries were redundant or could never match a .cs name. TW0001 passes skipRazor true and TW0007 passes false, as Steven decided. ReadRoots, ReadDirectory, Normalize and the root keys moved without a logic change. SourceFileOwnership now calls SourcePathMatching and nothing calls back. Moving NuGetPackageRootKey as well as the two project-root keys goes slightly past the card's wording, but the one-way dependency needs it and work.md says so.

Deletions: a repository search finds no source, test or guide reference to the deleted options and helpers. The remaining mentions are in older release notes and spike measurements.

Tests: the removed cases pinned only the deleted options. The shared suffix table runs through both rules, includes a near miss (Widget.g.extra.cs), and models generated_code = false for TW0007 so Roslyn's own generated-file skip cannot hide a missing suffix. The smoke console keeps TW0001 at error and turns it off for PascalCaseTest.cs in its own section. The baseline entry of 1 for that section is the audit visibility the task asked for, not a silenced check.

Record: the results cover the build, all 161 cases, each changed test file and the audit. The restatement matches the task.

Conclusion: no code defects. Two documentation suggestions are open, M1 and M2.
