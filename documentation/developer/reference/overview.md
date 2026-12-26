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
[`OptOutAttributeGenerator`](source-generators/overview.md) emits two internal attributes in `OptOutAttributes.g.cs`. `TimeWarp.SourceGenerators.TypeStemIdentifierAttribute` opts fields, properties and parameters out of [TWA0023](analyzers/type-stem-identifier-analyzer.md). `TimeWarp.SourceGenerators.OmitsBaseCallAttribute` opts methods out of [TWA0055](analyzers/override-calls-base-analyzer.md). Roslyn’s `Microsoft.CodeAnalysis.EmbeddedAttribute` keeps both types local to the compilation. TW0001 runs as an incremental generator that adds no source and only reports diagnostics. The other rules run as diagnostic analyzers.

## Configuration and code fixes

The [analyzer table](./analyzers/overview.md) lists default severities and available code fixes. Follow a rule ID for its `.editorconfig` keys.
