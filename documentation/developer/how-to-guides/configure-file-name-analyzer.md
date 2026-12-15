# How to Configure the File Name Analyzer

This guide walks you through configuring the **TW0001** file name analyzer to enforce kebab-case naming in your project.

> **ID reminder:** The rule ID is **TW0001** (`dotnet_diagnostic.TW0001.*`). Do **not** use Architecture IDs such as `TWA001` / `TWA*` — those belong to TimeWarp Architecture, not this package.

## Prerequisites

- TimeWarp.SourceGenerators package referenced in your project
- An `.editorconfig` file in your project root

## Step 1: Opt out, or raise the severity

The rule is on by default at Info. Add the following to `.editorconfig` to turn it off or raise it:

```ini
[*.cs]
dotnet_diagnostic.TW0001.severity = none
```

Severity options:
- `none` - Off
- `suggestion` - Shows as a suggestion in the IDE
- `warning` - Shows as a warning
- `error` - Fails the build

## Step 2: Configure Exceptions

`excluded_files` takes one file name pattern, where `*` is the only wildcard:

```ini
dotnet_diagnostic.TW0001.excluded_files = Legacy*.cs
```

The compiler ends an `.editorconfig` value at the first `;` or `#`, so a `;`-separated list keeps only its first entry. To exclude several files, turn the rule off in a section that names them:

```ini
[{Program,Startup}.cs]
dotnet_diagnostic.TW0001.severity = none
```

Generated files (`*.g.cs`, `*.Designer.cs`, and the rest), `*.razor.cs`, and assembly-info files are excluded by default.

## Step 3: Test the Configuration

1. Build your project
2. Check for TW0001 warnings on non-kebab-case files
3. Verify exceptions are working

## Step 4: Gradual Adoption

For existing projects, start with specific folders:

```ini
# Global setting - suggestion only
[*.cs]
dotnet_diagnostic.TW0001.severity = suggestion

# Strict for new features
[Features/**.cs]
dotnet_diagnostic.TW0001.severity = error
```

## Step 5: Fix Violations

Rename files to kebab-case:
- `UserService.cs` → `user-service.cs`
- `IDataProcessor.cs` → `i-data-processor.cs`

**Multi-dot partials** (e.g. state/action files) are valid when **every** segment is kebab-case.
Only rename non-kebab segments; do not collapse multi-dot names into a single stem:

| Invalid | Valid |
|---------|--------|
| `ApplicationState.CloseModal.cs` | `application-state.close-modal.cs` |
| `application-state.CloseModal.cs` | `application-state.close-modal.cs` |
| `application_state.close_modal.cs` | `application-state.close-modal.cs` |

Valid multi-dot examples (no rename needed):
- `application-state.close-modal.cs`
- `counter-state.increment-counter.cs`
- `weather-forecasts-state.fetch-weather-forecasts.cs`

## Troubleshooting

### Too Many Violations
Add more exception patterns or reduce severity to `suggestion`.

### Exceptions Not Working
- Check pattern syntax: an entry is a file name, and `*` is the only wildcard (a comma, `?`, `(` or `[` is a literal character)
- Only the text before the first `;` or `#` reaches the analyzer. Use a `[{A,B}.cs]` section with `severity = none` for several files
- `#pragma warning disable TW0001` does not suppress this rule; use `.editorconfig` or `<NoWarn>`
- Verify `.editorconfig` is in the correct location

### Analyzer Not Running
- Clean and rebuild the project
- Check that the package is properly referenced
- Confirm severity uses **`dotnet_diagnostic.TW0001.severity`**, not `TWA001` / `TWA*`
- If you previously configured `dotnet_diagnostic.TWA001.*`, switch those keys to `dotnet_diagnostic.TW0001.*` — Architecture `TWA*` IDs do not control this package’s analyzer
- If you previously wrote `#pragma warning disable TWA001`, do not replace it with a TW0001 pragma, which does not suppress this rule; delete it and use `.editorconfig` or `<NoWarn>`
