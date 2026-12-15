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

Add patterns for files that should be excluded:

```ini
dotnet_diagnostic.TW0001.excluded_files = *.g.cs;*.Generated.cs;Program.cs
```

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
- Check pattern syntax: entries are file names separated by `;`, and `*` is the only wildcard (a comma, `?`, `(` or `[` is a literal character)
- Verify `.editorconfig` is in the correct location

### Analyzer Not Running
- Clean and rebuild the project
- Check that the package is properly referenced
- Confirm severity uses **`dotnet_diagnostic.TW0001.severity`**, not `TWA001` / `TWA*`
- If you previously configured `dotnet_diagnostic.TWA001.*` or `#pragma warning disable TWA001`, switch those keys to **TW0001** — Architecture `TWA*` IDs do not control this package’s analyzer
