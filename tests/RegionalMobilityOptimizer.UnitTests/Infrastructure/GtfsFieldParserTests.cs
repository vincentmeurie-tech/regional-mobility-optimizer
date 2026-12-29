using RegionalMobilityOptimizer.Domain.Transport;
using RegionalMobilityOptimizer.Infrastructure.Gtfs;

namespace RegionalMobilityOptimizer.UnitTests.Infrastructure;

public sealed class GtfsFieldParserTests
{
    [Theory]
    [InlineData("00:00:00", 0L)]
    [InlineData("0:00:00", 0L)]
    [InlineData("8:15:30", 29730L)]
    [InlineData("24:00:00", 86400L)]
    [InlineData("25:10:00", 90600L)]
    [InlineData("2562047788015215:30:07", long.MaxValue)]
    public void ParseTime_ReturnsExactSeconds(
        string input,
        long expected)
    {
        ServiceDayTime? result = GtfsFieldParser.ParseTime(input);

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value.Seconds);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ParseTime_PreservesMissingValues(string? input)
    {
        Assert.Null(GtfsFieldParser.ParseTime(input));
    }

    [Theory]
    [InlineData("8:0:00")]
    [InlineData("08:00:0")]
    [InlineData("08:60:00")]
    [InlineData("08:00:60")]
    [InlineData("-1:00:00")]
    [InlineData("+1:00:00")]
    [InlineData(" 8:00:00")]
    [InlineData("8:00:00 ")]
    [InlineData("8:00")]
    [InlineData("\uFF18:00:00")]
    [InlineData(" ")]
    public void ParseTime_RejectsMalformedValues(string input)
    {
        Assert.Throws<FormatException>(
            () => GtfsFieldParser.ParseTime(input));
    }

    [Theory]
    [InlineData("2562047788015215:30:08")]
    [InlineData("9223372036854775808:00:00")]
    public void ParseTime_RejectsOverflow(string input)
    {
        Assert.Throws<OverflowException>(
            () => GtfsFieldParser.ParseTime(input));
    }

    [Theory]
    [InlineData(null, PassengerPermission.Allowed)]
    [InlineData("", PassengerPermission.Allowed)]
    [InlineData("0", PassengerPermission.Allowed)]
    [InlineData("1", PassengerPermission.Prohibited)]
    [InlineData("2", PassengerPermission.Unresolved)]
    [InlineData("3", PassengerPermission.Unresolved)]
    public void ParsePassengerPermission_InterpretsGtfsValues(
        string? input,
        PassengerPermission expected)
    {
        Assert.Equal(
            expected,
            GtfsFieldParser.ParsePassengerPermission(input));
    }

    [Theory]
    [InlineData("4")]
    [InlineData("-1")]
    [InlineData(" 0")]
    [InlineData(" ")]
    public void ParsePassengerPermission_RejectsInvalidValues(
        string input)
    {
        Assert.Throws<FormatException>(
            () => GtfsFieldParser.ParsePassengerPermission(input));
    }
}
