using System.Globalization;
using System.IO.Compression;
using RegionalMobilityOptimizer.Domain.Transport;

namespace RegionalMobilityOptimizer.Infrastructure.Gtfs;

public static class GtfsScheduledTripReader
{
    private readonly record struct TripDefinition(
        string RouteId,
        string ServiceId
    );

    public static IReadOnlyList<ScheduledTrip> Read(
        ZipArchive archive,
        string feedId,
        DateOnly serviceDate)
    {
        ArgumentNullException.ThrowIfNull(archive);
        ArgumentNullException.ThrowIfNull(feedId);

        if (string.IsNullOrWhiteSpace(feedId))
        {
            throw new ArgumentException("Feed identifier must not be null or whitespace.", nameof(feedId));
        }

        ValidateSupportedFeatures(archive);

        GtfsServiceCalendar calendar = GtfsServiceCalendar.Load(archive);
        IReadOnlySet<string> activeServiceIds = calendar.GetActiveServiceIds(serviceDate);

        HashSet<string> routeIds = ReadRoutes(archive);
        HashSet<string> stopIds = ReadStops(archive);
        Dictionary<string, TripDefinition> tripsById = ReadTripDefinitions(archive, routeIds, calendar);
        Dictionary<string, List<StopOccurrence>> occurrencesByTrip =
            ReadStopOccurrences(archive, feedId, serviceDate, tripsById, stopIds);

        return BuildScheduledTrips(feedId, serviceDate, tripsById, occurrencesByTrip, activeServiceIds);
    }

    private static HashSet<string> ReadRoutes(ZipArchive archive)
    {
        IReadOnlyList<IReadOnlyDictionary<string, string>> rows = GtfsCsvReader.Read(
            archive,
            "routes.txt",
            "route_id",
            "route_type"
        );

        var routeIds = new HashSet<string>(rows.Count, StringComparer.Ordinal);

        foreach (IReadOnlyDictionary<string, string> row in rows)
        {
            string routeId = ValidateIdentifier(row["route_id"], "routes.txt", "route_id");

            if (!routeIds.Add(routeId))
            {
                throw new InvalidDataException($"Duplicate route_id '{routeId}' in 'routes.txt'.");
            }

            if (!string.Equals(row["route_type"], "3", StringComparison.Ordinal))
            {
                throw new InvalidDataException($"Unsupported route_type '{row["route_type"]}' for route '{routeId}'. Expected '3'.");
            }

            ValidateOptionalFeatureFlag(
                row,
                columnName: "continuous_pickup",
                entryName: "routes.txt",
                entityId: routeId
            );

            ValidateOptionalFeatureFlag(
                row,
                columnName: "continuous_drop_off",
                entryName: "routes.txt",
                entityId: routeId
            );
        }

        return routeIds;
    }

    private static HashSet<string> ReadStops(ZipArchive archive)
    {
        IReadOnlyList<IReadOnlyDictionary<string, string>> rows = GtfsCsvReader.Read(
            archive,
            "stops.txt",
            "stop_id"
        );

        var stopIds = new HashSet<string>(rows.Count, StringComparer.Ordinal);

        foreach (IReadOnlyDictionary<string, string> row in rows)
        {
            string stopId = ValidateIdentifier(row["stop_id"], "stops.txt", "stop_id");

            if (!stopIds.Add(stopId))
            {
                throw new InvalidDataException($"Duplicate stop_id '{stopId}' in 'stops.txt'.");
            }
        }

        return stopIds;
    }

    private static Dictionary<string, TripDefinition> ReadTripDefinitions(
        ZipArchive archive,
        IReadOnlySet<string> routeIds,
        GtfsServiceCalendar calendar
    )
    {
        IReadOnlyList<IReadOnlyDictionary<string, string>> rows = GtfsCsvReader.Read(
            archive,
            "trips.txt",
            "trip_id",
            "route_id",
            "service_id"
        );

        var tripsById = new Dictionary<string, TripDefinition>(rows.Count, StringComparer.Ordinal);

        foreach (IReadOnlyDictionary<string, string> row in rows)
        {
            string tripId = ValidateIdentifier(row["trip_id"], "trips.txt", "trip_id");
            string routeId = ValidateIdentifier(row["route_id"], "trips.txt", "route_id");
            string serviceId = ValidateIdentifier(row["service_id"], "trips.txt", "service_id");

            if (tripsById.ContainsKey(tripId))
            {
                throw new InvalidDataException($"Duplicate trip_id '{tripId}' in 'trips.txt'.");
            }

            if (!routeIds.Contains(routeId))
            {
                throw new InvalidDataException($"Trip '{tripId}' references unknown route_id '{routeId}'.");
            }

            if (!calendar.DefinesService(serviceId))
            {
                throw new InvalidDataException($"Trip '{tripId}' references unknown service_id '{serviceId}'.");
            }

            tripsById[tripId] = new TripDefinition(routeId, serviceId);
        }

        return tripsById;
    }

