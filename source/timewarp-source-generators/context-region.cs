#region Purpose
// Reads region names and comment trivia kinds for TWA0004, TWA0053, and TWA0054.
#endregion

#region Design
// The name is the directive's preprocessing message, read from the structured trivia. C# allows
// whitespace between '#' and 'region', so a text search for "#region" misses "# region Purpose".
// The name is exact and case-sensitive: "#region purpose" is not a context region.
// The code-fix assembly keeps its own comment predicate: it cannot reference this assembly
// (this assembly builds after it), and this assembly must not reference Workspaces (RS1038).
// A test asserts both predicates agree on every trivia kind a parsed file produces.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Region names and comment kinds shared by the Purpose and comment-region analyzers.</summary>
internal static class ContextRegion
{
  /// <summary>Region that states what a file is for.</summary>
  public const string Purpose = "Purpose";

  private static readonly string[] Names = [Purpose, "Design", "Open Questions"];

  /// <summary>The name after <c>#region</c>, trimmed; empty when the directive has none.</summary>
  public static string Name(RegionDirectiveTriviaSyntax region)
  {
    foreach (SyntaxTrivia trivia in region.EndOfDirectiveToken.LeadingTrivia)
    {
      if (trivia.IsKind(SyntaxKind.PreprocessingMessageTrivia)) return trivia.ToString().Trim();
    }

    return string.Empty;
  }

  /// <summary>True when <paramref name="region"/> is Purpose, Design, or Open Questions.</summary>
  public static bool IsContext(RegionDirectiveTriviaSyntax region)
  {
    string name = Name(region);
    foreach (string contextName in Names)
    {
      if (name == contextName) return true;
    }

    return false;
  }

  /// <summary>True when <paramref name="trivia"/> is a line, block, or XML doc comment.</summary>
  public static bool IsComment(SyntaxTrivia trivia) =>
    trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
    || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
    || trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
    || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia);
}
