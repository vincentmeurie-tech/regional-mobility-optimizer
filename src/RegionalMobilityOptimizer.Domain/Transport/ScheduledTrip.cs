namespace RegionalMobilityOptimizer.Domain.Transport;

public sealed class ScheduledTrip
{
    public TripInstanceId TripInstanceId { get; }

    public IReadOnlyList<StopOccurrence> Occurrences { get; }

    public ScheduledTrip(
        TripInstanceId tripInstanceId,
        IEnumerable<StopOccurrence> occurrences)
    {
        ArgumentNullException.ThrowIfNull(tripInstanceId);
        ArgumentNullException.ThrowIfNull(occurrences);

        List<StopOccurrence> materialized = occurrences.ToList();

        if (materialized.Count < 2)
        {
            throw new ArgumentException(
                "A scheduled trip must contain at least 2 occurrences",
                nameof(occurrences)
            );
        }

        StopOccurrence? previous = null;

        for (int i = 0; i < materialized.Count; i++)
        {
            StopOccurrence current = materialized[i] ?? throw new ArgumentException(
                    $"Occurrence at index {i} cannot be null.",
                    nameof(occurrences)
                );

            if (current.TripInstanceId != tripInstanceId)
            {
                throw new ArgumentException(
                    $"Occurrence at index {i} belongs to a different trip instance.",
                    nameof(occurrences)
                );
            }

            if (previous is not null)
            {
                if (current.Sequence <= previous.Sequence)
                {
                    throw new ArgumentException(
                        "Stop occurrence sequences must be strictly increasing.",
                        nameof(occurrences)
                    );
                }

                if (current.Arrival.Seconds < previous.Departure.Seconds)
                {
                    throw new ArgumentException(
                        "Stop occurrences cannot be earlier than the previous departure.",
                        nameof(occurrences)
                    );
                }
            }
            previous = current;
        }

        this.TripInstanceId = tripInstanceId;
        this.Occurrences = materialized.AsReadOnly();
    }
}
