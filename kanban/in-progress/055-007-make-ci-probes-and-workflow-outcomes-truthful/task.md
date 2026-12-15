# Make CI probes and workflow outcomes truthful

## Description

A failed publishing probe, invalid mode or skipped operation must not be presented as a successful action. Preserve normal release fallback and PR classification.

## Goal (implementer restatement)

CI and the dev CLI must never report success for something that did not succeed.

Acceptance criteria:

1. Trusted-publishing probe (`workflow_dispatch` with `mode: probe`): a failed NuGet OIDC login fails
   the job, and the "OK" line prints only when the login step's outcome is `success`. The release
   event keeps its fallback from OIDC to the org API key secret. The probe decision is a script that
   repeatable checks run with simulated outcomes (success, failure, skipped, empty); nothing logs in
   or publishes.
2. `dev workflow --mode <value>` rejects any value other than pr, merge or release with a nonzero
   exit and no build. Event-derived defaults: push → merge, release → release, pull_request /
   unset → pr, and workflow_dispatch never publishes. Checks cover each explicit mode, each event
   default and the invalid case.
3. Release output names what was observed: a NuGet search that returns nothing is "inconclusive",
   not "not published"; a `--skip-duplicate` push that skipped an existing version is "duplicate,
   nothing new published"; only a push NuGet confirms prints "Published". Checks stub null, found,
   not-found lookups and published, duplicate, unconfirmed and failed pushes.
4. The release API key no longer appears on a command line: the workflow hands the OIDC key and
   the secret to `dev workflow` through environment variables only (release events only), and the
   CLI chooses OIDC first, then the secret, and never prints the value. The `--api-key` option goes.
   Checks cover the selection with inert fixture strings.
5. With callers checked, delete the obsolete `build-nugets.ps1`. The `verify-samples` route stays
   because `ganda repo audit` (dev-cli-capabilities) requires it, but it no longer claims success
   without checking: it builds each project under `samples/`, or says there is nothing to verify.
   Update endpoint help and the stale test-command Design text.
6. The new test console fixes RS0030 (banned `System.Console`) by writing through
   `TimeWarp.Terminal.Terminal` instead of suppressing it.
7. Record `./bin/dev build` and the new test project's result under Results.

## Checklist

- [x] In .github/workflows/workflow.yml fail a bad manual probe and print success only after success. Exercise both cases separately from release fallback. Use simulated outcomes, no real release or publishing.
- [x] Reject invalid explicit workflow modes with a nonzero result. Test PR, merge, release and event-derived defaults. Distinguish inconclusive package lookup and idempotent duplicate pushes from confirmed new publication.
- [x] Keep release credentials out of command arguments and logs; use the existing environment-based handoff. Test control flow only with inert fixtures.
- [x] Check callers before removing the no-op verify-samples route and obsolete build-nugets.ps1 path. Update affected endpoint help and stale test-command Design text. Demonstrate the negative paths with repeatable checks.
- [x] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 6ea3400a-e19c-4d35-9702-2a12affc4086, max-turns 500, Done — 2026-12-15T05:30:31Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session a31eb55c-cde1-4fe2-99e0-1f4513509237, max-turns 500, Done — 2026-12-15T10:06:04Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 330211e5-fce5-4507-99d4-b3e590881e5e, max-turns 500, Done — 2026-12-15T10:10:18Z
- Review oracle: general reviewer (grok, session 01a2792f-8368-7193-a982-a4a721b0b77b), effort 3, round 1, 2026-12-15. Disposition clean.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2792f-8368-7193-a982-a4a721b0b77b, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-15T10:26:18Z

## Review

- Round 1: Done

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T7, T14. Original checklist: D3–D6, D7 (legacy pack script).
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-06, RR-pipeline-04, RR-x-07, RR-pipeline-03. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.

## Results

