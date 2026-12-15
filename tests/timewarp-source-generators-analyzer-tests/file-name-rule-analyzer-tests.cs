#region Purpose
// TW0001 assertions through the generator driver with real file paths (task 055-001).
#endregion

#region Design
// The smoke console only proves its build has no false positives and excludes its one PascalCase
// fixture, so these cases hold the true positives. TW0001 is reported by an incremental generator,
// so RunGenerators supplies explicit paths and options. Each case runs several trees in one run and
// checks the id, the file, the message and the zero-width span at the file start.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class FileNameRuleAnalyzerTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("TW0001 reports a PascalCase basename", Wrap(PascalCaseBasename_Should_ReportTw0001)),
    ("TW0001 skips kebab and multi-dot kebab names", Wrap(KebabNames_Should_NotReport)),
    ("TW0001 excluded_files skips only the listed file", Wrap(ExcludedFile_Should_NotReport)),
    ("TW0001 excluded_files reads the tree options", Wrap(TreeScopedExclusion_Should_ApplyToItsPathOnly))
  ];

  private const string Source =
    """
    namespace Sample;
    public class Widget
    {
    }
    """;

  public static void PascalCaseBasename_Should_ReportTw0001()
  {
    ImmutableArray<Diagnostic> diagnostics = Run(["/repo/src/PascalCase.cs", "/repo/src/my_file.cs"]);

    ExpectFiles(diagnostics, ["/repo/src/PascalCase.cs", "/repo/src/my_file.cs"], "Both non-kebab names report.");
    Diagnostic pascal = diagnostics.Single(diagnostic => diagnostic.Location.SourceTree!.FilePath == "/repo/src/PascalCase.cs");
    Expect.Equal(DiagnosticSeverity.Info, pascal.Severity, "TW0001 defaults to Info.");
    Expect.Contains("'PascalCase.cs'", pascal.GetMessage(CultureInfo.InvariantCulture), "Message names the basename.");
    Expect.Equal(new TextSpan(0, 0), pascal.Location.SourceSpan, "Span is zero-width at the file start.");
    Expect.Span(pascal, 1, 1, 1, "Diagnostic anchors at line 1, column 1.");
  }

  public static void KebabNames_Should_NotReport()
  {
    ImmutableArray<Diagnostic> diagnostics = Run(
    [
      "/repo/src/widget-store.cs",
      "/repo/src/application-state.close-modal.cs",
      "/repo/src/widget.cs",
      "/repo/src/WidgetStore.cs"
    ]);

    ExpectFiles(diagnostics, ["/repo/src/WidgetStore.cs"], "Only the PascalCase file reports.");
  }

  public static void ExcludedFile_Should_NotReport()
  {
    Dictionary<string, string> options = new()
    {
      ["dotnet_diagnostic.TW0001.excluded_files"] = "PascalCase.cs; Legacy*.cs"
    };

    ImmutableArray<Diagnostic> diagnostics = Run(
      ["/repo/src/PascalCase.cs", "/repo/src/LegacyWidget.cs", "/repo/src/OtherWidget.cs"],
      TestAnalyzerConfig.Shared(options));

    ExpectFiles(diagnostics, ["/repo/src/OtherWidget.cs"], "Listed names are skipped; an unlisted PascalCase file still reports.");
  }

  public static void TreeScopedExclusion_Should_ApplyToItsPathOnly()
  {
    TestAnalyzerConfig config = TestAnalyzerConfig.Scoped(
      global: null,
      trees: new(StringComparer.Ordinal)
      {
        ["/repo/legacy/PascalCase.cs"] = new() { ["DOTNET_DIAGNOSTIC.tw0001.EXCLUDED_FILES"] = "PascalCase.cs" }
      });

    ImmutableArray<Diagnostic> diagnostics = Run(["/repo/legacy/PascalCase.cs", "/repo/src/PascalCase.cs"], config);

    ExpectFiles(diagnostics, ["/repo/src/PascalCase.cs"], "The exclusion on one tree does not reach another tree.");
  }

  private static ImmutableArray<Diagnostic> Run(string[] paths, TestAnalyzerConfig? config = null)
  {
    GeneratorDriverRunResult result = AnalyzerTestDriver.RunGenerators(
      new FileNameRuleAnalyzer(),
      [.. paths.Select(path => (path, Source))],
      config);
    GeneratorRunResult run = result.Results.Single();
    Expect.Equal(0, run.GeneratedSources.Length, "TW0001 emits diagnostics only.");
    return run.Diagnostics;
  }

  private static void ExpectFiles(ImmutableArray<Diagnostic> diagnostics, string[] expected, string because)
  {
    string[] actual =
    [
      .. diagnostics
        .Select(diagnostic => diagnostic.Location.SourceTree?.FilePath ?? "(no tree)")
        .Order(StringComparer.Ordinal)
    ];
    string[] sorted = [.. expected.Order(StringComparer.Ordinal)];
    Expect.Equal(string.Join(", ", sorted), string.Join(", ", actual), because);
    foreach (Diagnostic diagnostic in diagnostics)
    {
      Expect.Equal(FileNameRuleAnalyzer.DiagnosticId, diagnostic.Id, "Only TW0001 reports.");
    }
  }

  private static Func<Task> Wrap(Action action) => () =>
  {
    action();
    return Task.CompletedTask;
  };
}
