# Correct TWA0023 parameter coverage before automated renames

## Description

Make TWA0023 identify the right symbols once. Task 054 owns the rename provider; this task changes only diagnostic classification and its tests.

## Goal (implementer restatement)

TWA0023 has to report each declaration it owns exactly once, so task 054's rename provider can trust it.
Only diagnostic classification and its tests change here.

Acceptance:

- Explicit receivers are not checked: the `this` parameter of a classic extension method and the
  receiver of a C# 14 `extension(...)` block. Other parameters of those members are checked.
  `IsThis` is the hidden instance parameter, so it is not the receiver test.
- Lambda, anonymous-method and local-function parameters are checked (the Design says they are in).
- A partial method or constructor pair reports once, on the defining declaration, within one file
  and across two files. A partial property pair reports once too.
- Exact count and span fixtures cover ordinary parameters, record positional and primary-constructor
  parameters, catch variables, out parameters, out-var, deconstruction and `is` designations.
- Interface, override and discard exemptions still hold. Operators, conversions and delegate
  parameters keep their current treatment (reported); no new exclusion.
- The opt-out matches the exact simple name `TypeStemIdentifierAttribute` with a nonblank constant
  reason. A suffixed look-alike (`MyTypeStemIdentifierAttribute`) does not suppress. No Attributes
  assembly reference.
- The Design region, the reference page and the unshipped release note agree with the tested behavior.

## Depends on

- 055-001

## Checklist

- [x] Start with count and span fixtures for classic this receivers, extension blocks, ordinary parameters, lambdas, local functions and partial method pairs. IsThis describes a hidden parameter. Skip explicit receivers, check in-scope declarations, and avoid duplicate diagnostics for a partial pair. Record any differences from the earlier scratch results.
- [x] Exercise positional records, catch variables inside analyzed snippets, out-var and deconstruction. Keep existing interface, override and discard exemptions. Pin current operator and conversion treatment without inventing new exclusions.
- [x] Require the exact TypeStemIdentifierAttribute simple name with a nonblank reason. Confirm suffix look-alikes do not suppress TWA0023. Do not add an Attributes assembly dependency.
- [x] Compare results across single and multi-file inputs. Update the rule Design and reference to agree with the verified behavior.
- [x] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 48898ac6-7611-4020-8c9f-8afda83a648b, max-turns 500, Done — 2026-12-15T14:00:42Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 6f8ddf65-60cb-4116-8da3-b0708317230b, max-turns 500, Done — 2026-12-15T14:02:32Z
- Review oracle round 1: general (grok), effort 3, turn cap 200, 2026-12-15. Open findings M1 (bug) and M2 (suggestion) in `review/round-1/merged.md`. Disposition not written.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a27a03-a189-7843-b9d4-a76e08e35275, max-turns 200, artifacts general.md, merged.md — 2026-12-15T14:16:29Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 001748c6-65f9-4847-b9c3-8543f14cfb8f, max-turns 500, Done — 2026-12-15T14:20:01Z
- Review oracle round 2: general (grok), effort 2, turn cap 120, 2026-12-15. No new findings. M1 and M2 carried as fixed. Disposition clean in `review/disposition.md`. No vendor session id was exposed.
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 04647468-9ed7-42ee-bdfc-73f0537456f6, max-turns 500, Done — 2026-12-15T15:03:37Z
- Review oracle round 3: general (grok), effort 1, turn cap 80, 2026-12-15. No new findings. M1 and M2 carried as fixed. Disposition clean in `review/disposition.md`. No vendor session id was exposed.

## Review

- Round 1: Blocked — open M1, M2; both fixed in fix pass 2
- Round 2: Done
- Round 3: Done
## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T3, T8. Original checklist: A2–A4, B5 (type stem).
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-03, RR-stem-02, RR-stem-03, RR-base-01. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.

## Results

