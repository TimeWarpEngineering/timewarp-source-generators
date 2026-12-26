# Emit the TWA0023 opt-out attribute from the package

## Description

Ten repositories carry their own copy of the attribute that opts out of TWA0023. The package should supply it.

## Checklist

- [x] **RR-typestem-02:** Ten repositories declare the opt-out attribute themselves, 16 copies, though the package emits the TWA0055 one.
  - Where: `source/timewarp-source-generators/type-stem-identifier-analyzer.cs:70-73,85`; `source/timewarp-source-generators/omits-base-call-attribute-generator.cs:21-47`; `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-test-fixture.cs:16-30`; `documentation/developer/reference/analyzers/type-stem-identifier-analyzer.md:9`; `readme.md:110`.
  - Fix: emit `TypeStemIdentifierAttribute` from the same generator, for field, property and parameter. Keep matching by simple name, so every existing copy keeps working and can be deleted when convenient. Rename the generator, since it would own both markers. Update the two docs and the "generates one source file" line in `readme.md:23`.
  - Note: Matching stays by simple name, so each copy compiles until it is deleted

## Notes from the review

- Emit it as internal and embedded, for field, property and parameter. Keep matching by simple name, so today's 16 copies keep
  compiling.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T9 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