    private static Dictionary<string, List<StopOccurrence>> ReadStopOccurrences(
        ZipArchive archive,
        string feedId,
        DateOnly serviceDate,
        IReadOnlyDictionary<string, TripDefinition> tripsById,
        IReadOnlySet<string> stopIds
    )
    {
        IReadOnlyList<IReadOnlyDictionary<string, string>> rows = GtfsCsvReader.Read(
            archive,
            "stop_times.txt",
            "trip_id",
            "stop_id",
            "stop_sequence",
            "arrival_time",
            "departure_time"
        );

        var occurrencesByTrip = new Dictionary<string, List<StopOccurrence>>(
            tripsById.Count,
            StringComparer.Ordinal
        );

        var seenSequences = new HashSet<(string TripId, long Sequence)>();

        foreach (IReadOnlyDictionary<string, string> row in rows)
        {
            string tripId = ValidateIdentifier(row["trip_id"], "stop_times.txt", "trip_id");
            string stopId = ValidateIdentifier(row["stop_id"], "stop_times.txt", "stop_id");

            if (!tripsById.ContainsKey(tripId))
            {
                throw new InvalidDataException($"Stop time references unknown trip_id '{tripId}'.");
            }

            if (!stopIds.Contains(stopId))
            {
                throw new InvalidDataException($"Stop time for trip '{tripId}' references unknown stop_id '{stopId}'.");
            }

            long sequence = ParseStopSequence(row["stop_sequence"], tripId);

            if (!seenSequences.Add((tripId, sequence)))
            {
                throw new InvalidDataException($"Duplicate stop_sequence '{sequence}' for trip '{tripId}'.");
            }

            ValidateOptionalFeatureFlag(row, "timepoint", "stop_times.txt", $"{tripId}#{sequence}");
            ValidateOptionalFeatureFlag(row, "continuous_drop_off", "stop_times.txt", $"{tripId}#{sequence}");
            ValidateOptionalFeatureFlag(row, "continuous_pickup", "stop_times.txt", $"{tripId}#{sequence}");

            ServiceDayTime arrival = ParseTimeOrThrow(row["arrival_time"], tripId, sequence, "arrival_time");
            ServiceDayTime departure = ParseTimeOrThrow(row["departure_time"], tripId, sequence, "departure_time");

            PassengerPermission boarding = ParsePermissionOrThrow(row, "pickup_type", tripId, sequence);
            PassengerPermission alighting = ParsePermissionOrThrow(row, "drop_off_type", tripId, sequence);

            StopOccurrence occurrence;

            try
            {
                var tripInstanceId = new TripInstanceId(new TripId(feedId, tripId), serviceDate);
                var domainStopId = new StopId(feedId, stopId);

                occurrence = new StopOccurrence(
                    tripInstanceId,
                    domainStopId,
                    sequence,
                    arrival,
                    departure,
                    boarding,
                    alighting
                );
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException)
            {
                throw new InvalidDataException($"Invalid stop occurrence for trip_id '{tripId}' at sequence {sequence}.", ex);
            }

            if (!occurrencesByTrip.TryGetValue(tripId, out List<StopOccurrence>? list))
            {
                list = [];
                occurrencesByTrip[tripId] = list;
            }

            list.Add(occurrence);
        }

        return occurrencesByTrip;
    }

