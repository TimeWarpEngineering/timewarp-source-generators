## Goal (implementer restatement)

Make TWA0053 and TWA0054 check what their text promises. Make the rules, their tests and their text agree.

- RR-regions-01. Shelter a comment only when no code sits between it and the `#region` line.
- Flip the pinned test and delete the open question from the Design region.
- RR-regions-02. Keep the matcher. Task numbers such as `task 055` stay allowed in the Purpose, Design and Open Questions regions.
- Correct the rule's description, the readme and the reference page to "a dating phrase or a parenthesized number".
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Session

2026-12-27 · Codex implementer, task 074, claim holder cramer.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:11:54Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session fcd9d980-b9bc-47a9-8f7f-1a0d96f5673e, max-turns 80, artifacts verdict.json — 2026-12-26T18:13:32Z

## Review

- Round 1: Blocked — open M1, M2, M3

## Notes

Confirmed the depth-only check, pinned test, matcher grammar and reference wording. The readme now summarizes TWA0054 on line 19. The resolved question is in the analyzer's Open Questions region.

## Results

TWA0053 allows comments up to the first code token in a Purpose, Design or Open Questions region. Wrapping a type no longer hides comments in its body. A nested context region can start a new comment block. The diagnostic text, readme and reference explain the boundary and clarify that TWA0054 matches a dating phrase or a parenthesized number. The matcher still allows `task 055`.

### How to validate

- `./bin/dev build` passed with zero warnings and errors after correcting RS1032 punctuation.
- `tests/timewarp-source-generators-analyzer-tests/context-region-tests.cs` has no `#if !JARIBU_MULTI` guard. CI runs the console suite. A temporary `dotnet run --file /tmp/context074-XdR5sq.cs` reflection runner invoked ContextRegionTests.Cases from the Release assembly. All six passed.
- Smoke the Design-around-a-type case with a nested Open Questions region.
- Expect three TWA0053 warnings after code, one TWA0054 for the nested dating phrase and no warnings for either bare task reference.
- `ganda repo audit --fix` passed 44 checks with zero failures and three advisories covering build style, another live task and existing path references.

### Review

- Round 1 (effort 1, roster general) on 1436dee: 3 open suggestions (M1, M2, M3), no bugs. Disposition pending a fix pass. The findings are in `review/round-1/`.
