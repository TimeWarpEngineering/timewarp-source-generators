# Build the list of framework methods whose base must not be called into TWA0055

## Description

TWA0055 asks an override to call its base. For some framework methods that call throws or prints the text twice, and every repository exempts them by hand.

## Depends on

- 067
- 069

## Decisions

Steven decided on 2026-12-26:

- TWA0055 may carry a short built-in list of framework methods whose base must not be called. Only methods that two repositories already exempt go on it.

## Checklist

- [ ] **RR-basecall-02:** Framework bases that must not be called are re-listed per consumer, and the fix inserts the call.
  - Where: `source/timewarp-source-generators/override-calls-base-analyzer.cs:112-130` (exemptions come only from configuration); `source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:98-101` (the insertion).
  - Fix: add a built-in exempt set, limited to methods that at least two repositories already exempt, checked in `IsExempt` beside the configured list. `source/timewarp-source-generators/type-stem-skip-set.cs` is the precedent in this package. Consumers can then delete ganda's line, state's line, two of architecture's ten entries and nuru's 16 attributes (`FlushAsync` needs its own decision, because only nuru exempts it).
  - Note: The fix inserts the call (`source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:98-101`) and its compile check cannot see a base that throws or prints twice

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T12 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
