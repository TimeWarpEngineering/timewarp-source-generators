#region Purpose
// Checks release API key selection and NuGet push outcomes with inert fixtures.
#endregion

namespace TimeWarp.SourceGenerators.DevCliTests;

internal static class ReleaseOutcomeTests
{
  // Inert fixture strings: not credentials.
  private const string OidcFixture = "fixture-oidc-value";
  private const string SecretFixture = "fixture-secret-value";

  public static IEnumerable<(string Name, Func<Task> Body)> Cases =>
  [
    ("OIDC key wins over the secret", Sync(() => ApiKey(OidcFixture, SecretFixture, ReleaseApiKeySource.Oidc, OidcFixture))),
    ("secret is the fallback when OIDC is empty", Sync(() => ApiKey("", SecretFixture, ReleaseApiKeySource.Secret, SecretFixture))),
    ("secret is the fallback when OIDC is unset", Sync(() => ApiKey(null, SecretFixture, ReleaseApiKeySource.Secret, SecretFixture))),
    ("no key from either source is None", Sync(() => ApiKey(" ", null, ReleaseApiKeySource.None, null))),
    ("confirmed push is published", Sync(() => Push(0, "Pushing x.nupkg to 'https://www.nuget.org/api/v2/package'...\n  Created https://www.nuget.org/api/v2/package/ 812ms\nYour package was pushed.", NuGetPushOutcome.Published))),
    ("skipped duplicate push is duplicate", Sync(() => Push(0, "  Conflict https://www.nuget.org/api/v2/package/ 512ms\nPackage 'x.nupkg' already exists at feed 'https://www.nuget.org/api/v2/package'.", NuGetPushOutcome.Duplicate))),
    ("silent exit 0 push is unconfirmed", Sync(() => Push(0, "", NuGetPushOutcome.Unconfirmed))),
    ("null output exit 0 push is unconfirmed", Sync(() => Push(0, null, NuGetPushOutcome.Unconfirmed))),
    ("nonzero push is failed", Sync(() => Push(1, "error: Response status code does not indicate success: 403 (Forbidden).", NuGetPushOutcome.Failed))),
    ("nonzero push with duplicate text is still failed", Sync(() => Push(1, "already exists", NuGetPushOutcome.Failed)))
  ];

  private static void ApiKey(string? oidc, string? secret, ReleaseApiKeySource expectedSource, string? expectedValue)
  {
    ReleaseApiKey key = ReleaseApiKey.Select(oidc, secret);
    Check.Equal(expectedSource, key.Source, "API key source");
    Check.Equal(expectedValue, key.Value, "API key value");
  }

  private static void Push(int exitCode, string? output, NuGetPushOutcome expected) =>
    Check.Equal(expected, NuGetPushClassifier.Classify(exitCode, output), "push outcome");

  private static Func<Task> Sync(Action action) => () =>
  {
    action();
    return Task.CompletedTask;
  };
}
