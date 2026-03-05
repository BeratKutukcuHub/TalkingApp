using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class AnalyticsEvent
{
    public Guid Id { get; set; }

    public string EventType { get; set; } = null!;

    public Guid? UserId { get; set; }

    public DateTime Timestamp { get; set; }

    public string CorrelationId { get; set; } = null!;

    public decimal? Amount { get; set; }

    public string? Currency { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Metadata { get; set; }
}
