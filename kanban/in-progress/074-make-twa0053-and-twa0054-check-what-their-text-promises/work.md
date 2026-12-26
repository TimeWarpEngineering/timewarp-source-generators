## Goal (implementer restatement)

Make TWA0053 and TWA0054 check what their text promises. Make the rules, their tests and their text agree.

- RR-regions-01. Shelter a comment only when no code sits between it and the `#region` line.
- Flip the pinned test and delete the open question from the Design region.
- RR-regions-02. Keep the matcher. Task numbers such as `task 055` stay allowed in the Purpose, Design and Open Questions regions.
- Correct the rule's description, the readme and the reference page to "a dating phrase or a parenthesized number".
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.
- M1. Correct both rows in the analyzer index.
- M2. Explain the stricter TWA0053 and unchanged TWA0054 in the beta.24 notes.
- M3. Restore the remedy in the diagnostic and reference, and test it.
- Resolve the release notes conflict so that both sides keep their intent, run the build and the tests, and commit.

## Session

2026-12-27 · Codex implementer, task 074, claim holder cramer.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:11:54Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session fcd9d980-b9bc-47a9-8f7f-1a0d96f5673e, max-turns 80, artifacts verdict.json — 2026-12-26T18:13:32Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:15:44Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:36:04Z

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
- Round 3: Done
## Notes

Confirmed the depth-only check, pinned test, matcher grammar and reference wording. The readme now summarizes TWA0054 on line 19. The resolved question is in the analyzer's Open Questions region.

## Results

TWA0053 allows comments up to the first code token in a Purpose, Design or Open Questions region. Wrapping a type no longer hides comments in its body. A nested context region can start a new comment block. The diagnostic text, readme and reference explain the boundary and clarify that TWA0054 matches a dating phrase or a parenthesized number. The matcher still allows `task 055`. The analyzer index and beta.24 notes explain both rules. TWA0053 advises keeping rationale and constraints in Design, leaving history to Git and deleting restatements.

### How to validate

- `./bin/dev build` passed with zero warnings and errors after correcting RS1032 punctuation.
- `tests/timewarp-source-generators-analyzer-tests/context-region-tests.cs` has no `#if !JARIBU_MULTI` guard. CI runs the console suite. A temporary `dotnet run --file /tmp/context074-XdR5sq.cs` reflection runner invoked ContextRegionTests.Cases from the Release assembly. All six passed.
- Smoke the Design-around-a-type case with a nested Open Questions region.
- Expect three TWA0053 warnings after code, one TWA0054 for the nested dating phrase and no warnings for either bare task reference.
- `ganda repo audit --fix` passed 44 checks with zero failures and three advisories covering build style, another live task and existing path references.

#### Round 1 fixes

- `./bin/dev build` passed with zero warnings and errors.
- `tests/timewarp-source-generators-analyzer-tests/context-region-tests.cs` has no `#if !JARIBU_MULTI` guard. CI runs the console suite. The temporary runner `dotnet run --file /tmp/context074-XdR5sq.cs -- tests/*analyzer-tests/bin/Release/net11.0/*analyzer-tests.dll` passed all six cases, including the new remedy assertion.
- Smoke a trailing comment inside a type wrapped in Design. Expect TWA0053 to explain how to handle history and restatements.
- `ganda repo audit --fix` passed 45 checks with zero failures and two warnings for build code style and unmatched paths.

#### PR 93 conflict resolution

Moved the task 074 paragraph before task 070 so task 073 can still follow it on master. The release text is unchanged.

- `./bin/dev build` passed with zero warnings and errors.
- `tests/timewarp-source-generators-analyzer-tests/context-region-tests.cs` has no standalone guard. As a supplement to CI, `dotnet run --file /tmp/context074-XdR5sq.cs -- tests/*analyzer-tests/bin/Release/net11.0/*analyzer-tests.dll` passed all six cases.
- `ganda repo audit --fix` passed 45 checks with zero failures and two warnings for build code style and unmatched paths.
- Smoke with `git merge-tree --write-tree HEAD origin/master` and inspect the resulting beta.24 section.
- Expect a clean preview with both the TWA0053/TWA0054 changes and the TWA0055 exemptions listed once.

### Review

- Round 1 (effort 1, roster general) on 1436dee: 3 open suggestions (M1, M2, M3), no bugs. Fix pass addressed M1 in the index, M2 in the beta.24 notes and M3 in the warning, reference and regression assertion. The findings are in `review/round-1/`.
- Round 2 (effort 1, roster general) on af68d7a: M1, M2 and M3 are fixed. No new findings. Final counts: 0 open, 3 fixed (all suggestions), 0 wontfix. Disposition: clean. The result is in `review/round-2/`.
- Round 3 (effort 1, roster general) on 0d98657, the PR 93 conflict fix: M1, M2 and M3 stay fixed. One new nit, M4: the branch did not merge origin/master as the resume note asks. Final counts: 0 open, 3 fixed (all suggestions), 1 wontfix (nit). Disposition: accepted-exceptions. M4 is accepted by the reviewer because moving the paragraph removes the `documentation/releases.md` conflict, a trial merge of 0d98657 with master 6942fc4 is clean, and pull request CI builds the merged result. The result is in `review/round-3/`.

## Learnings

- Misread of the resume note (round 3). `task.md` says to merge origin/master into this branch and then run the build and the tests. The restatement kept only "resolve the release notes conflict", and the implementer moved a paragraph without merging. The recorded build and tests therefore ran without task 073's code.
