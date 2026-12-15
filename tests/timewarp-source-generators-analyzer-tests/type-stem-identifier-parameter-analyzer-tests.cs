#region Purpose
// TWA0023 parameter dispatch: explicit receivers, lambdas, local functions, and partial pairs,
// each pinned by exact count and span, in one file and split across files.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

using static TimeWarp.SourceGenerators.AnalyzerTests.TypeStemIdentifierTestFixture;

internal static class TypeStemIdentifierParameterAnalyzerTests
{
  private const string DefinitionPath = "Definition.cs";
  private const string ImplementationPath = "Implementation.cs";

  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("classic extension receiver is skipped", ClassicExtensionReceiver_Should_BeSkipped),
    ("extension block receiver is skipped", ExtensionBlockReceiver_Should_BeSkipped),
    ("lambda and anonymous method parameters warn", LambdaParameters_Should_Report),
    ("local function parameters warn", LocalFunctionParameters_Should_Report),
    ("lambdas inside exempt members still warn", NestedInsideExemptMembers_Should_Report),
    ("partial method pair warns once on the definition", PartialMethodPair_Should_ReportDefinitionOnce),
    ("partial constructor pair warns once on the implementation", PartialConstructorPair_Should_ReportImplementationOnce),
    ("partial property pair warns once on the definition", PartialPropertyPair_Should_ReportDefinitionOnce),
    ("partial pairs across files warn once", PartialPairsAcrossFiles_Should_ReportOnce),
    ("single and split inputs agree", SingleAndSplitInputs_Should_Agree),
  ];

  public static Task ClassicExtensionReceiver_Should_BeSkipped() => Flag(
    """
    #region Purpose
    // The this receiver is not checked; the other parameters are.
    #endregion
    using System.Net.Http;

    public static class HttpClientExtensions
    {
      public static void Send(this HttpClient c, HttpClient d) { }
      public static void Fetch(HttpClient e) { }
    }
    """,
    ("HttpClient c, HttpClient d", "d", "HttpClient"),
    ("Fetch(HttpClient e", "e", "HttpClient"));

  public static Task ExtensionBlockReceiver_Should_BeSkipped() => Flag(
    """
    #region Purpose
    // The extension(...) receiver is not checked; member parameters and properties are.
    #endregion
    using System.Net.Http;

    public static class HttpClientExtensions
    {
      extension(HttpClient c)
      {
        public void Send(HttpClient other) { }
        public HttpClient Mirror => c;
      }

      extension(HttpClient)
      {
        public static void Create(HttpClient seed) { }
      }
    }
    """,
    ("HttpClient other", "other", "HttpClient"),
    ("HttpClient Mirror", "Mirror", "HttpClient"),
    ("HttpClient seed", "seed", "HttpClient"));

  public static Task LambdaParameters_Should_Report() => Flag(
    """
    #region Purpose
    // Explicit, inferred, and anonymous-method parameters are checked; discards are not.
    #endregion
    using System;
    using System.Net.Http;

    public class Sample
    {
      public void Run()
      {
        Action<HttpClient> typed = (HttpClient a) => { };
        Func<HttpClient, int> inferred = b => 0;
        Action<HttpClient> anonymous = delegate (HttpClient c) { };
        Action<HttpClient> discard = _ => { };
        Action<HttpClient, HttpClient> discards = (_, _) => { };
        Action<HttpClient> named = httpClient => { };
      }
    }
    """,
    ("(HttpClient a)", "a", "HttpClient"),
    ("inferred = b", "b", "HttpClient"),
    ("delegate (HttpClient c)", "c", "HttpClient"));

  public static Task LocalFunctionParameters_Should_Report() => Flag(
    """
    #region Purpose
    // Local function parameters are checked like method parameters.
    #endregion
    using System.Net.Http;

    public class Sample
    {
      public int Run()
      {
        void Send(HttpClient a) { }
        static int Count(HttpClient b) => 0;
        int Matches(HttpClient httpClient) => 0;
        return 0;
      }
    }
    """,
    ("Send(HttpClient a)", "a", "HttpClient"),
    ("Count(HttpClient b)", "b", "HttpClient"));

  public static Task NestedInsideExemptMembers_Should_Report() => Flag(
    """
    #region Purpose
    // Override and implicit interface parameters stay skipped; their nested functions do not.
    #endregion
    using System;
    using System.Net.Http;

    public abstract class Base
    {
      public abstract void Run(HttpClient httpClient);
    }

    public interface IRunner
    {
      void Start(HttpClient httpClient);
    }

    public class Derived : Base, IRunner
    {
      public override void Run(HttpClient c)
      {
        Action<HttpClient> inner = (HttpClient a) => { };
      }

      public void Start(HttpClient d)
      {
        void Local(HttpClient b) { }
      }
    }
    """,
    ("(HttpClient a)", "a", "HttpClient"),
    ("Local(HttpClient b)", "b", "HttpClient"));

  public static Task PartialMethodPair_Should_ReportDefinitionOnce() => Flag(
    """
    #region Purpose
    // One diagnostic per pair, on the defining declaration, even when the names differ.
    #endregion
    using System.Net.Http;

    public partial class Sample
    {
      public partial void Send(HttpClient a);
      public partial void Send(HttpClient a) { }

      public partial void Rename(HttpClient defined);
      public partial void Rename(HttpClient implemented) { }

      partial void Hook(HttpClient b);
    }
    """,
    ("Send(HttpClient a);", "a", "HttpClient"),
    ("HttpClient defined", "defined", "HttpClient"),
    ("Hook(HttpClient b", "b", "HttpClient"));

  public static Task PartialConstructorPair_Should_ReportImplementationOnce() => Flag(
    """
    #region Purpose
    // The analyzer driver visits only the implementing part of a constructor pair.
    #endregion
    using System.Net.Http;

    public partial class Sample
    {
      public partial Sample(HttpClient a);
      public partial Sample(HttpClient a) { }
    }
    """,
    ("Sample(HttpClient a) { }", "a", "HttpClient"));

  public static Task PartialPropertyPair_Should_ReportDefinitionOnce() => Flag(
    """
    #region Purpose
    // One diagnostic per partial property pair, on the defining declaration.
    #endregion
    using System.Net.Http;

    public partial class Sample
    {
      public partial HttpClient Client { get; }
      public partial HttpClient Client => null!;
    }
    """,
    ("partial HttpClient Client { get; }", "Client", "HttpClient"));

  public static Task PartialPairsAcrossFiles_Should_ReportOnce() => FlagFiles(
    [(DefinitionPath, PartialDefinitions), (ImplementationPath, PartialImplementations)],
    (DefinitionPath, "Send(HttpClient a);", "a", "HttpClient"),
    (ImplementationPath, "Sample(HttpClient b) { }", "b", "HttpClient"),
    (DefinitionPath, "partial HttpClient Client { get; }", "Client", "HttpClient"),
    (ImplementationPath, "(HttpClient c) => { }", "c", "HttpClient"));

  public static async Task SingleAndSplitInputs_Should_Agree()
  {
    ImmutableArray<Diagnostic> split = await AnalyzeFilesAsync(
      [(DefinitionPath, PartialDefinitions), (ImplementationPath, PartialImplementations)]
    );
    ImmutableArray<Diagnostic> single = await AnalyzeFilesAsync(
      [(FeaturePath, PartialSingleFile)]
    );

    string[] splitMessages = [.. split.Select(diagnostic => diagnostic.GetMessage()).Order(StringComparer.Ordinal)];
    string[] singleMessages = [.. single.Select(diagnostic => diagnostic.GetMessage()).Order(StringComparer.Ordinal)];
    Expect.Equal(4, splitMessages.Length, "Split input TWA0023 count.");
    Expect.Equal(
      string.Join("\n", splitMessages),
      string.Join("\n", singleMessages),
      "One file and two files report the same identifiers."
    );
  }

  private const string PartialHeader =
    """
    #region Purpose
    // One partial class whose parts can share a file or sit in two.
    #endregion
    using System;
    using System.Net.Http;

    """;

  private const string PartialDefinitionMembers =
    """
    public partial class Sample
    {
      public partial void Send(HttpClient a);
      public partial Sample(HttpClient b);
      public partial HttpClient Client { get; }
    }

    """;

  private const string PartialImplementationMembers =
    """
    public partial class Sample
    {
      public partial void Send(HttpClient a) { }
      public partial Sample(HttpClient b) { }
      public partial HttpClient Client => null!;
      private readonly Action<HttpClient> Callback = (HttpClient c) => { };
    }

    """;

  private const string PartialDefinitions = PartialHeader + PartialDefinitionMembers;
  private const string PartialImplementations = PartialHeader + PartialImplementationMembers;
  private const string PartialSingleFile = PartialHeader + PartialDefinitionMembers + PartialImplementationMembers;
}
