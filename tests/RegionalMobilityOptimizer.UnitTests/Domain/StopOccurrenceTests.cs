using RegionalMobilityOptimizer.Domain.Transport;

namespace RegionalMobilityOptimizer.UnitTests.Domain;

public class StopOccurrenceTests
{
    private static TripInstanceId CreateInstance()
    {
        return new TripInstanceId(
            new TripId("feed-a", "T001"),
            new DateOnly(2026, 12, 28));
    }

    private static StopOccurrence CreateOccurrence(
        long sequence = 10,
        long arrival = 28800,
        long departure = 28980,
        PassengerPermission boarding = PassengerPermission.Allowed,
        PassengerPermission alighting = PassengerPermission.Prohibited)
    {
        return new StopOccurrence(
            CreateInstance(),
            new StopId("feed-a", "A"),
            sequence,
            new ServiceDayTime(arrival),
            new ServiceDayTime(departure),
            boarding,
            alighting);
    }

    [Fact]
    public void Constructor_PreservesOccurrenceInformation()
    {
        var occurrence = CreateOccurrence();

        Assert.Equal(CreateInstance(), occurrence.TripInstanceId);
        Assert.Equal(new StopId("feed-a", "A"), occurrence.StopId);
        Assert.Equal(10L, occurrence.Sequence);
        Assert.Equal(new ServiceDayTime(28800), occurrence.Arrival);
        Assert.Equal(new ServiceDayTime(28980), occurrence.Departure);

        Assert.Equal(
            PassengerPermission.Allowed,
            occurrence.BoardingPermission);

        Assert.Equal(
            PassengerPermission.Prohibited,
            occurrence.AlightingPermission);
    }

    [Fact]
    public void RepeatedStopVisits_RemainDistinguishable()
    {
        var first = CreateOccurrence(
            sequence: 10,
            arrival: 28800,
            departure: 28800);

        var second = CreateOccurrence(
            sequence: 30,
            arrival: 30900,
            departure: 30900);

        Assert.Equal(first.TripInstanceId, second.TripInstanceId);
        Assert.Equal(first.StopId, second.StopId);
        Assert.NotEqual(first.Sequence, second.Sequence);
        Assert.NotEqual(first.Arrival, second.Arrival);
    }

    [Theory]
    [InlineData(28800L, 28800L, 0L)]
    [InlineData(28800L, 28980L, 180L)]
    [InlineData(85800L, 87600L, 1800L)]
    public void DwellSeconds_ReturnsExactDuration(
        long arrival,
        long departure,
        long expected)
    {
        var occurrence = CreateOccurrence(
            arrival: arrival,
            departure: departure);

        Assert.Equal(expected, occurrence.DwellSeconds);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(long.MaxValue)]
    public void Constructor_AcceptsNonNegativeSequences(long sequence)
    {
        var occurrence = CreateOccurrence(sequence: sequence);

        Assert.Equal(sequence, occurrence.Sequence);
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void Constructor_RejectsNegativeSequence(long sequence)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = CreateOccurrence(sequence: sequence);
        });
    }

    [Fact]
    public void Constructor_RejectsNullTripInstance()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = new StopOccurrence(
                null!,
                new StopId("feed-a", "A"),
                10,
                new ServiceDayTime(28800),
                new ServiceDayTime(28800),
                PassengerPermission.Allowed,
                PassengerPermission.Allowed);
        });
    }

    [Fact]
    public void Constructor_RejectsNullStopId()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = new StopOccurrence(
                CreateInstance(),
                null!,
                10,
                new ServiceDayTime(28800),
                new ServiceDayTime(28800),
                PassengerPermission.Allowed,
                PassengerPermission.Allowed);
        });
    }

    [Fact]
    public void Constructor_RejectsInvertedTimes()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = CreateOccurrence(
                arrival: 28980,
                departure: 28800);
        });
    }

    [Fact]
    public void Constructor_PreservesUnresolvedPermissions()
    {
        var occurrence = CreateOccurrence(
            boarding: PassengerPermission.Unresolved,
            alighting: PassengerPermission.Unresolved);

        Assert.Equal(
            PassengerPermission.Unresolved,
            occurrence.BoardingPermission);

        Assert.Equal(
            PassengerPermission.Unresolved,
            occurrence.AlightingPermission);
    }

    [Theory]
    [InlineData((PassengerPermission)99, PassengerPermission.Allowed)]
    [InlineData(PassengerPermission.Allowed, (PassengerPermission)(-1))]
    public void Constructor_RejectsUndefinedPermissions(
        PassengerPermission boarding,
        PassengerPermission alighting)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = CreateOccurrence(
                boarding: boarding,
                alighting: alighting);
        });
    }
}
