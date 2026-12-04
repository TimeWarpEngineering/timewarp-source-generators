# TWA0023 skips implicit interface implementations and EventCallback

## Description

### Summary

Two more cases where TWA0023 (type-stem naming,
`source/timewarp-source-generators/type-stem-identifier-analyzer.cs`) demands a name the code
cannot choose. This task makes the analyzer skip them.

- **Implicit interface implementations.** A member that implements an interface member without an
  explicit `IFoo.Bar` prefix takes its name from the interface. The parameters of such a method
  take their names from the interface too. The analyzer already skips overrides and explicit
  interface implementations (and their parameters). Implicit implementations are the same case.
- **Blazor `EventCallback` and `EventCallback<T>`.** `@bind-Value` requires a parameter named
  `ValueChanged`. The analyzer already skips `Action` and `Func`. `EventCallback` is the same case.

### Why

timewarp-architecture task 566 took 1.0.0-beta.20 and renamed 12,018 symbols. 119 sites remain
that cannot be renamed (measured 2026-12-04):

1. 116 are members that implicitly implement an interface member, and the parameters of such
   methods. Examples: `IRequestHandler.Handle`, `IChatClient` members,
   `IEntityTypeConfiguration<T>.Configure`, `IIncrementalGenerator.Initialize`,
   `IDataProtectionKeyContext.DataProtectionKeys`. The interface fixes the member name, and CA1725
   fails a parameter renamed away from the interface's name.
2. 3 are Blazor `EventCallback` / `EventCallback<T>` parameters. `@bind-Value` requires a
   parameter named `ValueChanged`.

## What

- (a) Skip a property, and a method's parameters, when the member implicitly implements an
  interface member. Use `ContainingType.AllInterfaces` with `FindImplementationForInterfaceMember`,
  or an equivalent. An interface declared in source is still checked at its own declaration, so
  names we own are fixed there and the implementations follow.
- (b) Skip `Microsoft.AspNetCore.Components.EventCallback` and `EventCallback<T>` by metadata name,
  beside the existing delegate skips.
- (c) Tests for each new skip, plus neighbours that must still report:
  - a non-interface method's parameter on the same class;
  - a property of a typed id type that implements no interface member;
  - the interface's own declaration with a bad name.
- (d) Update the Purpose and Design regions in the analyzer file, `AnalyzerReleases.Unshipped.md`,
  the readme and docs entries for the rule, and the release notes. Bump the version so a release
  can be cut (beta.20 is the current version, so the next prerelease).

## Out of scope

- No other rule changes.

## Release rule

Cutting the release waits for Steven's explicit ask.

## Acceptance

- A property that implicitly implements an interface member, and the parameters of a method that
  does, produce no TWA0023.
- `EventCallback` and `EventCallback<T>` identifiers produce no TWA0023.
- The three neighbour cases in (c) still report TWA0023.
- Build, the analyzer tests, and `ganda repo audit` pass.

## Goal (implementer restatement)

TWA0023 must stop asking for names the code cannot choose. Two cases:

1. A public property, or a public method's parameters, where the member implicitly implements an
   interface member of its containing type (found via `AllInterfaces` +
   `FindImplementationForInterfaceMember`). The interface owns those names. The interface's own
   declaration stays checked, so a bad name in an interface we own still reports there.
2. `Microsoft.AspNetCore.Components.EventCallback` and `EventCallback<T>` join the untyped-box skip
   set by metadata name, beside `Action` / `Func`.

Acceptance: both skips are clean in tests; a non-interface method's parameter on the same class, a
typed-id property that implements nothing, and the interface declaration with a bad name still
report. Purpose/Design regions, `AnalyzerReleases.Unshipped.md`, readme, rule doc and release notes
are updated; version goes to 1.0.0-beta.21. Build, analyzer tests and `ganda repo audit` pass.

## Checklist

- [x] TWA0023 skips implicit interface implementations (members and their parameters)
- [x] TWA0023 skips `EventCallback` and `EventCallback<T>` by metadata name
- [x] Tests for each new skip
- [x] Tests that the neighbour cases still report (non-interface method parameter, typed id property, interface's own declaration)
- [x] Purpose and Design regions updated
- [x] `AnalyzerReleases.Unshipped.md`, readme, docs and release notes updated
- [x] Version bumped
- [x] Build, tests and audit pass

## Session

- Created: b4084b5f-e70f-48de-a646-6fb19da165f7 (2026-12-04)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session d2f71702-709f-4c7b-82a6-26e238bd4dd9, max-turns 500, Done — 2026-12-04T13:18:58Z
- Review oracle: grok (model grok-4.7), effort 2, roster general, turn cap 120 (cursor uncapped), round 1, disposition clean — 2026-12-04
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7), session 56483e0d-9981-436e-83b8-d64562e68fa0, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-04
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 56483e0d-9981-436e-83b8-d64562e68fa0, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-04T13:28:54Z

## Review

- Round 1: Done

## Notes

timewarp-architecture task 566 waits on the release that contains this task. Its measurements are
in that task's Notes. Direct predecessor: task 051.

## Results

TWA0023 no longer asks for names the code cannot choose. A public property, and the parameters of a public method, are skipped when that member implicitly implements an interface member of its containing type (`AllInterfaces` + `FindImplementationForInterfaceMember`, same-name members only). The interface's own declaration is still checked, so names we own are fixed there. Blazor `Microsoft.AspNetCore.Components.EventCallback` and `EventCallback<T>` join the untyped-box skip set by metadata name, beside `Action` and `Func`. New tests live in `type-stem-identifier-interface-analyzer-tests.cs` (kept out of the exemptions file, which would pass the 500-line TWA0038 default). Purpose/Design regions, `AnalyzerReleases.Unshipped.md`, readme, the rule doc and release notes are updated; version is 1.0.0-beta.21. Known limit (recorded in Design): a base-class member that implements an interface only a derived class declares is still checked at the base.

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --project tests/timewarp-source-generators-analyzer-tests -c Release`.
Expect: build with 0 warnings and 0 errors; `PASS implicit interface implementations are skipped`, `PASS EventCallback and EventCallback<T> are skipped`, `PASS neighbours of implicit implementations still warn` (interface property and parameter, non-interface method parameter, typed id property and internal property all report), and `Passed: 107  Failed: 0`.

Gates:

- `./bin/dev build`: passed, 0 warnings, 0 errors.
- `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-interface-analyzer-tests.cs` (new) and `program.cs` (edited): not standalone runfiles (no `#if !JARIBU_MULTI` guard; part of the analyzer-tests console project). Ran the project alone with `dotnet run --project tests/timewarp-source-generators-analyzer-tests --no-build -c Release`: Passed 107, Failed 0. CI runs the full suite.
- Negative check: with both new skips removed, the three new cases fail; with only the interface skip removed, the two interface cases fail (5 and 7 diagnostics); restored.
- `ganda repo audit` (first run): failed `analyzer-suppressions`, a `#pragma warning disable TWA0023` inside a test snippet that stood in for package interfaces. Fix: the stand-in interfaces now use stem names and the implementations rename the parameters, so no suppression is needed; the property skip is covered by the neighbours test (interface `Inner` reports, `ClientHost.Inner` does not). Reran build and the analyzer tests: passed, 107/107.

- `ganda repo audit` (after the fix): pass, 41 passed, 0 failed, 1 warning (`vscode-window-icon`: `.vscode/settings.json` missing; a warning that was already there, not a failure).

### Review disposition

- Rounds: 1. Effort 2, roster: general (grok-4.7 review oracle).
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. The goal restatement matches the task, and no misread was found.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
