namespace TalkingAppMvp.App.Shared.Domain;

public class AuditLog : AggregateRoot
{
    public string ServiceType { get; private set; }
    public string EntityName { get; private set; }
    public Guid EntityId { get; private set; }
    public string Action { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public Guid? UserId { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }

    private AuditLog() { }

    public AuditLog(
        string serviceType,
        string entityName,
        Guid entityId,
        string action,
        string? oldValues,
        string? newValues,
        Guid? userId,
        string? ipAddress,
        string? userAgent)
    {
        ServiceType = serviceType;
        EntityName = entityName;
        EntityId = entityId;
        Action = action;
        OldValues = oldValues;
        NewValues = newValues;
        UserId = userId;
        IpAddress = ipAddress;
        UserAgent = userAgent;
    }
}
