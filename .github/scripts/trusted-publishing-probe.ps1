#!/usr/bin/env pwsh
# Purpose: report the trusted-publishing probe from the NuGet login step outcome.
# Design: workflow.yml passes steps.nuget-login.outcome. Only 'success' prints OK
# and exits 0. failure, cancelled, skipped or an empty value print an error and
# exit 1, so a green probe means the OIDC exchange succeeded. The release
# fallback to the org secret lives in dev workflow, not here. Task 055-007 (RR-x-06).
param(
  [string]$LoginOutcome = ''
)

if ($LoginOutcome -eq 'success') {
  Write-Host 'Trusted publishing OK: the OIDC exchange succeeded for this repo + workflow.yml.'
  exit 0
}

$shown = if ([string]::IsNullOrWhiteSpace($LoginOutcome)) { '(none)' } else { $LoginOutcome }
Write-Host "::error::Trusted publishing probe failed: NuGet login outcome was '$shown'. The trust policy for this repo + workflow.yml is missing or misconfigured on NuGet.org."
exit 1
