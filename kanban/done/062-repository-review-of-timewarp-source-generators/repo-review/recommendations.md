# Recommendations

Written by claude-opus-5-6 / e2406cb9-4a55-42d9-911d-f853a259402b on 2026-12-26. Built from the 40 Accept and 4 Revise rows of
[disposition.md](disposition.md). Snapshot 55e110f47. Path aliases are in [scope.md](scope.md).

**This is a proposal. Nothing has been filed or changed.**

There are 21 candidate tasks: 18 for this repository, one for timewarp-architecture, one for timewarp-ganda, and one that
follows a release into the repositories that use the package. They cover all 44 findings. Every finding was double-checked by
a different model. Not double-checked: 0. Correction not confirmed: 0. The final wording of RR-typestem-03 and RR-packaging-07 comes
from the second challenger, and the two-round limit left it without a third check.

## Where to start

These four can start now. T3 can do its first two rules without an answer; Q1 decides the other three.

1. **T1** keeps the NuGet publishing token out of pull request builds, and gives every merge that changes the build a CI run.
2. **T3** stops rules from reporting on files inside NuGet packages. This has already blocked two repositories.
3. **T2** replaces the placeholder text and the dead link on the nuget.org page.
4. **T5** makes the tests fail on code that does not compile. The rule changes after it then rest on better tests.

## Changed in other repositories since the review

Read on 2026-12-26. These facts make some fixes smaller than the findings say.

| What | Where | Effect here |
|------|-------|-------------|
| Nuru joins the caller's trace by itself | timewarp-nuru task 644, in 4.0.0-beta.31 | RR-delivery-05 needs only a package update and a deletion (T10) |
| The DevCli package has a shared Release `build` command, without a clean option | timewarp-nuru task 645, in 4.0.0-beta.31 | RR-delivery-03 can delete the local command (T10) |
| The DevCli package has a shared release pipeline | timewarp-nuru task 647, merged but not released | A later option for T11, not needed for it |
| The audit warns about a publish token in pull request jobs, dead project links and style rules that never run | timewarp-ganda task 933 | The checks that RR-delivery-01 and RR-packaging-01 ask for exist. T1 and T2 should clear their warnings |
| Architecture's own review proposes giving its rule the id TWA0058 | timewarp-architecture task 663, its T29, not yet decided | T4 is that task. Do not file it twice |

## Candidate tasks

