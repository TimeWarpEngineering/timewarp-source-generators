# Measure analyzer hot paths before changing registration

## Description

Separate repeated work visible in source from costs that matter on real TimeWarp inputs. A measured no-change outcome is valid.

## Goal (implementer restatement)

The 055 review flagged two unmeasured performance hypotheses: RR-x-09 (TW0007 re-reads tree
options, roots and exclusions for every using directive; TW0001 enumerates every compilation tree
upstream of incremental caching) and RR-stem-04 (TWA0023 runs the implicit-interface lookup once
per parameter instead of once per method). The goal is to measure these on reproducible inputs
before touching registration, and to change code only where the numbers show a cost worth paying
for. "Measured, no change" is an acceptable outcome.

Acceptance criteria:

- A reproducible harness in the repo records, for each scenario, invocation counts, incremental
  step reuse (TW0001), allocations and timings: a one-tree edit of a many-tree compilation,
  import-heavy trees with and without configured `excluded_files`, and interface-heavy types with
  multi-parameter public methods. It also compares the TWA0004 Purpose traversal
  (`DescendantNodes(descendIntoTrivia)` vs a directive walk) because it is a whole-tree walk.
- Real TimeWarp source (a sibling checkout) is measured as well as synthetic worst cases, so a
  decision rests on inputs the org actually builds.
- Any hoist or registration change is made only when the data justifies it; otherwise the current
  registration stays and Results says why. A TW0001 analyzer alternative is compared with
  evidence (cost and parity) and kept out unless it is better.
- If code changes, parity of diagnostics, locations, configured severity, suppressions,
  generated trees and exemptions is checked, and Design text is updated; no suppression is
  removed unless its reason is gone.
- Results records before/after numbers, the decisions, the unchanged paths, and the gates run
  (`./bin/dev build` and the covering test files), with no unmeasured performance claims.

## Depends on

- 055-002
- 055-004
- 055-005

## Checklist

- [x] Record reproducible baseline inputs, invocation counts, incremental step reuse, allocations and timings for a one-tree edit, import-heavy trees with and without exclusions, and interface-heavy multi-parameter methods. Compare Purpose directive traversal if warranted.
- [x] Only hoist repeated work when the measurements justify it. Do not assume all TW0001 outputs rerun. Compare an analyzer alternative only with evidence; retain current registration if it is not an improvement.
- [x] Check parity of diagnostics, locations, configured severity, suppressions, generated trees and exemptions. Remove any obsolete suppression only if its underlying reason disappears.
- [x] Record before/after data and decisions in Results, including any unchanged paths. Avoid speculative performance claims.
- [x] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 8f621d50-8f4c-4242-8669-60fe0617f2c0, max-turns 500, Done — 2026-12-15T15:55:50Z
- Review oracle: general reviewer, effort 3, round 1, 2026-12-15. Open findings M1, M2, M3 in `review/round-1/merged.md`. Session id was not exposed to this run.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a27a6b-81ce-7132-bcfa-6da1fddac713, max-turns 200, artifacts general.md, merged.md — 2026-12-15T16:06:54Z
- Implement-fix-2 oracle: implementer-claude (claude-opus-5-5), 2026-12-15. Fixed M1, M2; M3 wontfix (walk rules forbid the full `./bin/dev test`; recorded under Gates). Markdown-only pass, so the earlier `./bin/dev build` result stands for this tree's code.
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 44ea75cf-c89b-452d-be4f-8c66584eb4eb, max-turns 500, Done — 2026-12-15T16:08:35Z
- Implement-fix-2 oracle (resume): implementer-claude (claude-opus-5-5), 2026-12-15. Recorded the independent `./bin/dev test` run (exit 0) under Gates and moved M3 to fixed. Checklist wording left as written. Markdown-only pass.
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 91126b91-4136-4a62-9d73-b68c67dd5e05, max-turns 500, Done — 2026-12-15T16:13:30Z
- Review oracle: review-2 by reviewer-grok (grok, vendor xai, model grok-4.7), effort 1, general, 2026-12-15. M1, M2, and M3 confirmed fixed. Disposition clean. Session id was not exposed to this run.
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a27a82-14fd-7511-b079-e6d18c4b46db, max-turns 500, Done — 2026-12-15T16:25:29Z

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T17. Original checklist: C1–C3.
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-09, RR-stem-04. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.

## Learnings

