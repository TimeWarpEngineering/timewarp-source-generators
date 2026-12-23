# Findings index

Ids are `RR-<boundary>-<NN>` with the slugs in [scope.md](scope.md).

| ID | Kind | Title | Locations | Evidence | Reviewer | Status | Challenge | Disposition | Task |
|----|------|-------|-----------|----------|----------|--------|-----------|-------------|------|
| RR-basecall-01 | Violation | `TWA0055` names two unrelated rules in one compilation | A/override-calls-base-analyzer.cs:34; timewarp-architecture agent-id-reference-analyzer.cs:35 | [evidence](boundaries/basecall/opus-6b7f5c90-6459-4749-9b2c-6b181a62453d.md#rr-basecall-01) | claude-opus-5-6 / 6b7f5c90-6459-4749-9b2c-6b181a62453d | open | - | - | - |
| RR-basecall-02 | Opportunity | Framework bases that must not be called are re-listed per consumer, and the fix inserts the call | A/override-calls-base-analyzer.cs:112-130; F/override-calls-base-code-fix-provider.cs:98-101 | [evidence](boundaries/basecall/opus-6b7f5c90-6459-4749-9b2c-6b181a62453d.md#rr-basecall-02) | claude-opus-5-6 / 6b7f5c90-6459-4749-9b2c-6b181a62453d | open | - | - | - |
| RR-basecall-03 | Opportunity | `exempt_methods` splits on a `;` that cannot arrive; the comma has no test | A/override-calls-base-analyzer.cs:121; T/override-calls-base-analyzer-shapes.cs:308-311,347-350,371-374 | [evidence](boundaries/basecall/opus-6b7f5c90-6459-4749-9b2c-6b181a62453d.md#rr-basecall-03) | claude-opus-5-6 / 6b7f5c90-6459-4749-9b2c-6b181a62453d | open | - | - | - |
| RR-basecall-04 | Opportunity | Every method is bound before the `override` check; two redundant guards | A/override-calls-base-analyzer.cs:67-68,80-81 | [evidence](boundaries/basecall/opus-6b7f5c90-6459-4749-9b2c-6b181a62453d.md#rr-basecall-04) | claude-opus-5-6 / 6b7f5c90-6459-4749-9b2c-6b181a62453d | open | - | - | - |
