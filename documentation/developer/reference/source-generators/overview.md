# Source Generators Reference

## OmitsBaseCallAttributeGenerator

Adds `OmitsBaseCallAttribute.g.cs` to every compilation that references the package, as post-initialization output:

```csharp
namespace TimeWarp.SourceGenerators
{
  [global::Microsoft.CodeAnalysis.Embedded]
  [global::System.AttributeUsage(global::System.AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
  internal sealed class OmitsBaseCallAttribute : global::System.Attribute
  {
    public string Reason { get; }

    public OmitsBaseCallAttribute(string reason) => Reason = reason;
  }
}
```

It also adds Roslyn's `Microsoft.CodeAnalysis.EmbeddedAttribute`. The type is internal and embedded, so a project with `InternalsVisibleTo`, or two projects that both reference the package, do not see a second copy. Every framework name is `global::`-qualified. TWA0055 reads the attribute; see the [TWA0055 reference](../analyzers/override-calls-base-analyzer.md).

## FileNameRuleAnalyzer (TW0001)

An incremental generator that adds no source and only reports TW0001. See the [TW0001 reference](../analyzers/file-name-rule-analyzer.md).

Every other rule is a diagnostic analyzer.

See the [analyzers reference](../analyzers/overview.md).
