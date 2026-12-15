#region Purpose
// Shared TWA0055 code-fix harness: apply one fix or fix-all, compile, and count base calls.
#endregion

#region Design
// Every fixed fixture is checked the same way. The source before the fix compiles. The fixed
// source equals the expected text, compiles, and is reanalyzed to show no TWA0055. Each
// reported override then holds exactly one direct base invocation of the method it
// overrides. Calls inside a lambda or local function are not counted, as in the analyzer.
// Warnings are allowed; a discarded task is a warning before the fix.
// The base invocation counter is written here and does not use OverrideCallsBaseShape, so the
// test does not trust the code it checks. Fix-all goes through the provider's own
// FixAllProvider (BatchFixer) with the diagnostics the analyzer reported.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class OverrideCallsBaseCodeFixHarness
{
  /// <summary>Checks one fixture end to end and records a failure instead of throwing.</summary>
  public static async Task AssertFixAsync(
    string name,
    string source,
    string expected,
    List<string> failures,
    bool fixAll = false)
  {
    try
    {
      Expect.Equal(0, ErrorsOf(source).Length, name + " compiles before the fix: " + string.Join("; ", ErrorsOf(source)));
      int[] reported = await ReportedOverridesAsync(source);
      string updated = fixAll ? await FixAllAsync(source) : await ApplyAsync(source);
      Expect.Equal(expected, updated, name);
      Expect.Equal(0, ErrorsOf(updated).Length, name + " compiles after the fix: " + string.Join("; ", ErrorsOf(updated)));

      int[] remaining = await ReportedOverridesAsync(updated);
      int[] withheld = fixAll ? [.. reported.Where(index => remaining.Contains(index))] : [];
      Expect.Equal(withheld.Length, remaining.Length, name + " clears TWA0055 on every fixed override.");

      int[] counts = BaseCallCounts(updated);
      foreach (int index in reported.Except(withheld))
      {
        Expect.Equal(1, counts[index], name + " leaves one base call in override " + index + ".");
      }
    }
    catch (Exception exception)
    {
      failures.Add(name + ": " + exception.Message);
    }
  }

  /// <summary>Applies the single offered action for the single TWA0055 diagnostic.</summary>
  public static async Task<string> ApplyAsync(string source)
  {
    (Document document, ImmutableArray<Diagnostic> diagnostics) = await OpenAsync(source);
    List<CodeAction> actions = await ActionsAsync(document, diagnostics.Single());
    Expect.Equal(1, actions.Count, "One base-call action.");

    ImmutableArray<CodeActionOperation> operations = await actions[0].GetOperationsAsync(CancellationToken.None);
    ApplyChangesOperation apply = operations.OfType<ApplyChangesOperation>().Single();
    SourceText text = await apply.ChangedSolution.Projects.Single().Documents.Single().GetTextAsync();
    return text.ToString();
  }

  /// <summary>Number of actions offered for each TWA0055 diagnostic, in diagnostic order.</summary>
  public static async Task<int[]> ActionCountsAsync(string source)
  {
    (Document document, ImmutableArray<Diagnostic> diagnostics) = await OpenAsync(source);
    List<int> counts = [];
    foreach (Diagnostic diagnostic in diagnostics.OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start))
    {
      counts.Add((await ActionsAsync(document, diagnostic)).Count);
    }

    return [.. counts];
  }

  /// <summary>Runs the provider's fix-all over the document.</summary>
  public static async Task<string> FixAllAsync(string source)
  {
    (Document document, ImmutableArray<Diagnostic> diagnostics) = await OpenAsync(source);
    OverrideCallsBaseCodeFixProvider provider = new();
    FixAllContext context = new(
      document,
      provider,
      FixAllScope.Document,
      OverrideCallsBaseCodeFixProvider.EquivalenceKey,
      [OverrideCallsBaseAnalyzer.DiagnosticId],
      new FixedDiagnosticProvider(diagnostics),
      CancellationToken.None);
    CodeAction? action = await provider.GetFixAllProvider().GetFixAsync(context);
    if (action is null) return source;

    ImmutableArray<CodeActionOperation> operations = await action.GetOperationsAsync(CancellationToken.None);
    ApplyChangesOperation apply = operations.OfType<ApplyChangesOperation>().Single();
    SourceText text = await apply.ChangedSolution.GetDocument(document.Id)!.GetTextAsync();
    return text.ToString();
  }

  /// <summary>Compiler errors in the source, compiled with the core references.</summary>
  public static Diagnostic[] ErrorsOf(string source)
  {
    CSharpCompilation compilation = Compile(source);
    return [.. compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)];
  }

  /// <summary>Direct base invocations of the overridden method, one entry per override in document order.</summary>
  public static int[] BaseCallCounts(string source)
  {
    CSharpCompilation compilation = Compile(source);
    SyntaxTree tree = compilation.SyntaxTrees.Single();
    SemanticModel model = compilation.GetSemanticModel(tree);
    List<int> counts = [];
    foreach (MethodDeclarationSyntax method in Overrides(tree))
    {
      IMethodSymbol? overridden = model.GetDeclaredSymbol(method)?.OverriddenMethod;
      SyntaxNode? body = method.Body is not null ? method.Body : method.ExpressionBody;
      if (overridden is null || body is null)
      {
        counts.Add(0);
        continue;
      }

      counts.Add(body
        .DescendantNodes(static node => node is not AnonymousFunctionExpressionSyntax and not LocalFunctionStatementSyntax)
        .OfType<InvocationExpressionSyntax>()
        .Count(invocation => model.GetSymbolInfo(invocation).Symbol is IMethodSymbol called
          && SymbolEqualityComparer.Default.Equals(called.OriginalDefinition, overridden.OriginalDefinition)));
    }

    return [.. counts];
  }

  private static async Task<int[]> ReportedOverridesAsync(string source)
  {
    (Document document, ImmutableArray<Diagnostic> diagnostics) = await OpenAsync(source);
    SyntaxTree tree = (await document.GetSyntaxTreeAsync())!;
    MethodDeclarationSyntax[] overrides = [.. Overrides(tree)];
    List<int> reported = [];
    foreach (Diagnostic diagnostic in diagnostics)
    {
      MethodDeclarationSyntax method = tree.GetRoot()
        .FindNode(diagnostic.Location.SourceSpan)
        .FirstAncestorOrSelf<MethodDeclarationSyntax>()!;
      reported.Add(Array.FindIndex(overrides, candidate => candidate.Span == method.Span));
    }

    return [.. reported.Order()];
  }

  private static IEnumerable<MethodDeclarationSyntax> Overrides(SyntaxTree tree) =>
    tree.GetRoot()
      .DescendantNodes()
      .OfType<MethodDeclarationSyntax>()
      .Where(static method => method.Modifiers.Any(static token => token.IsKind(SyntaxKind.OverrideKeyword)));

  private static async Task<(Document Document, ImmutableArray<Diagnostic> Diagnostics)> OpenAsync(string source)
  {
    AdhocWorkspace workspace = new();
    Project project = workspace.AddProject("App", LanguageNames.CSharp);
    Solution solution = workspace.CurrentSolution
      .WithProjectMetadataReferences(project.Id, AnalyzerTestDriver.CoreReferences)
      .WithProjectCompilationOptions(project.Id, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
      .WithProjectParseOptions(project.Id, new CSharpParseOptions(LanguageVersion.Latest));
    if (!workspace.TryApplyChanges(solution))
    {
      throw new InvalidOperationException("Could not add metadata references.");
    }

    Document document = workspace.AddDocument(project.Id, "widget.cs", SourceText.From(source));
    SyntaxTree tree = (await document.GetSyntaxTreeAsync())!;
    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeTreeAsync(
      new OverrideCallsBaseAnalyzer(),
      tree,
      [OverrideCallsBaseAnalyzer.DiagnosticId]);
    return (document, diagnostics);
  }

  private static async Task<List<CodeAction>> ActionsAsync(Document document, Diagnostic diagnostic)
  {
    List<CodeAction> actions = [];
    CodeFixContext context = new(
      document,
      diagnostic,
      (action, _) => actions.Add(action),
      CancellationToken.None);
    await new OverrideCallsBaseCodeFixProvider().RegisterCodeFixesAsync(context);
    return actions;
  }

  private static CSharpCompilation Compile(string source) =>
    CSharpCompilation.Create(
      "FixedApp",
      [CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest), path: "/src/widget.cs")],
      AnalyzerTestDriver.CoreReferences,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

  private sealed class FixedDiagnosticProvider : FixAllContext.DiagnosticProvider
  {
    private readonly ImmutableArray<Diagnostic> Diagnostics;

    public FixedDiagnosticProvider(ImmutableArray<Diagnostic> diagnostics)
    {
      Diagnostics = diagnostics;
    }

    public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken) =>
      Task.FromResult<IEnumerable<Diagnostic>>(Diagnostics);

    public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken) =>
      Task.FromResult<IEnumerable<Diagnostic>>([]);

    public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken) =>
      Task.FromResult<IEnumerable<Diagnostic>>(Diagnostics);
  }
}
