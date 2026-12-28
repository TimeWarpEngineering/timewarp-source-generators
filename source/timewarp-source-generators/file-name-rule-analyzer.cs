#region Purpose
// TW0001: a C# file name is kebab-case (multi-dot partial names allowed when every segment is).
#endregion

#region Design
// An incremental generator that only reports, one pass per syntax tree.
// Skips: build and toolchain output (SourcePathMatching.IsNamingRuleOutput: obj, bin and
// artifacts/generated below the owning ProjectDir or RepositoryRoot, or the whole path when no
// root is known, plus TemporaryGeneratedFile_ temps), generated suffixes and Razor code-behind.
// SelectMany re-enumerates every tree on each compilation change, but the driver compares its
// outputs by position: an edited or appended tree reruns AnalyzeFileNaming for that tree only, and
// removing or inserting a tree reruns the trees after it (no more than a cold run, about 5 us a
// tree). Task 055-008 measured this (spikes/analyzer-hot-paths/findings.md) and kept the generator
// registration; a syntax-tree analyzer would have no rerun cost to remove.
#endregion

namespace TimeWarp.SourceGenerators;

[Generator]
public class FileNameRuleAnalyzer : IIncrementalGenerator
{
  public const string DiagnosticId = "TW0001";
  private const string Category = "Naming";

  private static readonly DiagnosticDescriptor RuleDiagnosticDescriptor = new(
    DiagnosticId,
    "File name should use kebab-case",
    "File '{0}' should use kebab-case naming convention (e.g., 'my-file.cs' or 'my-type.my-partial.cs')",
    Category,
    DiagnosticSeverity.Info,
    isEnabledByDefault: true,
    description: "C# file names should use kebab-case format with hyphens separating words, all lowercase. Multi-dot basenames are allowed when every segment is kebab-case (e.g., 'my-type.my-partial.cs').",
    helpLinkUri: "https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/master/documentation/developer/reference/analyzers/file-name-rule-analyzer.md"
  );

  private static readonly Regex KebabCasePatternRegex = new(
    @"^[a-z][a-z0-9]*(?:-[a-z0-9]+)*(?:\.[a-z][a-z0-9]*(?:-[a-z0-9]+)*)*\.cs$",
    RegexOptions.Compiled);

  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    IncrementalValuesProvider<(SyntaxTree tree, AnalyzerConfigOptionsProvider configOptions)> configuredTreesIncrementalValuesProvider = context.CompilationProvider
      .Combine(context.AnalyzerConfigOptionsProvider)
      .SelectMany((source, _) =>
      {
        (Compilation compilation, AnalyzerConfigOptionsProvider analyzerConfigOptionsProvider) = source;
        return compilation.SyntaxTrees.Select(syntaxTree => (syntaxTree, analyzerConfigOptionsProvider));
      });

    context.RegisterSourceOutput(configuredTreesIncrementalValuesProvider, (sourceProductionContext, source) =>
    {
      (SyntaxTree syntaxTree, AnalyzerConfigOptionsProvider analyzerConfigOptionsProvider) = source;
      AnalyzeFileNaming(sourceProductionContext, syntaxTree, analyzerConfigOptionsProvider);
    });
  }

  private void AnalyzeFileNaming(SourceProductionContext sourceProductionContext, SyntaxTree syntaxTree, AnalyzerConfigOptionsProvider analyzerConfigOptionsProvider)
  {
    string filePath = syntaxTree.FilePath;

    if (string.IsNullOrEmpty(filePath))
      return;

    AnalyzerConfigOptions analyzerConfigOptions = analyzerConfigOptionsProvider.GetOptions(syntaxTree);

    SourcePathMatching.Roots roots = SourcePathMatching.ReadRoots(analyzerConfigOptions, analyzerConfigOptionsProvider.GlobalOptions);
    if (SourcePathMatching.IsNamingRuleOutput(filePath, roots))
      return;

    string fileName = Path.GetFileName(filePath);

    if (!fileName.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
      return;

    if (SourcePathMatching.IsDefaultException(fileName, skipRazor: true))
      return;

    if (!KebabCasePatternRegex.IsMatch(fileName))
    {
      if (SourceFileOwnership.IsExternal(SourcePathMatching.Normalize(filePath), roots)) return;

      var location = Location.Create(
        syntaxTree,
        TextSpan.FromBounds(0, 0)
      );

      var diagnostic = Diagnostic.Create(RuleDiagnosticDescriptor, location, fileName);
      sourceProductionContext.ReportDiagnostic(diagnostic);
    }
  }
}
