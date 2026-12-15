# Developer Documentation

## Structure

This documentation follows a clear hierarchy:

### [Conceptual](./conceptual/overview.md)
Understanding the design decisions and philosophy:
- [Analyzer Release Tracking](./conceptual/analyzer-release-tracking.md) - Why we keep rules "unshipped"

### [How-to Guides](./how-to-guides/overview.md)
Step-by-step instructions:
- [Configure File Name Analyzer](./how-to-guides/configure-file-name-analyzer.md)
- [Configure Global Usings Analyzer](./how-to-guides/configure-global-usings-analyzer.md)

### [Reference](./reference/overview.md)
Detailed technical documentation:
- [Analyzers](./reference/analyzers/overview.md)
  - [File Name Rule Analyzer](./reference/analyzers/file-name-rule-analyzer.md) (TW0001)
  - [Global Usings Rule Analyzer](./reference/analyzers/global-usings-rule-analyzer.md) (TW0007)
  - [Purpose Region Analyzer](./reference/analyzers/purpose-region-analyzer.md) (TWA0004)
  - [Type Stem Identifier Analyzer](./reference/analyzers/type-stem-identifier-analyzer.md) (TWA0023)
  - [File Length Analyzer](./reference/analyzers/file-length-analyzer.md) (TWA0038)
  - [Comment Region Analyzer](./reference/analyzers/comment-region-analyzer.md) (TWA0053, TWA0054)
  - [Override Calls Base Analyzer](./reference/analyzers/override-calls-base-analyzer.md) (TWA0055)
- [Source Generators](./reference/source-generators/overview.md)

### [Roadmap](./roadmap.md)
Future plans and feature ideas

## Quick Links

- Configure analyzers: `.editorconfig`
- Add analyzer: Reference the NuGet package
- Suppress warnings: Use `.editorconfig`, `<NoWarn>`, or `#pragma` (not TW0001, which reports at offset 0)

## Principles

1. **Kebab-case everywhere** - All files and directories use kebab-case
2. **On by default** - Rules report without an `.editorconfig` entry. A repo opts out with `dotnet_diagnostic.<id>.severity = none`
3. **Performance first** - Diagnostic analyzers stay narrow
4. **Flexible configuration** - Full control via `.editorconfig`