"Depends on" lists what must come first. A **Q** number is a question [below](#questions-for-the-owner). Findings in **bold** are
Violations that happen in ordinary use.

### Ready now

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T1 | Move the release steps into their own CI job, and complete the lists of paths that trigger CI | none | RR-delivery-01, **RR-delivery-02** |
| T2 | Fix the package description, the project link, the license badge and the required SDK version | none | **RR-packaging-01**, RR-x-02, RR-packaging-08 |
| T3 | Stop rules from reporting on NuGet package files | none for TWA0004 and TWA0023; Q1 for TWA0055, TW0001 and TW0007 | RR-x-01 |
| T4 | `timewarp-architecture`: give the agent id rule its own id | none | **RR-basecall-01** |
| T5 | Make the test driver reject snippets that do not compile, and find tests that are not listed | none | RR-typestem-06, RR-packaging-09, RR-regions-09 |
| T6 | Keep one list of the rules, link every rule to its page, and check the release table | none | RR-packaging-03, RR-packaging-05, RR-packaging-12, RR-filerules-06 |
| T7 | Fix the comment removal, share the comment test, and correct what the comment rules say about themselves | none | RR-regions-04, RR-regions-05, RR-regions-06, RR-regions-07 |
| T8 | Delete checks that cannot fire in TWA0023 and TWA0055, and test comma lists | none; safer after T5 | RR-typestem-03, RR-typestem-04, RR-basecall-03, RR-basecall-04 |
| T9 | Emit the TWA0023 opt-out attribute from the package | none | RR-typestem-02 |
| T10 | Update to DevCli beta.31, and delete the local build command and trace code | none | **RR-delivery-03**, RR-delivery-05, RR-delivery-08 |
| T11 | Use the shared release checks, and remove the repeated dev CLI helpers | T10 | RR-delivery-04, RR-delivery-06 |

### Waiting for an answer

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T12 | Build the list of framework methods whose base must not be called into TWA0055 | Q2 | RR-basecall-02 |
| T13 | Make TWA0053 and TWA0054 check what their text promises | Q3, Q4, T7 | RR-regions-01, RR-regions-02 |
| T14 | Let TWA0023 skip every collection type | Q5 | RR-typestem-01 |
| T15 | Delete the two exclusion options, and share one list of default exceptions | Q6, Q7 | RR-filerules-01, RR-filerules-02, RR-filerules-03, RR-filerules-05 |
| T16 | Delete finished spike code and the empty roadmap | Q9 for the code; none for the roadmap | RR-typestem-05, RR-packaging-07 |
| T17 | Delete build settings that do nothing, and reference Roslyn only where it is used | T10, T16 | RR-packaging-06, RR-packaging-10, RR-packaging-11, RR-filerules-04, RR-delivery-07 |
| T18 | Build this package's own source with its own rules, except three | Q8 | RR-packaging-02 (step 1) |

### After the rule changes

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T19 | Clean the source, then turn on the last three rules for it | T13, T14, T18, and a release that contains T13 and T14 | RR-packaging-02 (steps 2 and 3) |
| T20 | `timewarp-ganda`: match dates and task numbers the way TWA0054 does | T13 | RR-regions-05, RR-regions-02 (ganda part) |
| T21 | Repositories that use the package: take the new release and delete what it replaces | a release that contains T3, T9, and T12 to T15 | RR-x-01, RR-typestem-02, RR-basecall-02, RR-filerules-01, RR-regions-01 (consumer part) |

## Questions for the owner

Each question has a suggested answer. Only the listed tasks wait.

| # | Question | Suggested answer | Tasks that depend on it |
|---|----------|------------------|-------------------------|
| Q1 | Five rules report on source files that a NuGet package compiles into a project, where nobody can fix them. Should all five stop, or only TWA0004 and TWA0023, the two that made repositories stop or add workarounds? | All five. The user of the package is in the same position with each rule | T3 (TWA0055, TW0001 and TW0007 only), T21 |
| Q2 | TWA0055 asks an override to call its base, but for some framework methods that call throws or prints the text twice. May the rule carry a short built-in list of those methods? | Yes, limited to methods that two repositories already exempt | T12, T21 |
| Q3 | Comments are allowed inside a Design region. If the region is wrapped around the code itself, as in 104 files of timewarp-terminal, are the comments in that code allowed too? | No. Terminal can then turn the rule off for `source/` in its configuration, where it is visible | T13, T19, T21 |
| Q4 | TWA0054 says a comment carries no task number, but it accepts `task 055`, which about 4,490 comment lines use. Are task numbers allowed in the Purpose, Design and Open Questions regions? | Yes: keep the matcher and correct the text. If no, existing lines need a cleanup first. Either way ganda's check must agree | T13, T19, T20 |
| Q5 | TWA0023 lets a `HashSet` have any name but not a `SortedSet` or a `KeyValuePair`. Should it skip every collection type? | Yes. It only reports less, so no existing name breaks | T14, T19 |
| Q6 | The `excluded_files` option of TW0001 and TW0007 does the same as `severity = none` in a file section, and the audit does not count it. Can it be deleted? | Yes. The 26 sections that use it change in the same package update | T15, T21 |
| Q7 | TW0007 skips `*.razor.cs` files, and nothing says why. Is there a reason? | Drop the exception unless there is one. No sibling product file needs it today | T15 (that one entry only) |
| Q8 | Must this package's own source pass the rules it ships? | Yes, in two steps: the rules it already passes now, the other three after Q3, Q4 and Q5 | T18, T19 |
| Q9 | Should the code of a spike be deleted once its question is answered? | Yes. Keep the written results and name the commit that held the code | T16, T17 (its Roslyn part) |

Q4 has a clearer suggestion here than in the disposition, which accepted either answer. Task numbers in Design regions are
common practice in 21 repositories, so correcting one sentence is the smaller change.

## Notes per task

These add to the fixes in the findings. A task needs both.

### T1. CI

- The new `release` job holds login, probe and release, with `id-token: write`. The `ci` job keeps `contents: read` only. Keep the
  job in `workflow.yml`, because the nuget.org policy names that file.
- Give the job an `if` that compares `github.event_name` directly. The audit check reads that form.
- Push paths to add: `.editorconfig`, `BannedSymbols.txt`, `timewarp-source-generators.slnx`, `readme.md`, `assets/logo.png`,
  `.config/dotnet-tools.json`, `.github/scripts/**`. Delete `:20`. In `dev.jsonc`, add `.github/scripts/**` and narrow `assets/**` to
  the logo.
- **Optional, needs the owner's nuget.org account:** name a GitHub environment in the job and in the policy. Without it, someone who
  can push a branch can still edit the workflow file and ask for the token.
- **Done when** a DT case fails for a build file that is missing from the push filter, the `pull-request-id-token` audit warning is
  gone, and a probe run on master logs in.

### T2. Package page

- Look up the first SDK that carries Roslyn 5.12. The packaging review read 11.0.101.
- Let `VerifyAnalyzerPackage` fail on the text `Package Description`. The audit covers the link.
- nuget.org shows the change only after the next release.

### T3. Package files

- Test just before a report, so code without a problem pays nothing. Share only the package and outside-the-repository tests; each
  rule keeps its own output folders.
- Do this before any other change that makes a rule report more, except T13: TWA0053 and TWA0054 already skip package files.
- **Done when** the changed rows of `T/package-scope-matrix-tests.cs` pass and the `SourceFileOwnership` Design region states the
  rule once.

### T4. The shared id

- No code changes in this repository. If this review's version is used instead of architecture's T29, also list TWA0055 in
  architecture's id ledger as owned here. T29 does not mention that.
- To stop a repeat, new rules here can use the `TW` prefix. That is advice for the next rule, not a change to today's ids.

### T5. Test driver

- Nobody knows yet how many snippets are broken on purpose. Give those an explicit parameter; repair the others.
- Remove `enabledIds` and `enableTw0007` in the same change. A startup check then fails on a `*_Should_*` method in no `Cases` list.

### T6. Rule list and documents

- Do this early. Every later rule task then edits one page instead of up to eight.
- The one table is in `REF/analyzers/overview.md`. Turn on RS1015, so that a rule without a link does not build.
- Move the steps for moving a using into the TW0007 page before deleting the two guides.
- Leave `readme.md:21` as true apart from one point: the TWA0055 fix also awaits a call that is already there.
- Delete only `RS2001` from `NoWarn`. `NU5128` is still needed.

### T7. Comment rules

- RR-regions-04 is constructed: no file in the organization has that shape. It is here because the same file changes.
- For RR-regions-05, only the text changes here. The matcher change is T20.

### T8. Checks that cannot fire

- Add the setter, event and indexer tests first. Then delete.
- Keep the partial-constructor set, `PartialDefinitionPart ??` (`:153-158`), the indexer check at `:262`, and the implicit checks on
  fields and properties.
- Claim no speed gain. None was measured.

### T9. Opt-out attribute

- Emit it as internal and embedded, for field, property and parameter. Keep matching by simple name, so today's 16 copies keep
  compiling.

### T10. DevCli update

- Include the shared source from the package's `build` folder, and delete `build-command.cs`. The `workflow` command creates
  `BuildCommand.Handler` itself; the shared one has the same constructor. The local `--quiet` option goes away. If someone needs it,
  keep the local command and delete only `--clean`.
- After deleting `incoming-trace-context.cs`, run `dev` once with `TRACEPARENT` set and check the parent of its span.
- Remaining work for other repositories: each of the eleven other copies of the trace code can go at that repository's next Nuru
  update.

### T11. Release checks

- Call `PropsVersionReader`, `TagAssertion` and `CheckVersionCommand.Handler`. Keep `release-api-key.cs` and `nuget-push-outcome.cs`.
- **Changes behavior on purpose:** a release now stops when nuget.org gives no clear answer. Today it continues.
- Nuru's shared pipeline would replace more, but it publishes the package CI tested instead of building again. The Design region here
  chose the second. Switching is a separate decision that no finding asks for.

### T13. TWA0053 and TWA0054

- TWA0053: shelter a comment only when no code sits between it and the `#region` line. Flip the pinned test and delete the open
  question from the Design region.
- **Cost:** timewarp-terminal gets thousands of warnings at its next update (T21).

### T14. Collection types

- Do it before backlog task 054, the rename fix. Otherwise that fix makes names longer that this task sets free.
- A namespace test also frees comparers and enumerators. Name them as exceptions if that is unwanted.

### T15. File rule options

- Order inside the task: delete both options first, then share the list and untangle the two path helpers.
- Keep all six working suffixes in both rules, apart from `*.razor.cs` in TW0007 if Q7 drops it.
- If Q6 is no: read the value as one pattern, delete the split, and make ganda's audit count the option.

### T16. Spikes

- Keep `findings.md` and `results-2026-12-15.md` where they are. Four Design regions and one page cite that folder.
- Optional in the same change: `partial-properties-field-keyword.md` and `spikes/overview.md`.
- If Q9 is no, add the hot-path project to the solution so that it compiles, and T17 gives it its own Roslyn line.

### T17. Build settings

- **Decide the audit's `build-code-style` warning first.** It asks for `EnforceCodeStyleInBuild`. With that on, the IDE codes in
  `D/Directory.Build.props:9` and `when_multiline` start to matter. Try a build with it on, then delete only the codes that hide
  nothing.
- T, C, DT and D were never built without these suppressions. Finish with `dev build`, `dev test` and one `dev self-install`.
- RR-packaging-11 is constructed. Add its one condition and keep the error for a real commit without a date.

### T18 and T19. The package's own rules

- Load the published DLL as an `<Analyzer>` item. A package reference would make the project depend on itself.
- T18 leaves TWA0023, TWA0053 and TWA0054 off. The other rules reported nothing in the test build. Record the decision in the
  `[ganda.audit]` note.
- T19 had 100 TWA0053, 1 TWA0054 and 232 TWA0023 reports before T13 and T14. Count again before planning it.

### T20. ganda

- Add the two width checks to `source-comments-dating.cs`, follow the answer to Q4, and use the same table of example lines in both test
  suites. Do not build a shared package for one file.

### T21. Repositories that use the package

This is the usual update after a release, with these edits in the same change:

| From | Repositories | Edit |
|------|--------------|------|
| T15 | ganda (17 sections), architecture (6), jaribu (3) | `excluded_files` becomes `severity = none`. **Required:** without it the build reports TW0007 again. The suppression baselines rise once |
| T13 | terminal (104 files), jenzi (2 files) | Remove the comments, or turn TWA0053 off for those files |
| T3 | flexbox, state, nuru | Delete the workarounds for package files, after a build shows which lines are still needed |
| T9 | amuru, contracts, dev-tools, flexbox, jaribu, mediator, nuru, state, taratibu, terminal | Delete the copies of the attribute. Terminal's copy is public, so there it is a breaking change |
| T12 | architecture, ganda, nuru, state | Delete the exemptions that are now built in |

## Findings covered

All 44 findings with a verdict are in at least one task. The three merged findings follow their survivors: RR-regions-03 is in T3,
RR-regions-08 in T8, and RR-packaging-04 in T5. Counts of files, names and comment lines come from the boundary reviews and were
not repeated. No build, test or audit was run for this file.

The structure after these changes is in [proposed-architecture.md](proposed-architecture.md).

Status: complete
