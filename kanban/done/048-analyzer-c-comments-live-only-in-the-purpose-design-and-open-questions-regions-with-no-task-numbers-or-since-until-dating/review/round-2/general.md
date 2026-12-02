# Round 2 — general
**Date:** 2026-12-03
**Scope reviewed:** fix delta `9f6b3be..1601969` (commit `1601969`, "fix: remove the whitespace a deleted comment leaves behind"): `comment-region-code-fix-provider.cs`, `global-usings.cs`, `timewarp-source-generators.csproj`, `comment-region-code-fix-tests.cs`, `comment-region-analyzer.md`, and the task.md `## Goal (implementer restatement)`, `## Session`, and `## Results` updates.

## Summary

The fix pass handles the shapes round 1 named. A full-line `//`, a `/* */` line, and a `///` block now take their indent, and the line break when they do not hold one, with them. A trailing comment takes the spaces in front of it. Exact-output tests cover each shape and a mixed document fix-all. The pack target now gets the code-fix DLL from `GetTargetPath` and errors when that returns nothing. One shape is still wrong: a block comment at the start of a line with code after it on the same line. "Full line" is decided only by the text before the comment, so that comment counts as full-line, and the fix strips the code line's indent.

## Prior findings

- **M1 (bug):** fixed. `TriviaToRemove` (`comment-region-code-fix-provider.cs:69`) removes the preceding `WhitespaceTrivia` and, for a full-line comment that does not end in a line break, the following whitespace and `EndOfLineTrivia`. The trivia lists hold these cases. The `{` token's trailing trivia owns the line break before a full-line comment, so nothing on the previous line is touched. A `///` trivia ends in `\n`, so only its indent goes and the member keeps the indent that follows. Two stacked full-line comments claim separate spans (WS, comment, EOL each), so fix-all merges them. Exact-output tests at `comment-region-code-fix-tests.cs:56-137` and `:163-196`.
- **M2 (nit):** fixed. `timewarp-source-generators.csproj:38-52` calls `MSBuild` `GetTargetPath` on the code-fix project with `Configuration` and without `TargetFramework`. The code-fix project has no `TargetFrameworks` (plural), so the outer evaluation returns its single target path. An `Error` guards an empty result. `## Session` records that the rebuilt `TimeWarp.SourceGenerators.1.0.0-beta.17.nupkg` contains `analyzers/dotnet/cs/timewarp-source-generators-code-fixes.dll`.

## Issues

### Issue 1 — Severity: suggestion
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:90
- Description: `IsFullLine` checks only the text before the comment. A block comment that starts a line with code after it on the same line, `    /* legacy */ return x;`, counts as full-line. Its leading trivia is `[WS "    "][MultiLineComment][WS " "]` and then the token. `TriviaToRemove` drops the indent (`AddPrecedingWhitespace`). `AddFollowingLineBreak` then drops the following space even though no `EndOfLineTrivia` comes after it. The result is `return x;` at column 0, so the code line loses its indent. This is the M1 defect class (the fix damages the whitespace around the comment) in a shape the round-1 tests do not hold. The same rule also lets two comments claim one span in fix-all. On `  /* a */ /* b */` followed by a line break, the fix for `a` takes the space between the comments as "following whitespace". The fix for `b` is not full-line, so it takes the same space as "preceding whitespace". BatchFixer gets overlapping edits. Found by reading the trivia lists; no command run.
- Suggestion: Treat a comment as full-line only when the text after it, up to the line end, is also whitespace (or end of file). For a comment at the start of a line with code after it, keep the indent and remove the comment plus the whitespace after it, so `    /* legacy */ return x;` becomes `    return x;`. Add an exact-output test for that shape. A fix-all test on two block comments on one line would cover the overlap.
- Status: open

## Goal restatement check

The fix pass widened `## Goal (implementer restatement)` to say what whitespace the fix removes and where the pack path comes from. That follows the round-1 findings and the task's "one fix: remove the comment". It is not a misread.

## Recorded gates

`## Results` records `./bin/dev build` (0 warnings), the analyzer test project (89 passed, up from 84, which matches the 5 new code-fix cases), and `ganda repo audit` (41 passed, 1 pre-existing warning). That covers this delta.
