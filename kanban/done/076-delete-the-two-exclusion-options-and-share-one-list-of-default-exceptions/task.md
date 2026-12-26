# Delete the two exclusion options, and share one list of default exceptions

## Description

The options `excluded_files` and `exclude_paths` repeat what an `.editorconfig` section already does, and the audit does not count the first. The default exception lists are copies, and half of their entries have no effect.

## Depends on

- 065
- 067

## Decisions

Steven decided on 2026-12-26:

- The `excluded_files` option of TW0001 and TW0007 is deleted. The 26 sections that use it change in the same package update.
- TW0007 no longer skips `*.razor.cs`, unless the work turns up a reason for it.

## Checklist

- [x] **RR-filerules-01:** `excluded_files` repeats what a `severity = none` section does, and escapes the suppression audit.
  - Where: `source/timewarp-source-generators/file-name-rule-analyzer.cs:124-137`; `source/timewarp-source-generators/global-usings-rule-analyzer.cs:18-19,33,128-138`; `source/timewarp-source-generators/source-path-matching.cs:15-17,88-100`.
  - Fix: delete the option from both rules, with `SplitExcludedFiles`, both `GetConfiguredExceptions` methods and the tests that pin it. The smoke console and the guides change to a `severity = none` section. - The default names left after RR-filerules-03 are all suffixes, so `MatchesFileName` becomes an `EndsWith` check. - The 26 consumer sections change to `severity = none` in the same package bump. The suppression baselines in those three repositories then rise by hand, once.
  - Note: `severity = none` in a section does the same job and is counted by the audit
- [x] **RR-filerules-02:** `TWA0038.exclude_paths` has no consumer and carries its own glob engine.
  - Where: `source/timewarp-source-generators/file-length-analyzer.cs:14,35-36,78-79`; `source/timewarp-source-generators/source-file-ownership.cs:17-18,36,67-115`.
  - Fix: delete the key, `MatchesAnyGlob`, `GlobToRegex`, `MatchTimeout`, the glob test and the glob half of the helper test (`tests/timewarp-source-generators-analyzer-tests/file-length-analyzer-tests.cs:225-241,260-264`), the `exclude_paths` map in `tests/timewarp-source-generators-analyzer-tests/analyzer-config-scope-tests.cs:70`, and the documentation lines.
  - Note: The glob engine exists for one key. "No consumer" is a text search of this machine's checkouts
- [x] **RR-filerules-03:** Default exception lists are copies; 13 of 25 entries have no effect.
  The two default exception lists hold 25 entries, and 13 have no effect: five can never match because the name does not end
  in `.cs`, four differ from another entry only in case, and four are covered by a wider pattern. The same six suffixes
  remain in each rule: `*.g.cs`, `*.generated.cs`, `*.designer.cs`, `*.razor.cs`, `*AssemblyInfo.cs` and
  `*.AssemblyAttributes.cs`.

  - **Fix:** keep one shared list of those six for both rules, with one table test run through both. Do not drop the
    `.g`, `.generated` and `.designer` suffixes from TW0007.
  - **Owner:** whether TW0007 keeps `*.razor.cs` is decided above.
  - **Why the correction:** the boundary text called those three suffixes redundant in TW0007, because Roslyn already skips
    generated files. A consumer can turn that off with `generated_code = false`.
  - **Dissent settled:** round 1 said Roslyn does not treat a `*.g.cs` name as generated. Round 2 corrected that: it does by
    default, but the setting overrides it. The remedy is the same.
- [x] **RR-filerules-05:** The two path helpers call each other.
  - Where: `source/timewarp-source-generators/source-file-ownership.cs:41-50,65,118-137,141,153-154`; `source/timewarp-source-generators/source-path-matching.cs:37,41,55,72`.
  - Fix: move `Roots`, `ReadRoots`, `ReadDirectory`, `Normalize` and the two project-root keys into `SourcePathMatching`. `SourceFileOwnership` then holds only the three ownership rules and depends one way. Correct the two descriptions in the same change.
  - Note: The two helpers call each other (`source-path-matching.cs:41`, `source-file-ownership.cs:65`). No diagnostic changes

## Notes from the review

- Order inside the task: delete both options first, then share the list and untangle the two path helpers.
- Keep all six working suffixes in both rules, apart from `*.razor.cs` in TW0007 as decided above.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T15 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
