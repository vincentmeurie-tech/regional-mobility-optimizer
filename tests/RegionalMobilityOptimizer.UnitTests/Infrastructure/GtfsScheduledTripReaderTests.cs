using System.IO.Compression;
using System.Text;
using RegionalMobilityOptimizer.Domain.Transport;
using RegionalMobilityOptimizer.Infrastructure.Gtfs;

namespace RegionalMobilityOptimizer.UnitTests.Infrastructure;

public sealed class GtfsScheduledTripReaderTests
{
    private static readonly DateOnly ServiceDate = new(2027, 1, 4);

    private const string StopTimesHeader =
        "trip_id,stop_id,stop_sequence,arrival_time,departure_time\n";

    private static ZipArchive CreateArchive(
        params (string Name, string? Content)[] overrides)
    {
        var tables = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["routes.txt"] =
                "route_id,route_type\nR,3\n",

            ["stops.txt"] =
                "stop_id,stop_name,stop_lat,stop_lon\n" +
                "001,Alpha,36.2,137.9\n" +
                "01,Beta,36.3,137.8\n",

            ["trips.txt"] =
                "trip_id,route_id,service_id\n001,R,S\n",

            ["calendar.txt"] =
                "service_id,monday,tuesday,wednesday,thursday," +
                "friday,saturday,sunday,start_date,end_date\n" +
                "S,1,1,1,1,1,1,1,20270101,20270131\n",

            ["stop_times.txt"] =
                StopTimesHeader +
                "001,001,1,23:50:00,23:50:00\n" +
                "001,01,2,24:10:00,24:13:00\n"
        };

        foreach ((string name, string? content) in overrides)
        {
            if (content is null)
            {
                tables.Remove(name);
            }
            else
            {
                tables[name] = content;
            }
        }

        var stream = new MemoryStream();

        using (var writer = new ZipArchive(
            stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach ((string name, string content) in tables)
            {
                ZipArchiveEntry entry = writer.CreateEntry(name);

                using var textWriter = new StreamWriter(
                    entry.Open(),
                    new UTF8Encoding(false));

                textWriter.Write(content);
            }
        }

        stream.Position = 0;

        return new ZipArchive(
            stream,
            ZipArchiveMode.Read,
            leaveOpen: false);
    }

    [Fact]
    public void Read_OrdersOccurrencesAndPreservesExtendedTimes()
    {
        using ZipArchive archive = CreateArchive(
            ("stop_times.txt",
                StopTimesHeader +
                "001,001,10,24:45:00,24:45:00\n" +
                "001,001,1,23:50:00,23:50:00\n" +
                "001,01,2,24:10:00,24:13:00\n")
        );

        ScheduledTrip trip = Assert.Single(
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));

        Assert.Equal(
            new TripInstanceId(
                new TripId("feed-a", "001"),
                ServiceDate),
            trip.TripInstanceId);

        Assert.Equal(
            new long[] { 1, 2, 10 },
            trip.Occurrences.Select(o => o.Sequence).ToArray());

        Assert.Equal(
            new StopId("feed-a", "001"),
            trip.Occurrences[0].StopId);

        Assert.Equal(
            new StopId("feed-a", "01"),
            trip.Occurrences[1].StopId);

        Assert.Equal(
            trip.Occurrences[0].StopId,
            trip.Occurrences[2].StopId);

        Assert.Equal(85800L, trip.Occurrences[0].Departure.Seconds);
        Assert.Equal(87000L, trip.Occurrences[1].Arrival.Seconds);
        Assert.Equal(87180L, trip.Occurrences[1].Departure.Seconds);
        Assert.Equal(89100L, trip.Occurrences[2].Arrival.Seconds);
        Assert.Equal(180L, trip.Occurrences[1].DwellSeconds);

