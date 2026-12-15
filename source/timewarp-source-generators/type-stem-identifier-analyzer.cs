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
// Partial pairs report once. A partial method or property reports on its defining declaration
// (PartialDefinitionPart is null), which is the part the user writes when a generator emits the
// implementation. A partial constructor reports on its implementing declaration: the analyzer
// driver visits only that part of a constructor pair, so the defining part is skipped. When the two
// parts use different parameter names, CS8826 covers the other part.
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
// Skip set is hard-coded, not editorconfig-configurable in v1:
// - SpecialType primitives: Boolean, Byte, SByte, Int16, UInt16, Int32, UInt32, Int64, UInt64,
//   IntPtr, UIntPtr, Char, String, Object, Single, Double, Decimal. Also TypeKind.Array.
// - Value-like types by OriginalDefinition metadata name: System.Guid, System.DateTime,
//   System.DateTimeOffset, System.DateOnly, System.TimeOnly, System.TimeSpan,
//   System.Text.Json.JsonElement. Nullable<T> is unwrapped first, so Guid? is the same skip.
//   OneOf and OneOfBase match namespace OneOf (a child of the global namespace) and that
//   type name, any arity. OneOfBase is in the skip because its name also says nothing about
//   the role. A subclass of OneOfBase is checked under the subclass name.
// - Still checked: CancellationToken, enums, ILogger<T>, IHttpClientFactory (factory fails;
//   httpClientFactory is the rule working), and a typed id such as TenantId. A property uses
//   the same type check as a field, so only a property of a skipped type is skipped.
// - Untyped boxes by OriginalDefinition namespace + MetadataName:
//   System.Collections.Generic.List`1, Dictionary`2, HashSet`1, Queue`1, Stack`1,
//   IEnumerable`1, ICollection`1, IList`1, IReadOnlyList`1, IReadOnlyCollection`1,
//   IDictionary`2, IReadOnlyDictionary`2; System.Linq.IQueryable`1;
//   ImmutableArray`1, ImmutableList`1, ImmutableDictionary`2, ImmutableHashSet`1;
//   ConcurrentDictionary`2, ConcurrentBag`1; Span`1, ReadOnlySpan`1, Memory`1, ReadOnlyMemory`1;
//   Task, Task`1, ValueTask, ValueTask`1; Action / Action`N and Func`N (all BCL arities);
//   Microsoft.AspNetCore.Components.EventCallback and EventCallback`1 (@bind-Value requires a
//   parameter named ValueChanged);
//   ValueTuple* / Tuple*; non-generic System.Collections.IEnumerable / IList / IDictionary.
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
      description: "For a named type that already names the role, the identifier is the type name (interfaces drop a leading I). Qualify with a prefix and keep the type as the head when there are two of the same type."
    );

  private static readonly ImmutableHashSet<string> UntypedBoxMetadataNames = CreateUntypedBoxMetadataNames();
  private static readonly ImmutableHashSet<string> ValueLikeMetadataNames = CreateValueLikeMetadataNames();

  /// <summary>Diagnostics this analyzer reports.</summary>
  public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

  /// <summary>Registers syntax/compilation actions that report TWA0023.</summary>
  public override void Initialize(AnalysisContext context)
  {
    context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
    context.EnableConcurrentExecution();
    context.RegisterSymbolAction(AnalyzeField, SymbolKind.Field);
    context.RegisterSymbolAction(AnalyzeProperty, SymbolKind.Property);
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

    AnalyzeIdentifier(field.Type, field.Name, location, field.GetAttributes(), context.ReportDiagnostic);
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

    AnalyzeIdentifier(property.Type, property.Name, location, property.GetAttributes(), context.ReportDiagnostic);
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
      context.ReportDiagnostic
    );
  }

  private static void AnalyzeVariableDeclarator(SyntaxNodeAnalysisContext context)
  {
    VariableDeclaratorSyntax variableDeclarator = (VariableDeclaratorSyntax)context.Node;
    if (context.SemanticModel.GetDeclaredSymbol(variableDeclarator, context.CancellationToken) is not ILocalSymbol local)
      return;

    AnalyzeLocal(local, variableDeclarator.Identifier.GetLocation(), context.ReportDiagnostic);
  }

  private static void AnalyzeSingleVariableDesignation(SyntaxNodeAnalysisContext context)
  {
    SingleVariableDesignationSyntax singleVariableDesignation = (SingleVariableDesignationSyntax)context.Node;
    if (context.SemanticModel.GetDeclaredSymbol(singleVariableDesignation, context.CancellationToken) is not ILocalSymbol local)
      return;

    AnalyzeLocal(local, singleVariableDesignation.Identifier.GetLocation(), context.ReportDiagnostic);
  }

  private static void AnalyzeForEachStatement(SyntaxNodeAnalysisContext context)
  {
    ForEachStatementSyntax forEachStatement = (ForEachStatementSyntax)context.Node;
    if (context.SemanticModel.GetDeclaredSymbol(forEachStatement, context.CancellationToken) is not ILocalSymbol local)
      return;

    AnalyzeLocal(local, forEachStatement.Identifier.GetLocation(), context.ReportDiagnostic);
  }

  private static void AnalyzeCatchDeclaration(SyntaxNodeAnalysisContext context)
  {
    CatchDeclarationSyntax catchDeclaration = (CatchDeclarationSyntax)context.Node;
    if (catchDeclaration.Identifier.IsKind(SyntaxKind.None)) return;
    if (context.SemanticModel.GetDeclaredSymbol(catchDeclaration, context.CancellationToken) is not ILocalSymbol local)
      return;

    AnalyzeLocal(local, catchDeclaration.Identifier.GetLocation(), context.ReportDiagnostic);
  }

  private static void AnalyzeLocal(ILocalSymbol local, Location location, Action<Diagnostic> report)
  {
    if (local.IsImplicitlyDeclared) return;
    if (IsCompilerGeneratedName(local.Name)) return;

    AnalyzeIdentifier(local.Type, local.Name, location, local.GetAttributes(), report);
  }

  private static void AnalyzeIdentifier(
    ITypeSymbol type,
    string identifier,
    Location location,
    ImmutableArray<AttributeData> attributes,
    Action<Diagnostic> report)
  {
    if (string.IsNullOrEmpty(identifier)) return;
    if (string.Equals(identifier, "_", StringComparison.Ordinal)) return;
    if (HasReasonedTypeStemOptOut(attributes)) return;

    ITypeSymbol unwrapped = UnwrapNullable(type);
    if (ShouldSkipType(unwrapped)) return;

    string? stem = GetStem(unwrapped);
    if (stem is null) return;
    if (identifier.EndsWith(stem, StringComparison.OrdinalIgnoreCase)) return;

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
    if (IsNonReportingPartialPart(method)) return true;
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

  private static bool IsNonReportingPartialPart(IMethodSymbol method)
  {
    if (method.MethodKind == MethodKind.Constructor)
      return method.PartialImplementationPart is not null;

    return method.PartialDefinitionPart is not null;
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

  private static bool ShouldSkipType(ITypeSymbol type)
  {
    if (type.TypeKind is TypeKind.Error or TypeKind.TypeParameter or TypeKind.Pointer
        or TypeKind.FunctionPointer or TypeKind.Dynamic or TypeKind.Array)
    {
      return true;
    }

    if (IsPrimitiveSpecialType(type.SpecialType)) return true;

    if (type is INamedTypeSymbol named)
    {
      INamedTypeSymbol namedTypeSymbol = named.OriginalDefinition;
      if (IsOneOfFamily(namedTypeSymbol)) return true;

      string metadataName = MetadataNameOf(namedTypeSymbol);
      if (UntypedBoxMetadataNames.Contains(metadataName)) return true;
      if (ValueLikeMetadataNames.Contains(metadataName)) return true;
    }

    return false;
  }

  private static bool IsOneOfFamily(INamedTypeSymbol namedTypeSymbol)
  {
    if (namedTypeSymbol.Name is not ("OneOf" or "OneOfBase")) return false;

    INamespaceSymbol namespaceSymbol = namedTypeSymbol.ContainingNamespace;
    if (namespaceSymbol.IsGlobalNamespace) return false;
    if (!string.Equals(namespaceSymbol.Name, "OneOf", StringComparison.Ordinal)) return false;

    return namespaceSymbol.ContainingNamespace.IsGlobalNamespace;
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

  private static bool IsPrimitiveSpecialType(SpecialType specialType) =>
    specialType is
      SpecialType.System_Boolean or
      SpecialType.System_Byte or
      SpecialType.System_SByte or
      SpecialType.System_Int16 or
      SpecialType.System_UInt16 or
      SpecialType.System_Int32 or
      SpecialType.System_UInt32 or
      SpecialType.System_Int64 or
      SpecialType.System_UInt64 or
      SpecialType.System_IntPtr or
      SpecialType.System_UIntPtr or
      SpecialType.System_Char or
      SpecialType.System_String or
      SpecialType.System_Object or
      SpecialType.System_Single or
      SpecialType.System_Double or
      SpecialType.System_Decimal;

  private static string MetadataNameOf(INamedTypeSymbol named)
  {
    if (named.ContainingNamespace is not { IsGlobalNamespace: false } namespaceSymbol)
      return named.MetadataName;

    return namespaceSymbol.ToDisplayString() + "." + named.MetadataName;
  }

  private static Location? GetIdentifierLocation(ISymbol symbol, CancellationToken cancellationToken)
  {
    foreach (SyntaxReference syntaxReference in symbol.DeclaringSyntaxReferences)
    {
      SyntaxNode syntax = syntaxReference.GetSyntax(cancellationToken);
      SyntaxToken identifier = syntax switch
      {
        VariableDeclaratorSyntax variableDeclarator => variableDeclarator.Identifier,
        PropertyDeclarationSyntax propertyDeclaration => propertyDeclaration.Identifier,
        _ => default
      };

      if (identifier != default && !identifier.IsKind(SyntaxKind.None))
        return identifier.GetLocation();
    }

    return null;
  }

  private static bool IsCompilerGeneratedName(string name) =>
    name.Length > 0 && name[0] == '<';

  private static ImmutableHashSet<string> CreateUntypedBoxMetadataNames()
  {
    IEqualityComparer<string> comparer = StringComparer.Ordinal;
    ImmutableHashSet<string>.Builder builder = ImmutableHashSet.CreateBuilder(comparer);

    builder.UnionWith(
    [
      "System.Collections.Generic.List`1",
      "System.Collections.Generic.Dictionary`2",
      "System.Collections.Generic.HashSet`1",
      "System.Collections.Generic.Queue`1",
      "System.Collections.Generic.Stack`1",
      "System.Collections.Generic.IEnumerable`1",
      "System.Collections.Generic.ICollection`1",
      "System.Collections.Generic.IList`1",
      "System.Collections.Generic.IReadOnlyList`1",
      "System.Collections.Generic.IReadOnlyCollection`1",
      "System.Collections.Generic.IDictionary`2",
      "System.Collections.Generic.IReadOnlyDictionary`2",
      "System.Linq.IQueryable`1",
      "System.Collections.Immutable.ImmutableArray`1",
      "System.Collections.Immutable.ImmutableList`1",
      "System.Collections.Immutable.ImmutableDictionary`2",
      "System.Collections.Immutable.ImmutableHashSet`1",
      "System.Collections.Concurrent.ConcurrentDictionary`2",
      "System.Collections.Concurrent.ConcurrentBag`1",
      "System.Span`1",
      "System.ReadOnlySpan`1",
      "System.Memory`1",
      "System.ReadOnlyMemory`1",
      "System.Threading.Tasks.Task",
      "System.Threading.Tasks.Task`1",
      "System.Threading.Tasks.ValueTask",
      "System.Threading.Tasks.ValueTask`1",
      "System.Collections.IEnumerable",
      "System.Collections.IList",
      "System.Collections.IDictionary"
    ]);

    builder.Add("System.Action");
    for (int arity = 1; arity <= 16; arity++)
      builder.Add("System.Action`" + arity);

    for (int arity = 1; arity <= 17; arity++)
      builder.Add("System.Func`" + arity);

    builder.Add("Microsoft.AspNetCore.Components.EventCallback");
    builder.Add("Microsoft.AspNetCore.Components.EventCallback`1");

    builder.Add("System.ValueTuple");
    for (int arity = 1; arity <= 8; arity++)
    {
      builder.Add("System.ValueTuple`" + arity);
      builder.Add("System.Tuple`" + arity);
    }

    return builder.ToImmutable();
  }

  private static ImmutableHashSet<string> CreateValueLikeMetadataNames()
  {
    return ImmutableHashSet.Create(
      StringComparer.Ordinal,
      "System.Guid",
      "System.DateTime",
      "System.DateTimeOffset",
      "System.DateOnly",
      "System.TimeOnly",
      "System.TimeSpan",
      "System.Text.Json.JsonElement"
    );
  }
}
