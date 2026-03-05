using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record OrderFailureEvent(Guid UserId) : IEvent;
