using RegionalMobilityOptimizer.Domain.Transport;

namespace RegionalMobilityOptimizer.UnitTests.Domain;

public class TransportIdentifierTests
{
    [Fact]
    public void EqualQualifiedIdentifiers_HaveValueEquality()
    {
        var firstStop = new StopId("feed-a", "001");
        var secondStop = new StopId("feed-a", "001");

        var firstTrip = new TripId("feed-a", "T1");
        var secondTrip = new TripId("feed-a", "T1");

        Assert.Equal(firstStop, secondStop);
        Assert.Equal(firstTrip, secondTrip);

        Assert.Contains(
            secondStop, new HashSet<StopId> { firstStop });

        Assert.Contains(
            secondTrip, new HashSet<TripId> { firstTrip });
    }

    [Fact]
    public void DifferentFeeds_ProduceDistinctIdentifiers()
    {
        Assert.NotEqual(
            new StopId("feed-a", "001"),
            new StopId("feed-b", "001"));

        Assert.NotEqual(
            new TripId("feed-a", "T1"),
            new TripId("feed-b", "T1"));
    }

    [Theory]
    [InlineData("001", "1")]
    [InlineData("ABC", "abc")]
    [InlineData("ABC", "ABC\t")]
    public void RawIdentifiers_PreserveMeaningfulDistinctions(
        string first,
        string second)
    {
        Assert.NotEqual(
            new StopId("feed", first),
            new StopId("feed", second));

        Assert.NotEqual(
            new TripId("feed", first),
            new TripId("feed", second));
    }

    [Fact]
    public void Constructors_PreserveRawValues()
    {
        var stop = new StopId("feed-a", "001\t");
        var trip = new TripId("feed-b", "007\t");

        Assert.Equal("feed-a", stop.FeedId);
        Assert.Equal("001\t", stop.SourceId);

        Assert.Equal("feed-b", trip.FeedId);
        Assert.Equal("007\t", trip.SourceId);
    }

    [Theory]
    [InlineData(null, "001")]
    [InlineData("", "001")]
    [InlineData(" \t", "001")]
    [InlineData("feed", null)]
    [InlineData("feed", "")]
    [InlineData("feed", " \t")]
    public void Constructors_RejectInvalidComponents(
        string? feed,
        string? source)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
        {
            _ = new StopId(feed!, source!);
        });

        Assert.ThrowsAny<ArgumentException>(() =>
        {
            _ = new TripId(feed!, source!);
        });
    }
}
