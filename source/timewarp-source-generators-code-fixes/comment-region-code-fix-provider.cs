#region Purpose
// Removes a TWA0053 comment. Allowed-prefix comments are not diagnosed, so the fix leaves them.
#endregion

#region Design
// Lives in its own assembly so the analyzer assembly does not reference Workspaces (RS1038).
// One action and one equivalence key, so BatchFixer covers a document, a project, and a solution.
// A line with no code is a comment line: the first comment takes the indent, each later comment
// takes the gap in front of it, and the last takes the line break. A comment with code after it
// keeps that indent and takes the spaces before the code. A trailing comment takes the spaces
// in front of it and keeps the line break. A comment with code on both sides keeps one space:
// the spaces in front go only when a space follows, and with a space on neither side the comment
// becomes one space. A documentation comment that already ends in a line break loses only its
// indent, so the next member keeps its own. The spans do not overlap.
// Lines are classified by FullSpan: a /** */ comment's Span starts after "/**", so Span would
// read "/**" as code and leave a blank line.
// IsComment repeats the analyzer's ContextRegion.IsComment: this assembly builds first and the
// analyzer assembly must not reference Workspaces. A test asserts the two agree on every kind.
// TWA0054 has no fix.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Deletes the comment TWA0053 reported and the whitespace that belongs to it. A comment between two tokens leaves one space.</summary>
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

    (List<SyntaxTrivia> remove, bool commentBecomesSpace) = TriviaToRemove(trivia);
    SyntaxNode updated = root.ReplaceTrivia(
      remove,
      (original, _) =>
        commentBecomesSpace && original.SpanStart == start
          ? SyntaxFactory.Space
          : default);
    return document.WithSyntaxRoot(updated);
  }

  private static (List<SyntaxTrivia> Trivia, bool CommentBecomesSpace) TriviaToRemove(SyntaxTrivia comment)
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
      return (remove, false);
    }

    remove.Add(comment);
    if (EndsWithNewLine(comment))
    {
      AddPrecedingWhitespace(list, index, remove);
      return (remove, false);
    }

    (bool codeBefore, bool codeAfter, bool commentBefore, bool commentAfter) = Classify(comment);
    if (!codeBefore && !codeAfter)
    {
      AddPrecedingWhitespace(list, index, remove);
      if (!commentAfter)
      {
        AddFollowingLineBreak(list, index, remove);
      }

      return (remove, false);
    }

    if (!codeBefore)
    {
      if (commentBefore)
      {
        AddPrecedingWhitespace(list, index, remove);
      }

      if (!commentAfter)
      {
        AddFollowingLineBreak(list, index, remove);
      }

      return (remove, false);
    }

    if (!codeAfter)
    {
      AddPrecedingWhitespace(list, index, remove);
      return (remove, false);
    }

    if (HasSeparatorAfter(comment))
    {
      AddPrecedingWhitespace(list, index, remove);
      return (remove, false);
    }

    return (remove, !HasSeparatorBefore(comment));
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

  private static (bool CodeBefore, bool CodeAfter, bool CommentBefore, bool CommentAfter) Classify(SyntaxTrivia comment)
  {
    if (comment.SyntaxTree is not SyntaxTree tree) return (true, false, false, false);

    SourceText text = tree.GetText();
    TextSpan commentSpan = comment.FullSpan;
    TextLine startLine = text.Lines.GetLineFromPosition(commentSpan.Start);
    int lastCharacter = commentSpan.End > commentSpan.Start ? commentSpan.End - 1 : commentSpan.Start;
    TextLine endLine = text.Lines.GetLineFromPosition(lastCharacter);
    SyntaxNode root = tree.GetRoot();
    List<TextSpan> startSpans = CommentSpans(root, startLine);
    List<TextSpan> endSpans = startLine.Start == endLine.Start ? startSpans : CommentSpans(root, endLine);
    bool codeBefore = HasCode(text, startLine, startLine.Start, commentSpan.Start, startSpans);
    bool codeAfter = HasCode(text, endLine, commentSpan.End, endLine.End, endSpans);
    bool commentBefore = HasOtherComment(startSpans, comment, before: true);
    bool commentAfter = HasOtherComment(endSpans, comment, before: false);
    return (codeBefore, codeAfter, commentBefore, commentAfter);
  }

  private static List<TextSpan> CommentSpans(SyntaxNode root, TextLine line)
  {
    List<TextSpan> spans = [];
    TextSpan lineSpan = TextSpan.FromBounds(line.Start, line.End);
    foreach (SyntaxTrivia trivia in root.DescendantTrivia(lineSpan))
    {
      if (!IsComment(trivia)) continue;

      spans.Add(trivia.FullSpan);
    }

    return spans;
  }

  private static bool HasCode(SourceText text, TextLine line, int from, int to, List<TextSpan> commentSpans)
  {
    if (from < line.Start) from = line.Start;
    if (to > line.End) to = line.End;
    for (int position = from; position < to; position++)
    {
      if (char.IsWhiteSpace(text[position])) continue;
      if (InsideComment(commentSpans, position)) continue;

      return true;
    }

    return false;
  }

  private static bool InsideComment(List<TextSpan> commentSpans, int position)
  {
    foreach (TextSpan span in commentSpans)
    {
      if (span.Start <= position && position < span.End) return true;
    }

    return false;
  }

  private static bool HasOtherComment(List<TextSpan> commentSpans, SyntaxTrivia comment, bool before)
  {
    foreach (TextSpan span in commentSpans)
    {
      if (span == comment.FullSpan) continue;
      if (before && span.End <= comment.FullSpan.Start) return true;
      if (!before && span.Start >= comment.FullSpan.End) return true;
    }

    return false;
  }

  private static bool HasSeparatorBefore(SyntaxTrivia comment) =>
    IsSeparator(comment, comment.FullSpan.Start - 1);

  private static bool HasSeparatorAfter(SyntaxTrivia comment) =>
    IsSeparator(comment, comment.FullSpan.End);

  private static bool IsSeparator(SyntaxTrivia comment, int position)
  {
    if (comment.SyntaxTree is not SyntaxTree tree) return false;

    SourceText text = tree.GetText();
    if (position < 0 || position >= text.Length) return false;

    char character = text[position];
    return character is not ('\n' or '\r') && char.IsWhiteSpace(character);
  }

  private static bool EndsWithNewLine(SyntaxTrivia comment)
  {
    string text = comment.ToFullString();
    return text.Length > 0 && (text[^1] == '\n' || text[^1] == '\r');
  }

  /// <summary>True when <paramref name="trivia"/> is a line, block, or XML doc comment; matches the analyzer's ContextRegion.IsComment.</summary>
  internal static bool IsComment(SyntaxTrivia trivia) =>
    trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
    || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
    || trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
    || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia);
}
