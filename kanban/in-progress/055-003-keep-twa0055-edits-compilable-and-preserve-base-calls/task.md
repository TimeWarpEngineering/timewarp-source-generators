# Keep TWA0055 edits compilable and preserve base calls

## Description

An offered action must preserve user code, compile, and never call the same base method twice. Treat the analyzer, marker and fix as one contract.

## Depends on

- 055-001

## Checklist

- [x] First compile valid before/after fixtures in override-calls-base-code-fix-tests.cs and reanalyze. Forward ref readonly with in; preserve ref, out, in, verbatim names and generic arguments. Decline unsafe await edits such as inside lock, including fix-all.
- [x] Keep comments and indentation for short and multiline blocks and arrow bodies. Exercise tabs, CRLF and multiple edits; verify untouched text and exactly one intended base invocation.
- [x] Then handle discarded framework ConfigureAwait chains on Task and ValueTask by symbol. Await in place only when legal or withhold the action. Retain awaited, returned and deliberately assigned cases, overloads and nested function boundaries. Cover Object overrides before removing the redundant chain walk.
- [x] Require exact OmitsBaseCallAttribute plus a nonblank reason. Qualify emitted framework types with global:: and compile with shadow System/Microsoft namespaces; retain the friend-assembly tests.
- [x] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4af2b572-c74d-477c-9d30-18485b45caf8, max-turns 500, Done — 2026-12-15T14:02:58Z
- Review oracle: general, effort 3, round 1, 2026-12-15. Open finding M1 in `review/round-1/merged.md`. Disposition waits on the fix pass.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a27a04-0271-7410-a067-fd3a8986b958, max-turns 200, artifacts general.md, merged.md — 2026-12-15T14:19:00Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session e0ba1da7-329a-437f-8393-7caa35972c31, max-turns 500, Done — 2026-12-15T14:19:53Z
- Review oracle: review-2 by reviewer-grok (grok, vendor xai, model grok-4.7), session 01a27a13-87a1-7042-97c5-1788e2a59159, general, effort 1, max-turns 80, artifacts `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md` — 2026-12-15
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session d8ced97e-345d-4315-bfaf-b29fd9de6080, max-turns 500, Done — 2026-12-15T14:42:48Z
- Review oracle: review-3 by reviewer-grok (grok, vendor xai, model grok-4.7), session 01a27a28-8593-7553-8f05-e06bba5f262b, general, effort 1, max-turns uncapped, artifacts `review/round-3/general.md`, `review/round-3/merged.md`, `review/disposition.md` — 2026-12-15

## Learnings

- Misread (round 1): `## Goal (implementer restatement)` then limited the behavior write-up to the Design regions, `AnalyzerReleases.Unshipped.md`, and `documentation/releases.md`. The checklist also requires the reference text. See `review/round-1/merged.md` M1.
- Round 2: the restatement now names `documentation/developer/reference/analyzers/override-calls-base-analyzer.md`, which matches the checklist. The page was updated in the fix pass. No remaining mismatch between the restatement and the task.
- Round 3: the restatement still matches the checklist, including the reference page. The master merge did not change the goal. No new misread.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
- Round 3: Done
## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T2, T6, T8, T13. Original checklist: A1, A7, B5 (base call), B8, D1–D2.
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-01, RR-base-02, RR-x-05, RR-base-01, RR-x-04, RR-base-03. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.

## Goal (implementer restatement)

TWA0055's analyzer, its `OmitsBaseCall` marker, and its code fix act as one contract. A code fix that the user accepts must keep their code, still compile, and leave exactly one call to the overridden base method.

Acceptance criteria:

