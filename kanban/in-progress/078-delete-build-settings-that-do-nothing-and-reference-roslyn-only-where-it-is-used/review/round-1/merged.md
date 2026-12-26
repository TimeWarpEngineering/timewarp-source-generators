# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: a4df2aa307f38e35329d856781dfcd7c5c5441b6..a6068bc47835692a3e7e7a61bef1cfe6541a28dd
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
- Location: Directory.Build.props:75

Opportunity (deletion). The added `And '$(CommitHash)' != 'unknown'` has no effect, in a task that deletes settings with no effect. Trigger (produced): the repo pins TimeWarp.Build.Tasks 2.0.1-beta.5 (commit 43709fe, already an ancestor of this branch). Its GitMetadataTask logs warning TWBT0002 and leaves CommitHash and CommitDate empty when git fails; its readme line 91 says so, and the assembly has no `unknown` literal. Upstream task 037 made that change. The card describes snapshot 55e110f47, which pinned beta.4, and its constraint says to check that each place still looks as described before changing it. Targeted check, run because I suspected the condition was dead: on a `git archive` copy outside git, `CI=true dotnet msbuild source/timewarp-source-generators-code-fixes/timewarp-source-generators-code-fixes.csproj -restore "-t:TimeWarpSetGitMetadata;VerifyCommitDateMetadata"` returned an empty CommitHash and exited 0. With the new condition removed, the same two targets also exited 0. The recorded validation passed only because it injected `-p:CommitHash=unknown`, a value the task no longer returns. Impact: a dead condition suggests a sentinel value that no longer exists, and the Results claim that builds without git metadata now accept the unknown hash is wrong. Fix: restore the condition to `'$(CommitHash)' != '' And $(_CommitDateAttributeCount) != 1`. In work.md, replace the unknown-hash sentence in Results and the `CommitHash=unknown` validation bullet with a note that beta.5 already resolved RR-packaging-11. Recurrence: none needed once the condition is deleted; the existing empty-hash test covers this case.

## Reviewer summary

I reviewed task 078 at a6068bc against the task and the implementer's restatement. The restatement matches the task, so there is no misread to record. One finding is open, M1.

M1: the new `And '$(CommitHash)' != 'unknown'` condition in Directory.Build.props does nothing. The repo now uses TimeWarp.Build.Tasks 2.0.1-beta.5, which leaves CommitHash empty when git fails, and the existing `!= ''` test already covers that. The card was written against snapshot 55e110f47, which used beta.4. I ran the two metadata targets on a copy exported outside git with CI=true. The check passed with the new condition and also without it. The fix is to delete the condition and correct the matching sentences in work.md.

The other deletions match the card. That covers the Roslyn references, repeated project settings, editorconfig and gitignore rows, dev CLI suppressions, usings, the roll-forward variable and the audit baseline. HEAD merges cleanly with the local origin/master ref.

I did not run the build, tests or audit. The implementer recorded a passing build, self-install, coverage smoke run and audit. The full `dev test` that the card asks for has not run, because the walk leaves it to CI on the pull request. That CI run also has to confirm that coverage starts without DOTNET_ROLL_FORWARD.

I removed my temporary copy and added a short review note to work.md.

## Reviewer detail

fix pass needed for open findings M1
