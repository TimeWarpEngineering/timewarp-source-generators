# Analyzer hot paths: measured before changing registration (task 055-008)

## Question

The 055 review raised two cost hypotheses without numbers:

- **RR-x-09**: TW0007 re-reads tree options, roots and `excluded_files` for every using directive.
  TW0001 enumerates every compilation tree upstream of incremental caching.
- **RR-stem-04**: TWA0023 runs the implicit-interface lookup once per parameter, not once per method.

Do these costs matter on real TimeWarp inputs, and would a hoist or a registration change pay for
itself? The TWA0004 Purpose traversal (`DescendantNodes(descendIntoTrivia: true)`) is also compared,
because it is a whole-tree walk.

## Method

Commit `44b8c0991deb1eef217cd0c599a51cd802210e1c` contains the benchmark code in
`spikes/analyzer-hot-paths/`. Its project referenced the shipped analyzer project without changing it.

- **Analyzer actions**: `InstrumentedAnalyzer` wraps a shipped `DiagnosticAnalyzer`. Each registered
  action gets a probe that counts the call, times it and reads the thread's allocated bytes. The probe
  runs through `CompilationWithAnalyzers` with `concurrentAnalysis: false`, so Roslyn builds the
  contexts and the real code path is measured. The probe itself costs 24–30 ns a call, from an
  empty-action baseline.
- **Invocation counts**: `CountingOptionsProvider` counts `GetOptions(tree)`. TW0001 calls it once
  per analyzed tree. TW0007 calls it three times per non-global using. The analyzer driver adds one
  call per tree and one per reported diagnostic.
- **TW0001** (an incremental generator): cold runs use a new driver each time, as `csc` does. A no-op
  generator with the same `Combine` + `SelectMany` + `RegisterSourceOutput` shape is the baseline.
  Incremental runs use `trackIncrementalGeneratorSteps` and read the output step's reasons.
- **TWA0023 lookup**: `ImplementsInterfaceMemberImplicitly` is private, so a verbatim copy runs over
  the same symbols in two ways: once per parameter that reaches it (today), and once per distinct
  method (the hoist).
- **TWA0004 traversal**: three walks use the same name test. They are the shipped node walk, a
  directive walk (`GetFirstDirective`/`GetNextDirective`) and a region-trivia walk.
- **Inputs**:
  - Three real TimeWarp sources: timewarp-nuru `source/` (483 trees, c6f84d42), timewarp-ganda
    `source/` (1965 trees, af653b540) and timewarp-architecture `source/` (1534 trees, 4ea6ae6c0,
    the import-heavy one).
  - Synthetic worst cases: 1000 trees; 200 files × 5 or × 40 plain usings; interface-heavy types
    (20 interfaces × 10 uniquely named members × 6 parameters; 20 or 50 same-name `Handle` overloads
    × 6 or 12 parameters).
  - Real trees compile against the runtime's assemblies plus implicit usings. In-repo symbols bind;
    NuGet types stay error types.
- **Environment**: .NET 11.0.1, Roslyn 5.12.0, 24 cores, Release, `DOTNET_TieredCompilation=0`.
  Roslyn's NuGet DLLs are not ReadyToRun, so tiered runs measured Tier-0 code at first. A first
  tiered run read 2–4× higher.

The raw tables are in [results-2026-12-15.md](results-2026-12-15.md). The commands are at the top of
that file.

## Scale

| Input | Trees | Binding, `GetDiagnostics()` (median) |
|---|---:|---:|
| nuru | 483 | 699 ms |
| ganda | 1965 | 2274 ms |
| architecture | 1534 | 1922 ms |

## Results and decisions

### TW0001: keep the incremental generator

Each cell is the cold-run median of TW0001 minus the no-op median, from the "TW0001 cold run" table.

| Input | Cold cost of the rule (TW0001 − no-op), median | Per tree | Share of binding |
|---|---:|---:|---:|
| nuru | 2.3 ms, 2.4 MB | 4.7 µs, 5.1 KB | 0.3% |
| ganda | 27.0 ms (minimum 9.1 ms), 9.8 MB | 13.7 µs (minimum 4.6 µs), 5.0 KB | 1.2% (minimum 0.4%) |
| architecture | 8.1 ms, 8.6 MB | 5.3 µs, 5.6 KB | 0.4% |

