# Stop rules from reporting on NuGet package files

## Description

Five rules report on source files that a NuGet package compiles into a project, where nobody can fix them. This has already blocked two repositories.

## Decisions

Steven decided on 2026-12-26:

- All five rules stop reporting on files that come from a NuGet package: TWA0004, TWA0023, TWA0055, TW0001 and TW0007.

## Checklist

- [ ] **RR-x-01:** Five of eight rules report on NuGet package source files; this blocked the Flexbox and Mediator refreshes.
  - Where: `source/timewarp-source-generators/type-stem-identifier-analyzer.cs:235`; `source/timewarp-source-generators/purpose-region-analyzer.cs:60-80`; `source/timewarp-source-generators/file-name-rule-analyzer.cs:11-12,94-96`; `source/timewarp-source-generators/global-usings-rule-analyzer.cs:19,89-91`; `source/timewarp-source-generators/override-calls-base-analyzer.cs:74-90`; pinned by `tests/timewarp-source-generators-analyzer-tests/package-scope-matrix-tests.cs:8-12,43-59`.
  - Fix: Add the package check to all five rules. Make it just before a diagnostic is reported, so clean code pays nothing for it. TWA0023 has one method that all its reports pass through. - Keep each rule's own list of output folders. Only the package and outside-the-roots tests are shared. - Flip five rows of the matrix test, and state the rule once in the `SourceFileOwnership` Design region.
  - Note: `tests/timewarp-source-generators-analyzer-tests/package-scope-matrix-tests.cs` pins five rules as reporting on package files. Its Design calls TWA0004 an open evidence gap, so this is a scope choice, not a Violation

## Notes from the review

- Test just before a report, so code without a problem pays nothing. Share only the package and outside-the-repository tests; each
  rule keeps its own output folders.
- Do this before any other change that makes a rule report more, except task 074: TWA0053 and TWA0054 already skip package files.
- **Done when** the changed rows of `tests/timewarp-source-generators-analyzer-tests/package-scope-matrix-tests.cs` pass and the `SourceFileOwnership` Design region states the
  rule once.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T3 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
