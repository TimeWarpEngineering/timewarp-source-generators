# Architecture @ 8c07230

A = `source/timewarp-source-generators/`, F = `source/timewarp-source-generators-code-fixes/`, T = `tests/timewarp-source-generators-analyzer-tests/`, C = `tests/timewarp-source-generators-test-console/`, D = `tools/dev-cli/`, P = `spikes/partial-properties-csharp13/partial-property-test/`. All paths relative to repository root.

## Observed

```mermaid
flowchart LR
 T[Analyzer tests] --> A[Compiler extensions]
 T --> F[IDE fixes]
 C[Smoke] -->|Analyzer only| A
 A -. build and pack only .-> F
 A -. IVT grant .-> T
 F -. IVT grant .-> T
 T --> W[CSharp.Workspaces]
 F --> W
 All[A, F, T, C, P and D] --> B[Build.Tasks]
 All --> R[CodeAnalysis.CSharp]
 D[Dev runfile] --> N[Nuru]
 D --> ND[Nuru.DevCli]
 D --> M[Amuru]
 D --> MT[Amuru.Tools]
 D --> E[Terminal]
 P[Spike] --> E
```

| Source | Observed edges |
|---|---|
| source/timewarp-source-generators/timewarp-source-generators.csproj:21–24,32,38–51 | A → F build-only, A grants T internals, F output packaged |
| source/timewarp-source-generators-code-fixes/timewarp-source-generators-code-fixes.csproj:11–12 | F → Workspaces private; F grants T internals |
| tests/timewarp-source-generators-analyzer-tests/timewarp-source-generators-analyzer-tests.csproj:14–16 | T → A, F and Workspaces respectively |
| tests/timewarp-source-generators-test-console/timewarp-source-generators-test-console.csproj:17–19 | C → A analyzer only |
| Directory.Build.props:81,88; source/Directory.Build.props:3; D/Directory.Build.props:2 | All → Microsoft.CodeAnalysis.CSharp (provides Roslyn Common types transitively) and private TimeWarp.Build.Tasks |
| D/Directory.Build.props:32–36 | D → TimeWarp.Nuru, TimeWarp.Nuru.DevCli, TimeWarp.Amuru, TimeWarp.Amuru.Tools and TimeWarp.Terminal respectively |
| spikes/partial-properties-csharp13/partial-property-test/partial-property-test.csproj:11 | P → TimeWarp.Terminal |

The assembly IVT in T/omits-base-call-attribute-generator-tests.cs:137 belongs to a synthetic Library → App fixture, not a sixth project. The package dependency on CSharp is confirmed by the published beta.22 nuspec:16–20, the same edge as Directory.Build.props:81. Analyzer-only public entry points use Roslyn host contracts; F's CodeFixProvider and CodeFixContext are supplied by Workspaces, referenced explicitly in T. No unreferenced runtime public-signature type leak, forbidden edge or build cycle found. IVT grants are access permissions, not build edges.

## Intended constraints

```mermaid
flowchart LR
 A[Compiler extensions] -. build only .-> F[IDE providers]
 F --> W[Host Workspaces]
 A -. no assembly reference .-> W
 A -. name match only .-> X[Architecture.Attributes]
```

- A must not reference Workspaces: F/comment-region-code-fix-provider.cs:5–7 and F/override-calls-base-code-fix-provider.cs:5–7. Existing RS1038 with extended rules (A csproj:7,20–24); proposed package test for co-location without a compile reference. The pack target checks GetTargetPath, not the final archive.
- A must not require Architecture.Attributes for the opt-out: A/type-stem-identifier-analyzer.cs:62–64 and task 034 Results via ganda why. Existing stub fixture T/type-stem-identifier-test-fixture.cs:5–29; proposed manifest check for the forbidden direct edge.
- Embedded marker isolation under friendship: A/omits-base-call-attribute-generator.cs:5–10; existing paired compilation test T/omits-base-call-attribute-generator-tests.cs:100–110.
- Proposed PackageConformance.Check or audit for cycles and public-type closure. No general dependency-direction rule in ganda repo audit --list-checks or repository tests. Other directions, including a blanket rule for all CLI or spike references, are evidence gaps, not violations. No task proposed solely for a constraint already satisfied.
- Docs comparison: documentation/developer/reference/overview.md:16 and reference/source-generators/overview.md:3 omit marker generation. The emitted code and test above establish behavior. The .NET 11-only target is intentional (A csproj:10–13); compatibility is not a review goal.

Status: complete
