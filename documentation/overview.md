# TimeWarp Source Generators Documentation

## Quick Start

1. **Add the package**: Reference TimeWarp.SourceGenerators
2. **Configure analyzers**: Edit `.editorconfig`
3. **Build**: See diagnostics and generated code

## Documentation

### [Developer Documentation](./developer/overview.md)
Technical documentation for developers using or contributing to the project.

## What's Included

See the [analyzer reference](./developer/reference/analyzers/overview.md) for all rules, default severities and code fixes.

The package generates `TypeStemIdentifierAttribute` for [TWA0023](developer/reference/analyzers/type-stem-identifier-analyzer.md) and `OmitsBaseCallAttribute` for [TWA0055](developer/reference/analyzers/override-calls-base-analyzer.md). TW0001 runs as an incremental generator that reports diagnostics. The other rules run as diagnostic analyzers.

## Configuration

Set rule severities and supported options in `.editorconfig`.

```ini
# Example: opt out of kebab-case file names
dotnet_diagnostic.TW0001.severity = none
```

## Philosophy

- Everything uses kebab-case
- Rules are on by default. A repo opts out with `dotnet_diagnostic.<id>.severity = none`
- Performance first
- Highly configurable
