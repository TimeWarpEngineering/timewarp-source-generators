# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 134eed9bc8d1b4c7b83301e810f280fc3a7f4914..cfb903e9629d526af95b0f48e9d5b9f7bc07eff0
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: tools/dev-cli/endpoints/workflow-command.cs:15

Opportunity. The Design region says "readme.md and assets/** are packed into the nupkg, so .tools/timewarp/dev-cli/dev.jsonc declares them under pullRequestBuild.buildPaths". This change replaced assets/** with assets/logo.png in dev.jsonc and added .github/scripts/**, so the statement is now false. Trigger (produced): anyone reading this file at the reviewed commit. Impact: a Design region counts as intent, so a later reader could restore assets/** or expect an avatar-only pull request to build. Fix: in lines 14-17, say that readme.md and assets/logo.png are packed into the nupkg, and that dev.jsonc declares them and .github/scripts/** under pullRequestBuild.buildPaths. Comment only, no behavior change. Recurrence: name the dev.jsonc key and leave the path list to that file, so the list has one owner.

## Reviewer notes

Reviewed the full diff from the merge base to cfb903e, the final workflow.yml, dev.jsonc, the new push filter test, the existing probe and CI mode tests, the workflow command's Design region, and the shared PullRequestBuildClassifier and release guard sources from TimeWarp.Nuru.DevCli.

Token isolation: id-token: write exists only on the release job. The ci and release conditions are complements that compare github.event_name directly, so each event runs exactly one job. The login fallback, probe step, key handoff through the environment and artifact upload keep their earlier behavior. The probe skips SDK setup, which is safe because it only runs a pwsh script.

Path lists: all seven paths on the card are in the push filter, and source/Directory.Build.props is still covered by source/**. The classifier checks buildPaths before its default non-build roots, so .github/scripts/** and assets/logo.png do trigger a pull request build, and avatar-only changes do not.

Test: it reads the push paths block from the workflow and names any missing entry. The recorded negative check supports that. Its required list is hand-kept, so it does not discover new build inputs.

Record: Results and How to validate cover the change and state that the cited probe ran before the job split. The restatement matches the task.

Conclusion: no bugs. One suggestion, M1, for a Design statement this change made stale.
