# Review framework — task 055-007

**Date:** 2026-12-15
**Host task:** kanban/in-progress/055-007-make-ci-probes-and-workflow-outcomes-truthful/
**Diff scope:** branch `task/055-007-make-ci-probes-and-workflow-outcomes-truthful` vs `master` (`git diff master...HEAD`, 907 lines). Product edits are the CI workflow, the probe script, dev-cli workflow/verify-samples/test routes, the `tools/dev-cli/ci/` classifiers, and the new dev-cli test console. `source/Directory.Build.props` version bump is the audit `released-version` fix in `93508be`.
**Plan / brief:** Task 055-007. Make a failed trusted-publishing probe, an invalid workflow mode, and a skipped or unconfirmed publish stop claiming success. Keep the release OIDC-to-secret fallback and PR classification. Parent review T7 and T14 (RR-x-06, RR-pipeline-04, RR-x-07, RR-pipeline-03), narrowed by that review's disposition.
**Effort:** 3 (by-diff, 907 lines). Roster axes: general only.
**Reviewer roster:** general
**Session IDs:** reviewer grok session `01a2792f-8368-7193-a982-a4a721b0b77b` (2026-12-15). Implementer sessions are on `task.md`.

## Budget (by-diff)

- Lines changed: 907
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Apply the `tw-review-standards` **Evidence policy** and **Review rubric**
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
