#region Purpose
// TWA0055 shape table: one row per body the analyzer accepts or reports.
#endregion

#region Design
// The rows live apart from the runner so the runner file stays under the line cap.
// WithBase supplies the shared base type. A referenced-assembly row points at a
// library so the base body is not in the compilation. The attribute stub is matched
// by simple name because this table does not run the marker generator.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class OverrideCallsBaseAnalyzerShapes
{
  internal const string AttributeStub =
    """
    namespace TimeWarp.SourceGenerators
    {
      [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
      public sealed class OmitsBaseCallAttribute : System.Attribute
      {
        public string Reason { get; }
        public OmitsBaseCallAttribute(string reason) => Reason = reason;
      }
    }
    """;

  private const string ReferencedBase =
    """
    namespace Sample;
    public class BaseWidget
    {
      public virtual void Save()
      {
      }
    }
    """;

  internal static readonly MetadataReference BaseLibrary =
    AnalyzerTestDriver.EmitLibrary("BaseLib", ReferencedBase);

  internal static readonly Shape[] All =
  [
    new("block body", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save()
        {
        }
      }
      """), ["Save"], "BaseWidget"),
    new("block body calls base", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save()
        {
          base.Save();
        }
      }
      """), [], ""),
    new("expression body", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save() => Write();
        public void Write() { }
      }
      """), ["Save"], "BaseWidget"),
    new("expression body calls base", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save() => base.Save();
      }
      """), [], ""),
    new("async", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await System.Threading.Tasks.Task.CompletedTask;
        }
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("await base counts", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          await base.SaveAsync();
        }
      }
      """), [], ""),
    new("return base counts", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override System.Threading.Tasks.Task SaveAsync()
        {
          return base.SaveAsync();
        }
      }
      """), [], ""),
    new("expression body returns the base task", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override System.Threading.Tasks.Task SaveAsync() => base.SaveAsync();
      }
      """), [], ""),
    new("bare task call does not count", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override System.Threading.Tasks.Task SaveAsync()
        {
          base.SaveAsync();
          return System.Threading.Tasks.Task.CompletedTask;
        }
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("parenthesized bare task call does not count", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override System.Threading.Tasks.Task SaveAsync()
        {
          (base.SaveAsync());
          return System.Threading.Tasks.Task.CompletedTask;
        }
      }
      """), ["SaveAsync"], "BaseWidget", AllowCompileErrors: true),
    new("bare async task call does not count", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override async System.Threading.Tasks.Task SaveAsync()
        {
          base.SaveAsync();
        }
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("async expression body discards the base task", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override async System.Threading.Tasks.Task SaveAsync() => base.SaveAsync();
      }
      """), ["SaveAsync"], "BaseWidget"),
    new("async expression body awaits the base task", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override async System.Threading.Tasks.Task SaveAsync() => await base.SaveAsync();
      }
      """), [], ""),
    new("parenthesized async expression body discards the base task", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override async System.Threading.Tasks.Task SaveAsync() => (base.SaveAsync());
      }
      """), ["SaveAsync"], "BaseWidget", AllowCompileErrors: true),
    new("bare ValueTask call does not count", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override System.Threading.Tasks.ValueTask ResetAsync()
        {
          base.ResetAsync();
          return default;
        }
      }
      """), ["ResetAsync"], "BaseWidget"),
    new("base call in a branch", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save(bool flag)
        {
          if (flag)
          {
            base.Save(flag);
          }
        }
      }
      """), [], ""),
    new("base call only in a lambda", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save()
        {
          System.Action action = () => base.Save();
          action();
        }
      }
      """), ["Save"], "BaseWidget"),
    new("base call only in a local function", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save()
        {
          void Local()
          {
            base.Save();
          }

          Local();
        }
      }
      """), ["Save"], "BaseWidget"),
    new("abstract base",
      """
      public abstract class BaseWidget
      {
        public abstract void Save();
      }

      public class Widget : BaseWidget
      {
        public override void Save()
        {
        }
      }
      """, [], ""),
    new("System.Object member",
      """
      public class Widget
      {
        ~Widget()
        {
        }

        public override string ToString() => "widget";
      }
      """, [], ""),
    new("value-returning override", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override int Count() => 2;

        public override System.Threading.Tasks.Task<int> GetAsync()
        {
          return System.Threading.Tasks.Task.FromResult(1);
        }
      }
      """), [], ""),
    new("ValueTask", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override System.Threading.Tasks.ValueTask ResetAsync()
        {
          return default;
        }
      }
      """), ["ResetAsync"], "BaseWidget"),
    new("attribute with a reason", WithBase(
      """
      public class Widget : BaseWidget
      {
        [TimeWarp.SourceGenerators.OmitsBaseCall("base stays empty")]
        public override void Save()
        {
        }
      }
      """), [], ""),
    new("attribute with an empty reason", WithBase(
      """
      public class Widget : BaseWidget
      {
        [TimeWarp.SourceGenerators.OmitsBaseCall("")]
        public override void Save()
        {
        }
      }
      """), ["Save"], "BaseWidget"),
    new("attribute with a whitespace reason", WithBase(
      """
      public class Widget : BaseWidget
      {
        [TimeWarp.SourceGenerators.OmitsBaseCall("   ")]
        public override void Save()
        {
        }
      }
      """), ["Save"], "BaseWidget"),
    new("comma-separated editorconfig exemptions", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save()
        {
        }

        public override void Close()
        {
        }

        public override System.Threading.Tasks.Task SaveAsync() => System.Threading.Tasks.Task.CompletedTask;
      }
      """), ["Close"], "BaseWidget", Config: AnalyzerTestDriver.ParseEditorConfigOption(
        OverrideCallsBaseAnalyzer.ExemptMethodsOptionKey,
        "global::Sample.BaseWidget.Save, Sample.BaseWidget.SaveAsync ; Sample.BaseWidget.Close")),
    new("generic base type",
      """
      namespace Sample;

      public class Box<T>
      {
        public virtual void Reset()
        {
        }
      }

      public class IntBox : Box<int>
      {
        public override void Reset()
        {
        }
      }
      """, ["Reset"], "Box<int>"),
    new("generic base exemption",
      """
      namespace Sample;

      public class Box<T>
      {
        public virtual void Reset()
        {
        }
      }

      public class IntBox : Box<int>
      {
        public override void Reset()
        {
        }
      }
      """, [], "", Config: AnalyzerTestDriver.ParseEditorConfigOption(
        OverrideCallsBaseAnalyzer.ExemptMethodsOptionKey, "Sample.Box.Reset")),
    new("nested base exemption",
      """
      namespace Sample;

      public class Outer
      {
        public class Inner
        {
          public virtual void Save()
          {
          }
        }
      }

      public class Widget : Outer.Inner
      {
        public override void Save()
        {
        }
      }
      """, [], "", Config: AnalyzerTestDriver.ParseEditorConfigOption(
        OverrideCallsBaseAnalyzer.ExemptMethodsOptionKey, "Sample.Outer.Inner.Save")),
    new("base in a referenced assembly",
      """
      namespace Sample;

      public class Widget : BaseWidget
      {
        public override void Save()
        {
        }
      }
      """, ["Save"], "BaseWidget", ReferencedBase: true),
    new("base call binds to a referenced assembly",
      """
      namespace Sample;

      public class Widget : BaseWidget
      {
        public override void Save()
        {
          base.Save();
        }
      }
      """, [], "", ReferencedBase: true),
    new("generated file name", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save()
        {
        }
      }
      """), [], "", Path: "/src/widget.g.cs"),
    new("generated header",
      """
      // <auto-generated/>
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
      """, [], "")
  ];

  internal static string WithBase(string derived) =>
    """
    namespace Sample;

    public class BaseWidget
    {
      public virtual void Save()
      {
      }

      public virtual void Save(bool flag)
      {
      }

      public virtual void Close()
      {
      }

      public virtual System.Threading.Tasks.Task SaveAsync()
      {
        return System.Threading.Tasks.Task.CompletedTask;
      }

      public virtual System.Threading.Tasks.ValueTask ResetAsync()
      {
        return default;
      }

      public virtual int Count() => 1;

      public virtual System.Threading.Tasks.Task<int> GetAsync()
      {
        return System.Threading.Tasks.Task.FromResult(1);
      }

      public void Write()
      {
      }
    }

    """ + derived;

  // Parenthesized expressions used as statements intentionally exercise recovery from CS0201.
  internal sealed record Shape(
    string Name,
    string Source,
    string[] Reported,
    string BaseType,
    string Path = "/src/widget.cs",
    Dictionary<string, string>? Config = null,
    bool ReferencedBase = false,
    bool AllowCompileErrors = false);
}
