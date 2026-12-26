## Goal (implementer restatement)

- Use the shared release checks, and remove the repeated dev CLI helpers
- **RR-delivery-04:** The release step rewrites three checks the DevCli package already provides, one of them weaker.
  - Fix: call `PropsVersionReader`, `TagAssertion` and `CheckVersionCommand.Handler`. Then delete the three methods, `nuget-lookup-outcome.cs`, its four cases and the NURU051 text. Keep `release-api-key.cs` and `nuget-push-outcome.cs`; the package has no equivalent.
- **RR-delivery-06:** Dev CLI handlers repeat the same helpers, and the test list repeats the solution.
  - Fix: one internal helper with `FindRoot` and `RunAsync(command, quiet, message, ct)`, and parameters instead of fields. For the list, one DT case can compare it with the `tests/` entries of the `.slnx`.
- **Changes behavior on purpose:** a release now stops when nuget.org gives no clear answer. Today it continues.
- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Implementer Codex, task 072, uncapped, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:30:37Z
- Review oracle, round 1: Claude Opus 5.6 (claude-opus-5-6), effort 2, roster general, 2026-12-27.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 1217f410-e5da-4a62-b45f-c095c01e7a27, max-turns 120, artifacts verdict.json — 2026-12-26T17:32:34Z

## Review

- Round 1: Done

## Notes

Task 071 already replaced the local build handler with the DevCli package build command. The remaining local handlers share CommandRunner. The solution comparison ignores order so the CLI retains its existing console sequence.

## Results

The release workflow uses DevCli to read the version, require the exact v-prefixed tag on release events, and stop before cleaning or rebuilding if NuGet cannot confirm publication status. API key selection, rebuilding and push reporting stay local. The local handlers now share repository discovery and command execution, and a console test checks the CLI project list against the solution.

Review disposition: accepted-exceptions after 1 round (effort 2, roster general), reviewed at 7bd1b75. Final counts: 0 open, 0 fixed, 1 wontfix (nit). M1 is wontfix: the `System.Text.RegularExpressions` global using in `tools/dev-cli/global-usings.cs` has no remaining user. It is harmless, that list already carries other unused entries, and the card limits the change to what it names. Files: `review/review-framework.md`, `review/round-1/merged.md`.

### How to validate

- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded. `./bin/dev build` passed with zero warnings and zero errors.
- `./bin/dev --capabilities` lists no test file parameter. The changed files below have no standalone JARIBU_MULTI guard. CI runs them together. Local smoke with `dotnet tests/timewarp-source-generators-dev-cli-tests/bin/Release/net11.0/timewarp-source-generators-dev-cli-tests.dll` passed all 33 cases.
- `program.cs` ran the registered console cases and returned 0.
- `release-outcome-tests.cs` passed four key selection and six push outcome cases.
- `test-project-tests.cs` passed. Expect every tests/ project in the solution exactly once.
- `./bin/dev verify-samples` reported no samples and exited 0.
- Smoke — `GITHUB_EVENT_NAME=release GITHUB_REF_NAME=v0.invalid NUGET_API_KEY_OIDC=fixture NUGET_API_KEY_SECRET= ./bin/dev workflow --mode release` rejected the mismatched tag before lookup as expected, exit 1.
- Smoke — `HTTPS_PROXY=http://127.0.0.1:1 https_proxy=http://127.0.0.1:1 NO_PROXY= no_proxy= ./bin/dev check-version --package TimeWarp.SourceGenerators` returned 1. Expect a connection refusal and no successful version check. No package was pushed.
- `ganda repo audit --fix` passed on retry after a transient GitHub visibility lookup failure. 45 passed, 0 failed, existing build-code-style and written-paths warnings.
