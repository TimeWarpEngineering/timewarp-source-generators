# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 134eed9bc8d1b4c7b83301e810f280fc3a7f4914..cfb903e9629d526af95b0f48e9d5b9f7bc07eff0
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
- Location: tools/dev-cli/endpoints/workflow-command.cs:15

Opportunity. The Design region says "readme.md and assets/** are packed into the nupkg, so .tools/timewarp/dev-cli/dev.jsonc declares them under pullRequestBuild.buildPaths". This change replaced assets/** with assets/logo.png in dev.jsonc and added .github/scripts/**, so the statement is now false. Trigger (produced): anyone reading this file at the reviewed commit. Impact: a Design region counts as intent, so a later reader could restore assets/** or expect an avatar-only pull request to build. Fix: in lines 14-17, say that readme.md and assets/logo.png are packed into the nupkg, and that dev.jsonc declares them and .github/scripts/** under pullRequestBuild.buildPaths. Comment only, no behavior change. Recurrence: name the dev.jsonc key and leave the path list to that file, so the list has one owner.

## Reviewer summary

Round 1 reviewed commit cfb903e against the task and the implementer's restatement. The restatement matches the task, so there is no misread to record. The change is correct. Only the new release job has id-token: write, and it runs only for release events and the manual probe. The ci job is contents: read and covers pull requests, master pushes and ordinary dispatches. The two job conditions are exact complements, so every event runs exactly one job. The push filter has every path the card lists, the redundant entry is gone, and dev.jsonc is narrowed as asked. The new test fails when a listed path is missing from the filter.

One suggestion is open (M1). The Design region in tools/dev-cli/endpoints/workflow-command.cs still says dev.jsonc declares assets/**, which this change made untrue. It is a comment-only fix.

I ran no build, test or audit. I relied on the recorded Results, which cover the change: a clean build, 36 dev-cli cases passing, and the pull-request-id-token warning gone. I read the cited probe run 51977320153 on GitHub. It succeeded on master, but in the old single ci job.

Follow-ups, not findings:
- Repeat the probe on master after merge. The new release job has not run there yet, and the card's done-when asks for a probe that logs in.
- The release guard exempts only kanban/ paths, so a merge that touches only files outside the filter, such as .tools/ or .githooks/, still gets no run and blocks a release until a later run. The card does not name those paths.
- The one-word BannedSymbols.txt edit is not on the card or in Results. It matches timewarp-ganda's copy and probably came from the recorded audit --fix, though I did not confirm that.

I added a round 1 note to work.md. Product files are untouched.

## Reviewer detail

fix pass needed for open findings M1
