# Bound file exclusions and output checks to their intended scope

## Description

Fix crashes and silent suppression in TW0001 and TW0007. Share path mechanics with SourceFileOwnership without assuming every analyzer has the same ownership policy.

## Goal (implementer restatement)

TW0001 and TW0007 each turn `excluded_files` entries into a regex by hand, escaping only `.`. A
pattern such as `legacy(*.cs` throws (the analyzer crashes) and `Widget[1]*.cs` matches the wrong
files. Both rules, and SourceFileOwnership (TWA0038, TWA0053/54), also look for `obj`, `bin`,
`goldens` or `artifacts/generated` anywhere in the absolute path, so a checkout under `/home/u/bin/`
or `/ci/obj/` silently loses its findings.

Acceptance:

- One shared basename matcher for TW0001 and TW0007: `*` is the only wildcard, every other
  character is literal, matching is case-insensitive, `;` stays the only list separator (a comma
  stays literal; the B6 difference from TWA0038 `exclude_paths` is recorded as policy). No regex,
  bounded work, no throw.
- One shared segment check: output segments are tested only below the deepest known root
  (ProjectDir, else RepositoryRoot) that contains the file. A path under no known root keeps the old
  whole-path test, and a relative path is tested as written. Each rule keeps its own list
  (TW0001/TW0007: obj, bin, artifacts/generated, case-insensitive; ownership: obj, goldens, ordinal).
- Tests: legacy `(`, brackets, parentheses, semicolons, commas, ordinary inclusions/exclusions on both
  rules; ancestor bin/obj/goldens/artifacts-generated vs real output under the root, relative paths,
  backslash separators, linked files, absent roots. A per-rule package-content vs owned-file matrix
  for TWA0038, TWA0053/54, TWA0004, TW0001, TW0007, TWA0023 and TWA0055, recording today's scope;
  no exclusion changes without stated intent, and no ownership gate on TWA0004.
- Exact findings asserted; the driver already fails on AD0001 and generator exceptions.
- Design regions, reference docs and release tracking updated where behavior changes.

## Depends on

- 055-001

## Checklist

