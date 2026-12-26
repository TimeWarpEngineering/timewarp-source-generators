# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: efe99ff52a223d1a69996617cac7257e53bf3405..7bd1b751aaf29c731e9819ccf1a7dd073603e4cb
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: tools/dev-cli/global-usings.cs:20

Opportunity. This change deletes ReadVersion, the last user of Regex and Match in tools/dev-cli, so the System.Text.RegularExpressions global using is now unused. Trigger (produced): a search of tools/dev-cli finds no Regex use, and the DevCli package sources write the namespace in full. Impact: none at run time, only a leftover line. Fix: delete the line. Recurrence: IDE0005 would report it, but tools/dev-cli/Directory.Build.props suppresses that rule. Wontfix: it is harmless, the list already has other unused entries such as System.Xml.Linq, and the card says to change only what it names.

## Reviewer summary

I reviewed task 072 at 7bd1b75 against efe99ff. The change does what the card asks, and no finding is open.

The release path now uses the DevCli package's PropsVersionReader, TagAssertion and CheckVersionCommand.Handler. I read their source in package 4.0.0-beta.31. A network error, timeout, non-404 error status, non-JSON body or empty version index sets exit code 1. RunStepAsync then stops the release before clean, build, test and push. That is the behavior change the card wanted. The old lookup classifier, its four tests and the NURU051 text are gone, and release-api-key.cs and nuget-push-outcome.cs are kept.

CommandRunner keeps the old exit codes and messages for the test and verify-samples handlers. The new console test compares the test project list with the solution file. The implementer's restated goal matches the card, so there is no misread to record.

There is one nit, marked wontfix: a global using that nothing needs any more. The disposition is accepted-exceptions, and I recorded it in work.md.

I ran no build, test or audit; I relied on the recorded results. Those cover the tag mismatch through `dev workflow` and the failed lookup through `dev check-version` on its own. Nobody has run a failed lookup through `dev workflow --mode release`; I confirmed that stop by reading the code.
