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

- `isEnabledByDefault: true`. This is a deliberate exception to the repo's opt-in
  principle: it is a bug-catching rule, and an opt-in rule is one nobody turns on.
- Before fixing the default, build each org repo that references this package against the
  new analyzer and count the reports per repo. Record the counts in `## Results`. When the
  counts show the scope above is too noisy, say so there and stop before merge.
- This repo's own code passes with the rule on.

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
- [ ] Report counts per org repo in `## Results`
- [ ] Docs, release notes, `AnalyzerReleases.Unshipped.md`

## Session

- Created: 2a4600b5-ab2f-416e-8566-7df290e0c8c2 (2026-12-04)

## Notes

- Steven 2026-12-04, from a post by Peter Morris about an agent that skipped `base` on an
  override "because it's empty": "could we write an analyzer to catch these?" and "if we
  don't have it on by default, we'll never opt in and we'll forget about it."
- .NET's CA2215 covers `Dispose` only.
- Known limit, accepted for the first version: the rule checks that a base call exists, not
  that every path reaches it.
- Task 048's code fix shipped three defects in untested input shapes. The table-driven
  tests above are there to prevent a repeat.
