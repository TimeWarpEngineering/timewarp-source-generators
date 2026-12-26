# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: a4df2aa307f38e35329d856781dfcd7c5c5441b6..a6068bc47835692a3e7e7a61bef1cfe6541a28dd
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: Directory.Build.props:75

Opportunity (deletion). The added `And '$(CommitHash)' != 'unknown'` has no effect, in a task that deletes settings with no effect. Trigger (produced): the repo pins TimeWarp.Build.Tasks 2.0.1-beta.5 (commit 43709fe, already an ancestor of this branch). Its GitMetadataTask logs warning TWBT0002 and leaves CommitHash and CommitDate empty when git fails; its readme line 91 says so, and the assembly has no `unknown` literal. Upstream task 037 made that change. The card describes snapshot 55e110f47, which pinned beta.4, and its constraint says to check that each place still looks as described before changing it. Targeted check, run because I suspected the condition was dead: on a `git archive` copy outside git, `CI=true dotnet msbuild source/timewarp-source-generators-code-fixes/timewarp-source-generators-code-fixes.csproj -restore "-t:TimeWarpSetGitMetadata;VerifyCommitDateMetadata"` returned an empty CommitHash and exited 0. With the new condition removed, the same two targets also exited 0. The recorded validation passed only because it injected `-p:CommitHash=unknown`, a value the task no longer returns. Impact: a dead condition suggests a sentinel value that no longer exists, and the Results claim that builds without git metadata now accept the unknown hash is wrong. Fix: restore the condition to `'$(CommitHash)' != '' And $(_CommitDateAttributeCount) != 1`. In work.md, replace the unknown-hash sentence in Results and the `CommitHash=unknown` validation bullet with a note that beta.5 already resolved RR-packaging-11. Recurrence: none needed once the condition is deleted; the existing empty-hash test covers this case.

## Reviewer notes

Reviewed the full product diff, the resulting props, project, editorconfig, gitignore and dev CLI files, the recorded Results and validation, and the CI workflow.

Roslyn references: Microsoft.CodeAnalysis.CSharp and Microsoft.CodeAnalysis.Analyzers now sit in source/Directory.Build.props with PrivateAssets=all. Only the analyzer, the code-fix project and the analyzer tests use Roslyn, and the tests get it through CSharp.Workspaces. VerifyAnalyzerPackage still rejects any declared package dependency. The banned-API analyzer stays at the root.

Repeated settings: the values deleted from source/Directory.Build.props, the project files and the dev CLI props are still set by the root props or msbuild/repository.props.

Other deletions: the gitignore rows match the lines the card names, and *.binlog and *.bkp are kept. The audit baseline shrinks in step with the removed suppressions. The dotnet-coverage manifest entry has rollForward true, so removing DOTNET_ROLL_FORWARD is reasonable; CI still has to confirm it on its own runtimes.

CommitDate check: the new `unknown` condition is dead with the pinned Build.Tasks version, which is M1.

Record: the build, self-install, coverage smoke run and audit are recorded as passing. The full test run is recorded as left to CI, which is what the host's implement prompt requires, so it is not a finding. The restatement matches the task.
