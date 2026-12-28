#region Purpose
// Inserts the missing base call that TWA0055 reported.
#endregion

#region Design
// Lives in its own assembly so the analyzer assembly does not reference Workspaces (RS1038).
// The edit is a text change on the method only, so fix-all can merge several methods.
// An async override awaits the base call when the method does not return void. An async void
// override inserts the call without await, because the base returns void. A non-async Task
// or ValueTask override gets no fix: a bare call would discard the task.
// A discarded call is awaited in place. OverrideCallsBaseShape, linked from the analyzer
// project, decides discarded, so a call the analyzer does not count is the call the fix
// awaits, ConfigureAwait chains included. The match is the invocation symbol, not the
// argument count. When a discarded call exists the fix never inserts another call.
// The edit is computed when the action is registered. If it adds a compiler error inside the
// method (await inside lock, for example) no action is registered, so fix-all skips that
// method too. Errors are compared by id and count against the method before the edit.
// Arguments: ref, out, and in stay; ref readonly is forwarded as in; verbatim names keep
// the @. Type arguments are the method's type parameter names.
// Text: a block whose open brace ends its line gets one inserted line; the brace line, its
// comments, and the existing statements are untouched. Other shapes are rebuilt around the
// original text between the delimiters, so comments stay. Indentation is copied from the
// file: the first statement's indent when it starts a line, otherwise the brace indent plus
// one unit, where the unit is the member indent minus the containing type's indent. Line
// endings follow the method's own text.
#endregion

namespace TimeWarp.SourceGenerators;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(OverrideCallsBaseCodeFixProvider))]
[Shared]
public sealed class OverrideCallsBaseCodeFixProvider : CodeFixProvider
{
  public const string FixableDiagnosticId = "TWA0055";

  private const string Title = "Call base method";

  internal const string EquivalenceKey = Title;

  public override ImmutableArray<string> FixableDiagnosticIds => [FixableDiagnosticId];

  public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

  public override async Task RegisterCodeFixesAsync(CodeFixContext context)
  {
    foreach (Diagnostic diagnostic in context.Diagnostics)
    {
      if (diagnostic.Id != FixableDiagnosticId) continue;

      Document? changedDocument = await FixAsync(context.Document, diagnostic, context.CancellationToken).ConfigureAwait(false);
      if (changedDocument is null) continue;

      context.RegisterCodeFix(
        CodeAction.Create(
          title: Title,
          createChangedDocument: _ => Task.FromResult(changedDocument),
          equivalenceKey: EquivalenceKey),
        diagnostic);
    }
  }

  private static async Task<Document?> FixAsync(
    Document document,
    Diagnostic diagnostic,
    CancellationToken cancellationToken)
  {
    SyntaxNode? rootSyntaxNode = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    if (rootSyntaxNode is null) return null;

    MethodDeclarationSyntax? methodDeclarationSyntax = FindMethod(rootSyntaxNode, diagnostic.Location.SourceSpan);
    if (methodDeclarationSyntax is null) return null;
    if (methodDeclarationSyntax.Body is null && methodDeclarationSyntax.ExpressionBody is null) return null;

    bool isAsync = methodDeclarationSyntax.Modifiers.Any(static syntaxToken => syntaxToken.IsKind(SyntaxKind.AsyncKeyword));
    bool returnsVoid = methodDeclarationSyntax.ReturnType is PredefinedTypeSyntax predefinedTypeSyntax
      && predefinedTypeSyntax.Keyword.IsKind(SyntaxKind.VoidKeyword);
    if (!isAsync && !returnsVoid) return null;

    SemanticModel? semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
    if (semanticModel is null) return null;

    SourceText sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
    bool awaitCall = isAsync && !returnsVoid;
    TextChange[] edits = awaitCall
      ? AwaitDiscardedCalls(methodDeclarationSyntax, semanticModel, cancellationToken)
      : [];
    if (edits.Length == 0)
    {
      edits = [InsertionEdit(sourceText, methodDeclarationSyntax, Invocation(methodDeclarationSyntax, awaitCall))];
    }

    Document changedDocument = document.WithText(sourceText.WithChanges(edits));
    bool compiles = await AddsNoErrorAsync(semanticModel, methodDeclarationSyntax, changedDocument, cancellationToken).ConfigureAwait(false);
    return compiles ? changedDocument : null;
  }

