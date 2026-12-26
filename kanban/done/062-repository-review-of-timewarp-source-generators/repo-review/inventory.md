# Inventory @ 55e110f47

Paths use the aliases in [scope.md](scope.md). Written by claude-opus-5-6 / 6f610ccc-37db-4859-8b82-d4f739c437fe.
Read for this unit: every manifest, every Purpose and Design region, the public type list, the emitted
marker source, `D/endpoints/workflow-command.cs`, `test-command.cs` and `verify-samples-command.cs` in full,
and the overview documents. Analyzer and code-fix bodies were not reviewed; that is the boundary phase.

## Projects and packages

| Project | Kind | Packable | Target |
|---------|------|----------|--------|
| `A/timewarp-source-generators.csproj` | Analyzers and generators, the one shipped package `TimeWarp.SourceGenerators` 1.0.0-beta.24 (`source/Directory.Build.props:7,10`) | yes, on every build (`source/Directory.Build.props:23-25`) | net11.0 |
| `F/timewarp-source-generators-code-fixes.csproj` | Code fixes, packed inside A's package | no (`:5-6`) | net11.0 |
| `T/…analyzer-tests.csproj` | Console test runner, no test framework | no | net11.0 |
| `C/…test-console.csproj` | Smoke console that loads A as an analyzer | no | net11.0 |
| `DT/…dev-cli-tests.csproj` | Console tests of the dev CLI's CI decisions | no | net11.0 |
| `D/dev.cs` | Dev CLI runfile, AOT published to `bin/dev` | no | net11.0 |
| `HP/analyzer-hot-paths.csproj` | Measurement spike, not in the solution (`:3`) | no | net11.0 |
| `PP/partial-property-test/partial-property-test.csproj` | C# 13 spike, not in the solution | no | net11.0 |

- `timewarp-source-generators.slnx` holds A, F, T, DT and C. The two spikes and the dev CLI runfile are outside
  it, so a solution build does not compile them. CI compiles the dev CLI because it runs it (`.github/workflows/workflow.yml:83`).
- Central package management: `Directory.Packages.props`. Roslyn is 5.12.0, capped at the SDK's compiler by
  `.editorconfig:304`.
- No runfile has `#:project` or `#:package` lines; the dev CLI gets references from `D/Directory.Build.props`.
- Non-.NET manifests: `.config/dotnet-tools.json` (dotnet-coverage 18.12.0), `.vscode/tasks.json`. None other.
- `samples/`, `benchmarks/` and `runfiles/` are declared in `msbuild/repository.props:13-15` and do not exist.
  `skills/` holds only `.gitkeep`.

## Size

| Area | Files | Lines |
|------|-------|-------|
| A | 19 | 2311 |
| F | 4 | 657 |
| T | 31 | 6561 |
| C | 8 | 103 |
| D | 12 | 1019 |
| DT | 8 | 332 |
| HP | 14 | 1444 |
| PP | 5 | 96 |
| `documentation/` | 20 | 1391 |

Tests are about 2.2 times the shipped source (T against A plus F).

## Ownership

| Responsibility | Owner | Intent source |
|----------------|-------|---------------|
| TW0001 file name | `A/file-name-rule-analyzer.cs`, an incremental generator that only reports | Design `:5-18` |
| TW0007 global usings | `A/global-usings-rule-analyzer.cs` | Design `:5-24` |
| TWA0004 Purpose region | `A/purpose-region-analyzer.cs` | Design `:5-20`, open question `:22-26` |
| TWA0023 type stem | `A/type-stem-identifier-analyzer.cs`; skipped types in `A/type-stem-skip-set.cs` | Design `:6-74`; skip set `:5-28` |
| TWA0038 file length | `A/file-length-analyzer.cs` | Design `:6-18` |
| TWA0053 and TWA0054 comments | `A/comment-region-analyzer.cs`; phrase grammar in `A/comment-dating.cs` | Design `:5-19`, open question `:21-25` |
| TWA0055 base call | `A/override-calls-base-analyzer.cs`; "discarded call" in `A/override-calls-base-shape.cs`, compiled into A and F | Design `:5-25`; shape `:5-17` |
| TWA0055 opt-out marker | `A/omits-base-call-attribute-generator.cs` | Design `:5-13` |
| Region names, comment kinds | `A/context-region.cs`; F keeps its own comment predicate | Design `:5-12` |
| Who owns a file | `A/source-file-ownership.cs`, used by TWA0038 and TWA0053/54 only | Design `:6-20` |
| Path mechanics | `A/source-path-matching.cs` | Design `:6-22` |
| TWA0053 and TWA0055 fixes | F providers | Design regions `:5` of each |
| CI mode, build classification | `TimeWarp.Nuru.DevCli` package; called from `D/endpoints/workflow-command.cs:109,130` | Design `:4-36` |
| Release key, lookup and push outcomes | `D/ci/*.cs` | Design regions |

## Public surface

What a consumer of the package meets. The package has no `lib/` or `ref/`, so no public C# type here is
callable from consumer code.

