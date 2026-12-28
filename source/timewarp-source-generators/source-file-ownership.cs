#region Purpose
// Decides whether the consuming repository owns a syntax tree, so analyzers skip files
// a NuGet package compiles in (contentFiles, or a Compile item from the package's build props).
#endregion

#region Design
// All eight rules skip package content and rooted files outside both known roots. Each rule
// keeps its own output folder exclusions. Check external paths only when a report is pending.
// Inputs are build_property keys made visible by build/TimeWarp.SourceGenerators.props:
// NuGetPackageRoot, ProjectDir, RepositoryRoot (a TimeWarp Directory.Build.props convention).
// Each key may be absent (a consumer that excludes build assets, or a test), so every rule degrades:
// - Package root: under NuGetPackageRoot, or a "/.nuget/packages/" segment when the key is absent.
// - Build output: an obj/ or goldens/ segment below the deepest known root (ProjectDir, else
//   RepositoryRoot) that contains the file, so an ancestor such as /ci/obj/repo/ does not count.
//   A path under no known root is tested whole (SourcePathMatching).
// - Outside roots: only with both ProjectDir and RepositoryRoot known, a rooted tree under neither is
//   not owned. With either key absent the rule is off, so a linked file elsewhere in the repo still
//   warns; package content then relies on the package-root rule alone.
#endregion

namespace TimeWarp.SourceGenerators;

internal static class SourceFileOwnership
{
  private static readonly string[] OutputSegments = ["/obj/", "/goldens/"];

  public static bool IsOwned(string? path, SourcePathMatching.Roots roots)
  {
    if (string.IsNullOrEmpty(path)) return true;

    string normalized = SourcePathMatching.Normalize(path!);
    if (IsBuildOutput(normalized, roots)) return false;
    return !IsExternal(normalized, roots);
  }

  public static bool IsExternal(SyntaxTree? syntaxTree, AnalyzerOptions analyzerOptions)
  {
    if (syntaxTree is null || string.IsNullOrEmpty(syntaxTree.FilePath)) return false;

    AnalyzerConfigOptionsProvider analyzerConfigOptionsProvider = analyzerOptions.AnalyzerConfigOptionsProvider;
    SourcePathMatching.Roots roots = SourcePathMatching.ReadRoots(analyzerConfigOptionsProvider.GetOptions(syntaxTree), analyzerConfigOptionsProvider.GlobalOptions);
    return IsExternal(SourcePathMatching.Normalize(syntaxTree.FilePath), roots);
  }

  public static bool IsExternal(string normalized, SourcePathMatching.Roots roots) =>
    IsPackageContent(normalized, roots.NuGetPackageRoot) || IsOutsideRoots(normalized, roots);

  public static bool IsBuildOutput(string normalized, SourcePathMatching.Roots roots) =>
    SourcePathMatching.HasOutputSegment(normalized, roots, OutputSegments, StringComparison.Ordinal);

  private static bool IsPackageContent(string normalized, string? nuGetPackageRoot)
  {
    if (nuGetPackageRoot is not null) return SourcePathMatching.IsUnder(normalized, nuGetPackageRoot);

    return ("/" + normalized).Contains("/.nuget/packages/", StringComparison.OrdinalIgnoreCase);
  }

  private static bool IsOutsideRoots(string normalized, SourcePathMatching.Roots roots)
  {
    if (roots.ProjectDir is null || roots.RepositoryRoot is null) return false;
    if (!IsRooted(normalized)) return false;

    return !SourcePathMatching.IsUnder(normalized, roots.ProjectDir)
      && !SourcePathMatching.IsUnder(normalized, roots.RepositoryRoot);
  }

  private static bool IsRooted(string normalized) =>
    normalized.StartsWith("/", StringComparison.Ordinal)
    || (normalized.Length >= 2 && normalized[1] == ':');
}
