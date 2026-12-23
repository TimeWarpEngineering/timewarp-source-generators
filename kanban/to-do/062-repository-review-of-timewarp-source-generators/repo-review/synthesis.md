# Synthesis

Written by claude-opus-5-6 / c0a85873-f8d4-4e90-a8b4-6c87e03f60a2. Snapshot 55e110f47. Path aliases are in
[scope.md](scope.md).

The six boundary reviews raised 45 findings. Three were merged into others and one cross-boundary finding was added, so
**43 are open: 6 Violations (2 of them constructed) and 37 Opportunities.**

The rules themselves work as their Design regions say. What needs attention first:

1. **Rules report on NuGet package files that the consumer cannot edit (RR-x-01).** On 2026-12-21 this stopped the
   Flexbox and Mediator package refreshes.
2. **`TWA0055` is also the id of a different rule in timewarp-architecture (RR-basecall-01).** Turning one off turns
   both off.
3. **Pull request builds may request the NuGet publishing token (RR-delivery-01).**
4. **Some merges that change the build get no CI run (RR-delivery-02).** The next release is then refused.

**Independence:** claude-opus-5-6 did all six boundary reviews and this synthesis, in separate sessions. Agreement
between them is not independent agreement. The challenger should be a different model.

**What was run here:** nothing was built or tested. This unit read code, consumer repositories and their task records.

## New cross-boundary finding

### RR-x-01

**Opportunity, owner to confirm. Five of the eight rules report on source files that a NuGet package compiles in. This
has already stopped two consumers.**

- **Absorbs:** RR-regions-03, which made the case for TWA0004 only.
- **Location:** `A/type-stem-identifier-analyzer.cs:235`; `A/purpose-region-analyzer.cs:60-80`;
  `A/file-name-rule-analyzer.cs:11-12,94-96`; `A/global-usings-rule-analyzer.cs:19,89-91`;
  `A/override-calls-base-analyzer.cs:74-90`; pinned by `T/package-scope-matrix-tests.cs:8-12,43-59`.
- **Facts:**
  - TWA0038, TWA0053 and TWA0054 skip files the repository does not own. TWA0004, TWA0023, TWA0055, TW0001 and TW0007 do
    not.
  - `TimeWarp.Nuru.DevCli` compiles 69 `.cs` files into each consumer's dev CLI. They sit in the NuGet cache, where the
    consumer's `.editorconfig` does not reach.
  - beta.23 extended TWA0023 to lambda parameters. That produced 26 errors in the DevCli files:
    - **Mediator** (task 055 `work.md:24-25,86`): the dev CLI stopped compiling. The task names "a TWA0023 that skips NuGet
      package content (as TWA0038 does)" as one of two ways to unblock.
    - **Flexbox** (task 171 `work.md:32,81`): the same block.
    - **Nuru** (task 637): had to rename 26 identifiers and publish a new DevCli before either could continue. Its consumer
      check now has to follow the newest version of this package
      (`tests/devcli-consumer-check/devcli-consumer-check.csproj:42-50,88-94`).
  - For TWA0004, Flexbox and State carry workarounds for a file from the Fixie package (details under RR-regions-03).
  - Architecture, builder and terminal each carry the same build target, `ExemptPackageContentFromAnalyzers`, which turns
    off every analyzer for package files.
- **Intent:**
  - Task 055-004 recorded "none stated" for these five rules and asked that a gate be added only where intent backs it. The
    two blocked refreshes came six days later.
  - Architecture's `tools/Directory.Build.props:12-17` records an owner decision that package content files "are not this
    repo's code".
  - The TW0001 Design says package content is reported "like an owned file". It gives no reason.
- **Trigger (produced):** a rule is widened, or a package adds a source file, and a consumer builds with warnings as errors.
- **Impact:** the consumer cannot fix the file and has to wait for another repository to release.
- **Fix:**
  - Add the package check to all five rules. Make it just before a diagnostic is reported, so clean code pays nothing for
    it. TWA0023 has one method that all its reports pass through.
  - Keep each rule's own list of output folders. Only the package and outside-the-roots tests are shared.
  - Flip five rows of the matrix test, and state the rule once in the `SourceFileOwnership` Design region.
- **Strength of the evidence:** recorded breakage exists for TWA0023 and TWA0004. For TW0001, TW0007 and TWA0055 the
  argument is only that the consumer is in the same position.
- **What can go afterwards:** the TWA0004 workarounds in Flexbox and State, and the version override in Nuru's consumer
  check. The three `ExemptPackageContentFromAnalyzers` targets also silence other analyzers, so they may have to stay.
- **Recurrence:** the matrix test has one row per rule, so a new rule has to state its scope there.

## Merged findings

| Merged | Into | Why |
|--------|------|-----|
| RR-regions-03 | RR-x-01 | The same missing check, for one rule out of five |
| RR-regions-08 | RR-basecall-03 | The same split on a `;` that cannot arrive, at a second site |
| RR-packaging-04 | RR-typestem-06 | The driver is the cause, the TWA0023 fixture one symptom. The lower id survives, with the wider scope below |

