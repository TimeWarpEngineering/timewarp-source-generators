# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-source-generators
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-source-generators/master (branch master)
- Host task: 062 (kanban/to-do/062-repository-review-of-timewarp-source-generators)

## Snapshot identity

- Reviewed revision: 55e110f4739448de89f2b7f5b85f451002b3d6d3
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/062-repository-review-of-timewarp-source-generators
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-source-generators/task-062-repository-review-of-timewarp-source-generators at 334e7701bc48efee4aad5b4690a59b123617129b

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Working tree at inventory

- The source checkout was clean: `git status --porcelain` was empty and it had no untracked files.
  No finding can rest on an uncommitted file.
- Its HEAD was `334e770`, two commits after the reviewed revision (`7d9aa2a`, `334e770`, both
  "land kanban 062"). They change only the excluded host folder:
  `git diff --name-only 55e110f4 -- . ':(exclude)<host>'` printed nothing. The reviewed content is unchanged.

## Path aliases

Used in every file of this workspace. All are relative to the source checkout.

| Alias | Path |
|-------|------|
| A | `source/timewarp-source-generators/` (analyzers and generators) |
| F | `source/timewarp-source-generators-code-fixes/` (IDE code fixes) |
| T | `tests/timewarp-source-generators-analyzer-tests/` |
| C | `tests/timewarp-source-generators-test-console/` (smoke console) |
| DT | `tests/timewarp-source-generators-dev-cli-tests/` |
| D | `tools/dev-cli/` |
| HP | `spikes/analyzer-hot-paths/` |
| PP | `spikes/partial-properties-csharp13/` |
| REF | `documentation/developer/reference/` |

## Boundaries

Six boundaries in risk order: shipped behavior that edits or fails consumer code first. Each of the
152 tracked files outside `kanban/` has exactly one owner. The slugs differ from the ones task 055's
review used (`base`, `stem`, `files`, `comments`, `harness`, `pipeline`), because code and Design
regions still cite 055 ids such as `RR-stem-04`. `RR-x-NN` exists in both reviews; write
"055 RR-x-07" for the older one.

| # | Slug | Files | Owns |
|---|------|-------|------|
| 1 | `basecall` | 13 | TWA0055 end to end: `A/override-calls-base-analyzer.cs`, `A/override-calls-base-shape.cs`, `A/omits-base-call-attribute-generator.cs` and the source it emits, `F/override-calls-base-code-fix-provider.cs`; `T/override-*`, `T/omits-*`; `REF/analyzers/override-calls-base-analyzer.md`, `REF/source-generators/` |
| 2 | `filerules` | 27 | TW0001, TW0007, TWA0038 and the shared path code: `A/file-name-rule-analyzer.cs`, `A/global-usings-rule-analyzer.cs`, `A/file-length-analyzer.cs`, `A/source-file-ownership.cs`, `A/source-path-matching.cs`, `A/build/TimeWarp.SourceGenerators.props`; `T/file-*`, `T/global-usings-rule-analyzer-tests.cs`, `T/source-path-matching-tests.cs`, `T/package-scope-matrix-tests.cs`, `T/analyzer-config-scope-tests.cs`; all of C; the three matching `REF/analyzers/` pages; `documentation/developer/how-to-guides/` |
| 3 | `regions` | 12 | TWA0004, TWA0053, TWA0054: `A/purpose-region-analyzer.cs`, `A/comment-region-analyzer.cs`, `A/comment-dating.cs`, `A/context-region.cs`, `F/comment-region-code-fix-provider.cs`; `T/comment-*`, `T/context-region-tests.cs`, `T/purpose-region-analyzer-tests.cs`; the two matching `REF/analyzers/` pages |
| 4 | `typestem` | 23 | TWA0023 and the measurement spike its Design cites: `A/type-stem-*`, `T/type-stem-*`, `REF/analyzers/type-stem-identifier-analyzer.md`; all of HP (14 files) |
| 5 | `packaging` | 39 | What ships and how it is proven: `A/*.csproj`, `F/*.csproj`, `A/global-usings.cs`, `F/global-usings.cs`, `A/AnalyzerReleases.*.md`, `source/Directory.Build.props`, root `Directory.Build.props` and `Directory.Packages.props`, `msbuild/`, `BannedSymbols.txt`, `.editorconfig`, the `.slnx`, `assets/logo.png`; the test harness (`T/analyzer-test-driver.cs`, `T/analyzer-failure-tests.cs`, `T/expect.cs`, `T/program.cs`, `T/global-usings.cs`, `T/*.csproj`); PP and `spikes/overview.md`; `readme.md`, `glossary.md`, `unlicense.md`, `skills/.gitkeep`, and every documentation page not named above |
| 6 | `delivery` | 38 | Dev CLI, release and repository tooling: all of D and DT, `.github/`, `.githooks/`, `.tools/`, `.config/`, `.vscode/`, `nuget.config`, `.envrc`, `.gitignore`, `.mailmap`, the two avatar SVGs |

Any reviewer may read a neighbour's public or internal surface and the shared harness, manifests, and
`A/AnalyzerReleases.Unshipped.md`. A finding whose cause sits in another boundary is still reported,
with the owning boundary named; synthesis merges it.

Out of the review: `kanban/` (task history, used only as intent evidence through `ganda why`),
`artifacts/`, `bin/`, `obj/` (ignored build output). Sibling repositories and package caches may be
read to confirm a real consumer or an API, and are never reviewed.

## Budgets

| Budget | Limit | Basis |
|--------|-------|-------|
| Boundary reviews | 6 | One per boundary; none is spare |
| Files per boundary reviewer | 40 | Largest boundary is `packaging` at 39 |
| Challenge rounds | 2 | Reference round cap |
| Debate iterations each | 3 | Launcher default |
| Launcher units per run | 24 | Launcher default |

Status: complete
