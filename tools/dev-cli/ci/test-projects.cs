#region Purpose
// Keep the test run order explicit and check membership against the solution in the dev-cli tests.
#endregion

namespace DevCli;

internal static class TestProjects
{
  internal static IReadOnlyList<string> RelativePaths { get; } =
  [
    "tests/timewarp-source-generators-test-console/timewarp-source-generators-test-console.csproj",
    "tests/timewarp-source-generators-analyzer-tests/timewarp-source-generators-analyzer-tests.csproj",
    "tests/timewarp-source-generators-dev-cli-tests/timewarp-source-generators-dev-cli-tests.csproj"
  ];
}
