# pipeline — independent boundary review

Reviewer: claude-sonnet-5-5 / 94d234c3-c455-4ef1-94d7-c7d8edc9e8bb. Read-only, 8c07230. See [scope](../../scope.md) for path aliases and [architecture](../../architecture.md) for edges. These are claims before synthesis and challenge.

## RR-pipeline-01

**Violation**: the CommitDate metadata is never populated, and it duplicates a package

- Location: Directory.Build.props:57-73 (the $(LastCommitDate) read is at line 70). Related: convert-timestamp.ps1:21-31 and Directory.Build.props:88.
- Trigger: Any project build. The target writes the pwsh output to CommitDate (line 65) but reads $(LastCommitDate) (line 70). A repo grep finds no definition of LastCommitDate outside this file. I
  did not read the TimeWarp.Build.Tasks package, so it could define it.
- Impact: If nothing defines it, every assembly gets AssemblyMetadata("CommitDate",""). The target also runs git and pwsh through Exec for every project. A source tarball with no git, or a machine
  with no pwsh, fails the build. TimeWarp.Build.Tasks is already referenced repo-wide for the same git metadata (line 88), so the ownership is duplicated.
- Fix: Delete the target and convert-timestamp.ps1 and let TimeWarp.Build.Tasks own the metadata. Otherwise rename the property so the value is actually used.
- Recurrence: A T-project test that reads the CommitDate metadata and asserts it is non-empty. A ganda repo audit check that every MSBuild property read is defined.

## RR-pipeline-02

**Opportunity**: a smoke console is run as a test and can never fail

- Location: tests/timewarp-source-generators-test-console/program.cs:6-13, run from tools/dev-cli/endpoints/test-command.cs:28-32 and :84-92.
- Trigger: The console only prints, with no assertion and no return code. TestCommand treats a zero exit code as pass, so the workflow's Test step is always green for this project, even wrapped in
  coverage.
- Impact: The "tests passed" outcome covers C only by whether it compiles. T holds the real assertions (program.cs:58 returns 1 on failure). Coverage output for C gives false confidence.
- Fix: Either assert the expected GetTestMessage and ActionName strings and return 1 on mismatch, or fold C into T as fixtures and remove it from TestProjectRelativePaths.
- Recurrence: An audit check or convention that every project in TestProjectRelativePaths has a failing path. A repo-wide return of a non-zero code on mismatch.

## RR-pipeline-03

**Opportunity**: dead build entry points

- Location: build-nugets.ps1:18-27 and tools/dev-cli/endpoints/verify-samples-command.cs:24-26.
- Trigger: Both entry points ran after .github/workflows/workflow.yml:85,87 and workflow-command.cs took over build and publish.
- build-nugets.ps1 packs to source/.../bin/Packages. The real path is artifacts/packages via GeneratePackageOnBuild (source/Directory.Build.props:25, Directory.Build.props:18). It then runs pack
--no-build on top of that.
- verify-samples has a TODO and prints "Samples verified successfully!". No samples directory exists.
- Impact: There are two pack outputs for one package, and the stale one is never published. verify-samples reports success with nothing checked.
- Fix: Delete both files.
- Recurrence: An audit check that no committed script is unreferenced by workflows or dev.cs.

## RR-pipeline-04

**Opportunity**: an unknown --mode silently becomes a PR run

- Location: tools/dev-cli/endpoints/workflow-command.cs:100-105, and CiMode at :271-276.
- Trigger: dev workflow --mode releas, or any other typo. The _ => CiMode.Pr arm builds and tests, exits 0, and publishes nothing.
- Impact: A manual release dispatch can report success without having published.
- Fix: Make Mode a CiMode? option so Nuru rejects invalid values, or throw on an unknown value.
- Recurrence: The closed enum itself. A Nuru analyzer rejects free-text values there.

## Coverage


Examined in full (9):
- .github/workflows/workflow.yml
- tools/dev-cli/dev.cs
- tools/dev-cli/endpoints/workflow-command.cs
- tools/dev-cli/endpoints/build-command.cs
- tools/dev-cli/endpoints/test-command.cs
- tools/dev-cli/endpoints/verify-samples-command.cs
- Directory.Build.props
- source/Directory.Build.props
- msbuild/repository.props

Also examined in full: .timewarp/dev.jsonc, build-nugets.ps1, convert-timestamp.ps1, source/timewarp-source-generators/timewarp-source-generators.csproj,
tests/timewarp-source-generators-test-console/program.cs, tests/timewarp-source-generators-analyzer-tests/program.cs.

Read as policy and background: grok/skills/tw-review-standards/SKILL.md and the inventory.md and architecture.md files for task 055.

Sampled by grep only: the repo for LastCommitDate, CommitDate, convert-timestamp, build-nugets and verify-samples, with kanban/, documentation/ and .git excluded.

Skipped:
- Directory.Packages.props, .config/dotnet-tools.json, .timewarp/suppression-baseline.json, tools/dev-cli/Directory.Build.props, tools/dev-cli/source/Directory.Build.props,
  tools/dev-cli/endpoints/incoming-trace-context.cs, tools/dev-cli/global-usings.cs: the inventory covers them and nothing in scope pointed at them.
- The partial-property-test spike (P): outside the build and CI outcome scope.
- TimeWarp.Build.Tasks, TimeWarp.Nuru.DevCli and PullRequestBuildClassifier internals: external packages. This is why finding 1 is conditional on LastCommitDate.

Not checked: I did not verify that dev CLI exit codes propagate through Environment.ExitCode to the process, because Nuru's behavior is outside this scope. I ran no builds or tests.

Status: complete
