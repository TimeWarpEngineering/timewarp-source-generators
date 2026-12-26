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

/// <summary>Default suffix and root-bounded output-segment checks shared by the file rules.</summary>
internal static class SourcePathMatching
{
  /// <summary>Output folders TW0001 and TW0007 skip, matched case-insensitively below the root.</summary>
  public static readonly string[] NamingRuleOutputSegments = ["/obj/", "/bin/", "/artifacts/generated/"];

  private const string TemporaryGeneratedFilePrefix = "TemporaryGeneratedFile_";

  /// <summary>
  /// The TW0001 and TW0007 skip: an output segment below the owning root, or a toolchain temp file.
  /// </summary>
  public static bool IsNamingRuleOutput(string? path, Roots roots)
  {
    if (string.IsNullOrEmpty(path)) return false;

    string normalized = Normalize(path!);
    if (HasOutputSegment(normalized, roots, NamingRuleOutputSegments, StringComparison.OrdinalIgnoreCase))
      return true;

    return Path.GetFileName(normalized).StartsWith(TemporaryGeneratedFilePrefix, StringComparison.OrdinalIgnoreCase);
  }

  /// <summary>True when one of <paramref name="segments"/> occurs below the path's owning root.</summary>
  /// <param name="normalized">A path already passed through <see cref="Normalize"/>.</param>
  /// <param name="roots">Known roots; a null root is not consulted.</param>
  /// <param name="segments">Segments written as "/name/" (a multi-level segment is "/a/b/").</param>
  /// <param name="comparison">The caller's case rule.</param>
  public static bool HasOutputSegment(
    string normalized,
    Roots roots,
    IReadOnlyList<string> segments,
    StringComparison comparison)
  {
    string segmented = "/" + BelowOwningRoot(normalized, roots);
    foreach (string segment in segments)
    {
      if (segmented.IndexOf(segment, comparison) >= 0) return true;
    }

    return false;
  }

  /// <summary>
  /// The part of the path below the deepest known root that contains it, or the whole path when
  /// no known root contains it.
  /// </summary>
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

  /// <summary>True when the normalized path starts with the directory (which ends in "/").</summary>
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

  /// <summary>Global option holding the NuGet global packages folder.</summary>
  public const string NuGetPackageRootKey = "build_property.NuGetPackageRoot";

  /// <summary>Global option holding the consuming project's directory.</summary>
  public const string ProjectDirKey = "build_property.ProjectDir";

  /// <summary>Global option holding the consuming repository root (TimeWarp convention).</summary>
  public const string RepositoryRootKey = "build_property.RepositoryRoot";

  /// <summary>Roots read from the options; each is null when its key is absent or empty.</summary>
  internal sealed record Roots(string? NuGetPackageRoot, string? ProjectDir, string? RepositoryRoot);

  /// <summary>Reads the roots from the tree options, then the global options.</summary>
  public static Roots ReadRoots(AnalyzerConfigOptions treeOptions, AnalyzerConfigOptions globalOptions) =>
    new
    (
      ReadDirectory(treeOptions, globalOptions, NuGetPackageRootKey),
      ReadDirectory(treeOptions, globalOptions, ProjectDirKey),
      ReadDirectory(treeOptions, globalOptions, RepositoryRootKey)
    );

  /// <summary>Forward slashes, with "." and ".." segments collapsed lexically.</summary>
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

  private static string? ReadDirectory(AnalyzerConfigOptions treeOptions, AnalyzerConfigOptions globalOptions, string key)
  {
    if (!treeOptions.TryGetValue(key, out string? value) || string.IsNullOrWhiteSpace(value))
      globalOptions.TryGetValue(key, out value);

    if (string.IsNullOrWhiteSpace(value)) return null;

    string normalized = Normalize(value!.Trim());
    if (normalized.Length == 0) return null;
    return normalized.EndsWith("/", StringComparison.Ordinal) ? normalized : normalized + "/";
  }
}
