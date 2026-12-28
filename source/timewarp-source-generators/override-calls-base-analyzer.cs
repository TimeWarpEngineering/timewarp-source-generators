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

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class OverrideCallsBaseAnalyzer : DiagnosticAnalyzer
{
  public const string DiagnosticId = "TWA0055";

  public const string ExemptMethodsOptionKey = "dotnet_diagnostic.TWA0055.exempt_methods";

  private const string OptOutAttributeName = "OmitsBaseCallAttribute";

  private static readonly DiagnosticDescriptor RuleDiagnosticDescriptor =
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

  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(RuleDiagnosticDescriptor);

  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
  }

  private static void AnalyzeMethod(SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    MethodDeclarationSyntax methodDeclarationSyntax = (MethodDeclarationSyntax)syntaxNodeAnalysisContext.Node;
    if (!methodDeclarationSyntax.Modifiers.Any(SyntaxKind.OverrideKeyword)) return;
    if (methodDeclarationSyntax.Body is null && methodDeclarationSyntax.ExpressionBody is null) return;
    if (syntaxNodeAnalysisContext.SemanticModel.GetDeclaredSymbol(methodDeclarationSyntax, syntaxNodeAnalysisContext.CancellationToken) is not IMethodSymbol methodSymbol) return;

    SyntaxNode bodySyntaxNode = methodDeclarationSyntax.Body is not null ? methodDeclarationSyntax.Body : methodDeclarationSyntax.ExpressionBody!;
    AnalyzeOverride(methodSymbol, bodySyntaxNode, methodDeclarationSyntax.Identifier.GetLocation(), syntaxNodeAnalysisContext);
  }

  private static void AnalyzeOverride(
    IMethodSymbol methodSymbol,
    SyntaxNode bodySyntaxNode,
    Location location,
    SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    if (methodSymbol.OverriddenMethod is not IMethodSymbol overriddenMethodSymbol) return;
    if (overriddenMethodSymbol.IsAbstract) return;
    if (!OverrideCallsBaseShape.IsTrackedReturn(methodSymbol.ReturnType)) return;
    if (HasReasonedOptOut(methodSymbol.GetAttributes())) return;
    if (IsExempt(overriddenMethodSymbol, syntaxNodeAnalysisContext)) return;
    if (CallsBase(bodySyntaxNode, overriddenMethodSymbol, methodSymbol.IsAsync, syntaxNodeAnalysisContext)) return;
    if (SourceFileOwnership.IsExternal(syntaxNodeAnalysisContext.Node.SyntaxTree, syntaxNodeAnalysisContext.Options)) return;

    string baseType = overriddenMethodSymbol.ContainingType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
    syntaxNodeAnalysisContext.ReportDiagnostic(Diagnostic.Create(RuleDiagnosticDescriptor, location, methodSymbol.Name, baseType));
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

  private static bool IsExempt(IMethodSymbol overriddenMethodSymbol, SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    INamedTypeSymbol namedTypeSymbol = overriddenMethodSymbol.ContainingType;
    if (namedTypeSymbol.ContainingType is null && namedTypeSymbol.MetadataName switch
    {
      "NavigationManager" => overriddenMethodSymbol.Name is "NavigateToCore" or "SetNavigationLockState"
        && namedTypeSymbol.ContainingNamespace.ToDisplayString() == "Microsoft.AspNetCore.Components",
      "TextWriter" => overriddenMethodSymbol.Name is "Write" or "WriteLine" or "WriteAsync" or "WriteLineAsync" or "Flush"
        && namedTypeSymbol.ContainingNamespace.ToDisplayString() == "System.IO",
      _ => false
    })
    {
      return true;
    }

    AnalyzerConfigOptions analyzerConfigOptions = syntaxNodeAnalysisContext.Options.AnalyzerConfigOptionsProvider.GetOptions(syntaxNodeAnalysisContext.Node.SyntaxTree);
    if (!analyzerConfigOptions.TryGetValue(ExemptMethodsOptionKey, out string? raw) || string.IsNullOrWhiteSpace(raw))
    {
      return false;
    }

    string key = ExemptionKey(overriddenMethodSymbol);
    foreach (string entry in raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
      string normalized = entry.StartsWith("global::", StringComparison.Ordinal)
        ? entry["global::".Length..]
        : entry;
      if (normalized.Equals(key, StringComparison.Ordinal)) return true;
    }

    return false;
  }

  private static string ExemptionKey(IMethodSymbol methodSymbol)
  {
    INamedTypeSymbol namedTypeSymbol = methodSymbol.ContainingType.OriginalDefinition;
    List<string> names = [];
    for (INamedTypeSymbol? currentNamedTypeSymbol = namedTypeSymbol; currentNamedTypeSymbol is not null; currentNamedTypeSymbol = currentNamedTypeSymbol.ContainingType)
    {
      names.Insert(0, currentNamedTypeSymbol.Name);
    }

    string typeName = string.Join(".", names);
    string fullType = namedTypeSymbol.ContainingNamespace is { IsGlobalNamespace: false } namespaceSymbol
      ? namespaceSymbol.ToDisplayString() + "." + typeName
      : typeName;
    return fullType + "." + methodSymbol.Name;
  }

  private static bool CallsBase(
    SyntaxNode bodySyntaxNode,
    IMethodSymbol overriddenMethodSymbol,
    bool methodIsAsync,
    SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    bool bareCallDoesNotCount = overriddenMethodSymbol.ReturnType.SpecialType != SpecialType.System_Void;
    bool asyncArrowDiscards = bareCallDoesNotCount && methodIsAsync;
    foreach (InvocationExpressionSyntax invocationExpressionSyntax in OverrideCallsBaseShape.BaseInvocations(bodySyntaxNode))
    {
      if (!OverrideCallsBaseShape.CallsTarget(invocationExpressionSyntax, overriddenMethodSymbol, syntaxNodeAnalysisContext.SemanticModel, syntaxNodeAnalysisContext.CancellationToken)) continue;
      if (bareCallDoesNotCount
          && OverrideCallsBaseShape.DiscardedExpression(
            invocationExpressionSyntax,
            asyncArrowDiscards,
            syntaxNodeAnalysisContext.SemanticModel,
            syntaxNodeAnalysisContext.CancellationToken) is not null)
      {
        continue;
      }

      return true;
    }

    return false;
  }
}
