# Release Notes

See the [analyzer reference](./developer/reference/analyzers/overview.md) for current rules and defaults.

## 1.0.0-beta.24

**Breaking change (task 076).** We removed `excluded_files` from TW0001 and TW0007 and `exclude_paths` from TWA0038. The analyzers silently ignore existing entries. To keep an exclusion, set the rule’s severity to `none` in an `.editorconfig` section matching the affected files, for example `dotnet_diagnostic.TW0007.severity = none`. Each new suppression counts toward the audit, so raise the repository’s suppression baseline accordingly. TW0007 now checks using directives in `*.razor.cs` files.

TWA0004, TWA0023, TWA0055, TW0001 and TW0007 now skip source files under the NuGet package root (task 065). You can remove exclusions added solely for those files. When both the project directory and `$(RepositoryRoot)` are known, these rules also skip files whose absolute paths fall outside both roots. Each rule keeps its existing list of output folders to skip.

TWA0023 now skips every type declared in `System.Collections` or its child namespaces, including comparers and enumerators (task 075). It also skips `IGrouping`, `ILookup`, `IOrderedEnumerable` and `Lazy`. You can remove `[TypeStemIdentifier]` attributes and TWA0023 pragmas used solely for these types.

TWA0053 now allows comments in a Purpose, Design or Open Questions region only before its first code token (task 074). Wrapping a type in a Design region no longer hides comments inside the type. To turn off TWA0053 for a folder, set `dotnet_diagnostic.TWA0053.severity = none` in the matching `.editorconfig` section. TWA0054 matching is unchanged. Bare references such as `task 055` remain allowed.

The package now emits an internal `TimeWarp.SourceGenerators.TypeStemIdentifierAttribute` for fields, properties and parameters (task 070). TWA0023 still matches the attribute by simple name, so existing copies keep working. You can delete your copy when convenient and import `TimeWarp.SourceGenerators` to use the generated attribute.

TWA0055 now exempts `NavigateToCore` and `SetNavigationLockState` on `NavigationManager` and `Write`, `WriteLine`, `WriteAsync`, `WriteLineAsync` and `Flush` on `TextWriter` (task 073). You can delete matching `exempt_methods` entries and `[OmitsBaseCall]` attributes. Keep any opt-out for `TextWriter.FlushAsync` because TWA0055 still checks it.

## 1.0.0-beta.23

TWA0055 (task 055-003):

- A discarded `ConfigureAwait` chain no longer counts as the base call. `base.SaveAsync().ConfigureAwait(false);` as a statement, or as an async expression body, now reports. The match is by symbol: the framework `Task` and `ValueTask` `ConfigureAwait` overloads, including `ConfigureAwaitOptions`. Awaiting, assigning, discard-assigning (`_ =`), or passing the chain still counts. A `ConfigureAwait` you declare yourself is not looked through.
- The code fix awaits a discarded chain in place (`await base.SaveAsync().ConfigureAwait(false);`) and does not insert a second call. The analyzer and the fix compile one shared definition of a discarded call.
- The code fix offers no action, for one diagnostic or fix-all, when its edit would add a compiler error. Awaiting a discarded call inside `lock` is one case. It never falls back to inserting another call.
- The code fix forwards a `ref readonly` parameter as `in`, and passes the method's type parameter names as type arguments.
- The code fix keeps comments, the file's indentation (tabs or spaces, at the file's width), and its line endings (LF or CRLF). When the open brace ends its line, the fix adds one line and changes nothing else. A single-line block or an expression body becomes a block that keeps the original text, comments included.
- `[OmitsBaseCall]` matches only the exact simple name `OmitsBaseCallAttribute`. An attribute whose name only ends with it, such as `NotOmitsBaseCallAttribute`, no longer suppresses TWA0055.
- The generated `OmitsBaseCallAttribute` qualifies framework names with `global::`, so it compiles in a project that declares a namespace such as `TimeWarp.System`.

File exclusions and build-output checks (task 055-004):

- TW0001 and TW0007 `excluded_files`: `*` is the only wildcard, and every other character is literal. An entry such as `legacy(*.cs` used to crash the rule, and `Widget[1]*.cs` matched `Widget1Store.cs`. Both now match only names with those characters. `;` is still the only separator, and a comma is still part of the name.
- Build-output folders are now matched only below the project directory or `$(RepositoryRoot)`. Each rule keeps its own folder list:
  - TW0001 and TW0007 skip `obj/`, `bin/` and `artifacts/generated/`, case-insensitive.
  - TWA0038, TWA0053 and TWA0054 skip `obj/` and `goldens/`, case-sensitive.

  A checkout under a folder such as `/home/me/bin/` (TW0001, TW0007) or `/ci/obj/` (all five rules) was silently skipped and is now checked. When neither root contains the file, the whole path is checked as before.
