# Disposition

Written by claude-opus-5-6 / 434a0a40-e330-4ade-979d-05b6ba9f9895. Snapshot 55e110f47. Path aliases are in
[scope.md](scope.md).

| Verdict | Count | IDs |
|---------|-------|-----|
| Accept | 40 | all rows below except the next four |
| Revise | 4 | RR-filerules-03, RR-filerules-04, RR-typestem-03, RR-packaging-07 |
| Reject | 0 | - |
| Escalate | 0 | - |
| Merged earlier, no verdict | 3 | RR-regions-03, RR-regions-08, RR-packaging-04 |

- **Double-check:** every one of the 44 findings has a host Verified receipt from a different model than its raiser.
  Verification gaps: none. Not double-checked: 0. Correction not confirmed: 0.
- **Round 2 wording:** RR-typestem-03 and RR-packaging-07 were revised again in round 2. That text is used as written. The
  two-round cap means nobody challenged it a third time.
- **Who decided:** this session wrote every row. It neither raised nor challenged any finding, but it is the same model
  (claude-opus-5-6) that raised all of them except RR-x-02. The independent check is the challenge, not this file.
- **What was read here:** both challenge rounds, and the source lines behind the four revisions, RR-basecall-01,
  RR-regions-04, RR-packaging-01, RR-packaging-07, RR-packaging-11, RR-delivery-01, RR-delivery-02, RR-delivery-03 and
  RR-x-01. The other rows rest on their receipts. Nothing was built or run.
- **Snapshot:** the source checkout is now at `14c65cd`. It has no difference from 55e110f47 outside `kanban/`.
- **Accept means the finding is true and worth a task.** Where the remedy needs an owner decision, the row names a question
  (Q1 to Q9, listed at the end). The task then waits on that answer; the finding does not.

## Revised findings

This text replaces the boundary text. Recommendations use it.

### RR-filerules-03

The two default exception lists hold 25 entries, and 13 have no effect: five can never match because the name does not end
in `.cs`, four differ from another entry only in case, and four are covered by a wider pattern. The same six suffixes
remain in each rule: `*.g.cs`, `*.generated.cs`, `*.designer.cs`, `*.razor.cs`, `*AssemblyInfo.cs` and
`*.AssemblyAttributes.cs`.

- **Fix:** keep one shared list of those six for both rules, with one table test run through both. Do not drop the
  `.g`, `.generated` and `.designer` suffixes from TW0007.
- **Owner:** whether TW0007 keeps `*.razor.cs` is a separate question (Q7).
- **Why the correction:** the boundary text called those three suffixes redundant in TW0007, because Roslyn already skips
  generated files. A consumer can turn that off with `generated_code = false`.
- **Dissent settled:** round 1 said Roslyn does not treat a `*.g.cs` name as generated. Round 2 corrected that: it does by
  default, but the setting overrides it. The remedy is the same.

### RR-filerules-04

Root `.editorconfig:277-281` has no effect. The only project that loads these analyzers is C, whose own `.editorconfig` sets
`root = true`. The TW0001 value is also cut at its first `;`, which leaves `*.g.cs`, a built-in default.
`TW0007.filename = global-usings.cs` repeats `DefaultFileName` (`A/global-usings-rule-analyzer.cs:34`).

- **Fix:** delete lines 277 to 281, whether or not A and F load the rules later. The boundary text wanted to keep line 281 in
  that case; that is dropped.

### RR-typestem-03

Several guards in `A/type-stem-identifier-analyzer.cs` cannot fire, because the action starts from source syntax. They
suggest exemptions the rule does not have.

- **Delete:** the `<` name checks, the implicit checks on parameters and locals, the indexer-accessor, event and setter
  checks (`:277-284`), the discard check for constructor parameters (`:162`, repeated at `:243`), and the helpers
  `IsCompilerGeneratedName` and `SetterValueParameterName` once nothing uses them.
- **Keep:** the partial-constructor set and `PartialDefinitionPart ??` (`:153-158`), until it is shown independently how
  `InstanceConstructors` lists a partial pair. Also keep the indexer check at `:262`, which does fire, and the implicit
  checks on fields and properties.
- **Tests first:** add setter, event and indexer cases. None exists today.
- **Impact, narrowed:** misleading exemption logic and repeated checks. No performance gain is claimed.
- **Overruled:** the raiser's claim that the set is dead rests on a probe that is not in the tree. Both challengers rejected
  it as proof.

### RR-packaging-07

PP and the roadmap describe work the package does not do. `spikes/partial-properties-csharp13/findings.md:34-59` still says an
XML documentation generator exists, and `documentation/developer/roadmap.md` holds only a heading.