  private static MethodDeclarationSyntax? FindMethod(SyntaxNode rootSyntaxNode, TextSpan textSpan) =>
    rootSyntaxNode
      .FindNode(textSpan, getInnermostNodeForTie: true)
      .FirstAncestorOrSelf<MethodDeclarationSyntax>();

  private static async Task<bool> AddsNoErrorAsync(
    SemanticModel beforeSemanticModel,
    MethodDeclarationSyntax methodDeclarationSyntax,
    Document changedDocument,
    CancellationToken cancellationToken)
  {
    SyntaxNode? rootSyntaxNode = await changedDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    SemanticModel? afterSemanticModel = await changedDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
    if (rootSyntaxNode is null || afterSemanticModel is null) return false;

    MethodDeclarationSyntax? editedMethodDeclarationSyntax = rootSyntaxNode
      .FindToken(methodDeclarationSyntax.SpanStart)
      .Parent?
      .FirstAncestorOrSelf<MethodDeclarationSyntax>();
    if (editedMethodDeclarationSyntax is null) return false;

    Dictionary<string, int> allowed = ErrorCounts(beforeSemanticModel.GetDiagnostics(methodDeclarationSyntax.Span, cancellationToken));
    foreach (KeyValuePair<string, int> error in ErrorCounts(afterSemanticModel.GetDiagnostics(editedMethodDeclarationSyntax.Span, cancellationToken)))
    {
      if (!allowed.TryGetValue(error.Key, out int count) || error.Value > count) return false;
    }

    return true;
  }

  private static Dictionary<string, int> ErrorCounts(ImmutableArray<Diagnostic> diagnostics)
  {
    Dictionary<string, int> counts = new(StringComparer.Ordinal);
    foreach (Diagnostic diagnostic in diagnostics)
    {
      if (diagnostic.Severity != DiagnosticSeverity.Error) continue;
      counts[diagnostic.Id] = counts.TryGetValue(diagnostic.Id, out int count) ? count + 1 : 1;
    }

    return counts;
  }

  private static string Invocation(MethodDeclarationSyntax methodDeclarationSyntax, bool awaitCall)
  {
    string typeArguments = methodDeclarationSyntax.TypeParameterList is null
      ? ""
      : "<" + string.Join(", ", methodDeclarationSyntax.TypeParameterList.Parameters.Select(static typeParameterSyntax => typeParameterSyntax.Identifier.Text)) + ">";
    string arguments = string.Join(", ", methodDeclarationSyntax.ParameterList.Parameters.Select(Argument));
    string call = "base." + methodDeclarationSyntax.Identifier.Text + typeArguments + "(" + arguments + ");";
    return awaitCall ? "await " + call : call;
  }

  private static string Argument(ParameterSyntax parameterSyntax)
  {
    bool isRef = parameterSyntax.Modifiers.Any(static syntaxToken => syntaxToken.IsKind(SyntaxKind.RefKeyword));
    bool isOut = parameterSyntax.Modifiers.Any(static syntaxToken => syntaxToken.IsKind(SyntaxKind.OutKeyword));
    bool isIn = parameterSyntax.Modifiers.Any(static syntaxToken => syntaxToken.IsKind(SyntaxKind.InKeyword));
    bool isReadonly = parameterSyntax.Modifiers.Any(static syntaxToken => syntaxToken.IsKind(SyntaxKind.ReadOnlyKeyword));
    string prefix = isRef && isReadonly ? "in "
      : isRef ? "ref "
      : isOut ? "out "
      : isIn ? "in "
      : "";
    return prefix + parameterSyntax.Identifier.Text;
  }

