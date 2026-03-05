namespace TalkingAppMvp.App.Shared.Domain;

public class AnalyticsEvent : AggregateRoot
{
    public string EventType { get; private set; } = string.Empty;
    public Guid? UserId { get; private set; }
    public DateTime Timestamp { get; private set; }
    public string CorrelationId { get; private set; } = string.Empty;
    public Dictionary<string, string>? Metadata { get; private set; }
    public decimal? Amount { get; private set; }
    public string? Currency { get; private set; }

    private AnalyticsEvent() { }

    private AnalyticsEvent(
        string eventType,
        Guid? userId,
        string correlationId,
        Dictionary<string, string>? metadata,
        decimal? amount = null,
        string? currency = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType;
        UserId = userId;
        Timestamp = DateTime.UtcNow;
        CorrelationId = correlationId;
        Metadata = metadata;
        Amount = amount;
        Currency = currency;
    }

    public static AnalyticsEvent Create(
        string eventType,
        Guid? userId,
        string correlationId,
        Dictionary<string, string>? metadata = null,
        decimal? amount = null,
        string? currency = null)
    {
        return new AnalyticsEvent(
            eventType,
            userId,
            correlationId,
            metadata,
            amount,
            currency);
    }
}
