# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 16a69a4dcdd2e37e447d789ffa5ccf73f79b2268..0bca40cf8fc58ac3484d97823d8d581b46a112e6
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 1 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:13

Opportunity. The Design region is stale after this change. It says a documentation comment that already ends in a line break "loses only its indent, so the next member keeps its own", with no exception for a comment that follows code. Trigger (produced by this diff): the new codeBefore branch in TriviaToRemove replaces the comment with its line break and also removes the whitespace in the previous token's trailing trivia. Impact: Design is the intent source for this file and now disagrees with the code and with the updated reference page. The reason for reaching into the previous token (Roslyn attaches a trailing documentation comment to the next token's leading trivia) is recorded only in work.md. Fix: reword the sentence on lines 13-14 to say that a /// block standing alone goes with its indent and its own line break, and that one after code is replaced by its line break and also takes the spaces before it, which sit on the previous token because Roslyn makes the comment leading trivia of the next token. No code change. Recurrence: judgment only; the exact-output test already pins the behavior.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:140

Violation, constructed. Removing a trailing `/** x */` after code, or a trailing `///` at end of file with no line break, leaves the space in front of it, although the Design region and the reference page say a trailing comment loses those spaces. Trigger (constructed): `class A; /** x */` followed by a line break, or `class A; /// x` at end of file; a search of this repository's non-test sources and the org master source folders found no such line. Cause: the comment is leading trivia of the next token, and the !codeAfter branch only calls AddPrecedingWhitespace on that list, while the space is trailing trivia of the previous token. Only the new line-break branch handles that. Checked with one targeted command, `dotnet run probe.cs` in /tmp, which parses these shapes and prints token trivia, to confirm where Roslyn puts the space. Impact: one trailing space; the code stays correct. It predates this change. Fix if ever wanted: move the previous-token whitespace step into a helper that both branches call. Recurrence: an exact-output test for a trailing /** */. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer summary

Round 1 review of task 068 at 0bca40c. All four checklist items are implemented as the card asks, and the implementer's restatement matches the task, so there is no misread to record. Removing a `///` comment that follows code now keeps the LF or CRLF line break and leaves no trailing space. The code fix compiles the analyzer's `context-region.cs` instead of its own copy. The text that claimed parity with ganda is gone, and the directive-line behavior is explained and tested.

One nit is open (M1). The code fix's own Design region still says a documentation comment that ends in a line break loses only its indent, which no longer describes the new branch. The reference page was updated, but this sentence was not. One nit is recorded as wontfix (M2): a trailing `/** */` comment, or a `///` at end of file, still leaves the space in front of it. That trigger is constructed and predates this change.

I did not run the build, test suite or audit. The recorded results cover the change: build clean, 165 analyzer cases passed, audit passed. I ran one throwaway Roslyn parse probe in /tmp to check M2, and removed it afterwards. I added a round 1 review note under Results in work.md, left unstaged. It needs a final disposition after the fix pass.

## Reviewer detail

fix pass needed for open findings M1
