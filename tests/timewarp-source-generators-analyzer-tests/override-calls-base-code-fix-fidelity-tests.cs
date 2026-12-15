#region Purpose
// TWA0055 code-fix fidelity: comments, indentation, line endings, fix-all, and withheld edits.
#endregion

#region Design
// Rows are written with a two-space indent and LF. Reindent turns each leading two-space step
// into a tab or four spaces, and CRLF rewrites every line ending, so one row checks several
// file styles. Each converted pair goes through the same harness check as the shape table:
// exact output, compiles before and after, TWA0055 clears, and one base call remains.
// Exact output also proves the text outside the edit is unchanged.
// Withheld rows put a discarded base call where await is illegal (inside lock). The fix offers
// no action there, and fix-all leaves that override as it was while fixing the others.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class OverrideCallsBaseCodeFixFidelityTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("fix keeps comments, indentation, and line endings", Fidelity_Should_KeepTextAndStyle),
    ("fix-all edits several overrides and skips an illegal one", FixAll_Should_EditEachSafeOverride),
    ("fix is withheld where await is illegal", IllegalAwait_Should_OfferNoFix)
  ];

  private static readonly (string Name, string Before, string After)[] Rows =
  [
    (
      "trailing comment on the open brace",
      """
        public override void Save()
        { // note
          Write();
        }
      """,
      """
        public override void Save()
        { // note
          base.Save();
          Write();
        }
      """),
    (
      "comment line before the first statement",
      """
        public override void Save()
        {
          // first
          Write();
        }
      """,
      """
        public override void Save()
        {
          base.Save();
          // first
          Write();
        }
      """),
    (
      "statement on the open brace line",
      """
        public override void Save()
        { /* keep */ Write();
          Write();
        }
      """,
      """
        public override void Save()
        {
          base.Save();
          /* keep */ Write();
          Write();
        }
      """),
    (
      "single-line block with comments",
      """
        public override void Save() { /* keep */ Write(); /* end */ } // after
      """,
      """
        public override void Save()
        {
          base.Save();
          /* keep */ Write(); /* end */
        } // after
      """),
    (
      "empty block",
      """
        public override void Close()
        {
        }
      """,
      """
        public override void Close()
        {
          base.Close();
        }
      """),
    (
      "arrow body with comments",
      """
        public override void Save() => /* keep */ Write(); // after
      """,
      """
        public override void Save()
        {
          base.Save();
          /* keep */ Write();
        } // after
      """),
    (
      "arrow on its own line",
      """
        public override void Save()
          // why
          => Write();
      """,
      """
        public override void Save()
          // why
        {
          base.Save();
          Write();
        }
      """),
    (
      "arrow body ending in a line comment",
      """
        public override void Save() => Write() // why
          ;
      """,
      """
        public override void Save()
        {
          base.Save();
          Write() // why
          ;
        }
      """),
    (
      "async multi-line block",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await WriteAsync(); // keep
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await base.SaveAsync();
          await WriteAsync(); // keep
        }
      """)
  ];

  private const string FixAllBefore =
    """
      private readonly object gate = new();

      public override void Save() { Write(); }

      public override void Close() => Write();

      public override async System.Threading.Tasks.Task SaveAsync()
      {
        lock (gate)
        {
          base.SaveAsync();
        }

        await WriteAsync();
      }

      public override async System.Threading.Tasks.ValueTask ResetAsync()
      {
        base.ResetAsync().ConfigureAwait(false);
      }
    """;

  private const string FixAllAfter =
    """
      private readonly object gate = new();

      public override void Save()
      {
        base.Save();
        Write();
      }

      public override void Close()
      {
        base.Close();
        Write();
      }

      public override async System.Threading.Tasks.Task SaveAsync()
      {
        lock (gate)
        {
          base.SaveAsync();
        }

        await WriteAsync();
      }

      public override async System.Threading.Tasks.ValueTask ResetAsync()
      {
        await base.ResetAsync().ConfigureAwait(false);
      }
    """;

  public static async Task Fidelity_Should_KeepTextAndStyle()
  {
    List<string> failures = [];
    foreach ((string name, string before, string after) in Rows)
    {
      string source = OverrideCallsBaseCodeFixTests.Wrap(before);
      string expected = OverrideCallsBaseCodeFixTests.Wrap(after);
      await OverrideCallsBaseCodeFixHarness.AssertFixAsync(name, source, expected, failures);
      await OverrideCallsBaseCodeFixHarness.AssertFixAsync(name + " (tabs)", Reindent(source, "\t"), Reindent(expected, "\t"), failures);
      await OverrideCallsBaseCodeFixHarness.AssertFixAsync(name + " (four spaces)", Reindent(source, "    "), Reindent(expected, "    "), failures);
      await OverrideCallsBaseCodeFixHarness.AssertFixAsync(name + " (CRLF)", Crlf(source), Crlf(expected), failures);
      await OverrideCallsBaseCodeFixHarness.AssertFixAsync(
        name + " (tabs, CRLF)",
        Crlf(Reindent(source, "\t")),
        Crlf(Reindent(expected, "\t")),
        failures);
    }

    if (failures.Count > 0)
    {
      throw new InvalidOperationException(string.Join("\n", failures));
    }
  }

  public static async Task FixAll_Should_EditEachSafeOverride()
  {
    List<string> failures = [];
    string source = OverrideCallsBaseCodeFixTests.Wrap(FixAllBefore);
    string expected = OverrideCallsBaseCodeFixTests.Wrap(FixAllAfter);
    await OverrideCallsBaseCodeFixHarness.AssertFixAsync("fix-all", source, expected, failures, fixAll: true);
    await OverrideCallsBaseCodeFixHarness.AssertFixAsync(
      "fix-all (tabs, CRLF)",
      Crlf(Reindent(source, "\t")),
      Crlf(Reindent(expected, "\t")),
      failures,
      fixAll: true);

    if (failures.Count > 0)
    {
      throw new InvalidOperationException(string.Join("\n", failures));
    }
  }

  public static async Task IllegalAwait_Should_OfferNoFix()
  {
    string[] members =
    [
      """
      private readonly object gate = new();

      public override async System.Threading.Tasks.Task SaveAsync()
      {
        lock (gate)
        {
          base.SaveAsync();
        }

        await WriteAsync();
      }
      """,
      """
      private readonly object gate = new();

      public override async System.Threading.Tasks.Task SaveAsync()
      {
        await WriteAsync();
        lock (gate)
        {
          base.SaveAsync().ConfigureAwait(false);
        }
      }
      """
    ];

    foreach (string member in members)
    {
      string source = OverrideCallsBaseCodeFixTests.Wrap(member);
      Expect.Equal(0, OverrideCallsBaseCodeFixHarness.ErrorsOf(source).Length, "The withheld fixture compiles.");
      int[] counts = await OverrideCallsBaseCodeFixHarness.ActionCountsAsync(source);
      Expect.Equal(1, counts.Length, "One TWA0055 diagnostic.");
      Expect.Equal(0, counts[0], "No action when awaiting the discarded call is illegal.");
      Expect.Equal(source, await OverrideCallsBaseCodeFixHarness.FixAllAsync(source), "Fix-all leaves the override unchanged.");
    }
  }

  private static string Reindent(string source, string unit)
  {
    string[] lines = source.Split('\n');
    for (int index = 0; index < lines.Length; index++)
    {
      string line = lines[index];
      int spaces = line.Length - line.TrimStart(' ').Length;
      lines[index] = string.Concat(Enumerable.Repeat(unit, spaces / 2)) + new string(' ', spaces % 2) + line[spaces..];
    }

    return string.Join("\n", lines);
  }

  private static string Crlf(string source) => source.ReplaceLineEndings("\r\n");
}
