# Analyzer: an override calls its base method

## Goal (implementer restatement)

Ship `TWA0055` as a warning that is on by default. It flags an `override` of a virtual, non-abstract method when the return type is `void`, `Task`, or `ValueTask` (not `Task<T>` or `ValueTask<T>`) and the body never consumes a call to that base method. A `void` call counts anywhere in the body, including a branch. A `Task` or `ValueTask` call counts when the override awaits it, returns it, or a non-async expression body is that call. A bare `base.M();` does not count, and neither does `async Task M() => base.M()`, because both drop the task. A call that exists only inside a lambda or a local function does not count. The diagnostic sits on the method name and names the method and the base type. The check does not read the base body. It skips an abstract override, any other return type, a member declared on `System.Object`, a property, indexer, or event override, and generated code. Destructors are not visited, because `Finalize` is declared on `System.Object`.

Two exemptions: a marker attribute with a non-empty reason, and an `.editorconfig` list of fully qualified `Type.Method` names. The attribute is emitted by a generator in this package and marked `[Microsoft.CodeAnalysis.Embedded]`, so a second copy is not visible across `InternalsVisibleTo`. The analyzer matches the simple name. A generator-driver test runs that attribute with no hand-written stub.

The code fix lives in the code-fix assembly. It inserts `base.M(args);` as the first statement, keeps `ref`, `out`, `in`, and the `@` on a verbatim name, uses `await` when the override is `async` and the base call is awaitable, and turns an expression body into a block. When an async override already discards a base call of the method it overrides, the fix awaits that call and does not insert a second one. The call matches when the invocation symbol's `OriginalDefinition` is the overridden method's `OriginalDefinition`, so an omitted optional argument, a `params` list, and named arguments still match, and a same-count overload does not. An async expression body that is only that call stays an expression body and gains `await`. A non-async `Task` or `ValueTask` override gets no fix.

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
  `base.<Method>(...)` that binds to the overridden method. A bare call statement whose
  return is `Task` or `ValueTask` does not count. `await`, `return`, and an expression
  body do.
- The check does not read the base method's body. An empty base is still reported.
- `await base.M()`, `return base.M()`, and a non-async expression-bodied `=> base.M()` count.
  An async expression body whose expression is only `base.M()` does not count. `=> await base.M()` counts.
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
  order, with `ref`, `out` and `in` kept, and with a verbatim `@` kept on the method and
  parameter names. Inserts `await base.M(args);` when the override is `async`. An
  expression-bodied member becomes a block body. When an async override already discards
  a base invocation whose symbol is the overridden method (`OriginalDefinition` matches),
  the fix awaits that call and inserts nothing else. An omitted optional argument, a
  `params` list, and named arguments still match. A same-name overload that is not that
  method is left as written, and the fix inserts the real call. An async expression body
  that is only that call becomes `=> await base.M(...);`. A non-async `Task` or `ValueTask`
  override gets no fix, because a bare call would discard the task.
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
- [x] Review round 1: M1, M2, M3, M4, and M6 fixed. M5 wontfix (single-line block trivia)
- [x] Review round 2: M7 and M8 fixed. A discarded async base call is awaited in place
- [x] Review round 3: M9 fixed. A discarded base call matches by symbol, not by name and argument count
- [x] Review round 4: M9 verified, no new findings. Disposition accepted-exceptions (M5 wontfix)

## Session

