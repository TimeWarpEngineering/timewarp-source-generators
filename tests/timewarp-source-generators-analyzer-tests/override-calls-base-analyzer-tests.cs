#region Purpose
// TWA0055 cases: missing base calls, calls that count, and the two exemptions.
#endregion

#region Design
// One table, one row per shape from task 050. The rows live in
// OverrideCallsBaseAnalyzerShapes and OverrideCallsBaseAnalyzerChainShapes. A
// referenced-assembly row emits a library so the base body is not in the compilation. The
// attribute stub is matched by its exact simple name because CompilationWithAnalyzers does
// not run the marker generator.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class OverrideCallsBaseAnalyzerTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("descriptor is warning and on by default", Descriptor_Should_BeWarningEnabledByDefault),
    ("shapes match the table", Shapes_Should_MatchTheTable)
  ];

  public static Task Descriptor_Should_BeWarningEnabledByDefault()
  {
    DiagnosticDescriptor descriptor = new OverrideCallsBaseAnalyzer().SupportedDiagnostics.Single();
    Expect.Equal(OverrideCallsBaseAnalyzer.DiagnosticId, descriptor.Id, "Id stays TWA0055.");
    Expect.True(descriptor.IsEnabledByDefault, "TWA0055 ships on.");
    Expect.Equal(DiagnosticSeverity.Warning, descriptor.DefaultSeverity, "Default severity is warning.");
    Expect.Equal("Usage", descriptor.Category, "Category is Usage.");
    return Task.CompletedTask;
  }

  public static async Task Shapes_Should_MatchTheTable()
  {
    List<string> failures = [];
    foreach (OverrideCallsBaseAnalyzerShapes.Shape shape in
      OverrideCallsBaseAnalyzerShapes.All.Concat(OverrideCallsBaseAnalyzerChainShapes.All))
    {
      try
      {
        await AssertShapeAsync(shape);
      }
      catch (Exception exception)
      {
        failures.Add(shape.Name + ": " + exception.Message);
      }
    }

    if (failures.Count > 0)
    {
      throw new InvalidOperationException(string.Join("\n", failures));
    }
  }

  private static async Task AssertShapeAsync(OverrideCallsBaseAnalyzerShapes.Shape shape)
  {
    MetadataReference[]? references = shape.ReferencedBase ? [OverrideCallsBaseAnalyzerShapes.BaseLibrary] : null;
    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new OverrideCallsBaseAnalyzer(),
      [("/src/omits-base-call-attribute.cs", OverrideCallsBaseAnalyzerShapes.AttributeStub), (shape.Path, shape.Source)],
      analyzerConfig: shape.Config,
      allowCompileErrors: shape.AllowCompileErrors,
      extraReferences: references);

    Diagnostic[] reported = [.. diagnostics.Where(diagnostic => diagnostic.Location.SourceTree?.FilePath == shape.Path)];
    if (shape.Reported.Length == 0)
    {
      Expect.Equal(0, reported.Length, shape.Name + " reports nothing.");
      return;
    }

    Expect.Equal(shape.Reported.Length, reported.Length, shape.Name + " report count.");
    HashSet<string> names = [];
    foreach (Diagnostic diagnostic in reported)
    {
      TextSpan span = diagnostic.Location.SourceSpan;
      string identifier = shape.Source.Substring(span.Start, span.Length);
      names.Add(identifier);
      Expect.Contains(identifier, diagnostic.GetMessage(), shape.Name + " names the method.");
      Expect.Contains(shape.BaseType, diagnostic.GetMessage(), shape.Name + " names the base type.");
    }

    foreach (string expected in shape.Reported)
    {
      Expect.True(names.Contains(expected), shape.Name + " reports " + expected + ".");
    }
  }
}
