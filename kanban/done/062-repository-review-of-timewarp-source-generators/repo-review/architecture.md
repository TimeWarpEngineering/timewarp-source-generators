# Architecture @ 55e110f47

Observed and intended edges only. Paths use the aliases in [scope.md](scope.md). A proposed diagram, if findings
justify one, goes in `proposed-architecture.md`.

## Observed

```mermaid
flowchart LR
  T[T analyzer tests] --> A[A analyzers and generators]
  T --> F[F code fixes]
  T --> WS[CodeAnalysis.CSharp.Workspaces]
  C[C smoke console] -->|analyzer only| A
  HP[HP hot-path spike] --> A
  A -.->|build order and pack| F
  F -.->|links one source file| A
  F --> WS
  A -.->|IVT| T
  F -.->|IVT| T
  DT[DT dev CLI tests] -.->|links ci sources| D[D dev CLI runfile]
  D --> N[TimeWarp.Nuru]
  D --> ND[TimeWarp.Nuru.DevCli]
  D --> AM[TimeWarp.Amuru]
  D --> AT[TimeWarp.Amuru.Tools]
  D --> TE[TimeWarp.Terminal]
  DT -.->|links one source file| ND
  DT --> AM
  DT --> TE
  HP --> TE
  PP[PP partial-property spike] --> TE
  ALL[every project] --> BT[TimeWarp.Build.Tasks]
  ALL --> RC[CodeAnalysis.CSharp]
```

| Edge | Where |
|------|-------|
| T -> A, T -> F, T -> Workspaces | `T/…csproj:14`, `:15`, `:16` |
| C -> A, as analyzer, no assembly reference | `C/…csproj:15-17` |
| HP -> A, HP -> Terminal | `HP/analyzer-hot-paths.csproj:15`, `:16` |
| A -> F, build order only, not referenced | `A/…csproj:21-24` |
| A packs F's DLL | `A/…csproj:44-58` |
| F -> A, source link of `override-calls-base-shape.cs` | `F/…csproj:18` |
| F -> Workspaces, private | `F/…csproj:11` |
| A grants T internals; F grants T internals | `A/…csproj:38`; `F/…csproj:12` |
| D -> Nuru, Nuru.DevCli, Amuru, Amuru.Tools, Terminal | `D/Directory.Build.props:34`, `:35`, `:36`, `:37`, `:38` |
| DT -> D, source link of `ci/*.cs` | `DT/…csproj:14` |
| DT -> Nuru.DevCli, all assets excluded, one source file linked | `DT/…csproj:17-18` |
| DT -> Amuru, DT -> Terminal | `DT/…csproj:20`, `:22` |
| PP -> Terminal | `PP/partial-property-test/partial-property-test.csproj:11` |
| Every project -> Build.Tasks, private | `Directory.Build.props:61` |
| Every project -> CodeAnalysis.CSharp | `Directory.Build.props:53`; A makes it private at `A/…csproj:30` |

`Directory.Build.props:49,54` also adds two analyzer-only packages to every project. They expose no type and stay off
the diagram. The dev CLI is a runfile, so `D/Directory.Build.props:2` brings the root edges to it as well. D also uses
`TimeWarp.Mediator` and `Microsoft.Extensions.DependencyInjection` types (`D/global-usings.cs:22,27`) that arrive
through its other packages; it declares neither.

### Structure checks from facts alone

- **Project and package cycles:** none. A -> F is the only edge between the two source projects.
- **Source-level coupling:** A builds after F, and F compiles a file that lives in A's folder. This is not a build
  cycle, because the link needs only the file.
- **Type-level cycle inside A:** `SourceFileOwnership` calls `SourcePathMatching`
  (`A/source-file-ownership.cs:65,141,153,154`), and `SourcePathMatching` calls back for `Normalize` and `Roots`
  (`A/source-path-matching.cs:37,41,55,72`). Passed to `filerules` as a question.
- **Transitive leak:** none. Public types in A and F derive from Roslyn types, but the package has no `lib/` or
  `ref/` asset, so no consumer compiles against them. The compiler or IDE supplies Roslyn.
- **Package dependencies declared to consumers:** none by manifest, and the pack target fails if one appears.

## Intended constraints