- Created: 2a4600b5-ab2f-416e-8566-7df290e0c8c2 (2026-12-04)
- Implemented TWA0055, `OmitsBaseCallAttribute`, the code fix, and the default-on flip. The test console dropped the XML docs TWA0053 would flag and renamed locals to the type stem so TWA0023 passes with the rules on. The root `.editorconfig` no longer sets TW0001 or TW0007 to `none`; the excluded-files and filename keys stay, with a comment that the rules are on.
- `ganda repo audit --fix` dropped the TW0001 and TW0007 counts from `.timewarp/suppression-baseline.json` after those opt-outs were removed, and wrote the local gitignored `.vscode/settings.json` for the window-icon check.
- The commit hook then refused attestation because `TimeWarp.Terminal` 2.0.0-beta.4 was behind 2.0.0-beta.5. The central pin moved to 2.0.0-beta.5. `dotnet run --file tools/dev-cli/dev.cs -- self-install` and the partial-property spike both built.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T18:36:17Z
- Review round 1 (2026-12-04): review oracle (Claude Opus 5.5, session id not reported), effort 3, roster general, turn cap 200. Findings: 2 bugs (M1: code fix discards the base Task in a non-async Task/ValueTask override; M2: verbatim `@` identifiers lose the `@`), 1 suggestion (M3), 3 nits (M4 to M6), all open. Fix pass needed. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`. No disposition yet. The restatement matches the task; no misread.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 12917c7e-a37f-4e95-8ef8-ef3ede56cbdf, max-turns 200, artifacts general.md, merged.md — 2026-12-03T18:39:43Z
- Fix pass (implement-fix-2): a non-async Task or ValueTask override gets no code fix, and a bare call of those returns does not satisfy TWA0055. Verbatim names keep `@`. The marker attribute is `[Microsoft.CodeAnalysis.Embedded]`, with a generator-driver test and an InternalsVisibleTo CS0436 check. The destructor registration is gone. Test-console locals are camelCase. M5 stays wontfix: the single-line rewrite still drops trivia so the edit stays a per-method text change. The shape table moved to its own file after `source-file-line-cap` reported 527 lines.
- Review round 2 (2026-12-04): review oracle (Claude Opus 5.5, session id not reported), effort 3, roster general, turn cap 200. Delta 57f61a3 reviewed and M1 to M6 verified. New findings: M7 (bug: a duplicate base call when the fix runs on an async override that already has a bare call) and M8 (nit: an async arrow body discards the task but counts). Both open. The spec edit in 57f61a3 is stated and driven by M1. The restatement matches the task; no misread.
- Fix pass (implement-fix-3): an async override that already discards `base.M(...)` is rewritten to await that call, and a second call is not inserted. `async Task M() => base.M()` does not satisfy TWA0055. The fix prefixes `await` and leaves the expression body. Requirements and the restatement state both rules.
- Review round 3 (2026-12-04): review oracle (Claude Opus 5.5, session id not reported), effort 2, roster general, turn cap 120. Delta 008dd6d reviewed. M7 and M8 verified for the tested shapes. New finding M9 (bug, open): the code fix matches a discarded call by name and argument count, so a bare `base.SaveAsync();` that omits an optional `CancellationToken` still gets a second inserted call. Fix pass needed. Paths: `review/round-3/general.md`, `review/round-3/merged.md`. No disposition yet. The restatement matches the task; no misread.
- Fix pass (implement-fix-4): a discarded async base call matches when the invocation symbol's OriginalDefinition is the overridden method. An omitted optional argument is awaited in place. A same-count overload stays untouched and the real call is inserted.
- Review round 4 (2026-12-04): review oracle (Claude Opus 5.5, session id not reported), effort 2, roster general, turn cap 120. Delta cf82ca7 reviewed. M9 verified fixed; no new findings. Disposition written: accepted-exceptions (M5 wontfix). Paths: `review/round-4/general.md`, `review/round-4/merged.md`, `review/disposition.md`. The restatement matches the task; no misread.

## Results

TWA0055 warns when an override of a virtual void, Task, or ValueTask method never consumes a call to its base method. A bare Task or ValueTask call does not count, and neither does an async expression body that is only that call. The code fix inserts the call for void and async overrides. When an async override already discards a base call of the overridden method, the fix awaits that call and does not insert a second one. The match is the invocation symbol's OriginalDefinition, so an omitted optional argument is awaited in place and a same-count overload is left untouched while the real call is inserted. It keeps a verbatim `@` and offers no fix for a non-async Task or ValueTask override so the base task is not discarded. `OmitsBaseCallAttribute` is emitted embedded, so InternalsVisibleTo does not see two copies, and `dotnet_diagnostic.TWA0055.exempt_methods` is the list opt-out. TW0001, TW0007, TWA0023, TWA0053, and TWA0054 ship enabled by default at their existing severities; no other descriptor was off. A repo opts out with `dotnet_diagnostic.<id>.severity = none`. The package version is 1.0.0-beta.19.

Review disposition: accepted-exceptions after 4 rounds (roster general, review oracle). Final counts: bug 5 fixed, suggestion 1 fixed, nit 4 fixed and 1 wontfix (M5, single-line block trivia), 0 open. See `review/disposition.md` and the `## Review` section.

### How to validate

Smoke: build the solution, then run the analyzer-tests project.

Expect: the build has 0 warnings. The analyzer tests report 97 passed. The count is unchanged because the new rows sit inside the existing "shapes match exact output" case: an omitted optional argument becomes `await base.SaveAsync();` with nothing inserted, and a same-count overload stays untouched while `await base.SaveAsync(id);` is inserted. Each fixed sample then reports no TWA0055. A non-async Task or ValueTask still offers no fix. `ganda repo audit` passes.

