#region Purpose
// Region-name cases for TWA0004 and TWA0053: spaced and tabbed directives, nesting, and policy pins.
#endregion

#region Design
// C# allows whitespace between '#' and 'region'. Each case names the directive text it uses.
// The empty-Purpose and type-spanning-Design cases pin current behavior; both are open policy
// questions in the analyzers' Open Questions regions, not settled rules.
// The parity case parses every trivia shape these tests use and compares the analyzer's and the
// code fix's comment predicates, so a kind added to one and not the other fails here.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class ContextRegionTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("spaced and tabbed purpose directives satisfy TWA0004", SpacedAndTabbedPurpose_Should_SatisfyTwa0004),
    ("spaced and tabbed context directives shelter comments", SpacedAndTabbedContextRegions_Should_ShelterComments),
    ("spaced lowercase and other names still warn", SpacedOtherRegionNames_Should_Report),
    ("nested context regions shelter comments", NestedContextRegions_Should_ShelterComments),
    ("empty purpose region satisfies TWA0004", EmptyPurpose_Should_SatisfyTwa0004),
    ("design region around a type shelters its comments", DesignAroundAType_Should_ShelterItsComments),
    ("analyzer and code fix agree on comment kinds", CommentPredicates_Should_AgreeOnEveryTriviaKind)
  ];

  private static readonly string[] Enabled =
  [
    CommentRegionAnalyzer.OutsideRegionDiagnosticId,
    CommentRegionAnalyzer.DatedCommentDiagnosticId
  ];

  private static readonly string[] PurposeDirectives =
  [
    "#region Purpose",
    "# region Purpose",
    "#\tregion Purpose",
    "  #  region\tPurpose  "
  ];

  public static async Task SpacedAndTabbedPurpose_Should_SatisfyTwa0004()
  {
    foreach (string directive in PurposeDirectives)
    {
      string source = directive + "\n// what the file is for\n#endregion\nnamespace Contracts;\npublic class Widget;\n";
      ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(new PurposeRegionAnalyzer(), source, "Widget.cs");
      Expect.Equal(0, diagnostics.Length, $"'{directive}' is a Purpose region.");
    }
  }

  public static async Task SpacedAndTabbedContextRegions_Should_ShelterComments()
  {
    string[] directives = [.. PurposeDirectives, "# region Design", "#\tregion Open Questions"];
    foreach (string directive in directives)
    {
      string source = directive + "\n// kept since 1024\n#endregion\npublic class Widget;\n";
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeCommentsAsync(source);
      Expect.Equal(0, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), $"'{directive}' shelters its comment.");
      Expect.Equal(1, Count(diagnostics, CommentRegionAnalyzer.DatedCommentDiagnosticId), $"'{directive}' text is still dated.");
    }
  }

  public static async Task SpacedOtherRegionNames_Should_Report()
  {
    foreach (string directive in new[] { "# region purpose", "#\tregion Other", "# region" })
    {
      string source = directive + "\n// not sheltered\n#endregion\npublic class Widget;\n";
      ImmutableArray<Diagnostic> comments = await AnalyzeCommentsAsync(source);
      Expect.Equal(1, Count(comments, CommentRegionAnalyzer.OutsideRegionDiagnosticId), $"'{directive}' is not a context region.");

      ImmutableArray<Diagnostic> purpose = await AnalyzerTestDriver.AnalyzeAsync(new PurposeRegionAnalyzer(), source, "Widget.cs");
      Expect.Equal(1, purpose.Length, $"'{directive}' is not a Purpose region.");
    }
  }

  public static async Task NestedContextRegions_Should_ShelterComments()
  {
    const string source =
      """
      #region Design
      // outer
      # region Purpose
      // inner context
      #endregion
      #region Helpers
      // inner other, outer Design
      #endregion
      // outer again
      #endregion
      // after
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeCommentsAsync(source);
    Expect.Equal(1, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "Only the comment after the outer #endregion is outside.");
    Expect.Require(diagnostics, 11, 1, 9, "outside", "The reported comment is the one after the regions.");
  }

  public static async Task EmptyPurpose_Should_SatisfyTwa0004()
  {
    const string source =
      """
      #region Purpose
      #endregion
      namespace Contracts;
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(new PurposeRegionAnalyzer(), source, "Widget.cs");
    Expect.Equal(0, diagnostics.Length, "An empty Purpose region is clean today (open policy question B3).");
  }

  public static async Task DesignAroundAType_Should_ShelterItsComments()
  {
    const string source =
      """
      #region Design
      public class Widget
      {
        // inside a type the Design region spans
        public int Count { get; set; } // trailing
      }
      #endregion
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeCommentsAsync(source);
    Expect.Equal(0, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "A Design region around a type shelters its comments today (open policy question B2).");
  }

  public static Task CommentPredicates_Should_AgreeOnEveryTriviaKind()
  {
    const string source =
      """
      #!/usr/bin/env dotnet
      #:package TimeWarp.Nuru@1.0.0
      #pragma warning restore CS0168
      # region Purpose
      // line
      /* block */
      #endregion
      #if false
      disabled text
      #endif
      #define FLAG
      /// <summary>Doc.</summary>
      /** <summary>Block doc.</summary> */
      public class Widget
      {
        #nullable enable
        public int Count { get; set; } // trailing
      }
      """;

    SyntaxTree tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest));
    HashSet<SyntaxKind> kinds = [];
    int comments = 0;
    foreach (SyntaxTrivia trivia in tree.GetRoot().DescendantTrivia(descendIntoTrivia: true))
    {
      kinds.Add(trivia.Kind());
      bool analyzer = ContextRegion.IsComment(trivia);
      Expect.Equal(analyzer, CommentRegionCodeFixProvider.IsComment(trivia), $"{trivia.Kind()} agrees.");
      if (analyzer) comments++;
    }

    foreach (SyntaxKind kind in new[]
    {
      SyntaxKind.SingleLineCommentTrivia,
      SyntaxKind.MultiLineCommentTrivia,
      SyntaxKind.SingleLineDocumentationCommentTrivia,
      SyntaxKind.MultiLineDocumentationCommentTrivia,
      SyntaxKind.RegionDirectiveTrivia,
      SyntaxKind.PreprocessingMessageTrivia,
      SyntaxKind.DisabledTextTrivia,
      SyntaxKind.PragmaWarningDirectiveTrivia,
      SyntaxKind.WhitespaceTrivia,
      SyntaxKind.EndOfLineTrivia
    })
    {
      Expect.True(kinds.Contains(kind), $"The fixture produces {kind}.");
    }

    Expect.Equal(5, comments, "Line, block, both doc forms, and the trailing comment.");
    return Task.CompletedTask;
  }

  private static Task<ImmutableArray<Diagnostic>> AnalyzeCommentsAsync(string source) =>
    AnalyzerTestDriver.AnalyzeAsync(new CommentRegionAnalyzer(), source, "/src/widget.cs", enabledIds: Enabled);

  private static int Count(ImmutableArray<Diagnostic> diagnostics, string id) =>
    diagnostics.Count(diagnostic => diagnostic.Id == id);
}
