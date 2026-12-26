# Proposed architecture

Written by claude-opus-5-6 / e2406cb9-4a55-42d9-911d-f853a259402b on 2026-12-26. Compare with the observed diagram in
[architecture.md](architecture.md). Task numbers are in [recommendations.md](recommendations.md). Path aliases are in
[scope.md](scope.md).

**The structure is sound and stays.** One package, analyzer-only, with the code fixes packed beside the rules. No forbidden edge
and no project cycle was found. The changes remove projects and references, and clear up which file owns what.

## Proposed

```mermaid
flowchart LR
  T[T analyzer tests] --> A[A analyzers and generators]
  T --> F[F code fixes]
  T --> WS[CodeAnalysis.CSharp.Workspaces]
  C[C smoke console] -->|analyzer only| A
  A -.->|build order and pack| F
  F -.->|links two source files| A
  F --> WS
  A -->|private| RC[CodeAnalysis.CSharp]
  F -->|private| RC
  A -.->|IVT| T
  F -.->|IVT| T
  PUB[published TimeWarp.SourceGenerators DLL] -.->|analyzer over the source| A
  PUB -.->|analyzer over the source| F
  DT[DT dev CLI tests] -.->|links ci sources| D[D dev CLI runfile]
  D --> N[TimeWarp.Nuru]
  D --> ND[TimeWarp.Nuru.DevCli]
  D --> AM[TimeWarp.Amuru]
  D --> AT[TimeWarp.Amuru.Tools]
  D --> TE[TimeWarp.Terminal]
  DT -.->|links one source file| ND
  DT --> AM
  DT --> TE
  ALL[every project] --> BT[TimeWarp.Build.Tasks]
```

## Changed edges

| Change | Task | Finding |
|--------|------|---------|
| HP and PP are gone, with their edges. HP's two result files stay as documents | T16 (Q9) | RR-typestem-05, RR-packaging-07 |
| `CodeAnalysis.CSharp` moves from every project to A and F, and is private there. T gets it through Workspaces. C, D and DT lose it | T17 | RR-packaging-06 |
| F links a second analyzer source file, `context-region.cs`, in place of its own copy | T7 | RR-regions-06 |
| The published DLL checks A and F, as an `<Analyzer>` item and not a package reference | T18, T19 (Q8) | RR-packaging-02 |

## Changed owners inside a project

These do not show in the diagram.

| Fact | Owner today | Proposed owner | Task |
|------|-------------|----------------|------|
| Whether a file belongs to a NuGet package | Three rules ask `SourceFileOwnership`; five do not | The same class, asked by every rule Q1 includes | T3 |
| Path roots and normalizing | `SourceFileOwnership`, called back from `SourcePathMatching` | `SourcePathMatching`. The calls between the two then go one way | T15 |
| Default exception names | Two lists, in TW0001 and TW0007 | One shared list | T15 |
| The TWA0023 opt-out attribute | 16 copies in ten repositories | The marker generator in A | T9 |
| The list of rules in the documents | Seven documents | `REF/analyzers/overview.md`, linked from each rule | T6 |
| Building, joining the caller's trace, and checking a version before release | Code in D | `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` | T10, T11 |
| The right to request the publishing token | The one CI job, for every event | A release job that no pull request can start | T1 |

## Effect on the intended constraints

Numbers are from [architecture.md](architecture.md).

| # | Effect |
|---|--------|
| I4 | The analyzer and the fix share one comment test by construction. The parity test can go (T7) |
| I8 | Still holds: the published DLL is loaded, not referenced as a package (T18) |
| I11 | Changes: every rule that Q1 includes checks package ownership, and the matrix test pins it (T3) |
| Others | No change |

All four evidence gaps are covered. Two get their answer from a task: which projects carry Roslyn (T17), and whether TWA0004
reports on package files (T3). Two are questions for the owner: whether the source must pass its own rules (Q8), and how long a
spike stays (Q9).

Status: complete
