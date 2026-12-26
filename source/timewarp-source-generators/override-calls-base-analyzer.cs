#region Purpose
// TWA0055: an override of a virtual method calls the method it overrides.
#endregion

#region Design
// The check does not read the base body. An empty base is still reported. A call counts
// anywhere in the body, including a branch, await, return, and an expression body. A call
// inside a lambda, anonymous method, or local function does not. The rule does not require
// the call on every path.
// Return types are void, Task, and ValueTask. Task<T> and ValueTask<T> are replacements.
// A Task or ValueTask invocation counts unless it is discarded. OverrideCallsBaseShape
// defines discarded and is shared with the code fix: a bare call statement, parentheses
// included, or an async expression body that is only that call, looking through one
// framework ConfigureAwait matched by symbol. await, return, assignment, a discard
// assignment, an argument, and a non-async expression body count.
// Abstract overrides and generated trees are out. The action registers only for
// SyntaxKind.MethodDeclaration, which excludes destructors and property, indexer,
// and event accessors. Every other System.Object virtual returns a value, so
// IsTrackedReturn excludes it.
// Opt-out: [OmitsBaseCall(reason)] matched by the exact simple name OmitsBaseCallAttribute;
// a name that only ends with it does not match. The generator in this assembly emits that
// type. A null, empty, or whitespace reason still reports.
// NavigationManager bases can throw and TextWriter bases can dispatch back to Write.
// Built-ins cover only methods already exempted by two repositories. The configured
// list extends them. Both match the immediate overridden method.
// dotnet_diagnostic.TWA0055.exempt_methods lists Namespace.Type.Method. Generic types use
// the name without arity. A global:: prefix is ignored.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Roslyn analyzer for TWA0055: an override calls the virtual method it overrides.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class OverrideCallsBaseAnalyzer : DiagnosticAnalyzer
{
  /// <summary>Diagnostic identifier TWA0055.</summary>
  public const string DiagnosticId = "TWA0055";

  /// <summary>.editorconfig key listing overridden methods that skip TWA0055, as <c>Namespace.Type.Method</c>.</summary>
  public const string ExemptMethodsOptionKey = "dotnet_diagnostic.TWA0055.exempt_methods";

  private const string OptOutAttributeName = "OmitsBaseCallAttribute";

  private static readonly DiagnosticDescriptor Rule =
    new
    (
      DiagnosticId,
      title: "Override does not call its base method",
      messageFormat: "'{0}' does not call base '{1}.{0}'",
      category: "Usage",
      DiagnosticSeverity.Warning,
      isEnabledByDefault: true,
      description: "An override of a virtual void, Task, or ValueTask method calls the method it overrides. A discarded Task or ValueTask call does not count: a bare call statement, an async expression body that is only that call, or either one ending in a framework ConfigureAwait. A call inside a lambda or local function does not count. Opt out with OmitsBaseCallAttribute or dotnet_diagnostic.TWA0055.exempt_methods.",
      helpLinkUri: "https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/master/documentation/developer/reference/analyzers/override-calls-base-analyzer.md"
    );

  /// <summary>Diagnostics this analyzer reports.</summary>
  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

  /// <summary>Registers the syntax actions that report TWA0055.</summary>
  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
  }

  private static void AnalyzeMethod(SyntaxNodeAnalysisContext context)
  {
    MethodDeclarationSyntax syntax = (MethodDeclarationSyntax)context.Node;
    if (!syntax.Modifiers.Any(SyntaxKind.OverrideKeyword)) return;
    if (syntax.Body is null && syntax.ExpressionBody is null) return;
    if (context.SemanticModel.GetDeclaredSymbol(syntax, context.CancellationToken) is not IMethodSymbol method) return;

    SyntaxNode body = syntax.Body is not null ? syntax.Body : syntax.ExpressionBody!;
    AnalyzeOverride(method, body, syntax.Identifier.GetLocation(), context);
  }

  private static void AnalyzeOverride(
    IMethodSymbol method,
    SyntaxNode body,
    Location location,
    SyntaxNodeAnalysisContext context)
  {
    if (method.OverriddenMethod is not IMethodSymbol overridden) return;
    if (overridden.IsAbstract) return;
    if (!OverrideCallsBaseShape.IsTrackedReturn(method.ReturnType)) return;
    if (HasReasonedOptOut(method.GetAttributes())) return;
    if (IsExempt(overridden, context)) return;
    if (CallsBase(body, overridden, method.IsAsync, context)) return;
    if (SourceFileOwnership.IsExternal(context.Node.SyntaxTree, context.Options)) return;

    string baseType = overridden.ContainingType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
    context.ReportDiagnostic(Diagnostic.Create(Rule, location, method.Name, baseType));
  }

  private static bool HasReasonedOptOut(ImmutableArray<AttributeData> attributes)
  {
    foreach (AttributeData attributeData in attributes)
    {
      string? name = attributeData.AttributeClass?.Name;
      if (name is null) continue;
      if (!name.Equals(OptOutAttributeName, StringComparison.Ordinal)) continue;

      if (attributeData.ConstructorArguments.Length < 1) continue;
      if (attributeData.ConstructorArguments[0].Value is string reason
          && !string.IsNullOrWhiteSpace(reason))
      {
        return true;
      }
    }

    return false;
  }

  private static bool IsExempt(IMethodSymbol overridden, SyntaxNodeAnalysisContext context)
  {
    INamedTypeSymbol type = overridden.ContainingType;
    if (type.ContainingType is null && type.MetadataName switch
    {
      "NavigationManager" => overridden.Name is "NavigateToCore" or "SetNavigationLockState"
        && type.ContainingNamespace.ToDisplayString() == "Microsoft.AspNetCore.Components",
      "TextWriter" => overridden.Name is "Write" or "WriteLine" or "WriteAsync" or "WriteLineAsync" or "Flush"
        && type.ContainingNamespace.ToDisplayString() == "System.IO",
      _ => false
    })
    {
      return true;
    }

    AnalyzerConfigOptions options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.Node.SyntaxTree);
    if (!options.TryGetValue(ExemptMethodsOptionKey, out string? raw) || string.IsNullOrWhiteSpace(raw))
    {
      return false;
    }

    string key = ExemptionKey(overridden);
    foreach (string entry in raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
      string normalized = entry.StartsWith("global::", StringComparison.Ordinal)
        ? entry["global::".Length..]
        : entry;
      if (normalized.Equals(key, StringComparison.Ordinal)) return true;
    }

    return false;
  }

  private static string ExemptionKey(IMethodSymbol method)
  {
    INamedTypeSymbol type = method.ContainingType.OriginalDefinition;
    List<string> names = [];
    for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
    {
      names.Insert(0, current.Name);
    }

    string typeName = string.Join(".", names);
    string fullType = type.ContainingNamespace is { IsGlobalNamespace: false } space
      ? space.ToDisplayString() + "." + typeName
      : typeName;
    return fullType + "." + method.Name;
  }

  private static bool CallsBase(
    SyntaxNode body,
    IMethodSymbol overridden,
    bool methodIsAsync,
    SyntaxNodeAnalysisContext context)
  {
    bool bareCallDoesNotCount = overridden.ReturnType.SpecialType != SpecialType.System_Void;
    bool asyncArrowDiscards = bareCallDoesNotCount && methodIsAsync;
    foreach (InvocationExpressionSyntax invocation in OverrideCallsBaseShape.BaseInvocations(body))
    {
      if (!OverrideCallsBaseShape.CallsTarget(invocation, overridden, context.SemanticModel, context.CancellationToken)) continue;
      if (bareCallDoesNotCount
          && OverrideCallsBaseShape.DiscardedExpression(
            invocation,
            asyncArrowDiscards,
            context.SemanticModel,
            context.CancellationToken) is not null)
      {
        continue;
      }

      return true;
    }

    return false;
  }
}