  private static TextChange[] AwaitDiscardedCalls(
    MethodDeclarationSyntax methodDeclarationSyntax,
    SemanticModel semanticModel,
    CancellationToken cancellationToken)
  {
    if (semanticModel.GetDeclaredSymbol(methodDeclarationSyntax, cancellationToken) is not IMethodSymbol declaredMethodSymbol) return [];
    if (declaredMethodSymbol.OverriddenMethod is not IMethodSymbol overriddenMethodSymbol) return [];

    SyntaxNode bodySyntaxNode = methodDeclarationSyntax.Body is not null ? methodDeclarationSyntax.Body : methodDeclarationSyntax.ExpressionBody!;
    List<TextChange> changes = [];
    foreach (InvocationExpressionSyntax invocationExpressionSyntax in OverrideCallsBaseShape.BaseInvocations(bodySyntaxNode))
    {
      if (!OverrideCallsBaseShape.CallsTarget(invocationExpressionSyntax, overriddenMethodSymbol, semanticModel, cancellationToken)) continue;

      ExpressionSyntax? discardedExpressionSyntax = OverrideCallsBaseShape.DiscardedExpression(
        invocationExpressionSyntax,
        asyncArrowDiscards: true,
        semanticModel,
        cancellationToken);
      if (discardedExpressionSyntax is null) continue;

      changes.Add(new TextChange(new TextSpan(discardedExpressionSyntax.SpanStart, 0), "await "));
    }

    changes.Sort(static (leftTextChange, rightTextChange) => leftTextChange.Span.Start.CompareTo(rightTextChange.Span.Start));
    return [.. changes];
  }

  private static TextChange InsertionEdit(SourceText sourceText, MethodDeclarationSyntax methodDeclarationSyntax, string invocation)
  {
    string whole = sourceText.ToString();
    string endOfLine = EndOfLine(whole, methodDeclarationSyntax);
    string memberIndent = LineIndent(sourceText, methodDeclarationSyntax.Identifier.SpanStart);
    string unit = IndentUnit(sourceText, methodDeclarationSyntax, memberIndent);

    return methodDeclarationSyntax.Body is BlockSyntax bodyBlockSyntax
      ? BlockEdit(sourceText, whole, bodyBlockSyntax, invocation, endOfLine, memberIndent, unit)
      : ArrowEdit(whole, methodDeclarationSyntax, invocation, endOfLine, memberIndent, unit);
  }

  private static TextChange BlockEdit(
    SourceText sourceText,
    string whole,
    BlockSyntax bodyBlockSyntax,
    string invocation,
    string endOfLine,
    string memberIndent,
    string unit)
  {
    SyntaxToken openSyntaxToken = bodyBlockSyntax.OpenBraceToken;
    SyntaxToken closeSyntaxToken = bodyBlockSyntax.CloseBraceToken;
    bool sameLine = sourceText.Lines.GetLineFromPosition(openSyntaxToken.SpanStart).LineNumber
      == sourceText.Lines.GetLineFromPosition(closeSyntaxToken.SpanStart).LineNumber;
    if (sameLine)
    {
      string content = whole[openSyntaxToken.Span.End..closeSyntaxToken.SpanStart].Trim();
      string inner = memberIndent + unit;
      string block =
        "{" + endOfLine +
        inner + invocation + endOfLine +
        (content.Length == 0 ? "" : inner + content + endOfLine) +
        memberIndent + "}";
      return Replace(whole, openSyntaxToken.SpanStart, closeSyntaxToken.Span.End, block, endOfLine, memberIndent);
    }

    string statementIndent = StatementIndent(sourceText, bodyBlockSyntax) ?? LineIndent(sourceText, closeSyntaxToken.SpanStart) + unit;
    SyntaxTriviaList trailingSyntaxTriviaList = openSyntaxToken.TrailingTrivia;
    if (trailingSyntaxTriviaList.Count > 0 && trailingSyntaxTriviaList[trailingSyntaxTriviaList.Count - 1].IsKind(SyntaxKind.EndOfLineTrivia))
    {
      string braceEndOfLine = trailingSyntaxTriviaList[trailingSyntaxTriviaList.Count - 1].ToFullString();
      return new TextChange(new TextSpan(openSyntaxToken.FullSpan.End, 0), statementIndent + invocation + braceEndOfLine);
    }

    int next = openSyntaxToken.Span.End;
    while (next < whole.Length && whole[next] is ' ' or '\t')
    {
      next++;
    }

    string insertion = endOfLine + statementIndent + invocation + endOfLine + statementIndent;
    return new TextChange(TextSpan.FromBounds(openSyntaxToken.Span.End, next), insertion);
  }

