# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** branch `task/047-refresh-outdated-nu-get-packages-in-time-warp` vs `master` (product diff: `Directory.Packages.props`, 6 lines; plus the task kitchen)

## Summary

The change bumps the six dev-only TimeWarp central pins in `Directory.Packages.props`, to the exact versions the task lists: Build.Tasks 2.0.1-beta.2, Nuru and Nuru.DevCli 4.0.0-beta.18, Amuru and Amuru.Tools 3.0.0-beta.11, Terminal 2.0.0-beta.3. No other product file changed. `<Version>` in `source/Directory.Build.props` is still `1.0.0-beta.17`. The `.githooks/*.cs` runfiles use `#:package TimeWarp.Amuru` with no version, so they pick up the central pin. No inline pin or `VersionOverride` is left at an old version. The implementer's Goal restatement matches the task. The recorded `## Results` covers self-install, `./bin/dev build` (0 warnings, 0 errors), and `ganda repo audit` (41 passed, 0 failed, 1 warning that was already there). It also says why no tests were run. For a version-only bump, that record is enough. Risk is low.

## Issues

None.
