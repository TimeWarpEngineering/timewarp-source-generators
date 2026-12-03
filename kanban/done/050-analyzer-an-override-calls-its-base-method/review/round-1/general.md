# Round 1 — general
**Date:** 2026-12-04
**Scope reviewed:** branch vs master (see review-framework.md). Analyzer, code fix, generator, tests, the default-on flip of five descriptors, repo `.editorconfig`, suppression baseline, test-console edits, docs, release notes, `AnalyzerReleases.Unshipped.md`.

## Summary

The analyzer matches the task and the implementer restatement. It reports only virtual, non-abstract `void`/`Task`/`ValueTask` overrides, skips `System.Object` members, abstract bases, and generated trees, ignores calls inside lambdas and local functions, binds the base call by symbol (`OriginalDefinition`, so generic bases work), and honors both opt-outs. The default-on flip is complete: all five descriptors flip, severities are kept, tests that asserted "off" were rewritten as deliberate spec changes, docs and release notes show the `severity = none` opt-out, and the repo `.editorconfig` drops both `none` lines. The restatement matches the task; no misread.

The risk is in the code fix, which agents will run in bulk (fix-all) when the org repos take this package. For a non-async `Task`/`ValueTask` override it inserts a base call whose Task is discarded, and it drops the `@` from verbatim identifiers. The generator that is the only shipped path for the opt-out attribute has no test.

Recorded gates: `## Results` / `### How to validate` covers build (0 warnings), the analyzer-tests console (95 passed), the test console run, and `ganda repo audit` (42 passed). That record covers the change. No gate was re-run here and no targeted command was needed.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:73
- Description: For a non-async override that returns `Task` or `ValueTask`, the fix inserts `base.M(args);` as a bare statement. The returned Task is discarded: the base work is not awaited, runs concurrently with the rest of the override, and its exceptions are lost. A discarded `ValueTask` also trips CA2012. Example: `public override Task OnInitializedAsync() { return LoadAsync(); }` becomes `base.OnInitializedAsync(); return LoadAsync();`. The test row "non-async Task expression body" (tests/timewarp-source-generators-analyzer-tests/override-calls-base-code-fix-tests.cs:101) asserts this output, and the reference page's Code fix paragraph documents it. The analyzer accepts that bare call as satisfying TWA0055, so the warning goes away while the base Task is dropped.
- Suggestion: Do not emit a fire-and-forget base call. Either register no fix for a non-async `Task`/`ValueTask` override (the diagnostic stays and a person writes the call), or rewrite it to `async` with `await base.M(args);` and await the original expression. Change the test row to assert the chosen behavior, and update the Code fix paragraph in `documentation/developer/reference/analyzers/override-calls-base-analyzer.md`.
- Status: open

### Issue 2 — Severity: bug
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:102
- Description: `Argument` builds each argument from `parameter.Identifier.ValueText`, and `Invocation` (line 87) uses `method.Identifier.ValueText`. `ValueText` drops the verbatim `@`. A parameter named `@event`, `@class`, `@default`, or `@object` becomes `base.M(event)`, which does not compile. The `Text` property keeps the `@`.
- Suggestion: Use `Identifier.Text` for both. Add a code-fix test row with a verbatim parameter name.
- Status: open

### Issue 3 — Severity: suggestion
- File: source/timewarp-source-generators/omits-base-call-attribute-generator.cs:25
- Description: The generator is the only way the opt-out attribute reaches a consumer, and no test runs it. The analyzer tests compile a hand-written `public` stub (override-calls-base-analyzer-tests.cs:22), so a change to the emitted namespace, name, or constructor would not fail a test. The emitted type is `internal` and goes into every compilation that references the package. When project A has `InternalsVisibleTo(B)` and both reference the package, B sees two `TimeWarp.SourceGenerators.OmitsBaseCallAttribute` types, and `[OmitsBaseCall(...)]` in B gives CS0436, which is an error under TreatWarningsAsErrors. Org repos commonly have `InternalsVisibleTo` for test projects.
- Suggestion: Add a test that runs `OmitsBaseCallAttributeGenerator` through `CSharpGeneratorDriver` and then the analyzer on `[OmitsBaseCall("reason")]` without the stub. Mark the emitted type with `Microsoft.CodeAnalysis.EmbeddedAttribute` (via `AddEmbeddedAttributeDefinition()` where the Roslyn version has it, or by emitting the attribute) so it is not visible to other compilations.
- Status: open

### Issue 4 — Severity: nit
- File: source/timewarp-source-generators/override-calls-base-analyzer.cs:54
- Description: The destructor path never reports. A destructor overrides `object.Finalize`, so `IsDeclaredOnObject` always returns early. `AnalyzeDestructor` (line 67) and `MethodKind.Destructor` (line 82) are dead code.
- Suggestion: Remove the destructor registration and the `MethodKind.Destructor` arm, or keep them with a Design-region line that says why. The existing "System.Object member" test row already covers the destructor.
- Status: open

### Issue 5 — Severity: nit
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:127
- Description: The single-line-block rewrite re-emits each statement with `statement.ToString().Trim()`. That drops trivia between statements, so a comment such as `{ /* keep */ Write(); }` is lost. Indent is a hard-coded `+ 2` spaces (line 117), and tab-indented files are not measured.
- Suggestion: Keep each statement's full text with `ToFullString()` and its leading trivia, or use a syntax rewrite plus `Formatter` for the single-line case. Optional, because org repos use two-space indent.
- Status: open

### Issue 6 — Severity: nit
- File: tests/timewarp-source-generators-test-console/program.cs:6
- Description: The test console renamed `kebabTest` to `KebabCaseTest KebabCaseTest` and `pascalTest` to `PascalCaseTest PascalCaseTest` so TWA0023 passes. TWA0023 compares stems with `OrdinalIgnoreCase`, so `kebabCaseTest` and `pascalCaseTest` also pass. PascalCase locals break the repo `.editorconfig` rule `camel_case_for_local_variables` and the tw-csharp method-scope camelCase convention.
- Suggestion: Use `kebabCaseTest` and `pascalCaseTest`.
- Status: open
