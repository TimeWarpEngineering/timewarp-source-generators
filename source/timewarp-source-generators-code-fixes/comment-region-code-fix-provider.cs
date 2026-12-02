#region Purpose
// Removes a TWA0053 comment. Allowed-prefix comments are not diagnosed, so the fix leaves them.
#endregion

#region Design
// Lives in its own assembly so the analyzer assembly does not reference Workspaces (RS1038).
// The diagnostic id is the same string the analyzer reports. One action, one equivalence key,
// so BatchFixer covers a document, a project, and a solution. Each action deletes one comment
// trivia from the tree it was given. BatchFixer merges those deletions. TWA0054 has no fix.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Deletes the comment TWA0053 reported.</summary>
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

    SyntaxNode updated = root.ReplaceTrivia(trivia, Array.Empty<SyntaxTrivia>());
    return document.WithSyntaxRoot(updated);
  }

  private static bool IsComment(SyntaxTrivia trivia) =>
    trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
    || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
    || trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
    || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia);
}
