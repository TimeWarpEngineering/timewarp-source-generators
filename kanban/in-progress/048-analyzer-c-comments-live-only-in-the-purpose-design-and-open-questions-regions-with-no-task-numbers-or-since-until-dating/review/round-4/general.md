# Round 4 — general
**Date:** 2026-12-03
**Scope reviewed:** fix delta `7b31064..50de3ce` (`comment-region-code-fix-provider.cs`, `comment-region-code-fix-tests.cs`, `comment-region-analyzer.md`, `task.md`)

## Summary

The delta fixes M4. When a removed comment has code on both sides, `TriviaToRemove` now keeps one separator. If whitespace follows the comment, the whitespace in front goes with the comment. If whitespace comes only before the comment, only the comment goes. If neither side has whitespace, the comment is replaced with `SyntaxFactory.Space`. The branches for full lines, leading comments, and trailing comments are unchanged. An exact-output test covers the three shapes, and the doc page, the Design region, the goal restatement, and the validation steps describe the new rule. No new defects.

## Re-verified

- M4 (bug): fixed. Traced on the trivia layout. The comment and any whitespace around it on the same line sit in the trailing trivia of the token before it.
  - `int /*unused*/x;`: no separator after, separator before, so only the comment goes → `int x;`.
  - `int/*unused*/x;`: no separator on either side, so the comment becomes one space → `int x;`.
  - `int /*unused*/ x;`: separator after, so `" "` + comment go → `int x;`.
  - In `RemoveAsync`, the replacement callback returns `Space` only for trivia whose `SpanStart == start`, which is the diagnosed comment. Any whitespace in the removal list is still deleted.
- Fix-all with two comments between the same tokens: `int /*a*/ /*b*/x;` → a takes `" " + a`, b takes only b → `int x;`. `int/*a*/ /*b*/x;` → `int x;`. The spans do not overlap, so `BatchFixer` merges them.
- `IsSeparator` treats `\r` and `\n` as non-separators. Where code follows the comment on its end line, the character after the comment is never a line break, so this check does not change those cases.

## Issues

<!-- None. -->

## Not raised

- `int /*a*//*b*/x;` in a document fix-all becomes `int  x;` (two spaces): a keeps the space before it, and b, with no whitespace on either side, becomes a space. The result compiles, and two touching block comments between tokens are rare. This is the same kind of cosmetic gap round 3 left unraised.

## Record

`## Results` / `### How to validate` covers this delta: build 0 warnings, the analyzer test project 92 passed (91 + `comment between tokens keeps one space`), audit pass. No gate was re-run in this review and no targeted command was run.
