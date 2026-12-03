#region Purpose
// TWA0055: an override of a virtual method calls the method it overrides.
#endregion

#region Design
// The check does not read the base body. An empty base is still reported. A call counts
// anywhere in the body, including a branch, await, return, and an expression body. A call
// inside a lambda, anonymous method, or local function does not. The rule does not require
// the call on every path.
// Return types are void, Task, and ValueTask. Task<T> and ValueTask<T> are replacements.
// A Task or ValueTask invocation counts unless it is discarded: a bare call statement,
// parentheses included, or an async expression body that is only that call. await,
// return, a non-async expression body, and a discard assignment count.
// Abstract overrides, System.Object members, and generated trees are out. Destructors are
// not registered: Finalize is declared on System.Object. Property, indexer, and event
// accessors are not method declarations, so they are out.
// Opt-out: [OmitsBaseCall(reason)] matched by simple name OmitsBaseCallAttribute. The
// generator in this assembly emits that type. A non-constant, empty, or whitespace reason
// still reports. dotnet_diagnostic.TWA0055.exempt_methods lists Namespace.Type.Method.
// Generic types use the name without arity. A global:: prefix is ignored.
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
      description: "An override of a virtual void, Task, or ValueTask method calls the method it overrides. A bare Task or ValueTask call does not count, and neither does an async expression body that is only that call. A call inside a lambda or local function does not count. Opt out with OmitsBaseCallAttribute or dotnet_diagnostic.TWA0055.exempt_methods."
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
    if (method.MethodKind != MethodKind.Ordinary) return;
    if (!method.IsOverride) return;
    if (method.OverriddenMethod is not IMethodSymbol overridden) return;
    if (overridden.IsAbstract) return;
    if (IsDeclaredOnObject(overridden)) return;
    if (!IsTrackedReturn(method.ReturnType)) return;
    if (HasReasonedOptOut(method.GetAttributes())) return;
    if (IsExempt(overridden, context)) return;
    if (CallsBase(body, overridden, method.IsAsync, context)) return;

    string baseType = overridden.ContainingType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
    context.ReportDiagnostic(Diagnostic.Create(Rule, location, method.Name, baseType));
  }

  private static bool IsDeclaredOnObject(IMethodSymbol overridden)
  {
    IMethodSymbol current = overridden;
    while (current.OverriddenMethod is IMethodSymbol next)
    {
      current = next;
    }

    return current.ContainingType.SpecialType == SpecialType.System_Object;
  }

  private static bool IsTrackedReturn(ITypeSymbol type)
  {
    if (type.SpecialType == SpecialType.System_Void) return true;
    if (type is not INamedTypeSymbol named || named.IsGenericType) return false;

    return named.Name is "Task" or "ValueTask"
      && named.ContainingNamespace?.ToDisplayString() == "System.Threading.Tasks";
  }

  private static bool HasReasonedOptOut(ImmutableArray<AttributeData> attributes)
  {
    foreach (AttributeData attributeData in attributes)
    {
      string? name = attributeData.AttributeClass?.Name;
      if (name is null) continue;
      if (!name.Equals(OptOutAttributeName, StringComparison.Ordinal)
          && !name.EndsWith(OptOutAttributeName, StringComparison.Ordinal))
      {
        continue;
      }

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
    AnalyzerConfigOptions options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.Node.SyntaxTree);
    if (!options.TryGetValue(ExemptMethodsOptionKey, out string? raw) || string.IsNullOrWhiteSpace(raw))
    {
      return false;
    }

    string key = ExemptionKey(overridden);
    foreach (string entry in raw.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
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
    IMethodSymbol target = overridden.OriginalDefinition;
    bool bareCallDoesNotCount = RequiresConsumedCall(overridden.ReturnType);
    bool asyncArrowDiscards = bareCallDoesNotCount && methodIsAsync;
    foreach (InvocationExpressionSyntax invocation in body.DescendantNodes(DescendInto).OfType<InvocationExpressionSyntax>())
    {
      if (!IsBaseAccess(invocation.Expression)) continue;
      if (bareCallDoesNotCount && IsBareCall(invocation, asyncArrowDiscards)) continue;

      SymbolInfo info = context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken);
      if (info.Symbol is IMethodSymbol called
          && SymbolEqualityComparer.Default.Equals(called.OriginalDefinition, target))
      {
        return true;
      }
    }

    return false;
  }

  private static bool RequiresConsumedCall(ITypeSymbol type) =>
    IsTrackedReturn(type) && type.SpecialType != SpecialType.System_Void;

  private static bool IsBareCall(InvocationExpressionSyntax invocation, bool asyncArrowDiscards)
  {
    SyntaxNode current = invocation;
    while (current.Parent is ParenthesizedExpressionSyntax)
    {
      current = current.Parent;
    }

    if (current.Parent is ExpressionStatementSyntax) return true;
    return asyncArrowDiscards && current.Parent is ArrowExpressionClauseSyntax;
  }

  private static bool DescendInto(SyntaxNode node) =>
    node is not AnonymousFunctionExpressionSyntax and not LocalFunctionStatementSyntax;

  private static bool IsBaseAccess(ExpressionSyntax expression)
  {
    ExpressionSyntax current = expression;
    while (current is ParenthesizedExpressionSyntax parenthesized)
    {
      current = parenthesized.Expression;
    }

    return current is MemberAccessExpressionSyntax { Expression: BaseExpressionSyntax };
  }
}
