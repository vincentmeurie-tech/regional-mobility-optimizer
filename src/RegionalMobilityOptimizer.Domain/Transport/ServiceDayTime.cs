namespace RegionalMobilityOptimizer.Domain.Transport;

public readonly record struct ServiceDayTime
{
    public long Seconds { get; }

    public ServiceDayTime(long seconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(seconds);
        Seconds = seconds;
    }

    // Both positions must belong to the same service-day axis.
    public long ElapsedSecondsUntil(ServiceDayTime end)
    {
        if (end.Seconds < this.Seconds)
        {
            throw new ArgumentOutOfRangeException(
                nameof(end),
                end.Seconds,
                "End time cannot be earlier than start time"
            );
        }

        return end.Seconds - this.Seconds;
    }
}
