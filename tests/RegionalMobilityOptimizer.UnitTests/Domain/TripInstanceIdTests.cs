using RegionalMobilityOptimizer.Domain.Transport;

namespace RegionalMobilityOptimizer.UnitTests.Domain;

public class TripInstanceIdTests
{
    [Fact]
    public void SameTripAndDate_ProduceEqualIdentities()
    {
        var date = new DateOnly(2026, 12, 28);

        var first = new TripInstanceId(
            new TripId("feed-a", "T001"), date);

        var second = new TripInstanceId(
            new TripId("feed-a", "T001"), date);

        Assert.Equal(first, second);
        Assert.Equal(date, first.ServiceDate);
        Assert.Equal(new TripId("feed-a", "T001"), first.TripId);

        Assert.Contains(
            second, new HashSet<TripInstanceId> { first });
    }

    [Fact]
    public void DifferentDates_ProduceDistinctIdentities()
    {
        var trip = new TripId("feed-a", "T001");

        var first = new TripInstanceId(
            trip, new DateOnly(2026, 12, 28));

        var second = new TripInstanceId(
            trip, new DateOnly(2026, 12, 29));

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void DifferentTrips_ProduceDistinctIdentities()
    {
        var date = new DateOnly(2026, 12, 28);

        var first = new TripInstanceId(
            new TripId("feed-a", "T001"), date);

        var second = new TripInstanceId(
            new TripId("feed-b", "T001"), date);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Constructor_RejectsNullTripId()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = new TripInstanceId(
                null!, new DateOnly(2026, 12, 28));
        });
    }
}
