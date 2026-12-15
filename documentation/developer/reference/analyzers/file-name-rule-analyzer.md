# FileNameRuleAnalyzer (TW0001)

## Overview

The FileNameRuleAnalyzer enforces kebab-case naming conventions for C# source files. This analyzer helps maintain consistent file naming across projects that prefer kebab-case (e.g., `my-component.cs`) over traditional PascalCase.

## Rule Details

- **Rule ID**: TW0001
- **Category**: Naming
- **Default Severity**: Info (enabled)
- **Message**: File '{0}' should use kebab-case naming convention (e.g., 'my-file.cs' or 'my-type.my-partial.cs')

> **Diagnostic ID (SSOT):** This rule is **TW0001** from TimeWarp.SourceGenerators. It is **not** a TimeWarp Architecture analyzer (`TWA*`). Do **not** enable or suppress it with `TWA001` / `dotnet_diagnostic.TWA001.*` — use `dotnet_diagnostic.TW0001.*` and `#pragma warning disable TW0001`.

## Kebab-Case Pattern

Valid kebab-case file names must:
- Start with a lowercase letter
- Use only lowercase letters and numbers
- Separate words with hyphens (-)
- Not contain consecutive hyphens
- End with `.cs` extension
- **Multi-dot basenames** are allowed when **every** segment between dots is itself kebab-case
  (common for partials such as state/action files)

Pattern (conceptual):

```text
^[a-z][a-z0-9]*(?:-[a-z0-9]+)*(?:\.[a-z][a-z0-9]*(?:-[a-z0-9]+)*)*\.cs$
```

### Valid Examples
- `user-service.cs`
- `data-processor.cs`
- `my-component.cs`
- `api-client-v2.cs`
- `application-state.close-modal.cs` (multi-dot partial)
- `counter-state.increment-counter.cs` (multi-dot partial)
- `weather-forecasts-state.fetch-weather-forecasts.cs` (multi-dot partial)

### Invalid Examples
- `UserService.cs` (PascalCase)
- `userService.cs` (camelCase)
- `user_service.cs` (snake_case)
- `user--service.cs` (consecutive hyphens)
- `-user-service.cs` (starts with hyphen)
- `ApplicationState.CloseModal.cs` (Pascal multi-dot)
- `application-state.CloseModal.cs` (mixed multi-dot; one Pascal segment)
- `application_state.close_modal.cs` (snake_case segments)

## Configuration

### Opt out

The rule is on by default at Info. Raise it, or turn it off, in `.editorconfig`:

```ini
dotnet_diagnostic.TW0001.severity = none

# Or as an error to fail builds
dotnet_diagnostic.TW0001.severity = error

# Or as a suggestion
dotnet_diagnostic.TW0001.severity = suggestion
```

### Exception Patterns

Configure files that should be excluded from the rule:

```ini
dotnet_diagnostic.TW0001.excluded_files = *.g.cs;*.Generated.cs;GlobalUsings.cs;Program.cs;Startup.cs
```

Each entry is a file name, not a path. `;` separates entries; a comma is part of the name. `*` matches any run of characters and is the only wildcard. Every other character is literal, so `legacy(*.cs` and `Widget[1]*.cs` match names that contain `(` and `[1]`. Matching ignores case, and an entry without `*` is an exact file name.

Default exceptions include:
- Generated files (`*.g.cs`, `*.Generated.cs`, `*.designer.cs`)
- Razor component code-behind files (`*.razor.cs`) - must match their `.razor` file names
- Build files (`Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props`)
- Assembly metadata (`AssemblyInfo.cs`)
- Analyzer tracking files (`AnalyzerReleases.Shipped.md`, `AnalyzerReleases.Unshipped.md`)

### Build output

Files in an `obj/`, `bin/`, or `artifacts/generated/` folder are not reported, and neither are `TemporaryGeneratedFile_*` files. The folder must be below the project directory or `$(RepositoryRoot)`, whichever is deeper and contains the file. A checkout under a folder such as `/home/me/bin/` is still checked. When neither root contains the file (both keys absent, or a file elsewhere), the whole path is checked. The package's `build/TimeWarp.SourceGenerators.props` makes `ProjectDir` and `RepositoryRoot` visible to the analyzer.

Files that a NuGet package compiles in are reported like the project's own files. TW0001 has no package-ownership rule.

## Implementation Details

The analyzer is implemented as an `IIncrementalGenerator` for optimal performance:
- Only re-analyzes changed files
- Efficient caching of analysis results
- Minimal impact on build times

## Use Cases

This analyzer is useful for:
- Teams transitioning from other languages (e.g., JavaScript/TypeScript) that use kebab-case
- Projects that want to align file naming with URL patterns
- Maintaining consistency with kebab-case component naming in frameworks

## Examples

### Project-Wide Configuration

In your root `.editorconfig`:

```ini
[*.cs]
# Kebab-case file names are on by default. Opt out:
dotnet_diagnostic.TW0001.severity = none

# But allow exceptions for specific patterns
dotnet_diagnostic.TW0001.excluded_files = *.g.cs;*.Generated.cs;*.designer.cs;Program.cs;Startup.cs;GlobalUsings.cs;AssemblyInfo.cs
```

### Gradual Adoption

For existing projects, start with suggestion severity:

```ini
[*.cs]
dotnet_diagnostic.TW0001.severity = suggestion

# Only enforce in new feature folders
[Features/**.cs]
dotnet_diagnostic.TW0001.severity = warning
```

## Suppressing Violations

For specific files that need exceptions beyond the configured patterns:

```csharp
#pragma warning disable TW0001 // File name should use kebab-case
// File: LegacyAPIClient.cs
#pragma warning restore TW0001
```

Or in the project file:

```xml
<ItemGroup>
  <Compile Update="LegacyAPIClient.cs">
    <AnalyzerSuppression>TW0001</AnalyzerSuppression>
  </Compile>
</ItemGroup>
```
