# Synthesis — 8c07230

gpt-6.3-astra / 137d67b1-4221-459e-8e27-5d84732b91f2. The owner identifier in the immutable scope snapshot was an unexpanded placeholder. This is the session that took that snapshot. A = `source/timewarp-source-generators/`, F = `source/timewarp-source-generators-code-fixes/`, T = `tests/timewarp-source-generators-analyzer-tests/`, C = `tests/timewarp-source-generators-test-console/`, D = `tools/dev-cli/`, P = `spikes/partial-properties-csharp13/partial-property-test/`. All paths relative to repository root.

## Prior conversation → durable IDs

The earlier 14 ranked items on the same tree are mapped below, in order. This is not the older Fable checklist in the host. Historical scratch observations on task 055 are corroboration only. Cross-boundary claims below were traced again in this session.

| Earlier # | Topic | IDs |
|---|---|---|
| 1 | Unsafe fixes | RR-x-01, RR-base-02 |
| 2 | False-clean tests | RR-x-02 |
| 3 | Parameter sites | RR-x-03, RR-stem-02 |
| 4 | Globs | RR-files-01 |
| 5 | Configured awaitables | RR-x-04 |
| 6 | Opt-outs | RR-base-01, RR-stem-01 |
| 7 | Marker binding | RR-x-05 |
| 8 | False-green workflow | RR-x-06, RR-x-07, RR-pipeline-03, RR-pipeline-04 |
| 9 | Metadata | RR-pipeline-01 |
| 10 | Pack graph | RR-x-08 |
| 11 | File policy and repeated work | RR-files-03, RR-comments-02, RR-x-09 |
| 12 | Regions | RR-x-10, RR-comments-03, RR-comments-01 |
| 13 | Obsolete build paths | RR-pipeline-03, RR-x-11 |
| 14 | Docs | RR-x-12 |

## Consolidation and source checks

- RR-stem-01 → RR-base-01. Both reasoned attributes use the same suffix shortcut (A/type-stem-identifier-analyzer.cs:62–64,280–301; A/override-calls-base-analyzer.cs:17–19,110–131). Preserve both negative cases, no required namespace or new assembly reference.
- RR-harness-01 → RR-files-01. Preserve literal parentheses and unmatched bracket examples. Escape basename globs without silently acquiring directory, question mark or comma semantics from SourceFileOwnership:68–116.
- RR-harness-02 → RR-files-03. Relative obj/ adds evidence to bin vs goldens differences. Centralize common mechanics, not an undocumented universal policy. RR-files-02 also affects TWA0053/54 via A/comment-region-analyzer.cs:86. Ownership for package content is separate from file complexity (A/purpose-region-analyzer.cs:5–13).
- RR-pipeline-02 → RR-files-04. The console can fail to compile or throw. C/program.cs:6–13 checks no expected diagnostic. A positive generator test matters more than assertions on sample strings.
- RR-base-03: A/override-calls-base-analyzer.cs:80 runs **before** line 81. The ToString fixture reaches the object guard even if the return filter would give the same result. RR-base-02: arrow trivia is also lost at F/override-calls-base-code-fix-provider.cs:254–273. A rewrite is not required just to preserve trivia.
- RR-comments-01: explicit size fixture T/comment-region-analyzer-tests.cs:293–310 and Design A/comment-dating.cs:9–13 support the current heuristic. No inferred requirement for nonempty Purpose or prohibiting regions around classes. RR-comments-04: A/purpose-region-analyzer.cs:9–10 names Roslyn, not the driver.
- RR-pipeline-01: cached TimeWarp.Build.Tasks 2.0.1-beta.3/build/TimeWarp.Build.Tasks.props:11–42 emits CommitDate from CommitDate, not LastCommitDate. RR-pipeline-04 concerns explicit CLI input; dispatch uses choices (.github/workflows/workflow.yml:28–35). RR-stem-04 concerns same-name members, not every interface member (line 256).
- No build cycle or unsupported direction discovered. Keep separate IDE and compiler assemblies. No repeated transition system or code-generation scheme is needed for the observed cases; small typed inputs, shared predicates and explicit fixtures suffice.

## Preliminary impact order (not a task list)

