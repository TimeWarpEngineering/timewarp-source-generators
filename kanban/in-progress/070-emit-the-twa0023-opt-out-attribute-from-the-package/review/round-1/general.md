# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: e81978e9453af7fd7c819c222fba06eb757e3ba7..26e95ee24b7d3ecbf2ec572c10be2351e2505296
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/reference/source-generators/overview.md:3

Opportunity (documentation drift caused by this change). Trigger (produced): the rename and second marker leave four pages false. (1) documentation/developer/reference/source-generators/overview.md:3-21 still heads the section OmitsBaseCallAttributeGenerator, says it adds OmitsBaseCallAttribute.g.cs, and shows only one attribute. (2) documentation/developer/reference/overview.md:16 says the package generates one source file, OmitsBaseCallAttribute.g.cs. (3) documentation/overview.md:26 and (4) documentation/developer/conceptual/overview.md:15 say the package generates no source except the OmitsBaseCall marker attribute. Impact: a reader looks for a generator and a file that no longer exist, and is told the TWA0023 attribute is not supplied, so repositories keep their own copies. Fix: name OptOutAttributeGenerator and OptOutAttributes.g.cs, show or list both attributes, and link TWA0023 beside TWA0055. Leave the older releases.md entries alone, since they are history. Recurrence: a test that checks the generator name and hint name in the reference page against the generator would catch a later rename.

### M2 — Severity: suggestion — Status: open

- Location: documentation/releases.md:3

Opportunity. Trigger (produced): source/Directory.Build.props sets version 1.0.0-beta.24, the latest release is beta.23, and the beta.24 section lists only task 065. This change adds a consumer-visible attribute with no entry. Impact: the repositories that carry their own copies are not told that the package now supplies the attribute and that the copies can be deleted. Fix: add a short beta.24 entry for task 070 saying the package emits an internal TimeWarp.SourceGenerators.TypeStemIdentifierAttribute for fields, properties and parameters, that existing copies still work by simple name, and that they can be deleted when convenient. This does not cut a release. Recurrence: none proposed; this is a judgment about what consumers need to know.

## Reviewer notes

Reviewed the full diff against origin/master, the task spec, the goal restatement and the recorded results. Generator: the emitted source is fully global:: qualified, internal and embedded, targets field, property and parameter, and takes a required reason. The hint name and class rename have no stale code references. Analyzer: unchanged, still exact simple name plus a nonblank constant reason. Consumers: searched the local org master checkouts; existing copies live in other namespaces and no consumer imports TimeWarp.SourceGenerators, so I found no duplicate type or ambiguous name. Tests: the new case covers all three targets, a blank reason, and a legacy copy compiled beside the generated marker; the InternalsVisibleTo check now uses the new attribute too. No test was weakened. The record in work.md covers the change, and I ran no gates. The restatement matches the task. Conclusion: no bugs, and two open documentation suggestions: stale overview pages (M1) and a missing release note (M2).
