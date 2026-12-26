## Session

- Implementation: Codex, task 069 (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:17:03Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session b122a40e-9018-4593-a3d9-ee4f485d90bf, max-turns 80, artifacts verdict.json — 2026-12-26T17:18:50Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:20:41Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:23:25Z

## Goal (implementer restatement)

Delete checks that cannot fire in TWA0023 and TWA0055, and test comma lists

- **RR-typestem-03:** A dozen guards test for things that cannot reach them. Several guards in `source/timewarp-source-generators/type-stem-identifier-analyzer.cs` cannot fire, because the action starts from source syntax. They suggest exemptions the rule does not have.

  - **Delete:** the `<` name checks, the implicit checks on parameters and locals, the indexer-accessor, event and setter checks (`:277-284`), the discard check for constructor parameters (`:162`, repeated at `:243`), and the helpers `IsCompilerGeneratedName` and `SetterValueParameterName` once nothing uses them.
  - **Keep:** the partial-constructor set and `PartialDefinitionPart ??` (`:153-158`), until it is shown independently how `InstanceConstructors` lists a partial pair. Also keep the indexer check at `:262`, which does fire, and the implicit checks on fields and properties.
  - **Tests first:** add setter, event and indexer cases. None exists today.
  - **Impact, narrowed:** misleading exemption logic and repeated checks. No performance gain is claimed.
  - **Overruled:** the raiser's claim that the set is dead rests on a probe that is not in the tree. Both challengers rejected it as proof.
- **RR-typestem-04:** Evidence gap: query range variables and tuple element names are never checked and nothing says why.
  - Where: `source/timewarp-source-generators/type-stem-identifier-analyzer.cs:13-17,40-52`; `documentation/developer/reference/analyzers/type-stem-identifier-analyzer.md:23-33`.
  - Fix: add both to the "Out" list and the reference page. Do not extend the rule: range variables are rare, and a tuple element has no attribute to opt out with.
  - Note: Evidence gap. Add both forms to the "Out" list; do not extend the rule
- **RR-basecall-03:** `exempt_methods` and `allowed_prefixes` split on a `;` that cannot arrive; the comma has no test. `exempt_methods` and `allowed_prefixes` split on `;` and `,`. The compiler cuts an `.editorconfig` value at the first `;`, so only the comma can work, and no test uses a comma.

  - **Locations:** `source/timewarp-source-generators/override-calls-base-analyzer.cs:121`; `source/timewarp-source-generators/comment-region-analyzer.cs:12,162`.
  - **Fix:** split on `,` only, in both places. Give each option a two-entry test, and pass the option text through Roslyn's `AnalyzerConfig` parser in the test driver, so that a test cannot use a value no file can produce.
  - **No shared list reader.** Two boundary reviews suggested one. If RR-filerules-01 and RR-filerules-02 are accepted, only these two one-line splits remain.
- **RR-basecall-04:** Every method is bound before the `override` check; two redundant guards.
  - Where: `source/timewarp-source-generators/override-calls-base-analyzer.cs:67-68,80-81`.
  - Fix: return early when `syntax.Modifiers` has no `OverrideKeyword`, and delete lines 80 and 81. The change is a net deletion, so it is worth making even if the time saved is small. The `OverriddenMethod` null check on line 82 stays, for an override that does not compile.
  - Note: `:67-68` binds before `:80-81` filters. Accepted as a deletion; the time saved is a hypothesis

### Notes from the review

- Add the setter, event and indexer tests first. Then delete.
- Keep the partial-constructor set, `PartialDefinitionPart ??` (`:153-158`), the indexer check at `:262`, and the implicit checks on fields and properties.
- Claim no speed gain. None was measured.

### Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Blocked — open M3
- Round 3: Done
## Notes

Verified the cited guards and splits against the claimed source. Added the setter, event and indexer cases before deleting the guards. Each case expects diagnostics on the named locals inside the accessors. The partial-constructor set, definition lookup, indexer parameter check and implicit field and property checks remain.

## Results

TWA0023 drops unreachable checks and documents why query range variables and tuple element names are outside the rule. TWA0055 checks for the override modifier before binding and retains the unresolved override guard. TWA0053 and TWA0055 now split their list options only on commas. Tests use Roslyn to parse two entries followed by a semicolon comment, so the comment cannot grant another exemption.

### How to validate

- Smoke — Run `./bin/dev build`, then `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`.
- Expect — Only the accessor locals trigger TWA0023. Both configured prefixes and both exempt methods are accepted. The text after each semicolon grants no exemption.
- `./bin/dev build` passed with zero warnings and errors.
- The analyzer console command above passed all 169 cases. The following files lack `#if !JARIBU_MULTI` and run together in the console here and in CI.
- `type-stem-identifier-parameter-analyzer-tests.cs` passed the setter, event, indexer and partial pair cases.
- `comment-region-analyzer-tests.cs` passed the two-prefix replacement case.
- `override-calls-base-analyzer-shapes.cs` passed the exemption case with only Close reported.
- `analyzer-test-driver.cs` supplied Roslyn-parsed options for both lists.
- `ganda repo audit --fix` passed 45 checks with zero failures and two advisory warnings (`build-code-style` and `written-paths`).

#### Round 1 fixes

- M1 — Checked both reference pages against the comma-only splits. Both explain that the compiler ends the value at the first semicolon. Release history is unchanged.
- M2 — Checked the TWA0055 design comment against the registration. Only method declarations reach the action, which excludes destructors and accessors.
- `./bin/dev build` passed with zero warnings and errors. This pass changed only prose and touched no test files. Neither finding named a test file to rerun.
- `ganda repo audit --fix` passed with 44 checks, zero failures and three advisories (build code style, the live task 070 kitchen and written paths).

#### Round 2 fix

- M3 — Checked the Design comment against all three split calls. TWA0038 accepts both separators, TWA0053 accepts only commas, and a comma remains literal in an excluded_files basename.
- `./bin/dev build` passed with zero warnings and errors. Only a comment changed. M3 named no test file and this pass touched none.
- `ganda repo audit --fix` passed 45 checks with zero failures and two warnings (`build-code-style` and `written-paths`).

### Review disposition

- Outcome: clean, after 3 rounds at effort 1 (roster: general).
- Final counts: 0 open, 3 fixed (M1 suggestion, M2 nit, M3 nit), 0 wontfix.
- Record: `review/review-framework.md` and `review/round-3/merged.md`.
