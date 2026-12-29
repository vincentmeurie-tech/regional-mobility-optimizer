using System.Globalization;
using System.IO.Compression;
using System.Text.Json;
using RegionalMobilityOptimizer.Domain.Transport;
using RegionalMobilityOptimizer.Infrastructure.Gtfs;

if (args.Length != 4)
{
    throw new ArgumentException(
        "Expected archive, feed ID, service date and output path.");
}

string archivePath = args[0];
string feedId = args[1];

DateOnly serviceDate = DateOnly.ParseExact(
    args[2],
    "yyyy-MM-dd",
    CultureInfo.InvariantCulture);

string outputPath = args[3];

if (File.Exists(outputPath))
{
    throw new IOException(
        $"Output already exists: {outputPath}");
}

using var archive = ZipFile.OpenRead(archivePath);

GtfsServiceCalendar calendar =
    GtfsServiceCalendar.Load(archive);

IReadOnlySet<string> activeServices =
    calendar.GetActiveServiceIds(serviceDate);

IReadOnlyList<ScheduledTrip> scheduledTrips =
    GtfsScheduledTripReader.Read(
        archive,
        feedId,
        serviceDate);

var uniqueTripIds = new HashSet<TripInstanceId>();

foreach (ScheduledTrip trip in scheduledTrips)
{
    if (!uniqueTripIds.Add(trip.TripInstanceId))
    {
        throw new InvalidDataException(
            "Duplicate materialized trip instance.");
    }

    foreach (StopOccurrence occurrence in trip.Occurrences)
    {
        if (occurrence.TripInstanceId != trip.TripInstanceId)
        {
            throw new InvalidDataException(
                "Occurrence identity does not match trip identity.");
        }
    }
}

var result = new
{
    feedId,
    serviceDate = serviceDate.ToString(
        "yyyy-MM-dd",
        CultureInfo.InvariantCulture),

    activeServiceIds = activeServices
        .OrderBy(id => id, StringComparer.Ordinal)
        .ToArray(),

    trips = scheduledTrips.Select(trip => new
    {
        feedId = trip.TripInstanceId.TripId.FeedId,

        tripId = trip.TripInstanceId.TripId.SourceId,

        serviceDate = trip.TripInstanceId.ServiceDate.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture),

        occurrences = trip.Occurrences.Select(occurrence => new
        {
            stopFeedId = occurrence.StopId.FeedId,
            stopId = occurrence.StopId.SourceId,
            sequence = occurrence.Sequence,
            arrivalSeconds = occurrence.Arrival.Seconds,
            departureSeconds = occurrence.Departure.Seconds,
            boarding = occurrence.BoardingPermission.ToString(),
            alighting = occurrence.AlightingPermission.ToString()
        }).ToArray()

    }).ToArray()
};

var options = new JsonSerializerOptions
{
    WriteIndented = true
};

using (FileStream output = new(
    outputPath,
    FileMode.CreateNew,
    FileAccess.Write))
{
    JsonSerializer.Serialize(output, result, options);
}

Console.WriteLine($"Feed: {feedId}");
Console.WriteLine($"Service date: {serviceDate:yyyy-MM-dd}");
Console.WriteLine($"Active service IDs: {activeServices.Count}");
Console.WriteLine($"Materialized trips: {scheduledTrips.Count}");
Console.WriteLine(
    $"Materialized occurrences: {scheduledTrips.Sum(t => t.Occurrences.Count)}");
Console.WriteLine($"Output: {outputPath}");
