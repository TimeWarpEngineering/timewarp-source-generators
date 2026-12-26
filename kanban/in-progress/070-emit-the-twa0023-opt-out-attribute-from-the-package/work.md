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

## Results

The renamed `OptOutAttributeGenerator` emits internal, embedded markers for TWA0023 and TWA0055. Consumers can use `[TypeStemIdentifier("reason")]` on fields, properties and parameters by importing `TimeWarp.SourceGenerators`. Existing consumer attributes still work through exact simple-name matching. The README and TWA0023 reference explain both options.

### How to validate

- `./bin/dev build` passed with zero warnings and errors.
- Smoke with `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`. All 167 cases passed. The following files have no standalone JARIBU_MULTI guard and run together in CI.
- `opt-out-attribute-generator-tests.cs` passed. Expect all three targets to accept reasons, a blank reason to report TWA0023, and a legacy copy to compile alongside the generated marker.
- `type-stem-identifier-test-fixture.cs` passed through its analyzer cases. Expect existing simple-name exemptions to keep working.
- `program.cs` passed. Expect all registered cases to run with no missing tests.
- `ganda repo audit --fix` passed with 45 checks passed, zero failures and two advisory warnings (`build-code-style` and `written-paths` in unchanged files).

### Review

- Round 1, effort 1, roster `general`: 0 bugs, 2 suggestions open (M1 four overview pages still describe the old single-marker generator, M2 no beta.24 release note). No code defects. Disposition is pending a fix pass. Findings are under `review/round-1/`.

## Review

- Round 1: Blocked — open M1, M2
