#region Purpose
// TWA0004 (PurposeRegionAnalyzer): the tree action's cost, and its whole-tree node walk compared with
// a directive-only walk, on files that have a Purpose region and files that do not.
#endregion

#region Design
// The analyzer walks DescendantNodes(descendIntoTrivia: true) until it finds a Purpose region, so a
// file with Purpose near the top stops early and a file without one walks every node. The directive
// walk (GetFirstDirective / GetNextDirective) skips subtrees that hold no directive. The region-trivia
// walk visits trivia without building structure for any trivia but a region directive (the node walk
// builds structure for every structured trivia, documentation comments included). All use the same
// name test (the first word of the region's preprocessing message), so only the traversal differs.
// "Without Purpose" copies each tree with its Purpose region text replaced, which keeps the size.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal static class Twa0004Measurements
{
  public static void Run(IReadOnlyList<InputSet> inputs)
  {
    Measurement.Line("\n### TWA0004 (PurposeRegionAnalyzer)");
    List<AnalyzerRunResult> results = [];
    foreach (InputSet input in inputs)
    {
      results.Add(AnalyzerRun.Measure("as written", static () => new PurposeRegionAnalyzer(), input, CountingOptionsProvider.ForRoot(input.Root)));
      results.Add(AnalyzerRun.Measure("Purpose removed", static () => new PurposeRegionAnalyzer(), WithoutPurpose(input), CountingOptionsProvider.ForRoot(input.Root)));
    }

    AnalyzerRun.Table("TWA0004 tree action", results);

    List<Sample> walks = [];
    foreach (InputSet input in inputs)
    {
      foreach (InputSet variant in new[] { input, WithoutPurpose(input) })
      {
        SyntaxNode[] roots = [.. variant.Trees.Select(static tree => tree.GetRoot())];
        walks.Add(Measurement.Run($"{variant.Name}: node walk (shipped)", roots.Length, () => CountWith(roots, NodeWalk)));
        walks.Add(Measurement.Run($"{variant.Name}: directive walk", roots.Length, () => CountWith(roots, DirectiveWalk)));
        walks.Add(Measurement.Run($"{variant.Name}: region-trivia walk", roots.Length, () => CountWith(roots, RegionTriviaWalk)));
      }
    }

    Measurement.Table("Purpose search traversal (ops = trees)", walks);
  }

  private static InputSet WithoutPurpose(InputSet input) =>
    new(
      input.Name + " [no Purpose]",
      input.Root,
      [
        .. input.Trees.Select(static tree =>
        {
          string text = tree.GetText().ToString().Replace("#region Purpose", "#region Context", StringComparison.Ordinal);
          return Inputs.Parse(tree.FilePath, text);
        })
      ]);

  private static int CountWith(SyntaxNode[] roots, Func<SyntaxNode, bool> search)
  {
    int found = 0;
    foreach (SyntaxNode root in roots)
    {
      if (search(root)) found++;
    }

    return found;
  }

  private static bool NodeWalk(SyntaxNode root) =>
    root.DescendantNodes(descendIntoTrivia: true).OfType<RegionDirectiveTriviaSyntax>().Any(IsPurpose);

  private static bool DirectiveWalk(SyntaxNode root)
  {
    for (DirectiveTriviaSyntax? directive = root.GetFirstDirective(); directive is not null; directive = directive.GetNextDirective())
    {
      if (directive is RegionDirectiveTriviaSyntax region && IsPurpose(region)) return true;
    }

    return false;
  }

  private static bool RegionTriviaWalk(SyntaxNode root)
  {
    foreach (SyntaxTrivia trivia in root.DescendantTrivia())
    {
      if (trivia.IsKind(SyntaxKind.RegionDirectiveTrivia)
          && trivia.GetStructure() is RegionDirectiveTriviaSyntax region
          && IsPurpose(region))
      {
        return true;
      }
    }

    return false;
  }

  private static bool IsPurpose(RegionDirectiveTriviaSyntax region)
  {
    foreach (SyntaxTrivia trivia in region.EndOfDirectiveToken.LeadingTrivia)
    {
      if (!trivia.IsKind(SyntaxKind.PreprocessingMessageTrivia)) continue;
      string message = trivia.ToString().Trim();
      int end = message.IndexOfAny([' ', '\t']);
      return string.Equals(end < 0 ? message : message[..end], "Purpose", StringComparison.Ordinal);
    }

    return false;
  }
}
