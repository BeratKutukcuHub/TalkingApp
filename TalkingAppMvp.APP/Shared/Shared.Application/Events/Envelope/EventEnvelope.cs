using System.Text.Json.Serialization;
using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Shared.Application.Events.Envelope;

public sealed class EventEnvelope<TEvent> : AggregateRoot where TEvent : IEvent
{
    public string EventType { get; set; }
    public Guid? UserId { get; set; }
    public DateTime Timestamp { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
    public TEvent Event { get; set; }
    
    public EventEnvelope() { }

    [JsonConstructor]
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