- Misread: the restatement's acceptance line records the gates as `./bin/dev build` and the covering test files. The original checklist also requires a recorded `./bin/dev test` run. Results names those files and says CI runs them (M3). Fixed by recording the independent `./bin/dev test` run (exit 0) under Gates.
- Review M1: the TWA0004 rule-time cells in findings.md and Results were retyped, not taken from the
  raw log, and a grep count (976/599) was quoted that the log does not hold. Fixed by recomputing
  every summary cell from `results-2026-12-15.md` and deleting the unlogged count.
- Review M2: the ganda TW0001 cell quoted the minimum and dropped the cold-run median. Summaries now
  quote the median from the same raw row and show the minimum beside it.
- Misread: the restatement says a TW0001 analyzer alternative is compared on cost and parity and kept out unless it is better. The original checklist says to compare an alternative only with evidence and to keep the current registration when it is not an improvement. It does not require the alternative to be built. The implementation did not build one, which matches the original checklist.

## Results

The 055 review's hot-path hypotheses (RR-x-09, RR-stem-04) are now measured on three real TimeWarp
sources and on synthetic worst cases, and no analyzer behavior or registration changes. Every
measured rule cost on real source is at most 1.2% of the binding it runs beside. Only the ganda
TW0001 cold-run median reaches that (27.0 ms against 2274 ms); its minimum and every other median
are under 0.5%. Every proposed hoist would save under 1 ms per full analysis of the largest repo:

