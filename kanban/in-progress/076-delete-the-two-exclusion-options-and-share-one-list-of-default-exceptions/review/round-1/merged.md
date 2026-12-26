# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 828b8c9a9bcfb49fd68dfddc833fd18eb8d34cd0..f4bb241bf7fde6f534f7f019ad64d9d231867a79
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/reference/analyzers/file-length-analyzer.md:34

Opportunity (documentation drift). The guide says "To skip a folder, add a section" and shows `[tools/dev-cli/vendored/**/*.cs]`, but that section does not match files directly inside `vendored/`. Trigger (produced): a consumer copies the example and has `tools/dev-cli/vendored/a.cs`. Impact: TWA0038 still reports that file, while the deleted `exclude_paths = tools/dev-cli/vendored/**` example skipped it. Targeted command: `dotnet run check.cs` in a temp folder, calling Roslyn's AnalyzerConfigSet on both globs, to check this one suspected mismatch. `vendored/**/*.cs` matched `vendored/x/a.cs` and `vendored/x/y/a.cs` but not `vendored/a.cs`; `vendored/**.cs` matched all three. Fix: use `[tools/dev-cli/vendored/**.cs]`, the form the TW0001 and TWA0053 guides already use. Recurrence: optional; a test could parse the documented section with AnalyzerConfigSet, as ParseEditorConfigOption in the test driver does for options.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/releases.md:5

Opportunity (documentation drift). The 1.0.0-beta.24 section does not mention this breaking change. That version is not historical: source/Directory.Build.props:32 is at beta.24, there is no v1.0.0-beta.24 tag, and tasks 065, 070, 073 and 074 each added their notes there. Trigger (produced): a repository bumps to beta.24 with `dotnet_diagnostic.TW0007.excluded_files` still set. Impact: the key is ignored without any message, and TW0007 starts reporting the files it covered. TW0007 also starts reporting usings in `*.razor.cs` files. On this machine's master checkouts the key is in timewarp-ganda (17 sections), timewarp-architecture (6), timewarp-jaribu (3) and timewarp-dev-tools-app (6); the last is a fourth repository that work.md does not count. Fix: add a beta.24 paragraph for task 076 saying that `excluded_files` (TW0001, TW0007) and `exclude_paths` (TWA0038) are deleted and now ignored, that a file-specific section with `severity = none` replaces them and raises the suppression baseline, and that TW0007 now checks `*.razor.cs`. Also add timewarp-dev-tools-app to the migration note in work.md. Recurrence: none proposed; whether a change needs a release note is a judgment call.

## Reviewer summary

I reviewed the full diff at f4bb241 against the task and the implementer's restatement. The code change is correct and complete, and the restatement matches the task, so I recorded no misread. Both exclusion options and their helpers are gone, TW0001 and TW0007 share one suffix list, only TW0001 exempts *.razor.cs, and the path helpers now depend one way.

Two documentation suggestions are open and need a fix pass. M1: the new TWA0038 folder example does not cover files directly inside the named folder. M2: the unreleased 1.0.0-beta.24 release notes say nothing about the deleted options or the new TW0007 Razor check.

I did not run the build, tests or audit. The recorded results cover them: a clean build, 161 passing cases, and 45 audit checks with no failures. I ran one targeted check, a small throwaway program in a temp folder that calls Roslyn's AnalyzerConfigSet, to confirm M1.

Follow-up for the package bump: a text search of this machine's master checkouts found the 26 known excluded_files sections in timewarp-ganda (17), timewarp-architecture (6) and timewarp-jaribu (3). It also found 6 in a fourth repository, timewarp-dev-tools-app, which the task does not count.

## Reviewer detail

fix pass needed for open findings M1, M2
