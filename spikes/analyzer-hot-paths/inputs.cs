#region Purpose
// Builds the measured inputs: synthetic worst cases and real TimeWarp source trees, compiled against
// the runtime's own assemblies.
#endregion

#region Design
// Synthetic inputs are deterministic (no randomness) so a rerun measures the same trees. Paths sit
// under /repo/src/ with ProjectDir and RepositoryRoot set to /repo/, as the package props set them.
// Real inputs are every *.cs below a directory, skipping bin/, obj/ and .git/. The compilation has the
// runtime's trusted platform assemblies plus an implicit-usings tree under obj/, so in-repo symbols
// (interfaces, methods, parameters) bind; types from NuGet packages stay error types. That is enough
// for the measured analyzers: TW0001, TW0007 and TWA0004 read syntax and options, and TWA0023's
// interface lookup walks in-source interfaces.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal sealed record InputSet(string Name, string Root, ImmutableArray<SyntaxTree> Trees)
{
  public CSharpCompilation Compile() => Inputs.Compile(Trees);
}

internal static class Inputs
{
  public const string SyntheticRoot = "/repo/";

  public static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Preview);

  private static readonly string[] BclNamespaces =
  [
    "System", "System.Buffers", "System.Collections", "System.Collections.Concurrent", "System.Collections.Generic",
    "System.Collections.Immutable", "System.Collections.ObjectModel", "System.ComponentModel", "System.Diagnostics",
    "System.Diagnostics.CodeAnalysis", "System.Globalization", "System.IO", "System.IO.Compression", "System.Linq",
    "System.Linq.Expressions", "System.Net", "System.Net.Http", "System.Net.Sockets", "System.Numerics", "System.Reflection",
    "System.Resources", "System.Runtime.CompilerServices", "System.Runtime.InteropServices", "System.Security",
    "System.Security.Cryptography", "System.Text", "System.Text.Encodings.Web", "System.Text.Json",
    "System.Text.RegularExpressions", "System.Threading", "System.Threading.Channels", "System.Threading.Tasks",
    "System.Timers", "System.Xml", "System.Xml.Linq", "System.Web", "System.Runtime", "System.Memory",
    "System.Data", "System.Data.Common"
  ];

  private static readonly Lazy<ImmutableArray<MetadataReference>> References = new(LoadReferences);

  private const string ImplicitUsings =
    """
    global using System;
    global using System.Collections.Generic;
    global using System.IO;
    global using System.Linq;
    global using System.Net.Http;
    global using System.Threading;
    global using System.Threading.Tasks;
    """;

  public static CSharpCompilation Compile(IEnumerable<SyntaxTree> trees) =>
    CSharpCompilation.Create(
      "HotPathsMeasured",
      trees,
      References.Value,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

  public static SyntaxTree Parse(string path, string source) =>
    CSharpSyntaxTree.ParseText(SourceText.From(source, Encoding.UTF8), ParseOptions, path);

  /// <summary>Every *.cs below <paramref name="directory"/>, plus implicit usings under obj/.</summary>
  public static InputSet Real(string name, string directory)
  {
    string root = Path.GetFullPath(directory).Replace('\\', '/').TrimEnd('/') + "/";
    List<SyntaxTree> trees = [];
    foreach (string file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
    {
      string normalized = file.Replace('\\', '/');
      if (normalized.Contains("/bin/", StringComparison.Ordinal)
          || normalized.Contains("/obj/", StringComparison.Ordinal)
          || normalized.Contains("/.git/", StringComparison.Ordinal))
      {
        continue;
      }

      trees.Add(Parse(normalized, File.ReadAllText(file)));
    }

    trees.Add(Parse(root + "obj/implicit-usings.g.cs", ImplicitUsings));
    return new InputSet(name, root, [.. trees]);
  }

  /// <summary><paramref name="count"/> small files, every third one PascalCase so TW0001 reports it.</summary>
  public static InputSet ManyTrees(int count)
  {
    SyntaxTree[] trees = new SyntaxTree[count];
    for (int index = 0; index < count; index++)
    {
      string fileName = index % 3 == 0 ? $"Feature{index}Widget.cs" : $"feature-{index}-widget.cs";
      string source =
        $$"""
        #region Purpose
        // Synthetic file {{index}}.
        #endregion

        namespace Sample.Features;

        public sealed class Feature{{index}}Widget
        {
          public int Value { get; set; }

          public int Twice() => Value * 2;
        }
        """;
      trees[index] = Parse($"{SyntheticRoot}src/features/{fileName}", source);
    }

    return new InputSet($"synthetic {count} trees", SyntheticRoot, [.. trees]);
  }

  /// <summary><paramref name="files"/> files, each with <paramref name="usingsPerFile"/> plain usings.</summary>
  public static InputSet ImportHeavy(int files, int usingsPerFile)
  {
    SyntaxTree[] trees = new SyntaxTree[files];
    for (int index = 0; index < files; index++)
    {
      StringBuilder builder = new();
      builder.AppendLine("#region Purpose").AppendLine("// Synthetic import-heavy file.").AppendLine("#endregion").AppendLine();
      for (int usingIndex = 0; usingIndex < usingsPerFile; usingIndex++)
      {
        builder.Append("using ").Append(BclNamespaces[usingIndex % BclNamespaces.Length]).AppendLine(";");
      }

      builder.AppendLine().AppendLine("namespace Sample.Imports;").AppendLine()
        .Append("public sealed class Importer").Append(index.ToString(CultureInfo.InvariantCulture)).AppendLine(" { }");
      trees[index] = Parse($"{SyntheticRoot}src/imports/importer-{index}.cs", builder.ToString());
    }

    return new InputSet($"synthetic {files} files x {usingsPerFile} usings", SyntheticRoot, [.. trees]);
  }

  /// <summary>
  /// One type implementing <paramref name="interfaces"/> interfaces. Each interface declares
  /// <paramref name="membersPerInterface"/> methods with <paramref name="parameters"/> parameters.
  /// With <paramref name="sameName"/> every interface method is an overload of Handle (the request-handler
  /// shape), so GetMembers(name) returns a member from every interface; otherwise names are unique.
  /// The class also declares as many public methods that implement nothing (the full scan, no match).
  /// </summary>
  public static InputSet InterfaceHeavy(int interfaces, int membersPerInterface, int parameters, bool sameName)
  {
    StringBuilder builder = new();
    builder.AppendLine("#region Purpose").AppendLine("// Synthetic interface-heavy file.").AppendLine("#endregion").AppendLine();
    builder.AppendLine("namespace Sample.Contracts;").AppendLine();
    for (int interfaceIndex = 0; interfaceIndex < interfaces; interfaceIndex++)
    {
      builder.Append("public sealed class Request").Append(interfaceIndex).AppendLine(" { }");
      builder.Append("public interface IContract").Append(interfaceIndex).AppendLine().AppendLine("{");
      for (int memberIndex = 0; memberIndex < membersPerInterface; memberIndex++)
      {
        builder.Append("  void ").Append(MemberName(interfaceIndex, memberIndex, sameName))
          .Append('(').Append(ParameterList(interfaceIndex, memberIndex, parameters)).AppendLine(");");
      }

      builder.AppendLine("}");
    }

    builder.Append("public sealed class Implementation : ")
      .AppendJoin(", ", Enumerable.Range(0, interfaces).Select(static index => $"IContract{index}"))
      .AppendLine().AppendLine("{");
    for (int interfaceIndex = 0; interfaceIndex < interfaces; interfaceIndex++)
    {
      for (int memberIndex = 0; memberIndex < membersPerInterface; memberIndex++)
      {
        builder.Append("  public void ").Append(MemberName(interfaceIndex, memberIndex, sameName))
          .Append('(').Append(ParameterList(interfaceIndex, memberIndex, parameters)).AppendLine(") { }");
        builder.Append("  public void Own").Append(interfaceIndex).Append('_').Append(memberIndex)
          .Append('(').Append(ParameterList(interfaceIndex, memberIndex, parameters)).AppendLine(") { }");
      }
    }

    builder.AppendLine("}");
    string name = $"synthetic {interfaces} interfaces x {membersPerInterface} members x {parameters} params ({(sameName ? "same-name Handle" : "unique names")})";
    return new InputSet(name, SyntheticRoot, [Parse($"{SyntheticRoot}src/contracts/implementation.cs", builder.ToString())]);
  }

  private static string MemberName(int interfaceIndex, int memberIndex, bool sameName) =>
    sameName ? "Handle" : $"Member{interfaceIndex}_{memberIndex}";

  private static string ParameterList(int interfaceIndex, int memberIndex, int parameters)
  {
    // The first parameter type makes each Handle overload distinct; every name is stem-compliant,
    // so the rows price the checks, not diagnostic creation.
    IEnumerable<string> list = Enumerable.Range(0, parameters).Select(parameterIndex => parameterIndex == 0
      ? $"Request{interfaceIndex} request{interfaceIndex}"
      : $"int value{parameterIndex}");
    return string.Join(", ", list);
  }

  private static ImmutableArray<MetadataReference> LoadReferences()
  {
    string paths = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;
    return
    [
      .. paths.Split(Path.PathSeparator)
        .Where(static path => Path.GetFileName(path).StartsWith("System", StringComparison.Ordinal)
          || Path.GetFileName(path).Equals("netstandard.dll", StringComparison.Ordinal)
          || Path.GetFileName(path).Equals("mscorlib.dll", StringComparison.Ordinal))
        .Select(static path => (MetadataReference)MetadataReference.CreateFromFile(path))
    ];
  }
}
