# TypeStemIdentifierAnalyzer (TWA0023)

## Overview

For a named type that already names the role, the identifier is the type name. Interfaces drop a leading `I` when the second character is uppercase. Two instances keep the type as the head (`CatalogHttpClient`, `BillingHttpClient`). Casing does not matter: `HttpClient` and `httpClient` both pass.

This rule moved from `TimeWarp.Architecture.Analyzers`. The id is still **TWA0023**. It is on by default.

The opt-out attribute stays in `TimeWarp.Architecture.Attributes`. The analyzer matches the simple name `TypeStemIdentifierAttribute` and requires a non-empty reason. It does not reference that package.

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

Fields, properties (not indexers), parameters (methods, constructors, primary constructors, lambdas), locals, out-var and deconstruction designations, `foreach`, and `catch`.

## Not checked

Primitives and untyped boxes (`string`, `List<T>`, `Task`, and the rest of that skip set), arrays, discards, method and type names, overrides, explicit interface implementations, setter `value`, extension `this`, enum members, and compiler-generated names.

Value-like types whose names do not name the role are also skipped, matched by metadata name: `System.Guid`, `System.DateTime`, `System.DateTimeOffset`, `System.DateOnly`, `System.TimeOnly`, `System.TimeSpan`, and `System.Text.Json.JsonElement`. `OneOf<...>` and `OneOfBase<...>` in the `OneOf` namespace are skipped at any arity. `Nullable<T>` is unwrapped first, so `Guid?` is the same skip. A property of one of these types is skipped. A property of any other named type still reports. A typed id such as `TenantId` is not in the skip set.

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
