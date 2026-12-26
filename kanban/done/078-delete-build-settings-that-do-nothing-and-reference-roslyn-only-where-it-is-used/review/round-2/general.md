# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a6068bc47835692a3e7e7a61bef1cfe6541a28dd..ced5cbcf69ad2c1ac83ae7793e6d4b57fad965fe
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: Directory.Build.props:75

Opportunity (deletion). The added `And '$(CommitHash)' != 'unknown'` had no effect, because the pinned TimeWarp.Build.Tasks 2.0.1-beta.5 leaves CommitHash empty when git fails. Fixed in 37030f9: the condition is again `'$(CommitHash)' != '' And $(_CommitDateAttributeCount) != 1`. work.md now records under Spec corrections and Results that beta.5 already resolved RR-packaging-11, and the `CommitHash=unknown` validation step was replaced with an empty-hash pass and a real-hash failure.

## Reviewer notes

Reviewed the delta since round 1 (a6068bc..ced5cbc): the M1 fix commit 37030f9, the merge 091715e of master 8bdf03f, and the kitchen record.

M1 fix: the dead condition is gone, and a nonempty hash still requires exactly one CommitDate. No reference to the `unknown` hash remains in the product tree.

Merge: a remerge diff shows one hand-resolved product file, tools/dev-cli/endpoints/test-command.cs. The resolution takes master's `repoRoot` local and drops the DOTNET_ROLL_FORWARD call, which is what the card asks for. The Design region no longer mentions the variable, and .config/dotnet-tools.json sets rollForward to true for dotnet-coverage. The other product changes in the delta come from master unchanged, so I did not review them again as part of this task.

Branch against master: the remaining product diff is limited to the rows the card names. The 28 removed suppression baseline entries match the removed suppressions.

Record: Results covers the post-merge self-install, build, dev CLI tests under coverage and audit. The full test run is left to CI. The implementer's restatement matches the task, so there is no misread to record. No new findings.
