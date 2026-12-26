# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 634b9c8be916b4c23ec6f6c5ae1b3f00c179ead3..9a41b5773c2e07386c5cba15f865fdd1b6ba17d4
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/releases.md:5

Opportunity. The release notes omit this consumer-visible change. Trigger (produced): source/Directory.Build.props:32 sets the version to 1.0.0-beta.24, the latest tag is v1.0.0-beta.23, and the open beta.24 section already records tasks 065 and 070, including which local copies consumers can delete. It says nothing about TWA0055's built-in list. Impact: ganda, state, architecture and nuru get no notice that their local exemptions for these seven methods are now redundant, and removing them is the purpose of this card. Fix: add a short task 073 paragraph to the 1.0.0-beta.24 section. Name the two NavigationManager methods and the five TextWriter methods, say that matching exempt_methods entries and [OmitsBaseCall] attributes can be deleted, and say that TextWriter.FlushAsync is still checked, so its opt-out must stay. Recurrence: no existing check found; this is a judgment about whether a change is visible to consumers.

## Reviewer notes

Reviewed the diff 634b9c8..9a41b57, the full analyzer, the shape tests and their runner, the analyzer reference page, the release notes, the task 062 evidence and the recorded results. The built-in check matches the immediate overridden method by containing type, namespace and method name, and it excludes nested types. A same-named type in another namespace is still reported, and a test row covers that. An override of a derived type's own override, such as StringWriter.Write, is also still checked, which matches how the configured list works. The configured list still applies after the built-in check. The code fix needs a TWA0055 diagnostic, so skipping the diagnostic also stops the harmful insertion. All seven methods meet the two-repository rule: architecture .editorconfig:437 and state .editorconfig:349 for NavigationManager, ganda .editorconfig:426 and nuru nuru-console-router.cs:80-123 for TextWriter. FlushAsync is exempt only in nuru and correctly stays checked. The tests have one row per built-in method, plus rows for FlushAsync and an unrelated TextWriter. No check was weakened or silenced beyond the approved decision. The recorded validation covers the change, and the restated goal matches the task. The only finding is the missing release note (M1).
