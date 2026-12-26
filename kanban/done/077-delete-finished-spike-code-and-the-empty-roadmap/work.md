## Goal (implementer restatement)

Keep the written results and delete the rest.

- RR-typestem-05 — Delete the project and its `.cs` files in `spikes/analyzer-hot-paths/`.
- Keep `findings.md` and `results-2026-12-15.md` where they are. Add the commit that holds the code to `findings.md`.
- Reword the Design line to "re-measure before caching".
- RR-packaging-07 — Delete `spikes/partial-properties-csharp13/`, the empty roadmap and its link in `documentation/developer/overview.md`.
- Optionally delete `documentation/developer/conceptual/partial-properties-field-keyword.md` and `spikes/overview.md`.
- Check that each place still looks as described before changing it. Change only what this card names. Stop before a release.

## Session

- Implementation on 2026-12-27 in the task 077 claim. Verified the four Design citations and the analyzer reference. Both optional pages had no incoming links outside kanban.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:21:21Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session a29c8d21-4f15-4239-a414-837700a1cc4f, max-turns 200, artifacts verdict.json — 2026-12-26T17:22:54Z

## Results

Removed the finished analyzer benchmark and obsolete partial-properties experiment, including the copied analyzer logic and outdated generator instructions. The findings now identify the commit containing the benchmark. All five citations and the raw results remain intact. Removed the empty roadmap, its navigation entry and both optional pages. The only analyzer changes are Design comments about when to measure again.

### How to validate

- Smoke — List tracked files with `git ls-files spikes` and follow the findings link from the file name analyzer reference to the raw results.
- Expect — Only `findings.md` and `results-2026-12-15.md` remain. Both links resolve. Verified all five citations, unchanged raw results and the benchmark tree at `44b8c0991`. No references to removed pages remain outside kanban.
- `./bin/dev build` passed with zero warnings and zero errors.
- No tests changed. The following analyzer suite files lack the `#if !JARIBU_MULTI` guard and run in CI.
  - `tests/timewarp-source-generators-analyzer-tests/analyzer-failure-tests.cs` — suite only.
  - `tests/timewarp-source-generators-analyzer-tests/file-scope-rule-tests.cs` — suite only.
  - `tests/timewarp-source-generators-analyzer-tests/global-usings-rule-analyzer-tests.cs` — suite only.
  - `tests/timewarp-source-generators-analyzer-tests/package-scope-matrix-tests.cs` — suite only.
  - `tests/timewarp-source-generators-analyzer-tests/program.cs` — suite only.
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-exemptions-analyzer-tests.cs` — suite only.
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-naming-analyzer-tests.cs` — suite only.
  - `tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-test-fixture.cs` — suite only.
- `ganda repo audit --fix` passed with 44 checks, 0 failures and 3 warnings. The two unmatched paths came from .editorconfig and an earlier review record.

### Review disposition

- Round 1, effort 3, roster `general`. Reviewed commit `57b65d714`. Files are under `review/`.
- Outcome: accepted-exceptions. 0 open, 0 fixed, 2 wontfix (both nit).
- M1 (nit, wontfix): the comment at `.github/workflows/workflow.yml:56` still lists the spike as a net11.0 target. The card says to change only what it names.
- M2 (nit, wontfix): the `spikes` entry in `kebab-path-names.prune` at `.editorconfig:301` is no longer needed. Same reason.
- The restatement matches the task. No misread.

## Review

- Round 1: Done
