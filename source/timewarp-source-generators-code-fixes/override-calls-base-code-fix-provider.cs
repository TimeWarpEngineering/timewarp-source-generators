#region Purpose
// Inserts the missing base call that TWA0055 reported.
#endregion

#region Design
// Lives in its own assembly so the analyzer assembly does not reference Workspaces (RS1038).
// The edit is a text change on the method only, so fix-all can merge several methods.
// An async override awaits the base call when the method does not return void. An async void
// override inserts the call without await, because the base returns void. A non-async Task
// or ValueTask override gets no fix: a bare call would discard the task.
// A discarded call is awaited in place when its symbol's OriginalDefinition is the overridden
// method, the same check the analyzer uses. Argument count is not the match: an omitted
// optional argument, a params list, and named arguments still match, and a same-count overload
// is left untouched. Verbatim names keep the @ from Identifier.Text. ref, out, in, and ref
// readonly stay on the arguments. A single-line block is re-emitted at a two-space indent;
// trivia inside that one line is not kept, so fix-all stays a per-method text change.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>
/// Inserts <c>base.M(args);</c> as the first statement of a void or async override TWA0055 reported.
/// A non-async <c>Task</c> or <c>ValueTask</c> override is left unchanged.
/// An async override that already discards a base call of the overridden method awaits that call and inserts nothing else.
/// The match is the invocation symbol, not the argument count.
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(OverrideCallsBaseCodeFixProvider))]
[Shared]
public sealed class OverrideCallsBaseCodeFixProvider : CodeFixProvider
{
  /// <summary>Diagnostic this provider fixes. Matches <c>OverrideCallsBaseAnalyzer.DiagnosticId</c>.</summary>
  public const string FixableDiagnosticId = "TWA0055";

  private const string Title = "Call base method";

  /// <summary>Equivalence key BatchFixer uses to group base-call actions.</summary>
  internal const string EquivalenceKey = Title;

  /// <summary>Diagnostics this provider fixes.</summary>
  public override ImmutableArray<string> FixableDiagnosticIds => [FixableDiagnosticId];

  /// <summary>Fix-all for a document, a project, and a solution.</summary>
  public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

  /// <summary>Registers one base-call action for each TWA0055 diagnostic that has a safe edit.</summary>
  public override async Task RegisterCodeFixesAsync(CodeFixContext context)
  {
    SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
    if (root is null) return;

    foreach (Diagnostic diagnostic in context.Diagnostics)
    {
      if (diagnostic.Id != FixableDiagnosticId) continue;
      if (!OffersFix(root, diagnostic)) continue;

      context.RegisterCodeFix(
        CodeAction.Create(
          title: Title,
          createChangedDocument: cancellationToken => InsertAsync(context.Document, diagnostic, cancellationToken),
          equivalenceKey: EquivalenceKey),
        diagnostic);
    }
  }

  private static bool OffersFix(SyntaxNode root, Diagnostic diagnostic)
  {
    MethodDeclarationSyntax? method = FindMethod(root, diagnostic);
    if (method is null) return false;
    if (method.Body is null && method.ExpressionBody is null) return false;

    bool isAsync = method.Modifiers.Any(static token => token.IsKind(SyntaxKind.AsyncKeyword));
    if (isAsync) return true;

    return method.ReturnType is PredefinedTypeSyntax predefined
      && predefined.Keyword.IsKind(SyntaxKind.VoidKeyword);
  }

