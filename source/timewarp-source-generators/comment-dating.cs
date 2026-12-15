#region Purpose
// Matches since, until, from, before, as of, and a bare task id in comment text.
#endregion

#region Design
// The phrases are ganda task 752's source-comments Design region (that task had not merged).
// One forward pass, case-insensitive, first match wins, non-overlapping. A keyword needs a
// following id or YYYY-MM-DD. A parenthesized id or date is the same tokens between parentheses.
// An id is three or more digits, or that plus a hyphen and three more digits.
// A date is exactly four, two, and two digits; the calendar is not checked. (20260-122-031) is
// not a date, and its id prefix 20260-122 stops at a hyphen, not ')', so nothing matches.
// After a keyword an overlong date is not a date either; the id prefix still matches.
// A bare number, a one- or two-digit number, a version, and since_745 do not match: the keyword
// must be a whole word and the id must be at least three digits. (YYYY-MM-DD, author) does not
// match, because a comma precedes the closing parenthesis. A parenthesized size such as (256)
// still matches. String literals are not scanned; the caller passes comment trivia text.
#endregion

namespace TimeWarp.SourceGenerators;

/// <summary>One dating or task-number span inside a comment.</summary>
internal readonly record struct CommentDateMatch(int Start, int Length);

/// <summary>Finds dating and task-number spans with the same phrases as ganda source-comments.</summary>
internal static class CommentDating
{
  /// <summary>Appends non-overlapping matches in <paramref name="text"/>.</summary>
  public static void Collect(string text, List<CommentDateMatch> matches)
  {
    int index = 0;
    while (index < text.Length)
    {
      char current = text[index];
      if (current == '(')
      {
        if (TryParen(text, index, out int length))
        {
          matches.Add(new CommentDateMatch(index, length));
          index += length;
          continue;
        }
      }
      else if (current is 'a' or 'A' or 'b' or 'B' or 'f' or 'F' or 's' or 'S' or 'u' or 'U'
        && IsWordStart(text, index)
        && TryKeyword(text, index, out int length))
      {
        matches.Add(new CommentDateMatch(index, length));
        index += length;
        continue;
      }

      index++;
    }
  }

  private static bool IsWordStart(string text, int index) =>
    index == 0 || !IsWord(text[index - 1]);

  private static bool IsWord(char value) => char.IsLetterOrDigit(value) || value == '_';

  private static bool TryParen(string text, int index, out int length)
  {
    int cursor = index + 1;
    while (cursor < text.Length && text[cursor] == ' ')
    {
      cursor++;
    }

    if (TryDate(text, cursor, out int tokenLength) || TryId(text, cursor, out tokenLength))
    {
      int end = cursor + tokenLength;
      while (end < text.Length && text[end] == ' ')
      {
        end++;
      }

      if (end < text.Length && text[end] == ')')
      {
        length = end - index + 1;
        return true;
      }
    }

    length = 0;
    return false;
  }

  private static bool TryKeyword(string text, int index, out int length)
  {
    if (StartsKeyword(text, index, "as")
      && index + 2 < text.Length
      && text[index + 2] == ' '
      && StartsKeyword(text, index + 3, "of"))
    {
      return TryKeywordTail(text, index, index + 5, out length);
    }

    if (StartsKeyword(text, index, "since")
      || StartsKeyword(text, index, "until")
      || StartsKeyword(text, index, "before"))
    {
      return TryKeywordTail(text, index, index + KeywordLength(text, index), out length);
    }

    if (StartsKeyword(text, index, "from"))
    {
      if (!TryKeywordTail(text, index, index + 4, out int first))
      {
        length = 0;
        return false;
      }

      int untilAt = index + first;
      while (untilAt < text.Length && text[untilAt] == ' ')
      {
        untilAt++;
      }

      if (StartsKeyword(text, untilAt, "until")
        && TryKeywordTail(text, untilAt, untilAt + 5, out int second))
      {
        length = untilAt + second - index;
        return true;
      }

      length = first;
      return true;
    }

    length = 0;
    return false;
  }

  private static int KeywordLength(string text, int index)
  {
    char first = text[index];
    if (first is 's' or 'S')
    {
      return 5;
    }

    if (first is 'u' or 'U' or 'b' or 'B')
    {
      return first is 'u' or 'U' ? 5 : 6;
    }

    return 4;
  }

  private static bool TryKeywordTail(string text, int start, int afterKeyword, out int length)
  {
    int cursor = afterKeyword;
    if (cursor >= text.Length || text[cursor] != ' ')
    {
      length = 0;
      return false;
    }

    while (cursor < text.Length && text[cursor] == ' ')
    {
      cursor++;
    }

    if (TryDate(text, cursor, out int token) || TryId(text, cursor, out token))
    {
      length = cursor + token - start;
      return true;
    }

    length = 0;
    return false;
  }

  private static bool StartsKeyword(string text, int index, string word)
  {
    if (index + word.Length > text.Length)
    {
      return false;
    }

    for (int offset = 0; offset < word.Length; offset++)
    {
      char found = text[index + offset];
      char expected = word[offset];
      if (found != expected && found != char.ToUpperInvariant(expected))
      {
        return false;
      }
    }

    return index + word.Length == text.Length || !IsWord(text[index + word.Length]);
  }

  private static bool TryDate(string text, int index, out int length)
  {
    if (TakeDigits(text, index, 4, out int year)
      && year == 4
      && HasDashDigits(text, index + year, 2, out int month)
      && HasDashDigits(text, index + year + month, 2, out int day)
      && IsBoundary(text, index + year + month + day))
    {
      length = year + month + day;
      return true;
    }

    length = 0;
    return false;
  }

  private static bool TryId(string text, int index, out int length)
  {
    if (!TakeDigits(text, index, 3, out int digits))
    {
      length = 0;
      return false;
    }

    int end = index + digits;
    if (end < text.Length
      && text[end] == '-'
      && TakeDigits(text, end + 1, 3, out int child)
      && child == 3)
    {
      end += 1 + child;
    }

    if (!IsBoundary(text, end))
    {
      length = 0;
      return false;
    }

    length = end - index;
    return true;
  }

  private static bool HasDashDigits(string text, int index, int width, out int length)
  {
    if (index >= text.Length || text[index] != '-')
    {
      length = 0;
      return false;
    }

    if (!TakeDigits(text, index + 1, width, out int digits) || digits != width)
    {
      length = 0;
      return false;
    }

    length = 1 + digits;
    return true;
  }

  private static bool TakeDigits(string text, int index, int minimum, out int length)
  {
    int end = index;
    while (end < text.Length && text[end] is >= '0' and <= '9')
    {
      end++;
    }

    length = end - index;
    return length >= minimum;
  }

  private static bool IsBoundary(string text, int index) =>
    index >= text.Length || !IsWord(text[index]);
}
