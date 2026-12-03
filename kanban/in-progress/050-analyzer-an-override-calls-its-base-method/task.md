# Analyzer: an override calls its base method

## Goal (implementer restatement)

Ship `TWA0055` as a warning that is on by default. It flags an `override` of a virtual, non-abstract method when the return type is `void`, `Task`, or `ValueTask` (not `Task<T>` or `ValueTask<T>`) and the body never calls that base method. `await base.M()`, `return base.M()`, an expression-bodied `=> base.M()`, and a call inside a branch all count. A call only inside a lambda or a local function does not. The diagnostic is on the method name and names the method and the base type. The check does not read the base body. It does not flag an abstract override, any other return type, a member declared on `System.Object`, a property, indexer, or event override, or generated code.

Two exemptions: a marker attribute with a non-empty reason, and an `.editorconfig` list of fully qualified `Type.Method` names. The attribute is emitted by a generator in this package (simple-name match, same idea as the other marker here). The code fix lives in the code-fix assembly. It inserts `base.M(args);` as the first statement, keeps `ref`, `out`, and `in`, uses `await` when the override is `async` and the base call is awaitable, and turns an expression body into a block.

`TW0001`, `TW0007`, `TWA0023`, `TWA0053`, and `TWA0054` turn on by default and keep their severities. Any other descriptor that is off turns on too. This repo removes the `TW0001` and `TW0007` `severity = none` lines, or keeps a line only with a comment that says why. Docs, release notes, and `AnalyzerReleases.Unshipped.md` say rules are on by default and show `dotnet_diagnostic.<id>.severity = none` as the opt-out. Tests cover the shapes above, and the code-fix tests compare exact output. This repo still builds with the rules on.

## Description

An override that does not call its base method is a latent defect. The base may be empty
today and gain behavior later, and the override then silently drops it. Agents skip the
call because the base "is empty". For a base in a referenced package the body is not
visible at all.

Add a diagnostic, `TWA0055`, that reports an `override` method whose body has no call to
the method it overrides. Ship it **on by default** at warning severity.

Add a code fix that inserts the base call as the first statement.

## Requirements

### What it reports

- A method declared `override` whose overridden method is virtual and not abstract, and
  whose return type is `void`, `Task`, `ValueTask`, or their generic forms' non-generic
  counterparts only (`Task`, `ValueTask`). The body contains no invocation of
  `base.<Method>(...)` that binds to the overridden method.
- The check does not read the base method's body. An empty base is still reported.
- `await base.M()`, `return base.M()`, and an expression-bodied `=> base.M()` all count.
- The call may be anywhere in the body, including inside a branch, a lambda excluded.
  A call inside a lambda or local function does not count.
- The diagnostic location is the method identifier. The message names the method and the
  base type.

### What it does not report

- An override of an abstract method.
- An override whose return type is anything else (`string`, `bool`, `Task<T>`, and so on).
  A value-returning override is usually a replacement.
- Members declared on `System.Object`.
- Property, indexer and event overrides.
- Generated code.
- A method the escape hatches below exempt.

### Escape hatches

- A marker attribute with a required, non-empty reason on the overriding method. An empty
  or whitespace reason still reports. Decide how the attribute reaches a consumer (emitted
  by a generator in this package, as other marker types here are, is the expected way) and
  record the choice in `## Notes`.
- An `.editorconfig` option listing overridden methods to exempt, by fully qualified
  `Type.Method`. Document the key.

### Code fix

- Inserts `base.M(args);` as the first statement, passing the override's parameters in
  order, with `ref`, `out` and `in` kept. Inserts `await base.M(args);` when the override is
  `async`. An expression-bodied member becomes a block body.
- Lives in `source/timewarp-source-generators-code-fixes`.

### On by default

- `isEnabledByDefault: true`, like every other rule after this task.
- This repo's own code passes with the rule on.

### Every existing analyzer on by default

Five diagnostics ship `isEnabledByDefault: false`: `TW0001` (file name), `TW0007` (global
usings), `TWA0023` (type-stem identifier), `TWA0053` and `TWA0054` (comment regions). On
2026-12-04, of the 27 org repos that reference this package, the root `.editorconfig`
turned one of them on in two repos. An opt-in rule is a rule nobody runs.

- Set `isEnabledByDefault: true` on all five. Keep each one's severity.
- Check every other descriptor in the package. Any other one that is off by default goes
  on too. Name each in `## Results`.
- A repo opts out in `.editorconfig` with `dotnet_diagnostic.<id>.severity = none`. That is
  the only opt-out. Each analyzer reference page shows that line.
- This repo's own `.editorconfig` sets `TW0001` and `TW0007` to `none`. Remove those lines
  and fix what they report, or keep a line with a comment that says why.
- Replace the "Opt-in by default" principle in `documentation/developer/overview.md` and
  `documentation/developer/conceptual/overview.md` with: rules are on by default, and a
  repo opts out in `.editorconfig`. Update the reference pages, `documentation/overview.md`,
  `readme.md`, `AnalyzerReleases.Unshipped.md`, and the source comments that say "off by
  default" or "disabled by default" (the type-stem analyzer's Design region says noise is
  why it ships off).
- Update the tests that assert a descriptor is off by default.
- `documentation/releases.md` says a package bump now turns these rules on, lists the ids,
  and shows the opt-out line.
- Do not build the other org repos to count reports and do not edit them. Each repo fixes
  or opts out when it bumps the package.

### Docs and tests

- A reference page under `documentation/developer/reference/analyzers/`, a row in
  `documentation/overview.md`, a `documentation/releases.md` entry, and a row in
  `AnalyzerReleases.Unshipped.md`.
