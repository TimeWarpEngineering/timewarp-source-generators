# Round 1 — merged findings
**Date:** 2026-12-15
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues

### M1 — Severity: suggestion — Status: fixed
- File: documentation/releases.md:8
- Description: Opportunity. Documentation drift. Trigger: the beta.23 bullets at `documentation/releases.md:8` and `:9`. Impact: the note says TW0001, TW0007, TWA0038, TWA0053, and TWA0054 all check `obj/`, `bin/`, `goldens/`, and `artifacts/generated/`, and that TWA0038 already skipped a relative `bin/` or `artifacts/generated/` path. The matchers do not. `SourcePathMatching.NamingRuleOutputSegments` (`source/timewarp-source-generators/source-path-matching.cs:30`) is `obj`, `bin`, and `artifacts/generated`, case-insensitive, for TW0001 and TW0007. `SourceFileOwnership.OutputSegments` (`source/timewarp-source-generators/source-file-ownership.cs:38`) is `obj` and `goldens`, ordinal, for TWA0038, TWA0053, and TWA0054. A relative `bin/` path is not an ownership skip. The reference pages and `AnalyzerReleases.Unshipped.md` already name the two lists.
- Suggestion: Rewrite those two bullets so each rule is named with its own folder list. Leave the matchers as they are. Recurrence: the lists already live in the Design regions of `source-path-matching.cs` and `source-file-ownership.cs`; the release note should quote those lists.
- Source: general
- Disposition notes: fixed in fix pass 2; `documentation/releases.md` beta.23 bullets list TW0001/TW0007 and TWA0038/53/54 folders separately.

### M2 — Severity: nit — Status: fixed
- File: source/timewarp-source-generators/file-name-rule-analyzer.cs:133
- Description: Opportunity. Trigger: the CRLF-to-LF rewrite of `file-name-rule-analyzer.cs` ends at `}` and the last byte is not a newline. Confirmed with one targeted read, `python3 -c` over that file's last byte, because the diff marker said "No newline at end of file" and `.editorconfig` requires one. That command is not a build, a test run, or an audit. Impact: `.editorconfig:25` sets `insert_final_newline = true` for `[*]`. The file this change rewrote no longer satisfies that rule. The same block's `end_of_line = lf` is why the file was rewritten.
- Suggestion: End the file with a newline. Recurrence: the existing editorconfig setting.
- Source: general
- Disposition notes: fixed in fix pass 2; the file now ends with a newline.

## Duplicates / conflicts

- One reviewer. Nothing to collapse.

## Evidence

No screenshots were listed in the review prompt, and this task folder has no `evidence/` files. None were viewed.
