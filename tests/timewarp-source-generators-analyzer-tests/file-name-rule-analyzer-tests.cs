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
    ("TW0001 reports a PascalCase basename", PascalCaseBasename_Should_ReportTw0001),
    ("TW0001 skips kebab and multi-dot kebab names", KebabNames_Should_NotReport)
  ];

  private const string Source =
    """
    namespace Sample;
    public partial class Widget
    {
    }
    """;

  public static Task PascalCaseBasename_Should_ReportTw0001()
  {
    ImmutableArray<Diagnostic> diagnostics = Run(["/repo/src/PascalCase.cs", "/repo/src/my_file.cs"]);

    ExpectFiles(diagnostics, ["/repo/src/PascalCase.cs", "/repo/src/my_file.cs"], "Both non-kebab names report.");
    Diagnostic pascal = diagnostics.Single(diagnostic => diagnostic.Location.SourceTree!.FilePath == "/repo/src/PascalCase.cs");
    Expect.Equal(DiagnosticSeverity.Info, pascal.Severity, "TW0001 defaults to Info.");
    Expect.Contains("'PascalCase.cs'", pascal.GetMessage(CultureInfo.InvariantCulture), "Message names the basename.");
    Expect.Equal(new TextSpan(0, 0), pascal.Location.SourceSpan, "Span is zero-width at the file start.");
    Expect.Span(pascal, 1, 1, 1, "Diagnostic anchors at line 1, column 1.");
    return Task.CompletedTask;
  }

  public static Task KebabNames_Should_NotReport()
  {
    ImmutableArray<Diagnostic> diagnostics = Run(
    [
      "/repo/src/widget-store.cs",
      "/repo/src/application-state.close-modal.cs",
      "/repo/src/widget.cs",
      "/repo/src/WidgetStore.cs"
    ]);

    ExpectFiles(diagnostics, ["/repo/src/WidgetStore.cs"], "Only the PascalCase file reports.");
    return Task.CompletedTask;
  }

  private static ImmutableArray<Diagnostic> Run(string[] paths)
  {
    GeneratorDriverRunResult result = AnalyzerTestDriver.RunGenerators(
      new FileNameRuleAnalyzer(),
      [.. paths.Select(path => (path, Source))]);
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
}