  private static MethodDeclarationSyntax? FindMethod(SyntaxNode root, Diagnostic diagnostic) =>
    root
      .FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true)
      .FirstAncestorOrSelf<MethodDeclarationSyntax>();

  private static async Task<Document> InsertAsync(
    Document document,
    Diagnostic diagnostic,
    CancellationToken cancellationToken)
  {
    SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    if (root is null) return document;

    MethodDeclarationSyntax? method = FindMethod(root, diagnostic);
    if (method is null) return document;
    if (method.Body is null && method.ExpressionBody is null) return document;

    SourceText text = root.GetText();
    string whole = text.ToString();
    string endOfLine = whole.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
    bool isAsync = method.Modifiers.Any(static token => token.IsKind(SyntaxKind.AsyncKeyword));
    bool returnsVoid = method.ReturnType is PredefinedTypeSyntax predefined
      && predefined.Keyword.IsKind(SyntaxKind.VoidKeyword);
    if (!isAsync && !returnsVoid) return document;

    bool awaitCall = isAsync && !returnsVoid;
    if (awaitCall)
    {
      SemanticModel? semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
      if (semanticModel is not null
          && TryAwaitDiscardedCalls(method, semanticModel, cancellationToken, out TextChange[] edits))
      {
        return document.WithText(text.WithChanges(edits));
      }
    }

    string invocation = Invocation(method, awaitCall);
    TextChange change = method.Body is BlockSyntax body
      ? BlockChange(whole, method, body, invocation, endOfLine)
      : ExpressionChange(whole, method, invocation, endOfLine);

    return document.WithText(text.WithChanges(change));
  }

  private static string Invocation(MethodDeclarationSyntax method, bool awaitCall)
  {
    string typeArguments = method.TypeParameterList is null
      ? ""
      : method.TypeParameterList.ToString();
    string arguments = string.Join(", ", method.ParameterList.Parameters.Select(Argument));
    string call = "base." + method.Identifier.Text + typeArguments + "(" + arguments + ");";
    return awaitCall ? "await " + call : call;
  }

  private static string Argument(ParameterSyntax parameter)
  {
    bool isRef = parameter.Modifiers.Any(static token => token.IsKind(SyntaxKind.RefKeyword));
    bool isOut = parameter.Modifiers.Any(static token => token.IsKind(SyntaxKind.OutKeyword));
    bool isIn = parameter.Modifiers.Any(static token => token.IsKind(SyntaxKind.InKeyword));
    bool isReadonly = parameter.Modifiers.Any(static token => token.IsKind(SyntaxKind.ReadOnlyKeyword));
    string prefix = isRef && isReadonly ? "ref readonly "
      : isRef ? "ref "
      : isOut ? "out "
      : isIn ? "in "
      : "";
    return prefix + parameter.Identifier.Text;
  }

  private static bool TryAwaitDiscardedCalls(
    MethodDeclarationSyntax method,
    SemanticModel semanticModel,
    CancellationToken cancellationToken,
    out TextChange[] edits)
  {
    edits = [];
    if (semanticModel.GetDeclaredSymbol(method, cancellationToken) is not IMethodSymbol declared) return false;
    if (declared.OverriddenMethod is not IMethodSymbol overridden) return false;

    IMethodSymbol target = overridden.OriginalDefinition;
    List<TextChange> changes = [];
    if (method.Body is BlockSyntax body)
    {
      foreach (ExpressionStatementSyntax statement in body.DescendantNodes(DescendIntoBody).OfType<ExpressionStatementSyntax>())
      {
        if (!IsDiscardedBaseCall(statement.Expression, semanticModel, target, cancellationToken)) continue;
        changes.Add(new TextChange(new TextSpan(statement.Expression.SpanStart, 0), "await "));
      }
    }
    else if (method.ExpressionBody is ArrowExpressionClauseSyntax arrow
             && IsDiscardedBaseCall(arrow.Expression, semanticModel, target, cancellationToken))
    {
      changes.Add(new TextChange(new TextSpan(arrow.Expression.SpanStart, 0), "await "));
    }

    if (changes.Count == 0)
    {
      edits = [];
      return false;
    }

    changes.Sort(static (left, right) => left.Span.Start.CompareTo(right.Span.Start));
    edits = [.. changes];
    return true;
  }

  private static bool DescendIntoBody(SyntaxNode node) =>
    node is not AnonymousFunctionExpressionSyntax and not LocalFunctionStatementSyntax;

  private static bool IsDiscardedBaseCall(
    ExpressionSyntax expression,
    SemanticModel semanticModel,
    IMethodSymbol target,
    CancellationToken cancellationToken)
  {
    ExpressionSyntax current = expression;
    while (current is ParenthesizedExpressionSyntax parenthesized)
    {
      current = parenthesized.Expression;
    }

    if (current is not InvocationExpressionSyntax invocation) return false;

    ExpressionSyntax receiver = invocation.Expression;
    while (receiver is ParenthesizedExpressionSyntax parenthesizedReceiver)
    {
      receiver = parenthesizedReceiver.Expression;
    }

    if (receiver is not MemberAccessExpressionSyntax { Expression: BaseExpressionSyntax }) return false;

    SymbolInfo info = semanticModel.GetSymbolInfo(invocation, cancellationToken);
    return info.Symbol is IMethodSymbol called
      && SymbolEqualityComparer.Default.Equals(called.OriginalDefinition, target);
  }

  private static TextChange BlockChange(
    string whole,
    MethodDeclarationSyntax method,
    BlockSyntax body,
    string invocation,
    string endOfLine)
  {
    bool sameLine = body.OpenBraceToken.GetLocation().GetLineSpan().StartLinePosition.Line
      == body.CloseBraceToken.GetLocation().GetLineSpan().StartLinePosition.Line;
    if (!sameLine)
    {
      int braceIndent = LineIndent(whole, body.CloseBraceToken.SpanStart);
      string insertion = endOfLine + new string(' ', braceIndent + 2) + invocation;
      return new TextChange(new TextSpan(body.OpenBraceToken.Span.End, 0), insertion);
    }

    int indentWidth = LineIndent(whole, method.Identifier.SpanStart);
    string indent = new string(' ', indentWidth);
    string inner = new string(' ', indentWidth + 2);
    List<string> lines = [inner + invocation];
    foreach (StatementSyntax statement in body.Statements)
    {
      lines.Add(inner + statement.ToString().Trim());
    }

    string block = "{" + endOfLine + string.Join(endOfLine, lines) + endOfLine + indent + "}";
    int start = body.OpenBraceToken.SpanStart;
    while (start > 0 && whole[start - 1] is ' ' or '\t')
    {
      start--;
    }

    return new TextChange(new TextSpan(start, body.CloseBraceToken.Span.End - start), block.Insert(0, endOfLine + indent));
  }

  private static TextChange ExpressionChange(
    string whole,
    MethodDeclarationSyntax method,
    string invocation,
    string endOfLine)
  {
    ArrowExpressionClauseSyntax arrow = method.ExpressionBody!;
    int indentWidth = LineIndent(whole, method.Identifier.SpanStart);
    string indent = new string(' ', indentWidth);
    string inner = new string(' ', indentWidth + 2);
    string expression = arrow.Expression.ToString().Trim();
    string second = expression + ";";
    string block =
      endOfLine + indent + "{" + endOfLine +
      inner + invocation + endOfLine +
      inner + second + endOfLine +
      indent + "}";

    int start = arrow.SpanStart;
    while (start > 0 && whole[start - 1] is ' ' or '\t')
    {
      start--;
    }

    int end = method.SemicolonToken.Span.End;
    return new TextChange(new TextSpan(start, end - start), block);
  }

  private static int LineIndent(string text, int position)
  {
    int lineStart = position > 0 ? text.LastIndexOf('\n', position - 1) + 1 : 0;
    int indent = 0;
    while (lineStart + indent < text.Length && text[lineStart + indent] == ' ')
    {
      indent++;
    }

    return indent;
  }
}
