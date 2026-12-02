# Round 4 — merged findings
**Date:** 2026-12-03
**Sources:** general
**Scope:** fix delta `7b31064..50de3ce`

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Resolved prior

- M1 (bug): fixed in `1601969`. Verified in round 2.
- M2 (nit): fixed in `1601969`. Verified in round 2.
- M3 (suggestion): fixed in `7b31064`. Verified in round 3.

## Issues

### M4 — Severity: bug — Status: fixed
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:131
- Description: (round 3) With code on both sides of a comment, the fix removed the only whitespace between the two tokens: `int /*unused*/x;` → `intx;`.
- Source: general
- Disposition notes: Fixed in `50de3ce`. With code on both sides, the whitespace in front goes only when whitespace follows the comment (`HasSeparatorAfter`). When neither side has whitespace, the comment is replaced with `SyntaxFactory.Space`. Traced for `int /*unused*/x;`, `int/*unused*/x;`, `int /*unused*/ x;`, and the fix-all shapes `int /*a*/ /*b*/x;` and `int/*a*/ /*b*/x;`, which all become `int x;`. `InlineComment_Should_KeepOneSpace` locks the exact output for the three single-comment rows.

No new findings.

## Duplicates / conflicts

- None. One reviewer.

## Verified, no finding

- The branches for full lines, leading comments, and trailing comments (`!codeBefore`, `!codeAfter`) are unchanged in behavior. Only the case with code on both sides is new.
- The `Space` replacement applies only to the diagnosed comment (`original.SpanStart == start`). Whitespace in the removal list is still deleted.
- The doc page, the provider's Design region and `<summary>`, the goal restatement, the "Done when" line, the checklist, and `### How to validate` all describe the same rule. Widening the goal to the M4 shape is not a misread of the task.
- `int /*a*//*b*/x;` becomes `int  x;` under document fix-all. It compiles, and the shape is rare. It is cosmetic and not raised (see `general.md`).
- `## Results` covers this delta: build 0 warnings, 92 analyzer tests passed, audit pass. No gate or targeted command was run in this review.

## Evidence

- No screenshots were listed for this review.