`dev workflow`, the CI workflow and the trusted-publishing probe now only report what actually
happened. A manual probe with a failed NuGet OIDC login fails the job and never prints the OK
line; only a release continues past a failed login (`continue-on-error` is now
`${{ github.event_name == 'release' }}`), and the probe result is a small script
(`.github/scripts/trusted-publishing-probe.ps1`) that prints OK only for the `success` outcome.
`dev workflow --mode <typo>` exits 1 before any step: the handler now uses the shared
`CiModeDetector` from TimeWarp.Nuru.DevCli, which throws on an unknown mode (one visible change:
an un-moded `workflow_dispatch` now reports Merge instead of Pr; both build and test only). The
release path says what NuGet showed: an empty search is "inconclusive", a `--skip-duplicate` push
that skipped an existing version says no new version was published, an exit-0 push without
NuGet's "Your package was pushed." is "unconfirmed", and only a confirmed push prints "Published".
The release API key no longer appears on a command line: `--api-key` is gone, the workflow sets
`NUGET_API_KEY_OIDC` and `NUGET_API_KEY_SECRET` on release events only, and `dev workflow` picks
OIDC first, then the secret, printing only the source. The obsolete `build-nugets.ps1` was deleted (no callers in
workflows, dev CLI, docs or readme). The `verify-samples` stub, which printed "Samples verified
successfully!" without checking anything, now builds each project under `samples/` and fails on
a failed build, or prints "No sample projects under samples/; nothing to verify." when there are
none (this repo has none). The route stays because the repo audit requires it. The
pure decision logic lives in `tools/dev-cli/ci/` and is checked by a new console,
`tests/timewarp-source-generators-dev-cli-tests`, which `dev test` (and so CI) now runs; it
writes through `TimeWarp.Terminal` (no RS0030 suppression). The test-command Design text was
refreshed.

Gates:

- `./bin/dev build` (final tree, after `dev self-install` rebuilt the changed dev CLI): exit 0, Build succeeded, 0 errors (fix pass: RS0030 NoWarn removed, verify-samples restored).
- `dotnet run --project tests/timewarp-source-generators-dev-cli-tests/timewarp-source-generators-dev-cli-tests.csproj -c Release`: exit 0, Passed 35, Failed 0 (fix pass rerun). This is a console project, not a standalone Jaribu runfile (no `#if !JARIBU_MULTI` guard); CI also runs it through `dev test`.
- `./bin/dev deps check`: not available in this repo's dev CLI. The change adds package references (TimeWarp.Amuru, TimeWarp.Nuru.DevCli with `ExcludeAssets="all"`) to the new test project at the existing central versions; no version changed.
- Full `./bin/dev test` not run locally per walk rules; CI runs it on the pull request.

### How to validate

Smoke:

1. `./bin/dev workflow --mode releas; echo $?`
2. `env -u NUGET_API_KEY_OIDC -u NUGET_API_KEY_SECRET GITHUB_EVENT_NAME=release ./bin/dev workflow; echo $?`
3. `pwsh -NoProfile -File .github/scripts/trusted-publishing-probe.ps1 -LoginOutcome failure; echo $?` and the same with `-LoginOutcome success`.
4. `dotnet run --project tests/timewarp-source-generators-dev-cli-tests/timewarp-source-generators-dev-cli-tests.csproj -c Release`
5. `./bin/dev --capabilities | grep -E 'api-key'` and `./bin/dev verify-samples; echo $?`

Expect:

1. `Error: Unknown --mode 'releas'. Valid values: pr, merge, release.` and exit 1, with no clean or build. (Run locally: matched.)
2. `::error::No NuGet API key: NUGET_API_KEY_OIDC and NUGET_API_KEY_SECRET are both empty.` and exit 1 before the version check, build or push. (Run locally: matched.)
3. `failure` prints the `::error::Trusted publishing probe failed` line and exits 1 with no OK line; `success` prints `Trusted publishing OK` and exits 0.
4. `Passed: 35  Failed: 0`: CI mode matrix and rejection, API key selection with inert fixtures, null/found/not-listed lookups, published/duplicate/unconfirmed/failed pushes, probe script with success/failure/cancelled/skipped/empty outcomes, and workflow.yml checks that only a release continues past a failed login and that no `--api-key` reaches the command line.
5. No `api-key` output; `verify-samples` prints `No sample projects under samples/; nothing to verify.` and exits 0. (Run locally: matched.)

### Review disposition

Round 1, roster general, effort 3. Counts: bug 0, suggestion 0, nit 0 (all open/fixed/wontfix zero). Disposition: **clean**. No wontfix and no escalation. The restatement matches the original task; no misread under Learnings.

Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Parked

2026-12-15 at ci: No CI checks ran on PR #65 into master (waited 10m; saw no workflow run for head beb3566); a workflow on master triggers pull_request, but no check registered; the usual cause is a paths filter on that pull_request trigger, which is off the CI standard (one workflow.yml, no paths on pull_request, so every pull request reports CI). Fix: run ganda repo audit in that repo (check workflow-file) and land its fix. Refusing merge. Exception only: --allow-no-ci merges unverified.

No failing command output.
