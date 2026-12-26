# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: af72504119cf3dbce6d6b6fe7c085a1f046124e2..cba843355e7c9386ff494c8db222e7c4e29acc3e
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/reference/analyzers/comment-region-analyzer.md:22

Opportunity (documentation drift caused by this change). The page says of allowed_prefixes: "The analyzer also splits on `;`, but in an `.editorconfig` file the compiler ends the value at the first `;`". documentation/developer/reference/analyzers/override-calls-base-analyzer.md says the same of exempt_methods, in the paragraph just above its exempt_methods example at line 51. Trigger (produced): this commit makes both analyzers split on `,` only (comment-region-analyzer.cs:163, override-calls-base-analyzer.cs:121), so both sentences are now false. Impact: the reference pages describe a separator that no longer exists, which is the misleading hint the card set out to remove. Fix: in both pages, delete the claim that the analyzer also splits on `;`. Keep the fact that the compiler ends an .editorconfig value at the first `;`, and the comma-separated wording. The older entries in documentation/releases.md are release history and stay as they are. Recurrence: none proposed; this is a one-time wording fix.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-source-generators/override-calls-base-analyzer.cs:16

Opportunity. The Design region still says "Destructors are MethodKind.Destructor, not Ordinary." That sentence explained the `method.MethodKind != MethodKind.Ordinary` guard, which this commit deletes. Trigger (produced): reading the Design region after this change. Impact: the recorded reason points at a check that is no longer in the file, while destructors are now out only because the action registers SyntaxKind.MethodDeclaration. Fix: replace the sentence with the real reason, for example by adding destructors to the later sentence that says property, indexer, and event accessors are not method declarations, so they are out. Recurrence: none proposed; this is a one-time wording fix.

## Reviewer summary

I reviewed cba8433 against its merge base with master. The code change matches the task and the implementer's restatement, and I found no misread and no behaviour defect.

Every deleted TWA0023 guard is unreachable from the registered actions, or is still covered by the checks that remain. The items the card says to keep are all still there: the partial-constructor set, `PartialDefinitionPart ??`, the indexer parameter check, and the implicit field and property checks. TWA0055 now checks for the override modifier before it binds the method, and it keeps the `OverriddenMethod` null check. Both list options split on comma only. Their tests go through Roslyn's `AnalyzerConfig` parser.

Two text findings are open because this change made existing prose false:
- **M1:** two reference pages still say the analyzers also split on `;`.
- **M2:** the TWA0055 Design region still explains the destructor exclusion by a `MethodKind` check that was deleted.

I ran no build, test or audit. The recorded results cover the change: the build had zero warnings, all 169 analyzer cases passed, and the audit had zero failures. The branch is 11 commits behind master, but those commits touch only the dev CLI, package versions and kanban, so they do not overlap this change.

## Reviewer detail

fix pass needed for open findings M1, M2
