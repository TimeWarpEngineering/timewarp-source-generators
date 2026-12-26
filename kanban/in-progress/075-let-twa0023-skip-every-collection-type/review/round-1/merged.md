# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 8431778093ff1029d61dd910e655dbd77f9d42b5..fb6a31949db42320ddd2fc1d7cff7bf8df55a0cf
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/releases.md:7

Opportunity. The release notes do not mention this behavior change. Trigger (produced): a consumer upgrades to the unreleased 1.0.0-beta.24 and reads its section, which has entries for tasks 065, 070, 073 and 074 but none for 075. Impact: consumers are not told that TWA0023 now skips every type in System.Collections and its child namespaces, plus IGrouping, ILookup, IOrderedEnumerable and Lazy, so they keep opt-outs and container-suffixed names they no longer need. Fix: add one short paragraph under 1.0.0-beta.24 that states the new test and the four added types, says comparers and enumerators are included, and says matching [TypeStemIdentifier] attributes and pragmas can be deleted. Recurrence: none proposed; this is judgment about what consumers notice.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: tests/timewarp-source-generators-analyzer-tests/type-stem-identifier-exemptions-analyzer-tests.cs:346

Opportunity. The hand-rewritten exemption list has no regression test for several names it carries over. Trigger (produced): a later edit drops or mistypes a name in the switch at type-stem-skip-set.cs:34-46. Impact: no TWA0023 case declares a role-named identifier of type Task, ValueTask, Span, ReadOnlySpan, Memory, ReadOnlyMemory, Tuple, ValueTuple or IQueryable, so the suite stays green while consumers get new warnings. The current code is correct: a targeted check, run because simple-name matching could have stopped skipping tuples and high-arity types, executed a throwaway runfile (dotnet run check.cs with the built analyzer DLL and Roslyn 5.12.0). It gave no diagnostic for Task, Task<int>, ValueTask<int>, Memory, Span, ReadOnlySpan, IQueryable, Tuple, ValueTuple, a named tuple, a nullable tuple and a nine-element tuple, and reported a System.Version control. Fix: add one Clean case that declares parameters of these types with role names, including a tuple of more than seven elements and both the plain and generic Task and ValueTask. Recurrence: that test.

## Reviewer summary

Round 1 review of task 075 at fb6a319: the code does what the task asks and I found no bugs. Two suggestions are open, so this goes back for a small fix pass.

TWA0023 now skips every type in System.Collections and the namespaces below it. The other exemptions match on namespace and simple name at any arity, and IGrouping, ILookup, IOrderedEnumerable and Lazy are added. The implementer's restatement matches the task, so there is no misread to record.

M1: documentation/releases.md has no entry for this change under the unreleased 1.0.0-beta.24. M2: the skip list was rewritten by hand, but no test covers the Task, Span, Memory, tuple or IQueryable names in it.

I ran one targeted check and no gates. A throwaway script outside the repository loaded the already built analyzer and ran it on one compiling snippet, because simple-name matching could have stopped skipping tuples and high-arity types. Everything expected to be exempt stayed silent, and a System.Version control parameter reported. I first ran the script with the wrong Roslyn version and against unrelated DLLs, and those attempts failed to load the analyzer. The clean result came after matching Roslyn 5.12.0. The script is deleted.

The recorded results cover the change: the build is clean, 172 analyzer cases pass, and the audit has zero failures and two warnings. I added one session line to work.md. The disposition is still to be written after the fix pass.

## Reviewer detail

fix pass needed for open findings M1 M2