The two surviving findings now read as follows. Evidence stays in the boundary files of both ids.

**RR-basecall-03, restated.** `exempt_methods` and `allowed_prefixes` split on `;` and `,`. The compiler cuts an
`.editorconfig` value at the first `;`, so only the comma can work, and no test uses a comma.

- **Locations:** `A/override-calls-base-analyzer.cs:121`; `A/comment-region-analyzer.cs:12,162`.
- **Fix:** split on `,` only, in both places. Give each option a two-entry test, and pass the option text through Roslyn's
  `AnalyzerConfig` parser in the test driver, so that a test cannot use a value no file can produce.
- **No shared list reader.** Two boundary reviews suggested one. If RR-filerules-01 and RR-filerules-02 are accepted, only
  these two one-line splits remain.

**RR-typestem-06, restated.** The test driver never looks at compile errors, so a "no diagnostics" test can pass on a
snippet that does not compile. The TWA0023 fixture has an optional helper that checks, and 17 cases do not use it.

- **Locations:** `T/analyzer-test-driver.cs:95-122,149-200`; `T/type-stem-identifier-test-fixture.cs:33-58,102`.
- **Fix:** throw on compile errors in the driver, beside the AD0001 check, with an explicit parameter for snippets that are
  meant to be broken. Then delete `CleanBound` and the other local checks.
- **Not known:** how many of today's snippets would need that parameter.

## Conflicts settled by reading the code

| Question | Answer |
|----------|--------|
| Where do the hot-path result files go? RR-typestem-05 keeps them in place, RR-packaging-07 moves them next to their task | Keep them in place. Four Design regions and one reference page cite `spikes/analyzer-hot-paths/findings.md`, and a task folder moves between kanban columns. `spikes/` then holds only those two files |
| Must `.editorconfig:281` (`TW0007.filename`) stay if A and F start loading the rules? RR-filerules-04 says yes | No. `global-usings.cs` is the built-in default (`A/global-usings-rule-analyzer.cs`, `DefaultFileName`). Delete lines 277 to 281 in either case |
| What are the 100 TWA0053 reports of RR-packaging-02? RR-regions counted 100 `///` lines and one plain comment | 79 `///` blocks (100 lines) and 21 `//` lines, of which 15 are in `A/file-name-rule-analyzer.cs`. The matching number is a coincidence. The cleanup is 121 lines |
| Does `severity = none` work for TW0001, which is a generator? RR-filerules-01 depends on it | Yes by reading: the diagnostic carries its syntax tree (`A/file-name-rule-analyzer.cs:113-116`), and architecture already does this (`.editorconfig:454`). Not run |
| Would an emitted `TypeStemIdentifierAttribute` clash with the 16 copies (RR-typestem-02)? | No clash found. It would live in `TimeWarp.SourceGenerators`, which no sibling repository imports; Nuru writes the other marker with its full name |

**One hand-off had no owner.** `readme.md:21` calls the fixes "an optional code action in the IDE", but `ganda repo fix`
also applies them across a whole repository. The basecall review passed this on and RR-packaging-12 did not pick it up. It
belongs in that finding's `readme.md:21` row.

## Root causes behind several findings

These findings stay separate, because each can be accepted or refused by itself.

| Root cause | Findings |
|------------|----------|
| One fact is kept in several places, and the copies drift | RR-packaging-03, RR-packaging-12, RR-filerules-06, RR-delivery-08, RR-regions-05, RR-regions-06, RR-filerules-03 |
| Options and exceptions that no consumer needs | RR-filerules-01, RR-filerules-02, RR-filerules-04 |
| Consumers repeat by hand what the package could supply | RR-basecall-02, RR-typestem-01, RR-typestem-02 |
| A rule says more than it checks | RR-regions-01, RR-regions-02, RR-regions-07, RR-typestem-04 |
| Tests that can pass, or be left out, without anyone noticing | RR-typestem-06, RR-basecall-03, RR-packaging-09, RR-regions-09, RR-delivery-06 |
| Code already in a shared package is written again here | RR-delivery-04, RR-delivery-05 |
| Finished experiments and settings that do nothing | RR-typestem-05, RR-packaging-07, RR-packaging-10, RR-delivery-07 |

RR-regions-09 and RR-packaging-09 overlap. RR-regions-09 covers the obsolete enable switches. RR-packaging-09 covers the
second TW0007 path and the hand-kept test list. One change should do both.

## Ranking

V is a Violation, O an Opportunity. As the method asks, Violations with a real trigger come first. By impact alone,
RR-x-01 and RR-delivery-01 would stand above ranks 3 and 4.

