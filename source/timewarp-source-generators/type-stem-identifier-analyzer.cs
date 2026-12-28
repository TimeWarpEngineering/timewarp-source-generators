#region Purpose
// TWA0023: a named type that already names the role is the identifier (interfaces drop a leading I),
// except where an implemented interface member or a Blazor EventCallback binding fixes the name.
#endregion

#region Design
// Type-stem identity, not casing: HttpClient HttpClient and HttpClient httpClient both pass.
// Match: unwrap Nullable<T> / nullable annotations; skip the skip-set; stem =
// OriginalDefinition.Name (no arity: ILogger<T> → ILogger); strip leading I on interfaces when
// Length > 1, name[0] == 'I', and name[1] is uppercase; identifier must end with the stem
// (OrdinalIgnoreCase). Vendor-prefix clipping (TimeWarpTerminal → Terminal) is attribute-only.
//
// In: fields, properties (not indexers), parameters (methods, ctors, primary ctors, record
// positional, operators, conversions, delegates, lambdas, anonymous methods, local functions),
// locals, out-var / deconstruction / is designations, foreach, catch. Locals via syntax
// (VariableDeclarator / SingleVariableDesignation / ForEachStatement / CatchDeclaration) —
// RegisterSymbolAction does not support SymbolKind.Local.
//
// Parameters have one owner: a SyntaxKind.Parameter node action, so each ParameterSyntax with an
// identifier is checked once at its own identifier. A Parameter symbol action never visits lambda,
// anonymous-method or local-function parameters, and it visits both parts of a partial method.
// Parameters with no syntax (setter value, top-level args, record members) are never visited.
// Operator, conversion and delegate parameters are reported like any method parameter; Design
// names no exemption for them.
//
// Explicit receivers are out: parameter 0 of a classic extension method (IsExtensionMethod) and
// the receiver of an extension(...) block (ContainingSymbol is a named type with IsExtension).
// IParameterSymbol.IsThis is the hidden instance parameter, which has no syntax, so it is not the
// receiver test. Other parameters of extension members, and extension properties, are checked.
//
// Partial pairs report once. A partial method, constructor or property reports on its defining
// declaration (PartialDefinitionPart is null), which is the part the user writes when a generator
// emits the implementation. The implementing part is skipped, so a pair whose parts name a
// parameter differently reports only the defining name. The analyzer driver runs no syntax node
// action inside the defining declaration of a partial constructor, so partial-constructor
// parameters are owned by a NamedType symbol action that reports at the defining ParameterSyntax.
// The Parameter node action skips both constructor parts. The driver drops a diagnostic whose
// location is in generated code, so a generated implementation leaves the definition checked.
//
// Out: method/type/event names, explicit receivers, setter value, discards (`_` identifier;
// IDiscardSymbol is not ILocalSymbol; IParameterSymbol.IsDiscard), implicit/compiler-
// generated, overrides and explicit interface implementations (and their parameters), implicit
// interface implementations (a public property, or a public method's parameters, that
// FindImplementationForInterfaceMember returns for a same-name member of
// ContainingType.AllInterfaces; the interface fixes those names and CA1725 fails a renamed
// parameter), indexers,
// query range variables (rare), tuple element names (no attribute target for opting out),
// anonymous-type members, enum members (named values, not a role of the enum type),
// TypeKind.Error / type parameters / pointers / function pointers / dynamic. Record positional
// parameters: analyze the parameter; skip the synthesized property (IsImplicitlyDeclared or
// declaring syntax is ParameterSyntax) so we do not double-report. A lambda or local function
// inside an override or interface implementation is its own method, so its parameters are checked.
//
// The interface's own declaration is still checked, so a name we own is fixed there and the
// implementations follow. A base-class member that implements an interface only a derived class
// declares is still checked at the base: its ContainingType does not list that interface.
//
// Catch and lambda parameters are in. The rule is on by default; a repo sets severity none to opt out.
// Razor @code is out of v1 (GeneratedCodeAnalysisFlags.None). TWA0009 and TWA0021,
// which make the same choice, live in TimeWarp.Architecture.Analyzers.
// Locals/foreach have no AttributeTargets.Local; their hatch is #pragma or editorconfig.
//
// ImplementsInterfaceMemberImplicitly runs once per parameter, not once per method. Task 055-008
// measured a per-method cache (spikes/analyzer-hot-paths/findings.md): real TimeWarp methods average
// about two checked parameters and GetMembers(name) misses cheaply, so the cache would save under
// 1 ms per full analysis. It only pays on types with dozens of same-name interface members, and it
// would need per-compilation state. Re-measure before caching.
//
// The skip set (types whose name says nothing about the role) lives in TypeStemSkipSet.
//
// Opt-out: [TypeStemIdentifier(reason)] matched by the exact simple name
// TypeStemIdentifierAttribute in any namespace (no ProjectReference to Attributes). A name that
// only ends with it (MyTypeStemIdentifierAttribute) is not the opt-out. Ctor argument 0 must be a
// non-empty non-whitespace constant string; null, empty and "   " still flag TWA0023 (no second id).
#endregion

