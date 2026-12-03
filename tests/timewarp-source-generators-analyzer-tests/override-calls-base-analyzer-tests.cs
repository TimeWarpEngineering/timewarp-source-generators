#region Purpose
// TWA0055 cases: missing base calls, calls that count, and the two exemptions.
#endregion

#region Design
// One table, one row per shape from task 050. A referenced-assembly row emits a library so the
// base body is not in the compilation. The attribute stub is matched by simple name because
// CompilationWithAnalyzers does not run the marker generator. The exemption key names the base
// method, Namespace.Type.Method, with generic arity dropped.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class OverrideCallsBaseAnalyzerTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("descriptor is warning and on by default", Descriptor_Should_BeWarningEnabledByDefault),
    ("shapes match the table", Shapes_Should_MatchTheTable)
  ];

  private const string AttributeStub =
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

  private static readonly MetadataReference BaseLibrary =
    AnalyzerTestDriver.EmitLibrary("BaseLib", ReferencedBase);

  private static readonly Shape[] Shapes =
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
    new("editorconfig exemption", WithBase(
      """
      public class Widget : BaseWidget
      {
        public override void Save()
        {
        }

        public override void Close()
        {
        }
      }
      """), ["Close"], "BaseWidget", Config: new Dictionary<string, string>
      {
        [OverrideCallsBaseAnalyzer.ExemptMethodsOptionKey] = "global::Sample.BaseWidget.Save"
      }),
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
      """, [], "", Config: new Dictionary<string, string>
      {
        [OverrideCallsBaseAnalyzer.ExemptMethodsOptionKey] = "Sample.Box.Reset"
      }),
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
      """, [], "", Config: new Dictionary<string, string>
      {
        [OverrideCallsBaseAnalyzer.ExemptMethodsOptionKey] = "Sample.Outer.Inner.Save"
      }),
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

  public static Task Descriptor_Should_BeWarningEnabledByDefault()
  {
    DiagnosticDescriptor descriptor = new OverrideCallsBaseAnalyzer().SupportedDiagnostics.Single();
    Expect.Equal(OverrideCallsBaseAnalyzer.DiagnosticId, descriptor.Id, "Id stays TWA0055.");
    Expect.True(descriptor.IsEnabledByDefault, "TWA0055 ships on.");
    Expect.Equal(DiagnosticSeverity.Warning, descriptor.DefaultSeverity, "Default severity is warning.");
    Expect.Equal("Usage", descriptor.Category, "Category is Usage.");
    return Task.CompletedTask;
  }

  public static async Task Shapes_Should_MatchTheTable()
  {
    List<string> failures = [];
    foreach (Shape shape in Shapes)
    {
      try
      {
        await AssertShapeAsync(shape);
      }
      catch (Exception exception)
      {
        failures.Add(shape.Name + ": " + exception.Message);
      }
    }

    if (failures.Count > 0)
    {
      throw new InvalidOperationException(string.Join("\n", failures));
    }
  }

  private static async Task AssertShapeAsync(Shape shape)
  {
    MetadataReference[]? references = shape.ReferencedBase ? [BaseLibrary] : null;
    ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestDriver.AnalyzeAsync(
      new OverrideCallsBaseAnalyzer(),
      [("/src/omits-base-call-attribute.cs", AttributeStub), (shape.Path, shape.Source)],
      analyzerConfig: shape.Config,
      extraReferences: references);

    Diagnostic[] reported = [.. diagnostics.Where(diagnostic => diagnostic.Location.SourceTree?.FilePath == shape.Path)];
    if (shape.Reported.Length == 0)
    {
      Expect.Equal(0, reported.Length, shape.Name + " reports nothing.");
      return;
    }

    Expect.Equal(shape.Reported.Length, reported.Length, shape.Name + " report count.");
    HashSet<string> names = [];
    foreach (Diagnostic diagnostic in reported)
    {
      TextSpan span = diagnostic.Location.SourceSpan;
      string identifier = shape.Source.Substring(span.Start, span.Length);
      names.Add(identifier);
      Expect.Contains(identifier, diagnostic.GetMessage(), shape.Name + " names the method.");
      Expect.Contains(shape.BaseType, diagnostic.GetMessage(), shape.Name + " names the base type.");
    }

    foreach (string expected in shape.Reported)
    {
      Expect.True(names.Contains(expected), shape.Name + " reports " + expected + ".");
    }
  }

  private static string WithBase(string derived) =>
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

  private sealed record Shape(
    string Name,
    string Source,
    string[] Reported,
    string BaseType,
    string Path = "/src/widget.cs",
    Dictionary<string, string>? Config = null,
    bool ReferencedBase = false);
}
