# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 44c5f8a6862492c4bc472602a44ec4f6f8c36bfb..da10d2d8b4f44d4fa7a249a0b8b3cdc4b47befc0
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: documentation/developer/reference/analyzers/global-usings-rule-analyzer.md:37

Opportunity (documentation drift). The TW0007 page did not say that a file pulled in by #:include has no shebang and still reports, so a reader could move its usings to a global-usings.cs the runfile cannot see. Fixed in 11fbbd9f, and the text is unchanged after the merge of origin/master: 'Move a reported using' says to keep those usings in place, explains why, and names excluded_files or a severity none section.

### M2 — Severity: suggestion — Status: fixed

- Location: documentation/developer/reference/analyzers/comment-region-analyzer.md:22

Opportunity (documentation drift). The TWA0053 page did not say that allowed_prefixes does not apply to /// comments, or what to do in files that document public APIs. Fixed in 11fbbd9f. The merge of origin/master conflicted in this paragraph, and the resolution keeps both sides: the prefix list does not apply to block comments or XML documentation comments, the severity none guidance is still there, and master's shorter separator text is in place.

## Reviewer notes

Reviewed the changes since round 2 (15ba8004 to da10d2d8), which are the merge of origin/master at 44c5f8a6 and commits that only touch the task folder. I read the combined diff of the merge, master's own documentation and metadata changes since the old merge base, and the resulting difference from master.

Code and configuration: the source differences from master are the eight helpLinkUri values, the shortened unshipped table and the removal of RS2001 from NoWarn. NU5128 and RS1041 stay. The RS1015 section in .editorconfig sits after master's new source section and does not override it. IDs, categories and severities agree between the descriptors, the release table and the reference table.

Documents: the conflict resolutions keep master's facts about OptOutAttributeGenerator and its two attributes, and the exception for comments on directive lines. They do not bring back the repeated rule lists or the 'XML documentation stays in the C# file' sentence in the overview pages. A read-only script found no broken relative links or anchors in the readme or documentation. No page links to the deleted roadmap, partial-properties page or how-to guides.

Record: the implementer restatement matches the card and the resume note, so there is no misread. The recorded results cover the merged tree with a build, 170 analyzer cases and an audit. I ran no gates. CI passed on pushed commit 6e0bd416. M1 and M2 remain fixed, and there are no new findings.
