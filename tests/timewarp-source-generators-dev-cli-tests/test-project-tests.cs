#region Purpose
// Detect test projects missing from the CLI or left behind after a solution change.
#endregion

namespace TimeWarp.SourceGenerators.DevCliTests;

internal static class TestProjectTests
{
  internal static Task CompareWithSolution()
  {
    System.Xml.Linq.XDocument solution = System.Xml.Linq.XDocument.Load(RepoPaths.Combine("timewarp-source-generators.slnx"));
    IEnumerable<string> expected = solution.Descendants("Project")
      .Select(project => (string?)project.Attribute("Path") ?? string.Empty)
      .Where(path => path.StartsWith("tests/", StringComparison.Ordinal))
      .Order(StringComparer.Ordinal);

    Check.Equal(
      string.Join("\n", expected),
      string.Join("\n", TestProjects.RelativePaths.Order(StringComparer.Ordinal)),
      "Solution test projects and dev test projects");

    return Task.CompletedTask;
  }
}
