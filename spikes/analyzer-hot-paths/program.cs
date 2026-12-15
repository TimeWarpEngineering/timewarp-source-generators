#region Purpose
// Entry point of the task 055-008 hot-path measurement: prints markdown tables for TW0001, TW0007,
// TWA0023 and TWA0004 over synthetic worst cases and any real source directories passed in.
#endregion

#region Design
// Arguments: --real <name>=<directory> (repeatable), --iterations <n> (timed samples, default 15),
// --runs <n> (analyzer runs averaged, default 5), --section <tw0001|tw0007|twa0023|twa0004|all>.
// Run in Release (findings.md has the command). The scale table gives each input's full
// compilation.GetDiagnostics() time, so an analyzer's ms read against the work it rides on.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal static class Program
{
  public static int Main(string[] args)
  {
    List<(string Name, string Directory)> real = [];
    string section = "all";
    for (int index = 0; index < args.Length; index++)
    {
      switch (args[index])
      {
        case "--real":
          string[] parts = args[++index].Split('=', 2);
          real.Add((parts[0], parts[1]));
          break;
        case "--iterations":
          Measurement.Iterations = int.Parse(args[++index], CultureInfo.InvariantCulture);
          break;
        case "--runs":
          AnalyzerRun.Runs = int.Parse(args[++index], CultureInfo.InvariantCulture);
          break;
        case "--section":
          section = args[++index];
          break;
        default:
          Output.WriteErrorLine($"Unknown argument {args[index]}");
          return 2;
      }
    }

    InputSet[] realInputs = [.. real.Select(static pair => Inputs.Real(pair.Name, pair.Directory))];
    Measurement.Line($"Runtime {Environment.Version}, Roslyn {typeof(CSharpCompilation).Assembly.GetName().Version}, {Environment.ProcessorCount} cores, iterations {Measurement.Iterations}, analyzer runs {AnalyzerRun.Runs}");
    foreach (InputSet input in realInputs)
      Measurement.Line($"Real input {input.Name}: {input.Trees.Length} trees under {input.Root}");

    Scale([.. realInputs, Inputs.ManyTrees(1000), Inputs.ImportHeavy(200, 40)]);

    if (section is "all" or "tw0001")
      Tw0001Measurements.Run([.. realInputs, Inputs.ManyTrees(1000)]);

    if (section is "all" or "tw0007")
      Tw0007Measurements.Run([.. realInputs, Inputs.ImportHeavy(200, 5), Inputs.ImportHeavy(200, 40)]);

    if (section is "all" or "twa0023")
    {
      Twa0023Measurements.Run(
      [
        .. realInputs,
        Inputs.InterfaceHeavy(interfaces: 20, membersPerInterface: 10, parameters: 6, sameName: false),
        Inputs.InterfaceHeavy(interfaces: 20, membersPerInterface: 1, parameters: 6, sameName: true),
        Inputs.InterfaceHeavy(interfaces: 50, membersPerInterface: 1, parameters: 12, sameName: true)
      ]);
    }

    if (section is "all" or "twa0004")
      Twa0004Measurements.Run([.. realInputs, Inputs.ManyTrees(1000)]);

    return 0;
  }

  private static void Scale(IEnumerable<InputSet> inputs)
  {
    List<Sample> samples = [];
    foreach (InputSet input in inputs)
    {
      samples.Add(Measurement.Run($"{input.Name}: compilation.GetDiagnostics()", input.Trees.Length, () => input.Compile().GetDiagnostics()));
    }

    Measurement.Table("Scale: full binding of each input, no analyzers (ops = trees)", samples);
  }
}
