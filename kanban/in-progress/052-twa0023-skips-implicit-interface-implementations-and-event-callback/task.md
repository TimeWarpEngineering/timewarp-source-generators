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

## Checklist

- [ ] TWA0023 skips implicit interface implementations (members and their parameters)
- [ ] TWA0023 skips `EventCallback` and `EventCallback<T>` by metadata name
- [ ] Tests for each new skip
- [ ] Tests that the neighbour cases still report (non-interface method parameter, typed id property, interface's own declaration)
- [ ] Purpose and Design regions updated
- [ ] `AnalyzerReleases.Unshipped.md`, readme, docs and release notes updated
- [ ] Version bumped
- [ ] Build, tests and audit pass

## Session

- Created: b4084b5f-e70f-48de-a646-6fb19da165f7 (2026-12-04)

## Notes

timewarp-architecture task 566 waits on the release that contains this task. Its measurements are
in that task's Notes. Direct predecessor: task 051.
