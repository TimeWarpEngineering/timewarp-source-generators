#region Purpose
// Pins which rules report NuGet package content and which report only owned files (task 055-004).
#endregion

#region Design
// One row per rule: the same violating source sits once under NuGetPackageRoot (contentFiles) and
// once under ProjectDir, with all three root keys set. The row states whether the package copy
// reports. Only TWA0038 and TWA0053/54 call SourceFileOwnership.IsOwned, because their Design
// regions state that intent. TWA0004, TW0001, TW0007, TWA0023 and TWA0055 have no ownership gate,
// and none is added here: TWA0004 ownership is an open evidence gap (RR-comments-02), not a rule.
// A row that flips means a rule changed scope; update the row and the rule's Design together.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class PackageScopeMatrixTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("package scope matrix matches each rule's stated ownership", Matrix_Should_MatchEachRule)
  ];

  private const string PackageRoot = "/home/dev/.nuget/packages/";
  private const string PackageDir = PackageRoot + "vendor.kit/1.0.0/contentFiles/cs/any/";
  private const string ProjectDir = "/repo/src/app/";
  private const string RepositoryRoot = "/repo/";

  private sealed record Row(
    string Id,
    string Source,
    bool PackageReports,
    Func<(string Path, string Source)[], TestAnalyzerConfig, Task<ImmutableArray<Diagnostic>>> Run);

  private static readonly Row[] Rows =
  [
    new(FileLengthAnalyzer.DiagnosticId, LongSource(), PackageReports: false, Analyzer(new FileLengthAnalyzer())),
    new(CommentRegionAnalyzer.OutsideRegionDiagnosticId, "public class {T}Widget; // note\n", PackageReports: false, Analyzer(new CommentRegionAnalyzer())),
    new(
      CommentRegionAnalyzer.DatedCommentDiagnosticId,
      "#region Purpose\n// in since 1000\n#endregion\npublic class {T}Widget;\n",
      PackageReports: false,
      Analyzer(new CommentRegionAnalyzer())),
    new(PurposeRegionAnalyzer.DiagnosticId, "namespace Sample;\npublic class {T}Widget;\n", PackageReports: true, Analyzer(new PurposeRegionAnalyzer())),
    new(FileNameRuleAnalyzer.DiagnosticId, "namespace Sample;\npublic class {T}Widget;\n", PackageReports: true, FileNameRule),
    new(
      GlobalUsingsRuleAnalyzer.DiagnosticId,
      "using System.Text;\nnamespace Sample;\npublic class {T}Widget;\n",
      PackageReports: true,
      Analyzer(new GlobalUsingsRuleAnalyzer())),
    new(
      TypeStemIdentifierAnalyzer.DiagnosticId,
      "#region Purpose\n// Stem mismatch.\n#endregion\npublic class {T}Discovery { }\npublic class {T}Sample\n{\n  private readonly {T}Discovery Finder = new();\n}\n",
      PackageReports: true,
      Analyzer(new TypeStemIdentifierAnalyzer(), ("/repo/src/app/type-stem-identifier-attribute.cs", TypeStemIdentifierTestFixture.AttributeStub))),
    new(
      OverrideCallsBaseAnalyzer.DiagnosticId,
      "public class {T}Base\n{\n  public virtual void Save() { }\n}\npublic class {T}Derived : {T}Base\n{\n  public override void Save() { }\n}\n",
      PackageReports: true,
      Analyzer(new OverrideCallsBaseAnalyzer(), ("/repo/src/app/omits-base-call-attribute.cs", OverrideCallsBaseAnalyzerShapes.AttributeStub)))
  ];

  public static async Task Matrix_Should_MatchEachRule()
  {
    TestAnalyzerConfig config = TestAnalyzerConfig.Shared(new()
    {
      [SourceFileOwnership.NuGetPackageRootKey] = PackageRoot,
      [SourceFileOwnership.ProjectDirKey] = ProjectDir,
      [SourceFileOwnership.RepositoryRootKey] = RepositoryRoot
    });

    List<string> failures = [];
    foreach (Row row in Rows)
    {
      string package = PackageDir + "PackageWidget.cs";
      string owned = ProjectDir + "OwnedWidget.cs";
      ImmutableArray<Diagnostic> diagnostics = await row.Run(
        [(package, row.Source.Replace("{T}", "Package")), (owned, row.Source.Replace("{T}", "Owned"))],
        config);

      string[] reported =
      [
        .. diagnostics
          .Where(diagnostic => diagnostic.Id == row.Id)
          .Select(diagnostic => diagnostic.Location.SourceTree?.FilePath ?? "(no tree)")
          .Where(path => path == package || path == owned)
          .Distinct(StringComparer.Ordinal)
          .Order(StringComparer.Ordinal)
      ];
      string[] expected = row.PackageReports ? [package, owned] : [owned];
      string want = string.Join(", ", expected.Order(StringComparer.Ordinal));
      string got = string.Join(", ", reported);
      if (want != got) failures.Add($"{row.Id}: expected [{want}], got [{got}]");
    }

    if (failures.Count > 0) throw new InvalidOperationException(string.Join("\n", failures));
  }

  private static Func<(string Path, string Source)[], TestAnalyzerConfig, Task<ImmutableArray<Diagnostic>>> Analyzer(
    DiagnosticAnalyzer analyzer,
    params (string Path, string Source)[] support) =>
    (sources, config) => AnalyzerTestDriver.AnalyzeScopedAsync(analyzer, [.. support, .. sources], config);

  private static Task<ImmutableArray<Diagnostic>> FileNameRule((string Path, string Source)[] sources, TestAnalyzerConfig config)
  {
    GeneratorRunResult run = AnalyzerTestDriver.RunGenerators(new FileNameRuleAnalyzer(), sources, config).Results.Single();
    return Task.FromResult(run.Diagnostics);
  }

  private static string LongSource()
  {
    StringBuilder builder = new("#region Purpose\n// Long widget.\n#endregion\npublic class {T}Widget\n{\n");
    for (int line = 0; line < 520; line++)
    {
      builder.Append("  public int Field").Append(line).Append(";\n");
    }

    builder.Append("}\n");
    return builder.ToString();
  }
}
