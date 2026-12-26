#region Purpose
// Runs the dev-cli CI outcome checks and exits non-zero on failure.
#endregion

namespace TimeWarp.SourceGenerators.DevCliTests;

public static class Program
{
  public static async Task<int> Main()
  {
    (string Name, Func<Task> Body)[] cases =
    [
      ..CiModeDetectorTests.Cases,
      ..PushFilterTests.Cases,
      ("dev test runs every solution test project once", TestProjectTests.CompareWithSolution),
      ..ReleaseOutcomeTests.Cases,
      ..TrustedPublishingProbeTests.Cases
    ];

    int passed = 0;
    int failed = 0;

    foreach ((string Name, Func<Task> Body) testCase in cases)
    {
      try
      {
        await testCase.Body();
        passed++;
        TimeWarp.Terminal.Terminal.WriteLine($"PASS {testCase.Name}");
      }
      catch (Exception exception)
      {
        failed++;
        TimeWarp.Terminal.Terminal.WriteLine($"FAIL {testCase.Name}: {exception.Message}");
      }
    }

    TimeWarp.Terminal.Terminal.WriteLine();
    TimeWarp.Terminal.Terminal.WriteLine($"Passed: {passed}  Failed: {failed}  Total: {cases.Length}");
    return failed == 0 ? 0 : 1;
  }
}
