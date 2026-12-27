namespace RegionalMobilityOptimizer.Domain.Transport;

public sealed record StopId
{
    public string FeedId { get; }
    public string SourceId { get; }

    public StopId(string feedId, string sourceId)
    {
        this.FeedId = ValidateComponent(feedId, nameof(feedId));
        this.SourceId = ValidateComponent(sourceId, nameof(sourceId));
    }

    private static string ValidateComponent(string value, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);
        return value;
    }
}
