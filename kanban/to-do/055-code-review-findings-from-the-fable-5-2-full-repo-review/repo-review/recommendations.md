# Recommendations — TimeWarpEngineering/timewarp-source-generators @ 8c07230

**Proposal only.** These T numbers are local to this review, not kanban IDs. No product change or remediation task was made. See [dispositions](disposition.md), [index](findings.md), [original review mapping](synthesis.md) and [proposed architecture](proposed-architecture.md).

Start with **T1**: an analyzer that throws can currently pass a no-diagnostics assertion. Then protect users from invalid edits (T2) and incorrect naming feedback (T3). T4 unblocks reliable file-policy regressions. T6 and T7 have no harness prerequisite. Before any automated TWA0023 rename, settle the receiver and declaration cases in T3.

| # | Task | Depends on | Finding |
|---|---|---|---|
| T1 | Fail the analyzer driver on AD0001 before filtering diagnostic IDs. Add a throwing analyzer and exercise both entry points. | — | RR-x-02 |
| T2 | Make TWA0055 edits compile and retain comments. Use in for ref readonly; suppress unsafe await edits, including inside lock. Compile fixed fixtures, check trivia, tabs, CRLF and fix-all. | T1 | RR-x-01, RR-base-02 |
| T3 | Classify explicit extension receivers separately. Pin lambda, local-function, extension-block and partial counts before changing dispatch. Cover catch, records, out-var and deconstruction; pin operator behavior without assuming an exemption. | T1 | RR-x-03, RR-stem-02, RR-stem-03 |
| T4 | Let fixtures vary global and per-tree settings and generator input paths. Assert TW0001 on an invalid filename and its absence on an excluded file. Keep smoke coverage distinct. | T1 | RR-harness-03, RR-files-04 |
| T5 | Replace the two unsafe wildcard conversions with bounded literal-safe basename matching. Keep existing separators and wildcard vocabulary. Verify parentheses, brackets and ordinary exclusions on both rules. | T4 | RR-files-01 |
| T6 | Qualify emitted framework references with global:: and compile the marker with shadow namespaces. Retain the friend-assembly isolation pair. | — | RR-x-05 |
| T7 | Make a failed trusted-publishing probe fail its job. Test success and failure separately from release fallback. | — | RR-x-06 |
| T8 | Require exact simple names and nonblank reasons on both analyzer opt-outs. Add suffixed look-alikes and exact-name fixtures. | T1 | RR-base-01 |
| T9 | Bound output checks to known source roots. Share segment mechanics; preserve rule-specific lists and unknown-root behavior. Test ancestor bin/obj/goldens separately from genuine output, including relative paths. Pin package-source scope per rule before widening exclusions. | T4 | RR-files-02, RR-files-03, RR-x-13, RR-comments-02 |
| T10 | Parse region names once from directive tokens. Exercise spaced directives, nested contexts, trivia/fixer parity and a headerless generated Purpose fixture. | T1 | RR-x-10, RR-comments-03, RR-comments-04 |
| T11 | Delete the local metadata target and converter. Assert exactly one populated CommitDate from Build.Tasks in a normal repository build. | — | RR-pipeline-01 |
| T12 | Enforce fixed date component widths for parenthesized dates, not calendar validity. Test malformed widths against dates, bare task IDs, child IDs and the required size matches. Fact-route outcome, no third round. | T1 | RR-x-14 |
| T13 | Handle discarded framework ConfigureAwait chains consistently with the fix provider, or withhold the action. Check exactly one base invocation; retain intentional consumption. Remove the redundant Object walk with override regressions. | T2 | RR-x-04, RR-base-03 |
| T14 | Reject unknown explicit workflow modes. Distinguish inconclusive searches and idempotent pushes in status output. Retire the no-op sample verifier and obsolete pack script after checking callers. | — | RR-pipeline-04, RR-x-07, RR-pipeline-03 |
| T15 | Make the inherited CSharp reference private in the packable project. Check the nuspec, two analyzer DLLs, props and absence of runtime output. | — | RR-x-08 |
| T16 | Normalize the single shared repository root, compare evaluated paths across imports and remove unused CLI packaging props once verified. | — | RR-x-11 |
| T17 | Measure incremental step reuse, configured import allocations and same-name interface lookups. Hoist repeated work only where worthwhile; compare diagnostic parity before changing TW0001 registration. | T3, T4 | RR-x-09, RR-stem-04 |
| T18 | Correct documentation for marker generation, enabled diagnostics, workflow link and entry points. Replace unsupported performance promises with verified behavior. | — | RR-x-12 |

## Limits

Six independent boundary reviews, 30 first-round verdicts and 11 second-round verdicts. All round challenges used a different model from the original reviewer. Four merged rows follow their surviving claims. RR-x-14 was discovered at the two-round limit; [its disposition](disposition.md#rr-x-14--fact-route-outcome) records the subsequent static fact check, not a round verdict. RR-comments-01 was rejected: sizes deliberately match. No remediation for that claim.

Final unique outcomes: 22 accepted, 9 revised, 1 rejected. No unresolved routes or drift. Evidence and proposed checks are static; see [coverage](coverage.md) for samples, exclusions and unverified historical runs. No timing win or compilation result is claimed from this review.

Status: complete
