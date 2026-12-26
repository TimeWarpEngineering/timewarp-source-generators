#region Purpose
// Path mechanics shared by TW0001, TW0007 and SourceFileOwnership: a literal-safe basename
// wildcard for excluded_files, and an output-segment test bounded below a known source root.
#endregion

#region Design
// Mechanics, not ownership policy. Each caller keeps its own segment list, case rule and roots use:
// TW0001 and TW0007 skip obj, bin and artifacts/generated (case-insensitive, NamingRuleOutputSegments);
// SourceFileOwnership skips obj and goldens (ordinal). Neither list is widened to the other.
// Basename patterns (excluded_files): "*" matches any run of characters and is the only wildcard.
// Every other character is literal, so "legacy(*.cs" and "Widget[1]*.cs" mean what they say.
// Comparison is case-insensitive, and a pattern without "*" is an exact basename. No regex: the
// two-pointer match keeps one backtrack point, so it is bounded by name length times pattern
// length and cannot throw on a pattern.
// The excluded_files list separator is ";" only. TWA0038 exclude_paths splits on both ";"
// and ",". TWA0053 allowed_prefixes splits only on ",". The excluded_files option has never
// split on commas, so a comma stays a literal character in a basename (policy B6 from the
// 055 review, not an oversight).
// Output segments: the path is cut below the deepest known root (ProjectDir or RepositoryRoot)
// that contains it, so a folder named bin, obj or goldens above the checkout does not count.
// A path under no known root (absent keys, a file outside both roots, a relative path) is tested
// whole, as before roots were consulted. A leading "/" lets a relative "obj/x.cs" match "/obj/".
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Basename wildcard and root-bounded output-segment checks shared by the file rules.</summary>
internal static class SourcePathMatching
{
  /// <summary>Output folders TW0001 and TW0007 skip, matched case-insensitively below the root.</summary>
  public static readonly string[] NamingRuleOutputSegments = ["/obj/", "/bin/", "/artifacts/generated/"];

  private const string TemporaryGeneratedFilePrefix = "TemporaryGeneratedFile_";

  /// <summary>
  /// The TW0001 and TW0007 skip: an output segment below the owning root, or a toolchain temp file.
  /// </summary>
  public static bool IsNamingRuleOutput(string? path, SourceFileOwnership.Roots roots)
  {
    if (string.IsNullOrEmpty(path)) return false;

    string normalized = SourceFileOwnership.Normalize(path!);
    if (HasOutputSegment(normalized, roots, NamingRuleOutputSegments, StringComparison.OrdinalIgnoreCase))
      return true;

    return Path.GetFileName(normalized).StartsWith(TemporaryGeneratedFilePrefix, StringComparison.OrdinalIgnoreCase);
  }

  /// <summary>True when one of <paramref name="segments"/> occurs below the path's owning root.</summary>
  /// <param name="normalized">A path already passed through <see cref="SourceFileOwnership.Normalize"/>.</param>
  /// <param name="roots">Known roots; a null root is not consulted.</param>
  /// <param name="segments">Segments written as "/name/" (a multi-level segment is "/a/b/").</param>
  /// <param name="comparison">The caller's case rule.</param>
  public static bool HasOutputSegment(
    string normalized,
    SourceFileOwnership.Roots roots,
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
  public static string BelowOwningRoot(string normalized, SourceFileOwnership.Roots roots)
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

  /// <summary>Splits an excluded_files value on ";" only, trimming entries and dropping empty ones.</summary>
  public static string[] SplitExcludedFiles(string? list)
  {
    if (string.IsNullOrWhiteSpace(list)) return [];

    return
    [
      .. list!
        .Split([';'], StringSplitOptions.RemoveEmptyEntries)
        .Select(static entry => entry.Trim())
        .Where(static entry => entry.Length > 0)
    ];
  }

  /// <summary>True when the basename matches any pattern.</summary>
  public static bool MatchesAnyFileName(string? fileName, IEnumerable<string> patterns)
  {
    if (string.IsNullOrEmpty(fileName)) return false;

    foreach (string pattern in patterns)
    {
      if (MatchesFileName(fileName!, pattern)) return true;
    }

    return false;
  }

  /// <summary>
  /// Case-insensitive basename match where "*" matches any run of characters and every other
  /// character is literal.
  /// </summary>
  public static bool MatchesFileName(string fileName, string pattern)
  {
    int name = 0;
    int glob = 0;
    int starGlob = -1;
    int starName = 0;

    while (name < fileName.Length)
    {
      if (glob < pattern.Length && pattern[glob] == '*')
      {
        starGlob = glob++;
        starName = name;
        continue;
      }

      if (glob < pattern.Length && SameCharacter(pattern[glob], fileName[name]))
      {
        glob++;
        name++;
        continue;
      }

      if (starGlob < 0) return false;

      glob = starGlob + 1;
      name = ++starName;
    }

    while (glob < pattern.Length && pattern[glob] == '*') glob++;
    return glob == pattern.Length;
  }

  private static bool SameCharacter(char left, char right) =>
    left == right || char.ToUpperInvariant(left) == char.ToUpperInvariant(right);
}
