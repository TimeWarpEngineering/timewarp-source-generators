# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 16a69a4dcdd2e37e447d789ffa5ccf73f79b2268..0bca40cf8fc58ac3484d97823d8d581b46a112e6
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: open

- Location: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:13

Opportunity. The Design region is stale after this change. It says a documentation comment that already ends in a line break "loses only its indent, so the next member keeps its own", with no exception for a comment that follows code. Trigger (produced by this diff): the new codeBefore branch in TriviaToRemove replaces the comment with its line break and also removes the whitespace in the previous token's trailing trivia. Impact: Design is the intent source for this file and now disagrees with the code and with the updated reference page. The reason for reaching into the previous token (Roslyn attaches a trailing documentation comment to the next token's leading trivia) is recorded only in work.md. Fix: reword the sentence on lines 13-14 to say that a /// block standing alone goes with its indent and its own line break, and that one after code is replaced by its line break and also takes the spaces before it, which sit on the previous token because Roslyn makes the comment leading trivia of the next token. No code change. Recurrence: judgment only; the exact-output test already pins the behavior.

### M2 — Severity: nit — Status: wontfix

- Location: source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs:140

Violation, constructed. Removing a trailing `/** x */` after code, or a trailing `///` at end of file with no line break, leaves the space in front of it, although the Design region and the reference page say a trailing comment loses those spaces. Trigger (constructed): `class A; /** x */` followed by a line break, or `class A; /// x` at end of file; a search of this repository's non-test sources and the org master source folders found no such line. Cause: the comment is leading trivia of the next token, and the !codeAfter branch only calls AddPrecedingWhitespace on that list, while the space is trailing trivia of the previous token. Only the new line-break branch handles that. Checked with one targeted command, `dotnet run probe.cs` in /tmp, which parses these shapes and prints token trivia, to confirm where Roslyn puts the space. Impact: one trailing space; the code stays correct. It predates this change. Fix if ever wanted: move the previous-token whitespace step into a helper that both branches call. Recurrence: an exact-output test for a trailing /** */. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the full diff master...0bca40c against the task and the implementer's restatement, plus the surrounding code in the code fix provider, ContextRegion, CommentDating, CommentRegionAnalyzer, the reference page and the tests.

RR-regions-04: the new branch is correct. Roslyn makes a trailing /// the leading trivia of the next token, so the fix replaces it with its own LF or CRLF and removes the space left on the previous token. The spans do not overlap for fix-all, and a stand-alone /// behaves as before. The new test checks exact output for LF and CRLF.

RR-regions-05: the ganda parity claims are gone from all four named places, the matcher code is unchanged, and the Purpose line now correctly says a parenthesized date or id.

RR-regions-06: context-region.cs is linked into the code fix project, and the copy, the parity case and both notes are deleted. No test names ContextRegion, so the two internal copies cause no ambiguity.

RR-regions-07: behavior is kept, the reason is in the Design region and on the reference page, and the directives test has a pragma line with a reason.

The recorded Results and How to validate cover the change, so no gate was re-run. No check was weakened: the deleted parity case compared two copies that no longer exist. Conclusion: the code is correct. One stale Design sentence is open (M1) and one constructed trailing-space case is recorded as wontfix (M2).
