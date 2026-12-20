# Work — task 056

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-source-generators (filter: TimeWarp.Nuru*).
- TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Every outdated pin is dev-only. Bump them.
- Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix only ids with no code fix and leftover sites; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.

## Results

Bumps the dev-only TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins in `Directory.Packages.props` from 4.0.0-beta.21 to 4.0.0-beta.26. Nuru 4.0.0-beta.26 depends on TimeWarp.Amuru >= 3.0.0-beta.15 and TimeWarp.Terminal >= 2.0.0-beta.8, so compiling the dev CLI with only the Nuru bump failed with NU1605 (package downgrade, warning as error). TimeWarp.Amuru and TimeWarp.Amuru.Tools rise to 3.0.0-beta.15 and TimeWarp.Terminal to 2.0.0-beta.8 to meet those floors. These pins are used only by `tools/dev-cli` and the dev-cli test console. `<Version>` in `source/Directory.Build.props` is unchanged. The bump adds no new diagnostics (0 warnings, 0 errors), so no `ganda repo fix` runs were needed.

### How to validate

Gates run on this tree:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (the dev CLI is a runfile, so `./bin/dev build` does not compile it): failed with NU1605 on the Nuru-only bump. After the Amuru/Terminal floors were raised it passed with 0 warnings and installed `./bin/dev` built on Nuru beta.26.
- `./bin/dev build`: passed, 0 warnings, 0 errors.
- Test files: the change edits no test file. The covering tests are in `tests/timewarp-source-generators-dev-cli-tests` (it compiles `ci-mode.cs` from TimeWarp.Nuru.DevCli and uses Amuru and Terminal). That project is a console project, not a standalone runfile (no `#if !JARIBU_MULTI` guard). The built console was run directly: 35 passed, 0 failed. CI also runs it.
- `ganda repo audit --fix`: 44 passed, 0 failed, 0 warnings. It changed nothing.

Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install`, then `./bin/dev build`.
Expect: both succeed with no NU1605 and no new warnings. `./bin/dev --capabilities` lists the build and test endpoints.

### Review disposition

Round 1, general, effort 1 — accepted-exceptions. No bugs or suggestions. One nit (M1, wontfix), zero open and zero fixed. See [framework](review/review-framework.md), [merged review](review/round-1/merged.md) and [verdict](review/round-1/verdict.json).

**Disposition notes** — M1 concerns the scope described above. Terminal also serves two development projects outside the solution, `spikes/analyzer-hot-paths` and `spikes/partial-properties-csharp13/partial-property-test`. The recorded gates do not establish that these spikes build. Nuru requires the Amuru and Terminal minimums directly. Amuru.Tools moved in step with Amuru. This clarification preserves the original validation record and resolves the ambiguity without a product change or a fix pass.

## Spec corrections

- Original: "Every outdated pin is dev-only. Bump them." (TimeWarp.Nuru*, filter only)
  Change: TimeWarp.Amuru and TimeWarp.Amuru.Tools also go from 3.0.0-beta.12 to 3.0.0-beta.15, and TimeWarp.Terminal from 2.0.0-beta.7 to 2.0.0-beta.8. Nuru 4.0.0-beta.26 requires these minimums, and without them restore fails with NU1605. They are dev-only pins in the same file, so the task's goal stays the same.
- Original: "(dev-only: tools/dev-cli/Directory.Build.props)"
  Change: the pins live in `Directory.Packages.props` (central package management). `tools/dev-cli/Directory.Build.props` only references the packages and is unchanged.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 0970e4ad-6c34-4e24-9858-fa5b221f236b, max-turns 500, Done — 2026-12-20T15:03:00Z
- Review round 1 — Codex general reviewer, effort 1, uncapped, session 01a293fa-b0f9-75c1-a4db-8ef59c59f018. Read-only dependency inspection by /root/inspect (gpt-6.2-sol).
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-20T15:04:30Z

## Review

- Round 1: Done
