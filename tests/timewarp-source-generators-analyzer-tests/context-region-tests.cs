#region Purpose
// Region-name cases for TWA0004 and TWA0053: spaced and tabbed directives, nesting, and policy pins.
#endregion

#region Design
// C# allows whitespace between '#' and 'region'. Each case names the directive text it uses.
// The empty-Purpose and type-spanning-Design cases pin current behavior; both are open policy
// questions in the analyzers' Open Questions regions, not settled rules.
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
    ("design region around a type shelters its comments", DesignAroundAType_Should_ShelterItsComments)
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

  private static Task<ImmutableArray<Diagnostic>> AnalyzeCommentsAsync(string source) =>
    AnalyzerTestDriver.AnalyzeAsync(new CommentRegionAnalyzer(), source, "/src/widget.cs", enabledIds: Enabled);

  private static int Count(ImmutableArray<Diagnostic> diagnostics, string id) =>
    diagnostics.Count(diagnostic => diagnostic.Id == id);
}
