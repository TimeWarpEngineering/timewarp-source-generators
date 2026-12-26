# Source Generators Reference

## OptOutAttributeGenerator

During post-initialization, the generator adds `OptOutAttributes.g.cs` to each compilation that references the package. Import `TimeWarp.SourceGenerators` to use either attribute with a nonblank reason.

| Attribute | Targets | Rule |
| --- | --- | --- |
| `TypeStemIdentifierAttribute` | Fields, properties and parameters | [TWA0023](../analyzers/type-stem-identifier-analyzer.md) |
| `OmitsBaseCallAttribute` | Methods | [TWA0055](../analyzers/override-calls-base-analyzer.md) |

The generator also adds Roslyn's `Microsoft.CodeAnalysis.EmbeddedAttribute`. Both opt-out attributes are internal and embedded so they stay local to the compilation, even with `InternalsVisibleTo`. The generated code qualifies framework names with `global::`.

## FileNameRuleAnalyzer (TW0001)

An incremental generator that adds no source and only reports TW0001. See the [TW0001 reference](../analyzers/file-name-rule-analyzer.md).

Every other rule is a diagnostic analyzer.

See the [analyzers reference](../analyzers/overview.md).
