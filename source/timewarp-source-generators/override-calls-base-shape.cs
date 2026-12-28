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

internal static class OverrideCallsBaseShape
{
  private const string ConfigureAwaitName = "ConfigureAwait";

  internal static bool IsTrackedReturn(ITypeSymbol typeSymbol)
  {
    if (typeSymbol.SpecialType == SpecialType.System_Void) return true;
    return IsTaskType(typeSymbol);
  }

  internal static bool IsTaskType(ITypeSymbol typeSymbol)
  {
    if (typeSymbol is not INamedTypeSymbol namedTypeSymbol || namedTypeSymbol.IsGenericType) return false;

    return namedTypeSymbol.Name is "Task" or "ValueTask"
      && namedTypeSymbol.ContainingNamespace?.ToDisplayString() == "System.Threading.Tasks";
  }

  internal static IEnumerable<InvocationExpressionSyntax> BaseInvocations(SyntaxNode bodySyntaxNode) =>
    bodySyntaxNode
      .DescendantNodesAndSelf(DescendInto)
      .OfType<InvocationExpressionSyntax>()
      .Where(static invocationExpressionSyntax => IsBaseAccess(invocationExpressionSyntax.Expression));

  internal static bool CallsTarget(
    InvocationExpressionSyntax invocationExpressionSyntax,
    IMethodSymbol targetMethodSymbol,
    SemanticModel semanticModel,
    CancellationToken cancellationToken)
  {
    SymbolInfo symbolInfo = semanticModel.GetSymbolInfo(invocationExpressionSyntax, cancellationToken);
    return symbolInfo.Symbol is IMethodSymbol calledMethodSymbol
      && SymbolEqualityComparer.Default.Equals(calledMethodSymbol.OriginalDefinition, targetMethodSymbol.OriginalDefinition);
  }

  internal static ExpressionSyntax? DiscardedExpression(
    InvocationExpressionSyntax invocationExpressionSyntax,
    bool asyncArrowDiscards,
    SemanticModel semanticModel,
    CancellationToken cancellationToken)
  {
    ExpressionSyntax outerExpressionSyntax = OutermostParenthesized(invocationExpressionSyntax);
    if (outerExpressionSyntax.Parent is MemberAccessExpressionSyntax memberAccessExpressionSyntax
        && memberAccessExpressionSyntax.Expression == outerExpressionSyntax
        && memberAccessExpressionSyntax.Name.Identifier.ValueText == ConfigureAwaitName
        && memberAccessExpressionSyntax.Parent is InvocationExpressionSyntax chainedInvocationExpressionSyntax
        && chainedInvocationExpressionSyntax.Expression == memberAccessExpressionSyntax
        && IsFrameworkConfigureAwait(semanticModel.GetSymbolInfo(chainedInvocationExpressionSyntax, cancellationToken).Symbol))
    {
      outerExpressionSyntax = OutermostParenthesized(chainedInvocationExpressionSyntax);
    }

    if (outerExpressionSyntax.Parent is ExpressionStatementSyntax) return outerExpressionSyntax;
    if (asyncArrowDiscards && outerExpressionSyntax.Parent is ArrowExpressionClauseSyntax) return outerExpressionSyntax;
    return null;
  }

  private static bool IsFrameworkConfigureAwait(ISymbol? symbol) =>
    symbol is IMethodSymbol { Name: ConfigureAwaitName, IsExtensionMethod: false } methodSymbol
    && IsTaskType(methodSymbol.ContainingType);

  private static ExpressionSyntax OutermostParenthesized(ExpressionSyntax expressionSyntax)
  {
    ExpressionSyntax currentExpressionSyntax = expressionSyntax;
    while (currentExpressionSyntax.Parent is ParenthesizedExpressionSyntax parenthesizedExpressionSyntax)
    {
      currentExpressionSyntax = parenthesizedExpressionSyntax;
    }

    return currentExpressionSyntax;
  }

  private static bool DescendInto(SyntaxNode syntaxNode) =>
    syntaxNode is not AnonymousFunctionExpressionSyntax and not LocalFunctionStatementSyntax;

  private static bool IsBaseAccess(ExpressionSyntax expressionSyntax)
  {
    ExpressionSyntax currentExpressionSyntax = expressionSyntax;
    while (currentExpressionSyntax is ParenthesizedExpressionSyntax parenthesizedExpressionSyntax)
    {
      currentExpressionSyntax = parenthesizedExpressionSyntax.Expression;
    }

    return currentExpressionSyntax is MemberAccessExpressionSyntax { Expression: BaseExpressionSyntax };
  }
}
