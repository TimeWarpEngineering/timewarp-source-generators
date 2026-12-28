## Goal (implementer restatement)

Three rules stay off for this package's own source because it does not pass them yet: TWA0023, TWA0053 and TWA0054. Clean the source and turn them on.
- 074
- 075
- 079
It also waits for a TimeWarp.SourceGenerators release that contains those tasks.
- This package's own source must pass the rules it ships, in two steps: first the rules it already passes, then TWA0023, TWA0053 and TWA0054.
- A Design region that is wrapped around code does not allow the comments inside that code. timewarp-terminal turns the rule off for `source/` in its configuration, where it is visible.
- Task numbers such as `task 055` stay allowed in the Purpose, Design and Open Questions regions. Keep the matcher and correct the text. The ganda check follows the same rule.
- TWA0023 skips every collection type.
- **RR-packaging-02:** Evidence gap: A and F do not pass the shipped rules (232 TWA0023, 100 TWA0053, 1 TWA0054) and nothing says whether they should. **In this task: steps 2 and 3.**
  - Where: `Directory.Build.props:47-56`; `.editorconfig:292-296`; A and F.
  - Fix: clean the reported comments and names, then turn on TWA0053, TWA0054 and TWA0023. Count the reports again first.
- Load the published DLL as an `<Analyzer>` item. A package reference would make the project depend on itself.
- task 079 leaves TWA0023, TWA0053 and TWA0054 off. The other rules reported nothing in the test build. Record the decision in the `[ganda.audit]` note.
- task 080 had 100 TWA0053, 1 TWA0054 and 232 TWA0023 reports before task 074 and task 075. Count again before planning it.
- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

2026-12-28 — Implement task 080 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-28T08:13:46Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 4d8d5558-2408-4cec-8eea-69fb9e14eb96, max-turns 200, artifacts verdict.json — 2026-12-28T08:15:33Z

## Review

- Round 1: Done

## Notes

The published beta.24 package identifies commit 184b699, which contains tasks 074, 075 and 079. The existing PackageDownload and Analyzer items are in `source/Directory.Build.props`. Only the published analyzer version needed changing there.

Before source edits, `./bin/dev build` stopped at the code-fix dependency. A temporary Roslyn run loaded the same published DLL against each project's original sources with documentation mode None, including the two linked files in both compilations. The code-fix totals matched the build after excluding its repeated summary.

| Compilation | TWA0023 | TWA0053 | TWA0054 |
| --- | ---: | ---: | ---: |
| Analyzer | 145 | 89 | 1 |
| Code fixes | 111 | 32 | 0 |
| Both after cleanup | 0 | 0 | 0 |

## Results

Both source projects now enforce all shipped rules using the beta.24 analyzer DLL. Renamed identifiers to end in their type stems, removed redundant XML and inline comments, preserved the first-token diagnostic rationale in Design, and reworded a parenthesized number example. Removed the three source exemptions and their suppression baseline entries. The matchers and release version are unchanged.

### How to validate

- Smoke — Run `./bin/dev build` with the published analyzer loaded for both source projects.
- Expect — Both projects compile with no TWA0023, TWA0053 or TWA0054 reports. CI runs the analyzer console to check diagnostics and code fixes.
- `./bin/dev build` passed with zero warnings and zero errors.
- `./bin/dev --capabilities` lists no test files parameter. The covering files in `tests/timewarp-source-generators-analyzer-tests/` have no `#if !JARIBU_MULTI` guard.
- `analyzer-config-scope-tests.cs` — non-standalone, runs in CI.
- `analyzer-failure-tests.cs` — non-standalone, runs in CI.
- `comment-dating-tests.cs` — non-standalone, runs in CI.
- `comment-region-analyzer-tests.cs` — non-standalone, runs in CI.
- `comment-region-code-fix-tests.cs` — non-standalone, runs in CI.
- `context-region-tests.cs` — non-standalone, runs in CI.
- `file-length-analyzer-tests.cs` — non-standalone, runs in CI.
- `file-name-rule-analyzer-tests.cs` — non-standalone, runs in CI.
- `file-scope-rule-tests.cs` — non-standalone, runs in CI.
- `global-usings-rule-analyzer-tests.cs` — non-standalone, runs in CI.
- `opt-out-attribute-generator-tests.cs` — non-standalone, runs in CI.
- `override-calls-base-analyzer-tests.cs` — non-standalone, runs in CI.
- `override-calls-base-code-fix-fidelity-tests.cs` — non-standalone, runs in CI.
- `override-calls-base-code-fix-tests.cs` — non-standalone, runs in CI.
- `package-scope-matrix-tests.cs` — non-standalone, runs in CI.
- `purpose-region-analyzer-tests.cs` — non-standalone, runs in CI.
- `source-path-matching-tests.cs` — non-standalone, runs in CI.
- `type-stem-identifier-declaration-analyzer-tests.cs` — non-standalone, runs in CI.
- `type-stem-identifier-exemptions-analyzer-tests.cs` — non-standalone, runs in CI.
- `type-stem-identifier-interface-analyzer-tests.cs` — non-standalone, runs in CI.
- `type-stem-identifier-naming-analyzer-tests.cs` — non-standalone, runs in CI.
- `type-stem-identifier-parameter-analyzer-tests.cs` — non-standalone, runs in CI.
- `override-calls-base-analyzer-chain-shapes.cs` — non-standalone, runs in CI.
- `override-calls-base-analyzer-shapes.cs` — non-standalone, runs in CI.
- `override-calls-base-code-fix-harness.cs` — non-standalone, runs in CI.
- `type-stem-identifier-test-fixture.cs` — non-standalone, runs in CI.
- `ganda repo audit --fix` passed with 45 checks, zero failures and two advisory warnings. Build code style and the existing unmatched paths in .editorconfig and task 055-009 are outside this cleanup.

### Review disposition

- Round 1, effort 3, roster `general`, reviewed at 6d08347. Disposition: `clean`. No findings (0 bug, 0 suggestion, 0 nit).
- The restated goal matches the task.
- A token comparison of all 16 changed C# files, comments excluded, found the same token count in each and only identifier renames.
- The test suite was not run locally. CI runs it on the pull request.
- Review files: `review/review-framework.md` and `review/round-1/`.
