using WeatherApp.Api.Services;

namespace WeatherApp.Tests.Services;

public sealed class DateParserTests
{
    [Theory]
    [InlineData("02/27/2021", "2021-02-27")]
    [InlineData("2/7/2021", "2021-02-07")]
    [InlineData("2021-02-27", "2021-02-27")]
    [InlineData("2021/2/27", "2021-02-27")]
    [InlineData("20210227", "2021-02-27")]
    [InlineData("2020-02-29", "2020-02-29")]
    [InlineData("Feb 29, 2024", "2024-02-29")]
    [InlineData("27/02/2021", "2021-02-27")]
    [InlineData("27-02-2021", "2021-02-27")]
    [InlineData("27.02.2021", "2021-02-27")]
    [InlineData("01.01.2025", "2025-01-01")]
    [InlineData("12/31/2023", "2023-12-31")]
    [InlineData("13/01/2023", "2023-01-13")]
    [InlineData("Feb 7, 2021", "2021-02-07")]
    [InlineData("February 07, 2021", "2021-02-07")]
    [InlineData("7 Feb 2021", "2021-02-07")]
    [InlineData("7 February 2021", "2021-02-07")]
    [InlineData("June 2, 2022", "2022-06-02")]
    [InlineData("Jul-13-2020", "2020-07-13")]
    [InlineData("11-30-2020", "2020-11-30")]
    public void ParseLines_NormalizesSupportedFormats(string input, string expected)
    {
        var result = new DateParser().ParseLines([input]).Single();

        Assert.Equal(expected, result.NormalizedDate);
        Assert.Null(result.Error);
    }

    [Fact]
    public void ParseLines_UsesUsOrderForAmbiguousNumericDates()
    {
        var result = new DateParser().ParseLines(["03/04/2021"]).Single();

        Assert.Equal("2021-03-04", result.NormalizedDate);
    }

    [Fact]
    public void ParseLines_IgnoresBlankLinesAndPreservesOriginalLineNumber()
    {
        var result = new DateParser().ParseLines(["", "  ", "not a date"]).Single();

        Assert.Equal(3, result.LineNumber);
        Assert.Contains("Line 3", result.Error);
    }

    [Fact]
    public void ParseLines_ReturnsErrorForImpossibleDate()
    {
        var result = new DateParser().ParseLines(["April 31, 2022"]).Single();

        Assert.Null(result.NormalizedDate);
        Assert.Contains("not a valid supported date", result.Error);
    }

    [Theory]
    [InlineData("February 29, 2021")]
    [InlineData("2021-02-29")]
    [InlineData("Feb 29, 2023")]
    [InlineData("31/04/2021")]
    [InlineData("13/27/2021")]
    [InlineData("02/27/21")]
    [InlineData("2021-13-01")]
    public void ParseLines_ReturnsErrorForInvalidOrUnsupportedDates(string input)
    {
        var result = new DateParser().ParseLines([input]).Single();

        Assert.Null(result.NormalizedDate);
        Assert.Contains("not a valid supported date", result.Error);
    }
}
