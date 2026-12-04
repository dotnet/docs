// <Main>
using System.Globalization;
using System.Text;

string dateString = "7/16/2008 8:32:45.126 AM";

try
{
    DateTime dateValue = DateTime.Parse(dateString, CultureInfo.InvariantCulture);
    DateTimeOffset dateOffsetValue = DateTimeOffset.Parse(dateString, CultureInfo.InvariantCulture);

    // Display Millisecond component alone.
    Console.WriteLine($"Millisecond component only: {dateValue.ToString("fff")}");
    Console.WriteLine($"Millisecond component only: {dateOffsetValue.ToString("fff")}");

    // Display Millisecond component with full date and time.
    Console.WriteLine($"Date and Time with Milliseconds: {dateValue.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}");
    Console.WriteLine($"Date and Time with Milliseconds: {dateOffsetValue.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}");

    string fullPattern = DateTimeFormatInfo.CurrentInfo.FullDateTimePattern;

    // Create a format similar to .fff, escaping each separator character so quotes or backslashes remain literals.
    var millisecondFormat = new StringBuilder();
    foreach (char ch in NumberFormatInfo.CurrentInfo.NumberDecimalSeparator)
    {
        millisecondFormat.Append('\\').Append(ch);
    }
    millisecondFormat.Append("fff");

    // Append millisecond pattern to current culture's full date time pattern after its seconds specifier.
    fullPattern = AddMilliseconds(fullPattern, millisecondFormat.ToString());

    // Display Millisecond component with modified full date and time pattern.
    Console.WriteLine($"Modified full date time pattern: {dateValue.ToString(fullPattern)}");
    Console.WriteLine($"Modified full date time pattern: {dateOffsetValue.ToString(fullPattern)}");
}
catch (FormatException)
{
    Console.WriteLine($"Unable to convert {dateString} to a date.");
}

// Scans the pattern from left to right, copies quoted and backslash-escaped literal text unchanged,
// leaves patterns that already contain an unquoted fractional-seconds specifier (f or F) unchanged,
// and appends the millisecond pattern after each seconds specifier (s or ss).
static string AddMilliseconds(string pattern, string millisecondFormat)
{
    var result = new StringBuilder();
    int i = 0;
    while (i < pattern.Length)
    {
        char c = pattern[i];
        if (c == '\\' && i + 1 < pattern.Length)
        {
            // Escaped literal character.
            result.Append(c).Append(pattern[i + 1]);
            i += 2;
        }
        else if (c == '\'' || c == '"')
        {
            // Quoted literal string, which can itself contain escaped characters.
            result.Append(c);
            i++;
            while (i < pattern.Length && pattern[i] != c)
            {
                if (pattern[i] == '\\' && i + 1 < pattern.Length)
                {
                    result.Append(pattern[i]);
                    i++;
                }
                result.Append(pattern[i]);
                i++;
            }
            if (i < pattern.Length)
            {
                result.Append(c);
                i++;
            }
        }
        else if (c == 'f' || c == 'F')
        {
            // Pattern already includes fractional seconds.
            return pattern;
        }
        else if (c == 's')
        {
            // Seconds specifier.
            int start = i;
            while (i < pattern.Length && pattern[i] == 's')
            {
                i++;
            }
            result.Append(pattern, start, i - start).Append(millisecondFormat);
        }
        else
        {
            result.Append(c);
            i++;
        }
    }
    return result.ToString();
}
// The example displays the following output if the current culture is en-US:
//    Millisecond component only: 126
//    Millisecond component only: 126
//    Date and Time with Milliseconds: 07/16/2008 08:32:45.126 AM
//    Date and Time with Milliseconds: 07/16/2008 08:32:45.126 AM
//    Modified full date time pattern: Wednesday, July 16, 2008 8:32:45.126 AM
//    Modified full date time pattern: Wednesday, July 16, 2008 8:32:45.126 AM
// </Main>

public class AdditionalSnippets
{
   public static void Show()
   {
      // <TrailingZero>
      DateTime dateValue = new DateTime(2008, 7, 16, 8, 32, 45, 180);
      Console.WriteLine(dateValue.ToString("fff"));
      Console.WriteLine(dateValue.ToString("FFF"));
      // The example displays the following output to the console:
      //    180
      //    18
      // </TrailingZero>
   }

   public static void Show2()
   {
      // <Fraction>
      DateTime dateValue = new DateTime(2008, 7, 16, 8, 32, 45, 180);
      Console.WriteLine($"{dateValue.ToString("s.f")} seconds");
      Console.WriteLine($"{dateValue.ToString("s.ff")} seconds");
      Console.WriteLine($"{dateValue.ToString("s.ffff")} seconds");
      // The example displays the following output to the console:
      //    45.1 seconds
      //    45.18 seconds
      //    45.1800 seconds
      // </Fraction>
   }
}
