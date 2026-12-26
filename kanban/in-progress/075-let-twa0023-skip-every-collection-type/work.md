## Session

- Implementation by Codex under ganda task work 075 on 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:46:16Z
- Review round 1 by the review oracle (Claude Opus 5.6, effort 2, roster general) on 2026-12-27: no bugs, two open suggestions (M1 release note, M2 test coverage). Disposition is pending a fix pass.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 78296200-9df2-45eb-83c5-102c5be7a21b, max-turns 120, artifacts verdict.json — 2026-12-26T18:48:43Z

## Goal (implementer restatement)

- Let TWA0023 skip every collection type.
- RR-typestem-01 covers the skip set that names some collection types and misses their neighbours.
- Skip every type declared in `System.Collections` or a namespace below it. This replaces 21 of the listed names.
- Compare the rest by namespace and name, without arity, as `OneOf` already is. This removes the three arity loops.
- Add `IGrouping`, `ILookup`, `IOrderedEnumerable` and `Lazy`.
- The namespace test also frees comparers and enumerators, such as `IEqualityComparer<string> comparer`.
- Let the Design region state the test and leave the names to the code.
- State the test on the reference page too.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1, M2

## Notes

Confirmed the explicit collection list, three arity loops, repeated Design list and vague reference wording in the claimed tree. The broad namespace decision includes comparers and enumerators. This precedes the rename fix in task 054.

## Results

TWA0023 now skips every type declared in `System.Collections` and its descendants, including comparers and enumerators. It matches other exemptions by namespace and simple name at any arity, including the newly exempt LINQ grouping, lookup and ordered sequence interfaces and `System.Lazy`. The reference and regression tests cover the boundary with application types.

### How to validate

- Smoke by running the analyzer console with the collection and namespace boundary cases.
- Expect no TWA0023 for collection types and the new wrappers. Expect diagnostics for `System.CollectionsExtra.Bucket`, `App.Customers` derived from a list and `App.Lazy<int>` with mismatched identifiers.
- `./bin/dev build` passed with zero warnings and errors.
- `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-exemptions-analyzer-tests.cs` has no standalone guard and runs in CI. Locally, `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll` passed all 172 cases after the snippet supplied a minimal SortedSet declaration for the missing assembly reference.
- `ganda repo audit --fix` passed 45 checks with zero failures and two warnings (`build-code-style` and `written-paths`).
