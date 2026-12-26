# Clean the source and turn on the last three rules for it

## Description

Three rules stay off for this package's own source because it does not pass them yet: TWA0023, TWA0053 and TWA0054. Clean the source and turn them on.

## Depends on

- 074
- 075
- 079

It also waits for a TimeWarp.SourceGenerators release that contains those tasks.

## Decisions

Steven decided on 2026-12-26:

- This package's own source must pass the rules it ships, in two steps: first the rules it already passes, then TWA0023, TWA0053 and TWA0054.
- A Design region that is wrapped around code does not allow the comments inside that code. timewarp-terminal turns the rule off for `source/` in its configuration, where it is visible.
- Task numbers such as `task 055` stay allowed in the Purpose, Design and Open Questions regions. Keep the matcher and correct the text. The ganda check follows the same rule.
- TWA0023 skips every collection type.

## Checklist

- [ ] **RR-packaging-02:** Evidence gap: A and F do not pass the shipped rules (232 TWA0023, 100 TWA0053, 1 TWA0054) and nothing says whether they should. **In this task: steps 2 and 3.**
  - Where: `Directory.Build.props:47-56`; `.editorconfig:292-296`; A and F.
  - Fix: clean the reported comments and names, then turn on TWA0053, TWA0054 and TWA0023. Count the reports again first.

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

Steven approved filing this on 2026-12-26. It is recommendation T19 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

Short names from the review: A is `source/timewarp-source-generators/`, F is `source/timewarp-source-generators-code-fixes/`.