- Tests are table-driven over the shapes: block body, expression body, `async`, base call in
  a branch, base call only in a lambda, abstract base, `System.Object` member,
  value-returning override, attribute with a reason, attribute with an empty reason,
  `.editorconfig` exemption, base in a referenced assembly, generic base type. The code-fix
  tests compare exact output for each shape it rewrites.

## Checklist

- [x] `TWA0055` analyzer, on by default
- [x] Marker attribute with a required reason
- [x] `.editorconfig` exemption list
- [x] Code fix
- [x] Table-driven analyzer and code-fix tests
- [x] The five off-by-default diagnostics are on by default; any other found is too
- [x] This repo's `.editorconfig` opt-outs removed or explained
- [x] "Opt-in by default" principle replaced in the docs
- [x] Docs, release notes, `AnalyzerReleases.Unshipped.md`

## Session

- Created: 2a4600b5-ab2f-416e-8566-7df290e0c8c2 (2026-12-04)
- Implemented TWA0055, `OmitsBaseCallAttribute`, the code fix, and the default-on flip. The test console dropped the XML docs TWA0053 would flag and renamed locals to the type stem so TWA0023 passes with the rules on. The root `.editorconfig` no longer sets TW0001 or TW0007 to `none`; the excluded-files and filename keys stay, with a comment that the rules are on.
- `ganda repo audit --fix` dropped the TW0001 and TW0007 counts from `.timewarp/suppression-baseline.json` after those opt-outs were removed, and wrote the local gitignored `.vscode/settings.json` for the window-icon check.
- The commit hook then refused attestation because `TimeWarp.Terminal` 2.0.0-beta.4 was behind 2.0.0-beta.5. The central pin moved to 2.0.0-beta.5. `dotnet run --file tools/dev-cli/dev.cs -- self-install` and the partial-property spike both built.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T18:36:17Z

## Results

TWA0055 warns when an override of a virtual void, Task, or ValueTask method never calls its base method, and a code fix inserts that call. `OmitsBaseCallAttribute`, emitted by this package, and `dotnet_diagnostic.TWA0055.exempt_methods` are the opt-outs. TW0001, TW0007, TWA0023, TWA0053, and TWA0054 now ship enabled by default at their existing severities; no other descriptor was off. A repo opts out with `dotnet_diagnostic.<id>.severity = none`. The package version is 1.0.0-beta.19.

### How to validate

Smoke: build the solution, run the analyzer-tests console, and run the test console that references these analyzers.

Expect: the build has 0 warnings. The analyzer tests report 95 passed, including the TWA0055 table and the exact code-fix output. The test console prints the four fixture lines, and that build reports no TW0001, TW0007, TWA0023, TWA0053, TWA0054, or TWA0055 diagnostics. `ganda repo audit` reports 42 passed.

The analyzer tests are a console project, not Jaribu runfiles (no `#if !JARIBU_MULTI`). CI runs that project. One `dotnet run --project tests/timewarp-source-generators-analyzer-tests -c Release` covers the files below. Result: Passed 95, Failed 0.

- `tests/timewarp-source-generators-analyzer-tests/override-calls-base-analyzer-tests.cs` — PASS (descriptor is warning and on by default; shapes match the table)
- `tests/timewarp-source-generators-analyzer-tests/override-calls-base-code-fix-tests.cs` — PASS (shapes match exact output)
- `tests/timewarp-source-generators-analyzer-tests/global-usings-rule-analyzer-tests.cs` — PASS (enabled by default warns)
- `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-naming-analyzer-tests.cs` — PASS (descriptor is warning and on by default)
- `tests/timewarp-source-generators-analyzer-tests/comment-region-analyzer-tests.cs` — PASS (descriptors are warnings and on; enabled by default warns)
- `./bin/dev build` — pass, 0 warnings, 0 errors. That build compiles `tests/timewarp-source-generators-test-console`, which references the analyzers.
- `dotnet run --project tests/timewarp-source-generators-test-console --no-build -c Release` — exit 0; printed the kebab, close-modal, fetch-weather, and PascalCase lines.
- `ganda repo audit` — pass, 42 passed, 0 failed, 0 warnings, after the Terminal pin move. The run before `--fix` failed because the suppression baseline still counted the removed TW0001 and TW0007 opt-outs. The first commit's attest then failed on `package-pin-currency` until `Directory.Packages.props` pinned `TimeWarp.Terminal` 2.0.0-beta.5.

## Notes

- Attribute: `OmitsBaseCallAttribute(string reason)`, emitted by `OmitsBaseCallAttributeGenerator` into namespace `TimeWarp.SourceGenerators` as `internal`. The analyzer matches that simple name. `.editorconfig` key `dotnet_diagnostic.TWA0055.exempt_methods` is a `;` or `,` list of `Namespace.Type.Method`. Nested types use dots. Generic types use the name without arity (`Sample.Box.Reset` for `Box<T>.Reset`). A `global::` prefix is ignored. Overloads of one name are exempt together. An async void override's fix inserts `base.M(args);` without `await`, because the base returns void.
- Steven 2026-12-04, from a post by Peter Morris about an agent that skipped `base` on an
  override "because it's empty": "could we write an analyzer to catch these?" and "if we
  don't have it on by default, we'll never opt in and we'll forget about it."
- Steven 2026-12-04, on the existing off-by-default rules: "just turn them on by default and
  repo can opt out in editorconfig add that to 050".
- .NET's CA2215 covers `Dispose` only.
- Known limit, accepted for the first version: the rule checks that a base call exists, not
  that every path reaches it.
- Task 048's code fix shipped three defects in untested input shapes. The table-driven
  tests above are there to prevent a repeat.
