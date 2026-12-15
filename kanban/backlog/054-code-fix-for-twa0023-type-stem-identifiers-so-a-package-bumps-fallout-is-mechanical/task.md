# Code fix for TWA0023 type-stem identifiers so a package bump's fallout is mechanical

## Description

TWA0023 says an identifier must end with its type stem. It has no code fix, so every violation
is renamed by hand. The rename is deterministic, so a code fix would let an agent (through the
ganda fix command, timewarp-ganda 850) or the IDE fix-all do it in seconds. The point is to save
tokens and to make the fix easy for agents.

This waits on timewarp-ganda 850, the command that applies analyzer code fixes. Until it ships,
no agent can run this fix. `dotnet format` is not the way to apply it: Steven ruled on
2026-12-15 that a formatting tool is the wrong place for a fix that does more than formatting.

This is in backlog because most of the work it would have saved is already done. It is not a
priority. Pick it up when one of these happens:

- TWA0023 is turned on in a repo that has not paid yet (see the census below).
- A later release widens TWA0023, or another rule lands with the same kind of mass fallout.

### State on 2026-12-16

- 18 repos pin beta.22 and three (timewarp-flow, timewarp.enterprises, timewarp-software) pin
  beta.21. All of them have already renamed their TWA0023 sites by hand. timewarp-ganda alone
  renamed about 24,400 (ganda 787, then 794 and its slices). Nuru (623, 624, 625),
  timewarp-architecture (566) and timewarp-taratibu (081) did the same.
- Still to pay: timewarp-financial (beta.17) and Roslynk (beta.11, a fork). timewarp-heroicons
  has TWA0023 set to `none` in `.editorconfig` until its task 020.
- timewarp-ganda 798 stopped unrelated walks from absorbing a bump. A bump is now its own
  `ganda task wave` task. That task still fixes fallout by hand: the wave brief has no fallout
  step and nothing in ganda applies a code fix. timewarp-ganda 850 adds both.
- Roslynk cannot apply this fix. It loads only Roslyn's built-in fix providers and has no
  fix-all. Its `rename_symbol` renames one symbol per call when the caller supplies the name.
- 055-002 landed (PR #69). Each declaration is now reported exactly once, on one owner, so a
  rename can trust the diagnostic.

### History

timewarp-flow moved from 1.0.0-beta.17 to beta.21 and got 235 diagnostics: TWA0023 133,
TWA0053 36, TW0007 15, TWA0054 3. An agent fixed them by hand inside an unrelated walk
(timewarp-flow task 228, commit `f5086269`, 16m38s). timewarp-ganda task 825 hit TWA0023 the
same way (`f4d0cceea`). The timewarp-ganda 798 implementer filed this task from that.

## Requirements

- A `CodeFixProvider` for TWA0023 in `source/timewarp-source-generators-code-fixes/`.
- Scope: locals, parameters and private fields. Offer no fix for a public, protected or
  serialized name. Those renames are breaking changes or change stored data (Nuru's were
  `refactor!`, architecture's needed an EF migration, ganda keeps JSON names and config keys).
- The analyzer passes the stem in the diagnostic's `Properties`. Today the stem is only in the
  message text and `GetStem` is private (`type-stem-identifier-analyzer.cs`).
- One deterministic naming rule, decided in this task and written in `## Notes`. Appending the
  stem to the existing name (`files` becomes `filesSortedSet`) needs no judgement. The original
  example `fileSortedSet` needs singularising, which is not mechanical.
- Rename every reference (Renamer), including both parts of a partial declaration.
- When the new name collides with another symbol in scope, offer no fix for that location.
- Fix-all for document, project and solution. The two existing providers use `BatchFixer` on
  single-document edits. A rename changes the whole solution, so check that `BatchFixer` merges
  those correctly and write a fix-all provider if it does not.
- Prove the timewarp-ganda 850 command applies the fix from the packed NuGet.
- Tests cover a local, a parameter, a private field, a foreach variable, a lambda parameter, an
  out-var, a partial-constructor parameter, a public name (no fix), the collision case, and
  fix-all.
- Update the docs that say only TWA0053 and TWA0055 have code fixes (`readme.md`,
  `documentation/developer/reference/analyzers/overview.md`, `AnalyzerReleases.Unshipped.md`).
- When this ships, change the line in timewarp-ganda
  `documentation/developer/standards/naming-conventions.md` that says TWA0023 "has no code
  fix". timewarp-ganda 850 owns the command, the skill text and the wave brief step.

## Checklist

- [ ] Stem passed in diagnostic `Properties`
- [ ] Naming rule decided and written in `## Notes`
- [ ] TWA0023 code fix for locals, parameters and private fields
- [ ] No fix offered for public, protected or serialized names
- [ ] Collision case offers no fix
- [ ] Fix-all works across documents
- [ ] The timewarp-ganda 850 command applies it from the packed NuGet
- [ ] Tests
- [ ] Docs updated
- [ ] timewarp-ganda naming-conventions line changed

## Session

- Pointed at timewarp-ganda 850 in place of `dotnet format`: claude-fable-5-2 /
  eb27a3b8-4da9-4147-897e-f5c3e1fa3d9e (2026-12-16).

- Rewritten and moved to backlog: claude-fable-5-2 / eb27a3b8-4da9-4147-897e-f5c3e1fa3d9e
  (2026-12-16). Steven: most of the work is done, not a priority, keep it for a later rule or
  for repos that turn TWA0023 on.

- Dependency linked: gpt-6.3-astra / 137d67b1-4221-459e-8e27-5d84732b91f2 (2026-12-15), review 055.

- Created: 520329 (2026-12-11), filed by the timewarp-ganda 798 implementer

## Notes

The dependency on 055-002 is met, so `## Depends on` is removed. Use its fixtures
(`type-stem-identifier-parameter-analyzer-tests.cs`) as the rename baseline. See
[RR-x-03](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/synthesis.md#rr-x-03) and its [final disposition](https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/6fa53d77ec20b8db5873b42c838b9d396ba5a557/kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review/repo-review/disposition.md).

TW0007 and TWA0054 were judged and neither gets a fix here. TW0007's fix (move the using and
append it to the global-usings file) is declared out of scope in
`documentation/developer/reference/analyzers/global-usings-rule-analyzer.md`. TWA0054 needs the
comment reworded, which is not mechanical.

Not checked on 2026-12-16: whether `BatchFixer` handles the rename, and whether unreleased
beta.23 widens TWA0023.