- TW0001 and TW0007 now skip a relative `obj/`, `bin/` or `artifacts/generated/` path, as TWA0038 already skipped a relative `obj/` or `goldens/` path.

Packaging (task 055-006):

- The package no longer declares a `Microsoft.CodeAnalysis.CSharp` dependency. The compiler and the IDE already host Roslyn, so a consuming project stops restoring it from this package. The analyzer and code-fix DLLs stay under `analyzers/dotnet/cs`, the props stay under `build/` and `buildTransitive/`, and there is still no `lib/` asset.
- Every build of the analyzer project now opens the packed nupkg and fails when it declares a dependency, ships a `lib/` or `ref/` asset, or misses either DLL or props file.
- Assembly `CommitDate` metadata comes only from `TimeWarp.Build.Tasks`. The repository's own second, empty `CommitDate` attribute is gone, and the build fails when a project has more than one or an empty one.

TWA0023 parameters (task 055-002):

- Lambda, anonymous-method and local-function parameters are now checked, as the reference page already said. A lambda or local function inside an override or an interface implementation is checked too. Expect new TWA0023 warnings on those parameters.
- The receiver of a classic extension method (`this HttpClient c`) and of a C# 14 `extension(HttpClient c)` block is no longer reported.
- A partial method, constructor or property pair reports once, on the defining declaration. It used to report once per part.
- `[TypeStemIdentifier("reason")]` matches only the exact simple name `TypeStemIdentifierAttribute`. A name that only ends with it, such as `MyTypeStemIdentifierAttribute`, no longer opts out.

Region and date grammar (task 055-005):

- TWA0004, TWA0053 and TWA0054 read a region's name from the directive, so legal whitespace after `#` (`# region Purpose`, `#\tregion Design`) counts. Such a file used to get TWA0004, and its comments got TWA0053.
- TWA0054 dates are exactly four, two and two digits. `(20260-122-031)` is no longer reported; after a keyword an overlong date matches only its id prefix. Task-number lengths and `(256)`-style sizes are unchanged, and the calendar is still not checked.
- The TWA0053 code fix removes a full-line `/** */` doc comment together with its line break. It used to leave a blank line.

Documentation (task 055-009):

- In an `.editorconfig` file the compiler ends a value at the first `;` or `#`. `excluded_files = Program.cs;Startup.cs` reaches TW0001 and TW0007 as `Program.cs` only, and `allowed_prefixes`, `exclude_paths` and `exempt_methods` keep only their first `;` entry. Analyzer behavior is unchanged. The docs now separate those three lists with `,` and exclude several files from TW0001 or TW0007 with a `[{Program,Startup}.cs]` section that sets `severity = none`.
- `#pragma warning disable TW0001` never suppressed TW0001, which reports at offset 0. The docs now name `.editorconfig` and `<NoWarn>`, and drop the `<AnalyzerSuppression>` item metadata, which MSBuild does not read.
- The docs no longer say the package generates no source (it emits `OmitsBaseCallAttribute`) or that TWA0053 and TWA0054 are off by default, and they name the two code fixes (TWA0053, TWA0055). The TW0001 performance text now states what task 055-008 measured.

## 1.0.0-beta.22

Dependency refresh (task 053). No analyzer or rule changes.

- Dev CLI: `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` 4.0.0-beta.19 to 4.0.0-beta.21, and `TimeWarp.Terminal` 2.0.0-beta.5 to 2.0.0-beta.7.
- Repository build: `TimeWarp.Build.Tasks` 2.0.1-beta.2 to 2.0.1-beta.3 (build-time only, not shipped in the package).

## 1.0.0-beta.21

TWA0023 skips a public property, and the parameters of a public method, when that member implicitly implements an interface member (`IRequestHandler.Handle`, `IEntityTypeConfiguration<T>.Configure`, `IIncrementalGenerator.Initialize`). The interface fixes those names, and CA1725 fails a parameter renamed away from the interface's name. The interface's own declaration still reports, so a name we own is fixed there. A method or property that implements no interface member still reports. TWA0023 also skips `Microsoft.AspNetCore.Components.EventCallback` and `EventCallback<T>`, because `@bind-Value` requires a parameter named `ValueChanged`.

## 1.0.0-beta.20

TWA0023 skips types whose names do not name the role: `Guid`, `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly`, `TimeSpan`, `JsonElement`, and `OneOf` / `OneOfBase` in the `OneOf` namespace at any arity. `Nullable<T>` of those is skipped too. A property is skipped only when its type is one of those. A typed id such as `TenantId`, and every other named type, still reports.

