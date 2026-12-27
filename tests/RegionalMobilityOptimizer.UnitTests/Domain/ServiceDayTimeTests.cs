using RegionalMobilityOptimizer.Domain.Transport;

namespace RegionalMobilityOptimizer.UnitTests.Domain;

public class ServiceDayTimeTests
{
    [Theory]
    [InlineData(0L)]
    [InlineData(85800L)]
    [InlineData(87600L)]
    [InlineData(172800L)]
    [InlineData(long.MaxValue)]
    public void Constructor_PreservesNonNegativeSeconds(long seconds)
    {
        var time = new ServiceDayTime(seconds);

        Assert.Equal(seconds, time.Seconds);
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void Constructor_RejectsNegativeSeconds(long seconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = new ServiceDayTime(seconds);
        });
    }

    [Fact]
    public void DefaultValue_RepresentsZeroSeconds()
    {
        Assert.Equal(
            new ServiceDayTime(0),
            default(ServiceDayTime));
    }

    [Theory]
    [InlineData(85800L, 87600L, 1800L)]
    [InlineData(90000L, 90000L, 0L)]
    [InlineData(0L, long.MaxValue, long.MaxValue)]
    public void ElapsedSecondsUntil_ReturnsExactDuration(
        long startSeconds,
        long endSeconds,
        long expected)
    {
        var start = new ServiceDayTime(startSeconds);
        var end = new ServiceDayTime(endSeconds);

        Assert.Equal(expected, start.ElapsedSecondsUntil(end));
    }

    [Fact]
    public void ElapsedSecondsUntil_RejectsEarlierEnd()
    {
        var start = new ServiceDayTime(87600);
        var end = new ServiceDayTime(85800);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = start.ElapsedSecondsUntil(end);
        });
    }
}
