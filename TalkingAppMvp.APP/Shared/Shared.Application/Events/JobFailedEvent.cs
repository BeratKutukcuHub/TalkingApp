namespace TalkingAppMvp.APP.Shared.Shared.Application.Events;

public class JobFailedEvent
{
    public string JobType { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}