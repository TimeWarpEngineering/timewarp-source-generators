# TimeWarp Source Generators Documentation

## Quick Start

1. **Add the package**: Reference TimeWarp.SourceGenerators
2. **Configure analyzers**: Edit `.editorconfig`
3. **Build**: See diagnostics and generated code

## Documentation

### [Developer Documentation](./developer/overview.md)
Technical documentation for developers using or contributing to the project.

## What's Included

### Analyzers
- **TW0001** - File name kebab-case enforcement (single- and multi-dot basenames)
- **TW0007** - File-level usings belong in kebab-case `global-usings.cs`
- **TWA0004** - `#region Purpose` in every non-generated C# file (moved from Architecture.Analyzers, same id)
- **TWA0023** - Identifier ends with its type stem (moved, same id)
- **TWA0038** - File length, 500 lines by default (moved, same id)
- **TWA0053** - Comment outside Purpose, Design, or Open Questions
- **TWA0054** - Task number or dating phrase inside those regions
- **TWA0055** - Override of a virtual void, Task, or ValueTask calls its base method

The package generates `TypeStemIdentifierAttribute` for [TWA0023](developer/reference/analyzers/type-stem-identifier-analyzer.md) and `OmitsBaseCallAttribute` for [TWA0055](developer/reference/analyzers/override-calls-base-analyzer.md). TW0001 runs as an incremental generator that only reports diagnostics. TW0007, TWA0004, TWA0023, TWA0038, TWA0053, TWA0054, and TWA0055 are diagnostic analyzers. XML documentation stays in the C# file.

**TW0001** and **TW0007** use the **TW** prefix. **TWA0004**, **TWA0023**, and **TWA0038** keep the Architecture ids so existing `.editorconfig` keys still apply. **TWA0053** and **TWA0054** are comment-region rules in this package. **TWA0055** is the base-call rule. Every other **TWA\*** id stays in TimeWarp.Architecture.Analyzers.

## Configuration

All configuration through `.editorconfig`:

```ini
# Example: opt out of kebab-case file names
dotnet_diagnostic.TW0001.severity = none
```

## Philosophy

- Everything uses kebab-case
- Rules are on by default. A repo opts out with `dotnet_diagnostic.<id>.severity = none`
- Performance first
- Highly configurable
