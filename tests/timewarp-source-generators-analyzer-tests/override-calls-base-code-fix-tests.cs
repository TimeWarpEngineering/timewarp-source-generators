#region Purpose
// TWA0055 code-fix cases: exact output for each shape the fix rewrites.
#endregion

#region Design
// The table rows share one base class. Only the override text differs.
// Indent is written with spaces in the member strings so the comparison does not depend on
// raw-string dedent. The omitted-optional row uses its own base, so base.SaveAsync() binds
// to the method that declares the optional CancellationToken. The same-count overload row
// leaves that overload untouched and inserts the overridden call.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class OverrideCallsBaseCodeFixTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("shapes match exact output", Shapes_Should_MatchExactOutput),
    ("non-async Task and ValueTask offer no fix", NonAsyncTask_Should_OfferNoFix)
  ];

  private static readonly (string Name, string Before, string After)[] Shapes =
  [
    (
      "block body",
      """
        public override void Save()
        {
          Write();
        }
      """,
      """
        public override void Save()
        {
          base.Save();
          Write();
        }
      """),
    (
      "empty block",
      """
        public override void Save()
        {
        }
      """,
      """
        public override void Save()
        {
          base.Save();
        }
      """),
    (
      "single-line block",
      """
        public override void Save() { }
      """,
      """
        public override void Save()
        {
          base.Save();
        }
      """),
    (
      "expression body",
      """
        public override void Save() => Write();
      """,
      """
        public override void Save()
        {
          base.Save();
          Write();
        }
      """),
    (
      "async block",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await WriteAsync();
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await base.SaveAsync();
          await WriteAsync();
        }
      """),
    (
      "async expression body",
      """
        public override async System.Threading.Tasks.Task SaveAsync() => await WriteAsync();
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await base.SaveAsync();
          await WriteAsync();
        }
      """),
    (
      "async block with a bare call",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          base.SaveAsync();
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await base.SaveAsync();
        }
      """),
    (
      "async bare call beside other work",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await WriteAsync();
          base.SaveAsync();
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await WriteAsync();
          await base.SaveAsync();
        }
      """),
    (
      "async bare call in a branch",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          if (true)
          {
            base.SaveAsync();
          }
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          if (true)
          {
            await base.SaveAsync();
          }
        }
      """),
    (
      "parenthesized async bare call",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          (base.SaveAsync());
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await (base.SaveAsync());
        }
      """),
    (
      "async expression body discards the base task",
      """
        public override async System.Threading.Tasks.Task SaveAsync() => base.SaveAsync();
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync() => await base.SaveAsync();
      """),
    (
      "parenthesized async expression body discards the base task",
      """
        public override async System.Threading.Tasks.Task SaveAsync() => (base.SaveAsync());
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync() => await (base.SaveAsync());
      """),
    (
      "same-count overload is not the overridden method",
      """
        public override async System.Threading.Tasks.Task SaveAsync(int id)
        {
          base.SaveAsync("kept");
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync(int id)
        {
          await base.SaveAsync(id);
          base.SaveAsync("kept");
        }
      """),
    (
      "verbatim identifier",
      """
        public override void @event(int @class)
        {
          Write();
        }
      """,
      """
        public override void @event(int @class)
        {
          base.@event(@class);
          Write();
        }
      """),
    (
      "ref out and in",
      """
        public override void Update(ref int left, out int middle, in int right)
        {
          middle = left;
        }
      """,
      """
        public override void Update(ref int left, out int middle, in int right)
        {
          base.Update(ref left, out middle, in right);
          middle = left;
        }
      """)
  ];

  public static async Task NonAsyncTask_Should_OfferNoFix()
  {
    string[] members =
    [
      """
      public override System.Threading.Tasks.Task SaveAsync() => System.Threading.Tasks.Task.CompletedTask;
      """,
      """
      public override System.Threading.Tasks.ValueTask ResetAsync() => default;
      """,
      """
      public override System.Threading.Tasks.Task SaveAsync()
      {
        return System.Threading.Tasks.Task.CompletedTask;
      }
      """
    ];

    foreach (string member in members)
    {
      string source = Wrap(member);
      AdhocWorkspace workspace = new();
      Project project = workspace.AddProject("App", LanguageNames.CSharp);
      Document document = workspace.AddDocument(project.Id, "widget.cs", SourceText.From(source));
      SyntaxTree tree = (await document.GetSyntaxTreeAsync())!;
      ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeTreeAsync(
        new OverrideCallsBaseAnalyzer(),
        tree,
        [OverrideCallsBaseAnalyzer.DiagnosticId]);
      Diagnostic diagnostic = diagnostics.Single();

      List<CodeAction> actions = [];
      CodeFixContext codeFixContext = new(
        document,
        diagnostic,
        (action, _) => actions.Add(action),
        CancellationToken.None);
      await new OverrideCallsBaseCodeFixProvider().RegisterCodeFixesAsync(codeFixContext);
      Expect.Equal(0, actions.Count, "No fix for a non-async Task or ValueTask override.");
    }
  }

  public static async Task Shapes_Should_MatchExactOutput()
  {
    List<string> failures = [];
    foreach ((string name, string before, string after) in Shapes)
    {
      await AssertShapeAsync(name, Wrap(before), Wrap(after), failures);
    }

    await AssertShapeAsync(
      "omitted optional argument",
      OptionalArgumentSource("base.SaveAsync();"),
      OptionalArgumentSource("await base.SaveAsync();"),
      failures);

    if (failures.Count > 0)
    {
      throw new InvalidOperationException(string.Join("\n", failures));
    }
  }

  private static async Task AssertShapeAsync(
    string name,
    string source,
    string expected,
    List<string> failures)
  {
    try
    {
      string updated = await ApplyAsync(source);
      Expect.Equal(expected, updated, name);
      ImmutableArray<Diagnostic> remaining = await AnalyzerTestDriver.AnalyzeAsync(
        new OverrideCallsBaseAnalyzer(),
        updated,
        "/src/widget.cs");
      Expect.Equal(0, remaining.Length, name + " clears TWA0055.");
    }
    catch (Exception exception)
    {
      failures.Add(name + ": " + exception.Message);
    }
  }

  private static async Task<string> ApplyAsync(string source)
  {
    using AdhocWorkspace workspace = new();
    Project project = workspace.AddProject("App", LanguageNames.CSharp);
    Solution solution = workspace.CurrentSolution
      .WithProjectMetadataReferences(project.Id, AnalyzerTestDriver.CoreReferences)
      .WithProjectCompilationOptions(project.Id, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
      .WithProjectParseOptions(project.Id, new CSharpParseOptions(LanguageVersion.Latest));
    if (!workspace.TryApplyChanges(solution))
    {
      throw new InvalidOperationException("Could not add metadata references.");
    }

    Document document = workspace.AddDocument(project.Id, "widget.cs", SourceText.From(source));
    SyntaxTree tree = (await document.GetSyntaxTreeAsync())!;
    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeTreeAsync(
      new OverrideCallsBaseAnalyzer(),
      tree,
      [OverrideCallsBaseAnalyzer.DiagnosticId]);
    Diagnostic diagnostic = diagnostics.Single();

    List<CodeAction> actions = [];
    CodeFixContext codeFixContext = new(
      document,
      diagnostic,
      (action, _) => actions.Add(action),
      CancellationToken.None);
    await new OverrideCallsBaseCodeFixProvider().RegisterCodeFixesAsync(codeFixContext);
    Expect.Equal(1, actions.Count, "One base-call action.");

    ImmutableArray<CodeActionOperation> operations = await actions[0].GetOperationsAsync(CancellationToken.None);
    ApplyChangesOperation apply = operations.OfType<ApplyChangesOperation>().Single();
    SourceText text = await apply.ChangedSolution.Projects.Single().Documents.Single().GetTextAsync();
    return text.ToString();
  }

  private static string Wrap(string members) =>
    """
    namespace Sample;

    public class BaseWidget
    {
      public virtual void Save()
      {
      }

      public virtual void Update(ref int left, out int middle, in int right)
      {
        middle = left;
      }

      public virtual System.Threading.Tasks.Task SaveAsync()
      {
        return System.Threading.Tasks.Task.CompletedTask;
      }

      public virtual System.Threading.Tasks.Task SaveAsync(int id)
      {
        return System.Threading.Tasks.Task.CompletedTask;
      }

      public virtual void SaveAsync(string name)
      {
      }

      public virtual System.Threading.Tasks.ValueTask ResetAsync()
      {
        return default;
      }

      public virtual void @event(int @class)
      {
      }

      public void Write()
      {
      }

      public System.Threading.Tasks.Task WriteAsync()
      {
        return System.Threading.Tasks.Task.CompletedTask;
      }
    }

    public class Widget : BaseWidget
    {
    """
    + "\n"
    + members.Trim('\n')
    + "\n}\n";

  private static string OptionalArgumentSource(string statement) =>
    """
    namespace Sample;

    public class BaseWidget
    {
      public virtual System.Threading.Tasks.Task SaveAsync(System.Threading.CancellationToken cancellationToken = default)
      {
        return System.Threading.Tasks.Task.CompletedTask;
      }
    }

    public class Widget : BaseWidget
    {
      public override async System.Threading.Tasks.Task SaveAsync(System.Threading.CancellationToken cancellationToken = default)
      {
        STATEMENT
      }
    }
    """.Replace("    STATEMENT", "    " + statement, StringComparison.Ordinal) + "\n";
}
