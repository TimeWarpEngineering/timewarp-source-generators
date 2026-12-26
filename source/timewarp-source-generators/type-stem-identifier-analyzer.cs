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
// would need per-compilation state. Re-measure with that spike before caching.
//
// The skip set (types whose name says nothing about the role) lives in TypeStemSkipSet.
//
// Opt-out: [TypeStemIdentifier(reason)] matched by the exact simple name
// TypeStemIdentifierAttribute in any namespace (no ProjectReference to Attributes). A name that
// only ends with it (MyTypeStemIdentifierAttribute) is not the opt-out. Ctor argument 0 must be a
// non-empty non-whitespace constant string; null, empty and "   " still flag TWA0023 (no second id).
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Roslyn analyzer for TWA0023: a named type that already names the role is the identifier.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeStemIdentifierAnalyzer : DiagnosticAnalyzer
{
  /// <summary>Diagnostic identifier TWA0023.</summary>
  public const string DiagnosticId = "TWA0023";

  private const string OptOutAttributeName = "TypeStemIdentifierAttribute";
  private const string SetterValueParameterName = "value";

  private static readonly DiagnosticDescriptor Rule =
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

  /// <summary>Diagnostics this analyzer reports.</summary>
  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

  /// <summary>Registers syntax/compilation actions that report TWA0023.</summary>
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

  private static void AnalyzeField(SymbolAnalysisContext context)
  {
    IFieldSymbol field = (IFieldSymbol)context.Symbol;
    if (field.IsImplicitlyDeclared) return;
    if (field.ContainingType?.TypeKind == TypeKind.Enum) return;
    if (IsCompilerGeneratedName(field.Name)) return;

    Location? location = GetIdentifierLocation(field, context.CancellationToken);
    if (location is null) return;

    AnalyzeIdentifier(field.Type, field.Name, location, field.GetAttributes(), context.Options, context.ReportDiagnostic);
  }

  private static void AnalyzeProperty(SymbolAnalysisContext context)
  {
    IPropertySymbol property = (IPropertySymbol)context.Symbol;
    if (property.IsIndexer) return;
    if (property.IsImplicitlyDeclared) return;
    if (property.PartialDefinitionPart is not null) return;
    if (property.IsOverride) return;
    if (property.ExplicitInterfaceImplementations.Length > 0) return;
    if (ImplementsInterfaceMemberImplicitly(property)) return;
    if (property.ContainingType?.IsAnonymousType == true) return;
    if (IsRecordPositionalProperty(property, context.CancellationToken)) return;
    if (IsCompilerGeneratedName(property.Name)) return;

    Location? location = GetIdentifierLocation(property, context.CancellationToken);
    if (location is null) return;

    AnalyzeIdentifier(property.Type, property.Name, location, property.GetAttributes(), context.Options, context.ReportDiagnostic);
  }

  private static void AnalyzePartialConstructors(SymbolAnalysisContext context)
  {
    INamedTypeSymbol type = (INamedTypeSymbol)context.Symbol;
    HashSet<IMethodSymbol> definitions = new(SymbolEqualityComparer.Default);
    foreach (IMethodSymbol constructor in type.InstanceConstructors)
    {
      IMethodSymbol definition = constructor.PartialDefinitionPart ?? constructor;
      if (definition.PartialImplementationPart is null) continue;
      if (!definitions.Add(definition)) continue;

      foreach (IParameterSymbol parameter in definition.Parameters)
      {
        if (parameter.IsDiscard || IsCompilerGeneratedName(parameter.Name)) continue;

        Location? location = GetIdentifierLocation(parameter, context.CancellationToken);
        if (location is null) continue;

        AnalyzeIdentifier(parameter.Type, parameter.Name, location, parameter.GetAttributes(), context.Options, context.ReportDiagnostic);
      }
    }
  }

  private static void AnalyzeParameter(SyntaxNodeAnalysisContext context)
  {
    ParameterSyntax parameterSyntax = (ParameterSyntax)context.Node;
    if (parameterSyntax.Identifier.IsKind(SyntaxKind.None)) return;
    if (context.SemanticModel.GetDeclaredSymbol(parameterSyntax, context.CancellationToken) is not IParameterSymbol parameter)
      return;

    if (ShouldSkipParameter(parameter)) return;

    AnalyzeIdentifier(
      parameter.Type,
      parameter.Name,
      parameterSyntax.Identifier.GetLocation(),
      parameter.GetAttributes(),
      context.Options,
      context.ReportDiagnostic
    );
  }

  private static void AnalyzeVariableDeclarator(SyntaxNodeAnalysisContext context)
  {
    VariableDeclaratorSyntax variableDeclarator = (VariableDeclaratorSyntax)context.Node;
    if (context.SemanticModel.GetDeclaredSymbol(variableDeclarator, context.CancellationToken) is not ILocalSymbol local)
      return;

    AnalyzeLocal(local, variableDeclarator.Identifier.GetLocation(), context.Options, context.ReportDiagnostic);
  }

  private static void AnalyzeSingleVariableDesignation(SyntaxNodeAnalysisContext context)
  {
    SingleVariableDesignationSyntax singleVariableDesignation = (SingleVariableDesignationSyntax)context.Node;
    if (context.SemanticModel.GetDeclaredSymbol(singleVariableDesignation, context.CancellationToken) is not ILocalSymbol local)
      return;

    AnalyzeLocal(local, singleVariableDesignation.Identifier.GetLocation(), context.Options, context.ReportDiagnostic);
  }

  private static void AnalyzeForEachStatement(SyntaxNodeAnalysisContext context)
  {
    ForEachStatementSyntax forEachStatement = (ForEachStatementSyntax)context.Node;
    if (context.SemanticModel.GetDeclaredSymbol(forEachStatement, context.CancellationToken) is not ILocalSymbol local)
      return;

    AnalyzeLocal(local, forEachStatement.Identifier.GetLocation(), context.Options, context.ReportDiagnostic);
  }

  private static void AnalyzeCatchDeclaration(SyntaxNodeAnalysisContext context)
  {
    CatchDeclarationSyntax catchDeclaration = (CatchDeclarationSyntax)context.Node;
    if (catchDeclaration.Identifier.IsKind(SyntaxKind.None)) return;
    if (context.SemanticModel.GetDeclaredSymbol(catchDeclaration, context.CancellationToken) is not ILocalSymbol local)
      return;

    AnalyzeLocal(local, catchDeclaration.Identifier.GetLocation(), context.Options, context.ReportDiagnostic);
  }

  private static void AnalyzeLocal(ILocalSymbol local, Location location, AnalyzerOptions options, Action<Diagnostic> report)
  {
    if (local.IsImplicitlyDeclared) return;
    if (IsCompilerGeneratedName(local.Name)) return;

    AnalyzeIdentifier(local.Type, local.Name, location, local.GetAttributes(), options, report);
  }

  private static void AnalyzeIdentifier(
    ITypeSymbol type,
    string identifier,
    Location location,
    ImmutableArray<AttributeData> attributes,
    AnalyzerOptions options,
    Action<Diagnostic> report)
  {
    if (string.IsNullOrEmpty(identifier)) return;
    if (string.Equals(identifier, "_", StringComparison.Ordinal)) return;
    if (HasReasonedTypeStemOptOut(attributes)) return;

    ITypeSymbol unwrapped = UnwrapNullable(type);
    if (TypeStemSkipSet.Contains(unwrapped)) return;

    string? stem = GetStem(unwrapped);
    if (stem is null) return;
    if (identifier.EndsWith(stem, StringComparison.OrdinalIgnoreCase)) return;

    if (SourceFileOwnership.IsExternal(location.SourceTree, options)) return;

    report(Diagnostic.Create(Rule, location, identifier, stem));
  }

  private static bool ShouldSkipParameter(IParameterSymbol parameter)
  {
    if (parameter.IsDiscard) return true;
    if (parameter.IsImplicitlyDeclared) return true;
    if (IsCompilerGeneratedName(parameter.Name)) return true;

    if (parameter.ContainingSymbol is IPropertySymbol { IsIndexer: true })
      return true;

    if (parameter.ContainingSymbol is INamedTypeSymbol { IsExtension: true })
      return true;

    if (parameter.ContainingSymbol is not IMethodSymbol method)
      return false;

    if (method.IsExtensionMethod && parameter.Ordinal == 0) return true;
    if (method.PartialDefinitionPart is not null) return true;
    if (method.MethodKind == MethodKind.Constructor && method.PartialImplementationPart is not null) return true;
    if (method.IsOverride) return true;
    if (method.ExplicitInterfaceImplementations.Length > 0) return true;
    if (ImplementsInterfaceMemberImplicitly(method)) return true;
    if (method.AssociatedSymbol is IPropertySymbol { IsIndexer: true }) return true;
    if (method.AssociatedSymbol is IEventSymbol) return true;
    if (method.MethodKind is MethodKind.EventAdd or MethodKind.EventRemove) return true;
    if (method.MethodKind == MethodKind.PropertySet
        && string.Equals(parameter.Name, SetterValueParameterName, StringComparison.Ordinal))
    {
      return true;
    }

    return false;
  }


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

  private static bool IsRecordPositionalProperty(IPropertySymbol property, CancellationToken cancellationToken)
  {
    if (property.ContainingType?.IsRecord != true) return false;

    foreach (SyntaxReference syntaxReference in property.DeclaringSyntaxReferences)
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

  private static ITypeSymbol UnwrapNullable(ITypeSymbol type)
  {
    if (type is INamedTypeSymbol named
        && named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T
        && named.TypeArguments.Length == 1)
    {
      return named.TypeArguments[0];
    }

    return type;
  }

  private static string? GetStem(ITypeSymbol type)
  {
    string name = type.OriginalDefinition.Name;
    if (string.IsNullOrEmpty(name)) return null;

    if (type.TypeKind == TypeKind.Interface && IsInterfaceIPrefix(name))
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
      SyntaxNode syntax = syntaxReference.GetSyntax(cancellationToken);
      SyntaxToken identifier = syntax switch
      {
        VariableDeclaratorSyntax variableDeclarator => variableDeclarator.Identifier,
        PropertyDeclarationSyntax propertyDeclaration => propertyDeclaration.Identifier,
        ParameterSyntax parameterSyntax => parameterSyntax.Identifier,
        _ => default
      };

      if (identifier != default && !identifier.IsKind(SyntaxKind.None))
        return identifier.GetLocation();
    }

    return null;
  }

  private static bool IsCompilerGeneratedName(string name) =>
    name.Length > 0 && name[0] == '<';

}
