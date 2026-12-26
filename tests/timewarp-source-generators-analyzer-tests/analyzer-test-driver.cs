#region Purpose
// Compiles a snippet with a DiagnosticAnalyzer and returns that analyzer's diagnostics.
#endregion

#region Design
// Uses CompilationWithAnalyzers (Workspaces) so tests exercise the real DiagnosticAnalyzer
// pipeline with rule defaults or a folder-specific SyntaxTreeOptionsProvider.
// Every supported id is returned, so an analyzer with two rules is not truncated to the first.
// Check analyzer and generator failures before trusting results. Require snippets to compile
// unless a case explicitly exercises malformed source. Generators can supply missing types.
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

  public static Dictionary<string, string> ParseEditorConfigOption(string key, string value)
  {
    AnalyzerConfig config = AnalyzerConfig.Parse($"[*.cs]\n{key} = {value}", "/src/.editorconfig");
    AnalyzerConfigSet set = AnalyzerConfigSet.Create(ImmutableArray.Create(config));
    return new(set.GetOptionsForSourcePath("/src/widget.cs").AnalyzerOptions, AnalyzerConfigOptions.KeyComparer);
  }

  public static Task<ImmutableArray<Diagnostic>> AnalyzeAsync(
    DiagnosticAnalyzer analyzer,
    string source,
    string filePath,
    Dictionary<string, string>? analyzerConfig = null,
    bool allowCompileErrors = false)
  {
    return AnalyzeAsync(analyzer, [(filePath, source)], analyzerConfig, allowCompileErrors);
  }

  public static Task<ImmutableArray<Diagnostic>> AnalyzeAsync(
    DiagnosticAnalyzer analyzer,
    (string Path, string Source)[] sources,
    Dictionary<string, string>? analyzerConfig = null,
    bool allowCompileErrors = false,
    SyntaxTreeOptionsProvider? treeOptions = null,
    MetadataReference[]? extraReferences = null) =>
    AnalyzeScopedAsync(analyzer, sources, TestAnalyzerConfig.Shared(analyzerConfig), allowCompileErrors, treeOptions, extraReferences);

  /// <summary>Runs the analyzer with distinct global and per-tree options.</summary>
  public static Task<ImmutableArray<Diagnostic>> AnalyzeScopedAsync(
    DiagnosticAnalyzer analyzer,
    (string Path, string Source)[] sources,
    TestAnalyzerConfig config,
    bool allowCompileErrors = false,
    SyntaxTreeOptionsProvider? treeOptions = null,
    MetadataReference[]? extraReferences = null)
  {
    CSharpParseOptions parseOptions = new(LanguageVersion.Latest);
    if (sources.Length == 1 && sources[0].Source.StartsWith("#!", StringComparison.Ordinal))
    {
      parseOptions = parseOptions.WithFeatures([new("FileBasedProgram", "true")]);
    }

    SyntaxTree[] trees =
    [
      .. sources.Select(source => CSharpSyntaxTree.ParseText(source.Source, parseOptions, path: source.Path))
    ];

    return AnalyzeTreesAsync(analyzer, trees, config, allowCompileErrors, treeOptions, extraReferences);
  }

  internal static ImmutableArray<MetadataReference> CoreReferences => References;

  public static GeneratorDriverRunResult RunGenerators(IIncrementalGenerator generator, string source, bool allowCompileErrors = false) =>
    RunGenerators(generator, [("/src/widget.cs", source)], allowCompileErrors: allowCompileErrors);

  /// <summary>Runs the generator over sources at explicit paths, with optional options.</summary>
  public static GeneratorDriverRunResult RunGenerators(
    IIncrementalGenerator generator,
    (string Path, string Source)[] sources,
    TestAnalyzerConfig? config = null,
    bool allowCompileErrors = false)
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
    driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation output, out _);
    GeneratorDriverRunResult result = driver.GetRunResult();
    ThrowOnGeneratorFailure(result);
    if (!allowCompileErrors) ThrowOnCompileErrors(output);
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
    bool allowCompileErrors = false) =>
    AnalyzeTreesAsync(analyzer, [tree], TestAnalyzerConfig.Empty, allowCompileErrors, treeOptions: null);

  private static async Task<ImmutableArray<Diagnostic>> AnalyzeTreesAsync(
    DiagnosticAnalyzer analyzer,
    SyntaxTree[] trees,
    TestAnalyzerConfig config,
    bool allowCompileErrors,
    SyntaxTreeOptionsProvider? treeOptions,
    MetadataReference[]? extraReferences = null)
  {
    CSharpCompilationOptions compilationOptions = new(OutputKind.DynamicallyLinkedLibrary);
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
    if (!allowCompileErrors) ThrowOnCompileErrors(compilation);

    HashSet<string> ids = new(analyzer.SupportedDiagnostics.Select(descriptor => descriptor.Id), StringComparer.Ordinal);
    return [.. diagnostics.Where(diagnostic => ids.Contains(diagnostic.Id))];
  }

  private static void ThrowOnCompileErrors(Compilation compilation)
  {
    Diagnostic[] errors = [.. compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)];
    if (errors.Length > 0)
    {
      throw new InvalidOperationException("Snippet failed to compile:\n" + string.Join("\n", errors));
    }
  }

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
      System.Reflection.Assembly.Load("System.Runtime").Location,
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
