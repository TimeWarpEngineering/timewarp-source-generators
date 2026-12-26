## Session

- Implementation: 01a2b345-9805-7c40-bf9c-511283010b62 (2026-12-26)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T16:58:12Z

- Review oracle: round 1, effort 2, roster general (claude, model claude-opus-5-6), Done (2026-12-26)
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 82fc180d-e98f-44f8-85eb-c7ebc5e19f0d, max-turns 120, artifacts verdict.json — 2026-12-26T17:00:24Z

## Goal (implementer restatement)

Make the test driver reject snippets that do not compile, and find tests that are not listed

- **RR-typestem-06:** The test driver ignores compile errors, so a clean test can pass on a broken snippet; the checking helper is optional.
  - **Fix:** throw on compile errors in the driver, beside the AD0001 check, with an explicit parameter for snippets that are meant to be broken. Then delete `CleanBound` and the other local checks.
- **RR-packaging-09:** The harness has a second path for TW0007, and tests run only when listed by hand.
  - Fix: move the TW0007 tests to `AnalyzeAsync` and a `Cases` list, then delete both `GetDiagnosticsAsync` overloads, the unused constructor and the failure case for that path. Together with RR-regions-09 this removes the enable switches.
- **RR-regions-09:** Tests switch on rules that are on by default.
  - Fix: delete the arrays. If `packaging` and `typestem` agree for their files, delete `enabledIds` and `enableTw0007` as well.
- Nobody knows yet how many snippets are broken on purpose. Give those an explicit parameter; repair the others.
- Remove `enabledIds` and `enableTw0007` in the same change. A startup check then fails on a `*_Should_*` method in no `Cases` list.

## Review

- Round 1: Done

## Notes

The first strict run exposed 12 failing cases. Three TWA0055 table rows intentionally use parenthesized expressions as statements (CS0201). Only those rows and the opt-out regression allow compiler errors. The other repairs use partial declarations for repeated fixtures, correct global using placement, a System.Runtime reference and Roslyn file-based program parsing for shebangs.

## Results

The shared driver now rejects compiler errors in analyzer snippets and in generator output compilations. TW0007 uses the same driver and case registration as the other rules. Tests exercise the shipped rule defaults, and startup reports any unregistered `*_Should_*` methods before running cases.

### How to validate

- Smoke by running `./bin/dev build`. Expect a clean build. Passed with zero warnings and zero errors.
- Smoke by running `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`. Expect all cases to pass, including both compiler error regressions. Passed 166 of 166.
- Omission smoke test used the same console with the new generator regression temporarily unlisted. Expected and observed exit 1 before any cases ran, naming `AnalyzerFailureTests.BrokenGeneratorInput_Should_FailCompilation`. Restored registration for the passing run.
- The following files have no `#if !JARIBU_MULTI` guard. Each runs as part of the analyzer console in CI. Local console results follow.

- `analyzer-failure-tests.cs` passed in the analyzer console. No standalone runfile.
- `analyzer-test-driver.cs` passed in the analyzer console. No standalone runfile.
- `comment-region-analyzer-tests.cs` passed in the analyzer console. No standalone runfile.
- `comment-region-code-fix-tests.cs` passed in the analyzer console. No standalone runfile.
- `context-region-tests.cs` passed in the analyzer console. No standalone runfile.
- `file-name-rule-analyzer-tests.cs` passed in the analyzer console. No standalone runfile.
- `file-scope-rule-tests.cs` passed in the analyzer console. No standalone runfile.
- `global-usings-rule-analyzer-tests.cs` passed in the analyzer console. No standalone runfile.
- `omits-base-call-attribute-generator-tests.cs` passed in the analyzer console. No standalone runfile.
- `override-calls-base-analyzer-chain-shapes.cs` passed in the analyzer console. No standalone runfile.
- `override-calls-base-analyzer-shapes.cs` passed in the analyzer console. No standalone runfile.
- `override-calls-base-analyzer-tests.cs` passed in the analyzer console. No standalone runfile.
- `override-calls-base-code-fix-fidelity-tests.cs` passed in the analyzer console. No standalone runfile.
- `override-calls-base-code-fix-harness.cs` passed in the analyzer console. No standalone runfile.
- `program.cs` passed in the analyzer console. No standalone runfile.
- `source-path-matching-tests.cs` passed in the analyzer console. No standalone runfile.
- `type-stem-identifier-exemptions-analyzer-tests.cs` passed in the analyzer console. No standalone runfile.
- `type-stem-identifier-interface-analyzer-tests.cs` passed in the analyzer console. No standalone runfile.
- `type-stem-identifier-test-fixture.cs` passed in the analyzer console. No standalone runfile.

- `ganda repo audit --fix` passed with 44 checks, zero failures and three warnings (build-code-style, pull-request-id-token, written-paths).

### Review disposition

- Round 1, effort 2, roster `general`, reviewed commit 42a8ef4dfd7f4473af3e6036d5022fde5bd5a3a1.
- Disposition is `accepted-exceptions`. Open 0, fixed 0, wontfix 2 (both nit). No bugs or suggestions.
- M1 (nit, wontfix): no caller passes `allowCompileErrors` to `RunGenerators` or `AnalyzeTreeAsync`. The default is strict and the card asks for an explicit parameter in the driver.
- M2 (nit, wontfix): `EnabledByDefault_Should_ReportWithoutEnablement` now repeats the namespace-first TW0007 case. It still names the default-on contract, as the TWA0023 and TWA0053 tests do.
- The host writes the review files under `review/round-1/`. The framework is `review/review-framework.md`.
