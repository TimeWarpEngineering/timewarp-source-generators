#region Purpose
// An AnalyzerConfigOptionsProvider that serves fixed options and counts per-tree lookups.
#endregion

#region Design
// TW0001 calls GetOptions(tree) once per analyzed tree and TW0007 three times per reporting using,
// so the lookup count is an invocation counter that needs no change to the analyzers. Keys compare
// with AnalyzerConfigOptions.KeyComparer, as Roslyn's own provider does.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal sealed class MapOptions(ImmutableDictionary<string, string> map) : AnalyzerConfigOptions
{
  public static MapOptions From(IEnumerable<KeyValuePair<string, string>> values) =>
    new(ImmutableDictionary.CreateRange(KeyComparer, values));

  public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) =>
    map.TryGetValue(key, out value);
}

internal sealed class CountingOptionsProvider(AnalyzerConfigOptions globalOptions, AnalyzerConfigOptions treeOptions)
  : AnalyzerConfigOptionsProvider
{
  private int treeLookups;

  public int TreeLookups => Volatile.Read(ref treeLookups);

  public override AnalyzerConfigOptions GlobalOptions => globalOptions;

  public void Reset() => Volatile.Write(ref treeLookups, 0);

  public override AnalyzerConfigOptions GetOptions(SyntaxTree tree)
  {
    Interlocked.Increment(ref treeLookups);
    return treeOptions;
  }

  public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => treeOptions;

  /// <summary>Roots set the way the package props set them, plus optional tree options.</summary>
  public static CountingOptionsProvider ForRoot(string root, params (string Key, string Value)[] treeValues)
  {
    string directory = root.EndsWith('/') ? root : root + "/";
    MapOptions global = MapOptions.From(
    [
      new(SourceFileOwnershipKeys.ProjectDir, directory),
      new(SourceFileOwnershipKeys.RepositoryRoot, directory),
      new(SourceFileOwnershipKeys.NuGetPackageRoot, "/home/user/.nuget/packages/")
    ]);
    MapOptions tree = MapOptions.From(treeValues.Select(static value => new KeyValuePair<string, string>(value.Key, value.Value)));
    return new CountingOptionsProvider(global, tree);
  }
}

/// <summary>The build_property keys SourceFileOwnership reads (the type itself is internal).</summary>
internal static class SourceFileOwnershipKeys
{
  public const string NuGetPackageRoot = "build_property.NuGetPackageRoot";
  public const string ProjectDir = "build_property.ProjectDir";
  public const string RepositoryRoot = "build_property.RepositoryRoot";
}
