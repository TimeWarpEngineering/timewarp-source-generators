# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch `task/048-analyzer-c-comments-live-only-in-the-purpose` vs `master`: `source/timewarp-source-generators/comment-region-analyzer.cs`, `comment-dating.cs`, the csproj packing target, `source/timewarp-source-generators-code-fixes/*`, `AnalyzerReleases.Unshipped.md`, the two new test files and the test-driver change, readme and docs, and the dev CLI pin bump.

## Summary

The analyzer matches the task and the implementer's restatement. TWA0053 walks the tree's trivia with a region stack, skips the three context regions, directives, generated trees, unowned files (`SourceFileOwnership`, same as TWA0038), and allowed-prefix `//` comments. TWA0054 runs only inside the regions. Both descriptors are warnings, off by default, and a folder severity enables them (tested through `SyntaxTreeOptionsProvider`). `comment-dating.cs` is a line-for-line port of ganda 752's `source-comments-dating.cs` on branch `task/752-…`, so the two checks agree. Scanning a whole multi-line trivia instead of one line changes nothing, because every gap the matcher crosses is spaces only. The package already built in `artifacts/packages/TimeWarp.SourceGenerators.1.0.0-beta.17.nupkg` has `analyzers/dotnet/cs/timewarp-source-generators-code-fixes.dll` beside the analyzer, and the nuspec has no Workspaces dependency. I checked that with `unzip -l` / `unzip -p` on the existing artifact (read-only, no build).

The one real defect is in the code fix's output. It deletes only the comment trivia. The whitespace and line break around the comment stay, so a bulk fix-all leaves malformed text. Fix-all is the main way consumers will use this fix (task 562-003..006 in timewarp-architecture). The tests check only that the comment text is gone, so they do not catch it.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:63
- Description: `root.ReplaceTrivia(trivia, Array.Empty<SyntaxTrivia>())` removes only the comment trivia. Roslyn's trivia layout means this leaves broken formatting in each common shape:
  - A full-line `//` or `/* */` comment (`    // note\n    int x;`): the leading trivia is `Whitespace, Comment, EndOfLine, Whitespace`, so the line becomes whitespace only (`    \n    int x;`). That is a blank line with trailing whitespace, which this repo's `.editorconfig` (`trim_trailing_whitespace = true`) and consumers forbid.
  - A trailing comment (`public int X { get; set; } // note`): a trailing space stays before the newline.
  - An XML doc comment above a member (`  /// <summary>…</summary>\n  public void M()`): `SingleLineDocumentationCommentTrivia` includes its own end-of-line, so the indentation before it joins the member's indentation and the member is indented twice (`    public void M()`).
  Fix-all across a solution, the workflow the task describes ("then run the fix on the rest"), puts these defects on every member that had a `///` block and on every full-line comment. timewarp-architecture sets `EnforceCodeStyleInBuild=true`, so the leftovers are style violations there. `comment-region-code-fix-tests.cs` checks only `!updated.Contains("// remove me")` and similar, never the exact output, so this is untested.
- Suggestion: When the comment is the only content on its line, also remove the indentation whitespace before it and the `EndOfLine` after it (for a doc comment, remove only the indentation before it, because the trivia holds its own newline). When the comment trails code, also remove the whitespace before it. Add exact-output assertions (`Expect.Equal(expected, updated)`) for a full-line `//` comment, a trailing `//` comment, a `/* */` line, and a `///` block above an indented member, plus one fix-all case with several of them in one document.
- Status: open

### Issue 2 — Severity: nit
- File: source/timewarp-source-generators/timewarp-source-generators.csproj:36
- Description: `AddCodeFixToAnalyzerPackage` hard-codes the code-fix output as `..\timewarp-source-generators-code-fixes\bin\$(Configuration)\$(TargetFramework)\timewarp-source-generators-code-fixes.dll`. That holds only while both projects share a TFM and the default output layout. If either changes (`UseArtifactsOutput`, a different `OutputPath`, a TFM change on one project), pack looks for a file that is not there. The `ProjectReference` already knows the real path.
- Suggestion: Get the path from the reference, for example with `<MSBuild Projects="@(ProjectReference)" Targets="GetTargetPath">` (or `GetTargetPath` on that one project) inside the target, and pack the returned item.
- Status: open
