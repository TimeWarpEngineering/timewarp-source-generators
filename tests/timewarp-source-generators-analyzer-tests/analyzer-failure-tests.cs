#region Purpose
// Proves the test driver fails loudly on broken snippets and analyzer or generator exceptions.
#endregion

#region Design
// The fixtures carry no [DiagnosticAnalyzer]/[Generator] of their own (RS1036, RS1038, RS1041).
// Each throwing analyzer case asserts a "no diagnostics" style call throws AnalyzerFailureException naming the
// analyzer, the file and the thrown message, instead of returning an empty result.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class AnalyzerFailureTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("throwing analyzer fails AnalyzeAsync", ThrowingAnalyzer_Should_FailAnalyzeAsync),
    ("broken snippets require an explicit opt-out", BrokenSnippet_Should_RequireOptOut),
    ("generator host rejects broken input", BrokenGeneratorInput_Should_FailCompilation),
    ("throwing analyzer fails the scoped entry point", ThrowingAnalyzer_Should_FailScopedEntryPoint),
    ("throwing generator fails RunGenerators", ThrowingGenerator_Should_FailRunGenerators)
  ];

  private const string Source =
    """
    namespace Sample;
    public class Widget
    {
    }
    """;

  public static async Task ThrowingAnalyzer_Should_FailAnalyzeAsync()
  {
    AnalyzerFailureException failure = await ExpectFailureAsync(
      () => AnalyzerTestDriver.AnalyzeAsync(new ThrowingAnalyzer(), Source, "/src/widget.cs"));
    ExpectAnalyzerContext(failure);
  }

  public static async Task BrokenSnippet_Should_RequireOptOut()
  {
    const string broken = "class Widget : MissingBase { }";
    const string path = "/src/broken.cs";
    try
    {
      await AnalyzerTestDriver.AnalyzeAsync(new GlobalUsingsRuleAnalyzer(), broken, path);
    }
    catch (InvalidOperationException exception)
    {
      Expect.Contains("CS0246", exception.Message, "The failure names the compiler error.");
      Expect.Contains(path, exception.Message, "The failure names the file.");
      ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
        new GlobalUsingsRuleAnalyzer(), broken, path, allowCompileErrors: true);
      Expect.Equal(0, diagnostics.Length, "An intentional compiler error is separate from analyzer diagnostics.");
      return;
    }

    throw new InvalidOperationException("The driver accepted a missing base type.");
  }

  public static Task BrokenGeneratorInput_Should_FailCompilation()
  {
    try
    {
      AnalyzerTestDriver.RunGenerators(new FileNameRuleAnalyzer(), "class Widget : MissingBase { }");
    }
    catch (InvalidOperationException exception)
    {
      Expect.Contains("CS0246", exception.Message, "The generator host checks the resulting compilation.");
      return Task.CompletedTask;
    }

    throw new InvalidOperationException("The generator host accepted a missing base type.");
  }

  public static async Task ThrowingAnalyzer_Should_FailScopedEntryPoint()
  {
    AnalyzerFailureException failure = await ExpectFailureAsync(
      () => AnalyzerTestDriver.AnalyzeScopedAsync(
        new ThrowingAnalyzer(),
        [("/src/widget.cs", Source)],
        TestAnalyzerConfig.Scoped(global: null, trees: null)));
    ExpectAnalyzerContext(failure);
  }

  public static Task ThrowingGenerator_Should_FailRunGenerators()
  {
    AnalyzerFailureException? failure = null;
    try
    {
      AnalyzerTestDriver.RunGenerators(new ThrowingGenerator(), Source);
    }
    catch (AnalyzerFailureException exception)
    {
      failure = exception;
    }

    Expect.True(failure is not null, "A throwing generator must fail RunGenerators.");
    Expect.Contains(nameof(ThrowingGenerator), failure!.Message, "The failure names the generator.");
    Expect.Contains(ThrowingGenerator.Message, failure.Message, "The failure carries the thrown message.");
    Expect.True(failure.InnerException is not null, "The thrown exception is kept as the inner exception.");
    return Task.CompletedTask;
  }

  private static async Task<AnalyzerFailureException> ExpectFailureAsync(Func<Task<ImmutableArray<Diagnostic>>> body)
  {
    try
    {
      ImmutableArray<Diagnostic> diagnostics = await body();
      throw new InvalidOperationException(
        $"A throwing analyzer must fail the driver; it returned {diagnostics.Length} diagnostic(s) instead.");
    }
    catch (AnalyzerFailureException failure)
    {
      return failure;
    }
  }

  private static void ExpectAnalyzerContext(AnalyzerFailureException failure)
  {
    Expect.Contains(AnalyzerTestDriver.AnalyzerFailureId, failure.Message, "The failure names AD0001.");
    Expect.Contains(nameof(ThrowingAnalyzer), failure.Message, "The failure names the analyzer.");
    Expect.Contains(ThrowingAnalyzer.Message, failure.Message, "The failure carries the thrown message.");
    Expect.Contains("/src/widget.cs", failure.Message, "The failure names the file.");
  }

  // Derives from the real TW0007 analyzer: it inherits the descriptor and the DiagnosticAnalyzer
  // attribute (RS1001), runs the real rule, and adds one tree action that throws.
  private sealed class ThrowingAnalyzer : GlobalUsingsRuleAnalyzer
  {
    public const string Message = "ThrowingAnalyzer failed on purpose";

    public override void Initialize(AnalysisContext context)
    {
      base.Initialize(context);
      context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
      context.EnableConcurrentExecution();
      context.RegisterSyntaxTreeAction(_ => throw new InvalidOperationException(Message));
    }
  }

  private sealed class ThrowingGenerator : IIncrementalGenerator
  {
    public const string Message = "ThrowingGenerator failed on purpose";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
      context.RegisterSourceOutput(context.CompilationProvider, (_, _) => throw new InvalidOperationException(Message));
    }
  }
}
