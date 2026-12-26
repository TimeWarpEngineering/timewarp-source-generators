#region Purpose
// TW0001: a C# file name is kebab-case (multi-dot partial names allowed when every segment is).
#endregion

#region Design
// An incremental generator that only reports, one pass per syntax tree.
// Skips: build and toolchain output (SourcePathMatching.IsNamingRuleOutput: obj, bin and
// artifacts/generated below the owning ProjectDir or RepositoryRoot, or the whole path when no
// root is known, plus TemporaryGeneratedFile_ temps), DefaultExceptions, and the ';'-separated
// dotnet_diagnostic.TW0001.excluded_files basenames, matched by SourcePathMatching where "*" is
// the only wildcard.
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

  private static readonly DiagnosticDescriptor Rule = new(
    DiagnosticId,
    "File name should use kebab-case",
    "File '{0}' should use kebab-case naming convention (e.g., 'my-file.cs' or 'my-type.my-partial.cs')",
    Category,
    DiagnosticSeverity.Info,
    isEnabledByDefault: true,
    description: "C# file names should use kebab-case format with hyphens separating words, all lowercase. Multi-dot basenames are allowed when every segment is kebab-case (e.g., 'my-type.my-partial.cs').",
    helpLinkUri: "https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/master/documentation/developer/reference/analyzers/file-name-rule-analyzer.md"
  );

  // Regex: single- or multi-dot basenames where every segment is kebab-case, then .cs
  private static readonly Regex KebabCasePattern = new(
    @"^[a-z][a-z0-9]*(?:-[a-z0-9]+)*(?:\.[a-z][a-z0-9]*(?:-[a-z0-9]+)*)*\.cs$",
    RegexOptions.Compiled);

  // Default exception patterns
  private static readonly string[] DefaultExceptions =
  [
    "*.g.cs",
    "*.Generated.cs",
    "*.generated.cs",
    "*.designer.cs",
    "*.Designer.cs",
    "*.razor.cs",  // Razor component code-behind files must match their .razor file names
    "Directory.Build.props",
    "Directory.Build.targets",
    "Directory.Packages.props",
    "*AssemblyInfo.cs",
    "*.AssemblyInfo.cs",
    "*.AssemblyAttributes.cs",
    "*.GlobalUsings.g.cs",
    "AnalyzerReleases.Shipped.md",
    "AnalyzerReleases.Unshipped.md"
  ];

  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    // Create a value provider that provides all syntax trees with config options
    IncrementalValuesProvider<(SyntaxTree tree, AnalyzerConfigOptionsProvider configOptions)> syntaxTreesWithConfig = context.CompilationProvider
      .Combine(context.AnalyzerConfigOptionsProvider)
      .SelectMany((source, _) =>
      {
        (Compilation compilation, AnalyzerConfigOptionsProvider configOptions) = source;
        return compilation.SyntaxTrees.Select(tree => (tree, configOptions));
      });

    // Register diagnostics for each syntax tree
    context.RegisterSourceOutput(syntaxTreesWithConfig, (spc, source) =>
    {
      (SyntaxTree tree, AnalyzerConfigOptionsProvider configOptions) = source;
      AnalyzeFileNaming(spc, tree, configOptions);
    });
  }

  private void AnalyzeFileNaming(SourceProductionContext context, SyntaxTree tree, AnalyzerConfigOptionsProvider configOptions)
  {
    string filePath = tree.FilePath;

    // Skip if file path is empty or null
    if (string.IsNullOrEmpty(filePath))
      return;

    AnalyzerConfigOptions options = configOptions.GetOptions(tree);

    // Skip build intermediates and toolchain output (gRPC stubs, SDK attributes, etc.).
    // Those basenames are not authored product paths and must not block TW0001 enablement.
    SourceFileOwnership.Roots roots = SourceFileOwnership.ReadRoots(options, configOptions.GlobalOptions);
    if (SourcePathMatching.IsNamingRuleOutput(filePath, roots))
      return;

    string fileName = Path.GetFileName(filePath);

    // Skip if not a C# file
    if (!fileName.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
      return;

    // Get configured exceptions
    string[] exceptions = GetConfiguredExceptions(options);

    // Check if file matches any exception pattern
    if (SourcePathMatching.MatchesAnyFileName(fileName, exceptions))
      return;

    // Check if file name follows kebab-case pattern
    if (!KebabCasePattern.IsMatch(fileName))
    {
      if (SourceFileOwnership.IsExternal(SourceFileOwnership.Normalize(filePath), roots)) return;

      var location = Location.Create(
        tree,
        TextSpan.FromBounds(0, 0)
      );

      var diagnostic = Diagnostic.Create(Rule, location, fileName);
      context.ReportDiagnostic(diagnostic);
    }
  }

  private static string[] GetConfiguredExceptions(AnalyzerConfigOptions options)
  {
    // Try to get configured exceptions from .editorconfig; ';' is the only separator.
    if (options.TryGetValue(
      "dotnet_diagnostic.TW0001.excluded_files",
      out string? configuredExceptions) && !string.IsNullOrEmpty(configuredExceptions))
    {
      // Merge defaults with configured exceptions
      return [.. DefaultExceptions, .. SourcePathMatching.SplitExcludedFiles(configuredExceptions)];
    }

    // Return default exceptions if not configured
    return DefaultExceptions;
  }
}
