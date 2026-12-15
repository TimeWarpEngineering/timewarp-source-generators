# Proposed architecture — changes only

Compare [observed and intended edges](architecture.md). Keep the existing two compiler-extension assemblies, tests, CLI and single NuGet package. Solid arrows show use or packaging; dotted arrows show build-only or enforcement relationships. Unchanged tooling edges are omitted.

```mermaid
flowchart LR
  T[Analyzer and fix fixtures] --> H[Fail-fast driver and scoped options]
  H --> A[Compiler extensions]
  T --> F[IDE fixes]
  A --> P[Internal path and basename helpers]
  A --> R[Structured region reader]
  A -. build only .-> F
  F --> W[Host Workspaces]
  A -. private compile dependency .-> CS[Roslyn CSharp]
  N[Analyzer-only package] --> A
  N --> F
  T -. diagnostic and edit parity .-> A
  B[Build targets] --> M[Build.Tasks metadata]
```

- T1–T5, T8–T10 and T13: keep file decisions with the analyzers, separate shared mechanics from rule-specific policy, and verify fixes with real compilations in tests. No new analyzer-to-Workspaces edge. No shared runtime assembly needed.
- T6 and T15: host-provided compiler services remain available when compiling extensions. The marker uses explicit global references; the analyzer-only package does not export CSharp as a consumer dependency.
- T11 and T16: one metadata writer and one normalized path definition. Workflow outcomes are local checks, not a new project dependency.
- Other accepted changes are local to existing components. A new DSL, state machine, generator or project split is not justified. T17 is measurement, not a presumption that a different analyzer model is faster.

Status: complete
