using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class AnalyticsServiceAuditLog
{
    public Guid Id { get; set; }

    public string ServiceType { get; set; } = null!;

    public string EntityName { get; set; } = null!;

    public Guid EntityId { get; set; }

    public string Action { get; set; } = null!;

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public Guid? UserId { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
