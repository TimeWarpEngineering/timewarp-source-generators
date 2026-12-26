# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 634b9c8be916b4c23ec6f6c5ae1b3f00c179ead3..1436deeb2af3af27e297e36e5d7f71ad1169b661
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 3 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/reference/analyzers/overview.md:13

Opportunity (documentation drift). The TWA0054 row still says "A task number or dating phrase inside those regions", the promise RR-regions-02 asks to remove. The card named this row at readme.md:72; commit 4cedd3f (task 067) moved the table to overview.md, and the implementer updated only the readme summary line. Trigger (produced): anyone reading the analyzer index, which the readme and release notes link to. Impact: the index contradicts the rule description and the reference page, and says `task 055` is reported when it is allowed. Fix: change line 13 to "A dating phrase or a parenthesized number in those comments", and line 12 (TWA0053) to say a comment outside Purpose, Design or Open Questions, or after code in one of them. Recurrence: a search for "task number" across documentation/ when the rule text changes.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/releases.md:5

Opportunity. The 1.0.0-beta.24 section has no entry for the stricter TWA0053. The version is beta.24, the newest local tag is v1.0.0-beta.23, and the section already records the behavior changes of tasks 065 and 070. Trigger (produced): a repo that wraps code in a Design region updates to beta.24; the card expects thousands of new warnings in timewarp-terminal. Impact: consumers get the warnings with no explanation or stated remedy. Fix: add a short task 074 paragraph saying that TWA0053 now allows comments only before the first code token of a context region, that wrapping a type no longer hides the comments inside it, that a repo can set `dotnet_diagnostic.TWA0053.severity = none` for a folder, and that TWA0054 matching is unchanged (`task 055` stays allowed).

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-source-generators/comment-region-analyzer.cs:45

Opportunity. The new TWA0053 message drops the remedy the old one gave: "why and constraints go in Design, history is git, and a restatement of the code is deleted". It now only says to place the comment before the first code token in a region. Trigger (produced): any TWA0053 warning on a comment that restates code or records history. Impact: the message tells the reader to move every comment into a region, while the rule's own code fix deletes it, and the card did not ask to remove that guidance. Fix: keep the new boundary and restore the remedy, for example "Comment is outside the opening comments of a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted". Update the Message line in comment-region-analyzer.md:14 to match. Keep the word "outside", which the tests assert. Recurrence: a test assertion on the remedy part of the message.

## Reviewer summary

I reviewed task 074 at 1436dee: the analyzer change, its flipped test, the readme and the reference page. The new TWA0053 behavior is correct and matches Steven's decision. A context region now shelters only the comments before its first code token, and the TWA0054 matcher is unchanged. I found no bugs and no misread of the task.

Three suggestions are open, all about text:
- M1: the rule table in overview.md still says TWA0054 reports a task number.
- M2: the unreleased beta.24 notes do not mention that TWA0053 is now stricter.
- M3: the new TWA0053 message drops the advice to delete comments that restate the code or record history.

I ran no build, tests or audit. The implementer recorded a clean build, a passing audit and the six ContextRegionTests cases. They did not record a run of the other TWA0053/TWA0054 test classes. I read the analyzer and code-fix cases that place comments in regions, and the new logic should leave their results unchanged. CI has to confirm that.

I added a short round 1 note to `## Results` in work.md and left it unstaged. After release, timewarp-terminal will get many new warnings, as the card already says (task 081).

## Reviewer detail

fix pass needed for open findings M1, M2, M3