- TW0001 cold cost is about 5 µs per tree (the ganda cold-run median is 13.7 µs a tree; the
  incremental table's cold medians on the same input are about 5 µs). An edited or appended tree reruns the rule for that tree
  only, so the claim that "all outputs rerun" is false. Removing or inserting a tree reruns every
  later tree, and that costs no more than a cold run.
- A TW0007 per-tree hoist could save at most 0.13 ms on ganda and 0.87 ms on architecture.
- A TWA0023 per-method lookup cache would save 0.19–0.85 ms, because real methods average about two
  checked parameters.
- A directive-only walk for TWA0004 is microseconds faster on compliant files. On files without
  Purpose it is about a quarter faster, with the same allocation.

The change adds the reproducible measuring harness `spikes/analyzer-hot-paths/` with its findings
and raw tables. It adds comment-only Design notes to the four analyzers, so later reviews see the
measured decision. It also adds a pointer on 055-009, which owns the TW0001 reference page's
"only re-analyzes changed files" claim.

### Measurements

- Harness: `spikes/analyzer-hot-paths/`. It wraps the shipped analyzers' actions in a probe for
  count, time and allocations, counts `GetOptions(tree)` as invocations, and tracks the TW0001 generator
  steps. It has no product dependency beyond a ProjectReference and is not in the solution.
- Summary and decisions: [findings.md](../../../spikes/analyzer-hot-paths/findings.md). Raw tables
  and exact commands: [results-2026-12-15.md](../../../spikes/analyzer-hot-paths/results-2026-12-15.md).
- Inputs:
  - timewarp-nuru `source/` (483 trees, c6f84d42), timewarp-ganda `source/` (1965 trees, af653b540)
    and timewarp-architecture `source/` (1534 trees, 4ea6ae6c0).
  - Synthetic: 1000 trees; 200 files × 5 or × 40 usings, with and without `excluded_files`; and
    interface-heavy types with 6 or 12 parameters.

| Path | Real-source cost per full analysis | What a hoist or change could save | Decision |
|---|---|---|---|
| TW0001 cold (median; ganda minimum 9.1 ms) | 2.3 / 27.0 / 8.1 ms (4.7 / 13.7 / 5.3 µs, 5 KB a tree) vs 0.7–2.3 s binding | — | Keep the generator. An edit reruns 1 tree. Removal reruns later trees (≤ cold). |
| TW0007 | 0.017 / 0.55 / 5.4 ms | ≤ 0.13 / 0.87 ms of decision work | No hoist. |
| TWA0023 lookup | 0.35 / 1.54 / 0.83 ms | 0.19 / 0.85 / 0.42 ms | No per-method cache. |
| TWA0004 | 0.81 / 7.5 / 7.0 ms when compliant | µs per file; ≈25% only on Purpose-less files | Keep the node walk. |

(Order of each cell: nuru / ganda / architecture.)

Unchanged paths: TW0001 registration, TW0007 per-using registration, TWA0023 per-parameter lookup
and the TWA0004 traversal. The analyzer alternative for TW0001 was not built. There is no rerun cost
for it to remove, and building it would put the generated-code and severity parity at risk.

Parity: the product code changes only in comments, so diagnostics, locations, configured severity,
suppressions, generated trees and exemptions are unchanged by construction. No suppression was added
or removed. The spike follows the analyzer-failure-tests precedent: its helper analyzers derive
from a shipped analyzer, and the no-op generator has no `[Generator]` attribute, so it declares no
compiler extension and needs no NoWarn.

Limits: one machine, so read ratios rather than exact microseconds. NuGet types do not bind in the
real inputs. The TWA0023 action totals include binding that `GetDeclaredSymbol` triggers. The spike
is not built by CI.

### Gates

- `./bin/dev build`: succeeded, 0 warnings, 0 errors.
- `dotnet build spikes/analyzer-hot-paths/analyzer-hot-paths.csproj -c Release`: succeeded, 0
  warnings (the spike is outside the solution).
- `./bin/dev test`: exit 0. Run by an independent verification outside the walk on the clean
  claimed worktree at `22e78d1` (see Resume note): generator console succeeded, analyzer tests
  165 passed / 0 failed, dev CLI tests 35 passed / 0 failed. Later commits change only `task.md`
  and the review record, so this result stands for the committed code. The walk itself does not run
  the full suite; CI runs it again on the pull request.
- Test files covering the edited analyzers. Each is not a standalone runfile (no `#if !JARIBU_MULTI`
  guard): it runs in the analyzer-tests console, which the `./bin/dev test` run above passed (165 / 0). The source edits are comments only.
  - `tests/timewarp-source-generators-analyzer-tests/global-usings-rule-analyzer-tests.cs`: not standalone; passed in the `./bin/dev test` analyzer console.
  - `tests/timewarp-source-generators-analyzer-tests/file-name-rule-analyzer-tests.cs`: not standalone; passed in the `./bin/dev test` analyzer console.
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-parameter-analyzer-tests.cs`: not standalone; passed in the `./bin/dev test` analyzer console.
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-interface-analyzer-tests.cs`: not standalone; passed in the `./bin/dev test` analyzer console.
  - `tests/timewarp-source-generators-analyzer-tests/purpose-region-analyzer-tests.cs`: not standalone; passed in the `./bin/dev test` analyzer console.
- `./bin/dev deps check`: not applicable. No package reference changed in product projects. The spike
  references only centrally managed packages.

### How to validate

Smoke:

```bash
dotnet build spikes/analyzer-hot-paths/analyzer-hot-paths.csproj -c Release
R=$HOME/worktrees/github.com/TimeWarpEngineering
DOTNET_TieredCompilation=0 dotnet spikes/analyzer-hot-paths/bin/Release/net11.0/analyzer-hot-paths.dll \
  --real nuru=$R/timewarp-nuru/master/source --section tw0001 --iterations 3 --runs 2
```

Expect:

- In the "TW0001 incremental reuse" table, `edit one tree (middle)` and `append one tree` show 1
  `AnalyzeFileNaming` call, `no change` shows 0, and `remove first tree` shows one call per remaining
  tree.
- The TW0001 cold row costs a few ms against hundreds of ms of `compilation.GetDiagnostics()` in the
  scale table.
- With `--section tw0007` the nuru rows show 0 B per call (only global usings). With
  `--section twa0023` the nuru "Parameters per method" is about 2.
- `./bin/dev build` passes, and `./bin/dev test` passes (165 analyzer tests, 35 dev CLI tests), since
  the analyzers changed only in comments.

### Review disposition

Round 2 (general, effort 1) confirmed round 1's three findings fixed and raised none. Counts: bug 2 fixed, suggestion 1 fixed, nit 0, open 0, wontfix 0. Disposition: clean. This review did not re-run build, test, or audit. Paths: `review/review-framework.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Parked

2026-12-15 at implement: undeclared write of brief at implement

No failing command output.

## Resume note

2026-12-15: Independent verification on the clean claimed worktree at `22e78d1870cf9a0221cb495b17f73f8fb1057743` ran `./bin/dev test` outside the implementation walk. Exit 0; generator console succeeded, analyzer tests 165 passed / 0 failed, dev CLI tests 35 passed / 0 failed. The worktree remained clean. Record this evidence in Results and revisit round 1 M3 with the reviewer. Keep the original checklist wording and the M1/M2 corrections; do not change the brief during implementation.
