#region Purpose
// Wraps a shipped DiagnosticAnalyzer so every action it registers is counted, timed and charged
// with its allocations, without editing the analyzer.
#endregion

#region Design
// The wrapper forwards Initialize with its own AnalysisContext. Each Register* call is forwarded
// to Roslyn's context with a delegate that reads the thread's allocated bytes and a timestamp
// around the original action. Roslyn builds the contexts, so the measured code path is the real
// one (CompilationWithAnalyzers), not a hand-made context. Run with concurrentAnalysis false so
// GC.GetAllocatedBytesForCurrentThread sees the whole action. The probe itself costs a few tens of
// nanoseconds per call; Program prints that overhead from a no-op wrapped analyzer.
// Only the registration kinds the measured analyzers use are forwarded; any other kind throws so a
// new registration cannot silently go unmeasured.
// Both analyzers here derive from the shipped GlobalUsingsRuleAnalyzer, as analyzer-failure-tests.cs
// does: they inherit its [DiagnosticAnalyzer] attribute (RS1001) and declare no descriptor or
// attribute of their own, so this host does not become a compiler extension (RS1036, RS1038, RS1041,
// RS2008). The wrapper overrides SupportedDiagnostics and never calls base.Initialize.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal sealed class ActionStat
{
  private long count;
  private long ticks;
  private long bytes;

  public long Count => Interlocked.Read(ref count);

  public double TotalMs => Interlocked.Read(ref ticks) * 1000.0 / Stopwatch.Frequency;

  public long Bytes => Interlocked.Read(ref bytes);

  public void Add(long elapsedTicks, long allocatedBytes)
  {
    Interlocked.Increment(ref count);
    Interlocked.Add(ref ticks, elapsedTicks);
    Interlocked.Add(ref bytes, allocatedBytes);
  }
}

internal sealed class InstrumentedAnalyzer(DiagnosticAnalyzer inner) : GlobalUsingsRuleAnalyzer
{
  public Dictionary<string, ActionStat> Stats { get; } = [];

  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => inner.SupportedDiagnostics;

  public override void Initialize(AnalysisContext context)
  {
    // The inner analyzer makes its own choices through the forwarding context; these two calls only
    // satisfy RS1025 and RS1026 and are the same values every measured analyzer sets.
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    inner.Initialize(new ForwardingContext(context, this));
  }

  public ActionStat Stat(string key)
  {
    lock (Stats)
    {
      if (!Stats.TryGetValue(key, out ActionStat? stat))
      {
        stat = new ActionStat();
        Stats[key] = stat;
      }

      return stat;
    }
  }

  public static Action<T> Probe<T>(ActionStat stat, Action<T> action) => context =>
  {
    long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
    long start = Stopwatch.GetTimestamp();
    action(context);
    long elapsed = Stopwatch.GetTimestamp() - start;
    stat.Add(elapsed, GC.GetAllocatedBytesForCurrentThread() - allocatedBefore);
  };

  private sealed class ForwardingContext(AnalysisContext context, InstrumentedAnalyzer owner) : AnalysisContext
  {
    public override void EnableConcurrentExecution() => context.EnableConcurrentExecution();

    public override void ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags analysisMode) =>
      context.ConfigureGeneratedCodeAnalysis(analysisMode);

    public override void RegisterSyntaxTreeAction(Action<SyntaxTreeAnalysisContext> action) =>
      context.RegisterSyntaxTreeAction(Probe(owner.Stat("SyntaxTree"), action));

    public override void RegisterSymbolAction(Action<SymbolAnalysisContext> action, ImmutableArray<SymbolKind> symbolKinds) =>
      context.RegisterSymbolAction(Probe(owner.Stat("Symbol:" + string.Join(",", symbolKinds)), action), symbolKinds);

    public override void RegisterSyntaxNodeAction<TLanguageKindEnum>(
      Action<SyntaxNodeAnalysisContext> action,
      ImmutableArray<TLanguageKindEnum> syntaxKinds) =>
      context.RegisterSyntaxNodeAction(Probe(owner.Stat("SyntaxNode:" + string.Join(",", syntaxKinds)), action), syntaxKinds);

    public override void RegisterCompilationStartAction(Action<CompilationStartAnalysisContext> action) =>
      throw new NotSupportedException("CompilationStart is not measured.");

    public override void RegisterCompilationAction(Action<CompilationAnalysisContext> action) =>
      throw new NotSupportedException("Compilation is not measured.");

    public override void RegisterSemanticModelAction(Action<SemanticModelAnalysisContext> action) =>
      throw new NotSupportedException("SemanticModel is not measured.");

    public override void RegisterCodeBlockStartAction<TLanguageKindEnum>(Action<CodeBlockStartAnalysisContext<TLanguageKindEnum>> action) =>
      throw new NotSupportedException("CodeBlockStart is not measured.");

    public override void RegisterCodeBlockAction(Action<CodeBlockAnalysisContext> action) =>
      throw new NotSupportedException("CodeBlock is not measured.");
  }
}

/// <summary>A UsingDirective action with an empty body, to price the probe on the same calls.</summary>
internal sealed class ProbeBaselineAnalyzer : GlobalUsingsRuleAnalyzer
{
  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSyntaxNodeAction(static _ => { }, SyntaxKind.UsingDirective);
  }
}
