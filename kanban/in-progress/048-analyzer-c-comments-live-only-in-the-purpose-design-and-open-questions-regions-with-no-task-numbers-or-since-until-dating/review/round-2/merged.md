# Round 2 — merged findings
**Date:** 2026-12-03
**Sources:** general
**Scope:** fix delta `9f6b3be..1601969`

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 1 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:69
- Description: (round 1) The remove-comment fix left a blank line, a trailing space, or a doubled member indent.
- Source: general
- Disposition notes: Fixed in `1601969`. `TriviaToRemove` takes the indent and the line break with a full-line comment, the spaces with a trailing comment, and only the indent with a `///` block. Exact-output tests cover each shape and a mixed document fix-all.

### M2 — Severity: nit — Status: fixed
- File: source/timewarp-source-generators/timewarp-source-generators.csproj:38
- Description: (round 1) The pack target hard-coded the code-fix DLL path.
- Source: general
- Disposition notes: Fixed in `1601969`. The path comes from `GetTargetPath` on the code-fix project, and an `Error` fires when that returns nothing. `## Session` records the DLL in the rebuilt nupkg.

### M3 — Severity: suggestion — Status: open
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:90
- Description: `IsFullLine` looks only at the text before the comment. `    /* legacy */ return x;` counts as full-line, so the fix removes the indent and the space after the comment (`AddFollowingLineBreak` takes whitespace even when no line break follows), and `return x;` ends up at column 0. The same rule lets two comments claim one span: on `  /* a */ /* b */`, the space between them is "following whitespace" for `a` and "preceding whitespace" for `b`, so BatchFixer gets overlapping edits.
- Suggestion: Count a comment as full-line only when the rest of the line after it is whitespace too. When code follows a comment at the start of a line, keep the indent and remove the comment and the whitespace after it (`    return x;`). Add an exact-output test for that shape, and a fix-all test with two block comments on one line.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- None. One reviewer.

## Verified, no finding

- Stacked full-line comments claim separate trivia spans (indent, comment, line break each), so document fix-all merges them.
- The code-fix project has no `TargetFrameworks` (plural), so `GetTargetPath` without `TargetFramework` returns its single output.
- The goal restatement was widened to the round-1 fixes. That is not a misread.
- `## Results` covers this delta: build, 89 analyzer tests (84 + 5 new cases), audit.

## Evidence

- No screenshots were listed for this review.