    private static IReadOnlyList<ScheduledTrip> BuildScheduledTrips(
        string feedId,
        DateOnly serviceDate,
        IReadOnlyDictionary<string, TripDefinition> tripsById,
        Dictionary<string, List<StopOccurrence>> occurrencesByTrip,
        IReadOnlySet<string> activeServiceIds
    )
    {
        var result = new List<ScheduledTrip>();

        foreach ((string tripId, TripDefinition tripDef) in tripsById)
        {
            if (!occurrencesByTrip.TryGetValue(tripId, out List<StopOccurrence>? occurrences) ||
                occurrences.Count < 2)
            {
                throw new InvalidDataException($"Trip '{tripId}' must have at least two stop occurrences.");
            }

            occurrences.Sort((left, right) => left.Sequence.CompareTo(right.Sequence));

            ScheduledTrip trip;
            try
            {
                var tripInstanceId = new TripInstanceId(new TripId(feedId, tripId), serviceDate);
                trip = new ScheduledTrip(tripInstanceId, occurrences);
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException)
            {
                throw new InvalidDataException($"Invalid scheduled trip '{tripId}'.", ex);
            }

            if (activeServiceIds.Contains(tripDef.ServiceId))
            {
                result.Add(trip);
            }
        }

        return result.AsReadOnly();
    }

    private static string ValidateIdentifier(string value, string entryName, string columnName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidDataException($"Blank or missing {columnName} in '{entryName}'.");
        }

        return value;
    }

    private static void ValidateOptionalFeatureFlag(
        IReadOnlyDictionary<string, string> row,
        string columnName,
        string entryName,
        string entityId
    )
    {
        if (!row.TryGetValue(columnName, out string? raw) || string.IsNullOrEmpty(raw))
        {
            return;
        }

        if (!string.Equals(raw, "1", StringComparison.Ordinal))
        {
            throw new InvalidDataException($"Unsupported {columnName} value '{raw}' for '{entityId}' in '{entryName}'.");
        }
    }

    private static long ParseStopSequence(string raw, string tripId)
    {
        if (string.IsNullOrEmpty(raw) || !raw.All(char.IsAsciiDigit))
        {
            throw new InvalidDataException($"Invalid stop_sequence '{raw}' for trip '{tripId}'.");
        }

        try
        {
            return long.Parse(raw, NumberStyles.None, CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException)
        {
            throw new InvalidDataException($"Invalid stop_sequence '{raw}' for trip '{tripId}'.", ex);
        }
    }

    private static ServiceDayTime ParseTimeOrThrow(
        string raw,
        string tripId,
        long sequence,
        string columnName
    )
    {
        if (string.IsNullOrEmpty(raw))
        {
            throw new InvalidDataException($"Missing {columnName} for trip '{tripId}' at sequence '{sequence}'.");
        }

        ServiceDayTime? parsed;

        try
        {
            parsed = GtfsFieldParser.ParseTime(raw);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException)
        {
            throw new InvalidDataException($"Invalid {columnName} '{raw}' for trip '{tripId}' at sequence {sequence}.", ex);
        }

        if (!parsed.HasValue)
        {
            throw new InvalidDataException($"Invalid {columnName} '{raw}' for trip '{tripId}' at sequence {sequence}.");
        }

        return parsed.Value;
    }

    private static PassengerPermission ParsePermissionOrThrow(
        IReadOnlyDictionary<string, string> row,
        string columnName,
        string tripId,
        long sequence
    )
    {
        row.TryGetValue(columnName, out string? raw);

        try
        {
            return GtfsFieldParser.ParsePassengerPermission(raw);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException)
        {
            throw new InvalidDataException($"Invalid {columnName} '{raw}' for trip '{tripId}' at sequence {sequence}.", ex);
        }
    }

    private static void ValidateSupportedFeatures(ZipArchive archive)
    {
        bool hasFrequencies = false;
        int count = 0;

        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            if (string.Equals(entry.FullName, "frequencies.txt", StringComparison.Ordinal))
            {
                hasFrequencies = true;
                count++;
                if (count > 1)
                {
                    throw new InvalidDataException($"Duplicate GTFS entry 'frequencies.txt' found in the archive.");
                }
            }
        }

        if (!hasFrequencies)
        {
            return;
        }

        IReadOnlyList<IReadOnlyDictionary<string, string>> rows = GtfsCsvReader.Read(
            archive,
            "frequencies.txt",
            "trip_id",
            "start_time",
            "end_time",
            "headway_secs"
        );

        if (rows.Count > 0)
        {
            throw new InvalidDataException("Frequency-based services ('frequencies.txt') are not supported.");
        }
    }
}
