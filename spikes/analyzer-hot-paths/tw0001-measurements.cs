#region Purpose
// TW0001 (FileNameRuleAnalyzer, an incremental generator): cold cost per tree, and which trees rerun
// after a one-tree edit, an appended tree and a removed first tree.
#endregion

#region Design
// Cold: a new driver per iteration, as the command-line compiler runs generators (no cache across
// builds). The no-op generator has the same Combine + SelectMany + RegisterSourceOutput shape with an
// empty output action, so "TW0001 - no-op" is the rule's own per-tree work.
// Incremental: one primed driver (trackIncrementalGeneratorSteps), then RunGenerators on a changed
// compilation. The output step's reasons say which trees reran (New/Modified) and which were reused
// (Unchanged/Cached); GetOptions(tree) counts the AnalyzeFileNaming invocations independently.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

// No [Generator] attribute: this host never loads it into a compiler, and the attribute would make
// this assembly a compiler extension (RS1036, RS1038, RS1041), as in analyzer-failure-tests.cs.
internal sealed class NoOpTreeGenerator : IIncrementalGenerator
{
  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    IncrementalValuesProvider<(SyntaxTree Tree, AnalyzerConfigOptionsProvider Options)> trees = context.CompilationProvider
      .Combine(context.AnalyzerConfigOptionsProvider)
      .SelectMany(static (source, _) => source.Left.SyntaxTrees.Select(tree => (tree, source.Right)));
    context.RegisterSourceOutput(trees, static (_, _) => { });
  }
}

internal static class Tw0001Measurements
{
  public static void Run(IReadOnlyList<InputSet> inputs)
  {
    Measurement.Line("\n### TW0001 (FileNameRuleAnalyzer)");
    List<Sample> cold = [];
    foreach (InputSet input in inputs)
    {
      CSharpCompilation compilation = input.Compile();
      CountingOptionsProvider provider = CountingOptionsProvider.ForRoot(input.Root);
      int trees = input.Trees.Length;
      cold.Add(Measurement.Run($"{input.Name}: TW0001 cold run", trees, () => RunCold(new FileNameRuleAnalyzer(), compilation, provider)));
      cold.Add(Measurement.Run($"{input.Name}: no-op generator cold run", trees, () => RunCold(new NoOpTreeGenerator(), compilation, provider)));
    }

    Measurement.Table("TW0001 cold run (ops = trees)", cold);

    Measurement.Line("\n#### TW0001 incremental reuse\n");
    Measurement.Line("| Input | Change | Trees | AnalyzeFileNaming calls (GetOptions) | Output step reasons | Rerun median ms | Cold median ms |");
    Measurement.Line("|---|---|---:|---:|---|---:|---:|");
    foreach (InputSet input in inputs)
    {
      Incremental(input, "edit one tree (middle)", EditMiddle);
      Incremental(input, "append one tree", Append);
      Incremental(input, "remove first tree", RemoveFirst);
      Incremental(input, "no change", static compilation => compilation);
    }
  }

  private static void Incremental(InputSet input, string change, Func<CSharpCompilation, CSharpCompilation> apply)
  {
    CSharpCompilation before = input.Compile();
    CSharpCompilation after = apply(before);
    CountingOptionsProvider provider = CountingOptionsProvider.ForRoot(input.Root);

    GeneratorDriver tracked = Create(new FileNameRuleAnalyzer(), provider, track: true).RunGenerators(before);
    provider.Reset();
    GeneratorDriver rerun = tracked.RunGenerators(after);
    int calls = provider.TreeLookups;
    GeneratorRunResult result = rerun.GetRunResult().Results[0];
    string reasons = string.Join(", ", result.TrackedOutputSteps
      .SelectMany(static pair => pair.Value)
      .SelectMany(static step => step.Outputs)
      .GroupBy(static output => output.Reason)
      .OrderBy(static group => group.Key)
      .Select(static group => $"{group.Key} {group.Count()}"));

    GeneratorDriver primed = Create(new FileNameRuleAnalyzer(), provider, track: false).RunGenerators(before);
    Sample rerunSample = Measurement.Run("rerun", 1, () => primed.RunGenerators(after));
    Sample coldSample = Measurement.Run("cold", 1, () => RunCold(new FileNameRuleAnalyzer(), after, provider));
    Measurement.Line(string.Create(
      CultureInfo.InvariantCulture,
      $"| {input.Name} | {change} | {after.SyntaxTrees.Count()} | {calls} | {reasons} | {rerunSample.MedianMs:F3} | {coldSample.MedianMs:F3} |"));
  }

  private static CSharpCompilation EditMiddle(CSharpCompilation compilation)
  {
    SyntaxTree tree = compilation.SyntaxTrees.ElementAt(compilation.SyntaxTrees.Count() / 2);
    SourceText text = tree.GetText();
    SyntaxTree edited = tree.WithChangedText(text.WithChanges(new TextChange(new TextSpan(text.Length, 0), "\n// edited\n")));
    return compilation.ReplaceSyntaxTree(tree, edited);
  }

  private static CSharpCompilation Append(CSharpCompilation compilation) =>
    compilation.AddSyntaxTrees(Inputs.Parse(Inputs.SyntheticRoot + "src/added/AddedFile.cs", "namespace Added; public sealed class AddedFile { }"));

  private static CSharpCompilation RemoveFirst(CSharpCompilation compilation) =>
    compilation.RemoveSyntaxTrees(compilation.SyntaxTrees.First());

  private static void RunCold(IIncrementalGenerator generator, Compilation compilation, AnalyzerConfigOptionsProvider provider) =>
    Create(generator, provider, track: false).RunGenerators(compilation);

  private static GeneratorDriver Create(IIncrementalGenerator generator, AnalyzerConfigOptionsProvider provider, bool track) =>
    CSharpGeneratorDriver.Create(
      [generator.AsSourceGenerator()],
      parseOptions: Inputs.ParseOptions,
      optionsProvider: provider,
      driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: track));
}
