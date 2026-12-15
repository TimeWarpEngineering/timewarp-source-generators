#region Purpose
// TWA0055 code-fix cases: exact output for each shape the fix rewrites.
#endregion

#region Design
// The table rows share one base class (Wrap). Only the override text differs.
// Indent is written with spaces in the member strings so the comparison does not depend on
// raw-string dedent. The omitted-optional row uses its own base, so base.SaveAsync() binds
// to the method that declares the optional CancellationToken. The same-count overload row
// leaves that overload untouched and inserts the overridden call.
// Every row goes through OverrideCallsBaseCodeFixHarness.AssertFixAsync: the source compiles
// before and after, the output is exact, TWA0055 clears, and one base call remains. A
// parenthesized call statement or async arrow body such as (base.SaveAsync()) is CS0201, so
// it has no row here. The parenthesized ConfigureAwait receiver row covers parentheses in a
// valid statement.
// Comment, indentation, line-ending, fix-all, and withheld cases live in
// OverrideCallsBaseCodeFixFidelityTests.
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
      "async expression body discards the base task",
      """
        public override async System.Threading.Tasks.Task SaveAsync() => base.SaveAsync();
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync() => await base.SaveAsync();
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
      """),
    (
      "ref readonly is forwarded as in",
      """
        public override void Peek(ref readonly int value)
        {
          Write();
        }
      """,
      """
        public override void Peek(ref readonly int value)
        {
          base.Peek(in value);
          Write();
        }
      """),
    (
      "generic method",
      """
        public override void Store<TItem>(TItem item)
        {
        }
      """,
      """
        public override void Store<TItem>(TItem item)
        {
          base.Store<TItem>(item);
        }
      """),
    (
      "discarded ConfigureAwait chain",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          base.SaveAsync().ConfigureAwait(false);
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await base.SaveAsync().ConfigureAwait(false);
        }
      """),
    (
      "discarded ValueTask ConfigureAwait chain",
      """
        public override async System.Threading.Tasks.ValueTask ResetAsync()
        {
          (base.ResetAsync()).ConfigureAwait(false);
        }
      """,
      """
        public override async System.Threading.Tasks.ValueTask ResetAsync()
        {
          await (base.ResetAsync()).ConfigureAwait(false);
        }
      """),
    (
      "discarded ConfigureAwaitOptions chain",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          base.SaveAsync().ConfigureAwait(System.Threading.Tasks.ConfigureAwaitOptions.None);
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await base.SaveAsync().ConfigureAwait(System.Threading.Tasks.ConfigureAwaitOptions.None);
        }
      """),
    (
      "async expression body discards the ConfigureAwait chain",
      """
        public override async System.Threading.Tasks.Task SaveAsync() => base.SaveAsync().ConfigureAwait(false);
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync() => await base.SaveAsync().ConfigureAwait(false);
      """),
    (
      "ConfigureAwait chain only in a local function",
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          void Local()
          {
            base.SaveAsync().ConfigureAwait(false);
          }

          Local();
          await WriteAsync();
        }
      """,
      """
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await base.SaveAsync();
          void Local()
          {
            base.SaveAsync().ConfigureAwait(false);
          }

          Local();
          await WriteAsync();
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
      int[] counts = await OverrideCallsBaseCodeFixHarness.ActionCountsAsync(Wrap(member));
      Expect.Equal(1, counts.Length, "One TWA0055 diagnostic.");
      Expect.Equal(0, counts[0], "No fix for a non-async Task or ValueTask override.");
    }
  }

  public static async Task Shapes_Should_MatchExactOutput()
  {
    List<string> failures = [];
    foreach ((string name, string before, string after) in Shapes)
    {
      await OverrideCallsBaseCodeFixHarness.AssertFixAsync(name, Wrap(before), Wrap(after), failures);
    }

    await OverrideCallsBaseCodeFixHarness.AssertFixAsync(
      "omitted optional argument",
      OptionalArgumentSource("base.SaveAsync();"),
      OptionalArgumentSource("await base.SaveAsync();"),
      failures);

    if (failures.Count > 0)
    {
      throw new InvalidOperationException(string.Join("\n", failures));
    }
  }

  /// <summary>The shared base class followed by the members of a Widget subclass.</summary>
  internal static string Wrap(string members) =>
    """
    namespace Sample;

    public class BaseWidget
    {
      public virtual void Save()
      {
      }

      public virtual void Close()
      {
      }

      public virtual void Update(ref int left, out int middle, in int right)
      {
        middle = left;
      }

      public virtual void Peek(ref readonly int value)
      {
      }

      public virtual void Store<TItem>(TItem item)
      {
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