1. RR-x-01 — TWA0055 can introduce compiler errors
2. RR-x-02 — Diagnostic filtering hides analyzer failures
3. RR-x-03 — TWA0023 parameter dispatch misclassifies declarations
4. RR-files-01 — Exclusion globs interpreted as regex
5. RR-x-05 — Marker source binds relative framework names
6. RR-x-06 — Probe reports success on failed login
7. RR-base-01 — Suffix bypasses TWA0055
8. RR-files-02 — Checkout ancestors mistaken for output
9. RR-x-10 — Valid spaced region directives are missed
10. RR-pipeline-01 — Mismatched metadata properties
11. RR-comments-01 — Size literals count as dates
12. RR-base-02 — Text edits lose comments and indentation
13. RR-x-04 — Discarded ConfigureAwait chain passes TWA0055
14. RR-files-04 — TW0001 lacks positive assertions
15. RR-pipeline-03 — Obsolete pack and sample entry points
16. RR-pipeline-04 — Invalid mode selects PR
17. RR-x-07 — Publish messages overstate the result
18. RR-x-08 — Roslyn dependency escapes analyzer-only pack
19. RR-files-03 — Duplicate path predicates
20. RR-comments-02 — Evidence gap: TWA0004 ownership
21. RR-harness-03 — Test config has one scope
22. RR-stem-02 — Untested parameter and local sites
23. RR-comments-03 — Duplicated trivia and directive facts
24. RR-x-11 — Unused packaging props and duplicate paths
25. RR-x-09 — File decisions repeated on hot paths
26. RR-stem-04 — Repeated interface checks
27. RR-base-03 — Redundant object-chain guard
28. RR-comments-04 — Generated filename isolation
29. RR-stem-03 — Evidence gap: operator parameters
30. RR-x-12 — Documentation drift: output, defaults, entry points and performance

## Additional evidence across boundaries

## RR-x-01

**Violation**: TWA0055 can introduce compiler errors

- Location: F/override-calls-base-code-fix-provider.cs:65–75,103–144,158–184; T/override-calls-base-code-fix-tests.cs:300–306
- Trigger: Apply to override void M(ref readonly int x) {} or to an async Task override with lock (gate) { base.M(); } and an await later.
- Impact: The argument becomes ref readonly x (CS1525); inserting await inside lock is illegal (CS1996). The shape check compares output and TWA0055, not compiler errors.
- Fix: Forward ref readonly as in; withhold the action where any required edit cannot be legal, without inserting another invocation.
- Recurrence: Compile valid before/after fixtures; assert no offered action in a lock and no extra call.

## RR-x-02

**Violation**: Diagnostic filtering hides analyzer failures

