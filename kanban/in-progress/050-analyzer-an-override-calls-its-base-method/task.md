# Analyzer: an override calls its base method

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

- [ ] `TWA0055` analyzer, on by default
- [ ] Marker attribute with a required reason
- [ ] `.editorconfig` exemption list
- [ ] Code fix
- [ ] Table-driven analyzer and code-fix tests
- [ ] The five off-by-default diagnostics are on by default; any other found is too
- [ ] This repo's `.editorconfig` opt-outs removed or explained
- [ ] "Opt-in by default" principle replaced in the docs
- [ ] Docs, release notes, `AnalyzerReleases.Unshipped.md`

## Session

- Created: 2a4600b5-ab2f-416e-8566-7df290e0c8c2 (2026-12-04)

## Notes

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
