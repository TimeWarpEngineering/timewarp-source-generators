#region Purpose
// Inserts the missing base call that TWA0055 reported.
#endregion

#region Design
// Lives in its own assembly so the analyzer assembly does not reference Workspaces (RS1038).
// The edit is a text change on the method only, so fix-all can merge several methods.
// An async override awaits the base call when the method does not return void. An async void
// override inserts the call without await, because the base returns void. A non-async
// Task or ValueTask expression body becomes a return of the original expression.
// ref, out, in, and ref readonly stay on the arguments. The call is the first statement.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Inserts <c>base.M(args);</c> as the first statement of the override TWA0055 reported.</summary>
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

  /// <summary>Registers one base-call action for each TWA0055 diagnostic.</summary>
  public override Task RegisterCodeFixesAsync(CodeFixContext context)
  {
    foreach (Diagnostic diagnostic in context.Diagnostics)
    {
      if (diagnostic.Id != FixableDiagnosticId) continue;

      context.RegisterCodeFix(
        CodeAction.Create(
          title: Title,
          createChangedDocument: cancellationToken => InsertAsync(context.Document, diagnostic, cancellationToken),
          equivalenceKey: EquivalenceKey),
        diagnostic);
    }

    return Task.CompletedTask;
  }

  private static async Task<Document> InsertAsync(
    Document document,
    Diagnostic diagnostic,
    CancellationToken cancellationToken)
  {
    SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    if (root is null) return document;

    MethodDeclarationSyntax? method = root
      .FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true)
      .FirstAncestorOrSelf<MethodDeclarationSyntax>();
    if (method is null) return document;
    if (method.Body is null && method.ExpressionBody is null) return document;

    SourceText text = root.GetText();
    string whole = text.ToString();
    string endOfLine = whole.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
    bool isAsync = method.Modifiers.Any(static token => token.IsKind(SyntaxKind.AsyncKeyword));
    bool returnsVoid = method.ReturnType is PredefinedTypeSyntax predefined
      && predefined.Keyword.IsKind(SyntaxKind.VoidKeyword);
    string invocation = Invocation(method, isAsync && !returnsVoid);
    TextChange change = method.Body is BlockSyntax body
      ? BlockChange(whole, method, body, invocation, endOfLine)
      : ExpressionChange(whole, method, invocation, endOfLine, returnsVoid || isAsync);

    return document.WithText(text.WithChanges(change));
  }

  private static string Invocation(MethodDeclarationSyntax method, bool awaitCall)
  {
    string typeArguments = method.TypeParameterList is null
      ? ""
      : method.TypeParameterList.ToString();
    string arguments = string.Join(", ", method.ParameterList.Parameters.Select(Argument));
    string call = "base." + method.Identifier.ValueText + typeArguments + "(" + arguments + ");";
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
    return prefix + parameter.Identifier.ValueText;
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
    string endOfLine,
    bool expressionIsStatement)
  {
    ArrowExpressionClauseSyntax arrow = method.ExpressionBody!;
    int indentWidth = LineIndent(whole, method.Identifier.SpanStart);
    string indent = new string(' ', indentWidth);
    string inner = new string(' ', indentWidth + 2);
    string expression = arrow.Expression.ToString().Trim();
    string second = expressionIsStatement ? expression + ";" : "return " + expression + ";";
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
