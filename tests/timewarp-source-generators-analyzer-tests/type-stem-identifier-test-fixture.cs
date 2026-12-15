#region Purpose
// Shared TWA0023 harness: attribute stub, enablement, and snippet location.
#endregion

#region Design
// TypeStemIdentifierAttribute stays in TimeWarp.Architecture.Attributes. The stub is matched by
// simple name. Locate maps one snippet to the identifier span the diagnostic must occupy.
// A second occurrence of that snippet throws. Flag refuses a second match of the same span.
// FlagFiles is the multi-file form: each flag names its file, and the count covers every file.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class TypeStemIdentifierTestFixture
{
  internal const string AttributeStub =
    """
    namespace TimeWarp.Architecture.Attributes
    {
      [System.AttributeUsage(
        System.AttributeTargets.Field | System.AttributeTargets.Property | System.AttributeTargets.Parameter,
        AllowMultiple = false,
        Inherited = false)]
      public sealed class TypeStemIdentifierAttribute : System.Attribute
      {
        public string Reason { get; }
        public TypeStemIdentifierAttribute(string reason) => Reason = reason;
      }
    }
    """;

  internal const string FeaturePath = "Feature.cs";
  internal static readonly string[] Enabled = [TypeStemIdentifierAnalyzer.DiagnosticId];
  internal static async Task Clean(string source)
  {
    ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(source);
    Expect.Equal(0, diagnostics.Length, "Expected no TWA0023.");
  }

  internal static async Task CleanBound(string source)
  {
    CSharpCompilation csharpCompilation = CSharpCompilation.Create(
      "BindCheck",
      [CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest))],
      AnalyzerTestDriver.CoreReferences,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
    );
    string[] errors =
    [
      .. csharpCompilation
        .GetDiagnostics()
        .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
        .Select(diagnostic => diagnostic.GetMessage())
    ];
    Expect.Equal(0, errors.Length, "Snippet must bind: " + string.Join("; ", errors));
    await Clean(source);
  }

  internal static Task Flag(string source, params (string Snippet, string Identifier, string Stem)[] flags) =>
    FlagFiles(
      [(FeaturePath, source)],
      [.. flags.Select(flag => (FeaturePath, flag.Snippet, flag.Identifier, flag.Stem))]
    );

  internal static async Task FlagFiles(
    (string Path, string Source)[] files,
    params (string Path, string Snippet, string Identifier, string Stem)[] flags)
  {
    ImmutableArray<Diagnostic> diagnostics = await AnalyzeFilesAsync(files);
    Expect.Equal(flags.Length, diagnostics.Length, "TWA0023 flag count.");
    HashSet<(string Path, int Line, int Start, int End)> matchedSpans = [];
    foreach ((string path, string snippet, string identifier, string stem) in flags)
    {
      string source = files.Single(file => file.Path == path).Source;
      (int line, int start, int end) = Locate(source, snippet, identifier);
      Diagnostic diagnostic = Expect.Require(
        [.. diagnostics.Where(candidate => candidate.Location.SourceTree?.FilePath == path)],
        line,
        start,
        end,
        $"'{identifier}'",
        $"TWA0023 on {identifier} in {path}."
      );
      if (!matchedSpans.Add((path, line, start, end)))
      {
        throw new InvalidOperationException(
          $"TWA0023 on {identifier} already matched {path} {line}:{start}-{end}."
        );
      }

      Expect.Contains($"'{stem}'", diagnostic.GetMessage(), $"Stem for {identifier} is {stem}.");
    }
  }

  internal static Task<ImmutableArray<Diagnostic>> AnalyzeAsync(string source) =>
    AnalyzeFilesAsync([(FeaturePath, source)]);

  internal static Task<ImmutableArray<Diagnostic>> AnalyzeFilesAsync((string Path, string Source)[] files) =>
    AnalyzerTestDriver.AnalyzeAsync(
      new TypeStemIdentifierAnalyzer(),
      [("TypeStemIdentifierAttribute.cs", AttributeStub), .. files],
      enabledIds: Enabled
    );

  internal static (int Line, int Start, int End) Locate(string source, string snippet, string identifier)
  {
    int index = source.IndexOf(snippet, StringComparison.Ordinal);
    if (index < 0)
    {
      throw new InvalidOperationException($"Snippet not found: {snippet}");
    }

    int later = source.IndexOf(snippet, index + 1, StringComparison.Ordinal);
    if (later >= 0)
    {
      throw new InvalidOperationException($"Snippet is not unique: {snippet}");
    }

    int idOffset = snippet.LastIndexOf(identifier, StringComparison.Ordinal);
    if (idOffset < 0)
    {
      throw new InvalidOperationException($"Identifier '{identifier}' is not in '{snippet}'.");
    }

    int absolute = index + idOffset;
    int line = 1;
    int column = 1;
    for (int cursor = 0; cursor < absolute; cursor++)
    {
      if (source[cursor] == '\n')
      {
        line++;
        column = 1;
      }
      else
      {
        column++;
      }
    }

    return (line, column, column + identifier.Length);
  }
}
