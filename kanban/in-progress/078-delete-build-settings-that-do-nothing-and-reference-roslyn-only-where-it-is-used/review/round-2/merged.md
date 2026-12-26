# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a6068bc47835692a3e7e7a61bef1cfe6541a28dd..ced5cbcf69ad2c1ac83ae7793e6d4b57fad965fe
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
- Location: Directory.Build.props:75

Opportunity (deletion). The added `And '$(CommitHash)' != 'unknown'` had no effect, because the pinned TimeWarp.Build.Tasks 2.0.1-beta.5 leaves CommitHash empty when git fails. Fixed in 37030f9: the condition is again `'$(CommitHash)' != '' And $(_CommitDateAttributeCount) != 1`. work.md now records under Spec corrections and Results that beta.5 already resolved RR-packaging-11, and the `CommitHash=unknown` validation step was replaced with an empty-hash pass and a real-hash failure.

## Reviewer summary

Round 2 review of task 078 at ced5cbc. M1 is fixed and there are no new findings, so the disposition is clean.

M1: commit 37030f9 removed the dead `unknown` hash condition from Directory.Build.props. The check is back to requiring one CommitDate whenever CommitHash is not empty. work.md now says that TimeWarp.Build.Tasks 2.0.1-beta.5 already resolved RR-packaging-11, and the misleading validation step is gone.

Merge of master (8bdf03f): the only product file that conflicted was tools/dev-cli/endpoints/test-command.cs. The resolution keeps master's shared CommandRunner and local repoRoot, and keeps this task's removal of DOTNET_ROLL_FORWARD. No conflict markers remain. Compared with master, the branch still contains only the deletions and moves the card names. It also merges cleanly with the current local master (800f70d).

I did not run the build, tests or audit. The implementer recorded that self-install, the five-project build, the dev CLI tests under coverage (33 checks) and the audit all passed again after the merge.

Still to confirm: the full `dev test` run is left to CI on the pull request. That run also has to show that dotnet-coverage starts from the tool manifest's roll-forward setting alone.

I added the review disposition to Results in work.md and left it unstaged for the host.