The ganda cold-run median (27.460 ms) is almost three times its minimum (9.624 ms). The cold
medians that the incremental table measures on the same ganda input are 10.1–10.3 ms, about
5 µs a tree and 0.45% of binding. The harness does not record why the cold-run median is higher.
The per-tree rate this file quotes, about 5 µs, comes from those incremental-table cold medians
and from nuru and architecture. Even the 27 ms median is 1.2% of ganda's binding.

`AnalyzeFileNaming` calls after a change, from `GetOptions` counts and output-step reasons:

| Change | nuru | ganda | architecture | Rerun vs cold (ganda) |
|---|---:|---:|---:|---:|
| Edit one tree | 1 | 1 | 1 | 0.54 ms vs 10.2 ms |
| Append one tree | 1 | 1 | 1 | 0.45 ms vs 10.1 ms |
| No change | 0 | 0 | 0 | 0.12 ms |
| Remove the first tree | 482 | 1964 | 1533 | 10.8 ms ≈ cold |

`SelectMany` does enumerate every tree on each compilation change. Its outputs are compared by
position, though, so an edit or an appended tree reruns the rule for that one tree only. The claim
that "all TW0001 outputs rerun" is false for edits. Removing or inserting a tree ahead of others
shifts the later positions. Every later tree then reruns, and that costs no more than a cold run.

**Decision**: retain the current registration. No syntax-tree analyzer alternative was built, for
three reasons:

- An edit reruns only one tree, so there is no rerun cost for an analyzer to remove.
- The cold cost is about 5 µs a tree, under 0.5% of binding, except the ganda cold-run median
  (27.0 ms, 1.2% of binding).
- A switch would put the generated-code exemptions and severity handling at risk. The review asked
  for parity of exactly those.

### TW0007: no hoist

| Input | Calls | Reported | Rule time per analysis | Allocated | Decision work only* |
|---|---:|---:|---:|---:|---:|
| nuru | 198 (all `global using`) | 0 | 0.017 ms | 0 B | — |
| ganda | 906 | 11 | 0.55 ms | 58 KB | 0.13 ms |
| architecture | 1577 | 104 | 5.4 ms | 623 KB | 0.87 ms |
| architecture + 5 non-matching `excluded_files` | 1577 | 104 | 5.0 ms | 691 KB | — |
| synthetic 200 × 5 usings | 1000 | 1000 | 6.6 ms (6.6 µs/using) | 2.2 KB/using | 4.4 ms |
| synthetic 200 × 40 usings | 8000 | 8000 | 56.7 ms (7.1 µs/using) | 2.1 KB/using | 37.7 ms |
| synthetic 200 × 40, 5 non-matching `excluded_files` | 8000 | 8000 | 67.6 ms (8.4 µs/using) | 2.8 KB/using | — |

\* The "excluded_files matches every file" case. It runs every per-using decision and returns before
reporting, so it is the work a per-tree hoist could amortize. The rest is creating and reporting the
diagnostic, which a hoist cannot remove.

- Global usings return at the first checks, with no allocation. Shebang runfiles return at the
  first check too. In architecture `source/`, the action runs 1577 times and TW0007 reports 104.
- A non-global using costs about 4–5 µs and 2.5 KB of decision work, then 2–3 µs more when it
  reports. Configured exclusions add about 1 µs and 0.6 KB a using.
- The most a hoist could save on real source is the decision-work column: 0.13 ms on ganda and
  0.87 ms on architecture, out of about 2 s of binding (under 0.05%). The whole rule costs under 0.3%
  of binding.
- The synthetic 200 × 40 case does make TW0007 cost more than binding (57 ms vs 29 ms). That input
  is a non-compliant project with 8000 warnings, and the build then spends far more on 8000 logged
  warnings.

**Decision**: retain the per-using registration and do no per-tree hoist. On real source the gain
is below measurement noise of the build.

