#region Purpose
// Compiles a snippet with a DiagnosticAnalyzer and returns that analyzer's diagnostics.
#endregion

#region Design
// Uses CompilationWithAnalyzers (Workspaces) so tests exercise the real DiagnosticAnalyzer
// pipeline, including AnalyzerConfigOptions. Disabled-by-default rules stay off unless the
// caller passes their ids (SpecificDiagnosticOptions Warn) or a SyntaxTreeOptionsProvider,
// which is how the compiler applies a folder .editorconfig severity section.
// Every supported id is returned, so an analyzer with two rules is not truncated to the first.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class AnalyzerTestDriver
{
  public static async Task<ImmutableArray<Diagnostic>> GetDiagnosticsAsync(
    string source,
    string filePath,
    Dictionary<string, string>? analyzerConfig = null,
    bool enableTw0007 = true)
  {
    SyntaxTree tree = CSharpSyntaxTree.ParseText(
      source,
      new CSharpParseOptions(LanguageVersion.Latest),
      path: filePath
    );

    ImmutableDictionary<string, ReportDiagnostic> specificOptions = enableTw0007
      ? ImmutableDictionary<string, ReportDiagnostic>.Empty.Add(
          GlobalUsingsRuleAnalyzer.DiagnosticId,
          ReportDiagnostic.Warn
        )
      : ImmutableDictionary<string, ReportDiagnostic>.Empty;

    CSharpCompilation compilation = CSharpCompilation.Create(
      "AnalyzerTest",
      [tree],
      [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        .WithSpecificDiagnosticOptions(specificOptions)
    );

    AnalyzerOptions analyzerOptions = new(
      ImmutableArray<AdditionalText>.Empty,
      new DictionaryAnalyzerConfigOptionsProvider(analyzerConfig ?? [])
    );

    CompilationWithAnalyzers compilationWithAnalyzers = compilation.WithAnalyzers(
      [new GlobalUsingsRuleAnalyzer()],
      analyzerOptions
    );

    ImmutableArray<Diagnostic> diagnostics = await compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync();
    return [.. diagnostics.Where(d => d.Id == GlobalUsingsRuleAnalyzer.DiagnosticId)];
  }

  public static Task<ImmutableArray<Diagnostic>> AnalyzeAsync(
    DiagnosticAnalyzer analyzer,
    string source,
    string filePath,
    Dictionary<string, string>? analyzerConfig = null,
    string[]? enabledIds = null)
  {
    return AnalyzeAsync(analyzer, [(filePath, source)], analyzerConfig, enabledIds);
  }

  public static Task<ImmutableArray<Diagnostic>> AnalyzeAsync(
    DiagnosticAnalyzer analyzer,
    (string Path, string Source)[] sources,
    Dictionary<string, string>? analyzerConfig = null,
    string[]? enabledIds = null,
    SyntaxTreeOptionsProvider? treeOptions = null,
    MetadataReference[]? extraReferences = null)
  {
    CSharpParseOptions parseOptions = new(LanguageVersion.Latest);
    SyntaxTree[] trees =
    [
      .. sources.Select(source => CSharpSyntaxTree.ParseText(source.Source, parseOptions, path: source.Path))
    ];

    return AnalyzeTreesAsync(analyzer, trees, analyzerConfig, enabledIds, treeOptions, extraReferences);
  }

  internal static ImmutableArray<MetadataReference> CoreReferences => References;

  public static GeneratorDriverRunResult RunGenerators(IIncrementalGenerator generator, string source)
  {
    CSharpParseOptions parseOptions = new(LanguageVersion.Latest);
    CSharpCompilation compilation = CSharpCompilation.Create(
      "GeneratorHost",
      [CSharpSyntaxTree.ParseText(source, parseOptions, path: "/src/widget.cs")],
      References,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
    );

    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);
    driver = driver.RunGenerators(compilation);
    return driver.GetRunResult();
  }

  public static MetadataReference EmitLibrary(string assemblyName, string source)
  {
    CSharpCompilation compilation = CSharpCompilation.Create(
      assemblyName,
      [CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest))],
      References,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
    );

    using MemoryStream stream = new();
    EmitResult emit = compilation.Emit(stream);
    if (!emit.Success)
    {
      throw new InvalidOperationException(string.Join("\n", emit.Diagnostics));
    }

    return MetadataReference.CreateFromImage(stream.ToArray());
  }

  public static Task<ImmutableArray<Diagnostic>> AnalyzeTreeAsync(
    DiagnosticAnalyzer analyzer,
    SyntaxTree tree,
    string[] enabledIds) =>
    AnalyzeTreesAsync(analyzer, [tree], analyzerConfig: null, enabledIds, treeOptions: null);

  private static async Task<ImmutableArray<Diagnostic>> AnalyzeTreesAsync(
    DiagnosticAnalyzer analyzer,
    SyntaxTree[] trees,
    Dictionary<string, string>? analyzerConfig,
    string[]? enabledIds,
    SyntaxTreeOptionsProvider? treeOptions,
    MetadataReference[]? extraReferences = null)
  {
    ImmutableDictionary<string, ReportDiagnostic> specificOptions =
      ImmutableDictionary<string, ReportDiagnostic>.Empty;
    if (enabledIds is not null)
    {
      foreach (string id in enabledIds)
      {
        specificOptions = specificOptions.Add(id, ReportDiagnostic.Warn);
      }
    }

    CSharpCompilationOptions compilationOptions = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
      .WithSpecificDiagnosticOptions(specificOptions);
    if (treeOptions is not null)
    {
      compilationOptions = compilationOptions.WithSyntaxTreeOptionsProvider(treeOptions);
    }

    ImmutableArray<MetadataReference> references = extraReferences is null
      ? References
      : References.AddRange(extraReferences);

    CSharpCompilation compilation = CSharpCompilation.Create(
      "AnalyzerTest",
      trees,
      references,
      compilationOptions
    );

    AnalyzerOptions analyzerOptions = new(
      ImmutableArray<AdditionalText>.Empty,
      new DictionaryAnalyzerConfigOptionsProvider(analyzerConfig ?? [])
    );

    CompilationWithAnalyzers compilationWithAnalyzers = compilation.WithAnalyzers(
      [analyzer],
      analyzerOptions
    );

    HashSet<string> ids = new(analyzer.SupportedDiagnostics.Select(descriptor => descriptor.Id), StringComparer.Ordinal);
    ImmutableArray<Diagnostic> diagnostics = await compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync();
    return [.. diagnostics.Where(diagnostic => ids.Contains(diagnostic.Id))];
  }

  private static readonly ImmutableArray<MetadataReference> References = CreateReferences();

  private static ImmutableArray<MetadataReference> CreateReferences()
  {
    string[] locations =
    [
      typeof(object).Assembly.Location,
      typeof(Console).Assembly.Location,
      typeof(Enumerable).Assembly.Location,
      typeof(HttpClient).Assembly.Location,
      typeof(HttpStatusCode).Assembly.Location,
      typeof(List<>).Assembly.Location,
      typeof(Attribute).Assembly.Location,
      typeof(Task).Assembly.Location
    ];

    return
    [
      .. locations
        .Distinct(StringComparer.Ordinal)
        .Select(location => MetadataReference.CreateFromFile(location))
    ];
  }
}

internal sealed class DictionaryAnalyzerConfigOptionsProvider : AnalyzerConfigOptionsProvider
{
  private readonly AnalyzerConfigOptions Options;

  public DictionaryAnalyzerConfigOptionsProvider(Dictionary<string, string> options)
  {
    Options = new DictionaryAnalyzerConfigOptions(options);
  }

  public override AnalyzerConfigOptions GlobalOptions => Options;

  public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => Options;

  public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => Options;
}

internal sealed class DictionaryAnalyzerConfigOptions : AnalyzerConfigOptions
{
  private readonly Dictionary<string, string> Options;

  public DictionaryAnalyzerConfigOptions(Dictionary<string, string> options)
  {
    Options = options;
  }

  public override bool TryGetValue(string key, out string value)
  {
    if (Options.TryGetValue(key, out string? found) && found is not null)
    {
      value = found;
      return true;
    }

    value = null!;
    return false;
  }
}
