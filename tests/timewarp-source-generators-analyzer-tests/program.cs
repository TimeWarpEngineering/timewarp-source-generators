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
      ..GlobalUsingsRuleAnalyzerTests.Cases,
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

    HashSet<System.Reflection.MethodInfo> registered = cases.Select(test => test.Body.Method).ToHashSet();
    string[] missing =
    [
      .. typeof(Program).Assembly.DefinedTypes
        .SelectMany(type => type.DeclaredMethods)
        // Roslyn embeds the enclosing test name in generated lambda methods.
        .Where(method => !method.Name.StartsWith('<'))
        .Where(method => method.Name.Contains("_Should_", StringComparison.Ordinal) && !registered.Contains(method))
        .Select(method => $"{method.DeclaringType}.{method.Name}")
    ];
    if (missing.Length > 0)
    {
      Console.Error.WriteLine("Tests missing from Cases:\n" + string.Join("\n", missing));
      return 1;
    }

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
}
