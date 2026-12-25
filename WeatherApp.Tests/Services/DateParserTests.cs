using WeatherApp.Api.Services;

namespace WeatherApp.Tests.Services;

public sealed class DateParserTests
{
    [Theory]
    [InlineData("02/27/2021", "2021-02-27")]
    [InlineData("June 2, 2022", "2022-06-02")]
    [InlineData("Jul-13-2020", "2020-07-13")]
    public void ParseLines_NormalizesSupportedFormats(string input, string expected)
    {
        var result = new DateParser().ParseLines([input]).Single();

        Assert.Equal(expected, result.NormalizedDate);
        Assert.Null(result.Error);
    }

    [Fact]
    public void ParseLines_ReturnsErrorForImpossibleDate()
    {
        var result = new DateParser().ParseLines(["April 31, 2022"]).Single();

        Assert.Null(result.NormalizedDate);
        Assert.Contains("not a valid supported date", result.Error);
    }
}
