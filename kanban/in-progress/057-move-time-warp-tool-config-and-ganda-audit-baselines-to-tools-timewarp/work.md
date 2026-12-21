# Work — 057 Move TimeWarp tool config and Ganda audit baselines to .tools/timewarp

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure: save `tools-timewarp-path-migration.sh` outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the Allowed updates edits, one commit, then post-checks Q1 to Q9; record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a stopping `paths-ignore` filter, a failed pre-check, or a stopping Allowed updates match, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write `### Migration evidence`: the plan lines, then one line per check id with its kind and result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json`, and `.timewarp/region-annotations-baseline.json` are missing.
- Recheck first: test those conditions in the claimed worktree before changing anything.

## Results

Moves this repository's two tracked TimeWarp tool files from the legacy `.timewarp/` directory to the vendor-qualified `.tools/timewarp/` paths, per the tools-timewarp-paths repo change spec (timewarp-flow migration specification revision 2): `.timewarp/dev.jsonc` → `.tools/timewarp/dev-cli/dev.jsonc` and `.timewarp/suppression-baseline.json` → `.tools/timewarp/ganda/audit/suppression-baseline.json`. Both are 100% renames with bytes and mode unchanged; no key, value or baseline entry changed. The only other edit is the Design-region comment in `tools/dev-cli/endpoints/workflow-command.cs` that named the moved `dev.jsonc`, now naming its canonical path (Allowed updates: a code comment naming a moved legacy path). The other four mapped files were never tracked (`missing`). Git hooks (`.githooks/`, `core.hooksPath`), `.gitignore`'s `/.timewarp/signals/` entry and the workflow are untouched. No package bump and no release.

### How to validate

Smoke: in a checkout of the branch, run `git ls-tree -r HEAD -- .timewarp .tools`, `ganda repo audit --verbose`, and `./bin/dev build`.

Expect: no `.timewarp/` file is tracked; `.tools/timewarp/dev-cli/dev.jsonc` (blob c18b01d7) and `.tools/timewarp/ganda/audit/suppression-baseline.json` (blob 094a1ec6) are; the audit passes with `analyzer-suppressions` at 38 suppressions, none above the baseline; a pull request that changes only `readme.md` still classifies as `Full build` (proves DevCli reads the canonical `dev.jsonc`, since the shared default treats `readme.md` as non-build).

Gates (this tree):

- `./bin/dev build` — succeeded, 0 warnings, 0 errors.
- Test files: none added or edited. The production edit is a comment in `tools/dev-cli/endpoints/workflow-command.cs`; no test file names `WorkflowCommand` or `workflow-command`, so no covering test file exists to run (`./bin/dev test` has no `files` parameter). CI runs the full suite.
- `ganda repo audit --fix` — exit 0, 44 passed, 0 failed, 0 warnings. `--fix` changed no tracked file (it wrote the ignored `.vscode/settings.json`, clearing the advisory vscode-window-icon warning).

### Migration evidence

```text
Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161
Procedure: tools-timewarp-path-migration.sh blob 0e503cd45e4fc1e161820052f57c73676cb2a9af, saved to /tmp/ttp-tsg.sh
Plan:
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: missing => none
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: missing => none
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
Apply: result: moved 2, removed 0 identical legacy copies (exit 0)
Checks:
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; merge-base --is-ancestor 23859d8d exit 0
- P2 ran: Directory.Packages.props:23 TimeWarp.Nuru.DevCli Version="4.0.0-beta.26" (tools/dev-cli references it through CPM, no own version)
- P3 ran: origin/HEAD caf557e8 tracks .timewarp/dev.jsonc 100644 c18b01d78764136d0649f76ed5fccfba6fbdb503 and .timewarp/suppression-baseline.json 100644 094a1ec63920256a96505e88b6f0909d99b98d91; no .tools/ file tracked
- P4 n/a: ganda.jsonc is not tracked
- P5 ran: ttp classify from root and source/, scratch detached worktree at 6276b8d: readme.md and assets/probe.txt (dev.jsonc buildPaths) pull_request => build; kanban/overview.md pull_request => skip, push => build; documentation/probe.md pull_request => skip; no conflict warning, no "could not be read"
- P6 ran: ganda repo audit --verbose passes (42 passed, 0 failed, 1 advisory vscode-window-icon warning); analyzer-suppressions 38, none above the baseline; source-file-line-cap pass; source-comments skip (off); region-annotations pass
- P7 ran: ttp refs — one match, tools/dev-cli/endpoints/workflow-command.cs:16 (comment naming .timewarp/dev.jsonc); no .tools/ match
- P8 ran: ttp triggers exit 0; workflow.yml pull_request runs for every legacy path (no-filter); workflow.yml push skips every legacy path (paths filter); no => stop, no => needs line
- P9 source review: workflow-command.cs:16 is a Design-region code comment naming a moved legacy path (replace with canonical path); no paths-ignore filter; no dev.jsonc entry names .tools or .timewarp; no code, test, build item or script reads a legacy path (.gitignore /.timewarp/signals/ stays); no ganda.jsonc, so worktree.onCreate is not declared
- Q1 ran: ttp check — both canonical files keep mode 100644 and their origin/HEAD blobs; check: pass
- Q2 ran: git diff -M --stat origin/HEAD...HEAD — dev.jsonc and suppression-baseline.json renames at 100%; workflow-command.cs 1 line comment edit; the rest is kanban/ task 057 files (task.md from the claim, work.md)
- Q3 n/a: ganda.jsonc is not tracked
- Q4 ran: same probes as P5 at the migration commit 0f94dad, root and source/: identical decisions (readme.md and assets/** build, kanban and documentation skip, push build); no conflict warning
- Q5 ran: Q4 ran in the claimed linked worktree and in a scratch linked worktree, root and nested; Q3 clean-clone part n/a (no ganda.jsonc)
- Q6 ran: ganda repo audit --verbose passes; analyzer-suppressions 38, line-cap, source-comments, region-annotations results equal P6 (dev-audit moved SKIP -> PASS only because the diff now holds a build path); ratchet probe `#pragma warning disable CA1822` appended to source/timewarp-source-generators-code-fixes/comment-region-code-fix-provider.cs fails analyzer-suppressions and names .tools/timewarp/ganda/audit/suppression-baseline.json; probe reverted, tree clean. No line-cap baseline to probe.
- Q7 ran: base 6276b8d to an apply-only commit (the two renames only): pull_request => build ("Build path changed: .timewarp/dev.jsonc"), push => build, root and source/; migration commit to a probe changing only .tools/timewarp/dev-cli/dev.jsonc (a JSONC comment line): pull_request => build, "Build path changed: .tools/timewarp/dev-cli/dev.jsonc"
- Q8 ran: ttp triggers exit 0; pull_request runs for every canonical path as P8 did for legacy; push decisions equal P8 (skip both namespaces)
- Q9 n/a: worktree.onCreate is not declared (no ganda.jsonc)
- Q10 host: see the walk's audit and attest step and the pull request checks
- Q11 after merge: Flow 273. Note: the push filter skips both namespaces (P8/Q8), so the merge commit's moved paths alone start no push workflow; the merge commit also holds tools/dev-cli/endpoints/workflow-command.cs, which tools/** matches.
```

Probe logs (outside the checkout, not committed): /tmp/t057/p5.log, /tmp/t057/q4.log, /tmp/t057/p6.log, /tmp/t057/q6.log, /tmp/t057/q6probe.log.

### Review

Round 1 (general, effort 1) was clean. There were 0 bugs, 0 suggestions and 0 nits, with 0 open, fixed or wontfix. Both moves preserve blob IDs and modes, and the workflow comment names the correct path. The recorded classifier and suppression probes cover both consumers. Q10 remains with the host and Q11 follows merge.

See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

## Session

- Round 1 general reviewer, Codex session 01a297e4-7516-73e1-aaa3-1cc484e04194, effort 1, uncapped. The paths helper checked tracked references.

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 636a39f3-0124-436e-aa75-eebfc0c57427, max-turns 500, Done — 2026-12-21T09:17:19Z
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T09:18:29Z

## Review

- Round 1: Done
