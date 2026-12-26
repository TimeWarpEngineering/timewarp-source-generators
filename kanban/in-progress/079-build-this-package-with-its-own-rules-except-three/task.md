# Build this package with its own rules except three

## Description

This package's own source is not checked by the rules it ships. Turn on the rules it already passes.

## Depends on

- 078

## Decisions

Steven decided on 2026-12-26:

- This package's own source must pass the rules it ships, in two steps: first the rules it already passes, then TWA0023, TWA0053 and TWA0054.

## Checklist

- [x] **RR-packaging-02:** Evidence gap: A and F do not pass the shipped rules (232 TWA0023, 100 TWA0053, 1 TWA0054) and nothing says whether they should. **In this task: step 1, every rule except TWA0023, TWA0053 and TWA0054.**
  - Where: `Directory.Build.props:47-56`; `.editorconfig:292-296`; A and F.
  - Fix: load the published DLL over the two source projects, with TWA0023, TWA0053 and TWA0054 off, and record the decision in the `[ganda.audit]` note.

## Notes from the review

- Load the published DLL as an `<Analyzer>` item. A package reference would make the project depend on itself.
- task 079 leaves TWA0023, TWA0053 and TWA0054 off. The other rules reported nothing in the test build. Record the decision in the
  `[ganda.audit]` note.
- task 080 had 100 TWA0053, 1 TWA0054 and 232 TWA0023 reports before task 074 and task 075. Count again before planning it.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T18 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

Short names from the review: A is `source/timewarp-source-generators/`, F is `source/timewarp-source-generators-code-fixes/`.