- Location: T/analyzer-test-driver.cs:49–55,168–175; A/global-usings-rule-analyzer.cs:162–168
- Trigger: An analyzer throws, e.g. TW0007 processing legacy(*.cs, and Roslyn returns AD0001.
- Impact: Both return paths discard that ID. A negative test can pass even though the analyzer never completed.
- Fix: Check analyzer failures before filtering, in a single shared helper.
- Recurrence: Use an intentionally throwing analyzer; ensure both general and TW0007 paths fail loud.

## RR-x-03

**Violation**: TWA0023 parameter dispatch misclassifies declarations

- Location: A/type-stem-identifier-analyzer.cs:13–28,102–108,142–151,219–245
- Trigger: Extension this HttpClient c is not the implicit instance parameter. Parameter symbol registration misses anonymous and local function parameters; partial declarations may run twice (055:25–42, prior reproductions).
- Impact: Receiver noise and missed lambda checks contradict Design. Local functions, extension blocks and partial counts need explicit coverage before automated renaming.
- Fix: Give each parameter syntax one owner. Classify receiver syntax/ordinal explicitly and choose the canonical partial declaration; preserve interface and discard exemptions.
- Recurrence: Count diagnostics and assert spans on each shape, including record positional parameters, two-part methods and receivers.

## RR-x-04

**Opportunity**: Discarded ConfigureAwait chain passes TWA0055

- Location: A/override-calls-base-analyzer.cs:10–13,169–207; F/override-calls-base-code-fix-provider.cs:103–116,146–211
- Trigger: An async override calls base.M().ConfigureAwait(false); as a statement.
- Impact: The inner invocation has a member-access parent, so it counts even though the awaitable is discarded. The narrow bare-call Design does not specify chains. Changing only the analyzer would let the fixer insert a duplicate call.
- Fix: Recognize the bound framework ConfigureAwait on the tracked result in both components, or decline the unsafe fix. Do not unwrap arbitrary methods.
- Recurrence: Pair positive discard and negative awaited, returned and intentionally assigned fixtures with one-call assertions.

## RR-x-05

**Violation**: Marker source binds relative framework names

- Location: A/omits-base-call-attribute-generator.cs:19–35; T/omits-base-call-attribute-generator-tests.cs:80–110
- Trigger: Consumer defines namespace TimeWarp.System or TimeWarp.SourceGenerators.Microsoft.
- Impact: The generated namespace resolves those names first, so the marker can fail to bind and break the compilation.
- Fix: Qualify framework references with global:: in emitted code.
- Recurrence: Compile emitted marker alongside shadow namespaces and preserve the friend-assembly pair.

## RR-x-06

**Violation**: Probe reports success on failed login

- Location: .github/workflows/workflow.yml:56–69,75–84
- Trigger: Manual probe; login step fails under continue-on-error.
- Impact: The next step still prints OK and the pipeline is skipped; a green probe is not evidence of success.
- Fix: Limit continuation to release fallback, or check the login step outcome explicitly and fail a bad probe.
- Recurrence: Cover failed and successful probe and release fallback as separate cases.

## RR-x-07

**Opportunity**: Publish messages overstate the result

- Location: D/endpoints/workflow-command.cs:207–229,246–266
- Trigger: A search yields null or push skips a duplicate with exit zero.
- Impact: Neither branch proves a new version was published. No assumption that every null is a transport failure.
- Fix: Use neutral messages for inconclusive search and idempotent push, or distinguish the outcomes if available.
- Recurrence: Stub null, found, duplicate and failure outcomes.

## RR-x-08

**Opportunity**: Roslyn dependency escapes analyzer-only pack

- Location: Directory.Build.props:81; A/timewarp-source-generators.csproj:21–51; cached timewarp.sourcegenerators.nuspec:15–20
- Trigger: Pack with the inherited public CSharp reference. Published beta.22 lists Microsoft.CodeAnalysis.CSharp 5.12.0 while shipping no lib asset.
- Impact: An analyzer-only install carries a compiler dependency in its restore graph. This is not a public-signature leak or proof of a consumer conflict.
- Fix: Mark CSharp private for the packable analyzer project. Keep host Workspaces separate.
- Recurrence: Inspect packed nuspec, both analyzer DLLs and props, and assert no public compiler dependency.

## RR-x-09

**Opportunity**: File decisions repeated on hot paths

- Location: A/global-usings-rule-analyzer.cs:56–90; A/file-name-rule-analyzer.cs:44–60
- Trigger: Many ordinary using directives in a file, or a compilation change.
- Impact: TW0007 re-reads tree configuration and exceptions per import. TW0001 enumerates compilation trees upstream of incremental caching. Actual time and downstream reruns are unmeasured.
- Fix: Hoist shared work per tree. Compare a syntax-tree analyzer for diagnostic-only TW0001 only if warranted; preserve generated-input and severity behavior.
- Recurrence: Measure invocation counts and elapsed allocations on import-heavy files and a single-tree edit before changing registration.

## RR-x-10

**Violation**: Valid spaced region directives are missed

- Location: A/purpose-region-analyzer.cs:52–75; A/comment-region-analyzer.cs:91–111,153–159
- Trigger: Use # region Purpose, with a comment, followed by #endregion and an active class.
- Impact: Roslyn supplies a region directive but both literal #region searches miss the name. TWA0004 and TWA0053 can both report.
- Fix: Read the preprocessor message relative to the region keyword token once in A.
- Recurrence: Use paired normal, spaced, tabbed and nested directives in both suites.

## RR-x-11

**Opportunity**: Unused packaging props and duplicate paths

- Location: D/source/Directory.Build.props:5–19; Directory.Build.props:3–13; msbuild/repository.props:3–14
- Trigger: Root props import and then replace path values. The nested CLI props advertise beta.1 without a child project.
- Impact: Several definitions can diverge; the imported path spelling includes ../ so deletion without normalization may change comparisons.
- Fix: Drop unused metadata after checking imports and keep one normalized root definition.
- Recurrence: Compare evaluated paths for root, dev and standalone imports.

## RR-x-12

**Opportunity**: Documentation drift: output, defaults, entry points and performance

- Location: documentation/developer/reference/overview.md:16; documentation/developer/reference/source-generators/overview.md:3; documentation/developer/how-to-guides/overview.md:19; readme.md:4,110; documentation/developer/reference/analyzers/file-name-rule-analyzer.md:85–88
- Trigger: Follow the reference or README for the current package.
- Impact: No-source claim conflicts with marker generation; off-by-default conflicts with enabled descriptors. Badge points at release-build.yml, samples are absent, and incremental registration alone guarantees neither changed-files-only work nor low build cost.
- Fix: Correct these outputs from A/omits-base-call-attribute-generator.cs:19–45, A/comment-region-analyzer.cs:38–60, workflow.yml and actual fixtures. Drop unsupported performance claims.
- Recurrence: Check links and compare descriptor defaults and emitted files in documentation validation.

Status: complete
