# Round 3 — general
**Date:** 2026-12-03
**Scope reviewed:** fix delta `1601969..7b31064` (`comment-region-code-fix-provider.cs`, `comment-region-code-fix-tests.cs`, `task.md`)

## Summary

The delta replaces `IsFullLine` with `Classify`, which checks for code and other comments on both sides of the comment. On a line with no code, the first comment takes the indent, later comments take the gap in front of them, and only the last takes the line break. A comment with code after it keeps the indent. This fixes M3: `/* legacy */ return 0;` keeps its indent, and `/* a */ /* b */` no longer gives two comments the same span. Two exact-output tests cover the new shapes. One defect remains in the branch that handles a comment with code on both sides. The round-1 fix added that branch and this delta rewrote it.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:123
- Description: When there is code on both sides of the comment, the fix always removes the whitespace in front of the comment. When no whitespace follows the comment, the two tokens end up touching and C# reads them as one token. `int /*unused*/x;` becomes `intx;`, which does not compile. `return /*cast*/value;` becomes `returnvalue;`, and `new /*List*/Foo()` becomes `newFoo()`. The comment is in the trailing trivia of the first token (`" "`, then `/*…*/`), the second token has no leading trivia, and `AddPrecedingWhitespace` removes the only separator. A solution-wide fix-all can leave the build broken in places the developer did not look at.
- Suggestion: When there is code on both sides, remove the whitespace on one side only, and only when whitespace is left on the other side. When neither side has whitespace (`a/*c*/b`), or only the front side does, replace the comment with a single space, or keep the front space, so the tokens stay separate. Add exact-output tests for `int /*unused*/x;` → `int x;` and `int/*unused*/x;` → `int x;`. Keep the existing `Foo(x, /*flag*/true)`-style shape, where punctuation follows, collapsing as it does now if you want.
- Status: open
