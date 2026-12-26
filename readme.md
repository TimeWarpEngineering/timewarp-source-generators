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

TimeWarp.SourceGenerators checks C# file names (TW0001), global usings (TW0007), purpose regions (TWA0004), identifier names (TWA0023), file length (TWA0038), comment placement before code in context regions (TWA0053), a dating phrase or a parenthesized number in those comments (TWA0054), and base calls in overrides (TWA0055). Rules are on by default. Opt out with `dotnet_diagnostic.<id>.severity = none`.

Every rule reports a diagnostic. Two rules also offer an optional code action in the IDE (the light bulb, with fix-all): TWA0053 removes the comment, and TWA0055 inserts the base call or awaits an existing discarded call. The other rules have no code fix; you change the code or the file name yourself.

The package generates two internal, embedded attributes in `TimeWarp.SourceGenerators`. Use `TypeStemIdentifierAttribute` for TWA0023 and `OmitsBaseCallAttribute` for TWA0055. Everything else is diagnostics only.

## Give a Star! :star:

If you like or are using this project please give it a star. Thank you!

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
