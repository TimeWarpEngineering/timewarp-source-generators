# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 9a41b5773c2e07386c5cba15f865fdd1b6ba17d4..79a71d8e03e34fd639ee2222fbbf5aabdb330649
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/releases.md:11

Opportunity. The 1.0.0-beta.24 release notes omitted TWA0055's built-in exempt list, so consumers got no notice that their local exemptions were redundant. Fixed in 883cec1: the section now has a task 073 paragraph that names the two NavigationManager methods and the five TextWriter methods, says matching exempt_methods entries and [OmitsBaseCall] attributes can be deleted, and says to keep any opt-out for TextWriter.FlushAsync. The text matches IsExempt in override-calls-base-analyzer.cs.

## Reviewer summary

Round 2 review of task 073 at 79a71d8. M1 is fixed and there are no new findings, so the disposition is clean.

The only product change since round 1 is one paragraph in the 1.0.0-beta.24 section of documentation/releases.md. It names all seven exempt methods, tells consumers they can delete matching exempt_methods entries and [OmitsBaseCall] attributes, and says to keep any opt-out for TextWriter.FlushAsync. I compared it with the analyzer code and they agree. The project version is 1.0.0-beta.24 and the latest tag in this clone is v1.0.0-beta.23, so the note is in the right section.

I ran no build, tests or audit. The recorded results for the fix pass show a clean build and an audit with zero failures and three advisories. The branch is five commits behind master; those commits touch only kanban files, and a trial merge had no conflicts.

I updated the review section of work.md with the round 2 result, final counts and disposition, and left it unstaged for the host. Once this version is released, ganda, state, architecture and nuru can remove their redundant exemptions.
