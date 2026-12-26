# Work: 062 repository review

Review state: [repo-review/state.md](repo-review/state.md). Findings: [repo-review/findings.md](repo-review/findings.md).
Recommendations and owner questions: [repo-review/recommendations.md](repo-review/recommendations.md).

## Session

- 2026-12-23 inventory: claude-opus-5-6 / 6f610ccc-37db-4859-8b82-d4f739c437fe
- 2026-12-23 boundary basecall: claude-opus-5-6 / 6b7f5c90-6459-4749-9b2c-6b181a62453d
- 2026-12-23 boundary filerules: claude-opus-5-6 / e23afe33-08cd-40d8-b8a6-9bab92383105
- 2026-12-23 boundary regions: claude-opus-5-6 / b6b56f4a-223e-4638-9c0e-297df6b6b6d0
- 2026-12-23 boundary typestem: claude-opus-5-6 / 5898109e-f5e5-41c4-a985-98a52ca8d7c1
- 2026-12-23 boundary packaging: claude-opus-5-6 / 0115b117-a047-451e-82a8-6d523d61987b
- 2026-12-23 boundary delivery: claude-opus-5-6 / d39d1d6e-86b3-4475-88a7-49869b7dc55d
- 2026-12-23 synthesis: claude-opus-5-6 / c0a85873-f8d4-4e90-a8b4-6c87e03f60a2
- 2026-12-23 challenge round 1: grok-4.7 / reviewer-grok-r1
- 2026-12-23 challenge round 2 parked: grok-4.7 / reviewer-grok (same model as the round-1 Revises and RR-x-02)
- 2026-12-26 disposition: claude-opus-5-6 / 434a0a40-e330-4ade-979d-05b6ba9f9895
- 2026-12-26 recommendations: claude-opus-5-6 / e2406cb9-4a55-42d9-911d-f853a259402b

## Owner questions

### Owner question

| Q1 | Five rules report on source files that a NuGet package compiles into a project, where nobody can fix them. Should all five stop, or only TWA0004 and TWA0023, the two that made repositories stop or add workarounds? | All five. The user of the package is in the same position with each rule | T3 (TWA0055, TW0001 and TW0007 only), T21 |

Answer: All five rules stop reporting on files that come from a NuGet package: TWA0004, TWA0023, TWA0055, TW0001 and TW0007. (Steven, 2026-12-26)

### Owner question

| Q2 | TWA0055 asks an override to call its base, but for some framework methods that call throws or prints the text twice. May the rule carry a short built-in list of those methods? | Yes, limited to methods that two repositories already exempt | T12, T21 |

Answer: TWA0055 may carry a short built-in list of framework methods whose base must not be called. Only methods that two repositories already exempt go on it. (Steven, 2026-12-26)

### Owner question

| Q3 | Comments are allowed inside a Design region. If the region is wrapped around the code itself, as in 104 files of timewarp-terminal, are the comments in that code allowed too? | No. Terminal can then turn the rule off for `source/` in its configuration, where it is visible | T13, T19, T21 |

Answer: A Design region that is wrapped around code does not allow the comments inside that code. timewarp-terminal turns the rule off for `source/` in its configuration, where it is visible. (Steven, 2026-12-26)

### Owner question

| Q4 | TWA0054 says a comment carries no task number, but it accepts `task 055`, which about 4,490 comment lines use. Are task numbers allowed in the Purpose, Design and Open Questions regions? | Yes: keep the matcher and correct the text. If no, existing lines need a cleanup first. Either way ganda's check must agree | T13, T19, T20 |

Answer: Task numbers such as `task 055` stay allowed in the Purpose, Design and Open Questions regions. Keep the matcher and correct the text. The ganda check follows the same rule. (Steven, 2026-12-26)

### Owner question

| Q5 | TWA0023 lets a `HashSet` have any name but not a `SortedSet` or a `KeyValuePair`. Should it skip every collection type? | Yes. It only reports less, so no existing name breaks | T14, T19 |

Answer: TWA0023 skips every collection type. (Steven, 2026-12-26)

### Owner question

| Q6 | The `excluded_files` option of TW0001 and TW0007 does the same as `severity = none` in a file section, and the audit does not count it. Can it be deleted? | Yes. The 26 sections that use it change in the same package update | T15, T21 |

Answer: The `excluded_files` option of TW0001 and TW0007 is deleted. The 26 sections that use it change in the same package update. (Steven, 2026-12-26)

### Owner question

| Q7 | TW0007 skips `*.razor.cs` files, and nothing says why. Is there a reason? | Drop the exception unless there is one. No sibling product file needs it today | T15 (that one entry only) |

Answer: TW0007 no longer skips `*.razor.cs`, unless the work turns up a reason for it. (Steven, 2026-12-26)

### Owner question

| Q8 | Must this package's own source pass the rules it ships? | Yes, in two steps: the rules it already passes now, the other three after Q3, Q4 and Q5 | T18, T19 |

Answer: This package's own source must pass the rules it ships, in two steps: first the rules it already passes, then TWA0023, TWA0053 and TWA0054. (Steven, 2026-12-26)

### Owner question

| Q9 | Should the code of a spike be deleted once its question is answered? | Yes. Keep the written results and name the commit that held the code | T16, T17 (its Roslyn part) |

Answer: The code of an experiment is deleted once its question is answered. The written results stay, and name the commit that held the code. (Steven, 2026-12-26)

## Blocked

waiting on Steven: decisions recorded, ready to close
