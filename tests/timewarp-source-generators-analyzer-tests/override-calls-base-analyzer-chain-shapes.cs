#region Purpose
// TWA0055 shape rows for ConfigureAwait chains, opt-out attribute names, and framework overrides.
#endregion

#region Design
// Split from OverrideCallsBaseAnalyzerShapes so each file stays under the line cap. The runner
// reads both tables. A discarded framework ConfigureAwait on the base task does not count.
// Awaited, assigned, discard-assigned, and argument uses count. A ConfigureAwait the user
// declared is not looked through. Nested functions are boundaries.
// Opt-out rows: only the exact simple name OmitsBaseCallAttribute with a reason exempts. A
// look-alike whose name ends with it reports. The match is by simple name, so the same name
// in another namespace still exempts.
// System.Object rows pin that a value-returning Object override and a destructor are out,
// which is what the removed declared-on-Object walk used to guard.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class OverrideCallsBaseAnalyzerChainShapes
{
  internal static readonly OverrideCallsBaseAnalyzerShapes.Shape[] All =
  [
    new("discarded ConfigureAwait in an async override", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync()
      {
        base.SaveAsync().ConfigureAwait(false);
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("discarded ConfigureAwait in a non-async override", Derived(
      """
      public override System.Threading.Tasks.Task SaveAsync()
      {
        base.SaveAsync().ConfigureAwait(false);
        return System.Threading.Tasks.Task.CompletedTask;
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("discarded ValueTask ConfigureAwait", Derived(
      """
      public override async System.Threading.Tasks.ValueTask ResetAsync()
      {
        base.ResetAsync().ConfigureAwait(false);
      }
      """), ["ResetAsync"], "BaseWidget"),
    new("discarded ConfigureAwaitOptions overload", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync()
      {
        base.SaveAsync().ConfigureAwait(System.Threading.Tasks.ConfigureAwaitOptions.None);
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("parenthesized ConfigureAwait receiver", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync()
      {
        (base.SaveAsync()).ConfigureAwait(false);
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("parenthesized ConfigureAwait chain", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync()
      {
        (base.SaveAsync().ConfigureAwait(false));
      }
      """), ["SaveAsync"], "BaseWidget", AllowCompileErrors: true),
    new("async expression body discards the ConfigureAwait chain", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync() => base.SaveAsync().ConfigureAwait(false);
      """), ["SaveAsync"], "BaseWidget"),
    new("awaited ConfigureAwait chain counts", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync()
      {
        await base.SaveAsync().ConfigureAwait(false);
      }
      """), [], ""),
    new("assigned ConfigureAwait chain counts", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync()
      {
        System.Runtime.CompilerServices.ConfiguredTaskAwaitable awaitable = base.SaveAsync().ConfigureAwait(false);
        await awaitable;
      }
      """), [], ""),
    new("discard-assigned ConfigureAwait chain counts", Derived(
      """
      public override System.Threading.Tasks.Task SaveAsync()
      {
        _ = base.SaveAsync().ConfigureAwait(false);
        return System.Threading.Tasks.Task.CompletedTask;
      }
      """), [], ""),
    new("ConfigureAwait chain passed as an argument counts", Derived(
      """
      public override System.Threading.Tasks.Task SaveAsync()
      {
        Keep(base.SaveAsync().ConfigureAwait(false));
        return System.Threading.Tasks.Task.CompletedTask;
      }

      private static void Keep(System.Runtime.CompilerServices.ConfiguredTaskAwaitable awaitable)
      {
      }
      """), [], ""),
    new("a user ConfigureAwait is not looked through", Derived(
      """
      public override System.Threading.Tasks.Task SaveAsync()
      {
        base.SaveAsync().ConfigureAwait(1);
        return System.Threading.Tasks.Task.CompletedTask;
      }
      """) + "\n" +
      """
      public static class TaskMarkers
      {
        public static void ConfigureAwait(this System.Threading.Tasks.Task task, int marker)
        {
        }
      }
      """, [], ""),
    new("ConfigureAwait chain only in a local function", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync()
      {
        async System.Threading.Tasks.Task Local()
        {
          await base.SaveAsync().ConfigureAwait(false);
        }

        await System.Threading.Tasks.Task.CompletedTask;
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("ConfigureAwait chain only in a lambda", Derived(
      """
      public override async System.Threading.Tasks.Task SaveAsync()
      {
        System.Func<System.Threading.Tasks.Task> later = async () => await base.SaveAsync().ConfigureAwait(false);
        await later();
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("suffixed attribute look-alike still reports", Derived(
      """
      [NotOmitsBaseCall("base stays empty")]
      public override void Save()
      {
      }

      [FooOmitsBaseCall("base stays empty")]
      public override void Close()
      {
      }
      """) + "\n" + LookAlike("NotOmitsBaseCallAttribute") + "\n" + LookAlike("FooOmitsBaseCallAttribute"),
      ["Save", "Close"], "BaseWidget"),
    new("exact attribute name in another namespace exempts", Derived(
      """
      [OmitsBaseCall("base stays empty")]
      public override void Save()
      {
      }
      """) + "\n" + LookAlike("OmitsBaseCallAttribute"), [], ""),
    new("attribute with a null reason", Derived(
      """
      [TimeWarp.SourceGenerators.OmitsBaseCall(null)]
      public override void Save()
      {
      }
      """), ["Save"], "BaseWidget"),
    new("System.Object overrides",
      """
      namespace Sample;

      public class Widget
      {
        ~Widget()
        {
        }

        public override bool Equals(object obj) => ReferenceEquals(this, obj);

        public override int GetHashCode() => 1;

        public override string ToString() => "widget";
      }
      """, [], ""),
    new("NavigationManager.NavigateToCore", NavigationOverride("NavigateToCore(string uri, NavigationOptions options)"), [], ""),
    new("NavigationManager.SetNavigationLockState", NavigationOverride("SetNavigationLockState(bool value)"), [], ""),
    new("TextWriter.Write", WriterOverride("void Write(char value) { }"), [], ""),
    new("TextWriter.WriteLine", WriterOverride("void WriteLine(string value) { }"), [], ""),
    new("TextWriter.WriteAsync", WriterOverride("Task WriteAsync(char value) => Task.CompletedTask;"), [], ""),
    new("TextWriter.WriteLineAsync", WriterOverride("Task WriteLineAsync(string value) => Task.CompletedTask;"), [], ""),
    new("TextWriter.Flush", WriterOverride("void Flush() { }"), [], ""),
    new("TextWriter.FlushAsync stays checked", WriterOverride("Task FlushAsync() => Task.CompletedTask;"),
      ["FlushAsync"], "TextWriter"),
    new("unrelated TextWriter stays checked",
      """
      namespace Sample;
      public class TextWriter { public virtual void Flush() { } }
      public class Writer : TextWriter { public override void Flush() { } }
      """, ["Flush"], "TextWriter"),
    new("System.Object override chain",
      """
      namespace Sample;

      public class Gadget
      {
        public override string ToString() => "gadget";
      }

      public class Widget : Gadget
      {
        ~Widget()
        {
        }

        public override string ToString() => "widget";
      }
      """, [], "")
  ];

  private static string NavigationOverride(string signature) =>
    $$"""
    namespace Microsoft.AspNetCore.Components;
    public struct NavigationOptions { }
    public abstract class NavigationManager
    {
      protected virtual void {{signature}} => throw new System.NotImplementedException();
    }
    public class Manager : NavigationManager
    {
      protected override void {{signature}} { }
    }
    """;

  private static string WriterOverride(string member) =>
    $$"""
    using System.Threading.Tasks;
    public abstract class Writer : System.IO.TextWriter
    {
      public override {{member}}
    }
    """;

  private static string Derived(string members) =>
    OverrideCallsBaseAnalyzerShapes.WithBase(
      "public class Widget : BaseWidget\n{\n"
      + string.Join("\n", members.Split('\n').Select(line => line.Length == 0 ? line : "  " + line))
      + "\n}\n");

  private static string LookAlike(string name) =>
    "public sealed class " + name + " : System.Attribute\n{\n  public " + name + "(string reason)\n  {\n  }\n}\n";
}
