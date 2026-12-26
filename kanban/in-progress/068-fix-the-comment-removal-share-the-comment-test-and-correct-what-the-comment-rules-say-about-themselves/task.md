# Fix the comment removal, share the comment test, and correct what the comment rules say about themselves

## Description

The fix that removes a comment can join two lines of code, the fix project does not share the comment test, and the comment rules describe themselves wrongly in places.

## Checklist

- [ ] **RR-regions-04:** Constructed: removing a `///` that follows code also removes the line break.
  - Where: `source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:102-106`.
  - Fix: in the early return, when `Classify` finds code before the comment, replace the comment with its line break instead of deleting it.
  - Note: `EndsWithNewLine` returns before the line break is put back, so removing a `///` after code joins two lines. No org file has this shape, so it is low priority
- [ ] **RR-regions-05:** The dating matcher is a drifted copy of ganda's, and the text says they agree. **In this task: only the text in this repository. The matcher change is TimeWarpEngineering/timewarp-ganda#942.**
  - Where: `source/timewarp-source-generators/comment-dating.cs:6,24`; `source/timewarp-source-generators/comment-region-analyzer.cs:17-18`; `source/timewarp-source-generators/AnalyzerReleases.Unshipped.md` (TWA0054 row); `documentation/developer/reference/analyzers/comment-region-analyzer.md:35`. The other copy is timewarp-ganda `source/timewarp-ganda-audit/checks/source-comments-dating.cs`.
  - Fix: correct the text here: state the grammar as this rule's own and drop "had not merged". In ganda, add the two width checks. Do not build a shared package for one file.
- [ ] **RR-regions-06:** The comment-kind test exists twice though F already links analyzer source.
  - Where: `source/timewarp-source-generators/context-region.cs:9-11,47-52`; `source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:17-18,268-273`; `tests/timewarp-source-generators-analyzer-tests/context-region-tests.cs:9-10,131-185`.
  - Fix: link `context-region.cs` into F. Delete the copy, the parity case and both notes. T sees the internals of both assemblies, so a test that names `ContextRegion` would then be ambiguous. The parity case is the only one that does.
  - Note: F already links one analyzer file for the same reason, so link `context-region.cs` too
- [ ] **RR-regions-07:** Evidence gap: comments on directive lines are never reported and nothing says why.
  - Where: `source/timewarp-source-generators/comment-region-analyzer.cs:8-10,92`.
  - Fix: keep the behavior, because the reason belongs beside the suppression. Say so in the Design region and on the reference page, and add one `#pragma … // reason` line to the existing directives test.
  - Note: Evidence gap. Keep the behavior, write the reason in the Design region, add one test line

## Notes from the review

- RR-regions-04 is constructed: no file in the organization has that shape. It is here because the same file changes.
- For RR-regions-05, only the text changes here. The matcher change is TimeWarpEngineering/timewarp-ganda#942.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T7 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

Short names from the review: F is `source/timewarp-source-generators-code-fixes/`, T is `tests/timewarp-source-generators-analyzer-tests/`.
