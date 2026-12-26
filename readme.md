[![Dotnet](https://img.shields.io/badge/dotnet-11.0-blue)](https://dotnet.microsoft.com)
[![Stars](https://img.shields.io/github/stars/TimeWarpEngineering/timewarp-source-generators?logo=github)](https://github.com/TimeWarpEngineering/timewarp-source-generators)
[![Discord](https://img.shields.io/discord/715274085940199487?logo=discord)](https://discord.gg/7F4bS2T)
[![workflow](https://github.com/TimeWarpEngineering/timewarp-source-generators/actions/workflows/workflow.yml/badge.svg)](https://github.com/TimeWarpEngineering/timewarp-source-generators/actions/workflows/workflow.yml)
[![nuget](https://img.shields.io/nuget/v/TimeWarp.SourceGenerators?logo=nuget)](https://www.nuget.org/packages/TimeWarp.SourceGenerators/)
[![nuget](https://img.shields.io/nuget/dt/TimeWarp.SourceGenerators?logo=nuget)](https://www.nuget.org/packages/TimeWarp.SourceGenerators/)
[![Issues Open](https://img.shields.io/github/issues/TimeWarpEngineering/timewarp-source-generators.svg?logo=github)](https://github.com/TimeWarpEngineering/timewarp-source-generators/issues)
[![Forks](https://img.shields.io/github/forks/TimeWarpEngineering/timewarp-source-generators)](https://github.com/TimeWarpEngineering/timewarp-source-generators)
[![License](https://img.shields.io/github/license/TimeWarpEngineering/timewarp-source-generators.svg?style=flat-square&logo=github)](https://unlicense.org)
[![Twitter](https://img.shields.io/twitter/url?style=social&url=https%3A%2F%2Fgithub.com%2FTimeWarpEngineering%2Ftimewarp-source-generators)](https://twitter.com/intent/tweet?url=https://github.com/TimeWarpEngineering/timewarp-source-generators)

[![Twitter](https://img.shields.io/twitter/follow/StevenTCramer.svg)](https://twitter.com/intent/follow?screen_name=StevenTCramer)
[![Twitter](https://img.shields.io/twitter/follow/TheFreezeTeam1.svg)](https://twitter.com/intent/follow?screen_name=TheFreezeTeam1)

# TimeWarp.SourceGenerators

![TimeWarp Logo](assets/logo.png)

TimeWarp.SourceGenerators ships Roslyn analyzers for C# file names, global usings, and the style rules TWA0004, TWA0023, TWA0038, TWA0053, TWA0054, and TWA0055. Rules are on by default. Opt out with `dotnet_diagnostic.<id>.severity = none`.

Every rule reports a diagnostic. Two rules also offer an optional code action in the IDE (the light bulb, with fix-all): TWA0053 removes the comment, and TWA0055 inserts the base call. The other rules have no code fix; you change the code or the file name yourself.

The package generates two internal, embedded attributes in `TimeWarp.SourceGenerators`. Use `TypeStemIdentifierAttribute` for TWA0023 and `OmitsBaseCallAttribute` for TWA0055. Everything else is diagnostics only.

## Give a Star! :star:

If you like or are using this project please give it a star. Thank you!

## Features

### File Name Rule Analyzer

Enforces kebab-case naming for C# files, including multi-dot partials (e.g. `application-state.close-modal.cs`) when every segment is kebab-case.

#### Configuration

Configure exceptions in `.editorconfig`:

```ini
[*.cs]
dotnet_diagnostic.TW0001.excluded_files = Legacy*.cs

# Several files: a section per name or glob
[{Program,Startup}.cs]
dotnet_diagnostic.TW0001.severity = none
```

`excluded_files` takes one file name pattern. The compiler ends an `.editorconfig` value at the first `;` or `#`, so `Program.cs;Startup.cs` excludes only `Program.cs`. `#pragma warning disable TW0001` does not suppress this rule, because the diagnostic sits at offset 0; use `.editorconfig` or `<NoWarn>`.

### Global Usings Rule Analyzer (TW0007)

Reports file-level `using` directives that should move to kebab-case `global-usings.cs`, including usings **after** a file-scoped `namespace X;` (the gap in BDSoftware GlobalUsingsAnalyzer 1.4.0). On by default. A file whose first two characters are `#!` is a runfile, so the rule skips it and the usings stay in that file. A file brought in with `#:include` has no shebang; list it in `dotnet_diagnostic.TW0007.excluded_files`.

```ini
[*.cs]
dotnet_diagnostic.TW0007.severity = none
dotnet_diagnostic.TW0007.filename = global-usings.cs
```

See [configure-global-usings-analyzer.md](./documentation/developer/how-to-guides/configure-global-usings-analyzer.md).

### Generic rules moved from TimeWarp.Architecture.Analyzers

TWA0004, TWA0023, and TWA0038 keep their Architecture.Analyzers ids, so an existing `.editorconfig` entry still applies. TWA0053 and TWA0054 are new in this package; the ids were reserved in timewarp-architecture task 562-001. Other `TWA*` ids stay in `TimeWarp.Architecture.Analyzers`.

| ID | Rule | Default | Code fix |
|----|------|---------|----------|
| **TWA0004** | `#region Purpose` in every non-generated C# file | Warning, enabled | None |
| **TWA0023** | Identifier ends with its type stem | Warning, enabled | None |
| **TWA0038** | File longer than 500 lines (`max_lines` overrides) | Warning, enabled | None |
| **TWA0053** | Comment outside Purpose, Design, or Open Questions | Warning, enabled | Remove the comment |
| **TWA0054** | Task number or dating phrase inside those regions | Warning, enabled | None |
| **TWA0055** | Override of a virtual void, Task, or ValueTask calls its base method | Warning, enabled | Insert the base call |

```ini
[*.cs]
dotnet_diagnostic.TWA0004.severity = none
dotnet_diagnostic.TWA0023.severity = none
dotnet_diagnostic.TWA0038.severity = none
dotnet_diagnostic.TWA0038.max_lines = 500
dotnet_diagnostic.TWA0053.severity = none
dotnet_diagnostic.TWA0054.severity = none
dotnet_diagnostic.TWA0055.severity = none
```

TWA0053 reports a `//` comment, a `/* */` comment, and an XML doc comment that sits outside `#region Purpose`, `#region Design`, and `#region Open Questions`. A repo opts out per folder with `severity = none`. `dotnet_diagnostic.TWA0053.allowed_prefixes` is a `,`-separated list of prefixes of the text after `//`. When the key is absent the only prefix is `<auto-generated`. A set value replaces that default. The code fix removes the comment and supports fix-all; an allowed prefix is not diagnosed, so the fix leaves it.

TWA0054 reports a task number or a `since` / `until` / `before` / `from` / `as of` phrase inside those regions. `(YYYY-MM-DD, author)` is not a match.

Both rules are already on. A folder section turns them off where a repo is not ready, and `allowed_prefixes` keeps template markers:

```ini
[tests/**.cs]
dotnet_diagnostic.TWA0053.severity = none
dotnet_diagnostic.TWA0054.severity = none

[source/**.cs]
dotnet_diagnostic.TWA0053.allowed_prefixes = <auto-generated, -:cnd:noEmit, +:cnd:noEmit
```

TWA0053 reports `///` XML doc comments too, and `allowed_prefixes` does not apply to them. A repo that documents its public API with `///` sets TWA0053 to `none` for those files.

TWA0038 reports only files the consuming repository owns. It skips a file under the NuGet package root (`.cs` that a package compiles in through `contentFiles` or a `Compile` item in its build props), under `obj/` or `goldens/`, or outside both the project directory and `$(RepositoryRoot)` (only when both are known). The package's `build/TimeWarp.SourceGenerators.props` makes `NuGetPackageRoot`, `ProjectDir`, and `RepositoryRoot` visible to the analyzer. When a key is absent, a `/.nuget/packages/` path segment still marks package content. For anything that heuristic misses, list globs (`,` separated; `**` spans directories, `*` and `?` stay in one) in `exclude_paths`:

```ini
[*.cs]
dotnet_diagnostic.TWA0038.exclude_paths = tools/dev-cli/vendored/**, **/third-party/*.cs
```

TWA0023 opt-out is `[TypeStemIdentifier("reason")]`. Import `TimeWarp.SourceGenerators` to use the generated attribute on a field, property, or parameter. Existing copies still work because the analyzer matches the exact simple name. The rule also skips types whose names do not name the role: `Guid`, `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly`, `TimeSpan`, `JsonElement`, and `OneOf` / `OneOfBase` (any arity). `Guid?` and the other nullable forms are skipped too. A property is skipped only when its type is one of those. A typed id such as `TenantId` still reports. A public property, and the parameters of a public method, that implicitly implement an interface member are skipped, because the interface fixes those names; the interface declaration itself still reports. Blazor `EventCallback` and `EventCallback<T>` are skipped too (`@bind-Value` requires `ValueChanged`).

### Diagnostic ID prefixes (SSOT)

| Prefix | Where it lives |
|--------|----------------|
| **TW** | **TimeWarp.SourceGenerators** — **TW0001** and **TW0007** |
| **TWA0004, TWA0023, TWA0038** | **TimeWarp.SourceGenerators** — generic style rules moved from Architecture.Analyzers. Same ids. |
| **TWA0053, TWA0054** | **TimeWarp.SourceGenerators** — comment region and dating. Ids reserved in timewarp-architecture task 562-001. |
| **TWA0055** | **TimeWarp.SourceGenerators** — an override calls its base method. |
| **other TWA\*** | **TimeWarp.Architecture.Analyzers** — contracts, endpoints, slices, and the rest |

File-name kebab-case is **TW0001** (`dotnet_diagnostic.TW0001.*`, `<NoWarn>TW0001</NoWarn>`). Do not configure that rule with a `TWA*` id.

## Getting started

There is no `samples/` folder. These are the working examples in this repo:

- [Analyzer reference](./documentation/developer/reference/analyzers/overview.md): each rule's page lists what reports, what does not, and its `.editorconfig` keys.
- [Analyzer tests](./tests/timewarp-source-generators-analyzer-tests/): test files for every rule, with the exact snippets that report and the ones that stay quiet, plus the TWA0053 and TWA0055 code-fix results.
- [Smoke console](./tests/timewarp-source-generators-test-console/): a small project that loads the analyzers (`OutputItemType="Analyzer"`) with kebab-case and multi-dot file names, and an [`.editorconfig`](./tests/timewarp-source-generators-test-console/.editorconfig) that excludes one PascalCase file from TW0001.

## Installation

```console
dotnet add package TimeWarp.SourceGenerators
```

You can see the latest NuGet packages from the official [TimeWarp NuGet page](https://www.nuget.org/profiles/TimeWarp.Enterprises).

* [TimeWarp.SourceGenerators](https://www.nuget.org/packages/TimeWarp.SourceGenerators/) [![nuget](https://img.shields.io/nuget/v/TimeWarp.SourceGenerators?logo=nuget)](https://www.nuget.org/packages/TimeWarp.SourceGenerators/)

## Requirements

Use the .NET SDK 11.0.101 or later (Roslyn 5.12) with `dotnet build` or an editor that hosts the SDK compiler. The analyzer assembly targets `net11.0` and does not load in Visual Studio, whose compiler runs on .NET Framework.

## Releases

See the [Release Notes](./documentation/releases.md)
## Unlicense

[![License](https://img.shields.io/github/license/TimeWarpEngineering/timewarp-source-generators.svg?style=flat-square&logo=github)](https://unlicense.org)

## Contributing

Time is of the essence.  Before developing a Pull Request I recommend opening an [issue](https://github.com/TimeWarpEngineering/timewarp-source-generators/issues).

Please feel free to make suggestions and help out with the [documentation](./documentation/overview.md).
Please refer to [Markdown](http://daringfireball.net/projects/markdown/) for how to write markdown files.

## Contact

Sometimes the github notifications get lost in the shuffle.  If you file an [issue](https://github.com/TimeWarpEngineering/timewarp-source-generators/issues) and don't get a response in a timely manner feel free to ping on our [Discord server](https://discord.gg/A55JARGKKP).

[![Discord](https://img.shields.io/discord/715274085940199487?logo=discord)](https://discord.gg/7F4bS2T)
