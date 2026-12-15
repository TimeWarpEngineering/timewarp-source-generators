#region Purpose
// Chooses the NuGet API key for a release from the environment handoff
#endregion
#region Design
// workflow.yml hands both candidates to dev workflow as environment variables
// on release events only: NUGET_API_KEY_OIDC from the nuget/login step and
// NUGET_API_KEY_SECRET from the org secret. OIDC wins; the secret is the
// fallback when no trust policy exists yet. The key never travels as a
// dev workflow argument, and callers print Source, never Value.
// Task 055-007 (credential handoff).
#endregion

namespace DevCli;

internal enum ReleaseApiKeySource
{
  None,
  Oidc,
  Secret
}

internal readonly record struct ReleaseApiKey(string? Value, ReleaseApiKeySource Source)
{
  public const string OidcVariable = "NUGET_API_KEY_OIDC";
  public const string SecretVariable = "NUGET_API_KEY_SECRET";

  public static ReleaseApiKey Select(string? oidcKey, string? secretKey)
  {
    if (!string.IsNullOrWhiteSpace(oidcKey)) return new ReleaseApiKey(oidcKey, ReleaseApiKeySource.Oidc);
    if (!string.IsNullOrWhiteSpace(secretKey)) return new ReleaseApiKey(secretKey, ReleaseApiKeySource.Secret);
    return new ReleaseApiKey(null, ReleaseApiKeySource.None);
  }

  public static ReleaseApiKey FromEnvironment() =>
    Select
    (
      Environment.GetEnvironmentVariable(OidcVariable),
      Environment.GetEnvironmentVariable(SecretVariable)
    );
}
