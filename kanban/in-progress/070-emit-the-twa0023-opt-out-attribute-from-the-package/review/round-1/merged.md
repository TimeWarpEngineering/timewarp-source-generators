# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: e81978e9453af7fd7c819c222fba06eb757e3ba7..26e95ee24b7d3ecbf2ec572c10be2351e2505296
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
- Location: documentation/developer/reference/source-generators/overview.md:3

Opportunity (documentation drift caused by this change). Trigger (produced): the rename and second marker leave four pages false. (1) documentation/developer/reference/source-generators/overview.md:3-21 still heads the section OmitsBaseCallAttributeGenerator, says it adds OmitsBaseCallAttribute.g.cs, and shows only one attribute. (2) documentation/developer/reference/overview.md:16 says the package generates one source file, OmitsBaseCallAttribute.g.cs. (3) documentation/overview.md:26 and (4) documentation/developer/conceptual/overview.md:15 say the package generates no source except the OmitsBaseCall marker attribute. Impact: a reader looks for a generator and a file that no longer exist, and is told the TWA0023 attribute is not supplied, so repositories keep their own copies. Fix: name OptOutAttributeGenerator and OptOutAttributes.g.cs, show or list both attributes, and link TWA0023 beside TWA0055. Leave the older releases.md entries alone, since they are history. Recurrence: a test that checks the generator name and hint name in the reference page against the generator would catch a later rename.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/releases.md:3

Opportunity. Trigger (produced): source/Directory.Build.props sets version 1.0.0-beta.24, the latest release is beta.23, and the beta.24 section lists only task 065. This change adds a consumer-visible attribute with no entry. Impact: the repositories that carry their own copies are not told that the package now supplies the attribute and that the copies can be deleted. Fix: add a short beta.24 entry for task 070 saying the package emits an internal TimeWarp.SourceGenerators.TypeStemIdentifierAttribute for fields, properties and parameters, that existing copies still work by simple name, and that they can be deleted when convenient. This does not cut a release. Recurrence: none proposed; this is a judgment about what consumers need to know.

## Reviewer summary

Round 1 review of task 070 at 26e95ee. The code does what the card asks. The renamed OptOutAttributeGenerator emits an internal, embedded TypeStemIdentifierAttribute for fields, properties and parameters beside OmitsBaseCallAttribute, and the analyzer still matches by exact simple name. I found no code defects. A search of the local TimeWarp master checkouts found no existing copy in the TimeWarp.SourceGenerators namespace, and no consumer import of that namespace that would make the short attribute name ambiguous. The implementer's goal restatement matches the task, so there is no misread to record.

Two documentation suggestions are open. M1: four overview pages still describe the old generator, its old file name, or a single emitted marker. M2: the unreleased beta.24 release notes do not mention the new attribute.

I ran no build, tests or audit. I relied on the recorded results: build clean, 167 cases passed, audit with 45 checks passed and two advisory warnings. I added a short review status to work.md and left it unstaged. The branch is 9 commits behind master by the local ref. PR #84 (task 067), listed as open, also edits documentation overview pages, so the M1 fix may conflict with it.

## Reviewer detail

fix pass needed for open findings M1, M2
