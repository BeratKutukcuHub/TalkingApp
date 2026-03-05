namespace TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

public interface IEvent
{
    Guid UserId { get; }
}
