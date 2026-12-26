## Session

- Implementation by Codex in the task 068 claim, 2026-12-26.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:02:44Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 228b02d8-ad98-4f24-a6c4-903dcc3352f7, max-turns 80, artifacts verdict.json — 2026-12-26T17:04:37Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:06:39Z

## Goal (implementer restatement)

Fix the comment removal, share the comment test, and correct what the comment rules say about themselves.

- RR-regions-04 — In the early return, when `Classify` finds code before the comment, replace the comment with its line break instead of deleting it.
- RR-regions-05 — Only the text in this repository. State the grammar as this rule's own and drop "had not merged". The matcher change is TimeWarpEngineering/timewarp-ganda#942.
- RR-regions-06 — Link `context-region.cs` into F. Delete the copy, the parity case and both notes.
- RR-regions-07 — Keep the behavior, because the reason belongs beside the suppression. Say so in the Design region and on the reference page, and add one `#pragma … // reason` line to the existing directives test.
- Check that each place still looks as described before changing it. Change only what this card names. Stop before a release.
- M1 — Explain how removing a standalone `///` block differs from removing one after code, including where Roslyn stores the preceding spaces.

## Review

- Round 1 requested changes. Fix pass 2 addressed M1.
- Round 2: Done
## Notes

Confirmed the four findings against the claimed sources. The first regression run exposed a space left on the previous token because Roslyn attaches the documentation comment to the next token. The fix removes that space and preserves the line ending.

## Results

Removing a trailing `///` comment now keeps the two declarations on separate lines and preserves LF or CRLF. The code fix and analyzer compile the same comment predicate. The reference explains why suppression reasons can stay on directive lines and describes TWA0054's own grammar. The code fix's Design section explains why Roslyn stores the preceding spaces on the previous token. The dating matcher is unchanged.

### How to validate

- Smoke — Run `./bin/dev build` and then `tests/timewarp-source-generators-analyzer-tests/bin/Release/net11.0/timewarp-source-generators-analyzer-tests`.
- Expect — The trailing documentation comment leaves the original line ending without trailing spaces. The pragma reason produces no diagnostic.
- `./bin/dev build` passed with zero warnings and zero errors after correcting the removed parity case registration and again on fix pass 2.
- The analyzer executable passed all 165 cases on both passes. The three files below have no `#if !JARIBU_MULTI` guard and run through the console project locally and in CI.
- `comment-region-code-fix-tests.cs` passed, including LF and CRLF after the whitespace fix.
- `comment-region-analyzer-tests.cs` passed, including the reason after a pragma.
- `context-region-tests.cs` passed with the redundant parity case removed.
- `ganda repo audit --fix` passed 45 checks initially and 44 on fix pass 2, with zero failures. The fix pass reported three warnings covering build style, another active task and unmatched paths.

### Review disposition

- Final disposition: `accepted-exceptions` after 2 rounds, effort 1, roster `general`. Final counts: 0 open, 1 nit fixed (M1), 1 nit `wontfix` (M2, constructed trigger).
- Round 2 at 7990090 confirmed the M1 fix and raised no new finding. See `review/round-2/merged.md` and `review/review-framework.md`.
- Round 1 at 0bca40c, M1 fixed in pass 2. The Design section now distinguishes standalone and trailing `///` blocks and explains where the fix finds the preceding spaces. No runtime behavior changed.
- M2 remains `wontfix` as recorded in [round 1](review/round-1/merged.md). A trailing `/** */` or a `///` at EOF without a line break can leave a preceding space. Both cases predate this task.