- [x] Replace both wildcard-to-regex copies with one bounded literal-safe basename matcher. Retain existing separators, case behavior and wildcard vocabulary. Test legacy(*.cs, brackets, parentheses, semicolons and ordinary inclusions/exclusions on both rules. Do not silently give commas new meaning; record B6 as a policy distinction.
- [x] Check actual output segments beneath a known owning root. Cover repo paths under bin, obj, goldens and artifacts/generated, actual outputs, relative paths, separator styles, linked files and absent roots. Preserve intentional differences in rule-specific lists.
- [x] Exercise package content versus owned files for TWA0038, TWA0053/54, TWA0004, TW0001, TW0007, TWA0023 and TWA0055. Record a per-rule matrix; only change exclusions backed by intent. Do not turn the Purpose ownership evidence gap into a blanket gate.
- [x] Assert exact findings and no analyzer/generator errors on both matching and nonmatching inputs. Keep performance changes in the measurement child.
- [x] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 7be45b14-2053-4483-b52f-313e6dd78766, max-turns 500, Done — 2026-12-15T13:59:52Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4d929b4d-1503-47bc-a10d-42e4b86c8f14, max-turns 500, Done — 2026-12-15T14:17:43Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session c95e677b-f824-4978-9515-6fca61145807, max-turns 500, Done — 2026-12-15T14:22:24Z
- Review oracle round 1: reviewer-grok (grok), effort 3, roster general, turn cap 200 — 2026-12-15. Open findings M1 (suggestion), M2 (nit). Artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a27a15-c16a-7e43-b758-9c59d8abf4c1, max-turns 200, artifacts general.md, merged.md — 2026-12-15T14:34:06Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b1866e41-9c41-4778-befe-b0f935b2f5b2, max-turns 500, Done — 2026-12-15T14:35:10Z
- Review oracle round 2: reviewer-grok (grok), effort 1, roster general, turn cap 80, print mode — 2026-12-15. M1 and M2 confirmed fixed. No new findings. Disposition: clean. Artifacts: `review/review-framework.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 0ef9dea6-051b-421e-b441-15d72c7953a9, max-turns 500, Done — 2026-12-15T15:14:48Z
- Review oracle round 3: reviewer-grok (grok), effort 1, roster general, turn cap 80, print mode — 2026-12-15. M1 and M2 remain fixed after the origin/master merge. No new findings. Disposition: clean. Artifacts: `review/review-framework.md`, `review/round-3/general.md`, `review/round-3/merged.md`, `review/disposition.md`.

## Review

- Round 1: Blocked — open M1, M2
- Fix pass 2: M1 fixed (beta.23 release bullets now name each rule's own folder list: TW0001/TW0007 `obj/`, `bin/`, `artifacts/generated/` case-insensitive; TWA0038/53/54 `obj/`, `goldens/` case-sensitive). M2 fixed (`file-name-rule-analyzer.cs` ends with a newline).
- Round 2: Done
- Round 3: Done
## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T5, T9. Original checklist: A5–A6, B6–B7.
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-files-01, RR-files-02, RR-files-03, RR-x-13, RR-comments-02. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.

## Results

TW0001 and TW0007 no longer build a regex from `excluded_files`. Both now use one shared basename
matcher (`SourcePathMatching.MatchesFileName`). In it `*` is the only wildcard, every other character
is literal, matching ignores case, and `;` is still the only separator. `legacy(*.cs` no longer
crashes the rule, `Widget[1]*.cs` no longer matches `Widget1Store.cs`, and a comma stays literal
(policy B6). Output-folder checks now look only below the deepest known root (`ProjectDir`, else
`RepositoryRoot`) that contains the file. An ancestor such as `/home/u/bin/repo/` or `/ci/obj/repo/`
no longer hides authored files from TW0001, TW0007, TWA0038 or TWA0053/54. Each rule keeps its own
list: obj/bin/artifacts-generated case-insensitive for TW0001/TW0007, obj/goldens ordinal for
ownership. A path under no known root is tested whole, as before. One behavior aligns:
TW0001/TW0007 now also skip a relative `obj/`, `bin/` or `artifacts/generated/` path, as ownership already skipped a relative `obj/` or `goldens/` path. A new per-rule matrix
test pins package-content vs owned-file scope for eight rules. No ownership gate was added (TWA0004
stays ungated). `file-name-rule-analyzer.cs` gained Purpose/Design regions and moved from CRLF to
LF, which `.editorconfig` requires (`end_of_line = lf`). That inflates its raw diff; `git diff
--ignore-cr-at-eol` shows the real change. Docs, `AnalyzerReleases.Unshipped.md`, `releases.md`
(beta.23, not yet tagged) and the props comment are updated.

Gates:

- `./bin/dev build`: pass, 0 warnings, 0 errors (final tree, nupkg packed).
- Test files are not standalone runfiles (no `#if !JARIBU_MULTI` guard). They compile into the
  `timewarp-source-generators-analyzer-tests` console, and `./bin/dev test` has no `files` parameter.
  So the built console ran once on the final code:
  `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`:
  Passed 132, Failed 0. It covers these files:
  - `tests/timewarp-source-generators-analyzer-tests/source-path-matching-tests.cs` (new): 6 cases pass
  - `tests/timewarp-source-generators-analyzer-tests/file-scope-rule-tests.cs` (new): 5 cases pass, each on TW0001 and TW0007
  - `tests/timewarp-source-generators-analyzer-tests/package-scope-matrix-tests.cs` (new): 1 case (8 rows) passes
  - `tests/timewarp-source-generators-analyzer-tests/file-length-analyzer-tests.cs` (edited): pass, including the new ancestor obj/goldens case
  - `tests/timewarp-source-generators-analyzer-tests/comment-region-analyzer-tests.cs` (edited): pass, including the new ancestor obj assertions
  - `tests/timewarp-source-generators-analyzer-tests/program.cs` (edited, registration only): pass
- `./bin/dev deps check`: not run, because no package reference changed.
- Fix pass 2 (review round 1 M1, M2; release note and final newline only): `./bin/dev build`: pass, 0 warnings, 0 errors. `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`: Passed 132, Failed 0 (covers `file-name-rule-analyzer-tests.cs` and `file-scope-rule-tests.cs` for the touched analyzer).
- Full `./bin/dev test`: left to CI per the walk rules.
- Merge of origin/master (resume after PR #70 conflicts, 2026-12-15): conflicts in `AnalyzerReleases.Unshipped.md` (kept every sibling note from 055-002/003/005 and re-added this task's TW0001, TW0007 and TWA0038 text), `documentation/releases.md` (beta.23 now has TWA0055 055-003, then this task's section, then Packaging 055-006) and this task file. `program.cs` merged clean with all registrations. `./bin/dev build`: pass, 0 warnings, 0 errors. `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`: Passed 165, Failed 0 (the integrated suite, siblings' cases included; the five key cases below all PASS).

### How to validate

Smoke: `./bin/dev build`, then
`dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`.

Expect:

- `Passed: 165  Failed: 0` (after the origin/master merge; 132 before it).
- `PASS TW0001/TW0007 excluded_files treats regex characters literally`. The `legacy(*.cs` entry does
  not throw, because the driver fails on a generator exception or AD0001.
- `PASS TW0001/TW0007 ancestor bin/obj above the roots still reports`: files under
  `/home/u/bin/repo/src/app/` report, and `obj/`, `bin/` and `artifacts/generated/` below the roots
  do not.
- `PASS obj or goldens above the roots still warns` (TWA0038) and `PASS generated and unowned files
  are clean` (TWA0053, ancestor obj).
- `PASS package scope matrix matches each rule's stated ownership`: TWA0038/53/54 skip the package
  copy, and TWA0004, TW0001, TW0007, TWA0023 and TWA0055 report both copies.

### Per-rule package scope matrix

Same violating source under `NuGetPackageRoot` (contentFiles) and under `ProjectDir`, with all three
root keys set. Pinned by `package-scope-matrix-tests.cs`. No exclusion changed: only rules whose
Design states an ownership intent have the gate.

| Rule | Package copy | Owned copy | Ownership gate | Intent source |
|------|--------------|------------|----------------|---------------|
| TWA0038 | clean | reports | SourceFileOwnership.IsOwned | file-length-analyzer.cs Design (task 040) |
| TWA0053 | clean | reports | SourceFileOwnership.IsOwned | comment-region-analyzer.cs Design ("the same test as TWA0038") |
| TWA0054 | clean | reports | SourceFileOwnership.IsOwned | same analyzer and gate as TWA0053 |
| TWA0004 | reports | reports | none | none stated; RR-comments-02 evidence gap left open, no gate added |
| TW0001 | reports | reports | none (output folders only) | none stated |
| TW0007 | reports | reports | none (output folders only) | none stated |
| TWA0023 | reports | reports | none | none stated |
| TWA0055 | reports | reports | none | none stated |

Policy B6: TW0001/TW0007 `excluded_files` splits on `;` only, while TWA0038 `exclude_paths` and
TWA0053 `allowed_prefixes` also split on `,`. The difference is kept; a comma in `excluded_files`
stays a literal character (pinned by tests).

### Review disposition

Rounds: 3. Roster: general. Effort: round 1 was 3 (turn cap 200); rounds 2 and 3 were 1 (turn cap 80).

Final counts (round 3 ledger): bug 0, suggestion 1 fixed, nit 1 fixed. Open 0. Wontfix 0.

Disposition: clean. M1 (release note assigned one folder list to every rule) and M2 (missing final newline on `file-name-rule-analyzer.cs`) were fixed in `91c7b5d`, confirmed in round 2, and confirmed again in round 3 after merge `0185040`. The beta.23 section still names each rule's folder list. The analyzer file still ends with a newline. The merge kept this task's unshipped rows, the comment-region ownership sentence, and the three test registrations. No new findings. The restatement matches the original checklist and T5/T9; no misread.

Paths: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`, `review/round-3/general.md`, `review/round-3/merged.md`, `review/disposition.md`.

Build, test, and audit were not re-run in review. The merge record above covers the integrated tree: `./bin/dev build` pass and the analyzer console Passed 165, Failed 0.

## Parked

2026-12-15 at ci: No CI checks ran on PR #70 into master (waited 10m; saw no workflow run for head 77df0ae); a workflow on master triggers pull_request, but no check registered; the usual cause is a paths filter on that pull_request trigger, which is off the CI standard (one workflow.yml, no paths on pull_request, so every pull request reports CI). Fix: run ganda repo audit in that repo (check workflow-file) and land its fix. Refusing merge. Exception only: --allow-no-ci merges unverified.

No failing command output.

## Resume note

2026-12-15: GitHub reports [PR #70](https://github.com/TimeWarpEngineering/timewarp-source-generators/pull/70) conflicts with master after sibling merges. Fetch and merge origin/master into this task branch, preserving all sibling and task entries in `source/timewarp-source-generators/AnalyzerReleases.Unshipped.md`, all test registrations, and other intended changes. Check the integrated build and analyzer tests and record the results. Keep the normal review and CI gates; the workflow trigger needs no change.
