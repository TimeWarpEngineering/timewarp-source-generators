# Round 3 — general
**Date:** 2026-12-15
**Scope reviewed:** Delta since round 2 (`77df0ae`): merge `0185040` of origin/master, and the kitchen notes after it. Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

Round 1 M1 and M2 stay fixed after the merge. The beta.23 note still gives TW0001 and TW0007 `obj/`, `bin/`, and `artifacts/generated/` (case-insensitive) and TWA0038, TWA0053, and TWA0054 `obj/` and `goldens/` (case-sensitive). Those sentences match `SourcePathMatching.NamingRuleOutputSegments` with `StringComparison.OrdinalIgnoreCase` (`source-path-matching.cs:30`, `:42`) and `SourceFileOwnership.OutputSegments` with `StringComparison.Ordinal` (`source-file-ownership.cs:38`, `:65`). Sibling TWA0055 and Packaging sections were restored around that section, and this task's bullets were not rewritten. `file-name-rule-analyzer.cs` was not in the merge delta and still ends with a newline (`7d 0a`). The merge kept this task's TW0001, TW0007, and TWA0038 unshipped rows, the comment-region ownership sentence (`comment-region-analyzer.md:48`), and the three test registrations in `program.cs`. `comment-region-analyzer.cs:86` still returns when `SourceFileOwnership.IsOwned` is false. Purpose, type-stem, and override analyzers still do not call that gate. The implementer restatement matches the original checklist and recommendations T5 and T9. The merge record covers the integrated tree (`./bin/dev build` pass; analyzer console Passed 165, Failed 0). Those gates were not re-run. No new issues.

## Issues

### Issue 1 — Severity: suggestion
- File: documentation/releases.md:19
- Description: Round 1 M1, re-verified fixed on the merge delta. Opportunity, still resolved. Trigger: a reader of beta.23 could again be told that every rule skips the same folders. The merged note names each list and case rule. `source-path-matching.cs:30` and `:42` are `obj`, `bin`, and `artifacts/generated`, case-insensitive. `source-file-ownership.cs:38` and `:65` are `obj` and `goldens`, ordinal. A relative `bin/` path is not described as an ownership skip. The diff against the pre-merge branch leaves these bullets unchanged and only restores the sibling sections around them.
- Suggestion: None. The requested rewrite is still in place.
- Status: fixed

### Issue 2 — Severity: nit
- File: source/timewarp-source-generators/file-name-rule-analyzer.cs:133
- Description: Round 1 M2, re-verified fixed. The file is not in the post-round-2 diff. Trailing bytes, from `tail -c 12 source/timewarp-source-generators/file-name-rule-analyzer.cs | od -An -tx1`, end in `7d 0a` (`}\n`). `.editorconfig` `insert_final_newline = true` still holds. The command re-checked the prior nit; it was not a hunt for a new bug.
- Suggestion: None.
- Status: fixed
