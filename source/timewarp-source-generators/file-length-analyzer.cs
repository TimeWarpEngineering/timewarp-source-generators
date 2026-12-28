#region Purpose
// TWA0038: flags a C# source file longer than the line limit (500 by default), so a class that
// has taken on several jobs is split by responsibility before it grows further.
#endregion

#region Design
// Per file, not per type: partials are separate files and need no special case.
// DefaultMaximumLines is the limit. `dotnet_diagnostic.TWA0038.max_lines` overrides it per tree.
// Generated code is skipped by GeneratedCodeAnalysisFlags.None (auto-generated header, *.g.cs,
// *.Designer.cs, *.generated.cs, and editorconfig generated_code = true).
// SourceFileOwnership also skips obj/ and goldens/ path segments when the file lacks a generated header.
// Only files the consuming repository owns are reported (task 040): SourceFileOwnership skips a tree
// under the NuGet package root, or outside both ProjectDir and RepositoryRoot when both keys are visible.
// Line count matches `wc -l`: a trailing line break does not open a counted line. The diagnostic
// anchors on the first token (as TWA0004 does) so a leading `#pragma warning disable` can suppress it.
// Id stays TWA0038 so an Architecture.Analyzers .editorconfig key still applies.
#endregion

namespace TimeWarp.SourceGenerators;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class FileLengthAnalyzer : DiagnosticAnalyzer
{
  public const string DiagnosticId = "TWA0038";

  public const int DefaultMaximumLines = 500;

  public const string MaximumLinesOptionKey = "dotnet_diagnostic.TWA0038.max_lines";

  private static readonly DiagnosticDescriptor RuleDiagnosticDescriptor =
    new
    (
      DiagnosticId,
      title: "Source file is longer than the line limit",
      messageFormat: "File '{0}' has {1} lines, over the {2}-line limit; extract a responsibility into its own type",
      category: "Maintainability",
      DiagnosticSeverity.Warning,
      isEnabledByDefault: true,
      description: "A long file is a sign that its type does more than one job. Refactor toward single responsibility by extracting named types; splitting one class across partial files is not the fix in product code.",
      helpLinkUri: "https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/master/documentation/developer/reference/analyzers/file-length-analyzer.md"
    );

  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(RuleDiagnosticDescriptor);

  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSyntaxTreeAction(AnalyzeTree);
  }

  internal static int CountLines(SourceText sourceText)
  {
    int count = sourceText.Lines.Count;
    if (count > 0 && sourceText.Lines[count - 1].Span.IsEmpty) count--;
    return count;
  }

  private static void AnalyzeTree(SyntaxTreeAnalysisContext syntaxTreeAnalysisContext)
  {
    string filePath = syntaxTreeAnalysisContext.Tree.FilePath;
    AnalyzerConfigOptionsProvider analyzerConfigOptionsProvider = syntaxTreeAnalysisContext.Options.AnalyzerConfigOptionsProvider;
    AnalyzerConfigOptions analyzerConfigOptions = analyzerConfigOptionsProvider.GetOptions(syntaxTreeAnalysisContext.Tree);

    SourcePathMatching.Roots roots = SourcePathMatching.ReadRoots(analyzerConfigOptions, analyzerConfigOptionsProvider.GlobalOptions);
    if (!SourceFileOwnership.IsOwned(filePath, roots)) return;

    int maximumLines = MaximumLines(analyzerConfigOptions);
    int lineCount = CountLines(syntaxTreeAnalysisContext.Tree.GetText(syntaxTreeAnalysisContext.CancellationToken));
    if (lineCount <= maximumLines) return;

    SyntaxToken firstSyntaxToken = syntaxTreeAnalysisContext.Tree.GetRoot(syntaxTreeAnalysisContext.CancellationToken).GetFirstToken();
    Location location = firstSyntaxToken.RawKind == 0
      ? Location.Create(syntaxTreeAnalysisContext.Tree, new TextSpan(0, 0))
      : firstSyntaxToken.GetLocation();

    string fileName = Path.GetFileName(filePath);
    syntaxTreeAnalysisContext.ReportDiagnostic(Diagnostic.Create(RuleDiagnosticDescriptor, location, fileName, lineCount, maximumLines));
  }

  private static int MaximumLines(AnalyzerConfigOptions analyzerConfigOptions) =>
    analyzerConfigOptions.TryGetValue(MaximumLinesOptionKey, out string? value)
    && int.TryParse(value?.Trim(), out int parsed)
    && parsed > 0
      ? parsed
      : DefaultMaximumLines;
}
