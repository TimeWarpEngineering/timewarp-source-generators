# Keep TWA0055 edits compilable and preserve base calls

## Description

An offered action must preserve user code, compile, and never call the same base method twice. Treat the analyzer, marker and fix as one contract.

## Depends on

- 055-001

## Checklist

- [ ] First compile valid before/after fixtures in override-calls-base-code-fix-tests.cs and reanalyze. Forward ref readonly with in; preserve ref, out, in, verbatim names and generic arguments. Decline unsafe await edits such as inside lock, including fix-all.
- [ ] Keep comments and indentation for short and multiline blocks and arrow bodies. Exercise tabs, CRLF and multiple edits; verify untouched text and exactly one intended base invocation.
- [ ] Then handle discarded framework ConfigureAwait chains on Task and ValueTask by symbol. Await in place only when legal or withhold the action. Retain awaited, returned and deliberately assigned cases, overloads and nested function boundaries. Cover Object overrides before removing the redundant chain walk.
- [ ] Require exact OmitsBaseCallAttribute plus a nonblank reason. Qualify emitted framework types with global:: and compile with shadow System/Microsoft namespaces; retain the friend-assembly tests.
- [ ] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T2, T6, T8, T13. Original checklist: A1, A7, B5 (base call), B8, D1–D2.
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-01, RR-base-02, RR-x-05, RR-base-01, RR-x-04, RR-base-03. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.
