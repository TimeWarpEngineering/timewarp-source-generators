## Goal (implementer restatement)

- Stop rules from reporting on NuGet package files.
- RR-x-01: All five rules stop reporting on files that come from a NuGet package: TWA0004, TWA0023, TWA0055, TW0001 and TW0007.
- Add the package check just before a diagnostic is reported, so clean code pays nothing for it.
- Use the one method that all TWA0023 reports pass through.
- Keep each rule's own list of output folders. Only the package and outside-the-roots tests are shared.
- Flip five rows of the matrix test, and state the rule once in the SourceFileOwnership Design region.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Session

Checked all five report paths and the five package-reporting rows against the card before editing.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T16:47:41Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 926fe15d-26f1-4553-8ba3-0b595df2688f, max-turns 80, artifacts verdict.json — 2026-12-26T16:49:13Z

- M1 and M2. Updated the five reference pages, packaging comments and beta.24 release notes to describe the shared ownership check.
- M3. Removed PackageReports and the alternate expectation. All eight rows now require the owned path alone.
- Fix pass for round 1. Checked the five rule pages, packaging comments, release notes and eight matrix rows against SourceFileOwnership.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T16:51:38Z

## Results

TWA0004, TWA0023, TWA0055, TW0001 and TW0007 now skip NuGet package source and files outside both known roots just before reporting. Each rule retains its existing output-folder exclusions. The matrix checks that all eight rules still report the same violation in project-owned source.

### How to validate

Build and test results cover both the initial implementation and the round 1 fix pass.

- Build with `./bin/dev build`. Passed with zero warnings and zero errors.
- Smoke test `tests/timewarp-source-generators-analyzer-tests/package-scope-matrix-tests.cs` with `dotnet run --project tests/timewarp-source-generators-analyzer-tests -c Release --no-build`. All 165 cases passed. The matrix has no standalone JARIBU_MULTI guard and runs through the analyzer project in CI.
- Expect only OwnedWidget.cs to appear in each row's diagnostics, with no report on PackageWidget.cs under NuGetPackageRoot.
- `ganda repo audit --fix` initially passed 44 checks with four warnings (build-code-style, package-project-link, pull-request-id-token, written-paths). The fix pass reported 43 passed, zero failed and five warnings, including a kanban-landed notice for the separate task 063 walk.

### Review

- Round 1, effort 1 (`general`): 0 bugs, 2 suggestions (M1, M2) and 1 nit (M3), all open. The code change is correct; the open items are two reference pages that still state the old behavior, a missing release note, and an unused test column. No disposition yet: fix pass requested. See `review/round-1/`.
- Round 2, effort 1 (`general`): M1, M2 and M3 are fixed, with no new findings. Final counts: 0 open, 3 fixed (2 suggestions, 1 nit), 0 wontfix. Disposition: `clean`. See `review/review-framework.md` and `review/round-2/`.

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
