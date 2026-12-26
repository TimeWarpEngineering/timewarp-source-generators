## Session

Implementing task 063 in its claimed worktree. Confirmed the single job, push paths and pull request build paths still match the review.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T16:47:49Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session d0c76184-64fc-4d50-a754-fae9d0aba51d, max-turns 80, artifacts verdict.json — 2026-12-26T16:49:30Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T16:52:52Z

## Goal (implementer restatement)

- Give the release steps their own CI job and complete the paths that trigger CI.
- RR-delivery-01. Move login, probe and release into a `release` job in `workflow.yml` that has `id-token: write` and runs only for release events and the probe.
- Leave `ci` with `contents: read`.
- Give the job an `if` that compares `github.event_name` directly.
- RR-delivery-02. Add `.editorconfig`, `BannedSymbols.txt`, `timewarp-source-generators.slnx`, `readme.md`, `assets/logo.png`, `.config/dotnet-tools.json` and `.github/scripts/**` to the push filter.
- Delete the redundant `source/Directory.Build.props` entry at line 20.
- In `dev.jsonc`, add `.github/scripts/**` and narrow `assets/**` to the logo.
- A DT case fails for a build file that is missing from the push filter.
- The `pull-request-id-token` audit warning is gone.
- A probe run on master logs in.
- Check each place before changing it, change only what this card names, leave out the optional GitHub environment and stop before a release.
- M1. Correct the Design region to point to `pullRequestBuild.buildPaths` for packed inputs and workflow scripts.

## Results

Only the release job can request a NuGet publishing token. It runs on published releases and manual probes. Pull requests, master pushes and ordinary manual runs use read-only CI. The push filter now covers the missing build and package inputs, and the pull request classifier includes workflow scripts and the packed logo while excluding avatar-only changes.

### How to validate

- `./bin/dev build` passed on both the initial implementation and the M1 fix with zero warnings and zero errors.
- `tests/timewarp-source-generators-dev-cli-tests/program.cs` registered the new case. The compiled console passed all 36 cases via `dotnet tests/timewarp-source-generators-dev-cli-tests/bin/Release/net11.0/timewarp-source-generators-dev-cli-tests.dll`.
- `tests/timewarp-source-generators-dev-cli-tests/push-filter-tests.cs` passed. Temporarily omitting `BannedSymbols.txt` produced exactly one failure naming that missing entry. Restored the filter before audit. Both files belong to the console and have no standalone Jaribu guard.
- Smoke with `gh workflow run workflow.yml --ref master -f mode=probe`. [Master run 51977320153](https://github.com/TimeWarpEngineering/timewarp-source-generators/actions/runs/51977320153) passed login and probe on f87a130, before the job split. Repeat after merge to exercise the new job on master.
- Expect the probe to run only the release job, report successful login and skip publishing. Expect a pull request to run only the read-only CI job. No release was triggered.
- `ganda repo audit --fix` passed on both runs with 45 passes, zero failures and three warnings (build-code-style, package-project-link HTTP 404 and written-paths in .editorconfig and a prior review). The pull-request-id-token warning is gone.

- M1 changed only a comment. No test files changed or were named by the finding. Verified the comment against `dev.jsonc` and the package inputs.

### Review

- Round 1 (effort 1, `general`) reviewed cfb903e: 0 bugs, 1 suggestion open (M1, a stale `assets/**` statement in the Design region of `tools/dev-cli/endpoints/workflow-command.cs`), 0 nits. M1 addressed in the fix pass. The comment points to `pullRequestBuild.buildPaths` for the packed readme, logo and workflow scripts. The restatement matches the task. Findings are in `review/round-1/`.
- Round 2 (effort 1, `general`) reviewed d5af55a, the fix delta since cfb903e: M1 fixed, no new findings. Final counts: 0 bugs, 1 suggestion fixed, 0 nits; 0 open, 0 wontfix. Disposition: clean. Framework in `review/review-framework.md`, merged findings in `review/round-2/`.

### Notes

The optional GitHub environment remains out of scope. A branch writer can still change the workflow itself. Restricting that route requires the owner to update the nuget.org policy as well.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
