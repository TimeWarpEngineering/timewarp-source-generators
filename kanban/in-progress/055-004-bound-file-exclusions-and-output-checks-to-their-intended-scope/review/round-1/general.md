# Round 1 — general
**Date:** 2026-12-15
**Scope reviewed:** branch `task/055-004-bound-file-exclusions-and-output-checks-to-their` vs merge-base `e57f9f0` (`master...HEAD`). Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

TW0001 and TW0007 now share `SourcePathMatching`: `*` is the only basename wildcard, `;` is the only list separator, and output segments are tested only below the deepest known `ProjectDir` or `RepositoryRoot`. Ownership keeps its own `obj`/`goldens` list and the same root cut. The package-scope matrix leaves TWA0004, TW0001, TW0007, TWA0023, and TWA0055 ungated. The restatement matches the child task and T5/T9. The recorded `./bin/dev build` and the analyzer console (Passed 132, Failed 0) cover this change; those gates were not re-run. Two open issues: the beta.23 release note assigns every folder to every rule, and the rewritten TW0001 file has no final newline.

## Issues

### Issue 1 — Severity: suggestion
- File: documentation/releases.md:8
- Description: Opportunity. Documentation drift. Trigger: the beta.23 bullets at `documentation/releases.md:8` and `:9`. Impact: the note says TW0001, TW0007, TWA0038, TWA0053, and TWA0054 all check `obj/`, `bin/`, `goldens/`, and `artifacts/generated/`, and that TWA0038 already skipped a relative `bin/` or `artifacts/generated/` path. The matchers do not. `SourcePathMatching.NamingRuleOutputSegments` (`source/timewarp-source-generators/source-path-matching.cs:30`) is `obj`, `bin`, and `artifacts/generated`, case-insensitive, for TW0001 and TW0007. `SourceFileOwnership.OutputSegments` (`source/timewarp-source-generators/source-file-ownership.cs:38`) is `obj` and `goldens`, ordinal, for TWA0038, TWA0053, and TWA0054. A relative `bin/` path is not an ownership skip. The reference pages and `AnalyzerReleases.Unshipped.md` already name the two lists.
- Suggestion: Rewrite those two bullets so each rule is named with its own folder list. Leave the matchers as they are. Recurrence: the lists already live in the Design regions of `source-path-matching.cs` and `source-file-ownership.cs`; the release note should quote those lists.
- Status: open

### Issue 2 — Severity: nit
- File: source/timewarp-source-generators/file-name-rule-analyzer.cs:133
- Description: Opportunity. Trigger: the CRLF-to-LF rewrite of `file-name-rule-analyzer.cs` ends at `}` and the last byte is not a newline. Confirmed with one targeted read, `python3 -c` over that file's last byte, because the diff marker said "No newline at end of file" and `.editorconfig` requires one. That command is not a build, a test run, or an audit. Impact: `.editorconfig:25` sets `insert_final_newline = true` for `[*]`. The file this change rewrote no longer satisfies that rule. The same block's `end_of_line = lf` is why the file was rewritten.
- Suggestion: End the file with a newline. Recurrence: the existing editorconfig setting.
- Status: open
