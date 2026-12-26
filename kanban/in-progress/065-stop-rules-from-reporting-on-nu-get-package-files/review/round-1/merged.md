# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 520f73977189b2c3ff1a46396ac55f61314c274b..eec76acc4a9fc370a71cbf1f9c5a1dffaac132c7
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/reference/analyzers/file-name-rule-analyzer.md:99

Opportunity (documentation drift). This change makes two reference pages false. file-name-rule-analyzer.md:99 says 'Files that a NuGet package compiles in are reported like the project's own files. TW0001 has no package-ownership rule.' global-usings-rule-analyzer.md:60 ends with the same first sentence for TW0007. Trigger (produced): anyone reading either page after this merges. Impact: a consumer adds exclusions for package files that the rules already skip. Fix: replace both sentences with the new behaviour: files under the NuGet package root, and files outside both the project directory and $(RepositoryRoot) when both are known, are not reported. Add the same line to the 'Not reported' list in purpose-region-analyzer.md, and to the TWA0023 and TWA0055 pages where they list what is skipped. Also update two comments that tie these properties to TWA0038 only: build/TimeWarp.SourceGenerators.props:3-7 and timewarp-source-generators.csproj:36. Recurrence: the matrix test pins the behaviour; no check compares the pages with it.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/releases.md:3

Opportunity. The release notes do not mention this consumer-visible change. The project version is 1.0.0-beta.24, the latest tag is v1.0.0-beta.23, and releases.md starts at beta.23. Task 040 made the same change for TWA0038 and recorded it in releases.md. Trigger (produced): a repository that added exclusions to get past these warnings, such as the blocked Flexbox and Mediator refreshes, updates to beta.24. Impact: it is not told that the exclusions can go. Fix: add a '## 1.0.0-beta.24' section saying that TWA0004, TWA0023, TWA0055, TW0001 and TW0007 now skip NuGet package files and files outside both known roots, and that each rule's output folder list is unchanged. Recurrence: no existing check covers this.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: tests/timewarp-source-generators-analyzer-tests/package-scope-matrix-tests.cs:27

Opportunity (deletion). After the flip, PackageReports is false in all eight rows, so the '[package, owned]' branch at line 85 can never run. Trigger (produced): the current row table. Impact: the column suggests that a rule may still choose to report package files, which contradicts the single rule now stated in the SourceFileOwnership Design region. Fix: delete the PackageReports member and its argument in each row, and expect only the owned path. Recurrence: without the column, a row cannot opt back in to package reports.

## Reviewer summary

I reviewed eec76acc against master for task 065. The code change is correct. TWA0004, TWA0023, TWA0055, TW0001 and TW0007 now skip NuGet package files and files outside both known roots. Each check runs just before the report, and each rule keeps its own output folder list. The five matrix rows are flipped, and the SourceFileOwnership Design region states the rule once. The implementer's restatement matches the task, so there is no misread to record.

Three findings are open, none of them bugs. M1: two reference pages still say package files are reported, and two packaging comments are out of date. M2: the release notes do not mention the new behaviour. M3: the matrix test still has a PackageReports column that is now false in every row.

I ran no build, test or audit. The recorded results cover the change: the build is clean, all 165 analyzer cases passed, and the audit had zero failures and four warnings. The one-line BannedSymbols.txt edit corrects a skill name; work.md does not explain it, and I raised no finding on it. The branch was 6 commits behind master; the difference I saw there was kanban files only. I added a round 1 review note to the Results in work.md.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
