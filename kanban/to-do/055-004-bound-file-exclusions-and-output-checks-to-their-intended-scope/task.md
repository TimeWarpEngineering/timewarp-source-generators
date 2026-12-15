# Bound file exclusions and output checks to their intended scope

## Description

Fix crashes and silent suppression in TW0001 and TW0007. Share path mechanics with SourceFileOwnership without assuming every analyzer has the same ownership policy.

## Depends on

- 055-001

## Checklist

- [ ] Replace both wildcard-to-regex copies with one bounded literal-safe basename matcher. Retain existing separators, case behavior and wildcard vocabulary. Test legacy(*.cs, brackets, parentheses, semicolons and ordinary inclusions/exclusions on both rules. Do not silently give commas new meaning; record B6 as a policy distinction.
- [ ] Check actual output segments beneath a known owning root. Cover repo paths under bin, obj, goldens and artifacts/generated, actual outputs, relative paths, separator styles, linked files and absent roots. Preserve intentional differences in rule-specific lists.
- [ ] Exercise package content versus owned files for TWA0038, TWA0053/54, TWA0004, TW0001, TW0007, TWA0023 and TWA0055. Record a per-rule matrix; only change exclusions backed by intent. Do not turn the Purpose ownership evidence gap into a blanket gate.
- [ ] Assert exact findings and no analyzer/generator errors on both matching and nonmatching inputs. Keep performance changes in the measurement child.
- [ ] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T5, T9. Original checklist: A5–A6, B6–B7.
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-files-01, RR-files-02, RR-files-03, RR-x-13, RR-comments-02. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.