| Id | Category | Default | Code fix | Configuration keys under `dotnet_diagnostic.` |
|----|----------|---------|----------|------------------------------------------------|
| TW0001 | Naming | Info, on | none | `TW0001.excluded_files` |
| TW0007 | Usage | Warning, on | none | `TW0007.filename`, `TW0007.excluded_files` |
| TWA0004 | Documentation | Warning, on | none | none |
| TWA0023 | Naming | Warning, on | none | none; `[TypeStemIdentifier(reason)]` matched by name |
| TWA0038 | Maintainability | Warning, on | none | `TWA0038.max_lines`, `TWA0038.exclude_paths` |
| TWA0053 | Documentation | Warning, on | remove comment | `TWA0053.allowed_prefixes` |
| TWA0054 | Documentation | Warning, on | none | none |
| TWA0055 | Usage | Warning, on | insert or await base call | `TWA0055.exempt_methods`; `[OmitsBaseCall(reason)]` |

- MSBuild: `build/` and `buildTransitive/TimeWarp.SourceGenerators.props` make `NuGetPackageRoot`, `ProjectDir` and
  `RepositoryRoot` compiler-visible (`A/build/TimeWarp.SourceGenerators.props:10-14`).
- Public types: seven rule types and one marker generator in A, two `CodeFixProvider`s in F. Everything else is internal.
- Dev CLI routes in this repo: `build`, `test`, `verify-samples`, `workflow`. The `TimeWarp.Nuru.DevCli` 4.0.0-beta.28
  package compiles its own endpoints in as source: `audit`, `benchmark`, `check-version`, `clean`, `doctor`, `release`,
  `self-install`.
- Consumers: 26 sibling repositories under the same worktrees root pin the package centrally (pins from beta.11 to
  beta.23). Architecture, ganda, mediator and state set `exempt_methods` or `allowed_prefixes`; architecture, ganda and jaribu set
  `TW0007.excluded_files`.

## Generated and packed output

- The generator emits `OmitsBaseCallAttribute.g.cs` (`A/omits-base-call-attribute-generator.cs:21-37`) and Roslyn's
  embedded attribute definition (`:44`). Read as emitted text: one internal sealed class, every framework name
  `global::`-qualified. TW0001 is registered as a generator and emits no source.
- Package layout from the manifest: A and F DLLs under `analyzers/dotnet/cs` (`A csproj:34,56`), the props file
  (`:37`), readme and logo. `VerifyAnalyzerPackage` (`:64-88`) unpacks each package and fails on a dependency, a `lib/`
  or `ref/` asset, or a missing file. No beta.24 package was on this machine, so the layout is read from the
  targets, not from a package.
- `A/AnalyzerReleases.Unshipped.md` lists all eight ids; `Shipped.md` holds one heading and no rules.
- No project templates.

## Tests

| Suite | Covers | Does not cover |
|-------|--------|----------------|
| T, listed in `T/program.cs` | Every rule, both fixes, the marker, path matching, package scope per rule, analyzer failures (AD0001) | See each boundary |
| C | That TW0001 and TW0007 raise nothing on its fixtures (its Design region says it cannot catch a miss) | A missed diagnostic. Its Design names only the TW rules; a TWA warning also fails its build (`Directory.Build.props:28`) |
| DT | `D/ci/*.cs`, `CiModeDetector`, the probe script, text checks on `workflow.yml` | The `build`, `test`, `verify-samples` and `workflow` handlers |

Recorded results, not rerun: tasks 060 and 061 record 165 analyzer cases and 35 dev CLI cases passing, zero
build warnings and 44 audit checks. CI on `master` for pull request 78 succeeded on 2026-12-22 (run 51055694058).

## History that bears on this review

Task 055 was a comprehensive review at `8c07230` (2026-12-15). Its nine child tasks are done, and later commits
changed package pins, tool config paths and `.editorconfig`. Treat its dispositions as history, not as proof that the
current code is right. Two of its decisions constrain new findings:

- 055 RR-comments-01 was rejected: matching a parenthesized size such as `(256)` is specified behavior.
- 055 RR-x-09 and RR-stem-04 were measured and declined (task 055-008). A new performance finding there needs new
  measurements.

Backlog task 054 already covers a TWA0023 rename code fix.

## Questions for the boundary phase

These came up while reading manifests and regions. They are questions, not findings, and no boundary is limited to them.

- `filerules`: `excluded_files` splits only on `;` (`A/source-path-matching.cs:15-17`), while `C/.editorconfig:9` and
  `readme.md:48` say the compiler ends an `.editorconfig` value at the first `;`. How many entries can a consumer
  really configure, and what does the root list in `.editorconfig:278` still do?
- `filerules`: `SourceFileOwnership` and `SourcePathMatching` call each other. Is one owner misplaced?
- `regions`: both open questions are pinned by tests. What does a consumer see today?
- `packaging`: every project gets `Microsoft.CodeAnalysis.CSharp` from `Directory.Build.props:53`. Which ones use it?
- `packaging`: do the shipped sources pass the shipped rules? Nothing builds A or F with them.
- `delivery`: the push path filter (`workflow.yml:12-21`) omits `readme.md` and `assets/**`, which
  `.tools/timewarp/dev-cli/dev.jsonc` declares as package inputs. Is that gap intended?

Status: complete
