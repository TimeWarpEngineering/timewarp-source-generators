#region Purpose
// Exercises distinct global and per-tree analyzer options in the test driver (task 055-001).
#endregion

#region Design
// TWA0038 reads max_lines from the tree options only, and its ownership roots tree-first with a
// global fallback (SourceFileOwnership.ReadRoots), so it shows both scopes. Each case runs two or
// more trees in one compilation and checks which file reports, not only how many.
// Files are 600 lines against the default 500-line limit.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class AnalyzerConfigScopeTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("per-tree max_lines applies to its path only", PerTreeMaxLines_Should_ScopeToOnePath),
    ("tree root wins over global root, global fills the rest", TreeRoot_Should_WinOverGlobalRoot),
    ("missing options leave the outside-roots rule off", MissingOptions_Should_LeaveOwnershipOn),
    ("option keys are case-insensitive in both scopes", OptionKeys_Should_BeCaseInsensitive)
  ];

  private static readonly string LongSource = SourceOfLines(600);

  public static async Task PerTreeMaxLines_Should_ScopeToOnePath()
  {
    TestAnalyzerConfig config = TestAnalyzerConfig.Scoped(
      global: null,
      trees: new(StringComparer.Ordinal)
      {
        ["/repo/legacy/big.cs"] = new() { [FileLengthAnalyzer.MaximumLinesOptionKey] = "1000" }
      });

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(config, "/repo/legacy/big.cs", "/repo/src/big.cs");
    ExpectPaths(diagnostics, ["/repo/src/big.cs"], "Only the tree without its own max_lines reports.");
  }

  public static async Task TreeRoot_Should_WinOverGlobalRoot()
  {
    TestAnalyzerConfig config = TestAnalyzerConfig.Scoped(
      global: new()
      {
        [SourceFileOwnership.ProjectDirKey] = "/repo/app/",
        [SourceFileOwnership.RepositoryRootKey] = "/repo/"
      },
      trees: new(StringComparer.Ordinal)
      {
        // Tree value wins for RepositoryRoot; ProjectDir still falls back to the global value.
        ["/vendor/owned/big.cs"] = new() { [SourceFileOwnership.RepositoryRootKey] = "/vendor/" }
      });

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(config, "/vendor/owned/big.cs", "/vendor/other/big.cs", "/repo/app/big.cs");
    ExpectPaths(
      diagnostics,
      ["/repo/app/big.cs", "/vendor/owned/big.cs"],
      "The tree root owns its file; the other vendor file uses the global roots and is skipped.");
  }

  public static async Task MissingOptions_Should_LeaveOwnershipOn()
  {
    TestAnalyzerConfig none = TestAnalyzerConfig.Scoped(global: null, trees: null);
    ImmutableArray<Diagnostic> bare = await AnalyzeAsync(none, "/vendor/other/big.cs");
    ExpectPaths(bare, ["/vendor/other/big.cs"], "With no options anywhere the outside-roots rule is off.");

    TestAnalyzerConfig treeWithoutRoots = TestAnalyzerConfig.Scoped(
      global: null,
      trees: new(StringComparer.Ordinal)
      {
        ["/vendor/other/big.cs"] = new() { [FileLengthAnalyzer.ExcludePathsOptionKey] = "nothing/**" }
      });
    ImmutableArray<Diagnostic> unrelated = await AnalyzeAsync(treeWithoutRoots, "/vendor/other/big.cs");
    ExpectPaths(unrelated, ["/vendor/other/big.cs"], "Tree options without root keys fall back to an empty global map.");
  }

  public static async Task OptionKeys_Should_BeCaseInsensitive()
  {
    TestAnalyzerConfig config = TestAnalyzerConfig.Scoped(
      global: new(StringComparer.Ordinal)
      {
        ["BUILD_PROPERTY.projectdir"] = "/repo/app/",
        ["Build_Property.RepositoryRoot"] = "/repo/"
      },
      trees: new(StringComparer.Ordinal)
      {
        ["/repo/src/big.cs"] = new(StringComparer.Ordinal) { ["DOTNET_DIAGNOSTIC.twa0038.MAX_LINES"] = "1000" }
      });

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(config, "/repo/src/big.cs", "/opt/vendor/big.cs", "/repo/app/big.cs");
    ExpectPaths(
      diagnostics,
      ["/repo/app/big.cs"],
      "Mixed-case tree max_lines and global roots are read even from an ordinal caller map.");
  }

  private static Task<ImmutableArray<Diagnostic>> AnalyzeAsync(TestAnalyzerConfig config, params string[] paths) =>
    AnalyzerTestDriver.AnalyzeScopedAsync(
      new FileLengthAnalyzer(),
      [.. paths.Select(path => (path, LongSource))],
      config);

  private static void ExpectPaths(ImmutableArray<Diagnostic> diagnostics, string[] expected, string because)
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
      Expect.Equal(FileLengthAnalyzer.DiagnosticId, diagnostic.Id, "Only TWA0038 reports.");
    }
  }

  private static string SourceOfLines(int lineCount)
  {
    StringBuilder builder = new("namespace Contracts;\n");
    for (int line = 1; line < lineCount; line++)
    {
      builder.Append("// filler\n");
    }

    return builder.ToString();
  }
}
