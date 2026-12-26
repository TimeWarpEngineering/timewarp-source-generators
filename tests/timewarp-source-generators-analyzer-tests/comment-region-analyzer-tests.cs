#region Purpose
// TWA0053 and TWA0054 cases: comment placement, allowed prefixes, and dating phrases.
#endregion

#region Design
// Snippets enable both ids through SpecificDiagnosticOptions except the on-by-default case.
// Per-folder uses SyntaxTreeOptionsProvider, the compiler's folder .editorconfig severity map.
// The pragma case concatenates the directive so this file holds no suppression line.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class CommentRegionAnalyzerTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("descriptors are warnings and on", Descriptors_Should_BeWarningsEnabledByDefault),
    ("enabled by default warns", EnabledByDefault_Should_Report),
    ("line block and xml doc comments warn", LineBlockAndDocComments_Should_ReportOutsideRegions),
    ("comments inside the three regions are clean", CommentsInsideTheThreeRegions_Should_BeClean),
    ("nested region keeps the outer context", NestedRegion_Should_KeepTheOuterContextRegion),
    ("other and lowercase region names warn", OtherRegion_Should_Report),
    ("directives are not comments", Directives_Should_NotReport),
    ("generated and unowned files are clean", GeneratedAndUnownedFiles_Should_BeClean),
    ("allowed prefix skips tooling comments", AllowedPrefix_Should_SkipToolingComments),
    ("allowed prefixes key replaces the default", AllowedPrefixesKey_Should_ReplaceTheDefault),
    ("dating inside regions warns", DatingInsideRegions_Should_ReportTaskNumbersAndPhrases),
    ("dating false positives are clean", DatingFalsePositives_Should_BeClean),
    ("parenthesized size inside a comment warns", ParenthesizedSizeInsideAComment_Should_Report),
    ("dating outside a region is only TWA0053", DatingOutsideARegion_Should_BeOnlyTwa0053),
    ("editorconfig severity enables one folder", EditorConfigSeverity_Should_EnableOneFolder),
    ("pragma disable suppresses TWA0053", PragmaDisable_Should_Suppress)
  ];

  private static readonly string[] Enabled =
  [
    CommentRegionAnalyzer.OutsideRegionDiagnosticId,
    CommentRegionAnalyzer.DatedCommentDiagnosticId
  ];

  public static Task Descriptors_Should_BeWarningsEnabledByDefault()
  {
    ImmutableArray<DiagnosticDescriptor> descriptors = new CommentRegionAnalyzer().SupportedDiagnostics;
    Expect.Equal(2, descriptors.Length, "Two rules.");
    ExpectDescriptor(descriptors[0], CommentRegionAnalyzer.OutsideRegionDiagnosticId);
    ExpectDescriptor(descriptors[1], CommentRegionAnalyzer.DatedCommentDiagnosticId);
    return Task.CompletedTask;
  }

  public static async Task EnabledByDefault_Should_Report()
  {
    const string source =
      """
      public class Widget; // note
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new CommentRegionAnalyzer(),
      source,
      "/src/widget.cs");
    Expect.Equal(1, diagnostics.Length, "TWA0053 reports with no editorconfig entry.");
  }

  public static async Task LineBlockAndDocComments_Should_ReportOutsideRegions()
  {
    const string source =
      """
      // line
      /* block */
      /// <summary>Doc.</summary>
      /** <summary>Block doc.</summary> */
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(4, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "Line, block, and both doc forms.");
    Expect.Equal(0, Count(diagnostics, CommentRegionAnalyzer.DatedCommentDiagnosticId), "Dating is not reported outside a region.");
    Expect.Require(diagnostics, 1, 1, 8, "outside", "The line comment span is the trivia.");
  }

  public static async Task CommentsInsideTheThreeRegions_Should_BeClean()
  {
    const string source =
      """
      #region Purpose
      // what the file is for
      #endregion
      #region Design
      // why it is this way
      #endregion
      #region Open Questions
      // Q1 (2026-12-02, author): none
      #endregion
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(0, diagnostics.Length, "The three regions shelter comments, including an author date.");
  }

  public static async Task NestedRegion_Should_KeepTheOuterContextRegion()
  {
    const string source =
      """
      #region Other
      // out
      #region Design
      // in since 1000
      #endregion
      // out again
      #endregion
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(2, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "Comments in Other are reported.");
    Expect.Equal(1, Count(diagnostics, CommentRegionAnalyzer.DatedCommentDiagnosticId), "The inner Design comment is dated, not placed.");
    Expect.Contains("since 1000", Message(diagnostics, CommentRegionAnalyzer.DatedCommentDiagnosticId), "The phrase is since 1000.");
  }

  public static async Task OtherRegion_Should_Report()
  {
    const string source =
      """
      #region purpose
      // not sheltered
      #endregion
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(1, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "The region name is exact.");
  }

  public static async Task Directives_Should_NotReport()
  {
    const string source =
      """
      #!/usr/bin/env dotnet
      #:package TimeWarp.Nuru@1.0.0
      #pragma warning restore CS1591 // Require documentation again after the generated declarations.
      #if false
      // hidden
      #endif
      #region Purpose
      // Kept.
      #endregion
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(0, diagnostics.Length, "Directives, a shebang, and disabled text are not comments.");
  }

  public static async Task GeneratedAndUnownedFiles_Should_BeClean()
  {
    const string comment =
      """
      public class Widget; // note
      """;

    ImmutableArray<Diagnostic> generatedName = await AnalyzeAsync(comment, "/src/widget.g.cs");
    Expect.Equal(0, generatedName.Length, "*.g.cs is generated.");

    ImmutableArray<Diagnostic> generatedHeader = await AnalyzeAsync("// <auto-generated/>\npublic class Widget;\n");
    Expect.Equal(0, generatedHeader.Length, "An auto-generated header skips the tree.");

    ImmutableArray<Diagnostic> obj = await AnalyzeAsync(comment, "/repo/obj/widget.cs");
    Expect.Equal(0, obj.Length, "An obj/ segment is not owned.");

    Dictionary<string, string> roots = new()
    {
      [SourceFileOwnership.NuGetPackageRootKey] = "/home/dev/.cache/nuget-packages/",
      [SourceFileOwnership.ProjectDirKey] = "/repo/tools/dev-cli/",
      [SourceFileOwnership.RepositoryRootKey] = "/repo/"
    };
    ImmutableArray<Diagnostic> package = await AnalyzeAsync(
      comment,
      "/home/dev/.cache/nuget-packages/timewarp.nuru/1.0.0/content/widget.cs",
      roots);
    Expect.Equal(0, package.Length, "A file under NuGetPackageRoot is not owned.");

    ImmutableArray<Diagnostic> outside = await AnalyzeAsync(comment, "/opt/vendor/widget.cs", roots);
    Expect.Equal(0, outside.Length, "A file outside ProjectDir and RepositoryRoot is not owned.");

    ImmutableArray<Diagnostic> owned = await AnalyzeAsync(comment, "/repo/tools/dev-cli/widget.cs", roots);
    Expect.Equal(1, owned.Length, "An owned file still warns.");

    Dictionary<string, string> ancestorRoots = new()
    {
      [SourceFileOwnership.ProjectDirKey] = "/ci/obj/repo/tools/dev-cli/",
      [SourceFileOwnership.RepositoryRootKey] = "/ci/obj/repo/"
    };
    ImmutableArray<Diagnostic> ancestor = await AnalyzeAsync(comment, "/ci/obj/repo/tools/dev-cli/widget.cs", ancestorRoots);
    Expect.Equal(1, ancestor.Length, "An obj folder above the roots does not hide an owned file.");

    ImmutableArray<Diagnostic> below = await AnalyzeAsync(comment, "/ci/obj/repo/tools/dev-cli/obj/widget.cs", ancestorRoots);
    Expect.Equal(0, below.Length, "obj below ProjectDir is still output.");
  }

  public static async Task AllowedPrefix_Should_SkipToolingComments()
  {
    const string source =
      """
      public class Widget
      {
        public int Kept { get; set; } // <auto-generated marker
        public int Block { get; set; } /* <auto-generated */
        public int Flagged { get; set; } // explain this
      }
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(2, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "The // prefix is skipped; the block comment is not.");
  }

  public static async Task AllowedPrefixesKey_Should_ReplaceTheDefault()
  {
    const string source =
      """
      public class Widget
      {
        public int A { get; set; } // -:cnd:noEmit
        public int B { get; set; } // +:cnd:noEmit
        public int C { get; set; } // <auto-generated
        public int D { get; set; } // keep me out
      }
      """;

    Dictionary<string, string> config = new()
    {
      [CommentRegionAnalyzer.AllowedPrefixesOptionKey] = "-:cnd:noEmit;+:cnd:noEmit"
    };
    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source, config: config);
    Expect.Equal(2, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "A set list replaces <auto-generated.");
  }

  public static async Task DatingInsideRegions_Should_ReportTaskNumbersAndPhrases()
  {
    const string source =
      """
      #region Design
      // since 1024
      // until 2026-12-02
      // before 1004
      // from 1016 until 1024
      // as of 2048
      // as of 2026-12-03
      // (657)
      // (048-001)
      // Since 512
      /* before 3333 */
      /// <summary>until 4444</summary>
      #endregion
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(0, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "Region comments are placed legally.");
    ImmutableArray<Diagnostic> dated = [.. diagnostics.Where(diagnostic => diagnostic.Id == CommentRegionAnalyzer.DatedCommentDiagnosticId)];
    Expect.Equal(11, dated.Length, "Each phrase is one match, and from-until is one match.");
    string messages = string.Join("\n", dated.Select(diagnostic => diagnostic.GetMessage(CultureInfo.InvariantCulture)));
    foreach (string phrase in new[]
    {
      "since 1024",
      "until 2026-12-02",
      "before 1004",
      "from 1016 until 1024",
      "as of 2048",
      "as of 2026-12-03",
      "(657)",
      "(048-001)",
      "Since 512",
      "before 3333",
      "until 4444"
    })
    {
      Expect.Contains(phrase, messages, $"Phrase {phrase}.");
    }

    int mentionsOf1024 = dated.Count(diagnostic => diagnostic.GetMessage(CultureInfo.InvariantCulture).Contains("1024", StringComparison.Ordinal));
    Expect.Equal(2, mentionsOf1024, "from-until does not also report until 1024.");
    Expect.Require(dated, 2, 4, 14, "since 1024", "The span is the phrase, not the whole comment.");
  }

  public static async Task DatingFalsePositives_Should_BeClean()
  {
    const string source =
      """
      #region Open Questions
      // Q1 (2026-12-02, author): why is the limit 50
      // version 1.2.3 since_745 and (12) stay
      #endregion
      #region Purpose
      // A one-line purpose with no dating.
      #endregion
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(0, diagnostics.Length, "Author dates, versions, short numbers, and since_745 stay.");
  }

  public static async Task ParenthesizedSizeInsideAComment_Should_Report()
  {
    const string source =
      """
      #region Design
      // buffer is (256) bytes
      // from_frame(4096) names a size
      #endregion
      public class Widget;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(2, Count(diagnostics, CommentRegionAnalyzer.DatedCommentDiagnosticId), "(256) and (4096) match.");
    string messages = Message(diagnostics, CommentRegionAnalyzer.DatedCommentDiagnosticId);
    Expect.Contains("(256)", messages, "A parenthesized size matches.");
    Expect.Contains("(4096)", messages, "A parenthesized id matches.");
    Expect.True(!messages.Contains("from_frame", StringComparison.Ordinal), "from_frame is one word.");
  }

  public static async Task DatingOutsideARegion_Should_BeOnlyTwa0053()
  {
    const string source =
      """
      public class Widget; // since 1024
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(1, Count(diagnostics, CommentRegionAnalyzer.OutsideRegionDiagnosticId), "The comment is outside.");
    Expect.Equal(0, Count(diagnostics, CommentRegionAnalyzer.DatedCommentDiagnosticId), "Dating runs only inside the regions.");
  }

  public static async Task EditorConfigSeverity_Should_EnableOneFolder()
  {
    const string source =
      """
      public class Widget; // note
      """;

    FolderSeverityProvider treeOptions = new(
      new Dictionary<string, ReportDiagnostic>
      {
        ["/repo/src/widget.cs"] = ReportDiagnostic.Warn,
        ["/repo/tests/widget.cs"] = ReportDiagnostic.Suppress
      });

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new CommentRegionAnalyzer(),
      [("/repo/src/widget.cs", source), ("/repo/tests/widget.cs", source)],
      analyzerConfig: null,
      enabledIds: null,
      treeOptions: treeOptions);
    Expect.Equal(1, diagnostics.Length, "Only the folder whose severity is warning reports.");
    Expect.Equal("/repo/src/widget.cs", diagnostics[0].Location.GetLineSpan().Path, "The reported file is under src.");
  }

  public static async Task PragmaDisable_Should_Suppress()
  {
    string disable = "#pragma warning disable " + CommentRegionAnalyzer.OutsideRegionDiagnosticId;
    string restore = "#pragma warning restore " + CommentRegionAnalyzer.OutsideRegionDiagnosticId;
    string source = disable + "\npublic class Widget; // note\n" + restore + "\n";

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(0, diagnostics.Length, "A pragma disable suppresses TWA0053.");
  }

  private static void ExpectDescriptor(DiagnosticDescriptor descriptor, string id)
  {
    Expect.Equal(id, descriptor.Id, "Id.");
    Expect.True(descriptor.IsEnabledByDefault, $"{id} ships on.");
    Expect.Equal(DiagnosticSeverity.Warning, descriptor.DefaultSeverity, $"{id} is a warning.");
    Expect.Equal("Documentation", descriptor.Category, $"{id} is Documentation.");
  }

  private static Task<ImmutableArray<Diagnostic>> AnalyzeAsync(
    string source,
    string path = "/src/widget.cs",
    Dictionary<string, string>? config = null) =>
    AnalyzerTestDriver.AnalyzeAsync(new CommentRegionAnalyzer(), source, path, config, Enabled);

  private static int Count(ImmutableArray<Diagnostic> diagnostics, string id) =>
    diagnostics.Count(diagnostic => diagnostic.Id == id);

  private static string Message(ImmutableArray<Diagnostic> diagnostics, string id) =>
    string.Join("\n", diagnostics.Where(diagnostic => diagnostic.Id == id).Select(diagnostic => diagnostic.GetMessage(CultureInfo.InvariantCulture)));

  private sealed class FolderSeverityProvider : SyntaxTreeOptionsProvider
  {
    private readonly Dictionary<string, ReportDiagnostic> ByPath;

    public FolderSeverityProvider(Dictionary<string, ReportDiagnostic> byPath)
    {
      ByPath = byPath;
    }

    public override GeneratedKind IsGenerated(SyntaxTree tree, CancellationToken cancellationToken) =>
      GeneratedKind.Unknown;

    public override bool TryGetDiagnosticValue(
      SyntaxTree tree,
      string diagnosticId,
      CancellationToken cancellationToken,
      out ReportDiagnostic severity)
    {
      if (diagnosticId == CommentRegionAnalyzer.OutsideRegionDiagnosticId
        && ByPath.TryGetValue(tree.FilePath, out severity))
      {
        return true;
      }

      severity = ReportDiagnostic.Default;
      return false;
    }

    public override bool TryGetGlobalDiagnosticValue(
      string diagnosticId,
      CancellationToken cancellationToken,
      out ReportDiagnostic severity)
    {
      severity = ReportDiagnostic.Default;
      return false;
    }
  }
}
