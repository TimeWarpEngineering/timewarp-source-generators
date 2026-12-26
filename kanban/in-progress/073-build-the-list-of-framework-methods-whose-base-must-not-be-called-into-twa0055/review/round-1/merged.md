# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 634b9c8be916b4c23ec6f6c5ae1b3f00c179ead3..9a41b5773c2e07386c5cba15f865fdd1b6ba17d4
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/releases.md:5

Opportunity. The release notes omit this consumer-visible change. Trigger (produced): source/Directory.Build.props:32 sets the version to 1.0.0-beta.24, the latest tag is v1.0.0-beta.23, and the open beta.24 section already records tasks 065 and 070, including which local copies consumers can delete. It says nothing about TWA0055's built-in list. Impact: ganda, state, architecture and nuru get no notice that their local exemptions for these seven methods are now redundant, and removing them is the purpose of this card. Fix: add a short task 073 paragraph to the 1.0.0-beta.24 section. Name the two NavigationManager methods and the five TextWriter methods, say that matching exempt_methods entries and [OmitsBaseCall] attributes can be deleted, and say that TextWriter.FlushAsync is still checked, so its opt-out must stay. Recurrence: no existing check found; this is a judgment about whether a change is visible to consumers.

## Reviewer summary

Round 1 review of task 073 at 9a41b57. TWA0055 now skips NavigateToCore and SetNavigationLockState on NavigationManager, and Write, WriteLine, WriteAsync, WriteLineAsync and Flush on TextWriter. I found no correctness problems. I checked the list against the consumer repositories: architecture and state both exempt the two NavigationManager methods, and ganda and nuru both exempt the five TextWriter methods. Only nuru exempts FlushAsync, and it is still checked, as Steven's two-repository rule requires. The implementer's restated goal matches the task, so there is no misread to record.

One suggestion is open (M1): the unreleased 1.0.0-beta.24 section of the release notes does not mention the new built-in list or say which local exemptions consumers can delete.

I ran no build, tests or audit. The recorded results cover the change: a clean build, 170 passing analyzer cases, and an audit with zero failures and two advisory warnings. I added a review section to work.md and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1