- **Delete:** PP, the roadmap, and its link at `documentation/developer/overview.md:28-29`.
- **Optional:** `documentation/developer/conceptual/partial-properties-field-keyword.md`, which nothing links to and which
  says itself that the package does not use the feature, and `spikes/overview.md`, which is generic text.
- **Keep in place:** `spikes/analyzer-hot-paths/findings.md` and its results file. Four Design regions and
  `REF/analyzers/file-name-rule-analyzer.md:103` cite that folder. The boundary text wanted to move them; that is dropped.
- **Correction of fact:** PP is outside the solution, but it can still be built by itself.

## Verdicts

Challenge links are in [findings.md](findings.md). V is a Violation, O an Opportunity. "R1" is grok-4.7, "R2" is
gpt-6.3-astra. This session (opus-434a0a40) wrote every row.

| ID | Kind | Verdict | Rationale | Owner |
|----|------|---------|-----------|-------|
| RR-basecall-01 | V | Accept | R1 upheld. `A/override-calls-base-analyzer.cs:34` and architecture's `agent-id-reference-analyzer.cs:35` both say `TWA0055`; architecture still does today. The renumbering belongs in timewarp-architecture, not here | - |
| RR-basecall-02 | O | Accept | R1 upheld. The fix inserts the call (`F/override-calls-base-code-fix-provider.cs:98-101`) and its compile check cannot see a base that throws or prints twice | Q2 |
| RR-basecall-03 | O | Accept | R1 upheld the restated claim. Both splits accept a `;` that the compiler never delivers, and no test has a comma list. Split on `,` only; no shared reader | - |
| RR-basecall-04 | O | Accept | R1 upheld. `:67-68` binds before `:80-81` filters. Accepted as a deletion; the time saved is a hypothesis | - |
| RR-filerules-01 | O | Accept | R1 upheld. `severity = none` in a section does the same job and is counted by the audit | Q6 |
| RR-filerules-02 | O | Accept | R1 upheld. The glob engine exists for one key. "No consumer" is a text search of this machine's checkouts | - |
| RR-filerules-03 | O | Revise | R1 revised, R2 upheld the revision. Text above | Q7 |
| RR-filerules-04 | O | Revise | R1 revised, R2 upheld the revision. Text above | - |
| RR-filerules-05 | O | Accept | R1 upheld. The two helpers call each other (`source-path-matching.cs:41`, `source-file-ownership.cs:65`). No diagnostic changes | - |
| RR-filerules-06 | O | Accept | R1 upheld. The guide says `TWA*` ids do not belong to this package, which ships six of them. Drift: the document changes | - |
| RR-regions-01 | O | Accept | R1 upheld. The code does what its Design says, so this is a choice about the rule, not a bug. The count of 104 files was not recounted | Q3 |
| RR-regions-02 | O | Accept | R1 upheld. The description (`:66`) promises more than `CommentDating.Collect` matches. R1: "an owner decision, not a coding error". The count of 4,490 lines was not recounted | Q4 |
| RR-regions-04 | V, constructed | Accept | R1 upheld. `EndsWithNewLine` returns before the line break is put back, so removing a `///` after code joins two lines. No org file has this shape, so it is low priority | - |
| RR-regions-05 | O | Accept | R1 upheld with an example: ganda matches `(20260-122-031)`, this package does not. Correct the text here; the width check is a ganda change | - |
| RR-regions-06 | O | Accept | R1 upheld. F already links one analyzer file for the same reason, so link `context-region.cs` too | - |
| RR-regions-07 | O | Accept | R1 upheld. Evidence gap. Keep the behavior, write the reason in the Design region, add one test line | - |
| RR-regions-09 | O | Accept | R1 upheld. The switches enable rules that are on already, and would hide a change of that default. Do it with RR-packaging-09 | - |
| RR-typestem-01 | O | Accept | R1 upheld. `SortedSet` is missing beside `HashSet` for no stated reason. The count of 600 names was not recounted | Q5 |
| RR-typestem-02 | O | Accept | R1 upheld and named ten repositories with their own copy. Matching stays by simple name, so each copy compiles until it is deleted | - |
| RR-typestem-03 | O | Revise | R1 and R2 both revised. R2's text is used as written, above | - |
| RR-typestem-04 | O | Accept | R1 upheld. Evidence gap. Add both forms to the "Out" list; do not extend the rule | - |
| RR-typestem-05 | O | Accept | R1 upheld. Only the results are cited, never the code. Delete the code and project, keep both markdown files | Q9 |
| RR-typestem-06 | O | Accept | R1 upheld the restated claim. The driver never reads compile errors. How many snippets need the exception is unknown | - |
| RR-packaging-01 | V | Accept | R1 upheld from the beta.23 nuspec and the 404 page. `source/Directory.Build.props` has no `Description` | - |
| RR-packaging-02 | O | Accept | R1 upheld. Evidence gap: nothing says whether this repository is exempt from its own rules. The report counts were not rerun | Q8 |
| RR-packaging-03 | O | Accept | R1 upheld. No descriptor sets `helpLinkUri`, and the rule list is repeated by hand | - |
| RR-packaging-05 | O | Accept | R1 upheld. `RS2001` in `NoWarn` turns off the check of the release table. Leave `NU5128` | - |
| RR-packaging-06 | O | Accept | R1 upheld. The root file gives every project Roslyn, and A then corrects for it | - |
| RR-packaging-07 | O | Revise | R1 and R2 both revised. R2's text is used as written, above | Q9 |
| RR-packaging-08 | O | Accept | R1 upheld. Roslyn 5.12 is pinned and the readme names no SDK patch. The exact minimum SDK has to be looked up in the task | - |
| RR-packaging-09 | O | Accept | R1 upheld. TW0007 has a second test path, and a test left off its list never runs | - |
| RR-packaging-10 | O | Accept | R1 upheld each row, among them `when-multiline`, which should be `when_multiline` | - |
| RR-packaging-11 | V, constructed | Accept | R1 upheld. The task returns `unknown` outside git, and `Directory.Build.props:81-83` rejects it. Use R1's condition, which keeps the failure for a real hash. Low priority | - |
| RR-packaging-12 | O | Accept | R1 upheld the five statements. The part added in synthesis is not accepted; see below | - |
| RR-delivery-01 | O | Accept | R1 upheld. `id-token: write` covers the only job, for every event, and that job runs code from the branch. Whether nuget.org would accept such a token was not checked | - |
| RR-delivery-02 | V | Accept | R1 upheld against the pinned release guard. The filter omits `.editorconfig`, `BannedSymbols.txt`, the `.slnx`, the packed readme and logo, and others. The one missing run cited was not queried again | - |
| RR-delivery-03 | V | Accept | R1 upheld. `CleanAsync` sets no configuration, `BuildAsync` sets Release. Delete the option; `dev clean` does the job | - |
| RR-delivery-04 | O | Accept | R1 upheld. Three checks repeat the DevCli package, and the NuGet one continues when the lookup is inconclusive | - |
| RR-delivery-05 | O | Accept | R1 upheld. The code writes the private field `Activity._spanId` with no test. The shared fix belongs in Nuru | - |
| RR-delivery-06 | O | Accept | R1 upheld. Repeated helpers, and a hand-kept test project list | - |
| RR-delivery-07 | O | Accept | R1 upheld from the configuration. The dev CLI was not rebuilt without the suppressions, so the task has to | - |
| RR-delivery-08 | O | Accept | R1 upheld. Drift: `telemetry.md` changes | - |
| RR-x-01 | O | Accept | R1 upheld. `T/package-scope-matrix-tests.cs` pins five rules as reporting on package files. Its Design calls TWA0004 an open evidence gap, so this is a scope choice, not a Violation | Q1 |
| RR-x-02 | O | Accept | R2's model upheld it in round 1. `readme.md:9` links the license badge to `/issues`; line 151 has the right target. Raised by grok-4.7 | - |