| Rank | ID | Kind | In one line |
|------|----|------|-------------|
| 1 | RR-basecall-01 | V | One id, two rules, in the same builds |
| 2 | RR-delivery-02 | V | Merges that change the build get no CI run |
| 3 | RR-packaging-01 | V | Placeholder description and a dead link on nuget.org |
| 4 | RR-delivery-03 | V | `dev build --clean` cleans the wrong configuration |
| 5 | RR-x-01 | O | Five rules report on package files |
| 6 | RR-delivery-01 | O | Publishing token reachable from pull request builds |
| 7 | RR-basecall-02 | O | The fix inserts calls that throw or print twice |
| 8 | RR-regions-01 | O | One wrapper region turns TWA0053 off for a file |
| 9 | RR-regions-02 | O | "No task number" does not match `task NNN` |
| 10 | RR-typestem-01 | O | Skip set misses neighbouring collection types |
| 11 | RR-typestem-02 | O | 16 copies of the opt-out attribute |
| 12 | RR-filerules-01 | O | `excluded_files` repeats `severity = none` and avoids the audit |
| 13 | RR-typestem-06 | O | Tests pass on snippets that do not compile |
| 14 | RR-packaging-05 | O | A suppression turns off the rule table check |
| 15 | RR-packaging-03 | O | No help links; seven hand-kept rule lists |
| 16 | RR-delivery-04 | O | Release checks written again, one of them weaker |
| 17 | RR-basecall-03 | O | List options tested with a separator that cannot arrive |
| 18 | RR-packaging-02 | O | The package does not pass its own rules |
| 19 | RR-regions-04 | V, constructed | The comment fix can join two lines |
| 20 | RR-packaging-08 | O | Readme names an SDK that cannot load the package |
| 21 | RR-packaging-12 | O | Five wrong statements in the overview documents |
| 22 | RR-filerules-06 | O | Guides give wrong ownership of `TWA` ids |
| 23 | RR-regions-05 | O | Dating matcher is a drifted copy of ganda's |
| 24 | RR-filerules-02 | O | `exclude_paths` has no user |
| 25 | RR-filerules-03 | O | Two exception lists, 13 of 25 entries without effect |
| 26 | RR-typestem-05 | O | Finished hot-path spike code |
| 27 | RR-packaging-07 | O | Leftovers of the markdown generator |
| 28 | RR-delivery-05 | O | Trace code copied into twelve repositories |
| 29 | RR-packaging-06 | O | Every project references Roslyn |
| 30 | RR-packaging-09 | O | Second TW0007 test path; tests listed by hand |
| 31 | RR-regions-09 | O | Tests switch on rules that are already on |
| 32 | RR-delivery-06 | O | Repeated dev CLI helpers and project list |
| 33 | RR-regions-06 | O | Comment-kind test exists twice |
| 34 | RR-typestem-03 | O | A dozen guards that cannot fire |
| 35 | RR-filerules-05 | O | Two path helpers call each other |
| 36 | RR-basecall-04 | O | Methods bound before the `override` check |
| 37 | RR-packaging-10 | O | Build settings that do nothing |
| 38 | RR-delivery-07 | O | Tooling settings that do nothing |
| 39 | RR-filerules-04 | O | Root config for rules that are not loaded |
| 40 | RR-delivery-08 | O | `telemetry.md` drift |
| 41 | RR-regions-07 | O | Comments on directive lines: intent not written down |
| 42 | RR-typestem-04 | O | Range variables and tuple names: intent not written down |
| 43 | RR-packaging-11 | V, constructed | Build fails outside a git checkout |

## Order that matters between findings

- **RR-filerules-01 and RR-filerules-02 before RR-filerules-03 and RR-filerules-05.** The first two delete code that the
  others would move.
- **RR-x-01 before the next change that widens a rule**, RR-regions-02 excepted, because TWA0054 already skips package
  files.
- **RR-typestem-01 before** the TWA0023 part of RR-packaging-02 and before backlog task 054.
- **RR-regions-01 and RR-regions-02 before** the comment cleanup in RR-packaging-02. They decide what counts as clean.
- **RR-packaging-03 before RR-packaging-12.** It removes some of the text the other would correct.
- **RR-typestem-05 before RR-packaging-06.** Without the spike, only A needs the Roslyn line that is now at the root.

## Decisions only the owner can make

| Finding | Question | Suggested answer |
|---------|----------|------------------|
| RR-x-01 | Should all five rules skip package files, or only TWA0004 and TWA0023? | All five |
| RR-basecall-02 | May a rule carry the names of framework methods? | Yes, a short list |
| RR-regions-01 | Does a Design region around code shelter the comments in it? | No |
| RR-regions-02 | Are task numbers allowed in Design regions? | Either answer works, but the text and the matcher must agree |
| RR-typestem-01 | Should every collection type be skipped? | Yes |
| RR-filerules-01 | Can `excluded_files` go? Policy B6 chose its separator, not whether it is needed | Yes |
| RR-filerules-03 | Why does TW0007 skip `*.razor.cs`? | Drop it unless there is a reason |
| RR-packaging-02 | Must A and F pass the rules they ship? | Yes, in steps |
| RR-typestem-05, RR-packaging-07 | How long does a spike stay? | Until its question is answered; keep the result, delete the code |

Status: complete
