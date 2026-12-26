# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7e190f2008999443b4168d2ece90a793139c2bba..87571a35e0132815ca515f3f8fd2fb081dffedf0
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/reference/analyzers/global-usings-rule-analyzer.md:37

Opportunity (documentation drift). The TW0007 page says a file starting with `#!` is skipped, but not that a file pulled in by `#:include` has no shebang and still reports. The deleted guide (Step 3) and the deleted readme section both said this. It now survives only in the analyzer's Design region and an old release note (documentation/releases.md:71). Trigger (produced): org repos use such files, for example timewarp-amuru tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs:4 includes shell-builder-analyzer.shared.cs. Impact: someone who follows the new help link from TW0007 on an included file is told to move the using to global-usings.cs. The Design region says a runfile cannot see that file, so the move can break it. Fix: beside the `#!` bullet, or under 'Move a reported using', say that a `#:include` file has no shebang and still reports, and that its usings stay when it is named in `excluded_files` or covered by a section with severity none. Recurrence: the one-page-per-rule layout from this task keeps the fact in one place.

### M2 — Severity: suggestion — Status: open

- Location: documentation/developer/reference/analyzers/comment-region-analyzer.md:22

Opportunity (documentation drift). The deleted readme section said that `allowed_prefixes` does not apply to `///` comments, and that a repo documenting its public API with `///` sets TWA0053 to none for those files. No remaining page says this. The TWA0053 page says a prefix matches the text after `//` and excludes only block comments, so a reader can expect a prefix to work on `///`. The code checks prefixes only on SingleLineCommentTrivia (source/timewarp-source-generators/comment-region-analyzer.cs, HasAllowedPrefix). Trigger (produced): a project with `///` API documentation gets TWA0053, which is on by default, and follows the new help link. Impact: the page does not give the one supported way out for documented public APIs, and hints at a setting that has no effect. Fix: extend the sentence to say that block comments and XML doc comments do not use the prefix list, and add that a repo documenting its API with `///` sets `dotnet_diagnostic.TWA0053.severity = none` in a section for those files. Recurrence: the one-page-per-rule layout from this task keeps the fact in one place.

## Reviewer notes

I compared the diff with the original card, the implementer restatement and the recorded results. The restatement matches the card, so there is no misread to record.

Code and configuration: all eight descriptors set helpLinkUri to a page that exists on this branch, with TWA0053 and TWA0054 sharing one page. The RS1015 section in .editorconfig covers every descriptor file, all of which sit directly in the analyzer project folder. TreatWarningsAsErrors is on, so removing RS2001 from NoWarn makes a stale release row fail the build. The audit baseline drops only RS2001, and NU5128 and RS1041 are unchanged. The categories and severities in the unshipped table match the descriptors.

Documents: the only full rule table is in the analyzer reference, and the other pages link to it. The five drift statements in the card are corrected or removed. The two guides are gone and nothing outside the kanban folder still names them. The relative links in the changed documents resolve, and both how-to anchors exist.

I then checked whether the deleted text held facts found nowhere else. Two user-facing facts were lost, raised as M1 and M2.

Recorded gates: the build, the isolated RS1015 and RS2001 check, and the audit are recorded and cover the change. The analyzer tests are recorded as CI only. I ran no gates.
