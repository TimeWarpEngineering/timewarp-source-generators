#region Purpose
// A build input merged without a master CI run blocks the next release.
#endregion

namespace TimeWarp.SourceGenerators.DevCliTests;

internal static class PushFilterTests
{
  public static IEnumerable<(string Name, Func<Task> Body)> Cases =>
  [
    ("master push filter includes build inputs", PushFilter_Should_IncludeBuildInputs)
  ];

  private static Task PushFilter_Should_IncludeBuildInputs()
  {
    string[] required =
    [
      "source/**", "tests/**", "tools/**", "msbuild/**",
      ".github/workflows/**", ".github/scripts/**", ".config/dotnet-tools.json",
      ".editorconfig", "BannedSymbols.txt", "timewarp-source-generators.slnx",
      "readme.md", "assets/logo.png", "Directory.Build.props", "Directory.Packages.props", "nuget.config"
    ];

    string[] paths = File.ReadLines(RepoPaths.Combine(".github", "workflows", "workflow.yml"))
      .SkipWhile(line => line != "  push:")
      .Skip(1)
      .TakeWhile(line => line.StartsWith("    ", StringComparison.Ordinal))
      .SkipWhile(line => line != "    paths:")
      .Skip(1)
      .TakeWhile(line => line.StartsWith("      - ", StringComparison.Ordinal))
      .Select(line => line.Trim()[2..].Trim('\'', '"'))
      .ToArray();

    foreach (string path in required)
      Check.True(paths.Contains(path, StringComparer.Ordinal), $"Missing on.push.paths entry for {path}");

    return Task.CompletedTask;
  }
}
