namespace RegionalMobilityOptimizer.Domain.Transport;

public sealed class StopOccurrence
{
    public TripInstanceId TripInstanceId { get; }
    public StopId StopId { get; }
    public long Sequence { get; }
    public ServiceDayTime Arrival { get; }
    public ServiceDayTime Departure { get; }

    public PassengerPermission BoardingPermission { get; }
    public PassengerPermission AlightingPermission { get; }

    public long DwellSeconds => Arrival.ElapsedSecondsUntil(Departure);

    public StopOccurrence(
        TripInstanceId tripInstanceId,
        StopId stopId,
        long sequence,
        ServiceDayTime arrival,
        ServiceDayTime departure,
        PassengerPermission boardingPermission,
        PassengerPermission alightingPermission)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sequence);
        ArgumentNullException.ThrowIfNull(tripInstanceId);
        ArgumentNullException.ThrowIfNull(stopId);

        if (departure.Seconds < arrival.Seconds)
        {
            throw new ArgumentOutOfRangeException(
                nameof(departure),
                departure.Seconds,
                "Departure time cannot be earlier than arrival time."
            );
        }

        ValidatePermission(boardingPermission, nameof(boardingPermission));
        ValidatePermission(alightingPermission, nameof(alightingPermission));

        this.TripInstanceId = tripInstanceId;
        this.StopId = stopId;
        this.Sequence = sequence;
        this.Arrival = arrival;
        this.Departure = departure;
        this.BoardingPermission = boardingPermission;
        this.AlightingPermission = alightingPermission;
    }

    private static void ValidatePermission(PassengerPermission permission, string paramName)
    {
        if (!Enum.IsDefined(permission))
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                permission,
                $"Undefined {nameof(PassengerPermission)} value."
            );
        }
    }
}
