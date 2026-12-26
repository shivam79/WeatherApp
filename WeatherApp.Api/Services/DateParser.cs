using System.Globalization;

namespace WeatherApp.Api.Services;

public sealed class DateParser
{
    private static readonly string[] Formats =
    [
        "yyyy-MM-dd",
        "yyyy-M-d",
        "yyyy/MM/dd",
        "yyyy/M/d",
        "yyyy.MM.dd",
        "yyyy.M.d",
        "yyyyMMdd",
        // Ambiguous numeric dates use U.S. month-first ordering for Dallas.
        "M/d/yyyy",
        "MM/dd/yyyy",
        "M-d-yyyy",
        "MM-dd-yyyy",
        "M.d.yyyy",
        "MM.dd.yyyy",
        "d/M/yyyy",
        "dd/MM/yyyy",
        "d-M-yyyy",
        "dd-MM-yyyy",
        "d.M.yyyy",
        "dd.MM.yyyy",
        "MMMM d, yyyy",
        "MMMM dd, yyyy",
        "MMM d, yyyy",
        "MMM dd, yyyy",
        "MMMM d yyyy",
        "MMMM dd yyyy",
        "MMM d yyyy",
        "MMM dd yyyy",
        "MMM-d-yyyy",
        "MMM-dd-yyyy",
        "MMMM-d-yyyy",
        "MMMM-dd-yyyy",
        "d MMM yyyy",
        "dd MMM yyyy",
        "d MMMM yyyy",
        "dd MMMM yyyy",
        "yyyy MMM d",
        "yyyy MMMM d"
    ];

    public IReadOnlyList<ParsedDateLine> ParseLines(IEnumerable<string> lines)
    {
        return lines
            .Select((line, index) => (LineNumber: index + 1, Original: line.Trim()))
            .Where(line => line.Original.Length > 0)
            .Select(line =>
            {
                if (DateTime.TryParseExact(
                    line.Original,
                    Formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out var parsed))
                {
                    return new ParsedDateLine(line.LineNumber, line.Original, parsed.ToString("yyyy-MM-dd"), null);
                }

                return new ParsedDateLine(
                    line.LineNumber,
                    line.Original,
                    null,
                    $"Line {line.LineNumber}: '{line.Original}' is not a valid supported date. " +
                    "Use a four-digit year, for example yyyy-MM-dd or MM/dd/yyyy.");
            })
            .ToList();
    }
}

public sealed record ParsedDateLine(int LineNumber, string Original, string? NormalizedDate, string? Error);
