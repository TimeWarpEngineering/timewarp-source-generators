## Goal (implementer restatement)

- Emit the TWA0023 opt-out attribute from the package.
- RR-typestem-02 covers ten repositories that declare the opt-out attribute themselves, 16 copies, though the package emits the TWA0055 one.
- Emit `TypeStemIdentifierAttribute` from the same generator, internal and embedded, for field, property and parameter.
- Keep matching by simple name, so every existing copy keeps working and can be deleted when convenient.
- Rename the generator, since it would own both markers.
- Update the two docs and the "generates one source file" line in `readme.md:23`.
- Check that each place still looks as described before changing it against review snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

Checked the generator, analyzer, fixture and both docs against the review description. The analyzer already matches the exact simple name and checks the reason. Keep its behavior and retain the older namespace stub for analyzer-only tests.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:16:45Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session c991deb2-7f50-4f00-918a-869629c31fe1, max-turns 80, artifacts verdict.json — 2026-12-26T17:18:23Z

- Fix pass 2 addressed M1 in four overview pages and M2 in the unreleased beta.24 notes.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:20:26Z

## Results

The renamed `OptOutAttributeGenerator` emits internal, embedded markers for TWA0023 and TWA0055. Consumers can use `[TypeStemIdentifier("reason")]` on fields, properties and parameters by importing `TimeWarp.SourceGenerators`. Existing consumer attributes still work through exact simple-name matching. The README, reference pages and beta.24 notes explain how to switch from a local copy to the generated attribute.

### How to validate

- `./bin/dev build` passed with zero warnings and errors.
- Smoke with `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`. All 167 cases passed. The following files have no standalone JARIBU_MULTI guard and run together in CI.
- `opt-out-attribute-generator-tests.cs` passed. Expect all three targets to accept reasons, a blank reason to report TWA0023, and a legacy copy to compile alongside the generated marker.
- `type-stem-identifier-test-fixture.cs` passed through its analyzer cases. Expect existing simple-name exemptions to keep working.
- `program.cs` passed. Expect all registered cases to run with no missing tests.
- `ganda repo audit --fix` passed with 45 checks passed, zero failures and two advisory warnings (`build-code-style` and `written-paths` in unchanged files).

#### Documentation fix pass

- `./bin/dev build` passed with zero warnings and errors. No test files changed or were named in the findings.
- Smoke checked both analyzer links on each of the four overview pages with Python and compared both reference pages with the generator. Expect both links to resolve, both markers to be listed and the generator and hint names to match. All checks passed. Release notes from beta.23 back were unchanged.
- `ganda repo audit --fix` passed with 44 checks passed, zero failures and three advisories (build code style, task 069 in another walk and written paths).

### Review

- Round 1, effort 1, roster `general`: 0 bugs, 2 suggestions open (M1 four overview pages still describe the old single-marker generator, M2 no beta.24 release note). No code defects. Findings are under `review/round-1/`.
- Round 2, effort 1, roster `general`, on the fix delta `26e95ee..91e64d1`: M1 and M2 fixed, no new findings. Findings are under `review/round-2/`.
- Final counts: 0 open, 2 fixed (both suggestions), 0 wontfix. Disposition: `clean`.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
