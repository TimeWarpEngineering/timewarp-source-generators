#region Purpose
// Reports file-level using directives that belong in the project global-usings file.
#endregion

#region Design
// DiagnosticAnalyzer (not an incremental generator) so every UsingDirectiveSyntax is visited:
// compilation-unit usings, file-scoped namespace usings, and block-namespace usings.
// Third-party GlobalUsingsAnalyzer 1.4.0 only walked CompilationUnitSyntax.Usings and missed
// TimeWarp's namespace-first file-scoped layout.
// Skip global using, using static, aliases, generated/build-output paths, the configured
// global-usings file, editorconfig excluded_files, and a syntax tree whose text starts
// with #!. That file is a runfile and cannot see a project global-usings.cs, so its
// usings stay beside its #:package lines. A file pulled in by #:include has no shebang
// and is not skipped; the consuming repo names it in excluded_files.
// Default filename is kebab global-usings.cs (configurable). On by default; a repo sets severity none to opt out.
// Build output is SourcePathMatching.IsNamingRuleOutput, shared with TW0001: obj, bin and
// artifacts/generated below the owning ProjectDir or RepositoryRoot (the whole path when no root
// is known), plus TemporaryGeneratedFile_ temps. excluded_files is a ';' list of basenames where
// "*" is the only wildcard.
// Each non-global using re-reads the options, roots and exclusions. That is deliberate: task 055-008
// measured that work at a few microseconds per using and under 1 ms per full analysis of real
// TimeWarp source (spikes/analyzer-hot-paths/findings.md), so a per-tree hoist was not worth a
// registration change. Re-measure with that spike before hoisting.
#endregion

namespace TimeWarp.SourceGenerators;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class GlobalUsingsRuleAnalyzer : DiagnosticAnalyzer
{
  public const string DiagnosticId = "TW0007";
  public const string FileNameOption = "dotnet_diagnostic.TW0007.filename";
  public const string ExcludedFilesOption = "dotnet_diagnostic.TW0007.excluded_files";
  public const string DefaultFileName = "global-usings.cs";

  private const string Category = "Usage";

  private static readonly DiagnosticDescriptor Rule = new(
    DiagnosticId,
    "File-level using should move to the global-usings file",
    "Move '{0}' to '{1}'",
    Category,
    DiagnosticSeverity.Warning,
    isEnabledByDefault: true,
    description: "File-level using directives should be moved to the project global-usings file as global using directives. Default filename is kebab-case global-usings.cs.",
    helpLinkUri: "https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/master/documentation/developer/reference/analyzers/global-usings-rule-analyzer.md"
  );

  private static readonly string[] DefaultExceptions =
  [
    "*.g.cs",
    "*.Generated.cs",
    "*.generated.cs",
    "*.designer.cs",
    "*.Designer.cs",
    "*.razor.cs",
    "*AssemblyInfo.cs",
    "*.AssemblyInfo.cs",
    "*.AssemblyAttributes.cs",
    "*.GlobalUsings.g.cs"
  ];

  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSyntaxNodeAction(AnalyzeUsingDirective, SyntaxKind.UsingDirective);
  }

  private void AnalyzeUsingDirective(SyntaxNodeAnalysisContext context)
  {
    var usingDirective = (UsingDirectiveSyntax)context.Node;

    if (IsShebangRunfile(usingDirective.SyntaxTree))
      return;

    if (usingDirective.GlobalKeyword.IsKind(SyntaxKind.GlobalKeyword))
      return;

    if (usingDirective.StaticKeyword.IsKind(SyntaxKind.StaticKeyword))
      return;

    if (usingDirective.Alias is not null)
      return;

    string filePath = usingDirective.SyntaxTree.FilePath;
    AnalyzerConfigOptionsProvider provider = context.Options.AnalyzerConfigOptionsProvider;
    SourceFileOwnership.Roots roots = SourceFileOwnership.ReadRoots(provider.GetOptions(usingDirective.SyntaxTree), provider.GlobalOptions);
    if (SourcePathMatching.IsNamingRuleOutput(filePath, roots))
      return;

    string fileName = Path.GetFileName(filePath);
    string globalUsingsFileName = GetConfiguredFileName(context);

    if (string.Equals(fileName, globalUsingsFileName, StringComparison.OrdinalIgnoreCase))
      return;

    string[] exceptions = GetConfiguredExceptions(context);
    if (SourcePathMatching.MatchesAnyFileName(fileName, exceptions))
      return;

    if (SourceFileOwnership.IsExternal(SourceFileOwnership.Normalize(filePath), roots)) return;

    string usingName = usingDirective.Name?.ToString() ?? usingDirective.ToString();
    var diagnostic = Diagnostic.Create(Rule, usingDirective.GetLocation(), usingName, globalUsingsFileName);
    context.ReportDiagnostic(diagnostic);
  }

  private static bool IsShebangRunfile(SyntaxTree syntaxTree)
  {
    SourceText sourceText = syntaxTree.GetText();
    return sourceText.Length >= 2
      && sourceText[0] == '#'
      && sourceText[1] == '!';
  }

  private static string GetConfiguredFileName(SyntaxNodeAnalysisContext context)
  {
    AnalyzerConfigOptions options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.Node.SyntaxTree);
    if (options.TryGetValue(FileNameOption, out string? configuredFileName)
        && !string.IsNullOrWhiteSpace(configuredFileName))
    {
      return configuredFileName.Trim();
    }

    return DefaultFileName;
  }

  private static string[] GetConfiguredExceptions(SyntaxNodeAnalysisContext context)
  {
    AnalyzerConfigOptions options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(context.Node.SyntaxTree);
    if (options.TryGetValue(ExcludedFilesOption, out string? configuredExceptions)
        && !string.IsNullOrEmpty(configuredExceptions))
    {
      return [.. DefaultExceptions, .. SourcePathMatching.SplitExcludedFiles(configuredExceptions)];
    }

    return DefaultExceptions;
  }
}
