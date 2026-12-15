# Round 3 — merged findings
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
- File: documentation/releases.md:19
- Description: Opportunity, re-verified fixed on the round 3 delta. The beta.23 bullets still name each rule's own folder list. TW0001 and TW0007 skip `obj/`, `bin/`, and `artifacts/generated/`, case-insensitive (`source-path-matching.cs:30`, `OrdinalIgnoreCase` at `:42`). TWA0038, TWA0053, and TWA0054 skip `obj/` and `goldens/`, case-sensitive (`source-file-ownership.cs:38`, `StringComparison.Ordinal` at `:65`). A relative `bin/` or `artifacts/generated/` path is not described as an ownership skip. Merge `0185040` restored the sibling TWA0055 and Packaging sections and left these bullets as they were in `91c7b5d`.
- Suggestion: None. The requested rewrite is still in place.
- Source: general
- Disposition notes: fixed in `91c7b5d`; round 2 confirmed it; round 3 confirmed the merge kept it.

### M2 — Severity: nit — Status: fixed
- File: source/timewarp-source-generators/file-name-rule-analyzer.cs:133
- Description: Opportunity, re-verified fixed. The file is unchanged since round 2. It still ends with a newline (`7d 0a` from `tail -c 12 source/timewarp-source-generators/file-name-rule-analyzer.cs | od -An -tx1`).
- Suggestion: None.
- Source: general
- Disposition notes: fixed in `91c7b5d`; round 3 confirmed the trailing newline is still present.

## Duplicates / conflicts

- One reviewer. Prior IDs M1 and M2 carried forward. No new findings.

## Evidence

No screenshots were listed in the review prompt, and this task folder has no `evidence/` files. None were viewed.
