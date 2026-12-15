#region Purpose
// CommentDating cases for date widths: exact 4/2/2 digits, ids, keywords, and parenthesized sizes.
#endregion

#region Design
// Calls CommentDating.Collect directly so each case asserts the exact matched text.
// Width is checked, not the calendar: (2026-13-45) still matches.
#endregion

namespace TimeWarp.SourceGenerators.AnalyzerTests;

internal static class CommentDatingTests
{
  public static readonly (string Name, Func<Task> Body)[] Cases =
  [
    ("overlong parenthesized date does not match", OverlongParenthesizedDate_Should_NotMatch),
    ("parenthesized dates and ids still match", ParenthesizedDatesAndIds_Should_Match),
    ("keyword dates and ids still match", KeywordDatesAndIds_Should_Match),
    ("overlong keyword date matches only the id prefix", OverlongKeywordDate_Should_MatchTheIdPrefix)
  ];

  public static Task OverlongParenthesizedDate_Should_NotMatch()
  {
    foreach (string text in new[] { "// (20260-122-031)", "// (2026-122-03)", "// (2026-12-031)", "// (20260-12-03)" })
    {
      Expect.Equal("", Matches(text), $"{text} has a component wider than 4/2/2.");
    }

    return Task.CompletedTask;
  }

  public static Task ParenthesizedDatesAndIds_Should_Match()
  {
    Expect.Equal("(2026-12-15)", Matches("// (2026-12-15)"), "A normal date matches.");
    Expect.Equal("( 2026-13-45 )", Matches("// ( 2026-13-45 )"), "Width is checked, not the calendar.");
    Expect.Equal("(048-001)", Matches("// (048-001)"), "A child task id matches.");
    Expect.Equal("(055)", Matches("// (055)"), "A task id matches.");
    Expect.Equal("(256)|(4096)", Matches("// (256) and (4096)"), "Parenthesized sizes still match (RR-comments-01 rejected).");
    Expect.Equal("", Matches("// (2026-12-15, author)"), "An author date is not dated text.");
    return Task.CompletedTask;
  }

  public static Task KeywordDatesAndIds_Should_Match()
  {
    Expect.Equal("until 2026-12-02", Matches("// until 2026-12-02"), "A keyword date matches.");
    Expect.Equal("as of 2026-12-03", Matches("// as of 2026-12-03"), "as of a date matches.");
    Expect.Equal("since 048-001", Matches("// since 048-001"), "A keyword child id matches.");
    Expect.Equal("from 2026-01-01 until 2026-02-01", Matches("// from 2026-01-01 until 2026-02-01"), "from-until is one match.");
    Expect.Equal("", Matches("// since 12"), "A two-digit number is not an id.");
    return Task.CompletedTask;
  }

  public static Task OverlongKeywordDate_Should_MatchTheIdPrefix()
  {
    Expect.Equal("since 20260", Matches("// since 20260-12-02"), "The overlong date is not a date; its id prefix is.");
    Expect.Equal("until 2026", Matches("// until 2026-12-020"), "A three-digit day is not a date.");
    return Task.CompletedTask;
  }

  private static string Matches(string text)
  {
    List<CommentDateMatch> matches = [];
    CommentDating.Collect(text, matches);
    return string.Join("|", matches.Select(match => text.Substring(match.Start, match.Length)));
  }
}
