# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7e190f2008999443b4168d2ece90a793139c2bba..87571a35e0132815ca515f3f8fd2fb081dffedf0
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/reference/analyzers/global-usings-rule-analyzer.md:37

Opportunity (documentation drift). The TW0007 page says a file starting with `#!` is skipped, but not that a file pulled in by `#:include` has no shebang and still reports. The deleted guide (Step 3) and the deleted readme section both said this. It now survives only in the analyzer's Design region and an old release note (documentation/releases.md:71). Trigger (produced): org repos use such files, for example timewarp-amuru tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs:4 includes shell-builder-analyzer.shared.cs. Impact: someone who follows the new help link from TW0007 on an included file is told to move the using to global-usings.cs. The Design region says a runfile cannot see that file, so the move can break it. Fix: beside the `#!` bullet, or under 'Move a reported using', say that a `#:include` file has no shebang and still reports, and that its usings stay when it is named in `excluded_files` or covered by a section with severity none. Recurrence: the one-page-per-rule layout from this task keeps the fact in one place.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/reference/analyzers/comment-region-analyzer.md:22

Opportunity (documentation drift). The deleted readme section said that `allowed_prefixes` does not apply to `///` comments, and that a repo documenting its public API with `///` sets TWA0053 to none for those files. No remaining page says this. The TWA0053 page says a prefix matches the text after `//` and excludes only block comments, so a reader can expect a prefix to work on `///`. The code checks prefixes only on SingleLineCommentTrivia (source/timewarp-source-generators/comment-region-analyzer.cs, HasAllowedPrefix). Trigger (produced): a project with `///` API documentation gets TWA0053, which is on by default, and follows the new help link. Impact: the page does not give the one supported way out for documented public APIs, and hints at a setting that has no effect. Fix: extend the sentence to say that block comments and XML doc comments do not use the prefix list, and add that a repo documenting its API with `///` sets `dotnet_diagnostic.TWA0053.severity = none` in a section for those files. Recurrence: the one-page-per-rule layout from this task keeps the fact in one place.

## Reviewer summary

Round 1 review of task 067 at 87571a35. All four checklist items are done as the card asks:
- All eight descriptors link to an existing reference page.
- RS1015 is an error for the analyzer project.
- RS2001 is gone from NoWarn and the audit baseline, and NU5128 stays.
- The unshipped table matches the descriptors, with class names only in Notes.
- The one rule table is in the analyzer reference, and the readme has a one-sentence summary of the rules.
- Both how-to guides are deleted, after the steps for moving a using went into the TW0007 page.

I found no bugs. There are two open suggestions. Deleting the guides and readme sections also removed two pieces of user guidance that no reference page carries: how TW0007 treats `#:include` files (M1), and that `allowed_prefixes` does not apply to `///` comments (M2). Each needs a sentence or two on a page the new help links open.

I ran no build, test or audit. I relied on the recorded results: the build passed with zero warnings, an isolated compiler check produced RS1015 and RS2001 as errors, and the audit passed 45 checks. The analyzer test files are recorded as running in CI only, so CI is the first test run for this change. I ran a read-only script over the relative links in the changed documents, and none are broken.

I added a short review note to `work.md` and left it unstaged.

Two similar stale statements are outside this card, so I did not raise them as findings:
- `type-stem-identifier-analyzer.md` says a property of any other named type still reports, then lists exceptions.
- `partial-properties-field-keyword.md` still says XML documentation stays in the C# file.

## Reviewer detail

fix pass needed for open findings M1, M2
