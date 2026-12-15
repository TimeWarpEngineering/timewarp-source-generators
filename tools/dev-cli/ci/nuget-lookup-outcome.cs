#region Purpose
// Classifies the NuGet.org search done before a release
#endregion
#region Design
// A null search result proves nothing: it can be a transport failure or a
// package the index does not list yet. That is Inconclusive, not NotListed.
// The release continues on Inconclusive because the push uses
// --skip-duplicate, and the push outcome then says what happened.
// Task 055-007 (RR-x-07).
#endregion

namespace DevCli;

internal enum NuGetLookupOutcome
{
  NotListed,
  AlreadyPublished,
  Inconclusive
}

internal static class NuGetLookupClassifier
{
  public static NuGetLookupOutcome Classify(IEnumerable<string>? listedVersions, string version)
  {
    if (listedVersions is null) return NuGetLookupOutcome.Inconclusive;

    return listedVersions.Any(listed => string.Equals(listed, version, StringComparison.OrdinalIgnoreCase))
      ? NuGetLookupOutcome.AlreadyPublished
      : NuGetLookupOutcome.NotListed;
  }
}
