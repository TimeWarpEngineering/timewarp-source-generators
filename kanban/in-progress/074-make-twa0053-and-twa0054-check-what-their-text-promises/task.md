# Make TWA0053 and TWA0054 check what their text promises

## Description

TWA0053 and TWA0054 promise more than they check. Make the rules, their tests and their text agree.

## Depends on

- 067
- 068

## Decisions

Steven decided on 2026-12-26:

- A Design region that is wrapped around code does not allow the comments inside that code. timewarp-terminal turns the rule off for `source/` in its configuration, where it is visible.
- Task numbers such as `task 055` stay allowed in the Purpose, Design and Open Questions regions. Keep the matcher and correct the text. The ganda check follows the same rule.

## Checklist

- [x] **RR-regions-01:** One Design region around a whole file turns TWA0053 off; terminal does it in 104 files.
  - Where: `source/timewarp-source-generators/comment-region-analyzer.cs:15-16,22-24,90-119`; pinned by `tests/timewarp-source-generators-analyzer-tests/context-region-tests.cs:114-129`.
  - Fix: shelter a comment only when no code sits between it and the `#region` line.
  - Note: The code does what its Design says, so this is a choice about the rule, not a bug. The count of 104 files was not recounted
- [x] **RR-regions-02:** TWA0054 promises "no task number" but does not match `task NNN`, about 4,490 lines in 21 repositories.
  - Where: `source/timewarp-source-generators/comment-dating.cs:6-16,43-45,88-132`; `source/timewarp-source-generators/comment-region-analyzer.cs:66`; `readme.md:72,88`; `documentation/developer/reference/analyzers/comment-region-analyzer.md:5,28`.
  - Fix: keep the matcher. Correct the rule's description, the readme and the reference page to "a dating phrase or a parenthesized number".

## Notes from the review

- TWA0053: shelter a comment only when no code sits between it and the `#region` line. Flip the pinned test and delete the open
  question from the Design region.
- **Cost:** timewarp-terminal gets thousands of warnings at its next update (task 081).

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T13 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

## Resume note

2026-12-26

```text
If the pull request has merge conflicts with master: other tasks of the same set merged first. Merge origin/master into this branch, resolve the conflicts so that both sides keep their intent, run the build and the tests, and commit. Do not rebase. If it stopped for another reason, read the reason in work.md and continue from there.
```