TWA0023 now reports each declaration it owns once. Parameters have one owner, a `SyntaxKind.Parameter`
node action, which replaces the `Parameter` symbol action. Lambda, anonymous-method and local-function
parameters are now checked, as the Design already said. The explicit receiver of a classic extension
method (parameter 0 when `IsExtensionMethod`) and of an `extension(...)` block (`ContainingSymbol` is a
named type with `IsExtension`) is skipped; the `IsThis` check is gone because it describes the hidden
instance parameter. A partial method, constructor or property pair reports once, on its defining
declaration, also when the implementation is generated code. The analyzer driver runs no syntax
node action inside the defining part of a partial constructor, so a `NamedType` symbol action owns
partial-constructor parameters and reports at the defining `ParameterSyntax`. The opt-out matches only the
exact simple name `TypeStemIdentifierAttribute` with a nonblank reason; `MyTypeStemIdentifierAttribute`
no longer suppresses. Operator, conversion and delegate parameters are still reported (pinned, no new
exemption). The Design region, the reference page and the unshipped release note match the tests.

Differences from the earlier scratch results (parent task A2–A4), measured with a probe on the
pre-change analyzer:

- A2, A3 and A4 reproduced: the classic `this` receiver and the `extension(HttpClient c)` receiver were
  reported; lambda and local-function parameters gave nothing; a partial method pair gave two
  diagnostics, in one file and across two files, and with different names in each part.
- New: a partial property pair also gave two diagnostics. It is fixed the same way (skip the
  implementing part).
- New: a partial constructor pair gave one diagnostic, not two. The analyzer driver runs no syntax
  node action inside the defining part of a partial constructor (fix pass 2 confirmed it: with the
  implementing part skipped the pair reported nothing). A `NamedType` symbol action reads
  `InstanceConstructors`, takes each pair's `PartialDefinitionPart ?? constructor`, and reports its
  parameters at the defining identifier. The `Parameter` node action skips both constructor parts.
- A `MyTypeStemIdentifierAttribute` look-alike suppressed TWA0023, confirming RR-stem-01.
- Records, primary constructors, catch, out, out-var, deconstruction and `is` designations already
  reported once each; they are now pinned with exact spans.

A generated implementation (`// <auto-generated/>`) leaves the defining method, constructor and
property flagged. A generated definition reports nothing: the driver drops a diagnostic located in
generated code, and the user-written implementing part is not the owner.

The skip set (primitives, value-like types, OneOf and untyped boxes) moved out of
`type-stem-identifier-analyzer.cs` into `type-stem-skip-set.cs` (`TypeStemSkipSet`) with its Design
text, so the analyzer file stays under the 500-line source cap (525 → 367 lines; the new file is 173).

### How to validate

Smoke: `./bin/dev build`, then run the analyzer test project (`./bin/dev test` in CI) and look at the
`TWA0023` cases.

Expect: all 135 analyzer cases pass, including the 16 new ones in
`type-stem-identifier-parameter-analyzer-tests.cs` and `type-stem-identifier-declaration-analyzer-tests.cs`.
Against the first pre-change analyzer, the receiver, lambda, local-function, nested-function,
partial method, partial property, split-file, single-vs-split and opt-out look-alike cases fail.
The records and primary constructors, designations, and operators, conversions and delegates cases
pin unchanged behavior. The partial constructor case expects one TWA0023 on the defining
`HttpClient defined`, and the generated-implementation case expects the definition file still flagged
for `a`, `b` and `Client`.

Gates run on the committed tree:

