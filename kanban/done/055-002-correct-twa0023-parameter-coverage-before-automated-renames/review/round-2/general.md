# Round 2 — general
**Date:** 2026-12-15
**Scope reviewed:** Fix delta since round 1 (commit `ddb3b25`). Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

Partial-constructor parameters are now owned by a `NamedType` symbol action that reports the defining identifier, and the `Parameter` node action skips both constructor parts. The defining span is pinned in one file, across files, and when the implementation file is generated. The CS8826 sentence is gone from the Design and the reference; both say only the defining name is reported when the parts differ. The Goal restatement still matches the original checklist and parent finding A4 (skip the implementation of a partial pair). No misread.

The recorded fix-pass-2 results cover this delta: `./bin/dev build` succeeded with 0 warnings, and the analyzer test assembly passed 135, including `PartialConstructorPair_Should_ReportDefinitionOnce`, `GeneratedImplementation_Should_ReportDefinition`, and `GeneratedDefinition_Should_NotReport`. Those gates were not re-run.

One targeted command checked a suspected location bug the fixtures do not order both ways: `dotnet run /tmp/partial-ctor-refs.cs`. Reason: `GetIdentifierLocation` returns the first `ParameterSyntax` in `DeclaringSyntaxReferences`, so an implementation declared first might have been the reported span. Observed: `InstanceConstructors` yields the definition only, and that parameter has one syntax reference, the defining identifier, for implementation-first and definition-first in one file and in both file orders. Not a defect.

## Issues

No new issues. M1 and M2 stay fixed.
