using System.Globalization;

namespace WeatherApp.Api.Services;

public sealed class DateParser
{
    private static readonly string[] Formats =
    [
        "MM/dd/yyyy",
        "MMMM d, yyyy",
        "MMM-d-yyyy"
    ];

    public IReadOnlyList<ParsedDateLine> ParseLines(IEnumerable<string> lines)
    {
        return lines.Select((line, index) =>
        {
            var trimmed = line.Trim();
            if (DateTime.TryParseExact(
                    trimmed,
                    Formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out var parsed))
            {
                return new ParsedDateLine(index + 1, trimmed, parsed.ToString("yyyy-MM-dd"), null);
            }

            return new ParsedDateLine(index + 1, trimmed, null, $"Line {index + 1}: '{trimmed}' is not a valid supported date.");
        }).ToList();
    }
}

public sealed record ParsedDateLine(int LineNumber, string Original, string? NormalizedDate, string? Error);
