#region Purpose
// SourcePathMatching cases: the literal-safe basename wildcard and the root-bounded output check.
#endregion

#region Design
// Direct helper cases pin the vocabulary ("*" only, everything else literal, case-insensitive,
// ";" the only list separator) and the root rule (deepest known root that contains the path,
// whole path when none does). The rule-level cases live beside each analyzer's own tests.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class SourcePathMatchingTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("basename wildcard: * is the only wildcard", Wildcard_Should_TreatOnlyStarAsSpecial),
    ("basename wildcard: regex characters are literal", RegexCharacters_Should_BeLiteral),
    ("basename wildcard: long names stay bounded", PathologicalPattern_Should_FinishQuickly),
    ("excluded_files splits on ; only", ExcludedFiles_Should_SplitOnSemicolonOnly),
    ("output segment is tested below the owning root", OutputSegment_Should_BeTestedBelowTheOwningRoot),
    ("output segment with no known root tests the whole path", OutputSegment_Should_TestWholePathWithoutRoot)
  ];

  private static readonly SourceFileOwnership.Roots NoRoots = new(null, null, null);

  public static Task Wildcard_Should_TreatOnlyStarAsSpecial()
  {
    Expect.True(SourcePathMatching.MatchesFileName("Widget.g.cs", "*.g.cs"), "A leading * matches a prefix run.");
    Expect.True(SourcePathMatching.MatchesFileName("widget.G.CS", "*.g.cs"), "Matching is case-insensitive.");
    Expect.True(SourcePathMatching.MatchesFileName("LegacyWidget.cs", "Legacy*.cs"), "A middle * matches a run.");
    Expect.True(SourcePathMatching.MatchesFileName("Legacy.cs", "Legacy*.cs"), "A * matches an empty run.");
    Expect.True(SourcePathMatching.MatchesFileName("a.b.c.cs", "*.*.cs"), "Several stars backtrack.");
    Expect.True(!SourcePathMatching.MatchesFileName("Widget.g.cs.bak", "*.g.cs"), "The pattern is anchored at the end.");
    Expect.True(!SourcePathMatching.MatchesFileName("MyLegacy.cs", "Legacy*.cs"), "The pattern is anchored at the start.");
    Expect.True(SourcePathMatching.MatchesFileName("Program.cs", "program.CS"), "A pattern without * is an exact, case-insensitive name.");
    Expect.True(!SourcePathMatching.MatchesFileName("Programs.cs", "Program.cs"), "An exact name does not match a longer name.");
    Expect.True(!SourcePathMatching.MatchesFileName("Widget1.cs", "Widget?.cs"), "? is literal, not a one-character wildcard.");
    Expect.True(SourcePathMatching.MatchesFileName("Widget?.cs", "Widget?.cs"), "A literal ? matches itself.");
    Expect.True(!SourcePathMatching.MatchesAnyFileName("", ["*"]), "An empty basename matches nothing.");
    return Task.CompletedTask;
  }

  public static Task RegexCharacters_Should_BeLiteral()
  {
    Expect.True(SourcePathMatching.MatchesFileName("legacy(old.cs", "legacy(*.cs"), "An unbalanced ( is literal and does not throw.");
    Expect.True(!SourcePathMatching.MatchesFileName("legacyold.cs", "legacy(*.cs"), "The ( must be present.");
    Expect.True(SourcePathMatching.MatchesFileName("Widget[1]Store.cs", "Widget[1]*.cs"), "Brackets are literal.");
    Expect.True(!SourcePathMatching.MatchesFileName("Widget1Store.cs", "Widget[1]*.cs"), "Brackets are not a character class.");
    Expect.True(SourcePathMatching.MatchesFileName("Report(2024).cs", "Report(*).cs"), "Balanced parentheses are literal.");
    Expect.True(!SourcePathMatching.MatchesFileName("OddName.cs", "Odd+Name*.cs"), "+ is not a quantifier.");
    Expect.True(SourcePathMatching.MatchesFileName("Odd+NameX.cs", "Odd+Name*.cs"), "A literal + matches itself.");
    Expect.True(!SourcePathMatching.MatchesFileName("WidgetXcs", "Widget*.cs"), "A dot is literal.");
    Expect.True(SourcePathMatching.MatchesFileName("a$b^c|d.cs", "a$b^c|*.cs"), "Anchors and alternation are literal.");
    return Task.CompletedTask;
  }

  public static Task PathologicalPattern_Should_FinishQuickly()
  {
    string name = new string('a', 4000) + ".cs";
    string pattern = string.Concat(Enumerable.Repeat("*a", 40)) + "*b.cs";
    System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
    bool matched = SourcePathMatching.MatchesFileName(name, pattern);
    stopwatch.Stop();
    Expect.True(!matched, "The name has no b.");
    Expect.True(stopwatch.Elapsed < TimeSpan.FromSeconds(1), $"Matching stays bounded; took {stopwatch.Elapsed}.");
    return Task.CompletedTask;
  }

  public static Task ExcludedFiles_Should_SplitOnSemicolonOnly()
  {
    Expect.Equal(
      "Alpha*.cs|Beta.cs",
      string.Join("|", SourcePathMatching.SplitExcludedFiles(" Alpha*.cs ; ;Beta.cs; ")),
      "Entries are trimmed and empty entries dropped.");
    Expect.Equal(
      "PascalCase.cs,Other.cs",
      string.Join("|", SourcePathMatching.SplitExcludedFiles("PascalCase.cs,Other.cs")),
      "A comma is not a separator (B6): the entry stays whole.");
    Expect.Equal(0, SourcePathMatching.SplitExcludedFiles("  ").Length, "A blank list has no entries.");
    return Task.CompletedTask;
  }

  public static Task OutputSegment_Should_BeTestedBelowTheOwningRoot()
  {
    SourceFileOwnership.Roots roots = new(null, "/home/u/bin/repo/src/app/", "/home/u/bin/repo/");

    Expect.True(!IsNamingOutput("/home/u/bin/repo/src/app/Widget.cs", roots), "An ancestor bin above ProjectDir does not count.");
    Expect.True(!IsNamingOutput("/home/u/bin/repo/shared/Linked.cs", roots), "A linked file under RepositoryRoot is not output.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/src/app/obj/Debug/Widget.cs", roots), "obj below ProjectDir is output.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/src/app/bin/Debug/Widget.cs", roots), "bin below ProjectDir is output.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/artifacts/generated/Widget.cs", roots), "artifacts/generated below RepositoryRoot is output.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/src/app/OBJ/Widget.cs", roots), "The naming-rule list is case-insensitive.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/src/app/TemporaryGeneratedFile_abc.cs", roots), "Toolchain temps stay skipped.");

    SourceFileOwnership.Roots windows = new(null, "C:/obj/repo/src/app/", "C:/obj/repo/");
    Expect.True(!IsNamingOutput("C:\\obj\\repo\\src\\app\\Widget.cs", windows), "Backslash paths are cut below the root too.");
    Expect.True(IsNamingOutput("C:\\obj\\repo\\src\\app\\obj\\Widget.cs", windows), "A backslash obj below the root is output.");

    Expect.True(
      !SourceFileOwnership.IsBuildOutput("/ci/obj/repo/src/widget.cs", new(null, "/ci/obj/repo/src/", "/ci/obj/repo/")),
      "Ownership: an ancestor obj above the roots does not count.");
    Expect.True(
      !SourceFileOwnership.IsBuildOutput("/ci/goldens/repo/src/widget.cs", new(null, null, "/ci/goldens/repo/")),
      "Ownership: RepositoryRoot alone bounds the check.");
    Expect.True(
      SourceFileOwnership.IsBuildOutput("/ci/obj/repo/goldens/widget.cs", new(null, null, "/ci/obj/repo/")),
      "Ownership: goldens below the root is output.");
    Expect.True(
      !SourceFileOwnership.IsBuildOutput("/ci/obj/repo/src/bin/widget.cs", new(null, null, "/ci/obj/repo/")),
      "Ownership keeps its own list: bin is not in it.");
    Expect.True(
      !SourceFileOwnership.IsBuildOutput("/repo/OBJ/widget.cs", new(null, null, "/repo/")),
      "Ownership keeps its ordinal case rule.");
    return Task.CompletedTask;
  }

  public static Task OutputSegment_Should_TestWholePathWithoutRoot()
  {
    Expect.True(IsNamingOutput("/home/u/bin/repo/Widget.cs", NoRoots), "With no root known, an ancestor bin still counts (unchanged).");
    Expect.True(IsNamingOutput("obj/Widget.cs", NoRoots), "A relative obj/ path is output.");
    Expect.True(!IsNamingOutput("src/Widget.cs", NoRoots), "A relative source path is not output.");
    Expect.True(!IsNamingOutput("Widget.cs", NoRoots), "A bare file name is not output.");
    Expect.True(!IsNamingOutput("", NoRoots), "An empty path is not output.");

    SourceFileOwnership.Roots elsewhere = new(null, "/repo/src/app/", "/repo/");
    Expect.True(IsNamingOutput("/opt/bin/vendor/Widget.cs", elsewhere), "A path under no known root is tested whole.");
    Expect.True(SourceFileOwnership.IsBuildOutput("obj/widget.cs", NoRoots), "Ownership: a relative obj/ path is output.");
    Expect.True(SourceFileOwnership.IsBuildOutput("/ci/obj/repo/widget.cs", NoRoots), "Ownership: with no root known, the whole path is tested.");
    return Task.CompletedTask;
  }

  private static bool IsNamingOutput(string path, SourceFileOwnership.Roots roots) =>
    SourcePathMatching.IsNamingRuleOutput(path, roots);
}
