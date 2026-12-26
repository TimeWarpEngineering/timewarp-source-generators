# Conceptual Documentation

## Overview

This section covers the design philosophy and architectural decisions behind TimeWarp Source Generators.

## Topics

### [Analyzer Release Tracking](./analyzer-release-tracking.md)
Understanding why we keep all analyzer rules in "unshipped" status and the benefits of this approach.

## Core Concepts

### Analyzers
The package generates `TypeStemIdentifierAttribute` for [TWA0023](../reference/analyzers/type-stem-identifier-analyzer.md) and `OmitsBaseCallAttribute` for [TWA0055](../reference/analyzers/override-calls-base-analyzer.md). TW0001 runs as an incremental generator that only reports diagnostics, and the other rules are diagnostic analyzers.

### On by default
Rules report without an `.editorconfig` entry. A repo opts out with `dotnet_diagnostic.<id>.severity = none`.

### Configuration First
Use `.editorconfig` for severities and the options in the [analyzer reference](../reference/analyzers/overview.md). The type-stem skip list, dating phrases and build output folders are fixed in code.

### Kebab-case Convention
Following modern web standards, all file and directory names use kebab-case.