| # | Rule | Intent source | Machine check | Holds in the observed edges |
|---|------|---------------|---------------|-----------------------------|
| I1 | A must not reference Workspaces | `A/context-region.cs:9-10`; Design `:6` of both F providers | existing: RS1038 through `EnforceExtendedAnalyzerRules` (`A/…csproj:7`), warnings as errors | yes |
| I2 | The package is analyzer-only: no dependency, no `lib/` or `ref/` | `A/…csproj:60-63` | existing: `VerifyAnalyzerPackage` on every pack (`:64-88`) | yes |
| I3 | Analyzer and fix share one definition of a discarded base call | `A/override-calls-base-shape.cs:5-9` | existing: one file compiled into both | yes |
| I4 | Analyzer and fix agree on what a comment is | `A/context-region.cs:9-11` | existing: parity case in `T/context-region-tests.cs:161-162` | yes |
| I5 | The TWA0023 opt-out needs no reference to the Attributes package | `A/type-stem-identifier-analyzer.cs:70-73` | proposed: `PackageConformance.Check` on observed edges | yes |
| I6 | `TimeWarp.Build.Tasks` is the only `CommitDate` producer | `Directory.Build.props:58-59,64-66` | existing: `VerifyCommitDateMetadata` (`:67-84`) | yes |
| I7 | Repository paths are defined once | `msbuild/repository.props:2-6` | existing in part: audit `msbuild-repository-props`, `repository-root-alignment` | yes |
| I8 | This repo does not consume its own published package | `.editorconfig:293-296` | existing: audit `global-usings-analyzer` is off here for that reason | yes |
| I9 | Roslyn pins stay at or below the SDK's compiler | `.editorconfig:303-304` | existing: audit `package-pin-currency` ceiling | yes |
| I10 | Release and CI decisions are pure code, tested without a release | `DT/…csproj:12-13`; `D/Directory.Build.props:32` | existing: DT compiles the same files | yes |
| I11 | Only TWA0038 and TWA0053/54 gate on file ownership | `A/source-file-ownership.cs:6-20`; `T/package-scope-matrix-tests.cs:5-12` | existing: matrix test, one row per rule | not checked here |
| I12 | `System.Console` and `ProcessStartInfo` are banned | `BannedSymbols.txt:2-3` | existing: RS0030; T and C opt out (`T/…csproj:10`, `C/…csproj:10`) | not checked here |

No forbidden edge was found. `ganda repo audit --list-checks` (2026-12-23) lists no dependency-direction check, and no
test calls `PackageConformance.Check`, so I5 rests on review alone.

### Evidence gaps

Each needs an owner's rule in a Design region or a check. None is a violation.

| Gap | Sources checked | Where the rule would live |
|-----|-----------------|---------------------------|
| Whether projects that are not compiler extensions (C, D, DT, PP) should carry `CodeAnalysis.CSharp` | `Directory.Build.props:47-56` labels it "Common analyzers for all projects" and gives no reason | Comment beside `Directory.Build.props:53`, or move the reference to the projects that use it |
| Whether A and F must pass the rules they ship | `.editorconfig:292-296` covers TW0007 only | `[ganda.audit]` note, or a build that loads A over A and F |
| Whether TWA0004 should skip package content | `T/package-scope-matrix-tests.cs:9-10` calls it an open gap | `A/purpose-region-analyzer.cs` Design |
| How long a spike stays, and whether it may reference source projects | `spikes/overview.md` only, which is documentation | A Design region in the spike, or an audit check |

Two owner decisions are already written as Open Questions: an empty Purpose region (`A/purpose-region-analyzer.cs:22-26`)
and a Design region around a whole type (`A/comment-region-analyzer.cs:21-25`).

## Documentation compared last

The overview pages, `readme.md` and the source-generator page agree with the edges above: one package, one emitted
marker, TW0001 as a generator, no Workspaces requirement for the compiler. The marker source shown in
`REF/source-generators/overview.md` matches the emitted text. Two statements need a boundary to judge:

| Statement | Compared with | Goes to |
|-----------|---------------|---------|
| "XML documentation stays in the C# file" (`documentation/overview.md:26`, `documentation/developer/conceptual/overview.md:15`) | TWA0053 reports XML doc comments (`A/comment-region-analyzer.cs:8`) | `packaging` |
| "Everything is configurable through `.editorconfig`" (`documentation/developer/conceptual/overview.md:21`) | The TWA0023 skip set is hard-coded (`A/type-stem-skip-set.cs:6`) | `packaging` |

Rule reference pages and how-to guides were not compared here; their boundaries do that.

Status: complete
