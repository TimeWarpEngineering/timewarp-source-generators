# Round 3 — merged findings
**Date:** 2026-12-15
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-source-generators/type-stem-identifier-analyzer.cs:144
- Description: Violation. A partial constructor reported on the implementing parameter and skipped the defining one, including when the implementation was generated. Re-review of the merge delta (`ffe3008`): `type-stem-identifier-analyzer.cs` is unchanged since round 2. `AnalyzePartialConstructors` still reports `definition.Parameters` at the defining `ParameterSyntax` (lines 144–162), and `ShouldSkipParameter` still skips a constructor whose `PartialImplementationPart` is set (line 267). `PartialConstructorPair_Should_ReportDefinitionOnce` still expects `HttpClient defined`. `GeneratedImplementation_Should_ReportDefinition` still expects the defining span in `Definition.cs`.
- Suggestion: Kept. The symbol action is the owner because the driver runs no syntax node action inside the defining constructor.
- Source: general
- Disposition notes: Fixed in fix pass 2. Round 3 re-read the merge delta. The analyzer and the TWA0023 fixtures are byte-identical to the round-2 tree. Stays fixed.

### M2 — Severity: suggestion — Status: fixed
- File: source/timewarp-source-generators/type-stem-identifier-analyzer.cs:31
- Description: Opportunity. The Design and the reference claimed CS8826 covered the other partial part when the parameter names differ. Re-review: that sentence is still absent from the Design (lines 31–38) and from `documentation/developer/reference/analyzers/type-stem-identifier-analyzer.md` (line 29). Both still say only the defining name is reported when the parts differ. The unshipped TWA0023 note at `AnalyzerReleases.Unshipped.md:8` still says a partial method, constructor, or property pair reports once on the definition. Master’s shorter TWA0023 row was not taken.
- Suggestion: Kept. Do not cite CS8826 as coverage for the skipped part.
- Source: general
- Disposition notes: Fixed in fix pass 2. Round 3 confirmed the sentence is still gone and the merge kept this task’s unshipped note. Stays fixed.

## Duplicates / conflicts

- No new findings. M1 and M2 are the round-1 ids, carried forward as fixed.

## Evidence

No screenshots were listed in the review prompt, and the task kitchen has no `evidence/` images. None were viewed.
