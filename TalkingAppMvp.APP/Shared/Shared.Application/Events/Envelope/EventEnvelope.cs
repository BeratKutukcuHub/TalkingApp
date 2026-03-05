using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Shared.Application.Events.Envelope;

public sealed class EventEnvelope<TEvent> : AggregateRoot where TEvent : IEvent
{
    public string EventType { get; private set; }
    public Guid? UserId { get; private set; }
    public DateTime Timestamp { get; private set; }
    public string CorrelationId { get; private set; } = string.Empty;
    public decimal? Amount { get; private set; }
    public string? Currency { get; private set; }
    public TEvent Event { get; set; }
    protected EventEnvelope() { }

    private EventEnvelope(
        string eventType,
        Guid? userId,
        string correlationId,
        TEvent _event,
        decimal? amount = null,
        string? currency = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType;
        UserId = userId;
        Timestamp = DateTime.UtcNow;
        CorrelationId = correlationId;
        Amount = amount;
        Event = _event;
        Currency = currency;
    }

    public static EventEnvelope<TEvent> Create(
        string eventType,
        Guid? userId,
        string correlationId,
        TEvent _event,
        decimal? amount = null,
        string? currency = null) => new(eventType, userId, correlationId, _event, amount, currency);    
}
