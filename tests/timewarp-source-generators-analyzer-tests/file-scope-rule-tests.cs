#region Purpose
// TW0001 and TW0007 scope cases: excluded_files wildcards and output folders, run on both rules.
#endregion

#region Design
// Every case runs the same file set through the TW0001 generator and the TW0007 analyzer and
// compares the exact set of reported files. All basenames are PascalCase and every source holds a
// file-level using, so an unskipped file reports on both rules and the expected sets are equal.
// The driver throws on a generator exception or AD0001 before any filter, so a pattern that used
// to throw (legacy(*.cs) fails the case instead of reading as "no findings".
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class FileScopeRuleTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("TW0001/TW0007 excluded_files treats regex characters literally", LegacyWildcards_Should_MatchLiterally),
    ("TW0001/TW0007 excluded_files splits on ; and keeps commas literal", Separators_Should_KeepCommaLiteral),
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

  public static Task LegacyWildcards_Should_MatchLiterally() => ExpectBothRules(
    [
      "/repo/src/legacy(old).cs",
      "/repo/src/Widget[1]Store.cs",
      "/repo/src/Widget1Store.cs",
      "/repo/src/OddName.cs",
      "/repo/src/Odd+NameX.cs",
      "/repo/src/Report(2024).cs",
      "/repo/src/OtherWidget.cs"
    ],
    excludedFiles: "legacy(*.cs;Widget[1]*.cs;Odd+Name*.cs;Report(*).cs",
    roots: null,
    expected: ["/repo/src/Widget1Store.cs", "/repo/src/OddName.cs", "/repo/src/OtherWidget.cs"],
    because: "Only the literal names are excluded; brackets, + and ( are not regex.");

  public static Task Separators_Should_KeepCommaLiteral() => ExpectBothRules(
    ["/repo/src/AlphaOne.cs", "/repo/src/Beta.cs", "/repo/src/PascalCase.cs", "/repo/src/Other.cs", "/repo/src/Gamma.cs"],
    excludedFiles: " Alpha*.cs ; Beta.cs;PascalCase.cs,Other.cs",
    roots: null,
    expected: ["/repo/src/PascalCase.cs", "/repo/src/Other.cs", "/repo/src/Gamma.cs"],
    because: "; separates entries; a comma stays inside one literal entry (B6), so neither name is excluded.");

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
    excludedFiles: null,
    roots: (ProjectDir, RepositoryRoot),
    expected: [ProjectDir + "Widget.cs", RepositoryRoot + "shared/Linked.cs"],
    because: "The ancestor bin is above the roots; real output below them is skipped; the linked file reports.");

  public static Task BackslashPaths_Should_BeCutBelowTheRoots() => ExpectBothRules(
    ["C:\\work\\obj\\repo\\src\\app\\Widget.cs", "C:\\work\\obj\\repo\\src\\app\\obj\\Generated.cs"],
    excludedFiles: null,
    roots: ("C:\\work\\obj\\repo\\src\\app\\", "C:\\work\\obj\\repo\\"),
    expected: ["C:\\work\\obj\\repo\\src\\app\\Widget.cs"],
    because: "Backslash paths and roots normalize alike; only obj below ProjectDir is output.");

  public static Task AbsentRoots_Should_TestWholePath() => ExpectBothRules(
    ["/home/u/bin/repo/Widget.cs", "obj/Relative.cs", "src/Relative.cs", "/repo/src/Plain.cs"],
    excludedFiles: null,
    roots: null,
    expected: ["src/Relative.cs", "/repo/src/Plain.cs"],
    because: "With no root known the whole path is tested, and a relative obj/ path is output.");

  private static async Task ExpectBothRules(
    string[] paths,
    string? excludedFiles,
    (string ProjectDir, string RepositoryRoot)? roots,
    string[] expected,
    string because)
  {
    (string Path, string Source)[] sources = [.. paths.Select(path => (path, Source))];

    string[] fileName = RunFileNameRule(sources, Config("dotnet_diagnostic.TW0001.excluded_files", excludedFiles, roots));
    ExpectSet(expected, fileName, "TW0001: " + because);

    ImmutableArray<Diagnostic> usings = await AnalyzerTestDriver.AnalyzeScopedAsync(
      new GlobalUsingsRuleAnalyzer(),
      sources,
      Config(GlobalUsingsRuleAnalyzer.ExcludedFilesOption, excludedFiles, roots));
    foreach (Diagnostic diagnostic in usings)
    {
      Expect.Equal(GlobalUsingsRuleAnalyzer.DiagnosticId, diagnostic.Id, "Only TW0007 reports.");
    }

    ExpectSet(expected, Files(usings), "TW0007: " + because);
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
    string excludedFilesKey,
    string? excludedFiles,
    (string ProjectDir, string RepositoryRoot)? roots)
  {
    Dictionary<string, string> options = [];
    if (excludedFiles is not null) options[excludedFilesKey] = excludedFiles;
    if (roots is { } known)
    {
      options[SourceFileOwnership.ProjectDirKey] = known.ProjectDir;
      options[SourceFileOwnership.RepositoryRootKey] = known.RepositoryRoot;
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
