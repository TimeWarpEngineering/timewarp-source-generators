# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 520f73977189b2c3ff1a46396ac55f61314c274b..eec76acc4a9fc370a71cbf1f9c5a1dffaac132c7
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/reference/analyzers/file-name-rule-analyzer.md:99

Opportunity (documentation drift). This change makes two reference pages false. file-name-rule-analyzer.md:99 says 'Files that a NuGet package compiles in are reported like the project's own files. TW0001 has no package-ownership rule.' global-usings-rule-analyzer.md:60 ends with the same first sentence for TW0007. Trigger (produced): anyone reading either page after this merges. Impact: a consumer adds exclusions for package files that the rules already skip. Fix: replace both sentences with the new behaviour: files under the NuGet package root, and files outside both the project directory and $(RepositoryRoot) when both are known, are not reported. Add the same line to the 'Not reported' list in purpose-region-analyzer.md, and to the TWA0023 and TWA0055 pages where they list what is skipped. Also update two comments that tie these properties to TWA0038 only: build/TimeWarp.SourceGenerators.props:3-7 and timewarp-source-generators.csproj:36. Recurrence: the matrix test pins the behaviour; no check compares the pages with it.

### M2 — Severity: suggestion — Status: open

- Location: documentation/releases.md:3

Opportunity. The release notes do not mention this consumer-visible change. The project version is 1.0.0-beta.24, the latest tag is v1.0.0-beta.23, and releases.md starts at beta.23. Task 040 made the same change for TWA0038 and recorded it in releases.md. Trigger (produced): a repository that added exclusions to get past these warnings, such as the blocked Flexbox and Mediator refreshes, updates to beta.24. Impact: it is not told that the exclusions can go. Fix: add a '## 1.0.0-beta.24' section saying that TWA0004, TWA0023, TWA0055, TW0001 and TW0007 now skip NuGet package files and files outside both known roots, and that each rule's output folder list is unchanged. Recurrence: no existing check covers this.

### M3 — Severity: nit — Status: open

- Location: tests/timewarp-source-generators-analyzer-tests/package-scope-matrix-tests.cs:27

Opportunity (deletion). After the flip, PackageReports is false in all eight rows, so the '[package, owned]' branch at line 85 can never run. Trigger (produced): the current row table. Impact: the column suggests that a rule may still choose to report package files, which contradicts the single rule now stated in the SourceFileOwnership Design region. Fix: delete the PackageReports member and its argument in each row, and expect only the owned path. Recurrence: without the column, a row cannot opt back in to package reports.

## Reviewer notes

I read the full diff, the shared ownership and path helpers, the changed parts of the five analyzers, the matrix test, the reference pages, the release notes and the task record.

Correctness: IsOwned keeps its behaviour, because IsExternal is the same package and outside-roots test moved into one method. All TWA0023 reports pass through AnalyzeIdentifier, which now checks the tree of the reported location. TWA0004 and TWA0055 check just before reporting. TW0001 and TW0007 reuse the roots they already read, and their output folder skip still runs first with its own list. Relative paths and missing keys still degrade as the Design region describes.

Tests: each matrix row runs the same violation in a package file and an owned file, so a silent rule cannot pass. The flipped rows follow Steven's recorded decision and do not weaken a check. The outside-roots branch has direct tests only through TWA0038, but all the rules share that code, so I raised no finding.

Record: Results and How to validate cover the change, and the restatement matches the task.

Conclusion: no bugs. Two suggestions and one nit are open, covering stale documentation, a missing release note and an unused test column.
