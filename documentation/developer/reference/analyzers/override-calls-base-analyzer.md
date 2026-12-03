# OverrideCallsBaseAnalyzer (TWA0055)

## Overview

An override of a virtual method calls the method it overrides. The base may be empty and gain behavior later. The check does not read the base body.

The rule is on by default.

## Rule Details

- **Rule ID**: TWA0055
- **Category**: Usage
- **Default Severity**: Warning (enabled)
- **Message**: '{0}' does not call base '{1}.{0}'

The diagnostic is on the method name. The message names the method and the base type.

## Reported

An `override` whose overridden method is virtual and not abstract, whose return type is `void`, `Task`, or `ValueTask`, and whose body has no `base.Method(...)` that binds to that method.

`await base.M()`, `return base.M()`, a non-async expression-bodied `=> base.M()`, and a call inside a branch all count. A bare `base.M();` whose return is `Task` or `ValueTask` does not count, including a parenthesized call. An async expression body that is only that call (`async Task M() => base.M()`) does not count, because the task is discarded. `=> await base.M()` counts. A call inside a lambda, an anonymous method, or a local function does not. The rule does not require the call on every path.

## Not reported

- An override of an abstract method
- A return type other than `void`, `Task`, or `ValueTask` (`string`, `bool`, `Task<T>`, `ValueTask<T>`)
- A member declared on `System.Object`
- Property, indexer, and event overrides
- Generated code

## Opt out

One method, with a non-empty reason. The generator emits `OmitsBaseCallAttribute` in namespace `TimeWarp.SourceGenerators`. The type is `internal` and marked `[Microsoft.CodeAnalysis.Embedded]`, so a project with `InternalsVisibleTo` does not see a second copy:

```csharp
using TimeWarp.SourceGenerators;

[OmitsBaseCall("base stays empty")]
public override void Save()
{
}
```

An empty or whitespace reason still reports.

A list of base methods, `Namespace.Type.Method`, separated by `;` or `,`. Nested types use dots. A generic type uses its name without arity (`Sample.Box.Reset` for `Box<T>.Reset`). A `global::` prefix is ignored. Overloads of one name are exempt together.

```ini
dotnet_diagnostic.TWA0055.exempt_methods = Sample.BaseWidget.Save;Sample.Box.Reset
```

The whole rule:

```ini
dotnet_diagnostic.TWA0055.severity = none
```

## Code fix

Inserts `base.M(args);` as the first statement and passes the override's parameters in order, keeping `ref`, `out`, `in`, `ref readonly`, and a verbatim `@` on the method or a parameter. An `async` override that does not return `void` gets `await base.M(args);`. An `async void` override inserts the call without `await`. An expression-bodied member becomes a block. When an async override already discards a base call of the overridden method, the fix awaits that call and does not insert a second one. The call matches when the invocation's symbol is that method (`OriginalDefinition`), so an omitted optional argument, a `params` list, and named arguments still match. A same-name overload with the same argument count is left as written, and the fix inserts the real call beside it. An async expression body that is only that call becomes `=> await base.M(...);`. A non-async `Task` or `ValueTask` override gets no fix, because a bare call would discard the task.