The analyzer tests are a project console, not a Jaribu runfile (no `#if !JARIBU_MULTI`). `./bin/dev test` takes no file argument, so it was not used. CI runs the project. One `dotnet run --project` covers the edited files.

- `./bin/dev build` — pass, 0 warnings, 0 errors. That build compiles `tests/timewarp-source-generators-test-console`, which references the analyzers.
- `dotnet run --project tests/timewarp-source-generators-analyzer-tests -c Release --no-build` — Passed 97, Failed 0.
- `tests/timewarp-source-generators-analyzer-tests/override-calls-base-analyzer-tests.cs` — PASS (same project run; not edited this pass)
- `tests/timewarp-source-generators-analyzer-tests/override-calls-base-analyzer-shapes.cs` — PASS (same project run; not edited this pass)
- `tests/timewarp-source-generators-analyzer-tests/override-calls-base-code-fix-tests.cs` — PASS (same project run; omitted optional argument awaited in place; same-count overload untouched; the fixed source reports no TWA0055)
- `tests/timewarp-source-generators-analyzer-tests/omits-base-call-attribute-generator-tests.cs` — PASS (same project run; not edited this pass)
- `tests/timewarp-source-generators-analyzer-tests/analyzer-test-driver.cs` — PASS (same project run; not edited this pass; the code-fix workspace uses its metadata references)
- `ganda repo audit` — pass, 42 passed, 0 failed, 0 warnings.

## Review

- Round 1: M1, M2, M3, M4, and M6 fixed. M5 wontfix (single-line block trivia; see `review/round-1/merged.md`). Round 2 follows this fix pass.
- Round 2 (2026-12-04, effort 3, roster general): M1 to M6 re-verified (5 fixed, 1 wontfix). M7 fixed: an async override that already discards `base.M(...)` is awaited in place, and a second call is not inserted. M8 fixed: `async Task M() => base.M()` does not count, and the fix prefixes `await`. Paths: `review/round-2/general.md`, `review/round-2/merged.md`.
- Round 3 (2026-12-04, effort 2, roster general): M7 and M8 verified. M9 fixed in the following fix pass: a discarded base call matches by symbol, not by name and argument count. Counts at review time: bug 1 open / 4 fixed, suggestion 1 fixed, nit 4 fixed / 1 wontfix. Paths: `review/round-3/general.md`, `review/round-3/merged.md`.
- Round 4 (2026-12-04, effort 2, roster general, turn cap 120): delta cf82ca7 reviewed. M9 verified fixed: the fix binds the discarded call by symbol (`OriginalDefinition`), the same check as the analyzer, with rows for an omitted optional argument and a same-count overload. No new findings.
- **Disposition: accepted-exceptions.** Rounds 4, roster general (review oracle, Claude Opus 5.5). Final counts: bug 0 open / 5 fixed; suggestion 0 open / 1 fixed; nit 0 open / 4 fixed / 1 wontfix. Wontfix M5 (nit): the single-line-block rewrite drops trivia so fix-all stays a per-method text change; rationale in `review/round-1/merged.md` and the code-fix Design region. Paths: `review/review-framework.md`, `review/round-4/merged.md`, `review/disposition.md`.
- Round 4: Done
## Notes

- Attribute: `OmitsBaseCallAttribute(string reason)`, emitted by `OmitsBaseCallAttributeGenerator` into namespace `TimeWarp.SourceGenerators` as `internal` and marked `[Microsoft.CodeAnalysis.Embedded]`. The analyzer matches that simple name. `.editorconfig` key `dotnet_diagnostic.TWA0055.exempt_methods` is a `;` or `,` list of `Namespace.Type.Method`. Nested types use dots. Generic types use the name without arity (`Sample.Box.Reset` for `Box<T>.Reset`). A `global::` prefix is ignored. Overloads of one name are exempt together. An async void override's fix inserts `base.M(args);` without `await`, because the base returns void. A non-async `Task` or `ValueTask` override gets no code fix. A bare call of those returns does not satisfy the rule, and neither does an async expression body that is only that call. When an async override already discards a base call of the overridden method (the invocation symbol's `OriginalDefinition` equals that method's `OriginalDefinition`), the fix awaits that call and inserts nothing else. An omitted optional argument, a `params` list, and named arguments still match. A same-count overload does not.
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
