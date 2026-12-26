#region Purpose
// Runs OptOutAttributeGenerator and checks both markers it emits.
#endregion

#region Design
// The analyzer table uses a public stub because CompilationWithAnalyzers does not run
// this generator. This file runs the generator, then the analyzer, with no stub. A second
// compilation references the first through InternalsVisibleTo. Embedded hides the marker
// so the two copies do not report CS0436. The same pair without Embedded does.
// The marker also compiles beside consumer namespaces TimeWarp.System,
// TimeWarp.SourceGenerators.System, and TimeWarp.SourceGenerators.Microsoft, which would
// capture an unqualified System or Microsoft name. The same marker with global:: removed
// fails there, so the check proves the qualification is what keeps it compiling.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class OptOutAttributeGeneratorTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("type stem marker covers fields, properties and parameters", Generator_Should_ExemptTypeStemIdentifiers),
    ("marker generator exempts without a stub", Generator_Should_ExemptWithoutAStub),
    ("marker compiles beside shadow System and Microsoft namespaces", Generator_Should_CompileBesideShadowNamespaces)
  ];

  private const string ShadowNamespaces =
    """
    namespace TimeWarp.System
    {
      public class Marker
      {
      }
    }

    namespace TimeWarp.SourceGenerators.System
    {
      public class Marker
      {
      }
    }

    namespace TimeWarp.SourceGenerators.Microsoft
    {
      public class Marker
      {
      }
    }
    """;

  private const string Reasoned =
    """
    namespace Sample;

    public class BaseWidget
    {
      public virtual void Save()
      {
      }
    }

    public class Widget : BaseWidget
    {
      [TimeWarp.SourceGenerators.OmitsBaseCall("base stays empty")]
      public override void Save()
      {
      }
    }
    """;

  private const string EmptyReason =
    """
    namespace Sample;

    public class BaseWidget
    {
      public virtual void Save()
      {
      }
    }

    public class Widget : BaseWidget
    {
      [TimeWarp.SourceGenerators.OmitsBaseCall("")]
      public override void Save()
      {
      }
    }
    """;

  private const string NoMarker =
    """
    namespace Sample;

    public class BaseWidget
    {
      public virtual void Save()
      {
      }
    }

    public class Widget : BaseWidget
    {
      public override void Save()
      {
      }
    }
    """;

  public static async Task Generator_Should_ExemptTypeStemIdentifiers()
  {
    const string user =
      """
      using TimeWarp.SourceGenerators;

      public class Widget
      {
        [TypeStemIdentifier("wire name")]
        public Widget Parent;

        [TypeStemIdentifier("wire name")]
        public Widget Child { get; set; }

        public void Save([TypeStemIdentifier("wire name")] Widget item) { }

        [TypeStemIdentifier("   ")]
        public Widget MissingReason;
      }
      """;

    GeneratorDriverRunResult result = AnalyzerTestDriver.RunGenerators(new OptOutAttributeGenerator(), user);
    var generated = result.Results.Single().GeneratedSources
      .Select(source => (source.HintName, source.SourceText.ToString()));
    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new TypeStemIdentifierAnalyzer(),
      [("Widget.cs", user), .. generated]);
    Expect.Contains("MissingReason", diagnostics.Single().GetMessage(), "Only the blank reason still reports.");

    const string legacy =
      """
      using TimeWarp.Architecture.Attributes;
      public class Legacy
      {
        [TypeStemIdentifier("wire name")]
        public Legacy Parent;
      }
      """;
    diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new TypeStemIdentifierAnalyzer(),
      [("Legacy.cs", legacy), ("Attribute.cs", TypeStemIdentifierTestFixture.AttributeStub), .. generated]);
    Expect.Equal(0, diagnostics.Length, "An existing consumer marker still works beside the generated marker.");
  }

  public static async Task Generator_Should_ExemptWithoutAStub()
  {
    GeneratorDriverRunResult result = AnalyzerTestDriver.RunGenerators(
      new OptOutAttributeGenerator(),
      "namespace Sample; public class Marker { }");
    GeneratorRunResult run = result.Results.Single();
    Expect.True(run.Exception is null, "Generator throws nothing.");
    Expect.Equal(0, run.Diagnostics.Length, "Generator reports nothing.");

    string combined = string.Join("\n", run.GeneratedSources.Select(source => source.SourceText.ToString()));
    Expect.Contains("class OmitsBaseCallAttribute", combined, "Emits the marker.");
    Expect.Contains("[global::Microsoft.CodeAnalysis.Embedded]", combined, "Marks the marker embedded.");
    Expect.Contains("class EmbeddedAttribute", combined, "Emits EmbeddedAttribute.");

    string[] generated = [.. run.GeneratedSources.Select(source => source.SourceText.ToString())];
    Expect.Equal(0, await ReportCountAsync(Reasoned, generated), "A reasoned marker from the generator exempts the override.");
    Expect.Equal(1, await ReportCountAsync(EmptyReason, generated), "An empty reason still reports.");
    Expect.Equal(1, await ReportCountAsync(NoMarker, generated), "Without the marker the override still reports.");

    string marker = generated.Single(source => source.Contains("class OmitsBaseCallAttribute", StringComparison.Ordinal));
    string unmarked = marker.Replace("[global::Microsoft.CodeAnalysis.Embedded]", "", StringComparison.Ordinal);
    Expect.True(
      !unmarked.Contains("Microsoft.CodeAnalysis.Embedded", StringComparison.Ordinal),
      "The unmarked copy drops Embedded.");
    string[] unmarkedSources = [.. generated.Select(source => source == marker ? unmarked : source)];

    Expect.True(
      ConflictCount(unmarkedSources) > 0,
      "Without Embedded, InternalsVisibleTo reports CS0436.");
    Expect.Equal(0, ConflictCount(generated), "Embedded keeps the marker out of the referencing assembly.");
  }

  public static async Task Generator_Should_CompileBesideShadowNamespaces()
  {
    GeneratorDriverRunResult result = AnalyzerTestDriver.RunGenerators(
      new OptOutAttributeGenerator(),
      "namespace Sample; public class Marker { }");
    string[] generated = [.. result.Results.Single().GeneratedSources.Select(source => source.SourceText.ToString())];
    string reasonedBlock = Reasoned.Replace("namespace Sample;", "namespace Sample\n{", StringComparison.Ordinal) + "\n}\n";
    string user = ShadowNamespaces + "\n\n" + reasonedBlock;

    Expect.Equal(0, await ReportCountAsync(user, generated), "The marker still exempts beside shadow namespaces.");

    string[] unqualified = [.. generated.Select(source => source.Replace("global::", "", StringComparison.Ordinal))];
    CSharpCompilation broken = Compile("App", [user, .. unqualified], extra: null);
    Expect.True(
      broken.GetDiagnostics().Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error),
      "Without global:: a shadow namespace captures the marker's framework names.");
  }

  private static async Task<int> ReportCountAsync(string user, string[] generated)
  {
    List<(string Path, string Source)> sources = [("/src/widget.cs", user)];
    for (int index = 0; index < generated.Length; index++)
    {
      sources.Add(("/src/generated-" + index + ".g.cs", generated[index]));
    }

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new OverrideCallsBaseAnalyzer(),
      [.. sources]);
    return diagnostics.Count(diagnostic => diagnostic.Location.SourceTree?.FilePath == "/src/widget.cs");
  }

  private static int ConflictCount(string[] generated)
  {
    string libraryUser =
      """
      [assembly: System.Runtime.CompilerServices.InternalsVisibleTo("App")]

      namespace Sample;

      public class BaseWidget
      {
        public virtual void Save()
        {
        }
      }
      """;

    string appUser =
      """
      namespace Sample;

      public class Widget : BaseWidget
      {
        [TimeWarp.SourceGenerators.TypeStemIdentifier("wire name")]
        public BaseWidget Parent;

        [TimeWarp.SourceGenerators.OmitsBaseCall("base stays empty")]
        public override void Save()
        {
        }
      }
      """;

    MetadataReference library = Emit("Library", [libraryUser, .. generated]);
    CSharpCompilation app = Compile("App", [appUser, .. generated], [library]);
    return app.GetDiagnostics().Count(diagnostic => diagnostic.Id == "CS0436");
  }

  private static MetadataReference Emit(string assemblyName, string[] sources)
  {
    CSharpCompilation compilation = Compile(assemblyName, sources, extra: null);
    using MemoryStream stream = new();
    EmitResult emit = compilation.Emit(stream);
    if (!emit.Success)
    {
      throw new InvalidOperationException(assemblyName + "\n" + string.Join("\n", emit.Diagnostics));
    }

    return MetadataReference.CreateFromImage(stream.ToArray());
  }

  private static CSharpCompilation Compile(
    string assemblyName,
    string[] sources,
    MetadataReference[]? extra)
  {
    CSharpParseOptions parseOptions = new(LanguageVersion.Latest);
    SyntaxTree[] trees = new SyntaxTree[sources.Length];
    for (int index = 0; index < sources.Length; index++)
    {
      trees[index] = CSharpSyntaxTree.ParseText(
        sources[index],
        parseOptions,
        path: "/" + assemblyName + "/file-" + index + ".cs");
    }

    ImmutableArray<MetadataReference> references = extra is null
      ? AnalyzerTestDriver.CoreReferences
      : AnalyzerTestDriver.CoreReferences.AddRange(extra);

    return CSharpCompilation.Create(
      assemblyName,
      trees,
      references,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
  }
}