- `./bin/dev build`: succeeded, 0 warnings, 0 errors.
- The test files are not standalone runfiles (no `#if !JARIBU_MULTI` guard); they are cases in the
  `timewarp-source-generators-analyzer-tests` console project, and `./bin/dev test` has no file
  parameter. The project's built output was run once:
  `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`:
  Passed 133, Failed 0. That covers:
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-parameter-analyzer-tests.cs`: 10 cases pass.
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-declaration-analyzer-tests.cs`: 4 cases pass.
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-test-fixture.cs` (new `FlagFiles`): all TWA0023 cases using it pass.
  - `tests/timewarp-source-generators-analyzer-tests/program.cs` (registration): 133 cases run.
- The full `./bin/dev test` was not run here; CI runs it on the pull request.
- `./bin/dev deps check`: not needed, no package reference changed.

Fix pass 1 (verify: `source-file-line-cap`, analyzer file 525 lines), on the tree with the split:

- `./bin/dev build`: succeeded, 0 warnings, 0 errors.
- `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`:
  Passed 133, Failed 0 (all TWA0023 cases in `type-stem-identifier-*-analyzer-tests.cs`; no test file edited).

Fix pass 2 (review round 1 M1, M2), on the committed tree:

- `./bin/dev build`: succeeded, 0 warnings, 0 errors.
- `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`:
  Passed 135, Failed 0. Edited test file:
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-parameter-analyzer-tests.cs`: 12 cases pass,
    including the renamed `PartialConstructorPair_Should_ReportDefinitionOnce` (defining span, names differ),
    the new `GeneratedImplementation_Should_ReportDefinition` and `GeneratedDefinition_Should_NotReport`, and
    the cross-file and single-vs-split cases now expecting the constructor flag in `Definition.cs`.
- `./bin/dev deps check`: not needed, no package reference changed.

Merge with master (resume after PR #69 conflicts), on the merged tree:

- `git merge origin/master`: two conflicts. `AnalyzerReleases.Unshipped.md` keeps master's TWA0004 line
  (`# region Purpose` counts) and this task's TWA0023 line; every sibling entry (TWA0053, TWA0054, TWA0055)
  is kept. This task file kept its resume note. `program.cs` merged cleanly with both new TWA0023
  registrations (`TypeStemIdentifierParameterAnalyzerTests`, `TypeStemIdentifierDeclarationAnalyzerTests`)
  and master's `ContextRegionTests`.
- `./bin/dev build`: succeeded, 0 warnings, 0 errors.
- `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`:
  Passed 152, Failed 0 (this task's 135 plus master's new cases). No test file edited by the merge.
- `./bin/dev deps check`: not needed, no package reference changed.

### Review

Rounds: 3. Roster: general. Round 1 effort 3, turn cap 200. Round 2 effort 2, turn cap 120, scoped to the fix since round 1 (`ddb3b25`). Round 3 effort 1, turn cap 80, scoped to the delta since round 2 (merge `ffe3008` of origin/master, plus the park, resume, and land notes).

Final counts: bug 1 fixed, suggestion 1 fixed, nit 0. Open: 0.

Disposition: clean. M1 (a partial constructor reported the implementing parameter) and M2 (the Design and the reference cited CS8826 for the other part) are fixed. Round 2 and round 3 found no new issues. No wontfix and no escalation.

Paths: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/round-3/general.md`, `review/round-3/merged.md`, `review/disposition.md`.

The Goal restatement matches the original checklist and parent finding A4 (skip the implementation of a partial pair). The defining-constructor clause is that rule applied to constructors, not a misread. No `## Learnings` entry.

## Parked

2026-12-15 at ci: No CI checks ran on PR #69 into master (waited 10m; saw no workflow run for head 57aa738); a workflow on master triggers pull_request, but no check registered; the usual cause is a paths filter on that pull_request trigger, which is off the CI standard (one workflow.yml, no paths on pull_request, so every pull request reports CI). Fix: run ganda repo audit in that repo (check workflow-file) and land its fix. Refusing merge. Exception only: --allow-no-ci merges unverified.

No failing command output.

## Resume note

2026-12-15: GitHub reports [PR #69](https://github.com/TimeWarpEngineering/timewarp-source-generators/pull/69) conflicts with master after sibling merges. Fetch and merge origin/master into this task branch, preserving all sibling and task entries in `source/timewarp-source-generators/AnalyzerReleases.Unshipped.md`, all test registrations, and other intended changes. Check the integrated build and analyzer tests and record the results. Keep the normal review and CI gates; the workflow trigger needs no change.
