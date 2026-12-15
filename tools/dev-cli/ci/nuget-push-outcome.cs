#region Purpose
// Classifies the result of dotnet nuget push --skip-duplicate
#endregion
#region Design
// Exit 0 does not mean a new version was published. With --skip-duplicate
// NuGet exits 0 and warns "Package '...' already exists at feed '...'".
// A new version prints "Your package was pushed." Anything else with exit 0
// is Unconfirmed, and the caller says so instead of claiming publication.
// A nonzero exit is Failed. Task 055-007 (RR-x-07).
#endregion

namespace DevCli;

internal enum NuGetPushOutcome
{
  Published,
  Duplicate,
  Unconfirmed,
  Failed
}

internal static class NuGetPushClassifier
{
  public const string PushedMarker = "Your package was pushed";
  public const string DuplicateMarker = "already exists";

  public static NuGetPushOutcome Classify(int exitCode, string? output)
  {
    if (exitCode != 0) return NuGetPushOutcome.Failed;

    string text = output ?? string.Empty;
    if (text.Contains(DuplicateMarker, StringComparison.OrdinalIgnoreCase)) return NuGetPushOutcome.Duplicate;
    if (text.Contains(PushedMarker, StringComparison.OrdinalIgnoreCase)) return NuGetPushOutcome.Published;
    return NuGetPushOutcome.Unconfirmed;
  }
}
