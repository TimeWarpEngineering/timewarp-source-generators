# TypeStemIdentifierAnalyzer (TWA0023)

## Overview

For a named type that already names the role, the identifier is the type name. Interfaces drop a leading `I` when the second character is uppercase. Two instances keep the type as the head (`CatalogHttpClient`, `BillingHttpClient`). Casing does not matter: `HttpClient` and `httpClient` both pass.

This rule moved from `TimeWarp.Architecture.Analyzers`. The id is still **TWA0023**. It is on by default.

The package emits an internal, embedded `TimeWarp.SourceGenerators.TypeStemIdentifierAttribute` for fields, properties, and parameters. Import `TimeWarp.SourceGenerators` to use it. The analyzer matches the exact simple name `TypeStemIdentifierAttribute`, in any namespace, and requires a non-empty reason. A name that only ends with it, such as `MyTypeStemIdentifierAttribute`, does not opt out. Existing copies, including those in `TimeWarp.Architecture.Attributes`, continue to work.

## Rule Details

- **Rule ID**: TWA0023
- **Category**: Naming
- **Default Severity**: Warning (enabled)
- **Message**: Identifier '{0}' must end with type stem '{1}' (the type name already names the role; qualify with a prefix if there are two of this type)

```ini
[*.cs]
dotnet_diagnostic.TWA0023.severity = warning
```

## Checked

Fields, properties (not indexers), parameters, locals, out-var, deconstruction and `is` designations, `foreach`, and `catch`.

Parameters are checked on methods, constructors, primary constructors, record positional parameters, operators, conversions, delegates, lambdas, anonymous methods, and local functions. A lambda or local function inside an override or an interface implementation is checked, even though the enclosing member's own parameters are not.

A partial pair reports once. A partial method, constructor or property reports on its defining declaration, the part you write when a generator emits the implementation. The implementing part is not checked, so when the two parts name a parameter differently only the defining name is reported.

## Not checked

The analyzer skips files under the NuGet package root. When it knows both the project directory and `$(RepositoryRoot)`, it also skips files whose absolute paths fall outside both roots.

TWA0023 skips every type declared in `System.Collections` or any of its child namespaces. This includes `SortedSet<T>`, `KeyValuePair<TKey, TValue>`, comparers and enumerators. A collection declared in your own namespace still follows the naming rule.

Other exemptions match the namespace and simple type name at any generic arity. They include `System.Linq.IQueryable`, `System.Linq.IGrouping`, `System.Linq.ILookup`, `System.Linq.IOrderedEnumerable`, `System.Lazy`, tasks, spans, memory and tuples.

The analyzer also skips primitives, arrays, discards, method and type names, overrides, explicit interface implementations, setter `value`, explicit extension receivers (the `this` parameter of a classic extension method and the receiver of an `extension(...)` block), enum members, and compiler-generated names.

Query range variables are outside the rule because they are rare. Tuple element names are also excluded because a tuple element cannot carry the opt-out attribute.

Value-like types whose names do not name the role include `System.Guid`, `System.DateTime`, `System.DateTimeOffset`, `System.DateOnly`, `System.TimeOnly`, `System.TimeSpan`, and `System.Text.Json.JsonElement`. `OneOf<...>` and `OneOfBase<...>` in the `OneOf` namespace are skipped at any arity. `Nullable<T>` is unwrapped first, so `Guid?` is the same skip. A property of one of these types is skipped. A property of any other named type still reports. A typed id such as `TenantId` is not in the skip set.

Members whose names an interface fixes are skipped: a public property, and the parameters of a public method, that implicitly implement an interface member of the containing type (`IRequestHandler.Handle`, `IEntityTypeConfiguration<T>.Configure`). CA1725 fails a parameter renamed away from the interface's name. The interface's own declaration is still checked, so a name we own is fixed there and the implementations follow. A member that implements no interface member still reports.

`Microsoft.AspNetCore.Components.EventCallback` and `EventCallback<T>` are skipped alongside `Action` and `Func`. `@bind-Value` requires a parameter named `ValueChanged`.

```csharp
[TypeStemIdentifier("global collision with System.Terminal")]
private readonly TimeWarpTerminal Terminal;
```

An empty or whitespace reason does not opt out.

## Suppression

```csharp
#pragma warning disable TWA0023
```

```ini
dotnet_diagnostic.TWA0023.severity = none
```
