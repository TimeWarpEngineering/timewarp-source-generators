## Goal (implementer restatement)

The list of rules is repeated by hand in several documents, no rule links to its page, and the check of the release table is turned off. Keep one table and let the build check it.
- **RR-packaging-03:** No rule has a help link, and seven documents each list the eight rules by hand.
  - Fix: Set `helpLinkUri` on every descriptor to its page under `documentation/developer/reference/analyzers/`. - Keep one table, in `documentation/developer/reference/analyzers/overview.md`. Let the readme show it once in short form, and let the other pages link to it. - Cut the Notes column to the class name.
- **RR-packaging-05:** The RS2001 suppression hides nothing and turns off the check that the rule table matches the code.
  - Fix: delete `RS2001` from `NoWarn` and from the audit baseline. Changing a severity then means editing its table row in the same commit. "Always unshipped" still works.
- **RR-packaging-12:** Documentation drift: five statements in the overview documents no longer match the code.
    | `documentation/overview.md:26`, `documentation/developer/conceptual/overview.md:15`, `documentation/developer/reference/overview.md:16` | "XML documentation stays in the C# file" | TWA0053 reports every `///` comment outside the three regions (`source/timewarp-source-generators/comment-region-analyzer.cs:8`). The sentence meant "no markdown sidecar", which is gone |
    | `documentation/developer/conceptual/overview.md:21`, `documentation/developer/overview.md:42` | "Everything is configurable through `.editorconfig`" | The TWA0023 skip set, the TWA0054 phrases and the build-output folders are fixed in code |
    | `readme.md:21,73`, `documentation/developer/reference/analyzers/overview.md:77`, `documentation/developer/reference/overview.md:38` | The TWA0055 fix inserts the base call | It also awaits a call that is already there (`documentation/releases.md:8`) |
    | `readme.md:110` | A property "is skipped only when its type is one of those" | The next sentences name two more cases |
    | `documentation/releases.md:155` | beta.13 is still to be published | beta.23 is on nuget.org |
  - Fix: correct the text, or delete it where RR-packaging-03 removes the paragraph.
- **RR-filerules-06:** Documentation drift: guides deny that `TWA*` ids belong here and repeat the reference pages.
  - Fix: delete both guides and link the reference pages from the how-to overview. Move the steps for moving a using into the TW0007 page first, because only the guide has them. In the reference pages, say that this rule is not a `TWA*` id, without saying who owns the prefix.
- Do this early. Every later rule task then edits one page instead of up to eight.
- The one table is in `documentation/developer/reference/analyzers/overview.md`. Turn on RS1015, so that a rule without a link does not build.
- Move the steps for moving a using into the TW0007 page before deleting the two guides.
- Leave `readme.md:21` as true apart from one point: the TWA0055 fix also awaits a call that is already there.
- Delete only `RS2001` from `NoWarn`. `NU5128` is still needed.
- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

- Merge origin/master into this branch, resolve the conflicts so that both sides keep their intent (new or deleted rules on master must be in the one list of rules and in the release table), run the build and the tests, and commit. Do not rebase.

## Session

- 2026-12-26, task 067 implementer in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:02:46Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session ae1d7d35-3da9-490f-abfe-8785c8b3b73a, max-turns 200, artifacts verdict.json — 2026-12-26T17:04:52Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:06:43Z

- 2026-12-27, resumed PR #84 and resolved eight conflicts with origin/master at 44c5f8a. Both opt-out attributes and the directive-line comment exception are documented. The set of rule IDs stayed the same.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:01:18Z

## Results

All eight diagnostics now link to their reference pages. The analyzer overview lists each rule, default severity and code fix in one table. The README gives a short summary, and the TW0007 reference now explains how to move a using. The build rejects missing help links and stale release metadata. The unshipped table keeps just the analyzer class names in Notes.

### How to validate

- Smoke — Run `./bin/dev build` and then `dotnet tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests.dll`.
- Expect — The resumed build passed with zero warnings and errors. The analyzer console passed all 170 cases, including the renamed `opt-out-attribute-generator-tests.cs`. The test files below have no standalone guard and ran together in this console.
- The resumed local check matched all eight descriptor links, class names, categories and severities with the reference and release tables. All edited documentation links resolved.
- `ganda repo audit --fix` passed 45 checks with zero failures and two warnings (build-code-style and written-paths).

#### Original implementation checks

