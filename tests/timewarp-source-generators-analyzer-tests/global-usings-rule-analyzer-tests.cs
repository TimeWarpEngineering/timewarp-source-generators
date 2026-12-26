#region Purpose
// TW0007 cases: namespace-first warns; skips for global/static/alias/global-usings file, shebang runfiles; configurable filename.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class GlobalUsingsRuleAnalyzerTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("descriptor is warning, on by default, kebab default", Descriptor_Should_BeWarningEnabledByDefaultWithKebabFilename),
    ("namespace-first file-scoped using warns", NamespaceFirstFileScopedUsing_Should_ReportTw0007),
    ("usings before namespace warn", UsingsBeforeNamespace_Should_ReportTw0007),
    ("block-namespace using warns", BlockNamespaceUsing_Should_ReportTw0007),
    ("global using does not warn", GlobalUsing_Should_NotReport),
    ("using static does not warn", UsingStatic_Should_NotReport),
    ("using alias does not warn", UsingAlias_Should_NotReport),
    ("global-usings.cs itself does not warn", GlobalUsingsFile_Should_NotReport),
    ("PascalCase filename is configurable", PascalCaseFilename_Should_SkipConfiguredFileAndAppearInMessage),
    ("excluded_files skips matching files", ExcludedFiles_Should_NotReport),
    ("enabled by default warns", EnabledByDefault_Should_ReportWithoutEnablement),
    ("shebang runfile does not warn", ShebangRunfile_Should_NotReport),
    ("file without a shebang still warns", FileWithoutShebang_Should_Report)
  ];

  public static async Task NamespaceFirstFileScopedUsing_Should_ReportTw0007()
  {
    const string source =
      """
      namespace Sample;
      using System.Text;
      public class Widget
      {
      }
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/widget.cs"
    );

    Expect.Equal(1, diagnostics.Length, "Namespace-first file-scoped using should warn.");
    Expect.Contains("System.Text", diagnostics[0].GetMessage(), "Message should name the using.");
    Expect.Contains(
      GlobalUsingsRuleAnalyzer.DefaultFileName,
      diagnostics[0].GetMessage(),
      "Default filename should be kebab global-usings.cs."
    );
  }

  public static async Task UsingsBeforeNamespace_Should_ReportTw0007()
  {
    const string source =
      """
      using System.Text;
      namespace Sample;
      public class Widget
      {
      }
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/widget.cs"
    );

    Expect.Equal(1, diagnostics.Length, "Compilation-unit using before namespace should warn.");
    Expect.Contains("System.Text", diagnostics[0].GetMessage(), "Message should name the using.");
  }

  public static async Task BlockNamespaceUsing_Should_ReportTw0007()
  {
    const string source =
      """
      namespace Sample
      {
        using System.Text;
        public class Widget
        {
        }
      }
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/widget.cs"
    );

    Expect.Equal(1, diagnostics.Length, "Block-namespace using should warn.");
  }

  public static async Task GlobalUsing_Should_NotReport()
  {
    const string source =
      """
      global using System.Text;
      namespace Sample;
      public class Widget
      {
      }
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/widget.cs"
    );

    Expect.Equal(0, diagnostics.Length, "global using should not warn.");
  }

  public static async Task UsingStatic_Should_NotReport()
  {
    const string source =
      """
      namespace Sample;
      using static System.Math;
      public class Widget
      {
      }
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/widget.cs"
    );

    Expect.Equal(0, diagnostics.Length, "using static should not warn.");
  }

  public static async Task UsingAlias_Should_NotReport()
  {
    const string source =
      """
      namespace Sample;
      using Text = System.Text;
      public class Widget
      {
      }
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/widget.cs"
    );

    Expect.Equal(0, diagnostics.Length, "using alias should not warn.");
  }

  public static async Task GlobalUsingsFile_Should_NotReport()
  {
    const string source =
      """
      using System.Text;
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/global-usings.cs"
    );

    Expect.Equal(0, diagnostics.Length, "Usings in global-usings.cs itself should not warn.");
  }

  public static async Task PascalCaseFilename_Should_SkipConfiguredFileAndAppearInMessage()
  {
    Dictionary<string, string> config = new()
    {
      [GlobalUsingsRuleAnalyzer.FileNameOption] = "GlobalUsings.cs"
    };

    ImmutableArray<Diagnostic> skipped = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      "using System.Text;",
      "/src/GlobalUsings.cs",
      config
    );
    Expect.Equal(0, skipped.Length, "Configured PascalCase GlobalUsings.cs should be skipped.");

    ImmutableArray<Diagnostic> reported = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      """
      namespace Sample;
      using System.Text;
      public class Widget
      {
      }
      """,
      "/src/widget.cs",
      config
    );

    Expect.Equal(1, reported.Length, "Namespace-first using should still warn with PascalCase filename.");
    Expect.Contains("GlobalUsings.cs", reported[0].GetMessage(), "Message should use the configured filename.");
  }

  public static async Task ExcludedFiles_Should_NotReport()
  {
    Dictionary<string, string> config = new()
    {
      [GlobalUsingsRuleAnalyzer.ExcludedFilesOption] = "legacy-usings.cs"
    };

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      """
      namespace Sample;
      using System.Text;
      public class Widget
      {
      }
      """,
      "/src/legacy-usings.cs",
      config
    );

    Expect.Equal(0, diagnostics.Length, "excluded_files should skip matching basenames.");
  }

  public static async Task EnabledByDefault_Should_ReportWithoutEnablement()
  {
    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      """
      namespace Sample;
      using System.Text;
      public class Widget
      {
      }
      """,
      "/src/widget.cs"
    );

    Expect.Equal(1, diagnostics.Length, "TW0007 reports without an editorconfig severity.");
  }

  public static async Task ShebangRunfile_Should_NotReport()
  {
    const string source =
      """
      #!/usr/bin/dotnet --
      using System.Text;
      public class Widget
      {
      }
      """;

    SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(
      source,
      new CSharpParseOptions(LanguageVersion.Latest)
    );
    int usingCount = syntaxTree
      .GetRoot()
      .DescendantNodes()
      .OfType<Microsoft.CodeAnalysis.CSharp.Syntax.UsingDirectiveSyntax>()
      .Count();
    Expect.Equal(1, usingCount, "The shebang file still contains its using.");

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/run.cs"
    );
    Expect.Equal(0, diagnostics.Length, "A file whose text starts with #! keeps its usings.");
  }

  public static async Task FileWithoutShebang_Should_Report()
  {
    const string source =
      """
      using System.Text;
      public class Widget
      {
      }
      """;

    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new GlobalUsingsRuleAnalyzer(),
      source,
      "/src/widget.cs"
    );
    Expect.Equal(1, diagnostics.Length, "A file without a shebang still reports TW0007.");
    Expect.Contains("System.Text", diagnostics[0].GetMessage(), "The reported using is System.Text.");
  }

  public static Task Descriptor_Should_BeWarningEnabledByDefaultWithKebabFilename()
  {
    GlobalUsingsRuleAnalyzer analyzer = new();
    DiagnosticDescriptor descriptor = analyzer.SupportedDiagnostics.Single();
    Expect.Equal("TW0007", descriptor.Id, "Diagnostic id.");
    Expect.Equal(DiagnosticSeverity.Warning, descriptor.DefaultSeverity, "Default severity is warning.");
    Expect.True(descriptor.IsEnabledByDefault, "TW0007 is on by default.");
    Expect.Equal("global-usings.cs", GlobalUsingsRuleAnalyzer.DefaultFileName, "Default filename is kebab.");
    return Task.CompletedTask;
  }
}
