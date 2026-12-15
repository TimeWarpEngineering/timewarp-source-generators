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

Static inspection only. Earlier recorded experiments and current code inspection are distinct from a new execution.
