#region Purpose
// SourcePathMatching cases: root-bounded output checks.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class SourcePathMatchingTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("output segment is tested below the owning root", OutputSegment_Should_BeTestedBelowTheOwningRoot),
    ("output segment with no known root tests the whole path", OutputSegment_Should_TestWholePathWithoutRoot)
  ];

  private static readonly SourcePathMatching.Roots NoRoots = new(null, null, null);

  public static Task OutputSegment_Should_BeTestedBelowTheOwningRoot()
  {
    SourcePathMatching.Roots roots = new(null, "/home/u/bin/repo/src/app/", "/home/u/bin/repo/");

    Expect.True(!IsNamingOutput("/home/u/bin/repo/src/app/Widget.cs", roots), "An ancestor bin above ProjectDir does not count.");
    Expect.True(!IsNamingOutput("/home/u/bin/repo/shared/Linked.cs", roots), "A linked file under RepositoryRoot is not output.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/src/app/obj/Debug/Widget.cs", roots), "obj below ProjectDir is output.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/src/app/bin/Debug/Widget.cs", roots), "bin below ProjectDir is output.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/artifacts/generated/Widget.cs", roots), "artifacts/generated below RepositoryRoot is output.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/src/app/OBJ/Widget.cs", roots), "The naming-rule list is case-insensitive.");
    Expect.True(IsNamingOutput("/home/u/bin/repo/src/app/TemporaryGeneratedFile_abc.cs", roots), "Toolchain temps stay skipped.");

    SourcePathMatching.Roots windows = new(null, "C:/obj/repo/src/app/", "C:/obj/repo/");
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

    SourcePathMatching.Roots elsewhere = new(null, "/repo/src/app/", "/repo/");
    Expect.True(IsNamingOutput("/opt/bin/vendor/Widget.cs", elsewhere), "A path under no known root is tested whole.");
    Expect.True(SourceFileOwnership.IsBuildOutput("obj/widget.cs", NoRoots), "Ownership: a relative obj/ path is output.");
    Expect.True(SourceFileOwnership.IsBuildOutput("/ci/obj/repo/widget.cs", NoRoots), "Ownership: with no root known, the whole path is tested.");
    return Task.CompletedTask;
  }

  private static bool IsNamingOutput(string path, SourcePathMatching.Roots roots) =>
    SourcePathMatching.IsNamingRuleOutput(path, roots);
}
