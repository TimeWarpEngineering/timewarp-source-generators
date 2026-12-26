# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 634b9c8be916b4c23ec6f6c5ae1b3f00c179ead3..1436deeb2af3af27e297e36e5d7f71ad1169b661
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/reference/analyzers/overview.md:13

Opportunity (documentation drift). The TWA0054 row still says "A task number or dating phrase inside those regions", the promise RR-regions-02 asks to remove. The card named this row at readme.md:72; commit 4cedd3f (task 067) moved the table to overview.md, and the implementer updated only the readme summary line. Trigger (produced): anyone reading the analyzer index, which the readme and release notes link to. Impact: the index contradicts the rule description and the reference page, and says `task 055` is reported when it is allowed. Fix: change line 13 to "A dating phrase or a parenthesized number in those comments", and line 12 (TWA0053) to say a comment outside Purpose, Design or Open Questions, or after code in one of them. Recurrence: a search for "task number" across documentation/ when the rule text changes.

### M2 — Severity: suggestion — Status: open

- Location: documentation/releases.md:5

Opportunity. The 1.0.0-beta.24 section has no entry for the stricter TWA0053. The version is beta.24, the newest local tag is v1.0.0-beta.23, and the section already records the behavior changes of tasks 065 and 070. Trigger (produced): a repo that wraps code in a Design region updates to beta.24; the card expects thousands of new warnings in timewarp-terminal. Impact: consumers get the warnings with no explanation or stated remedy. Fix: add a short task 074 paragraph saying that TWA0053 now allows comments only before the first code token of a context region, that wrapping a type no longer hides the comments inside it, that a repo can set `dotnet_diagnostic.TWA0053.severity = none` for a folder, and that TWA0054 matching is unchanged (`task 055` stays allowed).

### M3 — Severity: suggestion — Status: open

- Location: source/timewarp-source-generators/comment-region-analyzer.cs:45

Opportunity. The new TWA0053 message drops the remedy the old one gave: "why and constraints go in Design, history is git, and a restatement of the code is deleted". It now only says to place the comment before the first code token in a region. Trigger (produced): any TWA0053 warning on a comment that restates code or records history. Impact: the message tells the reader to move every comment into a region, while the rule's own code fix deletes it, and the card did not ask to remove that guidance. Fix: keep the new boundary and restore the remedy, for example "Comment is outside the opening comments of a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted". Update the Message line in comment-region-analyzer.md:14 to match. Keep the word "outside", which the tests assert. Recurrence: a test assertion on the remedy part of the message.

## Reviewer notes

Reviewed the full product diff against the card, Steven's two decisions and the implementer's restatement. The restatement matches the task, so no misread was recorded.

Logic: a region directive is leading trivia of the next token, so `trivia.Token.SpanStart` is the correct limit for a context region, and it also works when only the end of the file follows. A non-context region inherits the outer limit. With no outer context that limit is 0, so its comments are still reported. Closing a nested context region restores the outer limit, so comments after it are reported once code has passed. An unmatched `#endregion` is handled. Allowed prefixes still apply only to comments that would be reported, and TWA0054 still runs only on sheltered comments. The matcher in comment-dating.cs is unchanged, as decided.

Tests: the pinned test was flipped because the card changes the contract, so this is not a weakened check. It covers leading, inner, nested, after-nested and trailing comments, plus `task 055` staying allowed. I read the existing analyzer and code-fix cases that place comments in regions; those comments come before any code, so their expected results should hold.

Record: the build, the audit and the six ContextRegionTests cases are recorded as passing. No run of the other TWA0053/TWA0054 test classes is recorded, so CI must confirm them. I ran no gates and no targeted command.

Text: the analyzer description, readme line and reference page now agree with the behavior. The overview table does not (M1), the unreleased notes omit the change (M2), and the diagnostic message lost its remedy (M3).
