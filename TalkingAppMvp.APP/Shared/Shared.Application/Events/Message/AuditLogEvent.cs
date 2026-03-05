namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record AuditLogEvent(
    string ServiceType,
    string EntityName,
    string EntityId,
    string Action,
    string? OldValues,
    string? NewValues,
    Guid? UserId,
    string? IpAddress,
    string? UserAgent
);