  private static TextChange ArrowEdit(
    string whole,
    MethodDeclarationSyntax methodDeclarationSyntax,
    string invocation,
    string endOfLine,
    string memberIndent,
    string unit)
  {
    ArrowExpressionClauseSyntax arrowExpressionClauseSyntax = methodDeclarationSyntax.ExpressionBody!;
    SyntaxToken semicolonSyntaxToken = methodDeclarationSyntax.SemicolonToken;
    string inner = memberIndent + unit;
    string expression = whole[arrowExpressionClauseSyntax.ArrowToken.Span.End..semicolonSyntaxToken.SpanStart].Trim();
    string beforeSemicolon = EndsInLineComment(semicolonSyntaxToken) ? endOfLine + inner : "";
    string block =
      "{" + endOfLine +
      inner + invocation + endOfLine +
      inner + expression + beforeSemicolon + ";" + endOfLine +
      memberIndent + "}";
    return Replace(whole, arrowExpressionClauseSyntax.SpanStart, semicolonSyntaxToken.Span.End, block, endOfLine, memberIndent);
  }

  private static bool EndsInLineComment(SyntaxToken semicolonSyntaxToken)
  {
    SyntaxToken lastSyntaxToken = semicolonSyntaxToken.GetPreviousToken();
    return lastSyntaxToken.TrailingTrivia.Any(static syntaxTrivia => syntaxTrivia.IsKind(SyntaxKind.SingleLineCommentTrivia))
      || semicolonSyntaxToken.LeadingTrivia.Any(static syntaxTrivia => syntaxTrivia.IsKind(SyntaxKind.SingleLineCommentTrivia));
  }

  private static TextChange Replace(
    string whole,
    int start,
    int end,
    string block,
    string endOfLine,
    string memberIndent)
  {
    int from = start;
    while (from > 0 && whole[from - 1] is ' ' or '\t')
    {
      from--;
    }

    bool atLineStart = from == 0 || whole[from - 1] == '\n';
    string prefix = atLineStart ? memberIndent : endOfLine + memberIndent;
    return new TextChange(TextSpan.FromBounds(from, end), prefix + block);
  }

  private static string? StatementIndent(SourceText sourceText, BlockSyntax bodyBlockSyntax)
  {
    if (bodyBlockSyntax.Statements.Count == 0) return null;

    int start = bodyBlockSyntax.Statements[0].SpanStart;
    TextLine textLine = sourceText.Lines.GetLineFromPosition(start);
    string indent = LineIndent(sourceText, start);
    return textLine.Start + indent.Length == start ? indent : null;
  }

  private static string IndentUnit(SourceText sourceText, MethodDeclarationSyntax methodDeclarationSyntax, string memberIndent)
  {
    if (methodDeclarationSyntax.Parent is BaseTypeDeclarationSyntax baseTypeDeclarationSyntax)
    {
      string typeIndent = LineIndent(sourceText, baseTypeDeclarationSyntax.Identifier.SpanStart);
      if (memberIndent.Length > typeIndent.Length && memberIndent.StartsWith(typeIndent, StringComparison.Ordinal))
      {
        return memberIndent[typeIndent.Length..];
      }
    }

    return memberIndent.Contains('\t', StringComparison.Ordinal) ? "\t" : "  ";
  }

  private static string EndOfLine(string whole, MethodDeclarationSyntax methodDeclarationSyntax)
  {
    int newline = whole.IndexOf('\n', methodDeclarationSyntax.SpanStart);
    if (newline < 0) newline = whole.IndexOf('\n', StringComparison.Ordinal);
    if (newline < 0) return "\n";

    return newline > 0 && whole[newline - 1] == '\r' ? "\r\n" : "\n";
  }

  private static string LineIndent(SourceText sourceText, int position)
  {
    TextLine textLine = sourceText.Lines.GetLineFromPosition(position);
    int end = textLine.Start;
    while (end < textLine.End && sourceText[end] is ' ' or '\t')
    {
      end++;
    }

    return sourceText.ToString(TextSpan.FromBounds(textLine.Start, end));
  }
}
