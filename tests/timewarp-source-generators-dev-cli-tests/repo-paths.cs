#region Purpose
// Locates the repository root from the test console's output directory.
#endregion

namespace TimeWarp.SourceGenerators.DevCliTests;

internal static class RepoPaths
{
  private static readonly Lazy<string> RootValue = new(FindRoot);

  public static string Root => RootValue.Value;

  public static string Combine(params string[] parts) => Path.Combine([Root, .. parts]);

  private static string FindRoot()
  {
    DirectoryInfo? directory = new(AppContext.BaseDirectory);
    while (directory is not null)
    {
      if (File.Exists(Path.Combine(directory.FullName, "timewarp-source-generators.slnx"))) return directory.FullName;
      directory = directory.Parent;
    }

    throw new InvalidOperationException("Could not find timewarp-source-generators.slnx above " + AppContext.BaseDirectory);
  }
}
