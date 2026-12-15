# Repository review scope — TimeWarpEngineering/timewarp-source-generators

Steven requested persistence of the earlier conversation review and selected task 055 for a comprehensive review. Preserve the earlier evidence as claims, with independent challenge. No implementation, build, test, audit fix, issue, PR or remediation task. The task's original checklist is not a disposition.

- Reviewed revision: 8c072308a7790109408b2ce56cff2a9fd6b1a152
- Branch: task/055-code-review-findings-from-the-fable-5-2-full-repo (same snapshot as the earlier clean master review)
- Host excluded: kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review
- Working tree at inventory: clean; git status --porcelain was empty.
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Changed paths: none (empty per-path output).
- Review owner: gpt-6.3-astra / undefined, 2026-12-15.

## Boundaries in risk order

A = `source/timewarp-source-generators/`, F = `source/timewarp-source-generators-code-fixes/`, T = `tests/timewarp-source-generators-analyzer-tests/`, C = `tests/timewarp-source-generators-test-console/`, D = `tools/dev-cli/`, P = `spikes/partial-properties-csharp13/partial-property-test/`. All paths relative to repository root.

1. **base** — A/override-*, A/omits-*, F/override-*, T/override-*, T/omits-*; generated source, diagnostics and edits.
2. **stem** — A/type-stem*, T/type-stem*; symbol classification and exemptions.
3. **files** — A/file-*, A/source-file-ownership.cs, A/global-usings-rule-analyzer.cs, T/file-*, T/global-usings-rule*, C/; paths, imports, smoke.
4. **comments** — A/comment-*, A/purpose-*, F/comment-*, T/comment-*, T/purpose-*; regions and removal.
5. **harness** — T/analyzer-test-driver.cs, T/program.cs, T/expect.cs, T/global-usings.cs, project manifests, source props, A/build/, release tracking, package assets and assembly boundaries.
6. **pipeline** — D/, .github/workflows/, .timewarp/, root props, msbuild/, PowerShell, tool manifest, spike; workflow outcomes and build ownership.

Each boundary includes its relevant reference documentation, checked last. Shared manifests, helper APIs and fixtures are readable across boundaries. Miscellaneous assets, hooks and historical tasks are not product code; see coverage.md. The 14 earlier review items are reconciled in synthesis. Task 055 records prior experiments at 97045fc; git diff from that revision outside kanban was empty. No experiment is represented as newly executed.

## Recheck from task root

```bash
{ git diff --binary 8c072308a7790109408b2ce56cff2a9fd6b1a152 -- . ':(exclude)kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review'; git ls-files --others --exclude-standard -z -- . ':(exclude)kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review' | xargs -0 -r sha256sum --; } | git hash-object --stdin
{ git diff --name-only 8c072308a7790109408b2ce56cff2a9fd6b1a152 -- . ':(exclude)kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review'; git ls-files --others --exclude-standard -- . ':(exclude)kanban/to-do/055-code-review-findings-from-the-fable-5-2-full-repo-review'; } | while IFS= read -r p; do if [ -e "$p" ]; then echo "$(git hash-object -- "$p") $p"; else echo "gone $p"; fi; done
```

Status: complete
