#region Purpose
// Reads and normalizes source roots and matches output paths and default file suffixes.
#endregion

#region Design
// Mechanics, not ownership policy. Each caller keeps its own segment list, case rule and roots use:
// TW0001 and TW0007 skip obj, bin and artifacts/generated (case-insensitive, NamingRuleOutputSegments);
// SourceFileOwnership skips obj and goldens (ordinal). Neither list is widened to the other.
// TW0001 exempts Razor code-behind because its name follows the component. TW0007 checks its usings.
// Normalize collapses "." and ".." lexically without file IO.
// Output segments: the path is cut below the deepest known root (ProjectDir or RepositoryRoot)
// that contains it, so a folder named bin, obj or goldens above the checkout does not count.
// A path under no known root (absent keys, a file outside both roots, a relative path) is tested
// whole, as before roots were consulted. A leading "/" lets a relative "obj/x.cs" match "/obj/".
#endregion

namespace TimeWarp.SourceGenerators;

internal static class SourcePathMatching
{
  public static readonly string[] NamingRuleOutputSegments = ["/obj/", "/bin/", "/artifacts/generated/"];

  private const string TemporaryGeneratedFilePrefix = "TemporaryGeneratedFile_";

  public static bool IsNamingRuleOutput(string? path, Roots roots)
  {
    if (string.IsNullOrEmpty(path)) return false;

    string normalized = Normalize(path!);
    if (HasOutputSegment(normalized, roots, NamingRuleOutputSegments, StringComparison.OrdinalIgnoreCase))
      return true;

    return Path.GetFileName(normalized).StartsWith(TemporaryGeneratedFilePrefix, StringComparison.OrdinalIgnoreCase);
  }

  public static bool HasOutputSegment(
    string normalized,
    Roots roots,
    IReadOnlyList<string> segments,
    StringComparison stringComparison)
  {
    string segmented = "/" + BelowOwningRoot(normalized, roots);
    foreach (string segment in segments)
    {
      if (segmented.IndexOf(segment, stringComparison) >= 0) return true;
    }

    return false;
  }

  public static string BelowOwningRoot(string normalized, Roots roots)
  {
    string? owning = null;
    foreach (string? root in new[] { roots.ProjectDir, roots.RepositoryRoot })
    {
      if (root is null || !IsUnder(normalized, root)) continue;
      if (owning is null || root.Length > owning.Length) owning = root;
    }

    return owning is null ? normalized : normalized.Substring(owning.Length);
  }

  public static bool IsUnder(string normalized, string directory) =>
    normalized.StartsWith(directory, StringComparison.OrdinalIgnoreCase);

  private const string RazorSuffix = ".razor.cs";
  private static readonly string[] DefaultSuffixes =
  [
    ".g.cs", ".generated.cs", ".designer.cs", RazorSuffix, "AssemblyInfo.cs", ".AssemblyAttributes.cs"
  ];

  public static bool IsDefaultException(string fileName, bool skipRazor)
  {
    foreach (string suffix in DefaultSuffixes)
    {
      if (!skipRazor && suffix == RazorSuffix) continue;
      if (fileName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) return true;
    }

    return false;
  }

  public const string NuGetPackageRootKey = "build_property.NuGetPackageRoot";

  public const string ProjectDirKey = "build_property.ProjectDir";

  public const string RepositoryRootKey = "build_property.RepositoryRoot";

  internal sealed record Roots(string? NuGetPackageRoot, string? ProjectDir, string? RepositoryRoot);

  public static Roots ReadRoots(AnalyzerConfigOptions treeAnalyzerConfigOptions, AnalyzerConfigOptions globalAnalyzerConfigOptions) =>
    new
    (
      ReadDirectory(treeAnalyzerConfigOptions, globalAnalyzerConfigOptions, NuGetPackageRootKey),
      ReadDirectory(treeAnalyzerConfigOptions, globalAnalyzerConfigOptions, ProjectDirKey),
      ReadDirectory(treeAnalyzerConfigOptions, globalAnalyzerConfigOptions, RepositoryRootKey)
    );

  internal static string Normalize(string path)
  {
    string slashed = path.Replace('\\', '/');
    bool rooted = slashed.StartsWith("/", StringComparison.Ordinal);
    List<string> segments = [];
    foreach (string segment in slashed.Split('/'))
    {
      if (segment.Length == 0 || segment == ".") continue;
      if (segment == ".." && segments.Count > 0 && segments[segments.Count - 1] != "..")
      {
        segments.RemoveAt(segments.Count - 1);
        continue;
      }

      segments.Add(segment);
    }

    string joined = string.Join("/", segments);
    return rooted ? "/" + joined : joined;
  }

  private static string? ReadDirectory(AnalyzerConfigOptions treeAnalyzerConfigOptions, AnalyzerConfigOptions globalAnalyzerConfigOptions, string key)
  {
    if (!treeAnalyzerConfigOptions.TryGetValue(key, out string? value) || string.IsNullOrWhiteSpace(value))
      globalAnalyzerConfigOptions.TryGetValue(key, out value);

    if (string.IsNullOrWhiteSpace(value)) return null;

    string normalized = Normalize(value!.Trim());
    if (normalized.Length == 0) return null;
    return normalized.EndsWith("/", StringComparison.Ordinal) ? normalized : normalized + "/";
  }
}
