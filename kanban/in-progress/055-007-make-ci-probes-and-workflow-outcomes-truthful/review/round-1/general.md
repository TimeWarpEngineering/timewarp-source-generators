# Round 1 — general
**Date:** 2026-12-15
**Scope reviewed:** branch `task/055-007-make-ci-probes-and-workflow-outcomes-truthful` vs `master` (`git diff master...HEAD`). Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

The change makes the trusted-publishing probe, `dev workflow` mode selection, and the release lookup/push messages report what happened. A manual probe no longer continues past a failed NuGet login, and the OK line is printed only by `.github/scripts/trusted-publishing-probe.ps1` when the login outcome is `success`. Unknown `--mode` values throw from the shared `CiModeDetector` and the handler exits 1 before any step. Release credentials move to `NUGET_API_KEY_OIDC` and `NUGET_API_KEY_SECRET` on release events only. Null registration lookups are called inconclusive, and a `--skip-duplicate` push is called a duplicate or unconfirmed instead of "Published". `build-nugets.ps1` is gone. `verify-samples` builds projects under `samples/` or says there is nothing to verify. The new test console covers that matrix (35 cases) and writes through `TimeWarp.Terminal` with no RS0030 suppression.

The implementer restatement matches the original description, the checklist, and the narrowed parent dispositions (T7, T14, D3–D6, D7 limited to the pack script). No misread. Recorded `./bin/dev build` and the new console's 35 passing cases cover the change; full `./bin/dev test` is explicitly left to CI. No issues.

Checked, and not filed:

- Workflow `defaults.run.shell` is `pwsh`, so the probe step's `$env:LOGIN_OUTCOME` is a PowerShell variable. `continue-on-error` is the release event only. The probe step's `if` uses `!cancelled()`, so a failed login still runs the script, and the script's exit 1 keeps the job failed. Release still falls through to the org secret.
- `workflow_dispatch` maps to `CiMode.Merge` instead of the old local `Pr`. Both call `RunPrWorkflowAsync`. `PullRequestBuildClassifier` decides from `GITHUB_EVENT_NAME`, and only `pull_request` can skip the build. Publish still requires `CiMode.Release`. The workflow inputs are only `merge` and `probe`, and the pipeline step does not pass `--mode`.
- Suspected contract bug, checked with `ilspycmd -t TimeWarp.Amuru.NuGetPackageService` on `TimeWarp.Amuru.Tools` 3.0.0-beta.12: `SearchAsync` returns null when nuget.org has no registration (or an empty version list) and throws on any other HTTP failure. The workflow treats that null as inconclusive and continues into `--skip-duplicate`, which is what RR-x-07 and acceptance criterion 3 ask for. A transport failure is an unhandled exception, so the release does not go green. The Design sentence that a null result "can be a transport failure" overstates this service; the behavior still fails closed.
- Duplicate and unconfirmed pushes leave exit code 0, so `Handle` still prints "Workflow completed successfully!". T14 asks to distinguish those states in status output, not to fail an idempotent skip. The "Published" claim is gone. NuGet's own skip-duplicate success text in SDK 11.0.101 `NuGet.Protocol.dll` is `Package '{0}' already exists at feed '{1}'.` and `Your package was pushed.`, which the markers match.
- `verify-samples` stays because the dev-cli capabilities audit requires the route. Empty `samples/` exits 0 with "nothing to verify" instead of "Samples verified successfully!". That matches the restatement after callers were checked.
- The beta.22 → beta.23 bump is the audit `released-version` fix, not a product change.

## Issues

No issues.