### One disagreement settled: `readme.md:21`

Synthesis asked RR-packaging-12 to add that `ganda repo fix` also applies the fixes. R1 disagreed: "`ganda repo fix` applying
them as well does not make that sentence false." R1 is right, so that part is dropped. The original point on the same line
stays: the TWA0055 fix also awaits a call that is already there, not only inserts one.

## Questions left to the owner

No debate or ballot is opened. Each question has a suggested answer, and only the named work waits.

| # | Finding | Question | Suggested answer |
|---|---------|----------|------------------|
| Q1 | RR-x-01 | Should all five rules skip NuGet package files, or only TWA0004 and TWA0023, where a consumer was actually blocked? | All five |
| Q2 | RR-basecall-02 | May TWA0055 carry a short built-in list of framework methods whose base must not be called? | Yes, only methods that two repositories already exempt |
| Q3 | RR-regions-01 | Does a Design region wrapped around code shelter the comments inside that code? | No |
| Q4 | RR-regions-02 | Are task numbers allowed in comments inside the three regions? | Either, but the text and the matcher must agree, here and in ganda |
| Q5 | RR-typestem-01 | Should TWA0023 skip every collection type? | Yes |
| Q6 | RR-filerules-01 | Can the `excluded_files` option be deleted? Policy B6 chose its separator, not whether it is needed | Yes |
| Q7 | RR-filerules-03 | Is there a reason for TW0007 to skip `*.razor.cs`? | Drop it unless there is one |
| Q8 | RR-packaging-02 | Must A and F pass the rules they ship? | Yes, in steps, after Q3, Q4 and Q5 |
| Q9 | RR-typestem-05, RR-packaging-07 | Is a spike's code deleted once its question is answered? | Yes; keep the results |

Status: complete
