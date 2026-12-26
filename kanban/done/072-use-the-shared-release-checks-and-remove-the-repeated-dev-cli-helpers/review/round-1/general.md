# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: efe99ff52a223d1a69996617cac7257e53bf3405..7bd1b751aaf29c731e9819ccf1a7dd073603e4cb
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tools/dev-cli/global-usings.cs:20

Opportunity. This change deletes ReadVersion, the last user of Regex and Match in tools/dev-cli, so the System.Text.RegularExpressions global using is now unused. Trigger (produced): a search of tools/dev-cli finds no Regex use, and the DevCli package sources write the namespace in full. Impact: none at run time, only a leftover line. Fix: delete the line. Recurrence: IDE0005 would report it, but tools/dev-cli/Directory.Build.props suppresses that rule. Wontfix: it is harmless, the list already has other unused entries such as System.Xml.Linq, and the card says to change only what it names.

## Reviewer notes

I reviewed the full product diff, the task card, the implementer's restatement and Results, workflow.yml, the solution file, the dev CLI config, and the DevCli 4.0.0-beta.31 sources the change now calls.

RR-delivery-04: The version reader trims the value and returns null when it is missing, and the handler reports that and exits 1. The tag check is now an exact match on v plus the version, still only on release events, and the repository's recent tags use that form. The NuGet check gets the package id and version explicitly, so it does not depend on the packages setting in dev.jsonc. Its feed defaults to nuget.org. Every inconclusive answer becomes an HttpRequestException that sets exit code 1, and RunStepAsync stops there. The services the handler needs are already registered in dev.cs. The three local methods, the lookup classifier, its four test cases and the NURU051 text are deleted, and no references to them remain outside kanban.

RR-delivery-06: FindRoot and RunAsync now live in CommandRunner with the same messages and exit codes as before. The mutable handler fields became parameters. The local build command named on the card was already removed by task 071, and the implementer noted that. The test project list sits in ci/, which the dev CLI test console already compiles, and the new case fails if the list and the solution differ, duplicates included.

The recorded results cover the change. They exercise the failed lookup through check-version alone, not through the workflow command; reading the code settles that the workflow stops. I found no correctness problem, only one leftover global using.