- Smoke — Follow each rule ID from the analyzer overview and compare its page with the descriptor link and its category and severity with the unshipped row.
- Expect — Eight IDs lead to seven pages because TWA0053 and TWA0054 share one. All eight matches and the edited Markdown links passed a local path check.
- `./bin/dev build` passed with zero warnings and zero errors.
- Smoke — Compile temporary descriptors for all eight rows with the repository analyzer configuration and release files, omitting the TW0001 link and changing Info to Warning.
- Expect — The isolated compiler check produced exactly RS1015 and RS2001 as errors.
- `./bin/dev --capabilities` lists no files parameter on test. The following files under `tests/timewarp-source-generators-analyzer-tests/` lack the `#if !JARIBU_MULTI` guard and run in CI.
  - `analyzer-config-scope-tests.cs` — CI only, no standalone runfile.
  - `analyzer-failure-tests.cs` — CI only, no standalone runfile.
  - `comment-dating-tests.cs` — CI only, no standalone runfile.
  - `comment-region-analyzer-tests.cs` — CI only, no standalone runfile.
  - `comment-region-code-fix-tests.cs` — CI only, no standalone runfile.
  - `context-region-tests.cs` — CI only, no standalone runfile.
  - `file-length-analyzer-tests.cs` — CI only, no standalone runfile.
  - `file-name-rule-analyzer-tests.cs` — CI only, no standalone runfile.
  - `file-scope-rule-tests.cs` — CI only, no standalone runfile.
  - `global-usings-rule-analyzer-tests.cs` — CI only, no standalone runfile.
  - `omits-base-call-attribute-generator-tests.cs` — CI only, no standalone runfile.
  - `override-calls-base-analyzer-chain-shapes.cs` — CI only, no standalone runfile.
  - `override-calls-base-analyzer-shapes.cs` — CI only, no standalone runfile.
  - `override-calls-base-analyzer-tests.cs` — CI only, no standalone runfile.
  - `override-calls-base-code-fix-fidelity-tests.cs` — CI only, no standalone runfile.
  - `override-calls-base-code-fix-tests.cs` — CI only, no standalone runfile.
  - `package-scope-matrix-tests.cs` — CI only, no standalone runfile.
  - `purpose-region-analyzer-tests.cs` — CI only, no standalone runfile.
  - `source-path-matching-tests.cs` — CI only, no standalone runfile.
  - `type-stem-identifier-declaration-analyzer-tests.cs` — CI only, no standalone runfile.
  - `type-stem-identifier-exemptions-analyzer-tests.cs` — CI only, no standalone runfile.
  - `type-stem-identifier-interface-analyzer-tests.cs` — CI only, no standalone runfile.
  - `type-stem-identifier-naming-analyzer-tests.cs` — CI only, no standalone runfile.
  - `type-stem-identifier-parameter-analyzer-tests.cs` — CI only, no standalone runfile.
- `ganda repo audit --fix` passed 45 checks with zero failures. Advisory warnings cover build-code-style and written-paths (_Imports.cs and an archived task 055-009 review).

### Round 1 fixes

- Smoke — Compare the TW0007 and TWA0053 guidance with `IsShebangRunfile` and `HasAllowedPrefix`.
- Expect — M1 explains why included files keep their usings and how to exclude them. M2 limits prefixes to ordinary line comments and explains the effect of disabling TWA0053 for files with XML documentation. Both match the source.
- `./bin/dev build` passed with zero warnings and zero errors. No test files changed or were named in the findings.
- `ganda repo audit --fix` passed 44 checks with zero failures and three advisories (build-code-style, kanban-landed for task 068, written-paths).

### Review

- Round 1 (effort 3, roster `general`, reviewed 87571a35): 2 open suggestions (M1, M2), 0 bugs, 0 nits. Sent to a fix pass.
- M1: the TW0007 page lost the `#:include` guidance. M2: the TWA0053 page lost the `///` and `allowed_prefixes` guidance.
- Round 2 (effort 1, roster `general`, reviewed 15ba8004): M1 and M2 are fixed in 11fbbd9f, no new findings. Final counts: 2 suggestions fixed, 0 open, 0 wontfix.
- Round 3 (effort 1, roster `general`, reviewed da10d2d8): checked the merge of origin/master. M1 and M2 are still fixed, no new findings. Final counts are unchanged: 2 suggestions fixed, 0 open, 0 wontfix.
- Disposition: clean. The round files are under `review/round-1/`, `review/round-2/` and `review/round-3/`.
- The restatement matches the task and the resume note. No misread.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
- Round 3: Done
