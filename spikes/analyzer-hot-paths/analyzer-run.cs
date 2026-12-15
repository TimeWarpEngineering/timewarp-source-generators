#region Purpose
// Runs one wrapped analyzer over an input set through CompilationWithAnalyzers and reports its
// per-action invocation counts, time and allocations averaged over several runs.
#endregion

#region Design
// One warm-up run JITs the analyzer and the driver, then Runs measured runs each use a fresh
// InstrumentedAnalyzer and a fresh CompilationWithAnalyzers on the same compilation. The probe
// numbers are the analyzer's own callback cost; the compiler's binding is outside the probe.
// concurrentAnalysis is false so per-thread allocation counters see each whole action.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal sealed record ActionRow(string Key, double CallsPerRun, double MsPerRun, double BytesPerRun)
{
  public double NanosecondsPerCall => CallsPerRun == 0 ? 0 : MsPerRun * 1_000_000 / CallsPerRun;

  public double BytesPerCall => CallsPerRun == 0 ? 0 : BytesPerRun / CallsPerRun;
}

internal sealed record AnalyzerRunResult(string Input, string Case, ImmutableArray<ActionRow> Rows, int Diagnostics, double TreeLookupsPerRun);

internal static class AnalyzerRun
{
  public static int Runs { get; set; } = 5;

  public static AnalyzerRunResult Measure(
    string caseName,
    Func<DiagnosticAnalyzer> factory,
    InputSet input,
    CountingOptionsProvider provider)
  {
    CSharpCompilation compilation = input.Compile();
    _ = RunOnce(new InstrumentedAnalyzer(factory()), compilation, provider);

    Dictionary<string, (long Calls, double Ms, long Bytes)> totals = [];
    int diagnostics = 0;
    long lookups = 0;
    for (int run = 0; run < Runs; run++)
    {
      InstrumentedAnalyzer instrumented = new(factory());
      provider.Reset();
      diagnostics = RunOnce(instrumented, compilation, provider);
      lookups += provider.TreeLookups;
      foreach ((string key, ActionStat stat) in instrumented.Stats)
      {
        totals.TryGetValue(key, out (long Calls, double Ms, long Bytes) total);
        totals[key] = (total.Calls + stat.Count, total.Ms + stat.TotalMs, total.Bytes + stat.Bytes);
      }
    }

    ImmutableArray<ActionRow> rows =
    [
      .. totals
        .OrderBy(static pair => pair.Key, StringComparer.Ordinal)
        .Select(pair => new ActionRow(pair.Key, (double)pair.Value.Calls / Runs, pair.Value.Ms / Runs, (double)pair.Value.Bytes / Runs))
    ];
    return new AnalyzerRunResult(input.Name, caseName, rows, diagnostics, (double)lookups / Runs);
  }

  public static void Table(string title, IEnumerable<AnalyzerRunResult> results)
  {
    Output.WriteLine($"\n#### {title}\n");
    Output.WriteLine("| Input | Case | Action | Calls/run | ms/run | B/run | ns/call | B/call | Diagnostics | GetOptions(tree)/run |");
    Output.WriteLine("|---|---|---|---:|---:|---:|---:|---:|---:|---:|");
    foreach (AnalyzerRunResult result in results)
    {
      foreach (ActionRow row in result.Rows)
      {
        Output.WriteLine(string.Create(
          CultureInfo.InvariantCulture,
          $"| {result.Input} | {result.Case} | {row.Key} | {row.CallsPerRun:F0} | {row.MsPerRun:F3} | {row.BytesPerRun:N0} | {row.NanosecondsPerCall:F0} | {row.BytesPerCall:F0} | {result.Diagnostics} | {result.TreeLookupsPerRun:F0} |"));
      }
    }
  }

  private static int RunOnce(DiagnosticAnalyzer analyzer, Compilation compilation, AnalyzerConfigOptionsProvider provider)
  {
    CompilationWithAnalyzers withAnalyzers = compilation.WithAnalyzers(
      [analyzer],
      new CompilationWithAnalyzersOptions(
        new AnalyzerOptions([], provider),
        onAnalyzerException: static (exception, failed, _) => throw new InvalidOperationException($"{failed.GetType().Name} threw", exception),
        concurrentAnalysis: false,
        logAnalyzerExecutionTime: false,
        reportSuppressedDiagnostics: false));
    ImmutableArray<Diagnostic> diagnostics = withAnalyzers.GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
    return diagnostics.Length;
  }
}