- The fix forwards a `ref readonly` parameter as `in`. It keeps `ref`, `out`, `in`, verbatim (`@`) names, and generic type arguments, and the fixed source compiles.
- The fix is withheld, for a single diagnostic and for fix-all, when one of its edits would not compile (for example `await` inside `lock`). When it withholds, it does not fall back to inserting a second call.
- Block, single-line block, and arrow-body edits keep comments and the file's indentation (tabs or spaces, inferred width) and line endings (LF or CRLF). Text outside the edit stays the same. Fix-all with several methods in one document gives the same result.
- Test fixtures compile before and after the fix. They are reanalyzed to show no TWA0055, and they assert exactly one base invocation of the overridden method.
- A discarded `base.M().ConfigureAwait(...)` statement or async arrow body does not count as the base call. The `ConfigureAwait` match is by symbol: the framework `Task` and `ValueTask` overloads, including `ConfigureAwaitOptions`. The fix awaits that chain in place when that is legal, and withholds otherwise. Awaited, assigned, discarded-by-`_`, and argument uses still count. A non-framework `ConfigureAwait` is not unwrapped, and calls inside nested functions do not count. The analyzer and the fix share one source file for this shape, so the two cannot drift.
- `System.Object` override rows (`ToString`, `Equals`, `GetHashCode`, a destructor, a two-level chain) are pinned, and the redundant `IsDeclaredOnObject` walk is removed.
- The opt-out needs the exact simple name `OmitsBaseCallAttribute` and a reason that is not blank. Suffix look-alikes still report.
- The generated marker qualifies framework names with `global::` and still compiles when shadow `TimeWarp.System` and `TimeWarp.SourceGenerators.Microsoft` namespaces exist. The friend-assembly (CS0436) pair test stays.
- The Design regions, AnalyzerReleases.Unshipped.md, documentation/releases.md, and the reference page `documentation/developer/reference/analyzers/override-calls-base-analyzer.md` describe the new behavior.

## Results

TWA0055's analyzer, its marker, and its code fix now act as one contract. A new file, `override-calls-base-shape.cs`, defines when a base call is discarded. The analyzer project compiles it, and the code-fix project links it, so the two cannot drift. A discarded `base.M().ConfigureAwait(...)` chain (the framework `Task` and `ValueTask` overloads, matched by symbol) now reports, and the fix awaits it in place. The code fix computes its edit when it registers the action. It registers nothing when the edit would add a compiler error inside the method, such as an `await` inside `lock`. That holds for fix-all too, and the fix never falls back to inserting a second call. `ref readonly` parameters are forwarded as `in`, and type arguments come from the type parameter names. The text edits now keep comments, tab or space indentation at the file's width, and CRLF or LF line endings. When the open brace ends its line, the fix adds one line and changes nothing else. The opt-out matches only the exact simple name `OmitsBaseCallAttribute`, and the generated marker qualifies framework names with `global::`. The redundant `IsDeclaredOnObject` walk is gone, and `System.Object` override rows pin that behavior. The Design regions, `AnalyzerReleases.Unshipped.md`, and the beta.23 entry in `documentation/releases.md` describe the new behavior.

Two existing code-fix rows were removed because their fixtures were not valid C#: the parenthesized call statement `(base.SaveAsync());` and the async arrow body `=> (base.SaveAsync())` (CS0201). The new compile-before check caught both. The analyzer shape table keeps its parse-level rows for those shapes, and the new parenthesized `ConfigureAwait` receiver row covers parentheses in a valid statement. The TWA0023 attribute half of review item T8 belongs to 055-002 and is not in this change.

Fix pass 1 (review round 1 M1): the developer reference page `documentation/developer/reference/analyzers/override-calls-base-analyzer.md` now matches the analyzer and the fix. The Reported section says a discarded framework `ConfigureAwait` chain on `Task` or `ValueTask` does not count. The Opt out section says the match is the exact simple name `OmitsBaseCallAttribute` and the reason must be nonblank. The Code fix section says `ref readonly` is forwarded as `in`, a discarded `ConfigureAwait` chain is awaited in place, comments, indentation, and line endings are kept, and no action is offered when the edit would add a compiler error.

