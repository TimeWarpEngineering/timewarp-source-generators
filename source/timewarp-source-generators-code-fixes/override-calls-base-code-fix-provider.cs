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

/// <summary>
/// Inserts <c>base.M(args);</c> as the first statement of a void or async override TWA0055 reported.
/// A non-async <c>Task</c> or <c>ValueTask</c> override is left unchanged.
/// An async override that already discards a base call of the overridden method awaits that call and inserts nothing else.
/// No action is offered when the edit would add a compiler error.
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

  /// <summary>Registers one base-call action for each TWA0055 diagnostic whose edit compiles.</summary>
  public override async Task RegisterCodeFixesAsync(CodeFixContext context)
  {
    foreach (Diagnostic diagnostic in context.Diagnostics)
    {
      if (diagnostic.Id != FixableDiagnosticId) continue;

      Document? changed = await FixAsync(context.Document, diagnostic, context.CancellationToken).ConfigureAwait(false);
      if (changed is null) continue;

      context.RegisterCodeFix(
        CodeAction.Create(
          title: Title,
          createChangedDocument: _ => Task.FromResult(changed),
          equivalenceKey: EquivalenceKey),
        diagnostic);
    }
  }

  private static async Task<Document?> FixAsync(
    Document document,
    Diagnostic diagnostic,
    CancellationToken cancellationToken)
  {
    SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    if (root is null) return null;

    MethodDeclarationSyntax? method = FindMethod(root, diagnostic.Location.SourceSpan);
    if (method is null) return null;
    if (method.Body is null && method.ExpressionBody is null) return null;

    bool isAsync = method.Modifiers.Any(static token => token.IsKind(SyntaxKind.AsyncKeyword));
    bool returnsVoid = method.ReturnType is PredefinedTypeSyntax predefined
      && predefined.Keyword.IsKind(SyntaxKind.VoidKeyword);
    if (!isAsync && !returnsVoid) return null;

    SemanticModel? semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
    if (semanticModel is null) return null;

    SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
    bool awaitCall = isAsync && !returnsVoid;
    TextChange[] edits = awaitCall
      ? AwaitDiscardedCalls(method, semanticModel, cancellationToken)
      : [];
    if (edits.Length == 0)
    {
      edits = [InsertionEdit(text, method, Invocation(method, awaitCall))];
    }

    Document changed = document.WithText(text.WithChanges(edits));
    bool compiles = await AddsNoErrorAsync(semanticModel, method, changed, cancellationToken).ConfigureAwait(false);
    return compiles ? changed : null;
  }

  private static MethodDeclarationSyntax? FindMethod(SyntaxNode root, TextSpan span) =>
    root
      .FindNode(span, getInnermostNodeForTie: true)
      .FirstAncestorOrSelf<MethodDeclarationSyntax>();

  private static async Task<bool> AddsNoErrorAsync(
    SemanticModel before,
    MethodDeclarationSyntax method,
    Document changed,
    CancellationToken cancellationToken)
  {
    SyntaxNode? root = await changed.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    SemanticModel? after = await changed.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
    if (root is null || after is null) return false;

    MethodDeclarationSyntax? edited = root
      .FindToken(method.SpanStart)
      .Parent?
      .FirstAncestorOrSelf<MethodDeclarationSyntax>();
    if (edited is null) return false;

    Dictionary<string, int> allowed = ErrorCounts(before.GetDiagnostics(method.Span, cancellationToken));
    foreach (KeyValuePair<string, int> error in ErrorCounts(after.GetDiagnostics(edited.Span, cancellationToken)))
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

  private static string Invocation(MethodDeclarationSyntax method, bool awaitCall)
  {
    string typeArguments = method.TypeParameterList is null
      ? ""
      : "<" + string.Join(", ", method.TypeParameterList.Parameters.Select(static parameter => parameter.Identifier.Text)) + ">";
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
    string prefix = isRef && isReadonly ? "in "
      : isRef ? "ref "
      : isOut ? "out "
      : isIn ? "in "
      : "";
    return prefix + parameter.Identifier.Text;
  }

  private static TextChange[] AwaitDiscardedCalls(
    MethodDeclarationSyntax method,
    SemanticModel semanticModel,
    CancellationToken cancellationToken)
  {
    if (semanticModel.GetDeclaredSymbol(method, cancellationToken) is not IMethodSymbol declared) return [];
    if (declared.OverriddenMethod is not IMethodSymbol overridden) return [];

    SyntaxNode body = method.Body is not null ? method.Body : method.ExpressionBody!;
    List<TextChange> changes = [];
    foreach (InvocationExpressionSyntax invocation in OverrideCallsBaseShape.BaseInvocations(body))
    {
      if (!OverrideCallsBaseShape.CallsTarget(invocation, overridden, semanticModel, cancellationToken)) continue;

      ExpressionSyntax? discarded = OverrideCallsBaseShape.DiscardedExpression(
        invocation,
        asyncArrowDiscards: true,
        semanticModel,
        cancellationToken);
      if (discarded is null) continue;

      changes.Add(new TextChange(new TextSpan(discarded.SpanStart, 0), "await "));
    }

    changes.Sort(static (left, right) => left.Span.Start.CompareTo(right.Span.Start));
    return [.. changes];
  }

  private static TextChange InsertionEdit(SourceText text, MethodDeclarationSyntax method, string invocation)
  {
    string whole = text.ToString();
    string endOfLine = EndOfLine(whole, method);
    string memberIndent = LineIndent(text, method.Identifier.SpanStart);
    string unit = IndentUnit(text, method, memberIndent);

    return method.Body is BlockSyntax body
      ? BlockEdit(text, whole, body, invocation, endOfLine, memberIndent, unit)
      : ArrowEdit(whole, method, invocation, endOfLine, memberIndent, unit);
  }

  private static TextChange BlockEdit(
    SourceText text,
    string whole,
    BlockSyntax body,
    string invocation,
    string endOfLine,
    string memberIndent,
    string unit)
  {
    SyntaxToken open = body.OpenBraceToken;
    SyntaxToken close = body.CloseBraceToken;
    bool sameLine = text.Lines.GetLineFromPosition(open.SpanStart).LineNumber
      == text.Lines.GetLineFromPosition(close.SpanStart).LineNumber;
    if (sameLine)
    {
      string content = whole[open.Span.End..close.SpanStart].Trim();
      string inner = memberIndent + unit;
      string block =
        "{" + endOfLine +
        inner + invocation + endOfLine +
        (content.Length == 0 ? "" : inner + content + endOfLine) +
        memberIndent + "}";
      return Replace(whole, open.SpanStart, close.Span.End, block, endOfLine, memberIndent);
    }

    string statementIndent = StatementIndent(text, body) ?? LineIndent(text, close.SpanStart) + unit;
    SyntaxTriviaList trailing = open.TrailingTrivia;
    if (trailing.Count > 0 && trailing[trailing.Count - 1].IsKind(SyntaxKind.EndOfLineTrivia))
    {
      string braceEndOfLine = trailing[trailing.Count - 1].ToFullString();
      return new TextChange(new TextSpan(open.FullSpan.End, 0), statementIndent + invocation + braceEndOfLine);
    }

    int next = open.Span.End;
    while (next < whole.Length && whole[next] is ' ' or '\t')
    {
      next++;
    }

    string insertion = endOfLine + statementIndent + invocation + endOfLine + statementIndent;
    return new TextChange(TextSpan.FromBounds(open.Span.End, next), insertion);
  }

  private static TextChange ArrowEdit(
    string whole,
    MethodDeclarationSyntax method,
    string invocation,
    string endOfLine,
    string memberIndent,
    string unit)
  {
    ArrowExpressionClauseSyntax arrow = method.ExpressionBody!;
    SyntaxToken semicolon = method.SemicolonToken;
    string inner = memberIndent + unit;
    string expression = whole[arrow.ArrowToken.Span.End..semicolon.SpanStart].Trim();
    string beforeSemicolon = EndsInLineComment(semicolon) ? endOfLine + inner : "";
    string block =
      "{" + endOfLine +
      inner + invocation + endOfLine +
      inner + expression + beforeSemicolon + ";" + endOfLine +
      memberIndent + "}";
    return Replace(whole, arrow.SpanStart, semicolon.Span.End, block, endOfLine, memberIndent);
  }

  private static bool EndsInLineComment(SyntaxToken semicolon)
  {
    SyntaxToken last = semicolon.GetPreviousToken();
    return last.TrailingTrivia.Any(static trivia => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia))
      || semicolon.LeadingTrivia.Any(static trivia => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia));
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

  private static string? StatementIndent(SourceText text, BlockSyntax body)
  {
    if (body.Statements.Count == 0) return null;

    int start = body.Statements[0].SpanStart;
    TextLine line = text.Lines.GetLineFromPosition(start);
    string indent = LineIndent(text, start);
    return line.Start + indent.Length == start ? indent : null;
  }

  private static string IndentUnit(SourceText text, MethodDeclarationSyntax method, string memberIndent)
  {
    if (method.Parent is BaseTypeDeclarationSyntax type)
    {
      string typeIndent = LineIndent(text, type.Identifier.SpanStart);
      if (memberIndent.Length > typeIndent.Length && memberIndent.StartsWith(typeIndent, StringComparison.Ordinal))
      {
        return memberIndent[typeIndent.Length..];
      }
    }

    return memberIndent.Contains('\t', StringComparison.Ordinal) ? "\t" : "  ";
  }

  private static string EndOfLine(string whole, MethodDeclarationSyntax method)
  {
    int newline = whole.IndexOf('\n', method.SpanStart);
    if (newline < 0) newline = whole.IndexOf('\n', StringComparison.Ordinal);
    if (newline < 0) return "\n";

    return newline > 0 && whole[newline - 1] == '\r' ? "\r\n" : "\n";
  }

  private static string LineIndent(SourceText text, int position)
  {
    TextLine line = text.Lines.GetLineFromPosition(position);
    int end = line.Start;
    while (end < line.End && text[end] is ' ' or '\t')
    {
      end++;
    }

    return text.ToString(TextSpan.FromBounds(line.Start, end));
  }
}