TW0007 skips a file whose text starts with `#!`. A runfile keeps its usings beside its `#:package` lines. A file without a shebang still reports. A file pulled in by `#:include` has no shebang; name it in `dotnet_diagnostic.TW0007.excluded_files`.

## 1.0.0-beta.19

TWA0055 reports an override of a virtual `void`, `Task`, or `ValueTask` method that does not call the base method. A bare `Task` or `ValueTask` call does not count, and neither does an async expression body that is only that call. Warning, on by default. The code fix inserts the base call as the first statement. When an async override already discards a base call of the overridden method, the fix awaits that call and does not insert another. The match is the invocation symbol, so an omitted optional argument still matches and a same-count overload does not. A non-async `Task` or `ValueTask` override gets no fix. Opt out of one method with `[OmitsBaseCall("reason")]` (the package generator emits the attribute, marked embedded so `InternalsVisibleTo` does not collide) or list base methods in `dotnet_diagnostic.TWA0055.exempt_methods`.

A package bump also turns these rules on. Severities are unchanged. Opt out in `.editorconfig`:

- **TW0001** file names, Info
- **TW0007** global usings, Warning
- **TWA0023** type-stem identifiers, Warning
- **TWA0053** comments outside Purpose, Design, and Open Questions, Warning
- **TWA0054** dating inside those regions, Warning

```ini
dotnet_diagnostic.TW0001.severity = none
dotnet_diagnostic.TW0007.severity = none
dotnet_diagnostic.TWA0023.severity = none
dotnet_diagnostic.TWA0053.severity = none
dotnet_diagnostic.TWA0054.severity = none
dotnet_diagnostic.TWA0055.severity = none
```

## 1.0.0-beta.18

TWA0053 and TWA0054, both warnings and both off by default (task 048). A repo turns them on in `.editorconfig`, including a folder section.

- **TWA0053** reports a line comment, a block comment, or an XML doc comment outside `#region Purpose`, `#region Design`, and `#region Open Questions`. Directives and a shebang are not comments. Generated trees and files the consuming repo does not own are skipped.
- `dotnet_diagnostic.TWA0053.allowed_prefixes` is a `;`- or `,`-separated list of prefixes of the text after `//`. When the key is absent the only prefix is `<auto-generated`. A set value replaces that default. The code fix removes the comment and supports fix-all in a document, a project, and a solution. An allowed prefix is not diagnosed.
- **TWA0054** reports a task number or a `since` / `until` / `before` / `from` / `as of` phrase inside those regions. `(YYYY-MM-DD, author)` is not a match.

```ini
[source/**.cs]
dotnet_diagnostic.TWA0053.severity = warning
dotnet_diagnostic.TWA0054.severity = warning
dotnet_diagnostic.TWA0053.allowed_prefixes = <auto-generated;-:cnd:noEmit;+:cnd:noEmit
```

## 1.0.0-beta.17

TWA0038 reports only files the consuming repository owns (task 040). Before this change, `.cs` files that a NuGet package compiles into the consumer (for example `TimeWarp.Nuru.DevCli` services) raised TWA0038, and the consumer could not shorten them.

- Skipped: a file under the NuGet package root, under `obj/` or `goldens/`, or outside both the project directory and `$(RepositoryRoot)`. Generated-code skipping is unchanged.
- The package now ships `build/` and `buildTransitive/TimeWarp.SourceGenerators.props`, which makes `NuGetPackageRoot`, `ProjectDir`, and `RepositoryRoot` visible to the analyzer. When a key is absent, a `/.nuget/packages/` path segment still marks package content, and the outside-roots rule is off.
- New `.editorconfig` key `dotnet_diagnostic.TWA0038.exclude_paths`: a `;`- or `,`-separated glob list. `**` spans directories, and `*` and `?` stay inside one. A glob without a leading `/` matches the end of the path at a directory boundary.
- `dotnet_diagnostic.TWA0038.max_lines` still overrides the 500-line limit.

```ini
[*.cs]
dotnet_diagnostic.TWA0038.exclude_paths = tools/dev-cli/vendored/**
```

## 1.0.0-beta.16

Dependency refresh (task 042). No analyzer or rule changes.

- Roslyn (`Microsoft.CodeAnalysis.Analyzers`, `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.CSharp.Workspaces`) 5.9.0 to 5.12.0.
- Dev CLI: `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` 4.0.0-beta.12 to 4.0.0-beta.13.
- Repository build: `TimeWarp.Build.Tasks` 2.0.0 to 2.0.1-beta.1 (build-time only, not shipped in the package).

## 1.0.0-beta.15

**Breaking:** the package now targets `net11.0`. The analyzer DLL under `analyzers/dotnet/cs` is built for `net11.0`, not `netstandard2.0`, and there is no `netstandard2.0` fallback.

