# Decisions

Steven's answers and decisions on this review.

## Answers to the owner questions

He accepted the suggested answer to each question on 2026-12-26.

- **Q1.** All five rules stop reporting on files that come from a NuGet package: TWA0004, TWA0023, TWA0055, TW0001 and TW0007.
- **Q2.** TWA0055 may carry a short built-in list of framework methods whose base must not be called. Only methods that two repositories already exempt go on it.
- **Q3.** A Design region that is wrapped around code does not allow the comments inside that code. timewarp-terminal turns the rule off for `source/` in its configuration, where it is visible.
- **Q4.** Task numbers such as `task 055` stay allowed in the Purpose, Design and Open Questions regions. Keep the matcher and correct the text. The ganda check follows the same rule.
- **Q5.** TWA0023 skips every collection type.
- **Q6.** The `excluded_files` option of TW0001 and TW0007 is deleted. The 26 sections that use it change in the same package update.
- **Q7.** TW0007 no longer skips `*.razor.cs`, unless the work turns up a reason for it.
- **Q8.** This package's own source must pass the rules it ships, in two steps: first the rules it already passes, then TWA0023, TWA0053 and TWA0054.
- **Q9.** The code of an experiment is deleted once its question is answered. The written results stay, and name the commit that held the code.

## Recommendations

| Recommendation | Decision | Date |
|---|---|---|
| T1 | Filed as task 063. | 2026-12-26 |
| T2 | Filed as task 064. | 2026-12-26 |
| T3 | Filed as task 065. | 2026-12-26 |
| T4 | Filed as TimeWarpEngineering/timewarp-architecture#706. It also covers T29 of the repository review in TimeWarpEngineering/timewarp-architecture#663. | 2026-12-26 |
| T5 | Filed as task 066. | 2026-12-26 |
| T6 | Filed as task 067. | 2026-12-26 |
| T7 | Filed as task 068. | 2026-12-26 |
| T8 | Filed as task 069. | 2026-12-26 |
| T9 | Filed as task 070. | 2026-12-26 |
| T10 | Filed as task 071. | 2026-12-26 |
| T11 | Filed as task 072. | 2026-12-26 |
| T12 | Filed as task 073. | 2026-12-26 |
| T13 | Filed as task 074. | 2026-12-26 |
| T14 | Filed as task 075. | 2026-12-26 |
| T15 | Filed as task 076. | 2026-12-26 |
| T16 | Filed as task 077. | 2026-12-26 |
| T17 | Filed as task 078. | 2026-12-26 |
| T18 | Filed as task 079. | 2026-12-26 |
| T19 | Filed as task 080. | 2026-12-26 |
| T20 | Filed as TimeWarpEngineering/timewarp-ganda#942. | 2026-12-26 |
| T21 | Filed as task 081. | 2026-12-26 |

The dependencies follow the review, with more added for tasks that edit the same files. Tasks 080 and 081 wait for a release, and task 081 is the edit list for the update wave after it.
