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
The package generates one source file into each compilation: `OmitsBaseCallAttribute.g.cs`, the internal `TimeWarp.SourceGenerators.OmitsBaseCallAttribute` that opts a method out of TWA0055. Roslyn's `Microsoft.CodeAnalysis.EmbeddedAttribute` is added beside it, so the type stays inside the compilation. TW0001 runs as an incremental generator that adds no source and only reports diagnostics. The other rules run as diagnostic analyzers.

## Configuration and code fixes

The [analyzer table](./analyzers/overview.md) lists default severities and available code fixes. Follow a rule ID for its `.editorconfig` keys.
