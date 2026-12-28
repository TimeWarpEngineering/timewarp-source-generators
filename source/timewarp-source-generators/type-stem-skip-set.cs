#region Purpose
// The TWA0023 skip set: types whose name says nothing about the role, so the identifier is free.
#endregion

#region Design
// After the primitive and type-kind checks, skip the entire System.Collections namespace
// tree. Match other exemptions by declaring namespace and simple type name, ignoring
// generic arity. A derived type is checked under its own name.
#endregion

namespace TimeWarp.SourceGenerators;

internal static class TypeStemSkipSet
{
  public static bool Contains(ITypeSymbol typeSymbol)
  {
    if (typeSymbol.TypeKind is TypeKind.Error or TypeKind.TypeParameter or TypeKind.Pointer
        or TypeKind.FunctionPointer or TypeKind.Dynamic or TypeKind.Array)
    {
      return true;
    }

    if (IsPrimitiveSpecialType(typeSymbol.SpecialType)) return true;

    if (typeSymbol is not INamedTypeSymbol namedTypeSymbol) return false;

    string namespaceName = namedTypeSymbol.ContainingNamespace.ToDisplayString();
    if (namespaceName == "System.Collections" ||
        namespaceName.StartsWith("System.Collections.", StringComparison.Ordinal))
      return true;

    return namespaceName switch
    {
      "System" => namedTypeSymbol.Name is
        "Guid" or "DateTime" or "DateTimeOffset" or "DateOnly" or "TimeOnly" or "TimeSpan" or
        "Span" or "ReadOnlySpan" or "Memory" or "ReadOnlyMemory" or "Lazy" or
        "Action" or "Func" or "ValueTuple" or "Tuple",
      "System.Linq" => namedTypeSymbol.Name is "IQueryable" or "IGrouping" or "ILookup" or "IOrderedEnumerable",
      "System.Threading.Tasks" => namedTypeSymbol.Name is "Task" or "ValueTask",
      "System.Text.Json" => namedTypeSymbol.Name == "JsonElement",
      "Microsoft.AspNetCore.Components" => namedTypeSymbol.Name == "EventCallback",
      "OneOf" => namedTypeSymbol.Name is "OneOf" or "OneOfBase",
      _ => false
    };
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
}
