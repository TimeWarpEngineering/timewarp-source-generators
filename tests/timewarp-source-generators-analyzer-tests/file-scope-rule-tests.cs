#region Purpose
// TW0001 and TW0007 scope cases: default suffixes and output folders, run on both rules.
#endregion

#region Design
// Every case runs the same file set through the TW0001 generator and the TW0007 analyzer and
// compares the exact set of reported files. All basenames are PascalCase and every source holds a
// file-level using. Only TW0001 exempts Razor code-behind.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class FileScopeRuleTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("TW0001/TW0007 default suffixes with generated_code = false", DefaultSuffixes_Should_ExemptRazorOnlyForNaming),
    ("TW0001/TW0007 ancestor bin/obj above the roots still reports", AncestorOutputFolders_Should_StillReport),
    ("TW0001/TW0007 backslash paths are cut below the roots", BackslashPaths_Should_BeCutBelowTheRoots),
    ("TW0001/TW0007 with no roots test the whole path", AbsentRoots_Should_TestWholePath)
  ];

  private const string Source =
    """
    namespace Sample;
    using System.Text;
    public partial class Widget
    {
    }
    """;

  private const string ProjectDir = "/home/u/bin/repo/src/app/";
  private const string RepositoryRoot = "/home/u/bin/repo/";

  public static Task DefaultSuffixes_Should_ExemptRazorOnlyForNaming() => ExpectBothRules(
    [
      "Widget.G.cs",
      "Widget.Generated.cs",
      "Widget.Designer.cs",
      "Widget.Razor.cs",
      "WidgetAssemblyInfo.cs",
      "Widget.AssemblyAttributes.cs",
      "Widget.g.extra.cs",
      "Widget.cs"
    ],
    roots: null,
    expected: ["Widget.g.extra.cs", "Widget.cs"],
    because: "Generated suffixes remain exempt even when Roslyn treats all files as authored.",
    expectedUsings: ["Widget.Razor.cs", "Widget.g.extra.cs", "Widget.cs"],
    treeOptions: new AuthoredSourceProvider());

  // Model the compiler's generated_code = false override so Roslyn cannot hide a missing suffix.
  private sealed class AuthoredSourceProvider : SyntaxTreeOptionsProvider
  {
    public override GeneratedKind IsGenerated(SyntaxTree tree, CancellationToken cancellationToken) =>
      GeneratedKind.NotGenerated;

    public override bool TryGetDiagnosticValue(
      SyntaxTree tree, string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
      TryGetGlobalDiagnosticValue(diagnosticId, cancellationToken, out severity);

    public override bool TryGetGlobalDiagnosticValue(
      string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity)
    {
      severity = ReportDiagnostic.Default;
      return false;
    }
  }

  public static Task AncestorOutputFolders_Should_StillReport() => ExpectBothRules(
    [
      ProjectDir + "Widget.cs",
      ProjectDir + "obj/Debug/Generated.cs",
      ProjectDir + "bin/Debug/Copied.cs",
      ProjectDir + "Bin/Release/Copied.cs",
      RepositoryRoot + "artifacts/generated/Emitted.cs",
      RepositoryRoot + "shared/Linked.cs",
      RepositoryRoot + "src/app/TemporaryGeneratedFile_123.cs"
    ],
    roots: (ProjectDir, RepositoryRoot),
    expected: [ProjectDir + "Widget.cs", RepositoryRoot + "shared/Linked.cs"],
    because: "The ancestor bin is above the roots; real output below them is skipped; the linked file reports.");

  public static Task BackslashPaths_Should_BeCutBelowTheRoots() => ExpectBothRules(
    ["C:\\work\\obj\\repo\\src\\app\\Widget.cs", "C:\\work\\obj\\repo\\src\\app\\obj\\Generated.cs"],
    roots: ("C:\\work\\obj\\repo\\src\\app\\", "C:\\work\\obj\\repo\\"),
    expected: ["C:\\work\\obj\\repo\\src\\app\\Widget.cs"],
    because: "Backslash paths and roots normalize alike; only obj below ProjectDir is output.");

  public static Task AbsentRoots_Should_TestWholePath() => ExpectBothRules(
    ["/home/u/bin/repo/Widget.cs", "obj/Relative.cs", "src/Relative.cs", "/repo/src/Plain.cs"],
    roots: null,
    expected: ["src/Relative.cs", "/repo/src/Plain.cs"],
    because: "With no root known the whole path is tested, and a relative obj/ path is output.");

  private static async Task ExpectBothRules(
    string[] paths,
    (string ProjectDir, string RepositoryRoot)? roots,
    string[] expected,
    string because,
    string[]? expectedUsings = null,
    SyntaxTreeOptionsProvider? treeOptions = null)
  {
    (string Path, string Source)[] sources = [.. paths.Select(path => (path, Source))];

    TestAnalyzerConfig config = Config(roots);
    string[] fileName = RunFileNameRule(sources, config);
    ExpectSet(expected, fileName, "TW0001: " + because);

    ImmutableArray<Diagnostic> usings = await AnalyzerTestDriver.AnalyzeScopedAsync(
      new GlobalUsingsRuleAnalyzer(),
      sources,
      config,
      treeOptions: treeOptions);
    foreach (Diagnostic diagnostic in usings)
    {
      Expect.Equal(GlobalUsingsRuleAnalyzer.DiagnosticId, diagnostic.Id, "Only TW0007 reports.");
    }

    ExpectSet(expectedUsings ?? expected, Files(usings), "TW0007: " + because);
  }

  private static string[] RunFileNameRule((string Path, string Source)[] sources, TestAnalyzerConfig config)
  {
    GeneratorRunResult run = AnalyzerTestDriver.RunGenerators(new FileNameRuleAnalyzer(), sources, config).Results.Single();
    Expect.Equal(0, run.GeneratedSources.Length, "TW0001 emits diagnostics only.");
    foreach (Diagnostic diagnostic in run.Diagnostics)
    {
      Expect.Equal(FileNameRuleAnalyzer.DiagnosticId, diagnostic.Id, "Only TW0001 reports.");
    }

    return Files(run.Diagnostics);
  }

  private static TestAnalyzerConfig Config(
    (string ProjectDir, string RepositoryRoot)? roots)
  {
    Dictionary<string, string> options = [];
    if (roots is { } known)
    {
      options[SourcePathMatching.ProjectDirKey] = known.ProjectDir;
      options[SourcePathMatching.RepositoryRootKey] = known.RepositoryRoot;
    }

    return TestAnalyzerConfig.Shared(options);
  }

  private static string[] Files(ImmutableArray<Diagnostic> diagnostics) =>
    [.. diagnostics.Select(diagnostic => diagnostic.Location.SourceTree?.FilePath ?? "(no tree)")];

  private static void ExpectSet(string[] expected, string[] actual, string because) =>
    Expect.Equal(
      string.Join(", ", expected.Order(StringComparer.Ordinal)),
      string.Join(", ", actual.Order(StringComparer.Ordinal)),
      because);
}
