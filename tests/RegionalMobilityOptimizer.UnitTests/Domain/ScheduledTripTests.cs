using RegionalMobilityOptimizer.Domain.Transport;

namespace RegionalMobilityOptimizer.UnitTests.Domain;

public class ScheduledTripTests
{
    private static TripInstanceId CreateInstance()
    {
        return new TripInstanceId(
            new TripId("feed-a", "T001"),
            new DateOnly(2026, 12, 28));
    }

    private static StopOccurrence CreateOccurrence(
        long sequence,
        long arrival,
        long departure,
        string stop = "A",
        TripInstanceId? instance = null)
    {
        return new StopOccurrence(
            instance ?? CreateInstance(),
            new StopId("feed-a", stop),
            sequence,
            new ServiceDayTime(arrival),
            new ServiceDayTime(departure),
            PassengerPermission.Allowed,
            PassengerPermission.Allowed);
    }

    private static StopOccurrence[] CreateValidOccurrences()
    {
        return new[]
        {
            CreateOccurrence(10, 28800, 28800, "A"),
            CreateOccurrence(20, 29700, 29700, "B")
        };
    }

    [Fact]
    public void Constructor_PreservesOrderedRepeatedVisits()
    {
        var instance = CreateInstance();

        var occurrences = new[]
        {
            CreateOccurrence(10, 85800, 85800, "A"),
            CreateOccurrence(20, 87000, 87180, "B"),
            CreateOccurrence(30, 89100, 89100, "A")
        };

        var trip = new ScheduledTrip(instance, occurrences);

        Assert.Equal(instance, trip.TripInstanceId);

        Assert.Equal(
            new long[] { 10, 20, 30 },
            trip.Occurrences.Select(o => o.Sequence).ToArray());

        Assert.Equal(
            new long[] { 85800, 87000, 89100 },
            trip.Occurrences.Select(o => o.Arrival.Seconds).ToArray());

        Assert.Equal(
            trip.Occurrences[0].StopId,
            trip.Occurrences[2].StopId);

        Assert.Equal(180L, trip.Occurrences[1].DwellSeconds);
    }

    [Fact]
    public void Constructor_AcceptsEqualConsecutiveEventTimes()
    {
        var occurrences = new[]
        {
            CreateOccurrence(10, 28800, 28980, "A"),
            CreateOccurrence(20, 28980, 28980, "B")
        };

        var trip = new ScheduledTrip(
            CreateInstance(), occurrences);

        Assert.Equal(2, trip.Occurrences.Count);

        Assert.Equal(
            trip.Occurrences[0].Departure,
            trip.Occurrences[1].Arrival);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Constructor_RejectsInsufficientOccurrences(int count)
    {
        var occurrences = CreateValidOccurrences().Take(count);

        Assert.Throws<ArgumentException>(() =>
        {
            _ = new ScheduledTrip(
                CreateInstance(), occurrences);
        });
    }

    [Fact]
    public void Constructor_RejectsNullTripInstance()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = new ScheduledTrip(
                null!, CreateValidOccurrences());
        });
    }

    [Fact]
    public void Constructor_RejectsNullCollection()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = new ScheduledTrip(
                CreateInstance(), null!);
        });
    }

    [Fact]
    public void Constructor_RejectsNullOccurrence()
    {
        var occurrences = new StopOccurrence[]
        {
            CreateOccurrence(10, 28800, 28800),
            null!
        };

        Assert.Throws<ArgumentException>(() =>
        {
            _ = new ScheduledTrip(
                CreateInstance(), occurrences);
        });
    }

    [Theory]
    [InlineData(10L)]
    [InlineData(9L)]
    public void Constructor_RejectsNonIncreasingSequences(
        long secondSequence)
    {
        var occurrences = new[]
        {
            CreateOccurrence(10, 28800, 28800, "A"),
            CreateOccurrence(secondSequence, 29700, 29700, "B")
        };

        Assert.Throws<ArgumentException>(() =>
        {
            _ = new ScheduledTrip(
                CreateInstance(), occurrences);
        });
    }

    [Fact]
    public void Constructor_RejectsInterOccurrenceChronologyViolation()
    {
        var occurrences = new[]
        {
            CreateOccurrence(10, 28800, 28920, "A"),
            CreateOccurrence(20, 28860, 29100, "B")
        };

        Assert.Throws<ArgumentException>(() =>
        {
            _ = new ScheduledTrip(
                CreateInstance(), occurrences);
        });
    }

    [Theory]
    [InlineData("feed-a", 29)]
    [InlineData("feed-b", 28)]
    public void Constructor_RejectsForeignTripInstance(
        string feed,
        int day)
    {
        var otherInstance = new TripInstanceId(
            new TripId(feed, "T001"),
            new DateOnly(2026, 12, day));

        var occurrences = new[]
        {
            CreateOccurrence(10, 28800, 28800, "A"),
            CreateOccurrence(
                20, 29700, 29700, "B", otherInstance)
        };

        Assert.Throws<ArgumentException>(() =>
        {
            _ = new ScheduledTrip(
                CreateInstance(), occurrences);
        });
    }

    [Fact]
    public void Constructor_OwnsIndependentListContents()
    {
        var input = CreateValidOccurrences().ToList();

        var trip = new ScheduledTrip(
            CreateInstance(), input);

        input.Clear();

        Assert.Equal(2, trip.Occurrences.Count);
        Assert.Equal(10L, trip.Occurrences[0].Sequence);
        Assert.Equal(20L, trip.Occurrences[1].Sequence);
    }

    [Fact]
    public void Constructor_OwnsIndependentArrayContents()
    {
        var input = CreateValidOccurrences();

        var trip = new ScheduledTrip(
            CreateInstance(), input);

        input[0] = CreateOccurrence(
            99, 28800, 28800, "C");

        Assert.Equal(10L, trip.Occurrences[0].Sequence);
        Assert.Equal(
            new StopId("feed-a", "A"),
            trip.Occurrences[0].StopId);
    }

    [Fact]
    public void Occurrences_PreventExternalStructuralMutation()
    {
        var trip = new ScheduledTrip(
            CreateInstance(), CreateValidOccurrences());

        if (trip.Occurrences is IList<StopOccurrence> list)
        {
            var replacement = CreateOccurrence(
                99, 28800, 28800, "C");

            Assert.Throws<NotSupportedException>(() =>
            {
                list[0] = replacement;
            });

            Assert.Throws<NotSupportedException>(() =>
            {
                list.Clear();
            });
        }

        Assert.Equal(2, trip.Occurrences.Count);
        Assert.Equal(10L, trip.Occurrences[0].Sequence);
    }

    [Fact]
    public void Constructor_EnumeratesInputOnlyOnce()
    {
        int enumerationCount = 0;

        IEnumerable<StopOccurrence> EnumerateOnce()
        {
            enumerationCount++;

            if (enumerationCount > 1)
            {
                throw new InvalidOperationException(
                    "Input must not be enumerated twice.");
            }

            yield return CreateOccurrence(
                10, 28800, 28800, "A");

            yield return CreateOccurrence(
                20, 29700, 29700, "B");
        }

        var trip = new ScheduledTrip(
            CreateInstance(), EnumerateOnce());

        Assert.Equal(1, enumerationCount);
        Assert.Equal(2, trip.Occurrences.Count);
    }
}
