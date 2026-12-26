# Delete checks that cannot fire in TWA0023 and TWA0055, and test comma lists

## Description

TWA0023 and TWA0055 contain checks that can never fire. They suggest exemptions that the rules do not have. The comma in the list options has no test.

## Depends on

- 066

## Checklist

- [x] **RR-typestem-03:** A dozen guards test for things that cannot reach them.
  Several guards in `source/timewarp-source-generators/type-stem-identifier-analyzer.cs` cannot fire, because the action starts from source syntax. They
  suggest exemptions the rule does not have.

  - **Delete:** the `<` name checks, the implicit checks on parameters and locals, the indexer-accessor, event and setter
    checks (`:277-284`), the discard check for constructor parameters (`:162`, repeated at `:243`), and the helpers
    `IsCompilerGeneratedName` and `SetterValueParameterName` once nothing uses them.
  - **Keep:** the partial-constructor set and `PartialDefinitionPart ??` (`:153-158`), until it is shown independently how
    `InstanceConstructors` lists a partial pair. Also keep the indexer check at `:262`, which does fire, and the implicit
    checks on fields and properties.
  - **Tests first:** add setter, event and indexer cases. None exists today.
  - **Impact, narrowed:** misleading exemption logic and repeated checks. No performance gain is claimed.
  - **Overruled:** the raiser's claim that the set is dead rests on a probe that is not in the tree. Both challengers rejected
    it as proof.
- [x] **RR-typestem-04:** Evidence gap: query range variables and tuple element names are never checked and nothing says why.
  - Where: `source/timewarp-source-generators/type-stem-identifier-analyzer.cs:13-17,40-52`; `documentation/developer/reference/analyzers/type-stem-identifier-analyzer.md:23-33`.
  - Fix: add both to the "Out" list and the reference page. Do not extend the rule: range variables are rare, and a tuple element has no attribute to opt out with.
  - Note: Evidence gap. Add both forms to the "Out" list; do not extend the rule
- [x] **RR-basecall-03:** `exempt_methods` and `allowed_prefixes` split on a `;` that cannot arrive; the comma has no test.
  `exempt_methods` and `allowed_prefixes` split on `;` and `,`. The compiler cuts an
  `.editorconfig` value at the first `;`, so only the comma can work, and no test uses a comma.

  - **Locations:** `source/timewarp-source-generators/override-calls-base-analyzer.cs:121`; `source/timewarp-source-generators/comment-region-analyzer.cs:12,162`.
  - **Fix:** split on `,` only, in both places. Give each option a two-entry test, and pass the option text through Roslyn's
    `AnalyzerConfig` parser in the test driver, so that a test cannot use a value no file can produce.
  - **No shared list reader.** Two boundary reviews suggested one. If RR-filerules-01 and RR-filerules-02 are accepted, only
    these two one-line splits remain.
- [x] **RR-basecall-04:** Every method is bound before the `override` check; two redundant guards.
  - Where: `source/timewarp-source-generators/override-calls-base-analyzer.cs:67-68,80-81`.
  - Fix: return early when `syntax.Modifiers` has no `OverrideKeyword`, and delete lines 80 and 81. The change is a net deletion, so it is worth making even if the time saved is small. The `OverriddenMethod` null check on line 82 stays, for an override that does not compile.
  - Note: `:67-68` binds before `:80-81` filters. Accepted as a deletion; the time saved is a hypothesis

## Notes from the review

- Add the setter, event and indexer tests first. Then delete.
- Keep the partial-constructor set, `PartialDefinitionPart ??` (`:153-158`), the indexer check at `:262`, and the implicit checks on
  fields and properties.
- Claim no speed gain. None was measured.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T8 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
