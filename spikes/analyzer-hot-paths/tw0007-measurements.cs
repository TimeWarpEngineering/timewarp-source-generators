#region Purpose
// TW0007 (GlobalUsingsRuleAnalyzer): per-using cost of the file decisions, with and without a
// configured excluded_files list, on import-heavy and real trees.
#endregion

#region Design
// Three option sets: none (defaults only), five excluded_files basenames that match nothing (the
// configured list is split and merged for every using and every pattern is tried), and a list that
// matches every file (the exclusion path that returns before any diagnostic). The no-op analyzer row
// is the probe's own cost on the same UsingDirective calls.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal static class Tw0007Measurements
{
  private const string NonMatchingExclusions = "legacy-*.cs;Old*.cs;vendor.cs;third-party-*.cs;*.migration.cs";
  private const string MatchingExclusions = "legacy-*.cs;Old*.cs;vendor.cs;third-party-*.cs;*.cs";

  public static void Run(IReadOnlyList<InputSet> inputs)
  {
    Measurement.Line("\n### TW0007 (GlobalUsingsRuleAnalyzer)");
    List<AnalyzerRunResult> results = [];
    foreach (InputSet input in inputs)
    {
      results.Add(AnalyzerRun.Measure("probe only (no-op analyzer)", static () => new ProbeBaselineAnalyzer(), input, CountingOptionsProvider.ForRoot(input.Root)));
      results.Add(AnalyzerRun.Measure("defaults", static () => new GlobalUsingsRuleAnalyzer(), input, CountingOptionsProvider.ForRoot(input.Root)));
      results.Add(AnalyzerRun.Measure(
        "5 non-matching excluded_files",
        static () => new GlobalUsingsRuleAnalyzer(),
        input,
        CountingOptionsProvider.ForRoot(input.Root, (GlobalUsingsRuleAnalyzer.ExcludedFilesOption, NonMatchingExclusions))));
      results.Add(AnalyzerRun.Measure(
        "excluded_files matches every file",
        static () => new GlobalUsingsRuleAnalyzer(),
        input,
        CountingOptionsProvider.ForRoot(input.Root, (GlobalUsingsRuleAnalyzer.ExcludedFilesOption, MatchingExclusions))));
    }

    AnalyzerRun.Table("TW0007 per-using action (SyntaxNode:UsingDirective)", results);
  }
}
