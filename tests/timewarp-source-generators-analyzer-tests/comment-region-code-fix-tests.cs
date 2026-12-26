#region Purpose
// TWA0053 code-fix cases: one comment, document fix-all, and project and solution fix-all.
#endregion

#region Design
// BatchFixer merges per-diagnostic deletions. Diagnostics are computed on the workspace
// document's syntax tree so the span matches the tree the fix edits. Exact-output cases
// lock the whitespace a full line, a trailing comment, a comment with code after it,
// two block comments on one line, and a comment between two tokens take with them.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class CommentRegionCodeFixTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("code fix removes one comment", CodeFix_Should_RemoveOneComment),
    ("full-line comment leaves no blank line", FullLineComment_Should_LeaveNoBlankLine),
    ("trailing comment leaves no trailing space", TrailingComment_Should_LeaveNoTrailingSpace),
    ("trailing doc comment keeps the line break", TrailingDocComment_Should_KeepLineBreak),
    ("block comment line leaves no blank line", BlockCommentLine_Should_LeaveNoBlankLine),
    ("block comment before code keeps the indent", LeadingBlockComment_Should_KeepTheIndent),
    ("doc comment leaves the member indent", DocComment_Should_LeaveMemberIndent),
    ("document fix-all leaves allowed prefixes", FixAllDocument_Should_LeaveAllowedPrefixes),
    ("each comment kind is removed beside spaced regions", EachKind_Should_BeRemovedBesideSpacedRegions),
    ("document fix-all mixes comment shapes", FixAllDocument_Should_MatchExactOutput),
    ("two block comments on one line leave no blank line", FixAllDocument_Should_RemoveTwoBlockCommentsOnOneLine),
    ("comment between tokens keeps one space", InlineComment_Should_KeepOneSpace),
    ("project and solution fix-all clear illegal comments", FixAllProjectAndSolution_Should_RemoveEveryIllegalComment),
    ("only TWA0053 is fixable", FixableIds_Should_BeTwa0053Only)
  ];

  private static readonly string[] Enabled =
  [
    CommentRegionAnalyzer.OutsideRegionDiagnosticId,
    CommentRegionAnalyzer.DatedCommentDiagnosticId
  ];

  public static async Task CodeFix_Should_RemoveOneComment()
  {
    const string source =
      """
      public class Widget; // remove me
      """;

    Loaded loaded = await LoadAsync(("App", "/repo/src/widget.cs", source));
    Diagnostic diagnostic = loaded.Diagnostics[loaded.Trigger.Id].Single();
    List<CodeAction> actions = [];
    CodeFixContext codeFixContext = new(
      loaded.Trigger,
      diagnostic,
      (action, _) => actions.Add(action),
      CancellationToken.None);
    await new CommentRegionCodeFixProvider().RegisterCodeFixesAsync(codeFixContext);
    Expect.Equal(1, actions.Count, "One remove-comment action.");
    string updated = await ApplyAsync(actions[0]);
    Expect.True(!updated.Contains("// remove me", StringComparison.Ordinal), "The comment is gone.");
    Expect.Contains("class Widget", updated, "The code stays.");
  }

  public static async Task FullLineComment_Should_LeaveNoBlankLine()
  {
    const string source =
      """
      public class Widget
      {
        // note
        public int Value { get; set; }
      }
      """;

    const string expected =
      """
      public class Widget
      {
        public int Value { get; set; }
      }
      """;

    await ExpectRemovedAsync(source, expected, "A full-line comment leaves no blank line.");
  }

  public static async Task TrailingComment_Should_LeaveNoTrailingSpace()
  {
    const string source =
      """
      public class Widget; // remove me
      """;

    const string expected =
      """
      public class Widget;
      """;

    await ExpectRemovedAsync(source, expected, "A trailing comment leaves no trailing space.");
  }

  public static async Task TrailingDocComment_Should_KeepLineBreak()
  {
    foreach (string lineBreak in new[] { "\n", "\r\n" })
    {
      string source = $"public class A; /// <summary>Remove me.</summary>{lineBreak}public class B;";
      string expected = $"public class A;{lineBreak}public class B;";
      await ExpectRemovedAsync(source, expected, "Removing a trailing doc comment keeps the declarations on separate lines.");
    }
  }

  public static async Task BlockCommentLine_Should_LeaveNoBlankLine()
  {
    const string source =
      """
      public class Widget
      {
        /* note */
        public int Value { get; set; }
      }
      """;

    const string expected =
      """
      public class Widget
      {
        public int Value { get; set; }
      }
      """;

    await ExpectRemovedAsync(source, expected, "A block-comment line leaves no blank line.");
  }

  public static async Task LeadingBlockComment_Should_KeepTheIndent()
  {
    const string source =
      """
      public class Widget
      {
        public int Value()
        {
          /* legacy */ return 0;
        }
      }
      """;

    const string expected =
      """
      public class Widget
      {
        public int Value()
        {
          return 0;
        }
      }
      """;

    await ExpectRemovedAsync(source, expected, "A block comment before code keeps the indent.");
  }

  public static async Task DocComment_Should_LeaveMemberIndent()
  {
    const string source =
      """
      public class Widget
      {
        /// <summary>
        /// Hi
        /// </summary>
        public int Value { get; set; }
      }
      """;

    const string expected =
      """
      public class Widget
      {
        public int Value { get; set; }
      }
      """;

    await ExpectRemovedAsync(source, expected, "A doc comment leaves the member indent.");
  }

  public static async Task FixAllDocument_Should_LeaveAllowedPrefixes()
  {
    const string source =
      """
      #region Purpose
      // kept in the region
      #endregion
      // gone one
      public class Widget
      {
        public int Value { get; set; } // gone two
        public int Marker { get; set; } // <auto-generated stays
      }
      """;

    Loaded loaded = await LoadAsync(("App", "/repo/src/widget.cs", source));
    Solution changed = await ApplyFixAllAsync(loaded, FixAllScope.Document);
    string updated = await TextAsync(changed, loaded.Trigger.Id);
    Expect.Contains("kept in the region", updated, "A region comment stays.");
    Expect.Contains("<auto-generated stays", updated, "An allowed prefix stays.");
    Expect.True(!updated.Contains("gone one", StringComparison.Ordinal), "The first illegal comment is removed.");
    Expect.True(!updated.Contains("gone two", StringComparison.Ordinal), "The second illegal comment is removed.");
  }

  public static async Task EachKind_Should_BeRemovedBesideSpacedRegions()
  {
    const string regions = "# region Purpose\n// kept spaced\n#endregion\n#\tregion Design\n/* kept tabbed */\n#endregion\n";
    foreach (string comment in new[]
    {
      "// gone line\n",
      "/* gone block */\n",
      "/// <summary>gone doc</summary>\n",
      "/** <summary>gone block doc</summary> */\n"
    })
    {
      await ExpectRemovedAsync(
        regions + comment + "public class Widget;\n",
        regions + "public class Widget;\n",
        $"The fix removes {comment.Trim()} and keeps the spaced-region comments.");
    }
  }

  public static async Task FixAllDocument_Should_MatchExactOutput()
  {
    const string source =
      """
      #region Purpose
      // kept
      #endregion
      // line
      public class Widget
      {
        /// <summary>Hi</summary>
        public int Value { get; set; } // trail
        /* block */
        public int Other { get; set; } // <auto-generated stays
      }
      """;

    const string expected =
      """
      #region Purpose
      // kept
      #endregion
      public class Widget
      {
        public int Value { get; set; }
        public int Other { get; set; } // <auto-generated stays
      }
      """;

    Loaded loaded = await LoadAsync(("App", "/repo/src/widget.cs", source));
    Solution changed = await ApplyFixAllAsync(loaded, FixAllScope.Document);
    string updated = await TextAsync(changed, loaded.Trigger.Id);
    Expect.Equal(expected, updated, "Document fix-all mixes a full-line comment, a doc comment, a trailing comment, and a block line.");
  }

  public static async Task FixAllDocument_Should_RemoveTwoBlockCommentsOnOneLine()
  {
    const string source =
      """
      public class Widget
      {
        /* a */ /* b */
        public int Value()
        {
          /* c */ /* d */ return 0;
        }
      }
      """;

    const string expected =
      """
      public class Widget
      {
        public int Value()
        {
          return 0;
        }
      }
      """;

    Loaded loaded = await LoadAsync(("App", "/repo/src/widget.cs", source));
    Solution changed = await ApplyFixAllAsync(loaded, FixAllScope.Document);
    string updated = await TextAsync(changed, loaded.Trigger.Id);
    Expect.Equal(expected, updated, "Two block comments on one line leave no blank line.");
  }

  public static async Task InlineComment_Should_KeepOneSpace()
  {
    (string statement, string expected)[] rows =
    [
      ("int /*unused*/x;", "int x;"),
      ("int/*unused*/x;", "int x;"),
      ("int /*unused*/ x;", "int x;")
    ];

    foreach ((string statement, string expected) in rows)
    {
      await ExpectRemovedAsync(MethodBody(statement), MethodBody(expected), statement);
    }
  }

  public static async Task FixAllProjectAndSolution_Should_RemoveEveryIllegalComment()
  {
    const string source =
      """
      public class Widget; // illegal
      """;

    Loaded project = await LoadAsync(
      ("App", "/repo/src/left.cs", source),
      ("App", "/repo/src/right.cs", source));
    Solution projectFixed = await ApplyFixAllAsync(project, FixAllScope.Project);
    foreach (DocumentId id in project.Diagnostics.Keys)
    {
      string text = await TextAsync(projectFixed, id);
      Expect.True(!text.Contains("// illegal", StringComparison.Ordinal), "Project fix-all clears every document.");
    }

    Loaded solution = await LoadAsync(
      ("Left", "/repo/src/left.cs", source),
      ("Right", "/repo/other/right.cs", source));
    Solution solutionFixed = await ApplyFixAllAsync(solution, FixAllScope.Solution);
    foreach (DocumentId id in solution.Diagnostics.Keys)
    {
      string text = await TextAsync(solutionFixed, id);
      Expect.True(!text.Contains("// illegal", StringComparison.Ordinal), "Solution fix-all clears every project.");
    }
  }

  public static Task FixableIds_Should_BeTwa0053Only()
  {
    CommentRegionCodeFixProvider provider = new();
    Expect.Equal(1, provider.FixableDiagnosticIds.Length, "One fixable id.");
    Expect.Equal(CommentRegionAnalyzer.OutsideRegionDiagnosticId, provider.FixableDiagnosticIds[0], "The fix is TWA0053.");
    Expect.True(provider.GetFixAllProvider() == WellKnownFixAllProviders.BatchFixer, "Fix-all is the batch fixer.");
    return Task.CompletedTask;
  }

  private static async Task<Loaded> LoadAsync(params (string Project, string Path, string Source)[] documents)
  {
    Solution solution = new AdhocWorkspace().CurrentSolution;
    Dictionary<string, ProjectId> projects = [];
    List<DocumentId> ids = [];
    foreach ((string project, string path, string source) in documents)
    {
      if (!projects.TryGetValue(project, out ProjectId? projectId))
      {
        projectId = ProjectId.CreateNewId();
        projects[project] = projectId;
        solution = solution.AddProject(projectId, project, project, LanguageNames.CSharp);
      }

      DocumentId documentId = DocumentId.CreateNewId(projectId);
      solution = solution.AddDocument(documentId, Path.GetFileName(path), SourceText.From(source), filePath: path);
      ids.Add(documentId);
    }

    Dictionary<DocumentId, ImmutableArray<Diagnostic>> diagnostics = [];
    Document? trigger = null;
    foreach (DocumentId id in ids)
    {
      Document document = solution.GetDocument(id)!;
      trigger ??= document;
      SyntaxTree tree = (await document.GetSyntaxTreeAsync())!;
      ImmutableArray<Diagnostic> found = await AnalyzerTestDriver.AnalyzeTreeAsync(new CommentRegionAnalyzer(), tree, Enabled);
      diagnostics[id] = [.. found.Where(diagnostic => diagnostic.Id == CommentRegionAnalyzer.OutsideRegionDiagnosticId)];
    }

    return new Loaded(solution, trigger!, diagnostics);
  }

  private static string MethodBody(string statement) =>
    "public class Widget\n{\n  public void Run()\n  {\n    " + statement + "\n  }\n}";

  private static async Task ExpectRemovedAsync(string source, string expected, string because)
  {
    Loaded loaded = await LoadAsync(("App", "/repo/src/widget.cs", source));
    Diagnostic diagnostic = loaded.Diagnostics[loaded.Trigger.Id].Single();
    List<CodeAction> actions = [];
    CodeFixContext codeFixContext = new(
      loaded.Trigger,
      diagnostic,
      (action, _) => actions.Add(action),
      CancellationToken.None);
    await new CommentRegionCodeFixProvider().RegisterCodeFixesAsync(codeFixContext);
    Expect.Equal(1, actions.Count, "One remove-comment action.");
    string updated = await ApplyAsync(actions[0]);
    Expect.Equal(expected, updated, because);
  }

  private static async Task<string> ApplyAsync(CodeAction action)
  {
    ImmutableArray<CodeActionOperation> operations = await action.GetOperationsAsync(CancellationToken.None);
    ApplyChangesOperation apply = operations.OfType<ApplyChangesOperation>().Single();
    Document document = apply.ChangedSolution.Projects.Single().Documents.Single();
    SourceText text = await document.GetTextAsync();
    return text.ToString();
  }

  private static async Task<Solution> ApplyFixAllAsync(Loaded loaded, FixAllScope scope)
  {
    CommentRegionCodeFixProvider provider = new();
    FixAllProvider fixAll = provider.GetFixAllProvider();
    FixAllContext fixAllContext = new(
      loaded.Trigger,
      provider,
      scope,
      CommentRegionCodeFixProvider.EquivalenceKey,
      [CommentRegionAnalyzer.OutsideRegionDiagnosticId],
      new MapDiagnosticProvider(loaded.Diagnostics),
      CancellationToken.None);
    CodeAction? action = await fixAll.GetFixAsync(fixAllContext);
    if (action is null) throw new InvalidOperationException($"No fix-all action for {scope}.");

    ImmutableArray<CodeActionOperation> operations = await action.GetOperationsAsync(CancellationToken.None);
    ApplyChangesOperation apply = operations.OfType<ApplyChangesOperation>().FirstOrDefault()
      ?? throw new InvalidOperationException($"Fix-all for {scope} returned no edit ({operations.Length} operations).");
    return apply.ChangedSolution;
  }

  private static async Task<string> TextAsync(Solution solution, DocumentId id)
  {
    SourceText text = await solution.GetDocument(id)!.GetTextAsync();
    return text.ToString();
  }

  private sealed record Loaded(
    Solution Solution,
    Document Trigger,
    Dictionary<DocumentId, ImmutableArray<Diagnostic>> Diagnostics);

  private sealed class MapDiagnosticProvider : FixAllContext.DiagnosticProvider
  {
    private readonly Dictionary<DocumentId, ImmutableArray<Diagnostic>> Diagnostics;

    public MapDiagnosticProvider(Dictionary<DocumentId, ImmutableArray<Diagnostic>> diagnostics)
    {
      Diagnostics = diagnostics;
    }

    public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken)
    {
      cancellationToken.ThrowIfCancellationRequested();
      return Task.FromResult(For(document));
    }

    public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken)
    {
      cancellationToken.ThrowIfCancellationRequested();
      return Task.FromResult<IEnumerable<Diagnostic>>([]);
    }

    public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken)
    {
      cancellationToken.ThrowIfCancellationRequested();
      List<Diagnostic> found = [];
      foreach (Document document in project.Documents)
      {
        found.AddRange(For(document));
      }

      return Task.FromResult<IEnumerable<Diagnostic>>(found);
    }

    private IEnumerable<Diagnostic> For(Document document) =>
      Diagnostics.TryGetValue(document.Id, out ImmutableArray<Diagnostic> found) ? found : [];
  }
}
