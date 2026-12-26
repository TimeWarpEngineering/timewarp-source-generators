# FileNameRuleAnalyzer (TW0001)

## Overview

The FileNameRuleAnalyzer enforces kebab-case naming conventions for C# source files. This analyzer helps maintain consistent file naming across projects that prefer kebab-case (e.g., `my-component.cs`) over traditional PascalCase.

## Rule Details

- **Rule ID**: TW0001
- **Category**: Naming
- **Default Severity**: Info (enabled)
- **Message**: File '{0}' should use kebab-case naming convention (e.g., 'my-file.cs' or 'my-type.my-partial.cs')

> **Diagnostic ID (SSOT):** This rule is **TW0001** from TimeWarp.SourceGenerators. It is **not** a TimeWarp Architecture analyzer (`TWA*`). Do **not** enable or suppress it with `TWA001` / `dotnet_diagnostic.TWA001.*` — use `dotnet_diagnostic.TW0001.*` in `.editorconfig`, or `<NoWarn>$(NoWarn);TW0001</NoWarn>` in the project. A `#pragma warning disable` does not suppress TW0001 (see [Suppressing Violations](#suppressing-violations)).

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

Exclude one file name pattern from the rule:

```ini
dotnet_diagnostic.TW0001.excluded_files = Legacy*.cs
```

Each entry is a file name, not a path. `*` matches any run of characters and is the only wildcard. Every other character is literal, so `legacy(*.cs` and `Widget[1]*.cs` match names that contain `(` and `[1]`. Matching ignores case, and an entry without `*` is an exact file name.

The analyzer splits the value on `;`, and a comma is part of a name. In an `.editorconfig` file, though, the compiler reads `;` and `#` as the start of a comment, so the value ends there. `excluded_files = Program.cs;Startup.cs` reaches the analyzer as `Program.cs`, and `Startup.cs` is still reported. To exclude several files, turn the rule off in a section that names them:

```ini
[{Program,Startup}.cs]
dotnet_diagnostic.TW0001.severity = none

[*.Designer.cs]
dotnet_diagnostic.TW0001.severity = none
```

A section without `/` matches that file name in every folder.

The rule checks only `.cs` files. Default exceptions, applied before `excluded_files`:
- Generated files (`*.g.cs`, `*.Generated.cs`, `*.generated.cs`, `*.designer.cs`, `*.Designer.cs`, `*.GlobalUsings.g.cs`)
- Razor component code-behind files (`*.razor.cs`) - must match their `.razor` file names
- Assembly metadata (`*AssemblyInfo.cs`, `*.AssemblyAttributes.cs`)

### Build output

Files in an `obj/`, `bin/`, or `artifacts/generated/` folder are not reported, and neither are `TemporaryGeneratedFile_*` files. The folder must be below the project directory or `$(RepositoryRoot)`, whichever is deeper and contains the file. A checkout under a folder such as `/home/me/bin/` is still checked. When neither root contains the file (both keys absent, or a file elsewhere), the whole path is checked. The package's `build/TimeWarp.SourceGenerators.props` makes `ProjectDir` and `RepositoryRoot` visible to the analyzer.

The rule skips files under the NuGet package root, plus files whose absolute paths fall outside both the project directory and `$(RepositoryRoot)` when both roots are known.

## Implementation Details

The rule is an `IIncrementalGenerator` that adds no source and only reports. It enumerates every syntax tree on each compilation change, and the driver compares its outputs by position. Measured in task 055-008 ([findings](../../../../spikes/analyzer-hot-paths/findings.md)):

- Editing or appending one file reruns the check for that file only.
- Removing or inserting a file reruns the check for every file after it. That costs no more than a cold run.
- A cold run costs about 5 µs a file, under 0.5% of binding time on three TimeWarp repositories (one cold-run median reached 1.2%).

The diagnostic is at the start of the file (line 1, column 1).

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
# Kebab-case file names are on by default at Info. Raise it:
dotnet_diagnostic.TW0001.severity = warning

# Keep the conventional PascalCase entry points
[{Program,Startup,GlobalUsings}.cs]
dotnet_diagnostic.TW0001.severity = none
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

`#pragma warning disable TW0001` does not work, even on the first line: the diagnostic sits at offset 0, before any directive can take effect. Use one of these instead:

```ini
# One file, in .editorconfig
[LegacyAPIClient.cs]
dotnet_diagnostic.TW0001.severity = none
```

```xml
<!-- A whole project -->
<PropertyGroup>
  <NoWarn>$(NoWarn);TW0001</NoWarn>
</PropertyGroup>
```
