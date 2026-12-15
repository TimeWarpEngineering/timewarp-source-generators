#region Purpose
// Runs the analyzer assertions and exits non-zero on failure.
#endregion

#region Design
// A failing case prints the full exception (type, message, inner exception, stack) so an
// AnalyzerFailureException from the driver shows the AD0001 context, not just its first line.
// Any failure makes the exit code 1; dev test and CI fail on that code.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

public static class Program
{
  public static async Task<int> Main()
  {
    (string Name, Func<Task> Body)[] cases =
    [
      ("descriptor is warning, on by default, kebab default", Wrap(GlobalUsingsRuleAnalyzerTests.Descriptor_Should_BeWarningEnabledByDefaultWithKebabFilename)),
      ("namespace-first file-scoped using warns", GlobalUsingsRuleAnalyzerTests.NamespaceFirstFileScopedUsing_Should_ReportTw0007),
      ("usings before namespace warn", GlobalUsingsRuleAnalyzerTests.UsingsBeforeNamespace_Should_ReportTw0007),
      ("block-namespace using warns", GlobalUsingsRuleAnalyzerTests.BlockNamespaceUsing_Should_ReportTw0007),
      ("global using does not warn", GlobalUsingsRuleAnalyzerTests.GlobalUsing_Should_NotReport),
      ("using static does not warn", GlobalUsingsRuleAnalyzerTests.UsingStatic_Should_NotReport),
      ("using alias does not warn", GlobalUsingsRuleAnalyzerTests.UsingAlias_Should_NotReport),
      ("global-usings.cs itself does not warn", GlobalUsingsRuleAnalyzerTests.GlobalUsingsFile_Should_NotReport),
      ("PascalCase filename is configurable", GlobalUsingsRuleAnalyzerTests.PascalCaseFilename_Should_SkipConfiguredFileAndAppearInMessage),
      ("excluded_files skips matching files", GlobalUsingsRuleAnalyzerTests.ExcludedFiles_Should_NotReport),
      ("enabled by default warns", GlobalUsingsRuleAnalyzerTests.EnabledByDefault_Should_ReportWithoutEnablement),
      ("shebang runfile does not warn", GlobalUsingsRuleAnalyzerTests.ShebangRunfile_Should_NotReport),
      ("file without a shebang still warns", GlobalUsingsRuleAnalyzerTests.FileWithoutShebang_Should_Report),
      ..AnalyzerFailureTests.Cases,
      ..AnalyzerConfigScopeTests.Cases,
      ..FileNameRuleAnalyzerTests.Cases,
      ..SourcePathMatchingTests.Cases,
      ..FileScopeRuleTests.Cases,
      ..PackageScopeMatrixTests.Cases,
      ..PurposeRegionAnalyzerTests.Cases,
      ..FileLengthAnalyzerTests.Cases,
      ..TypeStemIdentifierNamingAnalyzerTests.Cases,
      ..TypeStemIdentifierExemptionsAnalyzerTests.Cases,
      ..TypeStemIdentifierInterfaceAnalyzerTests.Cases,
      ..TypeStemIdentifierParameterAnalyzerTests.Cases,
      ..TypeStemIdentifierDeclarationAnalyzerTests.Cases,
      ..CommentRegionAnalyzerTests.Cases,
      ..ContextRegionTests.Cases,
      ..CommentDatingTests.Cases,
      ..CommentRegionCodeFixTests.Cases,
      ..OverrideCallsBaseAnalyzerTests.Cases,
      ..OverrideCallsBaseCodeFixTests.Cases,
      ..OverrideCallsBaseCodeFixFidelityTests.Cases,
      ..OmitsBaseCallAttributeGeneratorTests.Cases
    ];

    int passed = 0;
    int failed = 0;

    foreach ((string Name, Func<Task> Body) testCase in cases)
    {
      try
      {
        await testCase.Body();
        passed++;
        Console.WriteLine($"PASS {testCase.Name}");
      }
      catch (Exception exception)
      {
        failed++;
        Console.WriteLine($"FAIL {testCase.Name}: {exception}");
      }
    }

    Console.WriteLine();
    Console.WriteLine($"Passed: {passed}  Failed: {failed}  Total: {cases.Length}");
    return failed == 0 ? 0 : 1;
  }

  private static Func<Task> Wrap(Action action)
  {
    return () =>
    {
      action();
      return Task.CompletedTask;
    };
  }
}
