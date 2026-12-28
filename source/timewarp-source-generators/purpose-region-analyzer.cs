#region Purpose
// Enforces the agent-context-regions convention: every source file carries a #region Purpose block.
#endregion

#region Design
// The rule is deliberately UNIVERSAL rather than "non-trivial files only": any triviality
// heuristic (member counts, line thresholds) misclassifies in both directions and pushes
// complexity into suppressions. Trivial files satisfy the rule with a one-line Purpose instead
// of an exemption, so the check needs no judgment. Generated code is excluded structurally via
// GeneratedCodeAnalysisFlags.None (auto-generated headers, *.g.cs), not by heuristic.
// A #region Design block is intentionally NOT enforced — "has decisions worth recording" cannot
// be judged mechanically; that half of the convention is the tw-agent-context-regions skill.
// Report on the first token so a leading pragma can suppress the diagnostic. Files with
// only trivia or excluded code have no active token to report.
// Placement anywhere in the file counts: position is skill guidance, not analyzer scope.
// The name is read from the directive's structured trivia (ContextRegion), so "# region Purpose"
// counts. An empty Purpose region satisfies the rule today; see Open Questions.
// The walk stops at the first Purpose region, so a compliant file costs microseconds. A file without
// Purpose makes any traversal visit the whole tree; task 055-008 compared a directive-only walk and
// found it about a quarter faster there with the same allocation, so the node walk stays
// (spikes/analyzer-hot-paths/findings.md).
#endregion

#region Open Questions
// Q1 (2026-12-15, code-review): an empty #region Purpose satisfies TWA0004, while the message
//     asks for at least one // line. Should an empty Purpose report? Tests pin the current
//     behavior until this is decided.
#endregion

namespace TimeWarp.SourceGenerators;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class PurposeRegionAnalyzer : DiagnosticAnalyzer
{
  public const string DiagnosticId = "TWA0004";

  private static readonly DiagnosticDescriptor RuleDiagnosticDescriptor =
    new
    (
      DiagnosticId,
      title: "Source file lacks a #region Purpose block",
      messageFormat: "File '{0}' has no '#region Purpose' block; add one (a single // line suffices) stating what the file is for",
      category: "Documentation",
      DiagnosticSeverity.Warning,
      isEnabledByDefault: true,
      description: "Every source file embeds agent/human context in a '#region Purpose' block. Trivial files use a one-line Purpose rather than being exempt. See the agent-context-regions skill.",
      helpLinkUri: "https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/master/documentation/developer/reference/analyzers/purpose-region-analyzer.md"
    );

  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(RuleDiagnosticDescriptor);

  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSyntaxTreeAction(AnalyzeTree);
  }

  private static void AnalyzeTree(SyntaxTreeAnalysisContext syntaxTreeAnalysisContext)
  {
    SyntaxNode rootSyntaxNode = syntaxTreeAnalysisContext.Tree.GetRoot(syntaxTreeAnalysisContext.CancellationToken);

    bool hasPurposeRegion = rootSyntaxNode
      .DescendantNodes(descendIntoTrivia: true)
      .OfType<RegionDirectiveTriviaSyntax>()
      .Any(static regionDirectiveTriviaSyntax => ContextRegion.Name(regionDirectiveTriviaSyntax) == ContextRegion.Purpose);

    if (hasPurposeRegion) return;

    SyntaxToken firstSyntaxToken = rootSyntaxNode.GetFirstToken();
    if (firstSyntaxToken.RawKind == 0) return;

    if (SourceFileOwnership.IsExternal(syntaxTreeAnalysisContext.Tree, syntaxTreeAnalysisContext.Options)) return;

    string fileName = Path.GetFileName(syntaxTreeAnalysisContext.Tree.FilePath);
    syntaxTreeAnalysisContext.ReportDiagnostic(Diagnostic.Create(RuleDiagnosticDescriptor, firstSyntaxToken.GetLocation(), fileName));
  }
}
