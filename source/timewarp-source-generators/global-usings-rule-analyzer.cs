#region Purpose
// Reports file-level using directives that belong in the project global-usings file.
#endregion

#region Design
// DiagnosticAnalyzer (not an incremental generator) so every UsingDirectiveSyntax is visited:
// compilation-unit usings, file-scoped namespace usings, and block-namespace usings.
// Third-party GlobalUsingsAnalyzer 1.4.0 only walked CompilationUnitSyntax.Usings and missed
// TimeWarp's namespace-first file-scoped layout.
// Skip global using, using static, aliases, generated/build-output paths, the configured
// global-usings file, and a syntax tree whose text starts
// with #!. That file is a runfile and cannot see a project global-usings.cs, so its
// usings stay beside its #:package lines. A file pulled in by #:include has no shebang
// and is not skipped; the consumer can disable TW0007 in a section for that file.
// Default filename is kebab global-usings.cs (configurable). On by default; a repo sets severity none to opt out.
// Build output is SourcePathMatching.IsNamingRuleOutput, shared with TW0001: obj, bin and
// artifacts/generated below the owning ProjectDir or RepositoryRoot (the whole path when no root
// is known), plus TemporaryGeneratedFile_ temps. Razor code-behind follows the same using rules as other source.
// Each non-global using re-reads the options, roots and exclusions. That is deliberate: task 055-008
// measured that work at a few microseconds per using and under 1 ms per full analysis of real
// TimeWarp source (spikes/analyzer-hot-paths/findings.md), so a per-tree hoist was not worth a
// registration change. Re-measure before hoisting.
#endregion

namespace TimeWarp.SourceGenerators;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class GlobalUsingsRuleAnalyzer : DiagnosticAnalyzer
{
  public const string DiagnosticId = "TW0007";
  public const string FileNameOption = "dotnet_diagnostic.TW0007.filename";
  public const string DefaultFileName = "global-usings.cs";

  private const string Category = "Usage";

  private static readonly DiagnosticDescriptor RuleDiagnosticDescriptor = new(
    DiagnosticId,
    "File-level using should move to the global-usings file",
    "Move '{0}' to '{1}'",
    Category,
    DiagnosticSeverity.Warning,
    isEnabledByDefault: true,
    description: "File-level using directives should be moved to the project global-usings file as global using directives. Default filename is kebab-case global-usings.cs.",
    helpLinkUri: "https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/master/documentation/developer/reference/analyzers/global-usings-rule-analyzer.md"
  );

  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [RuleDiagnosticDescriptor];

  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSyntaxNodeAction(AnalyzeUsingDirective, SyntaxKind.UsingDirective);
  }

  private void AnalyzeUsingDirective(SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    var usingDirectiveSyntax = (UsingDirectiveSyntax)syntaxNodeAnalysisContext.Node;

    if (IsShebangRunfile(usingDirectiveSyntax.SyntaxTree))
      return;

    if (usingDirectiveSyntax.GlobalKeyword.IsKind(SyntaxKind.GlobalKeyword))
      return;

    if (usingDirectiveSyntax.StaticKeyword.IsKind(SyntaxKind.StaticKeyword))
      return;

    if (usingDirectiveSyntax.Alias is not null)
      return;

    string filePath = usingDirectiveSyntax.SyntaxTree.FilePath;
    AnalyzerConfigOptionsProvider analyzerConfigOptionsProvider = syntaxNodeAnalysisContext.Options.AnalyzerConfigOptionsProvider;
    SourcePathMatching.Roots roots = SourcePathMatching.ReadRoots(analyzerConfigOptionsProvider.GetOptions(usingDirectiveSyntax.SyntaxTree), analyzerConfigOptionsProvider.GlobalOptions);
    if (SourcePathMatching.IsNamingRuleOutput(filePath, roots))
      return;

    string fileName = Path.GetFileName(filePath);
    string globalUsingsFileName = GetConfiguredFileName(syntaxNodeAnalysisContext);

    if (string.Equals(fileName, globalUsingsFileName, StringComparison.OrdinalIgnoreCase))
      return;

    if (SourcePathMatching.IsDefaultException(fileName, skipRazor: false))
      return;

    if (SourceFileOwnership.IsExternal(SourcePathMatching.Normalize(filePath), roots)) return;

    string usingName = usingDirectiveSyntax.Name?.ToString() ?? usingDirectiveSyntax.ToString();
    var diagnostic = Diagnostic.Create(RuleDiagnosticDescriptor, usingDirectiveSyntax.GetLocation(), usingName, globalUsingsFileName);
    syntaxNodeAnalysisContext.ReportDiagnostic(diagnostic);
  }

  private static bool IsShebangRunfile(SyntaxTree syntaxTree)
  {
    SourceText sourceText = syntaxTree.GetText();
    return sourceText.Length >= 2
      && sourceText[0] == '#'
      && sourceText[1] == '!';
  }

  private static string GetConfiguredFileName(SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    AnalyzerConfigOptions analyzerConfigOptions = syntaxNodeAnalysisContext.Options.AnalyzerConfigOptionsProvider.GetOptions(syntaxNodeAnalysisContext.Node.SyntaxTree);
    if (analyzerConfigOptions.TryGetValue(FileNameOption, out string? configuredFileName)
        && !string.IsNullOrWhiteSpace(configuredFileName))
    {
      return configuredFileName.Trim();
    }

    return DefaultFileName;
  }
}
