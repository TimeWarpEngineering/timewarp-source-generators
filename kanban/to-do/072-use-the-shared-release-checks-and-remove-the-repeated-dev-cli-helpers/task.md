# Use the shared release checks, and remove the repeated dev CLI helpers

## Description

Three release checks repeat what the DevCli package has, and one continues when nuget.org gives no clear answer. Several small dev CLI helpers are repeated too.

## Depends on

- 071

## Checklist

- [ ] **RR-delivery-04:** The release step rewrites three checks the DevCli package already provides, one of them weaker.
  - Where: `tools/dev-cli/endpoints/workflow-command.cs:33-35,48,53,144-153,210-265`; `tools/dev-cli/ci/nuget-lookup-outcome.cs`; `tools/dev-cli/dev.cs:36-41`; `tests/timewarp-source-generators-dev-cli-tests/release-outcome-tests.cs:19-22,38-39`.
  - Fix: call `PropsVersionReader`, `TagAssertion` and `CheckVersionCommand.Handler`. Then delete the three methods, `nuget-lookup-outcome.cs`, its four cases and the NURU051 text. Keep `release-api-key.cs` and `nuget-push-outcome.cs`; the package has no equivalent.
  - Note: Three checks repeat the DevCli package, and the NuGet one continues when the lookup is inconclusive
- [ ] **RR-delivery-06:** Dev CLI handlers repeat the same helpers, and the test list repeats the solution.
  - Where: `tools/dev-cli/endpoints/build-command.cs:48-60,87-112`; `test-command.cs:30-35,61-74,181-206`; `verify-samples-command.cs:30-36`; `workflow-command.cs:91-102`.
  - Fix: one internal helper with `FindRoot` and `RunAsync(command, quiet, message, ct)`, and parameters instead of fields. For the list, one DT case can compare it with the `tests/` entries of the `.slnx`.
  - Note: Repeated helpers, and a hand-kept test project list

## Notes from the review

- Call `PropsVersionReader`, `TagAssertion` and `CheckVersionCommand.Handler`. Keep `release-api-key.cs` and `nuget-push-outcome.cs`.
- **Changes behavior on purpose:** a release now stops when nuget.org gives no clear answer. Today it continues.
- Nuru's shared pipeline would replace more, but it publishes the package CI tested instead of building again. The Design region here
  chose the second. Switching is a separate decision that no finding asks for.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T11 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

Short names from the review: DT is `tests/timewarp-source-generators-dev-cli-tests/`.
