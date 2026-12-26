# Reference Documentation

## Overview

Detailed technical reference for all components.

## Categories

### [Analyzers](./analyzers/overview.md)
Complete reference for all code analyzers:
- Configuration options
- Diagnostic messages
- Suppression methods

### [Source Generators](./source-generators/overview.md)
[`OptOutAttributeGenerator`](source-generators/overview.md) emits two internal attributes in `OptOutAttributes.g.cs`. `TimeWarp.SourceGenerators.TypeStemIdentifierAttribute` opts fields, properties and parameters out of [TWA0023](analyzers/type-stem-identifier-analyzer.md). `TimeWarp.SourceGenerators.OmitsBaseCallAttribute` opts methods out of [TWA0055](analyzers/override-calls-base-analyzer.md). Roslyn’s `Microsoft.CodeAnalysis.EmbeddedAttribute` keeps both types local to the compilation. TW0001 runs as an incremental generator that adds no source and only reports diagnostics. TW0007, TWA0004, TWA0023, TWA0038, TWA0053, TWA0054, and TWA0055 are diagnostic analyzers. XML documentation stays in the C# file.

## API Reference

### DiagnosticDescriptor Properties
- **Id**: Unique identifier (e.g., TW0001)
- **Category**: Grouping for related rules
- **Severity**: Default severity level
- **IsEnabledByDefault**: Whether active without configuration

### Configuration Keys
- `dotnet_diagnostic.<RuleId>.severity` (every rule)
- `dotnet_diagnostic.TW0001.excluded_files`, `dotnet_diagnostic.TW0007.excluded_files` (one file name pattern)
- `dotnet_diagnostic.TW0007.filename`
- `dotnet_diagnostic.TWA0038.max_lines`, `dotnet_diagnostic.TWA0038.exclude_paths`
- `dotnet_diagnostic.TWA0053.allowed_prefixes`
- `dotnet_diagnostic.TWA0055.exempt_methods`

In an `.editorconfig` file the compiler ends a value at the first `;` or `#`. Separate list entries with `,` where the key accepts it (`exclude_paths`, `allowed_prefixes`, `exempt_methods`).

### Code Fixes
- TWA0053: remove the comment
- TWA0055: insert the base call

Every other rule is a diagnostic only.
