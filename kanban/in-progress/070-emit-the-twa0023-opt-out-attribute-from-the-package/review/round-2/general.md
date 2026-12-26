# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 26e95ee24b7d3ecbf2ec572c10be2351e2505296..91e64d1096a2695b94a5c706df55bdbbcc4b0868
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: documentation/developer/reference/source-generators/overview.md:3

Opportunity (documentation drift caused by this change). Trigger (produced): four overview pages still described the old OmitsBaseCallAttributeGenerator, its old file name, or a single emitted marker. Impact: readers were told the TWA0023 attribute is not supplied. Fix: name OptOutAttributeGenerator and OptOutAttributes.g.cs, list both attributes, and link TWA0023 beside TWA0055. Resolved in de01a27: all four pages now describe both attributes, the generator and hint names match the source, and the rule links resolve. Older release notes were left as history. Recurrence: a test comparing the reference page with the generator names remains an optional idea and is not required here.

### M2 — Severity: suggestion — Status: fixed

- Location: documentation/releases.md:7

Opportunity. Trigger (produced): the unreleased beta.24 section had no entry for the new consumer-visible attribute. Impact: repositories with their own copies were not told they can delete them. Fix: add a beta.24 entry for task 070. Resolved in de01a27: the entry names the internal TimeWarp.SourceGenerators.TypeStemIdentifierAttribute and its three targets, says existing copies keep working by simple name, and says they can be deleted when convenient by importing the namespace. Recurrence: none proposed; this is a judgment about what consumers need to know.

## Reviewer notes

Reviewed the fix delta 26e95ee..91e64d1, which touches five documentation files and the task kitchen and no source or tests. Compared each changed statement with opt-out-attribute-generator.cs and the TWA0023 analyzer: the generator name, hint name, namespace, attribute targets, embedded and internal visibility, global:: qualification, nonblank reason and exact simple-name matching are all described correctly. Checked that the analyzer pages the new links target exist, and searched outside the kanban folder for the old generator and file names, with no hits. The older release notes are unchanged. The recorded results cover the fix pass with a build, a link and name check, and an audit, so I ran no gates. Conclusion: M1 and M2 are fixed, with no new findings.
