# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 07045660a41a742520dfef9998ceeb5c49e47bc9..42a8ef4dfd7f4473af3e6036d5022fde5bd5a3a1
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-source-generators-analyzer-tests/analyzer-test-driver.cs:68

Opportunity. The allowCompileErrors parameter on both RunGenerators overloads and on AnalyzeTreeAsync (line 121) has no caller that passes it. Trigger (produced): a search of the test project finds the opt-out used only through AnalyzeAsync. Impact: three unused ways to switch off the new check; no wrong behavior today. Fix: delete the parameter from those three signatures and always check there. Recurrence: none needed; add the parameter back when a case needs it. Wontfix rationale: the default is strict, the card asks for an explicit parameter in the driver, and a fix pass is not worth it for this.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-source-generators-analyzer-tests/global-usings-rule-analyzer-tests.cs:226

Opportunity. With enableTw0007 gone, EnabledByDefault_Should_ReportWithoutEnablement runs the same snippet and path as NamespaceFirstFileScopedUsing_Should_ReportTw0007 and asserts less. Trigger (produced): the two cases now make the same driver call. Impact: one redundant case; no coverage is lost. Fix: delete the EnabledByDefault case and its Cases entry. Recurrence: none needed. Wontfix rationale: the name still documents the default-on contract, and the TWA0023 and TWA0053 test classes keep the same kind of case.

## Reviewer summary

Reviewed task 066 at 42a8ef4 against the card and the implementer's restatement. The two match, so there is no misread to record. The change does what the card asks:
- The shared driver throws on compiler errors, right after the AD0001 check. Generator output is checked too, once the generated sources are added.
- TW0007 tests use AnalyzeAsync and a Cases list. Both GetDiagnosticsAsync overloads, the unused constructor, CleanBound, ErrorsOf, ErrorCount, enabledIds and enableTw0007 are gone.
- The console exits 1 before running any case when a *_Should_* method is not registered.

Only three TWA0055 table rows and the opt-out regression test allow compiler errors. All three rows still assert a report, so they cannot pass by staying silent. The other snippet repairs keep their original assertions.

There are no bugs. I recorded two nits as wontfix: opt-out parameters nobody uses, and one TW0007 case that is now redundant. The disposition is accepted-exceptions and is written in work.md, left unstaged.

I ran no build, test or audit. The recorded results show a clean build, 166 of 166 cases passing, an omission smoke test that exited 1, and an audit with zero failures and three warnings.

The branch is behind master. A read-only merge-tree reported no conflict, and I read master's changes to the analyzer tests and saw nothing that breaks the new checks. The merged result has not been built or tested, so CI should confirm it.
