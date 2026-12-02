#region Purpose
// Removes a TWA0053 comment. Allowed-prefix comments are not diagnosed, so the fix leaves them.
#endregion

#region Design
// Lives in its own assembly so the analyzer assembly does not reference Workspaces (RS1038).
// One action and one equivalence key, so BatchFixer covers a document, a project, and a solution.
// Each action deletes one comment's trivia spans: the indent and the line break of a full-line
// comment, or the spaces before a trailing comment. A documentation comment that already ends
// in a line break loses only its indent, so the next member keeps its own. The spans do not
// overlap, so fix-all can merge them. TWA0054 has no fix.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Deletes the comment TWA0053 reported, and the whitespace that belongs to that comment.</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(CommentRegionCodeFixProvider))]
[Shared]
public sealed class CommentRegionCodeFixProvider : CodeFixProvider
{
  /// <summary>Diagnostic this provider fixes. Matches <c>CommentRegionAnalyzer.OutsideRegionDiagnosticId</c>.</summary>
  public const string FixableDiagnosticId = "TWA0053";

  private const string Title = "Remove comment";

  /// <summary>Equivalence key BatchFixer uses to group remove-comment actions.</summary>
  internal const string EquivalenceKey = Title;

  /// <summary>Diagnostics this provider fixes.</summary>
  public override ImmutableArray<string> FixableDiagnosticIds => [FixableDiagnosticId];

  /// <summary>Fix-all for a document, a project, and a solution.</summary>
  public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

  /// <summary>Registers one remove-comment action for each TWA0053 diagnostic.</summary>
  public override Task RegisterCodeFixesAsync(CodeFixContext context)
  {
    foreach (Diagnostic diagnostic in context.Diagnostics)
    {
      if (diagnostic.Id != FixableDiagnosticId) continue;

      context.RegisterCodeFix(
        CodeAction.Create(
          title: Title,
          createChangedDocument: cancellationToken => RemoveAsync(context.Document, diagnostic, cancellationToken),
          equivalenceKey: EquivalenceKey),
        diagnostic);
    }

    return Task.CompletedTask;
  }

  private static async Task<Document> RemoveAsync(
    Document document,
    Diagnostic diagnostic,
    CancellationToken cancellationToken)
  {
    SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    if (root is null) return document;

    int start = diagnostic.Location.SourceSpan.Start;
    SyntaxTrivia trivia = root.FindTrivia(start);
    if (trivia.SpanStart != start || !IsComment(trivia)) return document;

    SyntaxNode updated = root.ReplaceTrivia(TriviaToRemove(trivia), static (_, _) => default);
    return document.WithSyntaxRoot(updated);
  }

  private static List<SyntaxTrivia> TriviaToRemove(SyntaxTrivia comment)
  {
    List<SyntaxTrivia> remove = [];
    SyntaxToken token = comment.Token;
    SyntaxTriviaList list = token.LeadingTrivia;
    int index = list.IndexOf(comment);
    if (index < 0)
    {
      list = token.TrailingTrivia;
      index = list.IndexOf(comment);
    }

    if (index < 0)
    {
      remove.Add(comment);
      return remove;
    }

    AddPrecedingWhitespace(list, index, remove);
    remove.Add(comment);
    if (IsFullLine(comment) && !EndsWithNewLine(comment))
    {
      AddFollowingLineBreak(list, index, remove);
    }

    return remove;
  }

  private static void AddPrecedingWhitespace(SyntaxTriviaList list, int commentIndex, List<SyntaxTrivia> remove)
  {
    for (int index = commentIndex - 1; index >= 0; index--)
    {
      if (!list[index].IsKind(SyntaxKind.WhitespaceTrivia)) return;

      remove.Add(list[index]);
    }
  }

  private static void AddFollowingLineBreak(SyntaxTriviaList list, int commentIndex, List<SyntaxTrivia> remove)
  {
    int index = commentIndex + 1;
    while (index < list.Count && list[index].IsKind(SyntaxKind.WhitespaceTrivia))
    {
      remove.Add(list[index]);
      index++;
    }

    if (index < list.Count && list[index].IsKind(SyntaxKind.EndOfLineTrivia))
    {
      remove.Add(list[index]);
    }
  }

  private static bool IsFullLine(SyntaxTrivia comment)
  {
    SyntaxTree? tree = comment.SyntaxTree;
    if (tree is null) return false;

    SourceText text = tree.GetText();
    TextLine line = text.Lines.GetLineFromPosition(comment.SpanStart);
    for (int position = line.Start; position < comment.SpanStart; position++)
    {
      if (!char.IsWhiteSpace(text[position])) return false;
    }

    return true;
  }

  private static bool EndsWithNewLine(SyntaxTrivia comment)
  {
    string text = comment.ToFullString();
    return text.Length > 0 && (text[^1] == '\n' || text[^1] == '\r');
  }

  private static bool IsComment(SyntaxTrivia trivia) =>
    trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
    || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
    || trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
    || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia);
}
