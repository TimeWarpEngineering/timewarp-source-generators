# Round 3 — merged findings
**Date:** 2026-12-03
**Sources:** general
**Scope:** fix delta `1601969..7b31064`

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Resolved prior

- M1 (bug): fixed in `1601969`. Verified in round 2.
- M2 (nit): fixed in `1601969`. Verified in round 2.

## Issues

### M3 — Severity: suggestion — Status: fixed
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:96
- Description: (round 2) A block comment at the start of a line with code after it was treated as a full line and lost the line's indent. Two block comments on one line claimed the same whitespace.
- Source: general
- Disposition notes: Fixed in `7b31064`. `Classify` checks for code and other comments on the comment's start line and end line. A comment with code after it and none before keeps the indent and takes the spaces before the code (`/* legacy */ return 0;` → `return 0;`). On a line with no code, the first comment takes the indent, a later comment takes the gap in front of it, and only the last takes the line break, so the spans do not overlap. Traced by hand for `/* a */ /* b */`, `/* c */ /* d */ return 0;`, `/* a */ // b`, and a multi-line `/* … */` followed by code. Exact-output tests `LeadingBlockComment_Should_KeepTheIndent` and `FixAllDocument_Should_RemoveTwoBlockCommentsOnOneLine` lock the two shapes from the finding.

### M4 — Severity: bug — Status: open
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:123
- Description: When there is code on both sides of the comment, the fix always removes the whitespace in front of it. With no whitespace after the comment, the two tokens end up touching and C# reads them as one token: `int /*unused*/x;` → `intx;` (does not compile), `return /*cast*/value;` → `returnvalue;`, `new /*List*/Foo()` → `newFoo()`. The trailing trivia of the first token is `" "` then the comment, the second token has no leading trivia, and `AddPrecedingWhitespace` removes the only separator. A solution-wide fix-all can break the build in files the developer did not open. The round-1 fix added this branch and this delta rewrote it, so the defect is on this branch and not on master.
- Suggestion: When there is code on both sides, keep one separator. Remove the front whitespace only when whitespace follows the comment. When neither side has whitespace (`a/*c*/b`), replace the comment with one space. Add exact-output tests for `int /*unused*/x;` → `int x;` and `int/*unused*/x;` → `int x;`.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- None. One reviewer.

## Verified, no finding

- `HasCode` skips other comments on the line, so a comment line holding only comments counts as a line with no code. Positions inside the comment being removed are outside the range scanned.
- `CommentSpans` uses `DescendantTrivia` without descending into structured trivia, so `///` content does not look like another comment. Doc comments that end in a line break return early, before `Classify`.
- A comment can be left beside a removed one only when it matches an allowed prefix, and only `//` comments can match. With a custom prefix, `  /* a */ // keep` becomes ` // keep`, so the line's indent shrinks to one space. That is a small cosmetic change on a rare shape, and it is not raised.
- The goal restatement and the "Done when" line were widened to the M3 shapes. That is not a misread of the task.
- `## Results` covers this delta: build with 0 warnings, 91 analyzer tests passed (89 plus 2 new), and the audit passed. No gate was re-run in this review, and no targeted command was run. M4 was traced by reading the trivia layout.

## Evidence

- No screenshots were listed for this review.
