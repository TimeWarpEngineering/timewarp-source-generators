# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: af72504119cf3dbce6d6b6fe7c085a1f046124e2..cba843355e7c9386ff494c8db222e7c4e29acc3e
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/reference/analyzers/comment-region-analyzer.md:22

Opportunity (documentation drift caused by this change). The page says of allowed_prefixes: "The analyzer also splits on `;`, but in an `.editorconfig` file the compiler ends the value at the first `;`". documentation/developer/reference/analyzers/override-calls-base-analyzer.md says the same of exempt_methods, in the paragraph just above its exempt_methods example at line 51. Trigger (produced): this commit makes both analyzers split on `,` only (comment-region-analyzer.cs:163, override-calls-base-analyzer.cs:121), so both sentences are now false. Impact: the reference pages describe a separator that no longer exists, which is the misleading hint the card set out to remove. Fix: in both pages, delete the claim that the analyzer also splits on `;`. Keep the fact that the compiler ends an .editorconfig value at the first `;`, and the comma-separated wording. The older entries in documentation/releases.md are release history and stay as they are. Recurrence: none proposed; this is a one-time wording fix.

### M2 — Severity: nit — Status: open

- Location: source/timewarp-source-generators/override-calls-base-analyzer.cs:16

Opportunity. The Design region still says "Destructors are MethodKind.Destructor, not Ordinary." That sentence explained the `method.MethodKind != MethodKind.Ordinary` guard, which this commit deletes. Trigger (produced): reading the Design region after this change. Impact: the recorded reason points at a check that is no longer in the file, while destructors are now out only because the action registers SyntaxKind.MethodDeclaration. Fix: replace the sentence with the real reason, for example by adding destructors to the later sentence that says property, indexer, and event accessors are not method declarations, so they are out. Recurrence: none proposed; this is a one-time wording fix.

## Reviewer notes

Scope: the product, test and documentation diff from the merge base with master to cba8433, the full type-stem and override analyzers, the option consumers, every mention of the two option keys, and the recorded Results.

TWA0023: the parameter and local actions start from source syntax, so the implicit and `<` name checks cannot fire there. Fields and properties keep their implicit checks. Accessor `value` parameters have no ParameterSyntax, so the setter, event and indexer-accessor checks were dead. Indexer parameters resolve to the property and are still skipped by the kept check. Constructor parameters cannot be discards, and AnalyzeIdentifier still skips `_`. The kept items named on the card are present. The new setter, event and indexer cases expect a diagnostic on the accessor locals only, so they show that the accessor bodies are analyzed and that `value` is not reported.

TWA0055: the syntax check for the override modifier replaces the IsOverride and MethodKind guards without a behaviour change, because a method declaration with that modifier is an ordinary override, and an unresolved one still stops at the OverriddenMethod null check.

List options: both split on `,` only. The test driver parses the value with Roslyn's AnalyzerConfig, the two-entry tests cover both keys, and every test use of either key goes through that parser. The changed prefix test is a stated contract change, not a weakened check.

Documentation: the query range variable and tuple element exclusions are recorded in the Design region and the reference page, as the card asks. Two pages still claim the `;` split (M1), and one Design sentence refers to the deleted MethodKind guard (M2).

The implementer restatement matches the task. The recorded build, analyzer test and audit results cover the change. I ran no gates and no targeted command.
