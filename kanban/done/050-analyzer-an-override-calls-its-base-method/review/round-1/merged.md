# Round 1 — merged findings
**Date:** 2026-12-04
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 2 | 1 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:73
- Description: For a non-async `Task`/`ValueTask` override, the code fix inserts a bare `base.M(args);`. The base Task is discarded: not awaited, run concurrently, and its exceptions lost. A discarded `ValueTask` trips CA2012. The test row "non-async Task expression body" (override-calls-base-code-fix-tests.cs:101) and the reference page's Code fix paragraph both lock in this output. The analyzer counts the bare call, so TWA0055 goes quiet.
- Suggestion: Register no fix for a non-async awaitable override, or rewrite it to `async` with `await base.M(args);` and await the original expression. Update the test row and the doc paragraph.
- Source: general
- Disposition notes: No fix is registered for a non-async Task or ValueTask override. A bare call statement, including a parenthesized one, does not satisfy TWA0055. await, return, and an expression body still count. The code-fix row now expects zero actions, and the reference page matches.

### M2 — Severity: bug — Status: fixed
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:102
- Description: `Identifier.ValueText` drops the verbatim `@` for parameter names (line 102) and the method name (line 87). `@event` becomes `base.M(event)`, which does not compile.
- Suggestion: Use `Identifier.Text`. Add a code-fix test row with a verbatim parameter.
- Source: general
- Disposition notes: Invocation and Argument use Identifier.Text. The "verbatim identifier" row expects `base.@event(@class);`.

### M3 — Severity: suggestion — Status: fixed
- File: source/timewarp-source-generators/omits-base-call-attribute-generator.cs:25
- Description: No test runs the generator. The analyzer tests use a public stub instead. The emitted `internal` type is put into every referencing compilation, so across `InternalsVisibleTo` both copies are visible and using the attribute gives CS0436.
- Suggestion: Add a generator-driver test that runs the analyzer without the stub. Mark the emitted type `[Microsoft.CodeAnalysis.Embedded]`.
- Source: general
- Disposition notes: The generator calls AddEmbeddedAttributeDefinition and marks the marker `[Microsoft.CodeAnalysis.Embedded]`. omits-base-call-attribute-generator-tests.cs runs the generator, then the analyzer, with no stub, and checks CS0436 with and without Embedded.

### M4 — Severity: nit — Status: fixed
- File: source/timewarp-source-generators/override-calls-base-analyzer.cs:54
- Description: The destructor registration is dead code. Finalize is declared on `System.Object`, so `IsDeclaredOnObject` always excludes it.
- Suggestion: Remove `AnalyzeDestructor` and the `MethodKind.Destructor` arm, or say why they stay in the Design region.
- Source: general
- Disposition notes: AnalyzeDestructor and the Destructor syntax registration are gone. The method-kind check is Ordinary only. The Design region says why destructors are not registered. The System.Object row still covers a destructor in source.

### M5 — Severity: nit — Status: wontfix
- File: source/timewarp-source-generators-code-fixes/override-calls-base-code-fix-provider.cs:127
- Description: The single-line-block rewrite drops trivia between statements, such as comments. The indent is a hard-coded two spaces.
- Suggestion: Keep the trivia, or use a syntax rewrite plus `Formatter`. Optional.
- Source: general
- Disposition notes: Wontfix. The edit stays a text change so fix-all can merge one method at a time, and the two-space indent matches the exact-output tests and this repo. A comment inside a one-line `{ }` block is outside the shapes the fix rewrites. The Design region records that limit.

### M6 — Severity: nit — Status: fixed
- File: tests/timewarp-source-generators-test-console/program.cs:6
- Description: The PascalCase locals `KebabCaseTest` and `PascalCaseTest` break the repo camelCase-local rule. `kebabCaseTest` already passes TWA0023, which ignores case.
- Suggestion: Rename them to camelCase.
- Source: general
- Disposition notes: The locals are kebabCaseTest and pascalCaseTest.

## Duplicates / conflicts

- None. One reviewer. The analyzer accepting an un-awaited base call is folded into M1, because that acceptance is what lets M1's output silence the rule.

## Evidence

- No screenshots under `evidence/` were listed for this review. This is an analyzer change with no product page.

## Fix-pass guidance

- M1 and M2 are bugs and must be fixed. M3 through M6 may be fixed or marked `wontfix` with a rationale on this file.
- Recorded gates in `## Results` cover the change. After the fix pass, update the analyzer-test count and the code-fix rows in `### How to validate`.