Merge with master (resume after PR #68 conflicted once 055-005 landed): `origin/master` is merged into this branch. In `AnalyzerReleases.Unshipped.md` the TWA0053 and TWA0054 rows come from master (directive region names, 4/2/2 date widths) and the TWA0055 row comes from this task. `program.cs` keeps master's `ContextRegionTests` and `CommentDatingTests` registrations next to this task's `OverrideCallsBaseCodeFixFidelityTests`. No code conflict needed a hand edit.

Review disposition: clean, after 3 rounds. Roster: general. Effort 3 in round 1 (1761 lines), effort 1 in round 2 (98-line fix delta), and effort 1 in round 3 (master merge). Counts: suggestion 1 fixed, 0 open, 0 wontfix; bug 0; nit 0. M1 is fixed. Round 3 found no new finding. No escalation. Paths: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`, `review/round-3/merged.md`, `review/disposition.md`.

### How to validate

Gates (run on the final tree):

- `./bin/dev build`: succeeded, 0 errors, 0 warnings.
- The analyzer tests are one console project. It is not a standalone runfile (no `#if !JARIBU_MULTI` guard), and `./bin/dev test` takes no `files` parameter. The edited and added files below were run together through the built console, `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`: Passed 123, Failed 0. CI runs the full `./bin/dev test`.
  - `tests/timewarp-source-generators-analyzer-tests/override-calls-base-analyzer-tests.cs` (runner; reads both shape tables): PASS "shapes match the table".
  - `tests/timewarp-source-generators-analyzer-tests/override-calls-base-analyzer-shapes.cs` (`WithBase` made internal): PASS through the runner.
  - `tests/timewarp-source-generators-analyzer-tests/override-calls-base-analyzer-chain-shapes.cs` (new: ConfigureAwait, attribute look-alike, and System.Object rows): PASS through the runner.
  - `tests/timewarp-source-generators-analyzer-tests/override-calls-base-code-fix-tests.cs`: PASS "shapes match exact output" and "non-async Task and ValueTask offer no fix".
  - `tests/timewarp-source-generators-analyzer-tests/override-calls-base-code-fix-fidelity-tests.cs` (new): PASS "fix keeps comments, indentation, and line endings", "fix-all edits several overrides and skips an illegal one", and "fix is withheld where await is illegal".
  - `tests/timewarp-source-generators-analyzer-tests/override-calls-base-code-fix-harness.cs` (new helper): exercised by the two code-fix files above.
  - `tests/timewarp-source-generators-analyzer-tests/omits-base-call-attribute-generator-tests.cs`: PASS "marker generator exempts without a stub" (friend-assembly CS0436 pair kept) and "marker compiles beside shadow System and Microsoft namespaces".
- `./bin/dev deps check`: not run. No package reference changed.
- Fix pass 1 changed one Markdown file and no code or test file. The build and test results above still describe the compiled tree, so no gate was rerun.
- After the master merge (integrated tree): `./bin/dev build` succeeded, 0 warnings, 0 errors. The analyzer console `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`: Passed 136, Failed 0 (123 from this task plus master's context-region and comment-dating rows). All the TWA0055 rows listed above PASS again.

Smoke:

1. `./bin/dev build`, then run `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`.
2. Expect `Passed: 136  Failed: 0`. Expect the rows above to show PASS, including the three fidelity cases and the shadow-namespace marker case.
3. Every code-fix row checks five things: the source compiles before the fix; the output matches exactly (so the text outside the edit is unchanged); the output compiles; reanalysis shows no TWA0055; each fixed override has exactly one direct base call of the overridden method. Fidelity rows run as written and again with tabs, four spaces, CRLF, and tabs with CRLF.

## Parked

2026-12-15 at ci: No CI checks ran on PR #68 into master (waited 10m; saw no workflow run for head 1ad1b53); a workflow on master triggers pull_request, but no check registered; the usual cause is a paths filter on that pull_request trigger, which is off the CI standard (one workflow.yml, no paths on pull_request, so every pull request reports CI). Fix: run ganda repo audit in that repo (check workflow-file) and land its fix. Refusing merge. Exception only: --allow-no-ci merges unverified.

No failing command output.

## Resume note

2026-12-15: GitHub reports [PR #68](https://github.com/TimeWarpEngineering/timewarp-source-generators/pull/68) conflicts with master after 055-005 merged. Fetch and merge origin/master into this task branch, preserving both sides' entries in `source/timewarp-source-generators/AnalyzerReleases.Unshipped.md` and all test registrations. Check the integrated build and analyzer tests and record the results. Keep the normal review and CI gates; the workflow trigger needs no change.
