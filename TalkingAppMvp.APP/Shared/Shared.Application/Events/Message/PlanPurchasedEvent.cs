using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record PlanPurchasedEvent(Guid UserId, string? PlanName = null) : IEvent;
