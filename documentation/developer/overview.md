# Developer Documentation

## Structure

This documentation follows a clear hierarchy:

### [Conceptual](./conceptual/overview.md)
Understanding the design decisions and philosophy:
- [Analyzer Release Tracking](./conceptual/analyzer-release-tracking.md) - Why we keep rules "unshipped"

### [How-to Guides](./how-to-guides/overview.md)
Configure file names and global usings.

### [Reference](./reference/overview.md)
Detailed technical documentation:
- [Analyzers](./reference/analyzers/overview.md)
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
4. **Flexible configuration** - Set severities and rule-specific options in `.editorconfig`
