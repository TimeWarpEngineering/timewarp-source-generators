#region Purpose
// Checks the CI modes dev workflow resolves: explicit, event-derived, and rejected.
#endregion
#region Design
// dev workflow calls the shared CiModeDetector (TimeWarp.Nuru.DevCli) and turns
// its ArgumentException into exit 1. These cases pin the matrix this repo relies
// on, so a package bump that changes it fails here. Task 055-007.
#endregion

namespace TimeWarp.SourceGenerators.DevCliTests;

internal static class CiModeDetectorTests
{
  public static IEnumerable<(string Name, Func<Task> Body)> Cases =>
  [
    ("explicit pr selects Pr", Sync(() => ExplicitMode("pr", CiMode.Pr))),
    ("explicit merge selects Merge", Sync(() => ExplicitMode("merge", CiMode.Merge))),
    ("explicit release selects Release", Sync(() => ExplicitMode("release", CiMode.Release))),
    ("explicit mode ignores case", Sync(() => ExplicitMode("Release", CiMode.Release))),
    ("explicit mode wins over the event", Sync(ExplicitMode_Should_OverrideEvent)),
    ("typo mode is rejected", Sync(() => InvalidMode("releas"))),
    ("unknown mode is rejected", Sync(() => InvalidMode("probe"))),
    ("push event selects Merge", Sync(() => EventMode("push", CiMode.Merge))),
    ("release event selects Release", Sync(() => EventMode("release", CiMode.Release))),
    ("workflow_dispatch event does not select Release", Sync(WorkflowDispatch_Should_NotPublish)),
    ("pull_request event selects Pr", Sync(() => EventMode("pull_request", CiMode.Pr))),
    ("unset event selects Pr", Sync(() => EventMode(null, CiMode.Pr))),
    ("empty explicit mode falls back to the event", Sync(() => ExplicitMode("", CiMode.Release, "release")))
  ];

  private static void ExplicitMode(string value, CiMode expected, string? eventName = null) =>
    Check.Equal(expected, CiModeDetector.DetermineMode(value, eventName), $"--mode '{value}'");

  private static void ExplicitMode_Should_OverrideEvent() =>
    Check.Equal(CiMode.Pr, CiModeDetector.DetermineMode("pr", "release"), "--mode pr on a release event");

  private static void InvalidMode(string value)
  {
    try
    {
      CiMode mode = CiModeDetector.DetermineMode(value, "release");
      throw new InvalidOperationException($"--mode '{value}' should be rejected, got {mode}.");
    }
    catch (ArgumentException exception)
    {
      Check.Contains("pr, merge, release", exception.Message, "rejection message");
    }
  }

  private static void WorkflowDispatch_Should_NotPublish() =>
    Check.True(CiModeDetector.DetermineMode(null, "workflow_dispatch") != CiMode.Release, "workflow_dispatch must not publish");

  private static void EventMode(string? eventName, CiMode expected) =>
    Check.Equal(expected, CiModeDetector.DetermineMode(null, eventName), $"GITHUB_EVENT_NAME '{eventName}'");

  private static Func<Task> Sync(Action action) => () =>
  {
    action();
    return Task.CompletedTask;
  };
}
