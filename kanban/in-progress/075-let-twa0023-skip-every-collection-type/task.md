# Let TWA0023 skip every collection type

## Description

TWA0023 lets a `HashSet` have any name, but not a `SortedSet` or a `KeyValuePair`. No reason is recorded.

## Depends on

- 067
- 069

## Decisions

Steven decided on 2026-12-26:

- TWA0023 skips every collection type.

## Checklist

- [ ] **RR-typestem-01:** The skip set names some collection types and misses their neighbours, about 600 names carry the container.
  - Where: `source/timewarp-source-generators/type-stem-skip-set.cs:18-27,48-57,93-159`; `documentation/developer/reference/analyzers/type-stem-identifier-analyzer.md:33`.
  - Fix: Skip every type declared in `System.Collections` or a namespace below it. This replaces 21 of the listed names. - Compare the rest by namespace and name, without arity, as `OneOf` already is. This removes the three arity loops. Add `IGrouping`, `ILookup`, `IOrderedEnumerable` and `Lazy`. - The namespace test also frees comparers and enumerators, such as `IEqualityComparer<string> comparer`. If that is unwanted, name them as exceptions. - The Design region repeats the whole list. Let it state the test and leave the names to the code. The reference page says only "the rest of that skip set"; it can then state the test too.
  - Note: `SortedSet` is missing beside `HashSet` for no stated reason. The count of 600 names was not recounted

## Notes from the review

- Do it before backlog task 054, the rename fix. Otherwise that fix makes names longer that this task sets free.
- A namespace test also frees comparers and enumerators. Name them as exceptions if that is unwanted.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T14 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
