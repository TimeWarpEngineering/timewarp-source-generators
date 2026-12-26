# Make the test driver reject snippets that do not compile, and find tests that are not listed

## Description

A test that expects no report can pass on a snippet that does not compile, and a test left off its list never runs.

## Checklist

- [x] **RR-typestem-06:** The test driver ignores compile errors, so a clean test can pass on a broken snippet; the checking helper is optional.
  The test driver never looks at compile errors, so a "no diagnostics" test can pass on a
  snippet that does not compile. The TWA0023 fixture has an optional helper that checks, and 17 cases do not use it.

  - **Locations:** `tests/timewarp-source-generators-analyzer-tests/analyzer-test-driver.cs:95-122,149-200`; `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-test-fixture.cs:33-58,102`.
  - **Fix:** throw on compile errors in the driver, beside the AD0001 check, with an explicit parameter for snippets that are
    meant to be broken. Then delete `CleanBound` and the other local checks.
  - **Not known:** how many of today's snippets would need that parameter.
- [x] **RR-packaging-09:** The harness has a second path for TW0007, and tests run only when listed by hand.
  - Where: `tests/timewarp-source-generators-analyzer-tests/analyzer-test-driver.cs:29-54,307-310`; `tests/timewarp-source-generators-analyzer-tests/program.cs:17-53`; `tests/timewarp-source-generators-analyzer-tests/global-usings-rule-analyzer-tests.cs`; `tests/timewarp-source-generators-analyzer-tests/analyzer-failure-tests.cs:41-46`.
  - Fix: move the TW0007 tests to `AnalyzeAsync` and a `Cases` list, then delete both `GetDiagnosticsAsync` overloads, the unused constructor and the failure case for that path. Together with RR-regions-09 this removes the enable switches.
  - Note: TW0007 has a second test path, and a test left off its list never runs
- [x] **RR-regions-09:** Tests switch on rules that are on by default.
  - Where: `tests/timewarp-source-generators-analyzer-tests/comment-region-analyzer-tests.cs:6,35-39,381`; `tests/timewarp-source-generators-analyzer-tests/comment-region-code-fix-tests.cs:33-37,357`; `tests/timewarp-source-generators-analyzer-tests/context-region-tests.cs:28-32,188`. The parameter is `enabledIds` in `tests/timewarp-source-generators-analyzer-tests/analyzer-test-driver.cs:61,146,159-165` (owned by `packaging`).
  - Fix: delete the arrays. If `packaging` and `typestem` agree for their files, delete `enabledIds` and `enableTw0007` as well.
  - Note: The switches enable rules that are on already, and would hide a change of that default. Do it with RR-packaging-09

## Notes from the review

- Nobody knows yet how many snippets are broken on purpose. Give those an explicit parameter; repair the others.
- Remove `enabledIds` and `enableTw0007` in the same change. A startup check then fails on a `*_Should_*` method in no `Cases` list.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T5 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
