# Code fix for TWA0023 type-stem identifiers so a package bump's fallout is mechanical

## Description

A beta of TimeWarp.SourceGenerators can make rules fire on code that already compiled clean.
When timewarp-flow moved from 1.0.0-beta.17 to beta.21 (with Nuru beta.20 and Terminal beta.6),
the new pins raised 235 diagnostics: TWA0023 133, TWA0053 36, TW0007 15, and TWA0054 3. An agent
fixed all of them by hand inside an unrelated walk (timewarp-flow task 228, commit `f5086269`,
24 files, +574 −644, 16m38s). timewarp-ganda task 825 hit TWA0023 the same way
(`f4d0cceea`, "follow the type-stem names the current packages ship").

TWA0053 already has a code fix (`comment-region-code-fix-provider.cs`). TWA0023 does not, and
it is most of the count. Its fix is mechanical in the common case: rename the identifier so it
ends with the type stem (`files` of type `SortedSet<string>` becomes `fileSortedSet`, a role
prefix plus the stem).

timewarp-ganda task 798 moves the bump out of unrelated walks and into its own task. That task
still pays for the fallout. With a code fix, `dotnet format analyzers --diagnostics TWA0023`
(or the IDE fix-all) does that work in seconds.

## Depends on

- 055-002

## Requirements

- A `CodeFixProvider` for TWA0023 with fix-all (document, project, solution), in
  `source/timewarp-source-generators-code-fixes/`, like the TWA0053 and override-calls-base
  providers.
- The rename keeps the identifier's role as a camelCase prefix and appends the stem the
  diagnostic names. When the identifier is only the role, it becomes the stem in camelCase.
  It renames every reference (Renamer), not only the declaration.
- When the new name would collide with another symbol in scope, offer no fix for that
  location rather than produce a broken rename.
- Tests cover a local, a parameter, a field, the collision case, and fix-all.
- Look at TW0007 and TWA0054 and decide whether either has a mechanical fix. Write the answer in
  `## Notes`. Add a fix only when it is mechanical.

## Checklist

- [ ] TWA0023 code fix with fix-all
- [ ] Collision case offers no fix
- [ ] Tests
- [ ] TW0007 and TWA0054 judged in `## Notes`

## Session

- Dependency linked: gpt-6.3-astra / 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15), review 055.

- Created: 520329 (2026-12-11), filed by the timewarp-ganda 798 implementer

## Notes

055-002 establishes which parameters should be reported and where. Use those fixtures as the rename baseline so a receiver or duplicate partial declaration is not renamed from a bad diagnostic. See [RR-x-03](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/synthesis.md#rr-x-03) and its [final disposition](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md).
