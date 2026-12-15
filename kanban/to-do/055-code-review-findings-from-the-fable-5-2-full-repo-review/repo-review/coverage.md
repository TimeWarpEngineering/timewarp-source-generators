# Coverage — 8c07230

A = `source/timewarp-source-generators/`, F = `source/timewarp-source-generators-code-fixes/`, T = `tests/timewarp-source-generators-analyzer-tests/`, C = `tests/timewarp-source-generators-test-console/`, D = `tools/dev-cli/`, P = `spikes/partial-properties-csharp13/partial-property-test/`. All paths relative to repository root.

| Area | Boundary | Status | Reason |
|---|---|---|---|
| Solution, five csproj files, props, package versions and runfile | inventory | examined | Manifest and reference inventory; see architecture.md |
| Sibling consumers and published beta.22 | harness | sampled | Selected manifests, configuration and cached package layout; not all consumers |
| Historical reproductions | inventory | unverified | Task 055:18–110,225–235; previous scratch experiments not rerun |
| Git hooks and non-product settings | pipeline | sampled | Hook dispatch and selected settings only |
| Media, archived prototypes and unrelated kanban history | inventory | skipped | Not compiled product or relevant decision records |
| A/override-*, A/omits-*, F/override-*, T/override-*, T/omits-*; generated source, diagnostics and edits | base | examined | All seven production and fixture files including emitted marker literal |
| Roslyn companion bytes, base-specific docs | base | skipped | No regenerated output; boundary reviewer omitted docs |
| A/type-stem*, T/type-stem*, type-stem analyzer reference | stem | examined | Implementation, four fixture/test files and reference |
| T/program.cs | stem | sampled | Dispatch only here; also covered in harness |
| A/file-*, A/global-usings-rule*, A/source-file-ownership.cs, T/file-*, T/global-usings-rule*, C/ | files | examined | Full file policy, helper, fixtures and smoke inputs |
| Global-usings analyzer reference | files | skipped | Reviewer stopped at source and fixtures |
| A/comment-*, A/purpose-*, F/comment-*, T/comment-*, T/purpose-* | comments | examined | Production and tests, including source-file-ownership.cs |
| Comment-specific docs and external parity | comments | skipped | No external implementation comparison |
| T/{analyzer-test-driver,program,expect,global-usings}.cs, A/build, release tracking, csprojs and props | harness | examined | Harness, tests for global usings and length, manifests and release entries |
| Other helper call sites and A/file-name-rule-analyzer.cs | harness | sampled | Usage search and lines 80–169 here; full file in files |
| D/dev.cs, four command endpoints, workflow.yml, .timewarp/dev.jsonc, root and source build props, msbuild, root ps1 | pipeline | examined | CI, local workflow, test runner and packaging scripts |
| P source, D/global-usings.cs, incoming trace helper, suppression baseline | pipeline | skipped | Not traced for build outcomes; manifest inventory separate |
| External DevCli and build task internals | pipeline | skipped | External source outside boundary; selected package assets separately sampled |
| Selected README, developer overview, how-to and analyzer reference pages | synthesis | sampled | Locations in RR-x-12 and stem review; other documentation not verified |
| Build.Tasks 2.0.1-beta.3/build/TimeWarp.Build.Tasks.props | synthesis | examined | Metadata injection compared with root target; package binary not inspected |

Static inspection only. Earlier recorded experiments and current code inspection are distinct from a new execution.
