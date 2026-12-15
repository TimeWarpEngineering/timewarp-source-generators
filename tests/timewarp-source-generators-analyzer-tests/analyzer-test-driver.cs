#region Purpose
// Compiles a snippet with a DiagnosticAnalyzer and returns that analyzer's diagnostics.
#endregion

#region Design
// Uses CompilationWithAnalyzers (Workspaces) so tests exercise the real DiagnosticAnalyzer
// pipeline, including AnalyzerConfigOptions. Disabled-by-default rules stay off unless the
// caller passes their ids (SpecificDiagnosticOptions Warn) or a SyntaxTreeOptionsProvider,
// which is how the compiler applies a folder .editorconfig severity section.
// Every supported id is returned, so an analyzer with two rules is not truncated to the first.
// One failure check runs before any id filter (task 055-001): an AD0001 (the analyzer threw)
// throws AnalyzerFailureException with the analyzer, file and exception text, so a "no
// diagnostics" assertion cannot pass on an analyzer that never finished. GetDiagnosticsAsync
// (TW0007) goes through the same AnalyzeTreesAsync path as AnalyzeAsync. RunGenerators throws
// the same way when a generator throws.
// Options: a Dictionary argument is the shared form, the same map globally and for every tree.
// TestAnalyzerConfig.Scoped gives a global map and per-path tree maps, as an editorconfig
// section plus the SDK global config do. Keys compare with AnalyzerConfigOptions.KeyComparer
// (case-insensitive), as Roslyn's own provider does.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class AnalyzerTestDriver
{
  /// <summary>Roslyn's id for "analyzer threw an exception".</summary>
  public const string AnalyzerFailureId = "AD0001";

  public static Task<ImmutableArray<Diagnostic>> GetDiagnosticsAsync(
    string source,
    string filePath,
    Dictionary<string, string>? analyzerConfig = null,
    bool enableTw0007 = true) =>
    GetDiagnosticsAsync(new GlobalUsingsRuleAnalyzer(), source, filePath, analyzerConfig, enableTw0007);

  /// <summary>The TW0007 entry point with a chosen analyzer, so a failing analyzer can be proven loud.</summary>
  internal static async Task<ImmutableArray<Diagnostic>> GetDiagnosticsAsync(
    DiagnosticAnalyzer analyzer,
    string source,
    string filePath,
    Dictionary<string, string>? analyzerConfig,
    bool enableTw0007)
  {
    SyntaxTree tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest), path: filePath);
    string[]? enabledIds = enableTw0007 ? [GlobalUsingsRuleAnalyzer.DiagnosticId] : null;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzeTreesAsync(
      analyzer,
      [tree],
      TestAnalyzerConfig.Shared(analyzerConfig),
      enabledIds,
      treeOptions: null);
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
    MetadataReference[]? extraReferences = null) =>
    AnalyzeScopedAsync(analyzer, sources, TestAnalyzerConfig.Shared(analyzerConfig), enabledIds, treeOptions, extraReferences);

  /// <summary>Runs the analyzer with distinct global and per-tree options.</summary>
  public static Task<ImmutableArray<Diagnostic>> AnalyzeScopedAsync(
    DiagnosticAnalyzer analyzer,
    (string Path, string Source)[] sources,
    TestAnalyzerConfig config,
    string[]? enabledIds = null,
    SyntaxTreeOptionsProvider? treeOptions = null,
    MetadataReference[]? extraReferences = null)
  {
    CSharpParseOptions parseOptions = new(LanguageVersion.Latest);
    SyntaxTree[] trees =
    [
      .. sources.Select(source => CSharpSyntaxTree.ParseText(source.Source, parseOptions, path: source.Path))
    ];

    return AnalyzeTreesAsync(analyzer, trees, config, enabledIds, treeOptions, extraReferences);
  }

  internal static ImmutableArray<MetadataReference> CoreReferences => References;

  public static GeneratorDriverRunResult RunGenerators(IIncrementalGenerator generator, string source) =>
    RunGenerators(generator, [("/src/widget.cs", source)]);

  /// <summary>Runs the generator over sources at explicit paths, with optional options.</summary>
  public static GeneratorDriverRunResult RunGenerators(
    IIncrementalGenerator generator,
    (string Path, string Source)[] sources,
    TestAnalyzerConfig? config = null)
  {
    CSharpParseOptions parseOptions = new(LanguageVersion.Latest);
    CSharpCompilation compilation = CSharpCompilation.Create(
      "GeneratorHost",
      [.. sources.Select(source => CSharpSyntaxTree.ParseText(source.Source, parseOptions, path: source.Path))],
      References,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
    );

    GeneratorDriver driver = CSharpGeneratorDriver.Create(
      [generator.AsSourceGenerator()],
      additionalTexts: [],
      parseOptions: parseOptions,
      optionsProvider: new DictionaryAnalyzerConfigOptionsProvider(config ?? TestAnalyzerConfig.Empty)
    );
    driver = driver.RunGenerators(compilation);
    GeneratorDriverRunResult result = driver.GetRunResult();
    ThrowOnGeneratorFailure(result);
    return result;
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
    AnalyzeTreesAsync(analyzer, [tree], TestAnalyzerConfig.Empty, enabledIds, treeOptions: null);

  private static async Task<ImmutableArray<Diagnostic>> AnalyzeTreesAsync(
    DiagnosticAnalyzer analyzer,
    SyntaxTree[] trees,
    TestAnalyzerConfig config,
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
      new DictionaryAnalyzerConfigOptionsProvider(config)
    );

    CompilationWithAnalyzers compilationWithAnalyzers = compilation.WithAnalyzers(
      [analyzer],
      analyzerOptions
    );

    ImmutableArray<Diagnostic> diagnostics = await compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync();
    ThrowOnAnalyzerFailure(diagnostics);

    HashSet<string> ids = new(analyzer.SupportedDiagnostics.Select(descriptor => descriptor.Id), StringComparer.Ordinal);
    return [.. diagnostics.Where(diagnostic => ids.Contains(diagnostic.Id))];
  }

  /// <summary>The one failure check: runs on the unfiltered diagnostics, before any id filter.</summary>
  private static void ThrowOnAnalyzerFailure(ImmutableArray<Diagnostic> diagnostics)
  {
    Diagnostic[] failures = [.. diagnostics.Where(diagnostic => diagnostic.Id == AnalyzerFailureId)];
    if (failures.Length == 0) return;

    string details = string.Join(
      "\n---\n",
      failures.Select(failure =>
        $"{failure}\n{failure.Descriptor.Description.ToString(CultureInfo.InvariantCulture)}"));
    throw new AnalyzerFailureException($"{AnalyzerFailureId}: the analyzer threw, so its result is not trustworthy.\n{details}");
  }

  private static void ThrowOnGeneratorFailure(GeneratorDriverRunResult result)
  {
    foreach (GeneratorRunResult run in result.Results)
    {
      if (run.Exception is null) continue;

      throw new AnalyzerFailureException(
        $"Generator '{run.Generator.GetGeneratorType().FullName}' threw, so its result is not trustworthy.\n{run.Exception}",
        run.Exception);
    }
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

/// <summary>An analyzer or generator under test threw instead of finishing.</summary>
internal sealed class AnalyzerFailureException : Exception
{
  public AnalyzerFailureException(string message) : base(message)
  {
  }

  public AnalyzerFailureException(string message, Exception innerException) : base(message, innerException)
  {
  }
}

/// <summary>Analyzer config for a test: global options, per-path tree options, and the tree fallback.</summary>
internal sealed class TestAnalyzerConfig
{
  private static readonly Dictionary<string, string> NoOptions = [];

  public static readonly TestAnalyzerConfig Empty = Shared(null);

  private TestAnalyzerConfig(
    Dictionary<string, string> global,
    Dictionary<string, Dictionary<string, string>> trees,
    Dictionary<string, string> otherTrees)
  {
    Global = global;
    Trees = trees;
    OtherTrees = otherTrees;
  }

  /// <summary>Options the provider returns as GlobalOptions.</summary>
  public Dictionary<string, string> Global { get; }

  /// <summary>Options for a tree, keyed by its exact file path.</summary>
  public Dictionary<string, Dictionary<string, string>> Trees { get; }

  /// <summary>Options for a tree whose path is not in <see cref="Trees"/>.</summary>
  public Dictionary<string, string> OtherTrees { get; }

  /// <summary>One map for the global options and every tree (the original single-scope form).</summary>
  public static TestAnalyzerConfig Shared(Dictionary<string, string>? options) =>
    new(options ?? NoOptions, new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal), options ?? NoOptions);

  /// <summary>Distinct global options and per-path tree options; an unlisted tree has no options.</summary>
  public static TestAnalyzerConfig Scoped(
    Dictionary<string, string>? global,
    Dictionary<string, Dictionary<string, string>>? trees) =>
    new(global ?? NoOptions, trees ?? new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal), NoOptions);
}