namespace TimeWarp.SourceGenerators;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeStemIdentifierAnalyzer : DiagnosticAnalyzer
{
  public const string DiagnosticId = "TWA0023";

  private const string OptOutAttributeName = "TypeStemIdentifierAttribute";

  private static readonly DiagnosticDescriptor RuleDiagnosticDescriptor =
    new
    (
      DiagnosticId,
      title: "Identifier does not use the type stem",
      messageFormat: "Identifier '{0}' must end with type stem '{1}' (the type name already names the role; qualify with a prefix if there are two of this type)",
      category: "Naming",
      DiagnosticSeverity.Warning,
      isEnabledByDefault: true,
      description: "For a named type that already names the role, the identifier is the type name (interfaces drop a leading I). Qualify with a prefix and keep the type as the head when there are two of the same type.",
      helpLinkUri: "https://github.com/TimeWarpEngineering/timewarp-source-generators/blob/master/documentation/developer/reference/analyzers/type-stem-identifier-analyzer.md"
    );

  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(RuleDiagnosticDescriptor);

  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSymbolAction(AnalyzeField, SymbolKind.Field);
    context.RegisterSymbolAction(AnalyzeProperty, SymbolKind.Property);
    context.RegisterSymbolAction(AnalyzePartialConstructors, SymbolKind.NamedType);
    context.RegisterSyntaxNodeAction(AnalyzeParameter, SyntaxKind.Parameter);
    context.RegisterSyntaxNodeAction(AnalyzeVariableDeclarator, SyntaxKind.VariableDeclarator);
    context.RegisterSyntaxNodeAction(AnalyzeSingleVariableDesignation, SyntaxKind.SingleVariableDesignation);
    context.RegisterSyntaxNodeAction(AnalyzeForEachStatement, SyntaxKind.ForEachStatement);
    context.RegisterSyntaxNodeAction(AnalyzeCatchDeclaration, SyntaxKind.CatchDeclaration);
  }

  private static void AnalyzeField(SymbolAnalysisContext symbolAnalysisContext)
  {
    IFieldSymbol fieldSymbol = (IFieldSymbol)symbolAnalysisContext.Symbol;
    if (fieldSymbol.IsImplicitlyDeclared) return;
    if (fieldSymbol.ContainingType?.TypeKind == TypeKind.Enum) return;

    Location? location = GetIdentifierLocation(fieldSymbol, symbolAnalysisContext.CancellationToken);
    if (location is null) return;

    AnalyzeIdentifier(fieldSymbol.Type, fieldSymbol.Name, location, fieldSymbol.GetAttributes(), symbolAnalysisContext.Options, symbolAnalysisContext.ReportDiagnostic);
  }

  private static void AnalyzeProperty(SymbolAnalysisContext symbolAnalysisContext)
  {
    IPropertySymbol propertySymbol = (IPropertySymbol)symbolAnalysisContext.Symbol;
    if (propertySymbol.IsIndexer) return;
    if (propertySymbol.IsImplicitlyDeclared) return;
    if (propertySymbol.PartialDefinitionPart is not null) return;
    if (propertySymbol.IsOverride) return;
    if (propertySymbol.ExplicitInterfaceImplementations.Length > 0) return;
    if (ImplementsInterfaceMemberImplicitly(propertySymbol)) return;
    if (propertySymbol.ContainingType?.IsAnonymousType == true) return;
    if (IsRecordPositionalProperty(propertySymbol, symbolAnalysisContext.CancellationToken)) return;

    Location? location = GetIdentifierLocation(propertySymbol, symbolAnalysisContext.CancellationToken);
    if (location is null) return;

    AnalyzeIdentifier(propertySymbol.Type, propertySymbol.Name, location, propertySymbol.GetAttributes(), symbolAnalysisContext.Options, symbolAnalysisContext.ReportDiagnostic);
  }

  private static void AnalyzePartialConstructors(SymbolAnalysisContext symbolAnalysisContext)
  {
    INamedTypeSymbol namedTypeSymbol = (INamedTypeSymbol)symbolAnalysisContext.Symbol;
    HashSet<IMethodSymbol> definitions = new(SymbolEqualityComparer.Default);
    foreach (IMethodSymbol constructorMethodSymbol in namedTypeSymbol.InstanceConstructors)
    {
      IMethodSymbol definitionMethodSymbol = constructorMethodSymbol.PartialDefinitionPart ?? constructorMethodSymbol;
      if (definitionMethodSymbol.PartialImplementationPart is null) continue;
      if (!definitions.Add(definitionMethodSymbol)) continue;

      foreach (IParameterSymbol parameterSymbol in definitionMethodSymbol.Parameters)
      {
        Location? location = GetIdentifierLocation(parameterSymbol, symbolAnalysisContext.CancellationToken);
        if (location is null) continue;

        AnalyzeIdentifier(parameterSymbol.Type, parameterSymbol.Name, location, parameterSymbol.GetAttributes(), symbolAnalysisContext.Options, symbolAnalysisContext.ReportDiagnostic);
      }
    }
  }

  private static void AnalyzeParameter(SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    ParameterSyntax parameterSyntax = (ParameterSyntax)syntaxNodeAnalysisContext.Node;
    if (parameterSyntax.Identifier.IsKind(SyntaxKind.None)) return;
    if (syntaxNodeAnalysisContext.SemanticModel.GetDeclaredSymbol(parameterSyntax, syntaxNodeAnalysisContext.CancellationToken) is not IParameterSymbol parameterSymbol)
      return;

    if (ShouldSkipParameter(parameterSymbol)) return;

    AnalyzeIdentifier(
      parameterSymbol.Type,
      parameterSymbol.Name,
      parameterSyntax.Identifier.GetLocation(),
      parameterSymbol.GetAttributes(),
      syntaxNodeAnalysisContext.Options,
      syntaxNodeAnalysisContext.ReportDiagnostic
    );
  }

  private static void AnalyzeVariableDeclarator(SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    VariableDeclaratorSyntax variableDeclaratorSyntax = (VariableDeclaratorSyntax)syntaxNodeAnalysisContext.Node;
    if (syntaxNodeAnalysisContext.SemanticModel.GetDeclaredSymbol(variableDeclaratorSyntax, syntaxNodeAnalysisContext.CancellationToken) is not ILocalSymbol localSymbol)
      return;

    AnalyzeLocal(localSymbol, variableDeclaratorSyntax.Identifier.GetLocation(), syntaxNodeAnalysisContext.Options, syntaxNodeAnalysisContext.ReportDiagnostic);
  }

  private static void AnalyzeSingleVariableDesignation(SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    SingleVariableDesignationSyntax singleVariableDesignationSyntax = (SingleVariableDesignationSyntax)syntaxNodeAnalysisContext.Node;
    if (syntaxNodeAnalysisContext.SemanticModel.GetDeclaredSymbol(singleVariableDesignationSyntax, syntaxNodeAnalysisContext.CancellationToken) is not ILocalSymbol localSymbol)
      return;

    AnalyzeLocal(localSymbol, singleVariableDesignationSyntax.Identifier.GetLocation(), syntaxNodeAnalysisContext.Options, syntaxNodeAnalysisContext.ReportDiagnostic);
  }

  private static void AnalyzeForEachStatement(SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    ForEachStatementSyntax forEachStatementSyntax = (ForEachStatementSyntax)syntaxNodeAnalysisContext.Node;
    if (syntaxNodeAnalysisContext.SemanticModel.GetDeclaredSymbol(forEachStatementSyntax, syntaxNodeAnalysisContext.CancellationToken) is not ILocalSymbol localSymbol)
      return;

    AnalyzeLocal(localSymbol, forEachStatementSyntax.Identifier.GetLocation(), syntaxNodeAnalysisContext.Options, syntaxNodeAnalysisContext.ReportDiagnostic);
  }

  private static void AnalyzeCatchDeclaration(SyntaxNodeAnalysisContext syntaxNodeAnalysisContext)
  {
    CatchDeclarationSyntax catchDeclarationSyntax = (CatchDeclarationSyntax)syntaxNodeAnalysisContext.Node;
    if (catchDeclarationSyntax.Identifier.IsKind(SyntaxKind.None)) return;
    if (syntaxNodeAnalysisContext.SemanticModel.GetDeclaredSymbol(catchDeclarationSyntax, syntaxNodeAnalysisContext.CancellationToken) is not ILocalSymbol localSymbol)
      return;

    AnalyzeLocal(localSymbol, catchDeclarationSyntax.Identifier.GetLocation(), syntaxNodeAnalysisContext.Options, syntaxNodeAnalysisContext.ReportDiagnostic);
  }

  private static void AnalyzeLocal(ILocalSymbol localSymbol, Location location, AnalyzerOptions analyzerOptions, Action<Diagnostic> report)
  {
    AnalyzeIdentifier(localSymbol.Type, localSymbol.Name, location, localSymbol.GetAttributes(), analyzerOptions, report);
  }

  private static void AnalyzeIdentifier(
    ITypeSymbol typeSymbol,
    string identifier,
    Location location,
    ImmutableArray<AttributeData> attributes,
    AnalyzerOptions analyzerOptions,
    Action<Diagnostic> report)
  {
    if (string.IsNullOrEmpty(identifier)) return;
    if (string.Equals(identifier, "_", StringComparison.Ordinal)) return;
    if (HasReasonedTypeStemOptOut(attributes)) return;

    ITypeSymbol unwrappedTypeSymbol = UnwrapNullable(typeSymbol);
    if (TypeStemSkipSet.Contains(unwrappedTypeSymbol)) return;

    string? stem = GetStem(unwrappedTypeSymbol);
    if (stem is null) return;
    if (identifier.EndsWith(stem, StringComparison.OrdinalIgnoreCase)) return;

    if (SourceFileOwnership.IsExternal(location.SourceTree, analyzerOptions)) return;

    report(Diagnostic.Create(RuleDiagnosticDescriptor, location, identifier, stem));
  }

  private static bool ShouldSkipParameter(IParameterSymbol parameterSymbol)
  {
    if (parameterSymbol.IsDiscard) return true;

    if (parameterSymbol.ContainingSymbol is IPropertySymbol { IsIndexer: true })
      return true;

    if (parameterSymbol.ContainingSymbol is INamedTypeSymbol { IsExtension: true })
      return true;

    if (parameterSymbol.ContainingSymbol is not IMethodSymbol methodSymbol)
      return false;

    if (methodSymbol.IsExtensionMethod && parameterSymbol.Ordinal == 0) return true;
    if (methodSymbol.PartialDefinitionPart is not null) return true;
    if (methodSymbol.MethodKind == MethodKind.Constructor && methodSymbol.PartialImplementationPart is not null) return true;
    if (methodSymbol.IsOverride) return true;
    if (methodSymbol.ExplicitInterfaceImplementations.Length > 0) return true;
    return ImplementsInterfaceMemberImplicitly(methodSymbol);
  }

  private static bool ImplementsInterfaceMemberImplicitly(ISymbol memberSymbol)
  {
    if (memberSymbol.DeclaredAccessibility != Accessibility.Public) return false;

    INamedTypeSymbol? containingTypeNamedTypeSymbol = memberSymbol.ContainingType;
    if (containingTypeNamedTypeSymbol is null || containingTypeNamedTypeSymbol.TypeKind == TypeKind.Interface) return false;

    foreach (INamedTypeSymbol interfaceTypeNamedTypeSymbol in containingTypeNamedTypeSymbol.AllInterfaces)
    {
      foreach (ISymbol interfaceMemberSymbol in interfaceTypeNamedTypeSymbol.GetMembers(memberSymbol.Name))
      {
        ISymbol? implementationSymbol = containingTypeNamedTypeSymbol.FindImplementationForInterfaceMember(interfaceMemberSymbol);
        if (SymbolEqualityComparer.Default.Equals(implementationSymbol, memberSymbol))
          return true;
      }
    }

    return false;
  }

  private static bool IsRecordPositionalProperty(IPropertySymbol propertySymbol, CancellationToken cancellationToken)
  {
    if (propertySymbol.ContainingType?.IsRecord != true) return false;

    foreach (SyntaxReference syntaxReference in propertySymbol.DeclaringSyntaxReferences)
    {
      if (syntaxReference.GetSyntax(cancellationToken) is ParameterSyntax)
        return true;
    }

    return false;
  }

  private static bool HasReasonedTypeStemOptOut(ImmutableArray<AttributeData> attributes)
  {
    foreach (AttributeData attributeData in attributes)
    {
      string? name = attributeData.AttributeClass?.Name;
      if (name is null) continue;
      if (!name.Equals(OptOutAttributeName, StringComparison.Ordinal)) continue;

      if (attributeData.ConstructorArguments.Length < 1) continue;
      if (attributeData.ConstructorArguments[0].Value is string reason
          && !string.IsNullOrWhiteSpace(reason))
      {
        return true;
      }
    }

    return false;
  }

  private static ITypeSymbol UnwrapNullable(ITypeSymbol typeSymbol)
  {
    if (typeSymbol is INamedTypeSymbol namedTypeSymbol
        && namedTypeSymbol.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T
        && namedTypeSymbol.TypeArguments.Length == 1)
    {
      return namedTypeSymbol.TypeArguments[0];
    }

    return typeSymbol;
  }

  private static string? GetStem(ITypeSymbol typeSymbol)
  {
    string name = typeSymbol.OriginalDefinition.Name;
    if (string.IsNullOrEmpty(name)) return null;

    if (typeSymbol.TypeKind == TypeKind.Interface && IsInterfaceIPrefix(name))
    {
      name = name.Substring(1);
      if (name.Length == 0) return null;
    }

    return name;
  }

  private static bool IsInterfaceIPrefix(string name) =>
    name.Length > 1 && name[0] == 'I' && char.IsUpper(name[1]);

  private static Location? GetIdentifierLocation(ISymbol symbol, CancellationToken cancellationToken)
  {
    foreach (SyntaxReference syntaxReference in symbol.DeclaringSyntaxReferences)
    {
      SyntaxNode syntaxNode = syntaxReference.GetSyntax(cancellationToken);
      SyntaxToken identifierSyntaxToken = syntaxNode switch
      {
        VariableDeclaratorSyntax variableDeclaratorSyntax => variableDeclaratorSyntax.Identifier,
        PropertyDeclarationSyntax propertyDeclarationSyntax => propertyDeclarationSyntax.Identifier,
        ParameterSyntax parameterSyntax => parameterSyntax.Identifier,
        _ => default
      };

      if (identifierSyntaxToken != default && !identifierSyntaxToken.IsKind(SyntaxKind.None))
        return identifierSyntaxToken.GetLocation();
    }

    return null;
  }
}
