# How to Configure the Global Usings Analyzer

This guide walks through **TW0007**, which requires file-level `using` directives to live in kebab-case `global-usings.cs`. The rule is on by default.

> **ID reminder:** The rule ID is **TW0007** (`dotnet_diagnostic.TW0007.*`). Do **not** use Architecture IDs such as `TWA*` or the old BDSoftware `globalusingsanalyzer0003` keys.

## Prerequisites

- TimeWarp.SourceGenerators **≥ 1.0.0-beta.11**
- An `.editorconfig` file in your project or repo root

## Step 1: Opt out, or keep the warning

```ini
[*.cs]
dotnet_diagnostic.TW0007.severity = none
dotnet_diagnostic.TW0007.filename = global-usings.cs
```

Severity options:

- `none` — off
- `suggestion` — IDE suggestion
- `warning` — warning (default)
- `error` — fails the build

## Step 2: Choose the global-usings filename

TimeWarp default is kebab **`global-usings.cs`**. If a repo still uses PascalCase:

```ini
dotnet_diagnostic.TW0007.filename = GlobalUsings.cs
```

The diagnostic message names this file: `Move 'System.Text' to 'global-usings.cs'`.

## Step 3: Exclude files if needed

```ini
dotnet_diagnostic.TW0007.excluded_files = legacy-usings.cs
```

The value is one file name pattern (`*` is the only wildcard). The compiler ends an `.editorconfig` value at the first `;` or `#`, so for several files use a section instead:

```ini
[{Program,legacy-usings}.cs]
dotnet_diagnostic.TW0007.severity = none
```

`global using`, `using static`, aliases, generated files, and the configured global-usings file are skipped without extra config.

A file whose text starts with `#!` is a runfile. It cannot see the project `global-usings.cs`, so TW0007 skips it and the usings stay next to its `#:package` lines. A file pulled in by `#:include` has no shebang. Name that file here when its usings must stay.

## Step 4: Move reported usings

For each TW0007:

1. Add `global using The.Namespace;` to `global-usings.cs`
2. Delete the file-level `using The.Namespace;`

Namespace-first file-scoped files are in scope (this is the gap in GlobalUsingsAnalyzer 1.4.0):

```csharp
namespace Sample;
using System.Text; // TW0007
```

## Troubleshooting

### Analyzer not running

- Pin TimeWarp.SourceGenerators **≥ 1.0.0-beta.11**
- Confirm `dotnet_diagnostic.TW0007.severity` is not `none`
- Clean and rebuild

### Still seeing BDSoftware 0003 only

TW0007 replaces GlobalUsingsAnalyzer. Remove the BDSoftware package and its `dotnet_diagnostic.globalusingsanalyzer000*` keys. Do not add `GlobalUsingsAnalyzer` from BDSoftware.
