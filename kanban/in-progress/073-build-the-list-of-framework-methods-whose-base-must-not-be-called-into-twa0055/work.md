## Session

Task 073 implementation in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:11:18Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session ba53e78f-42fb-4f20-82e2-581c3b07daa7, max-turns 80, artifacts verdict.json — 2026-12-26T18:12:56Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:14:45Z

## Goal (implementer restatement)

- Build the list of framework methods whose base must not be called into TWA0055
- TWA0055 may carry a short built-in list of framework methods whose base must not be called. Only methods that two repositories already exempt go on it.
- **RR-basecall-02:** Framework bases that must not be called are re-listed per consumer, and the fix inserts the call.
  - Where: `source/timewarp-source-generators/override-calls-base-analyzer.cs:112-130` (exemptions come only from configuration); `source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:98-101` (the insertion).
  - Fix: add a built-in exempt set, limited to methods that at least two repositories already exempt, checked in `IsExempt` beside the configured list. `source/timewarp-source-generators/type-stem-skip-set.cs` is the precedent in this package. Consumers can then delete ganda's line, state's line, two of architecture's ten entries and nuru's 16 attributes (`FlushAsync` needs its own decision, because only nuru exempts it).
  - Note: The fix inserts the call (`source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:98-101`) and its compile check cannot see a base that throws or prints twice
- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Confirmed the configuration-only check and the insertion path before editing. Task 062, RR-basecall-02 records the two NavigationManager exemptions in architecture and state and the five TextWriter exemptions in ganda and nuru. Only nuru exempts FlushAsync. The code fix requires a TWA0055 diagnostic, so the analyzer owns the list.

## Results

TWA0055 now skips NavigateToCore and SetNavigationLockState on NavigationManager and Write, WriteLine, WriteAsync, WriteLineAsync and Flush on TextWriter. This prevents the fix from suggesting calls that can throw or duplicate output. Configured exemptions still apply. The analyzer reference and shape tests cover the built-in list and the FlushAsync boundary.

### How to validate

- Smoke with `./bin/dev build`. Passed with zero warnings and errors.
- `tests/timewarp-source-generators-analyzer-tests/override-calls-base-analyzer-chain-shapes.cs` has no `#if !JARIBU_MULTI` guard. CI runs it through the console. Local smoke with `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll` passed all 170 cases.
- Expect no diagnostic for any of the seven framework methods. Expect TWA0055 for TextWriter.FlushAsync and Sample.TextWriter.Flush without a base call.
- `ganda repo audit --fix` passed 45 checks with zero failures and advisory warnings for build-code-style and written-paths.

- Fix pass M1 changed only documentation. `./bin/dev build` passed with zero warnings and errors. No test files changed or were named in the finding.
- Smoke by reading task 073 in `documentation/releases.md` under 1.0.0-beta.24. Expect all seven exemptions, both ways to remove local overrides and guidance to keep the FlushAsync opt-out.
- Fix pass `ganda repo audit --fix` passed with 44 checks passed, zero failures and three advisories covering build-code-style, kanban-landed for active task 074 and written-paths.

### Review

- Round 1, effort 1, roster general. Reviewed 9a41b5773c2e07386c5cba15f865fdd1b6ba17d4. The restated goal matches the task.
- Counts: 0 bugs, 1 suggestion open (M1, the 1.0.0-beta.24 release notes do not mention the built-in list), 0 nits.
- Fix pass addressed M1 in the beta.24 release notes.
- Round 2, effort 1, roster general. Reviewed the fix delta at 79a71d8e03e34fd639ee2222fbbf5aabdb330649. M1 is fixed and there are no new findings.
- Final counts: 0 open, 1 suggestion fixed (M1), 0 wontfix.
- Disposition: clean after 2 rounds. Files are `review/review-framework.md`, `review/round-1/` and `review/round-2/`.
