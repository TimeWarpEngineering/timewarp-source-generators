#region Purpose
// TWA0023 declaration sites pinned by exact count and span: record and primary-constructor
// parameters, catch, out, deconstruction and is designations, operators, conversions, delegates,
// and the opt-out attribute's exact simple name.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

using static TimeWarp.SourceGenerators.AnalyzerTests.TypeStemIdentifierTestFixture;

internal static class TypeStemIdentifierDeclarationAnalyzerTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("record and primary constructor parameters warn once", RecordAndPrimaryConstructorParameters_Should_ReportOnce),
    ("catch, out, deconstruction and is designations warn", CatchOutAndDeconstruction_Should_Report),
    ("operator, conversion and delegate parameters warn", OperatorsConversionsAndDelegates_Should_Report),
    ("opt-out matches the exact simple name only", OptOutSimpleName_Should_MatchExactly),
  ];

  public static Task RecordAndPrimaryConstructorParameters_Should_ReportOnce() => Flag(
    """
    #region Purpose
    // The positional parameter reports; its synthesized property does not report again.
    #endregion
    using System.Net.Http;

    public record Request(HttpClient a);
    public record struct Reply(HttpClient b);
    public class Worker(HttpClient c) { }
    public record Named(HttpClient HttpClient);
    """,
    ("Request(HttpClient a)", "a", "HttpClient"),
    ("Reply(HttpClient b)", "b", "HttpClient"),
    ("Worker(HttpClient c)", "c", "HttpClient"));

  public static Task CatchOutAndDeconstruction_Should_Report() => Flag(
    """
    #region Purpose
    // Designations in analyzed code are checked; discards and an unnamed catch are not.
    #endregion
    using System;
    using System.Net.Http;

    public class Sample
    {
      private static bool TryGet(out HttpClient a)
      {
        a = null!;
        return true;
      }

      public void Run((HttpClient, HttpClient) pair, object value)
      {
        try { }
        catch (HttpRequestException b) { }
        catch (InvalidOperationException) { }
        TryGet(out HttpClient c);
        TryGet(out var d);
        TryGet(out _);
        var (e, f) = pair;
        (HttpClient g, HttpClient httpClient) = pair;
        if (value is HttpClient h) { }
      }
    }
    """,
    ("out HttpClient a)", "a", "HttpClient"),
    ("HttpRequestException b", "b", "HttpRequestException"),
    ("out HttpClient c", "c", "HttpClient"),
    ("out var d", "d", "HttpClient"),
    ("var (e, f)", "e", "HttpClient"),
    ("var (e, f)", "f", "HttpClient"),
    ("(HttpClient g,", "g", "HttpClient"),
    ("is HttpClient h", "h", "HttpClient"));

  public static Task OperatorsConversionsAndDelegates_Should_Report() => Flag(
    """
    #region Purpose
    // No exemption is specified for these, so their parameters report like any other.
    #endregion
    using System.Net.Http;

    public readonly struct Money
    {
      public static Money operator +(Money a, Money money) => a;
      public static implicit operator Money(HttpClient b) => default;
      public static explicit operator HttpClient(Money c) => null!;
    }

    public delegate void Handler(HttpClient d);
    """,
    ("+(Money a", "a", "Money"),
    ("Money(HttpClient b", "b", "HttpClient"),
    ("HttpClient(Money c", "c", "Money"),
    ("Handler(HttpClient d", "d", "HttpClient"));

  public static Task OptOutSimpleName_Should_MatchExactly() => Flag(
    """
    #region Purpose
    // Only TypeStemIdentifierAttribute, in any namespace, with a reason opts out.
    #endregion
    using System;
    using System.Net.Http;

    namespace Vendor
    {
      [AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter)]
      public sealed class MyTypeStemIdentifierAttribute : Attribute
      {
        public MyTypeStemIdentifierAttribute(string reason) { }
      }

      [AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter)]
      public sealed class TypeStemIdentifierAttribute : Attribute
      {
        public TypeStemIdentifierAttribute(string reason) { }
      }
    }

    public class Sample
    {
      [Vendor.MyTypeStemIdentifier("suffix look-alike")]
      private readonly HttpClient Suffixed;

      [Vendor.TypeStemIdentifier("same simple name in another namespace")]
      private readonly HttpClient OtherNamespace;

      [TimeWarp.Architecture.Attributes.TypeStemIdentifier(null)]
      private readonly HttpClient NullReason;

      public void Run([Vendor.MyTypeStemIdentifier("suffix look-alike")] HttpClient a)
      {
        Action<HttpClient> reasoned =
          ([TimeWarp.Architecture.Attributes.TypeStemIdentifier("lambda parameter reason")] HttpClient b) => { };
      }
    }
    """,
    ("HttpClient Suffixed", "Suffixed", "HttpClient"),
    ("HttpClient NullReason", "NullReason", "HttpClient"),
    ("look-alike\")] HttpClient a", "a", "HttpClient"));
}
