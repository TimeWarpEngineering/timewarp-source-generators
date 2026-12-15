#region Purpose
// Minimal assertions for the dev-cli test console.
#endregion

namespace TimeWarp.SourceGenerators.DevCliTests;

internal static class Check
{
  public static void Equal<T>(T expected, T actual, string what)
  {
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
      throw new InvalidOperationException($"{what}: expected '{expected}', got '{actual}'.");
  }

  public static void True(bool condition, string what)
  {
    if (!condition) throw new InvalidOperationException(what);
  }

  public static void Contains(string expected, string actual, string what)
  {
    if (!actual.Contains(expected, StringComparison.Ordinal))
      throw new InvalidOperationException($"{what}: expected to contain '{expected}', got '{actual}'.");
  }

  public static void DoesNotContain(string unexpected, string actual, string what)
  {
    if (actual.Contains(unexpected, StringComparison.Ordinal))
      throw new InvalidOperationException($"{what}: must not contain '{unexpected}', got '{actual}'.");
  }
}
