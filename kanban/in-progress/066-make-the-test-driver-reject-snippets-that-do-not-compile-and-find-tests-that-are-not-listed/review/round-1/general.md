# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 07045660a41a742520dfef9998ceeb5c49e47bc9..42a8ef4dfd7f4473af3e6036d5022fde5bd5a3a1
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tests/timewarp-source-generators-analyzer-tests/analyzer-test-driver.cs:68

Opportunity. The allowCompileErrors parameter on both RunGenerators overloads and on AnalyzeTreeAsync (line 121) has no caller that passes it. Trigger (produced): a search of the test project finds the opt-out used only through AnalyzeAsync. Impact: three unused ways to switch off the new check; no wrong behavior today. Fix: delete the parameter from those three signatures and always check there. Recurrence: none needed; add the parameter back when a case needs it. Wontfix rationale: the default is strict, the card asks for an explicit parameter in the driver, and a fix pass is not worth it for this.

### M2 — Severity: nit — Status: wontfix

- Location: tests/timewarp-source-generators-analyzer-tests/global-usings-rule-analyzer-tests.cs:226

Opportunity. With enableTw0007 gone, EnabledByDefault_Should_ReportWithoutEnablement runs the same snippet and path as NamespaceFirstFileScopedUsing_Should_ReportTw0007 and asserts less. Trigger (produced): the two cases now make the same driver call. Impact: one redundant case; no coverage is lost. Fix: delete the EnabledByDefault case and its Cases entry. Recurrence: none needed. Wontfix rationale: the name still documents the default-on contract, and the TWA0023 and TWA0053 test classes keep the same kind of case.

## Reviewer notes

Read the full test diff, the driver, the console entry point, the failure tests, the TWA0023 and TWA0055 fixtures, the generator tests and the work.md record, and compared them with the card and the restatement.

Correctness: AD0001 and generator exceptions are checked first, so their specific errors still surface, and compiler errors throw next. The generator path checks the compilation after generated sources are added, so generated types resolve. The deleted local checks are covered: the code-fix harness re-analyzes both the original and the fixed source through the strict driver, and the marker generator tests go through AnalyzeAsync. The shebang case is parsed as a file-based program.

Snippet repairs: partial types, global using order and the System.Runtime reference leave the assertions unchanged. The three CS0201 rows that opt out still expect a report.

Startup check: it compares method identity across all declared methods, including private and nested ones, and skips compiler-generated lambda and local function names. Removing the Wrap helpers was needed for that comparison to work.

Record: Results covers the build, the 166-case run, the omission smoke test and the audit, which is enough for this change.

Master: its newer changes to the analyzer tests only touch the package scope matrix, whose snippets are unchanged and whose method is registered. A read-only merge-tree reported no conflict.

Conclusion: no bugs, and two nits recorded as wontfix.
