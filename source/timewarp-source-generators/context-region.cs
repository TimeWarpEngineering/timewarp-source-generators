#region Purpose
// Reads region names and comment trivia kinds for TWA0004, TWA0053, and TWA0054.
#endregion

#region Design
// The name is the directive's preprocessing message, read from the structured trivia. C# allows
// whitespace between '#' and 'region', so a text search for "#region" misses "# region Purpose".
// The name is exact and case-sensitive: "#region purpose" is not a context region.
#endregion

namespace TimeWarp.SourceGenerators;

internal static class ContextRegion
{
  public const string Purpose = "Purpose";

  private static readonly string[] Names = [Purpose, "Design", "Open Questions"];

  public static string Name(RegionDirectiveTriviaSyntax regionDirectiveTriviaSyntax)
  {
    foreach (SyntaxTrivia syntaxTrivia in regionDirectiveTriviaSyntax.EndOfDirectiveToken.LeadingTrivia)
    {
      if (syntaxTrivia.IsKind(SyntaxKind.PreprocessingMessageTrivia)) return syntaxTrivia.ToString().Trim();
    }

    return string.Empty;
  }

  public static bool IsContext(RegionDirectiveTriviaSyntax regionDirectiveTriviaSyntax)
  {
    string name = Name(regionDirectiveTriviaSyntax);
    foreach (string contextName in Names)
    {
      if (name == contextName) return true;
    }

    return false;
  }

  public static bool IsComment(SyntaxTrivia syntaxTrivia) =>
    syntaxTrivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
    || syntaxTrivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
    || syntaxTrivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
    || syntaxTrivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia);
}
