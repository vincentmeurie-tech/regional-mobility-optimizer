namespace RegionalMobilityOptimizer.Domain.Transport;

public sealed record TripInstanceId
{
    public TripId TripId { get; }
    public DateOnly ServiceDate { get; }

    public TripInstanceId(TripId tripId, DateOnly serviceDate)
    {
        ArgumentNullException.ThrowIfNull(tripId);

        this.TripId = tripId;
        this.ServiceDate = serviceDate;
    }
}
