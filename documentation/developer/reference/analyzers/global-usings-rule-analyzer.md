# GlobalUsingsRuleAnalyzer (TW0007)

## Overview

The GlobalUsingsRuleAnalyzer reports file-level `using` directives that should be moved to the project global-usings file as `global using` directives. Unlike third-party GlobalUsingsAnalyzer 1.4.0, this rule visits **every** `UsingDirectiveSyntax` in the tree — compilation-unit usings **and** usings on file-scoped or block namespaces — so TimeWarp's namespace-first file-scoped layout is covered.

## Rule Details

- **Rule ID**: TW0007
- **Category**: Usage
- **Default Severity**: Warning (enabled)
- **Message**: Move '{0}' to '{1}'

> Use `dotnet_diagnostic.TW0007.*` in `.editorconfig`. This rule has a `TW` ID, not a `TWA*` ID.

## What is reported

Reported:

- `using System.Text;` before a namespace
- `namespace Sample;` then `using System.Text;` (file-scoped, namespace-first)
- `using` directives inside a block namespace

Not reported:

- `global using …`
- `using static …`
- aliases (`using X = Y;`)
- generated files, `TemporaryGeneratedFile_*` files, and files in an `obj/`, `bin/`, or `artifacts/generated/` folder below the project directory or `$(RepositoryRoot)`. An ancestor folder above the checkout with one of those names does not count. When neither root contains the file, the whole path is checked.
- the configured global-usings file itself (default `global-usings.cs`)
- files under the NuGet package root, plus files whose absolute paths fall outside both the project directory and `$(RepositoryRoot)` when both roots are known
- files listed in `dotnet_diagnostic.TW0007.excluded_files`
- a file whose text starts with `#!` (a runfile; its usings stay in the file)

## Move a reported using

If a runfile pulls in a file with `#:include`, keep the included file’s usings in place. The included file has no `#!` line of its own, so TW0007 still reports its usings. The runfile cannot see the project’s `global-usings.cs`. Add the included file’s name to `dotnet_diagnostic.TW0007.excluded_files` or set `dotnet_diagnostic.TW0007.severity = none` in an `.editorconfig` section for that file.

For ordinary project files, follow these steps.

1. Add `global using System.Text;` to `global-usings.cs` (or the configured file), substituting the namespace from the diagnostic.
2. Delete `using System.Text;` from the original file, even if it appears after a file-scoped namespace declaration.

## Configuration

The rule is on by default. Opt out, or keep the warning, in `.editorconfig`:

```ini
[*.cs]
dotnet_diagnostic.TW0007.severity = none
dotnet_diagnostic.TW0007.filename = global-usings.cs
```

Severity options: `none`, `suggestion`, `warning` (default), `error`.

### Filename

Default is kebab-case **`global-usings.cs`**. Repos that still use PascalCase can set:

```ini
dotnet_diagnostic.TW0007.filename = GlobalUsings.cs
```

### Exceptions

```ini
dotnet_diagnostic.TW0007.excluded_files = *.KeepUsings.cs
```

Each entry is a file name. The analyzer splits the value on `;`, and a comma is part of the name. In an `.editorconfig` file the compiler ends the value at the first `;` or `#`, so only one entry reaches the analyzer. For several files, turn the rule off in a section such as `[{Program,legacy-usings}.cs]` with `dotnet_diagnostic.TW0007.severity = none`. `*` is the only wildcard, every other character is literal, and matching ignores case.

Default exceptions include generated and designer patterns (`*.g.cs`, `*.Generated.cs`, `*.designer.cs`, `*.razor.cs`, assembly-info / GlobalUsings.g.cs).

## Implementation Details

Implemented as a `DiagnosticAnalyzer` (not an incremental generator) so namespace-owned usings are not missed. Code-fix (move + append to the global-usings file) is out of scope.

## Suppressing Violations

```csharp
#pragma warning disable TW0007 // Move using to global-usings.cs
using Rare.Namespace;
#pragma warning restore TW0007
```

Or in `.editorconfig`:

```ini
dotnet_diagnostic.TW0007.severity = none
```