        Assert.All(
            trip.Occurrences,
            occurrence => Assert.Equal(
                trip.TripInstanceId,
                occurrence.TripInstanceId));
    }

    [Fact]
    public void Read_AppliesServiceCalendarAndExceptions()
    {
        using ZipArchive archive = CreateArchive(
            ("trips.txt",
                "trip_id,route_id,service_id\n" +
                "001,R,S\n" +
                "T2,R,X\n"),
            ("calendar_dates.txt",
                "service_id,date,exception_type\n" +
                "S,20270104,2\n" +
                "X,20270104,1\n"),
            ("stop_times.txt",
                StopTimesHeader +
                "001,001,1,08:00:00,08:00:00\n" +
                "001,01,2,08:30:00,08:30:00\n" +
                "T2,001,1,09:00:00,09:00:00\n" +
                "T2,01,2,09:30:00,09:30:00\n")
        );

        ScheduledTrip exceptionTrip = Assert.Single(
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));

        Assert.Equal(
            new TripInstanceId(
                new TripId("feed-a", "T2"),
                ServiceDate),
            exceptionTrip.TripInstanceId);

        DateOnly nextDate = ServiceDate.AddDays(1);

        ScheduledTrip regularTrip = Assert.Single(
            GtfsScheduledTripReader.Read(
                archive, "feed-a", nextDate));

        Assert.Equal(
            new TripInstanceId(
                new TripId("feed-a", "001"),
                nextDate),
            regularTrip.TripInstanceId);
    }

    [Fact]
    public void Read_PreservesFeedNamespaces()
    {
        using ZipArchive archive = CreateArchive();

        ScheduledTrip first = Assert.Single(
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));

        ScheduledTrip second = Assert.Single(
            GtfsScheduledTripReader.Read(
                archive, "feed-b", ServiceDate));

        Assert.NotEqual(
            first.TripInstanceId,
            second.TripInstanceId);

        Assert.NotEqual(
            first.Occurrences[0].StopId,
            second.Occurrences[0].StopId);
    }

    [Fact]
    public void Read_ReturnsEmptyCollectionWhenNoServiceIsActive()
    {
        using ZipArchive archive = CreateArchive();

        Assert.Empty(
            GtfsScheduledTripReader.Read(
                archive,
                "feed-a",
                new DateOnly(2027, 2, 1)));
    }

    [Fact]
    public void Read_DefaultsAbsentPassengerPermissionsToAllowed()
    {
        using ZipArchive archive = CreateArchive();

        ScheduledTrip trip = Assert.Single(
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));

        Assert.All(trip.Occurrences, occurrence =>
        {
            Assert.Equal(
                PassengerPermission.Allowed,
                occurrence.BoardingPermission);

            Assert.Equal(
                PassengerPermission.Allowed,
                occurrence.AlightingPermission);
        });
    }

    [Fact]
    public void Read_PreservesConditionalAndProhibitedPermissions()
    {
        using ZipArchive archive = CreateArchive(
            ("stop_times.txt",
                "trip_id,stop_id,stop_sequence,arrival_time," +
                "departure_time,pickup_type,drop_off_type\n" +
                "001,001,1,08:00:00,08:00:00,2,1\n" +
                "001,01,2,08:30:00,08:30:00,3,0\n")
        );

        ScheduledTrip trip = Assert.Single(
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));

        Assert.Equal(
            PassengerPermission.Unresolved,
            trip.Occurrences[0].BoardingPermission);

        Assert.Equal(
            PassengerPermission.Prohibited,
            trip.Occurrences[0].AlightingPermission);

        Assert.Equal(
            PassengerPermission.Unresolved,
            trip.Occurrences[1].BoardingPermission);

        Assert.Equal(
            PassengerPermission.Allowed,
            trip.Occurrences[1].AlightingPermission);
    }

    [Fact]
    public void Read_AcceptsEmptyFrequenciesTable()
    {
        using ZipArchive archive = CreateArchive(
            ("frequencies.txt",
                "trip_id,start_time,end_time,headway_secs,exact_times\n")
        );

        Assert.Single(
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));
    }

    [Theory]
    // 1. Duplicate route identifier.
    [InlineData("routes.txt",
        "route_id,route_type\nR,3\nR,3\n")]

    // 2. Duplicate stop identifier.
    [InlineData("stops.txt",
        "stop_id,stop_name,stop_lat,stop_lon\n" +
        "001,Alpha,36.2,137.9\n001,Beta,36.3,137.8\n")]

    // 3. Duplicate trip identifier.
    [InlineData("trips.txt",
        "trip_id,route_id,service_id\n001,R,S\n001,R,S\n")]

    // 4. Unknown route.
    [InlineData("trips.txt",
        "trip_id,route_id,service_id\n001,UNKNOWN,S\n")]

    // 5. Unknown service.
    [InlineData("trips.txt",
        "trip_id,route_id,service_id\n001,R,UNKNOWN\n")]

    // 6. Unknown trip in stop_times.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "UNKNOWN,001,1,08:00:00,08:00:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 7. Unknown stop.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,UNKNOWN,1,08:00:00,08:00:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 8. Numeric sequence collision.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,1,08:00:00,08:00:00\n" +
        "001,01,01,08:30:00,08:30:00\n")]

    // 9. Negative sequence.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,-1,08:00:00,08:00:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 10. Sequence overflow.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,9223372036854775808,08:00:00,08:00:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 11. Non-numeric sequence.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,A,08:00:00,08:00:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 12. Missing arrival time.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,1,,08:00:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 13. Missing departure time.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,1,08:00:00,\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 14. Malformed arrival time.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,1,08:60:00,08:00:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 15. Invalid passenger permission.
    [InlineData("stop_times.txt",
        "trip_id,stop_id,stop_sequence,arrival_time," +
        "departure_time,pickup_type\n" +
        "001,001,1,08:00:00,08:00:00,4\n" +
        "001,01,2,08:30:00,08:30:00,0\n")]

    // 16. Intra-occurrence chronology violation.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,1,08:10:00,08:00:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 17. Inter-occurrence chronology violation.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,1,08:00:00,08:40:00\n" +
        "001,01,2,08:30:00,08:30:00\n")]

    // 18. Trip with one occurrence.
    [InlineData("stop_times.txt",
        StopTimesHeader +
        "001,001,1,08:00:00,08:00:00\n")]

    // 19. Trip without occurrences.
    [InlineData("stop_times.txt", StopTimesHeader)]

    // 20. Unsupported transport mode.
    [InlineData("routes.txt",
        "route_id,route_type\nR,2\n")]

    // 21. Blank source identifier.
    [InlineData("stops.txt",
        "stop_id,stop_name,stop_lat,stop_lon\n" +
        "001,Alpha,36.2,137.9\n" +
        "01,Beta,36.3,137.8\n" +
        " ,Blank,36.2,137.9\n")]

    // 22. Frequency-based service.
    [InlineData("frequencies.txt",
        "trip_id,start_time,end_time,headway_secs,exact_times\n" +
        "001,08:00:00,10:00:00,600,0\n")]

    // 23. Approximate timing.
    [InlineData("stop_times.txt",
        "trip_id,stop_id,stop_sequence,arrival_time," +
        "departure_time,timepoint\n" +
        "001,001,1,08:00:00,08:00:00,1\n" +
        "001,01,2,08:30:00,08:30:00,0\n")]

    // 24. Unsupported continuous pickup at route level.
    [InlineData("routes.txt",
        "route_id,route_type,continuous_pickup\nR,3,0\n")]

    // 25. Unsupported continuous drop-off at occurrence level.
    [InlineData("stop_times.txt",
        "trip_id,stop_id,stop_sequence,arrival_time," +
        "departure_time,continuous_drop_off\n" +
        "001,001,1,08:00:00,08:00:00,0\n" +
        "001,01,2,08:30:00,08:30:00,1\n")]
    public void Read_RejectsInvalidOrUnsupportedSource(
        string table,
        string content)
    {
        using ZipArchive archive = CreateArchive((table, content));

        Assert.Throws<InvalidDataException>(() =>
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));
    }

    [Fact]
    public void Read_DoesNotConcealInvalidInactiveTrip()
    {
        using ZipArchive archive = CreateArchive(
            ("trips.txt",
                "trip_id,route_id,service_id\n001,UNKNOWN,S\n")
        );

        Assert.Throws<InvalidDataException>(() =>
            GtfsScheduledTripReader.Read(
                archive,
                "feed-a",
                new DateOnly(2027, 2, 1)));
    }

    [Theory]
    [InlineData("routes.txt")]
    [InlineData("stops.txt")]
    [InlineData("trips.txt")]
    [InlineData("stop_times.txt")]
    public void Read_RejectsMissingRequiredTable(string table)
    {
        using ZipArchive archive = CreateArchive((table, null));

        Assert.Throws<InvalidDataException>(() =>
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));
    }

    [Fact]
    public void Read_RejectsNullArchive()
    {
        Assert.Throws<ArgumentNullException>(() =>
            GtfsScheduledTripReader.Read(
                null!, "feed-a", ServiceDate));
    }

    [Fact]
    public void Read_RejectsBlankFeedIdentifier()
    {
        using ZipArchive archive = CreateArchive();

        Assert.Throws<ArgumentException>(() =>
            GtfsScheduledTripReader.Read(
                archive, " ", ServiceDate));
    }


    [Theory]
    [InlineData(
        "routes.txt",
        "route_id,route_type,continuous_drop_off\nR,3,0\n")]
    [InlineData(
        "stop_times.txt",
        "trip_id,stop_id,stop_sequence,arrival_time," +
        "departure_time,continuous_pickup\n" +
        "001,001,1,08:00:00,08:00:00,0\n" +
        "001,01,2,08:30:00,08:30:00,1\n")]
    public void Read_RejectsAdditionalContinuousPermissions(
        string table,
        string content)
    {
        using ZipArchive archive = CreateArchive((table, content));

        Assert.Throws<InvalidDataException>(() =>
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate));
    }

    [Fact]
    public void Read_DoesNotExposeMutableResultCollection()
    {
        using ZipArchive archive = CreateArchive();

        IReadOnlyList<ScheduledTrip> trips =
            GtfsScheduledTripReader.Read(
                archive, "feed-a", ServiceDate);

        ScheduledTrip expected = Assert.Single(trips);

        if (trips is IList<ScheduledTrip> mutableView)
        {
            Assert.Throws<NotSupportedException>(() =>
                mutableView.Clear());
        }

        Assert.Same(expected, Assert.Single(trips));
    }
}