internal sealed class DictionaryAnalyzerConfigOptionsProvider : AnalyzerConfigOptionsProvider
{
  private readonly AnalyzerConfigOptions Global;
  private readonly Dictionary<string, AnalyzerConfigOptions> Trees;
  private readonly AnalyzerConfigOptions OtherTrees;

  public DictionaryAnalyzerConfigOptionsProvider(Dictionary<string, string> options)
    : this(TestAnalyzerConfig.Shared(options))
  {
  }

  public DictionaryAnalyzerConfigOptionsProvider(TestAnalyzerConfig config)
  {
    Global = new DictionaryAnalyzerConfigOptions(config.Global);
    OtherTrees = new DictionaryAnalyzerConfigOptions(config.OtherTrees);
    Trees = new Dictionary<string, AnalyzerConfigOptions>(StringComparer.Ordinal);
    foreach (KeyValuePair<string, Dictionary<string, string>> entry in config.Trees)
    {
      Trees[entry.Key] = new DictionaryAnalyzerConfigOptions(entry.Value);
    }
  }

  public override AnalyzerConfigOptions GlobalOptions => Global;

  public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) =>
    Trees.TryGetValue(tree.FilePath, out AnalyzerConfigOptions? options) ? options : OtherTrees;

  public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) =>
    Trees.TryGetValue(textFile.Path, out AnalyzerConfigOptions? options) ? options : OtherTrees;
}

internal sealed class DictionaryAnalyzerConfigOptions : AnalyzerConfigOptions
{
  private readonly Dictionary<string, string> Options;

  public DictionaryAnalyzerConfigOptions(Dictionary<string, string> options)
  {
    // Roslyn compares analyzer config keys case-insensitively; a copy keeps the caller's comparer out.
    Options = new Dictionary<string, string>(options, KeyComparer);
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
