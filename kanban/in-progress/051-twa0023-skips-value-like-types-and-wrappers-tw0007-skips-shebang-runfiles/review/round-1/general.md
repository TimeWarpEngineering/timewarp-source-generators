# Round 1 — general
**Date:** 2026-12-04
**Scope reviewed:** same as framework (branch vs merge base 8bbd653)

## Summary

The change adds two skips. TWA0023 (`type-stem-identifier-analyzer.cs`) skips seven value-like
types by `OriginalDefinition` metadata name and the `OneOf` / `OneOfBase` family when the
containing namespace is exactly the top-level `OneOf`, at any arity. `ShouldSkipType` is
called after `UnwrapNullable` (line 197–198), so `Guid?` and `OneOf<...>?` take the same skip.
Properties go through the same type check, so only a property of a skipped type is skipped.
TW0007 (`global-usings-rule-analyzer.cs`) returns early when the tree's source text starts with
`#!`. Risk is low. Both changes narrow when the rules report and do not touch other paths.

## Checks against the goal and the task

- Goal restatement matches the task: the same type list, OneOfBase recorded in Notes as the
  choice, properties stay in scope, typed ids still report, TWA0055 does not change, and
  `#:include` files stay an `excluded_files` concern. No misread.
- Tests cover each skipped type, including nullable forms and three OneOf arities plus OneOfBase
  (`ValueLikeTypes_Should_BeClean`, which uses `CleanBound` so a snippet that fails to bind
  cannot pass as clean). They also cover the neighbouring cases that still report: typed id
  `TenantId`, a `HttpClient` property, `App.OneOf` in another namespace, and a OneOfBase
  subclass. TW0007 has a shebang test that is silent and a test without a shebang that reports.
- `NamedRoleTypes_Should_Report` dropped `DateTime`, `Guid`, `TimeSpan`. This is the deliberate
  spec change the task asks for, and the release notes and docs state it. It does not weaken a
  test.
- The Purpose and Design regions in both analyzers are updated. The old Design line
  "Do not skip DateTime, Guid, TimeSpan" was replaced, not left contradicting the code.
- The unshipped release rows, readme, both reference docs, the how-to guide, and releases.md
  describe both skips. The version is `1.0.0-beta.20`.
- The recorded `## Results` covers the change: build 0/0, the analyzer console 104 passed /
  0 failed, the audit passed, and check-version passed. Each changed test file has its own gate
  line.
- `IsShebangRunfile` reads `SourceText[0..1]`. A UTF-8 BOM is removed when the text is decoded,
  so a runfile with a BOM is still matched. `GetText()` is cached on a parsed tree, so calling
  it for each using directive costs little.

## Issues

None.
