#region Purpose
// TWA0023 (TypeStemIdentifierAnalyzer): what each action costs, and what share of the parameter
// action the per-parameter implicit-interface lookup (RR-stem-04) is.
#endregion

#region Design
// The wrapped analyzer gives the real per-action cost. The lookup is private, so its cost is priced
// with a copy of ImplementsInterfaceMemberImplicitly (same calls, same order) run over the same
// parameter symbols: once per parameter that reaches it (today) and once per distinct method (the
// proposed hoist). Reaching parameters are those ShouldSkipParameter does not drop before the lookup
// (the checks above line 270 at the measured commit), replicated here in the same order.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal static class Twa0023Measurements
{
  public static void Run(IReadOnlyList<InputSet> inputs)
  {
    Measurement.Line("\n### TWA0023 (TypeStemIdentifierAnalyzer)");
    List<AnalyzerRunResult> results = [];
    foreach (InputSet input in inputs)
    {
      results.Add(AnalyzerRun.Measure("all actions", static () => new TypeStemIdentifierAnalyzer(), input, CountingOptionsProvider.ForRoot(input.Root)));
    }

    AnalyzerRun.Table("TWA0023 actions", results);

    List<Sample> lookups = [];
    Measurement.Line("\n#### TWA0023 implicit-interface lookup: per parameter (today) vs per method (hoist)\n");
    Measurement.Line("| Input | Parameters reaching the lookup | Distinct methods | Parameters per method |");
    Measurement.Line("|---|---:|---:|---:|");
    foreach (InputSet input in inputs)
    {
      CSharpCompilation compilation = input.Compile();
      List<IMethodSymbol> perParameter = ReachingMethods(compilation);
      IMethodSymbol[] perMethod = [.. perParameter.Distinct<IMethodSymbol>(SymbolEqualityComparer.Default)];
      Measurement.Line(string.Create(
        CultureInfo.InvariantCulture,
        $"| {input.Name} | {perParameter.Count} | {perMethod.Length} | {(perMethod.Length == 0 ? 0 : (double)perParameter.Count / perMethod.Length):F2} |"));
      lookups.Add(Measurement.Run($"{input.Name}: per parameter", Math.Max(1, perParameter.Count), () => LookupAll(perParameter)));
      lookups.Add(Measurement.Run($"{input.Name}: per method", Math.Max(1, perParameter.Count), () => LookupAll(perMethod)));
    }

    Measurement.Table("Lookup cost over one analysis (ops = reaching parameters, so per-method rows show the amortized cost)", lookups);
  }

  private static int LookupAll(IEnumerable<IMethodSymbol> methods)
  {
    int implementations = 0;
    foreach (IMethodSymbol method in methods)
    {
      if (ImplementsInterfaceMemberImplicitly(method)) implementations++;
    }

    return implementations;
  }

  private static List<IMethodSymbol> ReachingMethods(CSharpCompilation compilation)
  {
    List<IMethodSymbol> methods = [];
    foreach (SyntaxTree tree in compilation.SyntaxTrees)
    {
      SemanticModel model = compilation.GetSemanticModel(tree);
      foreach (ParameterSyntax syntax in tree.GetRoot().DescendantNodes().OfType<ParameterSyntax>())
      {
        if (syntax.Identifier.IsKind(SyntaxKind.None)) continue;
        if (model.GetDeclaredSymbol(syntax) is not IParameterSymbol parameter) continue;
        if (ReachesLookup(parameter) is IMethodSymbol method) methods.Add(method);
      }
    }

    return methods;
  }

  private static IMethodSymbol? ReachesLookup(IParameterSymbol parameter)
  {
    if (parameter.IsDiscard || parameter.IsImplicitlyDeclared) return null;
    if (parameter.Name.Length > 0 && parameter.Name[0] == '<') return null;
    if (parameter.ContainingSymbol is IPropertySymbol { IsIndexer: true }) return null;
    if (parameter.ContainingSymbol is INamedTypeSymbol { IsExtension: true }) return null;
    if (parameter.ContainingSymbol is not IMethodSymbol method) return null;
    if (method.IsExtensionMethod && parameter.Ordinal == 0) return null;
    if (method.PartialDefinitionPart is not null) return null;
    if (method.MethodKind == MethodKind.Constructor && method.PartialImplementationPart is not null) return null;
    if (method.IsOverride) return null;
    if (method.ExplicitInterfaceImplementations.Length > 0) return null;
    return method;
  }

  // Copy of TypeStemIdentifierAnalyzer.ImplementsInterfaceMemberImplicitly at the measured commit.
  private static bool ImplementsInterfaceMemberImplicitly(ISymbol member)
  {
    if (member.DeclaredAccessibility != Accessibility.Public) return false;

    INamedTypeSymbol? containingType = member.ContainingType;
    if (containingType is null || containingType.TypeKind == TypeKind.Interface) return false;

    foreach (INamedTypeSymbol interfaceType in containingType.AllInterfaces)
    {
      foreach (ISymbol interfaceMember in interfaceType.GetMembers(member.Name))
      {
        ISymbol? implementation = containingType.FindImplementationForInterfaceMember(interfaceMember);
        if (SymbolEqualityComparer.Default.Equals(implementation, member))
          return true;
      }
    }

    return false;
  }
}
