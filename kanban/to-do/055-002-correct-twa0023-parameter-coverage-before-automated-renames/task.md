# Correct TWA0023 parameter coverage before automated renames

## Description

Make TWA0023 identify the right symbols once. Task 054 owns the rename provider; this task changes only diagnostic classification and its tests.

## Depends on

- 055-001

## Checklist

- [ ] Start with count and span fixtures for classic this receivers, extension blocks, ordinary parameters, lambdas, local functions and partial method pairs. IsThis describes a hidden parameter. Skip explicit receivers, check in-scope declarations, and avoid duplicate diagnostics for a partial pair. Record any differences from the earlier scratch results.
- [ ] Exercise positional records, catch variables inside analyzed snippets, out-var and deconstruction. Keep existing interface, override and discard exemptions. Pin current operator and conversion treatment without inventing new exclusions.
- [ ] Require the exact TypeStemIdentifierAttribute simple name with a nonblank reason. Confirm suffix look-alikes do not suppress TWA0023. Do not add an Attributes assembly dependency.
- [ ] Compare results across single and multi-file inputs. Update the rule Design and reference to agree with the verified behavior.
- [ ] Record verification in Results: run the relevant regression cases, ./bin/dev build and ./bin/dev test. Update affected Design, release tracking and reference text when behavior changes.

## Session

- Created: 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15)

## Notes

- Parent: 055, [review recommendations](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/recommendations.md) T3, T8. Original checklist: A2–A4, B5 (type stem).
- [Finding index](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/findings.md): RR-x-03, RR-stem-02, RR-stem-03, RR-base-01. Use the [final dispositions](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md) for narrowed claims and test expectations.
