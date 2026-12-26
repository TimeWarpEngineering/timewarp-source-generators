## Goal (implementer restatement)

- Update to DevCli beta.31, and delete the local build command and trace code.
- RR-delivery-03 — Include the shared source from the package's `build` folder, and delete `build-command.cs`. The local `--quiet` option goes away. Use `dev clean` followed by `dev build`.
- RR-delivery-05 — Update the package, then delete `incoming-trace-context.cs` and the call to it in `dev.cs`.
- Run `dev` once with `TRACEPARENT` set and check the parent of its span.
- RR-delivery-08 — Say "every route" without listing them, drop the `dotnet test` sentence, and keep the variable table only in `telemetry.md`.
- Check that each place still looks as described before changing it. Change only what this card names. Stop before a release.
- Leave the eleven other copies for each repository's next Nuru update.

## Session

Confirmed the Debug clean and Release build mismatch, the private span field access, and the duplicated telemetry guidance. Both workflow calls use the constructor supplied by beta.31.

The first bootstrap could not resolve the shared source in Directory.Build.props. Directory.Build.targets reads the package's content path after NuGet imports it. Restore then reported NU1605 because Nuru beta.31 requires Amuru beta.18. Raised the direct Amuru pin to that minimum.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:11:39Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 38b43c83-941a-466b-9190-3e290da2411e, max-turns 120, artifacts verdict.json — 2026-12-26T17:13:26Z

## Results

The dev CLI now uses Nuru and DevCli 4.0.0-beta.31 for Release builds and caller trace propagation. Use `dev clean` followed by `dev build` for a clean build. The shared command drops `--clean` and `--quiet` and offers `--verbose`. The workflow uses the same handler. Telemetry configuration lives in `tools/dev-cli/telemetry.md`.

### How to validate

- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded. `./bin/dev build --help` showed only `--verbose, -v`. `./bin/dev --capabilities` listed the separate clean route.
- Smoke — `./bin/dev build` passed in Release with zero warnings and errors. Set `TRACEPARENT=00-00112233445566778899aabbccddeeff-1234567890abcdef-01` and point OTLP at a local HTTP/protobuf collector for this command.
- Expect — The decoded `TimeWarp.Nuru.Behavior` build span had trace ID `00112233445566778899aabbccddeeff` and direct parent span ID `1234567890abcdef`, matching the supplied context.
- Tests — No test files changed. Searching tests for `BuildCommand` and `IncomingTraceContext` found no covering files. The build and span checks above exercised both replacements.
- `ganda repo audit --fix` passed with 45 checks passed, zero failures and two warnings (`build-code-style` and `written-paths`). The Release build also passed after the audit updated package pins.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed commit `56362fea6b757d0bd8660f010eea6fd00c8a1168`.
- Findings: 0 bugs, 0 suggestions, 0 nits. Disposition: `clean`.
- The implementer restatement matches the task. No misread.
- Review files: `review/review-framework.md` and `review/round-1/`.

## Review

- Round 1: Done
