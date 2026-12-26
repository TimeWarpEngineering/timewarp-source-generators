# Analyzers Reference

All rules are enabled by default. Follow a rule ID for examples, exceptions and configuration options.

| Rule ID | Reports | Category | Default severity | Code fix |
| --- | --- | --- | --- | --- |
| [TW0001](file-name-rule-analyzer.md) | A C# file name with a segment outside kebab-case | Naming | Info | None |
| [TW0007](global-usings-rule-analyzer.md) | A file-level `using` that belongs in `global-usings.cs` | Usage | Warning | None |
| [TWA0004](purpose-region-analyzer.md) | A source file missing `#region Purpose` | Documentation | Warning | None |
| [TWA0023](type-stem-identifier-analyzer.md) | An identifier that does not end with its type stem | Naming | Warning | None |
| [TWA0038](file-length-analyzer.md) | A file over the line limit (500 by default) | Maintainability | Warning | None |
| [TWA0053](comment-region-analyzer.md) | A comment, including XML documentation, outside Purpose, Design or Open Questions or after the first code token in one of those regions | Documentation | Warning | Remove the comment |
| [TWA0054](comment-region-analyzer.md) | A dating phrase or a parenthesized number in the opening comments of those regions | Documentation | Warning | None |
| [TWA0055](override-calls-base-analyzer.md) | An override that omits the base call or discards its task | Usage | Warning | Insert the call or await an existing discarded call |

## Common Configuration

Use `.editorconfig` to set severities and supported rule options.

```ini
# Opt out
dotnet_diagnostic.TW0001.severity = none

# Configure an exception (one file name pattern)
dotnet_diagnostic.TW0001.excluded_files = Legacy*.cs
```

The compiler ends an `.editorconfig` value at the first `;` or `#`. Separate list entries with `,` where a key accepts it (`exclude_paths`, `allowed_prefixes`, `exempt_methods`).

## Suppression Methods

1. **Pragma** (not TW0001, which reports at offset 0 before any directive):
   ```csharp
   #pragma warning disable TW0007
   ```

2. **Project-wide**:
   ```xml
   <NoWarn>TW0001</NoWarn>
   ```

3. **EditorConfig**:
   ```ini
   dotnet_diagnostic.TW0001.severity = none
   ```