- The analyzers need the .NET 11 SDK compiler (`dotnet build` on the .NET 11 SDK, or an editor that hosts that compiler).
- The package does not load in Visual Studio, whose compiler runs on .NET Framework.
- The repository build uses `TimeWarp.Build.Tasks` 2.0.0.

## 1.0.0-beta.14

The repository builds and tests on the .NET 11 GA SDK (`net11.0`). The shipped package still targets `netstandard2.0`.

## 1.0.0-beta.13

Generic style rules moved from `TimeWarp.Architecture.Analyzers`, with the same diagnostic ids. `.editorconfig` keys do not change. Architecture-specific `TWA*` rules stay in that package.

- **TWA0004** `PurposeRegionAnalyzer`. Warning, enabled. Every non-generated C# file needs a `#region Purpose` block.
- **TWA0023** `TypeStemIdentifierAnalyzer`. Warning, disabled. An identifier ends with its type stem (interfaces drop a leading `I`). Opt-out is `[TypeStemIdentifier("reason")]`, matched by simple name. The attribute type stays in `TimeWarp.Architecture.Attributes`.
- **TWA0038** `FileLengthAnalyzer`. Warning, enabled. Default limit is 500 lines. Override with `dotnet_diagnostic.TWA0038.max_lines`.

TWA0004 and TWA0038 are on by default, as they were in Architecture.Analyzers. A repo that treats warnings as errors and does not want the file-length rule sets `dotnet_diagnostic.TWA0038.severity` to `none`.

```ini
[*.cs]
dotnet_diagnostic.TWA0004.severity = warning
dotnet_diagnostic.TWA0023.severity = warning
dotnet_diagnostic.TWA0038.severity = warning
dotnet_diagnostic.TWA0038.max_lines = 500
```

When upgrading to beta.13 or later, avoid loading two analyzers that report the same diagnostic IDs.

## 1.0.0-beta.12

The package ships analyzers only. It generates no source.

- Removed the interface delegation generator, `[Implements]`, and diagnostics **TW0004**, **TW0005**, and **TW0006**. Those ids stay retired.
- Removed **TW0002** `XmlDocsToMarkdownAnalyzer` and **TW0003** `MarkdownDocsGenerator`. XML documentation stays in the C# file. Those ids stay retired.
- Live diagnostics are **TW0001** and **TW0007**.

## 1.0.0-beta.11

### TW0007 (GlobalUsingsRuleAnalyzer)

- New analyzer: file-level `using` directives must move to kebab **`global-usings.cs`**.
- Visits every `UsingDirectiveSyntax` (compilation unit **and** file-scoped / block namespace), so namespace-first TimeWarp files are covered.
- Skips `global using`, `using static`, aliases, generated/build-output paths, the configured global-usings file, and `excluded_files`.
- Disabled by default (`isEnabledByDefault: false`). Enable with `dotnet_diagnostic.TW0007.severity = warning|error`.
- Replaces third-party GlobalUsingsAnalyzer (BDSoftware); do not add that package.

### Consumers

- Pin **≥ 1.0.0-beta.11** and set `.editorconfig`:

```ini
[*.cs]
dotnet_diagnostic.TW0007.severity = warning
dotnet_diagnostic.TW0007.filename = global-usings.cs
```

- Ganda audit check rewrite (Ganda 284) should retarget to this package + TW0007 after this NuGet ships.

## 1.0.0-beta.10

### TW0001 (FileNameRuleAnalyzer)

- **Skip build output and generated paths** under `obj/`, `bin/`, and `artifacts/generated/`
  (gRPC `Greet.cs` stubs, SDK `EmbeddedAttribute.cs`, etc.). These are not authored product
  basenames; without this skip, enabling TW0001 fails every project that compiles intermediates.

### Consumers

- Prefer **≥ 1.0.0-beta.10** before turning `dotnet_diagnostic.TW0001.severity` to warning/error
  in a solution with protobuf, Razor, or SDK-generated trees.

## 1.0.0-beta.9

### TW0001 (FileNameRuleAnalyzer)

- Accept **multi-dot** kebab-case `.cs` basenames: every segment between dots must be kebab-case
  (e.g. `application-state.close-modal.cs`).
- Single-stem kebab and default exceptions (`*.razor.cs`, `*.g.cs`, …) unchanged.

### Consumers

- **timewarp-architecture** / TimeWarp.State template consumers can enable
  `dotnet_diagnostic.TW0001.severity = warning|error` after pinning to **≥ 1.0.0-beta.9**
  without false positives on multi-dot state/action partials (still need **beta.10** for obj/bin skip).
