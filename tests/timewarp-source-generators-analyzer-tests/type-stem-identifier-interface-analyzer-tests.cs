#region Purpose
// TWA0023 cases where the name is fixed elsewhere: implicit interface implementations and EventCallback.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

using static TimeWarp.SourceGenerators.AnalyzerTests.TypeStemIdentifierTestFixture;

internal static class TypeStemIdentifierInterfaceAnalyzerTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("implicit interface implementations are skipped", ImplicitInterfaceImplementations_Should_BeClean),
    ("EventCallback and EventCallback<T> are skipped", EventCallback_Should_BeClean),
    ("neighbours of implicit implementations still warn", ImplicitImplementationNeighbours_Should_Report),
  ];

  public static Task ImplicitInterfaceImplementations_Should_BeClean() => CleanBound(
    """
    #region Purpose
    // The interface owns the parameter names of a method that implements it. The neighbours test
    // covers the property, whose interface declaration must report.
    #endregion
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    public sealed class Request { }
    public sealed class Builder<T> { }
    public sealed class Widget { }

    public interface IRequestHandler<TRequest>
    {
      Task Handle(TRequest request, CancellationToken cancellationToken);
    }

    public interface IConfiguration<T>
    {
      void Configure(Builder<T> builder);
    }

    public interface IInitializer
    {
      static abstract void Initialize(HttpClient httpClient);
    }

    public class Handler : IRequestHandler<Request>
    {
      public Task Handle(Request message, CancellationToken cancel) => Task.CompletedTask;
    }

    public class WidgetConfiguration : IConfiguration<Widget>
    {
      public void Configure(Builder<Widget> b) { }
    }

    public class Starter : IInitializer
    {
      public static void Initialize(HttpClient c) { }
    }

    public class GenericConfiguration<T> : IConfiguration<T>
    {
      public void Configure(Builder<T> b) { }
    }
    """);

  public static Task EventCallback_Should_BeClean() => CleanBound(
    """
    #region Purpose
    // @bind-Value requires a parameter named ValueChanged.
    #endregion

    namespace Microsoft.AspNetCore.Components
    {
      public readonly struct EventCallback { }
      public readonly struct EventCallback<TValue> { }
    }

    public class Picker
    {
      public Microsoft.AspNetCore.Components.EventCallback<string> ValueChanged { get; set; }
      public Microsoft.AspNetCore.Components.EventCallback OnClick { get; set; }
      public Microsoft.AspNetCore.Components.EventCallback<int>? OptionalChanged { get; set; }

      public void Use(
        Microsoft.AspNetCore.Components.EventCallback done,
        Microsoft.AspNetCore.Components.EventCallback<string> changed)
      { }
    }
    """);

  public static Task ImplicitImplementationNeighbours_Should_Report() => Flag(
    """
    #region Purpose
    // Only the members that implement the interface are skipped: ClientHost.Inner and Send's c are
    // clean. The interface itself still reports.
    #endregion
    using System.Net.Http;

    public readonly struct TenantId { }

    public interface IHasClient
    {
      HttpClient Inner { get; }
      void Send(HttpClient c);
    }

    public class ClientHost : IHasClient
    {
      public HttpClient Inner => null!;
      public void Send(HttpClient c) { }
      public void Post(HttpClient other) { }
      public TenantId Owner { get; }
      internal HttpClient Hidden => null!;
    }
    """,
    ("  HttpClient Inner { get; }", "Inner", "HttpClient"),
    ("  void Send(HttpClient c);", "c", "HttpClient"),
    ("Post(HttpClient other)", "other", "HttpClient"),
    ("public TenantId Owner", "Owner", "TenantId"),
    ("internal HttpClient Hidden", "Hidden", "HttpClient"));
}
