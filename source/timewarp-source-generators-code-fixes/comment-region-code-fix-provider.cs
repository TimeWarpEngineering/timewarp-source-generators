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
// becomes one space. The spans do not overlap.
// A standalone /// block takes its indent and its own line break. After code, the fix replaces
// the block with its line break and removes the spaces before it. Roslyn puts the block in the
// next token's leading trivia, so the fix looks for those spaces in the previous token's
// trailing trivia.
// Lines are classified by FullSpan: a /** */ comment's Span starts after "/**", so Span would
// read "/**" as code and leave a blank line.
// TWA0054 has no fix.
#endregion

namespace TimeWarp.SourceGenerators;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(CommentRegionCodeFixProvider))]
[Shared]
public sealed class CommentRegionCodeFixProvider : CodeFixProvider
{
  public const string FixableDiagnosticId = "TWA0053";

  private const string Title = "Remove comment";

  internal const string EquivalenceKey = Title;

  public override ImmutableArray<string> FixableDiagnosticIds => [FixableDiagnosticId];

  public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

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
    SyntaxNode? rootSyntaxNode = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    if (rootSyntaxNode is null) return document;

    int start = diagnostic.Location.SourceSpan.Start;
    SyntaxTrivia syntaxTrivia = rootSyntaxNode.FindTrivia(start);
    if (syntaxTrivia.SpanStart != start || !ContextRegion.IsComment(syntaxTrivia)) return document;

