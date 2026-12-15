#region Purpose
// TWA0055 call shape shared by the analyzer and the code fix: which base invocations count.
#endregion

#region Design
// One source file compiled into both assemblies. The code-fix project links it, because that
// project cannot reference the analyzer assembly (the analyzer project already references it
// for build order). The analyzer's "does not count" and the fix's "await in place" therefore
// read the same code and cannot drift.
// A base invocation of a Task or ValueTask method is discarded when its value is not used: a
// bare call statement, parentheses included, or an async expression body that is only that
// call. One framework ConfigureAwait on the result is looked through, matched by symbol: a
// ConfigureAwait method declared on the non-generic System.Threading.Tasks.Task or ValueTask,
// all overloads. A ConfigureAwait the user declared is not looked through, so its call counts.
// Nested functions are boundaries: the walk does not descend into a lambda, an anonymous
// method, or a local function.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>The TWA0055 base-call shape shared by <c>OverrideCallsBaseAnalyzer</c> and its code fix.</summary>
internal static class OverrideCallsBaseShape
{
  private const string ConfigureAwaitName = "ConfigureAwait";

  /// <summary>True for void, Task, and ValueTask, the return types TWA0055 tracks.</summary>
  internal static bool IsTrackedReturn(ITypeSymbol type)
  {
    if (type.SpecialType == SpecialType.System_Void) return true;
    return IsTaskType(type);
  }

  /// <summary>True for the non-generic System.Threading.Tasks.Task and ValueTask.</summary>
  internal static bool IsTaskType(ITypeSymbol type)
  {
    if (type is not INamedTypeSymbol named || named.IsGenericType) return false;

    return named.Name is "Task" or "ValueTask"
      && named.ContainingNamespace?.ToDisplayString() == "System.Threading.Tasks";
  }

  /// <summary>Base invocations in the body, not descending into nested functions.</summary>
  internal static IEnumerable<InvocationExpressionSyntax> BaseInvocations(SyntaxNode body) =>
    body
      .DescendantNodesAndSelf(DescendInto)
      .OfType<InvocationExpressionSyntax>()
      .Where(static invocation => IsBaseAccess(invocation.Expression));

  /// <summary>True when the invocation binds to the overridden method's original definition.</summary>
  internal static bool CallsTarget(
    InvocationExpressionSyntax invocation,
    IMethodSymbol target,
    SemanticModel semanticModel,
    CancellationToken cancellationToken)
  {
    SymbolInfo info = semanticModel.GetSymbolInfo(invocation, cancellationToken);
    return info.Symbol is IMethodSymbol called
      && SymbolEqualityComparer.Default.Equals(called.OriginalDefinition, target.OriginalDefinition);
  }

  /// <summary>
  /// The outermost expression whose value is discarded, when the base invocation's task is discarded.
  /// That is the invocation, or the framework ConfigureAwait call on it, with any parentheses around it.
  /// Returns null when the task is used.
  /// </summary>
  internal static ExpressionSyntax? DiscardedExpression(
    InvocationExpressionSyntax invocation,
    bool asyncArrowDiscards,
    SemanticModel semanticModel,
    CancellationToken cancellationToken)
  {
    ExpressionSyntax outer = OutermostParenthesized(invocation);
    if (outer.Parent is MemberAccessExpressionSyntax access
        && access.Expression == outer
        && access.Name.Identifier.ValueText == ConfigureAwaitName
        && access.Parent is InvocationExpressionSyntax chained
        && chained.Expression == access
        && IsFrameworkConfigureAwait(semanticModel.GetSymbolInfo(chained, cancellationToken).Symbol))
    {
      outer = OutermostParenthesized(chained);
    }

    if (outer.Parent is ExpressionStatementSyntax) return outer;
    if (asyncArrowDiscards && outer.Parent is ArrowExpressionClauseSyntax) return outer;
    return null;
  }

  private static bool IsFrameworkConfigureAwait(ISymbol? symbol) =>
    symbol is IMethodSymbol { Name: ConfigureAwaitName, IsExtensionMethod: false } method
    && IsTaskType(method.ContainingType);

  private static ExpressionSyntax OutermostParenthesized(ExpressionSyntax expression)
  {
    ExpressionSyntax current = expression;
    while (current.Parent is ParenthesizedExpressionSyntax parenthesized)
    {
      current = parenthesized;
    }

    return current;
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
