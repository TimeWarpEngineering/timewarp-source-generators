# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 8431778093ff1029d61dd910e655dbd77f9d42b5..fb6a31949db42320ddd2fc1d7cff7bf8df55a0cf
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/releases.md:7

Opportunity. The release notes do not mention this behavior change. Trigger (produced): a consumer upgrades to the unreleased 1.0.0-beta.24 and reads its section, which has entries for tasks 065, 070, 073 and 074 but none for 075. Impact: consumers are not told that TWA0023 now skips every type in System.Collections and its child namespaces, plus IGrouping, ILookup, IOrderedEnumerable and Lazy, so they keep opt-outs and container-suffixed names they no longer need. Fix: add one short paragraph under 1.0.0-beta.24 that states the new test and the four added types, says comparers and enumerators are included, and says matching [TypeStemIdentifier] attributes and pragmas can be deleted. Recurrence: none proposed; this is judgment about what consumers notice.

### M2 — Severity: suggestion — Status: open

- Location: tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-exemptions-analyzer-tests.cs:346

Opportunity. The hand-rewritten exemption list has no regression test for several names it carries over. Trigger (produced): a later edit drops or mistypes a name in the switch at type-stem-skip-set.cs:34-46. Impact: no TWA0023 case declares a role-named identifier of type Task, ValueTask, Span, ReadOnlySpan, Memory, ReadOnlyMemory, Tuple, ValueTuple or IQueryable, so the suite stays green while consumers get new warnings. The current code is correct: a targeted check, run because simple-name matching could have stopped skipping tuples and high-arity types, executed a throwaway runfile (dotnet run check.cs with the built analyzer DLL and Roslyn 5.12.0). It gave no diagnostic for Task, Task<int>, ValueTask<int>, Memory, Span, ReadOnlySpan, IQueryable, Tuple, ValueTuple, a named tuple, a nullable tuple and a nine-element tuple, and reported a System.Version control. Fix: add one Clean case that declares parameters of these types with role names, including a tuple of more than seven elements and both the plain and generic Task and ValueTask. Recurrence: that test.

## Reviewer notes

Reviewed the full diff against the task and the implementer's restatement: type-stem-skip-set.cs, its only caller in type-stem-identifier-analyzer.cs, the reference page, the new tests, the test driver and the recorded results.

The namespace test is exact. It accepts System.Collections and names starting with 'System.Collections.', so System.CollectionsExtra and a namespace such as App.System.Collections are not exempt. A derived type is still checked under its own name. All names from the old list are either under System.Collections or present in the new switch, and the four requested types are added. The three arity loops and the duplicated Design list are gone. Comparers and enumerators are exempt, as the task allows, and the reference page says so.

The new tests are not passing on unbound types, because the driver throws when a snippet does not compile. The substitute SortedSet declaration is acceptable because the rule matches on namespace.

Tuples, delegates and high-arity types were the one suspected regression. A targeted check on the built analyzer showed they are still skipped.

Two suggestions remain: a missing release note (M1) and missing tests for carried-over names (M2). IOrderedQueryable is still checked although IQueryable is exempt. The task lists its additions exactly, so I did not raise that as a finding.