    (List<SyntaxTrivia> remove, SyntaxTrivia replacementSyntaxTrivia) = TriviaToRemove(syntaxTrivia);
    SyntaxNode updatedSyntaxNode = rootSyntaxNode.ReplaceTrivia(
      remove,
      (originalSyntaxTrivia, _) => originalSyntaxTrivia == syntaxTrivia ? replacementSyntaxTrivia : default);
    return document.WithSyntaxRoot(updatedSyntaxNode);
  }

  private static (List<SyntaxTrivia> Trivia, SyntaxTrivia Replacement) TriviaToRemove(SyntaxTrivia commentSyntaxTrivia)
  {
    List<SyntaxTrivia> remove = [];
    SyntaxToken syntaxToken = commentSyntaxTrivia.Token;
    SyntaxTriviaList syntaxTriviaList = syntaxToken.LeadingTrivia;
    int index = syntaxTriviaList.IndexOf(commentSyntaxTrivia);
    if (index < 0)
    {
      syntaxTriviaList = syntaxToken.TrailingTrivia;
      index = syntaxTriviaList.IndexOf(commentSyntaxTrivia);
    }

    if (index < 0)
    {
      remove.Add(commentSyntaxTrivia);
      return (remove, default);
    }

    remove.Add(commentSyntaxTrivia);
    (bool codeBefore, bool codeAfter, bool commentBefore, bool commentAfter) = Classify(commentSyntaxTrivia);
    string text = commentSyntaxTrivia.ToFullString();
    if (text.Length > 0 && text[^1] is '\n' or '\r')
    {
      AddPrecedingWhitespace(syntaxTriviaList, index, remove);
      if (!codeBefore) return (remove, default);

      if (index == 0 && syntaxTriviaList == syntaxToken.LeadingTrivia)
      {
        SyntaxTriviaList trailingSyntaxTriviaList = syntaxToken.GetPreviousToken().TrailingTrivia;
        AddPrecedingWhitespace(trailingSyntaxTriviaList, trailingSyntaxTriviaList.Count, remove);
      }

      string lineBreak = text.EndsWith("\r\n", StringComparison.Ordinal) ? "\r\n" : text[^1].ToString();
      return (remove, SyntaxFactory.EndOfLine(lineBreak));
    }

    if (!codeBefore && !codeAfter)
    {
      AddPrecedingWhitespace(syntaxTriviaList, index, remove);
      if (!commentAfter)
      {
        AddFollowingLineBreak(syntaxTriviaList, index, remove);
      }

      return (remove, default);
    }

    if (!codeBefore)
    {
      if (commentBefore)
      {
        AddPrecedingWhitespace(syntaxTriviaList, index, remove);
      }

      if (!commentAfter)
      {
        AddFollowingLineBreak(syntaxTriviaList, index, remove);
      }

      return (remove, default);
    }

    if (!codeAfter)
    {
      AddPrecedingWhitespace(syntaxTriviaList, index, remove);
      return (remove, default);
    }

    if (HasSeparatorAfter(commentSyntaxTrivia))
    {
      AddPrecedingWhitespace(syntaxTriviaList, index, remove);
      return (remove, default);
    }

    return (remove, HasSeparatorBefore(commentSyntaxTrivia) ? default : SyntaxFactory.Space);
  }

  private static void AddPrecedingWhitespace(SyntaxTriviaList syntaxTriviaList, int commentIndex, List<SyntaxTrivia> remove)
  {
    for (int index = commentIndex - 1; index >= 0; index--)
    {
      if (!syntaxTriviaList[index].IsKind(SyntaxKind.WhitespaceTrivia)) return;

      remove.Add(syntaxTriviaList[index]);
    }
  }

  private static void AddFollowingLineBreak(SyntaxTriviaList syntaxTriviaList, int commentIndex, List<SyntaxTrivia> remove)
  {
    int index = commentIndex + 1;
    while (index < syntaxTriviaList.Count && syntaxTriviaList[index].IsKind(SyntaxKind.WhitespaceTrivia))
    {
      remove.Add(syntaxTriviaList[index]);
      index++;
    }

    if (index < syntaxTriviaList.Count && syntaxTriviaList[index].IsKind(SyntaxKind.EndOfLineTrivia))
    {
      remove.Add(syntaxTriviaList[index]);
    }
  }

  private static (bool CodeBefore, bool CodeAfter, bool CommentBefore, bool CommentAfter) Classify(SyntaxTrivia commentSyntaxTrivia)
  {
    if (commentSyntaxTrivia.SyntaxTree is not SyntaxTree syntaxTree) return (true, false, false, false);

    SourceText sourceText = syntaxTree.GetText();
    TextSpan commentTextSpan = commentSyntaxTrivia.FullSpan;
    TextLine startTextLine = sourceText.Lines.GetLineFromPosition(commentTextSpan.Start);
    int lastCharacter = commentTextSpan.End > commentTextSpan.Start ? commentTextSpan.End - 1 : commentTextSpan.Start;
    TextLine endTextLine = sourceText.Lines.GetLineFromPosition(lastCharacter);
    SyntaxNode rootSyntaxNode = syntaxTree.GetRoot();
    List<TextSpan> startSpans = CommentSpans(rootSyntaxNode, startTextLine);
    List<TextSpan> endSpans = startTextLine.Start == endTextLine.Start ? startSpans : CommentSpans(rootSyntaxNode, endTextLine);
    bool codeBefore = HasCode(sourceText, startTextLine, startTextLine.Start, commentTextSpan.Start, startSpans);
    bool codeAfter = HasCode(sourceText, endTextLine, commentTextSpan.End, endTextLine.End, endSpans);
    bool commentBefore = HasOtherComment(startSpans, commentSyntaxTrivia, before: true);
    bool commentAfter = HasOtherComment(endSpans, commentSyntaxTrivia, before: false);
    return (codeBefore, codeAfter, commentBefore, commentAfter);
  }

  private static List<TextSpan> CommentSpans(SyntaxNode rootSyntaxNode, TextLine textLine)
  {
    List<TextSpan> spans = [];
    TextSpan lineTextSpan = TextSpan.FromBounds(textLine.Start, textLine.End);
    foreach (SyntaxTrivia syntaxTrivia in rootSyntaxNode.DescendantTrivia(lineTextSpan))
    {
      if (!ContextRegion.IsComment(syntaxTrivia)) continue;

      spans.Add(syntaxTrivia.FullSpan);
    }

    return spans;
  }

  private static bool HasCode(SourceText sourceText, TextLine textLine, int from, int to, List<TextSpan> commentSpans)
  {
    if (from < textLine.Start) from = textLine.Start;
    if (to > textLine.End) to = textLine.End;
    for (int position = from; position < to; position++)
    {
      if (char.IsWhiteSpace(sourceText[position])) continue;
      if (InsideComment(commentSpans, position)) continue;

      return true;
    }

    return false;
  }

  private static bool InsideComment(List<TextSpan> commentSpans, int position)
  {
    foreach (TextSpan textSpan in commentSpans)
    {
      if (textSpan.Start <= position && position < textSpan.End) return true;
    }

    return false;
  }

  private static bool HasOtherComment(List<TextSpan> commentSpans, SyntaxTrivia commentSyntaxTrivia, bool before)
  {
    foreach (TextSpan textSpan in commentSpans)
    {
      if (textSpan == commentSyntaxTrivia.FullSpan) continue;
      if (before && textSpan.End <= commentSyntaxTrivia.FullSpan.Start) return true;
      if (!before && textSpan.Start >= commentSyntaxTrivia.FullSpan.End) return true;
    }

    return false;
  }

  private static bool HasSeparatorBefore(SyntaxTrivia commentSyntaxTrivia) =>
    IsSeparator(commentSyntaxTrivia, commentSyntaxTrivia.FullSpan.Start - 1);

  private static bool HasSeparatorAfter(SyntaxTrivia commentSyntaxTrivia) =>
    IsSeparator(commentSyntaxTrivia, commentSyntaxTrivia.FullSpan.End);

  private static bool IsSeparator(SyntaxTrivia commentSyntaxTrivia, int position)
  {
    if (commentSyntaxTrivia.SyntaxTree is not SyntaxTree syntaxTree) return false;

    SourceText sourceText = syntaxTree.GetText();
    if (position < 0 || position >= sourceText.Length) return false;

    char character = sourceText[position];
    return character is not ('\n' or '\r') && char.IsWhiteSpace(character);
  }
}