### TWA0023: no per-method cache

| Input | Parameters reaching the lookup | Distinct methods | Parameters per method | Lookup per parameter | Lookup per method | Saving | `Parameter` action total† |
|---|---:|---:|---:|---:|---:|---:|---:|
| nuru | 5599 | 2687 | 2.08 | 0.35 ms | 0.16 ms | 0.19 ms | 105 ms |
| ganda | 23139 | 10734 | 2.16 | 1.54 ms | 0.70 ms | 0.85 ms | 704 ms |
| architecture | 11535 | 6724 | 1.72 | 0.83 ms | 0.40 ms | 0.42 ms | 465 ms |
| synthetic 20 × 10 unique × 6 params | 3600 | 600 | 6 | 2.22 ms | 0.37 ms | 1.85 ms | 19.6 ms |
| synthetic 20 same-name × 6 params | 360 | 60 | 6 | 0.43 ms | 0.07 ms | 0.36 ms | 1.4 ms |
| synthetic 50 same-name × 12 params | 1800 | 150 | 12 | 4.98 ms | 0.43 ms | 4.55 ms | 10.1 ms |

† The probe also times binding that the action triggers lazily, through `GetDeclaredSymbol` and
`GetAttributes`. The compiler does that binding anyway when it emits. These totals are therefore an
upper bound on TWA0023's own cost. They do not separate the two, and they are not a finding that
TWA0023 is slow.

`GetMembers(name)` returns only same-name members. Most parameters therefore cost one dictionary miss
per interface, about 60–70 ns a parameter on real code. Real methods average about two checked
parameters, so a cache saves at most half of an already small number: under 1 ms per full analysis of
the largest repo, and under 0.2% of the parameter action. The hoist only pays on types with dozens
of same-name interface members and many parameters, and no measured TimeWarp source has that shape.
Caching per method across node actions would also need shared per-compilation state, which is a
registration change.

**Decision**: retain the per-parameter lookup.

### TWA0004: keep the node walk

| Input | As written (rule time) | Purpose removed (rule time) |
|---|---:|---:|
| nuru | 0.81 ms (1.7 µs/tree) | 136.7 ms (285 µs/tree) |
| ganda | 7.5 ms (3.8 µs/tree) | 548.0 ms (279 µs/tree) |
| architecture | 7.0 ms (4.7 µs/tree, 36 files report) | 273.4 ms (183 µs/tree) |

These are the `ms/run` and `ns/call` columns of the "TWA0004 tree action" table in the raw log.

Traversal alone, on already parsed trees (per tree):

| Input | Node walk (shipped) | Directive walk | Region-trivia walk |
|---|---:|---:|---:|
| ganda, as written | 2.7 µs | 0.5 µs | 2.0 µs |
| ganda, no Purpose | 162 µs | 128 µs | 166 µs |
| architecture, as written | 12.7 µs | 7.8 µs | 11.1 µs |
| architecture, no Purpose | 114 µs | 86 µs | 113 µs |

The search stops at the first Purpose region, so a compliant file costs microseconds. A file without
Purpose makes every strategy visit the whole tree. The directive walk saves about a quarter (21–28%) there, and the
allocation is the same, so no traversal removes that cost. Only a project that adopts TWA0004 with
many non-compliant files pays it. Compliant repos would gain microseconds a file.

**Decision**: retain the shipped traversal.

## Parity

The product code is unchanged, so diagnostics, locations, configured severity, suppressions,
generated trees and exemptions are unchanged by construction. No suppression was added or removed.
No registration was changed, so no parity check of an alternative was needed.

## Limits

- Timings come from one machine. Treat ratios and orders of magnitude as the result, not the exact
  microseconds.
- NuGet package types do not bind in the real inputs. That narrows TWA0023's interface sets to
  in-source interfaces, and per-parameter lookups over external interfaces are not covered. Those
  interfaces cost the same dictionary miss per interface.
- The benchmark ran outside the solution and CI. Before repeating the measurements against a newer
  analyzer, check the copied interface lookup against the current implementation.
