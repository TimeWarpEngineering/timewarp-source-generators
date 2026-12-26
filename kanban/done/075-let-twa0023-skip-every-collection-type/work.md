## Session

- Implementation by Codex under ganda task work 075 on 2026-12-27.
- Fix pass 2 addressed M1 in the beta.24 notes and M2 in the parameter suite after the first audit flagged the 525-line exemption file. The snippet declares IQueryable<T> locally because the fixture omits System.Linq.Expressions.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:46:16Z
- Review round 1 by the review oracle (Claude Opus 5.6, effort 2, roster general) on 2026-12-27: no bugs, two open suggestions (M1 release note, M2 test coverage). Disposition is pending a fix pass.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 78296200-9df2-45eb-83c5-102c5be7a21b, max-turns 120, artifacts verdict.json — 2026-12-26T18:48:43Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:51:51Z
- Review round 2 by the review oracle (Claude Opus 5.6, effort 1, roster general) on 2026-12-27: M1 and M2 fixed, no new findings.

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
- M1. Add a short paragraph under 1.0.0-beta.24 explaining which opt-outs consumers can delete.
- M2. Add one Clean case with role names, both forms of Task and ValueTask, spans, memory, IQueryable, Tuple, ValueTuple and a tuple of more than seven elements.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

Confirmed the explicit collection list, three arity loops, repeated Design list and vague reference wording in the claimed tree. The broad namespace decision includes comparers and enumerators. This precedes the rename fix in task 054.

## Results

TWA0023 now skips every type declared in `System.Collections` and its descendants, including comparers and enumerators. It matches other exemptions by namespace and simple name at any arity, including the newly exempt LINQ grouping, lookup and ordered sequence interfaces and `System.Lazy`. The reference and regression tests cover the boundary with application types.

### Review disposition

- Outcome: clean. Two rounds, roster general (effort 2, then effort 1).
- Final counts: 0 open, 2 fixed (M1 and M2, both suggestions), 0 wontfix.
- Trail: `review/review-framework.md`, `review/round-1/merged.md` and `review/round-2/merged.md`.

### How to validate

- Smoke by running the analyzer console with the collection, framework wrapper and namespace boundary cases.
- Expect no TWA0023 for collection types and the new wrappers. Expect diagnostics for `System.CollectionsExtra.Bucket`, `App.Customers` derived from a list and `App.Lazy<int>` with mismatched identifiers.
- `./bin/dev build` passed with zero warnings and errors.
- `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-exemptions-analyzer-tests.cs` has no standalone guard and runs in CI.
- `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-parameter-analyzer-tests.cs` also runs in CI without a standalone guard. Locally, `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll` passed all 173 cases, including the new framework wrapper case with a nine-element tuple.
- `ganda repo audit --fix` passed 45 checks with zero failures and two warnings (`build-code-style` and `written-paths`).
