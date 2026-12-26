# Analyzer release tracking

The [analyzer reference](../reference/analyzers/overview.md) lists the current rules and links to their pages. Roslyn checks the descriptors against [AnalyzerReleases.Unshipped.md](../../../source/timewarp-source-generators/AnalyzerReleases.Unshipped.md) during the build.

## Always unshipped

We keep all live rules in the unshipped table, even after publishing a package. [AnalyzerReleases.Shipped.md](../../../source/timewarp-source-generators/AnalyzerReleases.Shipped.md) has no rule entries. This lets us revise a rule in place. See the [release notes](../../releases.md) for changes between versions.

## Adding or changing a rule

1. Set the descriptor's `helpLinkUri` to the rule's reference page. RS1015 fails the build if the link is missing.
2. Add the rule to the analyzer reference and the unshipped table. Use the analyzer class name for Notes.
3. When the category or default severity changes, update the unshipped row in the same commit. RS2001 reports an out-of-date entry.

## Retired ids

TW0002 (XmlDocsToMarkdownAnalyzer) and TW0003 (MarkdownDocsGenerator) were removed unshipped in task 032. Do not reuse them. `AnalyzerReleases.Unshipped.md` stays a table of live rules. The release-tracking analyzer accepts that table.
