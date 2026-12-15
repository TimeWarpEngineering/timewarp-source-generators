#region Purpose
// The TWA0023 skip set: types whose name says nothing about the role, so the identifier is free.
#endregion

#region Design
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
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>Types TWA0023 does not check: primitives, value-like types, OneOf and untyped boxes.</summary>
internal static class TypeStemSkipSet
{
  private static readonly ImmutableHashSet<string> UntypedBoxMetadataNames = CreateUntypedBoxMetadataNames();
  private static readonly ImmutableHashSet<string> ValueLikeMetadataNames = CreateValueLikeMetadataNames();

  /// <summary>True when the identifier of a value of this type is not checked.</summary>
  public static bool Contains(ITypeSymbol type)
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
